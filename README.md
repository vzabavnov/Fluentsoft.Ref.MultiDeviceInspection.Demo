# Fluentsoft.Ref.MultiDeviceInspection.Demo

Zero-copy inspection of controller-mapped multi-device sensor memory.

## Overview

This demo models a realistic hardware-integration scenario.

A controller is connected to multiple devices. Each device writes measurement data into its own memory block. The controller exposes all device blocks to the host application as one flat memory segment.

Physically, the host receives a flat byte buffer:

```text
Span<byte> controllerMemory
```

Logically, the data has a multidimensional structure:

```text
Device × Frame × Channel × Row × Column
```

The demo shows how `Fluentsoft.Ref` and `Fluentsoft.Ref.Matrix` can expose this flat memory as strongly typed, multidimensional, zero-copy views.

The key point is that the demo does not parse the buffer into objects, copy samples into arrays, or serialize data back. It projects the same memory into different views and works with the original data by reference.

## What This Demo Shows

The demo demonstrates:

- projecting a raw `Span<byte>` into typed `DeviceSample` records;
- exposing flat sample storage as a multidimensional source;
- accessing samples by a 5D cursor: `DeviceSampleCursor`;
- creating multiple 2D matrix views over the same underlying memory;
- selecting regions with `RefMatrix.GetSubMatrix(...)` without copying data;
- iterating through samples with ref enumerators;
- marking suspicious samples directly in the original byte buffer;
- proving that different views observe the same memory;
- analyzing a suspicious point across previous/current/next frames by reference;
- comparing the same point across devices.

## Why This Matters

Many real systems expose data as flat binary memory, even when the data is logically multidimensional.

Examples include:

- industrial controllers;
- scientific instruments;
- laboratory analyzers;
- imaging devices;
- sensor arrays;
- shared-memory device APIs;
- memory-mapped hardware buffers;
- native interop layers.

A common approach is to copy the buffer into domain objects or temporary arrays before analysis. That approach is simple, but it adds memory pressure, extra transformations, and synchronization problems.

This demo shows another approach:

```text
Raw controller memory
    -> typed sample view
        -> multidimensional source
            -> 2D matrix views
                -> submatrix regions
                    -> ref-based analysis and mutation
```

All views point to the same original memory.

## Logical Data Layout

The simulated controller memory contains samples with the following logical shape:

```text
DeviceCount  = 4
FrameCount   = 8
ChannelCount = 4
RowCount     = 12
ColumnCount  = 20
```

Full logical layout:

```text
Device × Frame × Channel × Row × Column
```

Each logical coordinate maps to one flat sample index.

For example:

```text
Device=2, Frame=5, Channel=Thermal, Row=6, Column=9
```

can be observed through several different views:

```text
Frame/channel matrix:    matrix[6, 9]
Cross-device row matrix: matrix[2, 9]
Cross-device time view:  matrix[2, 5]
Frame window:            window.Current
Raw buffer:              samples[flatIndex]
```

These are not separate copies. They all reference the same sample in the original buffer.

## Device Sample

The demo uses a fixed-size sample record:

```csharp
public struct DeviceSample
{
    public ushort RawValue;
    public ushort Baseline;
    public byte Confidence;
    public DeviceSampleFlags Flags;
}
```

The simulated device writes measurement values such as `RawValue`, `Baseline`, and `Confidence`.

The host-side inspection logic writes diagnostic flags such as:

```csharp
[Flags]
public enum DeviceSampleFlags : byte
{
    None = 0,
    Anomaly = 1,
    LowConfidence = 2,
    DeviceDrift = 4,
    Reviewed = 8
}
```

This separation models a realistic pattern: the device provides measurements, while the host application marks diagnostic state.

## Views Demonstrated

### Full Multidimensional Source

The raw memory is exposed as a typed source addressable by `DeviceSampleCursor`:

```text
DeviceSampleCursor
{
    Device,
    Frame,
    Channel,
    Row,
    Column
}
```

The cursor is projected to a flat sample index without copying data.

### Device Frame/Channel Matrix

Fixes:

```text
Device
Frame
Channel
```

Exposes:

```text
Row × Column
```

This is used to inspect one device, one frame, and one channel as a regular 2D matrix.

### Cross-Device Row Matrix

Fixes:

```text
Frame
Channel
Row
```

Exposes:

```text
Device × Column
```

This is used to compare the same row across multiple devices.

### Cross-Device Time Matrix

Fixes:

```text
Channel
Row
Column
```

Exposes:

```text
Device × Frame
```

This is used to compare the same physical point across devices and frames.

### Submatrix Region

Any 2D matrix view can expose a rectangular region:

```csharp
var region = matrix.GetSubMatrix(rowOffset, columnOffset, rowCount, columnCount);
```

The region is a bounded view over the same original memory.

### Frame Window

For a suspicious point, the demo creates a frame window:

```text
Previous frame
Current frame
Next frame
```

Each item is exposed by reference.

This lets the demo inspect whether the suspicious sample is an isolated spike:

```text
previous -> current -> next
```

If the current value is much higher than both neighbors, the current sample is marked as an anomaly directly in the original buffer.

## Demo Scenario

The console demo performs the following steps:

1. Create simulated controller memory as a flat `byte[]`.
2. Project the memory into typed `DeviceSample` records.
3. Create a multidimensional source over the typed samples.
4. Open a `Thermal` 2D matrix for one device and frame.
5. Select a small inspection region without copying it.
6. Calculate simple region statistics.
7. Find the hottest sample in the region.
8. Prove that the same sample is visible through several different views.
9. Open a previous/current/next frame window for the suspicious point.
10. Mark the current sample as an anomaly if it is a spike.
11. Open a cross-device time view for the same point.
12. Detect device drift and mark the same sample again.
13. Verify that the original byte buffer contains the updated flags.

## Example Output

The exact numbers may change as the demo evolves, but the output should look similar to this:

```text
Controller memory layout
------------------------
Controller memory size: 184,320 bytes
Sample size: 6 bytes
Samples: 30,720
Shape: Device=4, Frame=8, Channel=4, Row=12, Column=20

Inspect one device frame as a 2D matrix
---------------------------------------
View: Device 2, Frame 5, Thermal channel
Matrix size: 12 x 20
Inspection region: rows 5..7, columns 8..11

Region statistics:
  Samples: 12
  Average raw value: ...
  Max raw value: 1800 at row 6, column 9
  Low-confidence samples marked through region view: 2

Same memory, different views
----------------------------
Projection proof:
  Cursor: Device=2, Frame=5, Channel=Thermal, Row=6, Column=9
  Flat sample index: ...
  Byte offset: ...

  Same sample observed through different views:
    Raw buffer:              Raw=1800, Confidence=93, Flags=None
    Frame/channel matrix:    Raw=1800, Confidence=93, Flags=None
    Cross-device row matrix: Raw=1800, Confidence=93, Flags=None
    Cross-device time view:  Raw=1800, Confidence=93, Flags=None
    Frame window current:    Raw=1800, Confidence=93, Flags=None

Analyze suspicious point across frames
--------------------------------------
Frame window for suspicious point:
  Previous frame raw value: 1010
  Current frame raw value:  1800
  Next frame raw value:     1025
  Spike detected. Current sample marked as anomaly through frame window.

Compare the same point across devices
-------------------------------------
Cross-device time view:
  Rows: devices
  Columns: frames

  Device 0, Frame 5: Raw=..., Confidence=..., Flags=None
  Device 1, Frame 5: Raw=..., Confidence=..., Flags=None
  Device 2, Frame 5: Raw=1800, Confidence=93, Flags=Anomaly
  Device 3, Frame 5: Raw=..., Confidence=..., Flags=None

Device 2 deviation from peer average: ...
Device drift detected. Sample marked through cross-device time view.

Projection proof after mutation
-------------------------------
Projection proof:
  Cursor: Device=2, Frame=5, Channel=Thermal, Row=6, Column=9
  Flat sample index: ...
  Byte offset: ...

  Same sample observed through different views:
    Raw buffer:              Raw=1800, Confidence=93, Flags=Anomaly, DeviceDrift
    Frame/channel matrix:    Raw=1800, Confidence=93, Flags=Anomaly, DeviceDrift
    Cross-device row matrix: Raw=1800, Confidence=93, Flags=Anomaly, DeviceDrift
    Cross-device time view:  Raw=1800, Confidence=93, Flags=Anomaly, DeviceDrift
    Frame window current:    Raw=1800, Confidence=93, Flags=Anomaly, DeviceDrift

Raw buffer verification
-----------------------
Original controller memory was updated through zero-copy projected views.
```

## What Proves This Is Zero-Copy?

The demo mutates a sample through one view and then reads the same mutation through other views.

For example:

1. The suspicious sample is found through a 2D frame/channel matrix.
2. It is marked through a previous/current/next frame window.
3. The same flag is then visible through:
   - the raw typed buffer;
   - the original matrix;
   - the cross-device row matrix;
   - the cross-device time matrix;
   - the frame window.

If these were copies, the mutation would not automatically appear everywhere.

## Package References

The demo uses licensed demo packages:

```xml
<ItemGroup>
  <PackageReference Include="Fluentsoft.Ref.Demo" Version="5.0.2" />
  <PackageReference Include="Fluentsoft.Ref.Matrix.Demo" Version="2.0.7" />
</ItemGroup>
```

The package versions should be updated if newer demo packages are published.

## Demo License Files

The demo packages include signed license files through NuGet content files.

Expected files in the build output:

```text
fluentsoft.ref.demo.license
fluentsoft.ref.matrix.demo.license
```

The application catches license exceptions and prints readable error messages.

Expected exit codes:

```text
0 - success
2 - Fluentsoft.Ref demo license error
3 - Fluentsoft.Ref.Matrix demo license error
```

## Build and Run

From the solution folder:

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project .\src\Fluentsoft.Ref.MultiDeviceInspection.Demo.csproj
```

For a clean package/license test:

```powershell
dotnet nuget locals all --clear

dotnet restore --no-cache --force-evaluate
dotnet build
dotnet test
dotnet run --project .\src\Fluentsoft.Ref.MultiDeviceInspection.Demo.csproj
```

Check that license files were copied:

```powershell
dir .\src\bin\Debug\net10.0\*.license
```

Expected:

```text
fluentsoft.ref.demo.license
fluentsoft.ref.matrix.demo.license
```

## Project Structure

Suggested structure:

```text
Fluentsoft.Ref.MultiDeviceInspection.Demo/
  src/
    Fluentsoft.Ref.MultiDeviceInspection.Demo.csproj
    Program.cs
    MultiDeviceInspectionDemo.cs
    ControllerMemorySimulator.cs
    ControllerMemorySourceFactory.cs
    DeviceSample.cs
    DeviceSampleFlags.cs
    DeviceSampleCursor.cs
    DeviceSampleCursorProjection.cs
    DeviceSampleCursorDriver.cs
    DeviceSampleRange.cs
    DevicePointFrameWindow.cs
    DeviceSampleViewFactory.cs
    Matrix projections...
  tests/
    Fluentsoft.Ref.MultiDeviceInspection.Demo.Tests.csproj
    Projection tests...
    Driver tests...
    Range tests...
    Matrix view tests...
    Frame window tests...
  README.md
```

The exact file list may differ, but the main idea is to keep infrastructure small and keep the demo focused on the inspection scenario.

## Assumptions and Scope

This demo intentionally keeps the binary format simple.

Assumptions:

- samples are fixed-size records;
- the byte buffer size matches the expected logical shape;
- the binary layout is compatible with `DeviceSample`;
- no endian conversion is required;
- no variable-length records are used;
- no compressed data is used;
- no real hardware driver is included.

Out of scope:

- real controller access;
- driver APIs;
- asynchronous streaming;
- memory-mapped file implementation;
- binary packet parsing;
- serialization/deserialization;
- unsafe pointer-based implementation;
- benchmarking.

The goal is to demonstrate structured, zero-copy inspection over an already available flat memory segment.

## Key Takeaway

The controller gives the host application a flat byte buffer.

`Fluentsoft.Ref` and `Fluentsoft.Ref.Matrix` make it possible to inspect that buffer as structured multidimensional data without copying it.

The same memory can be viewed as:

```text
5D logical sample source
2D device/frame/channel matrix
2D cross-device row matrix
2D cross-device time matrix
submatrix inspection region
previous/current/next frame window
raw typed sample span
```

All views point to the same underlying memory, and mutations through any view are immediately visible through the others.

