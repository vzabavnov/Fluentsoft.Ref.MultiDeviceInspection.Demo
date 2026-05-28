// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

using System.Runtime.InteropServices;

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

internal static class MultiDeviceInspectionDemo
{
    public static void Run()
    {
        var shape = new ControllerMemoryShape(4, 8, 4, 12, 20);

        var controllerMemory = ControllerMemorySimulator.CreateControllerMemory(shape);
        var source = ControllerMemorySourceFactory.Create(controllerMemory.AsSpan(), shape);

        PrintSection("Controller memory layout");

        Console.WriteLine($"Controller memory size: {controllerMemory.Length:N0} bytes");
        Console.WriteLine($"Sample size: {DeviceSample.SizeInBytes} bytes");
        Console.WriteLine($"Samples: {shape.TotalSampleCount:N0}");
        Console.WriteLine($"Shape: Device={shape.DeviceCount}, Frame={shape.FrameCount}, Channel={shape.ChannelCount}, Row={shape.RowCount}, Column={shape.ColumnCount}");

        const int device = 2;
        const int frame = 5;
        const MeasurementChannel channel = MeasurementChannel.Thermal;

        const int rowOffset = 5;
        const int columnOffset = 8;
        const int regionRowCount = 3;
        const int regionColumnCount = 4;

        PrintSection("Inspect one device frame as a 2D matrix");

        var thermalMatrix = source.CreateFrameChannelMatrix(shape, device, frame, channel);

        Console.WriteLine($"View: Device {device}, Frame {frame}, {channel} channel");
        Console.WriteLine($"Matrix size: {thermalMatrix.RowCount} x {thermalMatrix.ColumnCount}");
        Console.WriteLine($"Inspection region: rows {rowOffset}..{rowOffset + regionRowCount - 1}, columns {columnOffset}..{columnOffset + regionColumnCount - 1}");

        var region = thermalMatrix.GetSubMatrix(rowOffset, columnOffset, regionRowCount, regionColumnCount);

        var count = 0;
        var rawSum = 0L;
        var lowConfidenceCount = 0;
        var maxRawValue = ushort.MinValue;
        var maxLocalRow = 0;
        var maxLocalColumn = 0;

        for (var row = 0; row < region.RowCount; row++)
        {
            for (var column = 0; column < region.ColumnCount; column++)
            {
                ref var sample = ref region[row, column];

                count++;
                rawSum += sample.RawValue;

                if (sample.Confidence < 40)
                {
                    sample.Flags |= DeviceSampleFlags.LowConfidence;
                    lowConfidenceCount++;
                }

                if (sample.RawValue > maxRawValue)
                {
                    maxRawValue = sample.RawValue;
                    maxLocalRow = row;
                    maxLocalColumn = column;
                }
            }
        }

        var suspiciousRow = rowOffset + maxLocalRow;
        var suspiciousColumn = columnOffset + maxLocalColumn;

        Console.WriteLine();
        Console.WriteLine("Region statistics:");
        Console.WriteLine($"  Samples: {count}");
        Console.WriteLine($"  Average raw value: {(double)rawSum / count:N1}");
        Console.WriteLine($"  Max raw value: {maxRawValue} at row {suspiciousRow}, column {suspiciousColumn}");
        Console.WriteLine($"  Low-confidence samples marked through region view: {lowConfidenceCount}");

        PrintSection("Same memory, different views");

        PrintProjectionProof(controllerMemory.AsSpan(), shape, source, device, frame, channel, suspiciousRow, suspiciousColumn);

        PrintSection("Analyze suspicious point across frames");

        var frameWindow = source.GetPointFrameWindow(shape, device, frame, channel, suspiciousRow, suspiciousColumn);

        Console.WriteLine("Frame window for suspicious point:");
        Console.WriteLine($"  Previous frame raw value: {frameWindow.Previous.RawValue}");
        Console.WriteLine($"  Current frame raw value:  {frameWindow.Current.RawValue}");
        Console.WriteLine($"  Next frame raw value:     {frameWindow.Next.RawValue}");

        if (frameWindow.Current.RawValue > frameWindow.Previous.RawValue + 500 && frameWindow.Current.RawValue > frameWindow.Next.RawValue + 500)
        {
            frameWindow.Current.Flags |= DeviceSampleFlags.Anomaly;

            Console.WriteLine("  Spike detected. Current sample marked as anomaly through frame window.");
        }

        PrintSection("Compare the same point across devices");

        var crossDeviceTimeMatrix = source.CreateCrossDeviceTimeMatrix(shape, channel, suspiciousRow, suspiciousColumn);

        Console.WriteLine("Cross-device time view:");
        Console.WriteLine("  Rows: devices");
        Console.WriteLine("  Columns: frames");
        Console.WriteLine();

        for (var inspectedDevice = 0; inspectedDevice < shape.DeviceCount; inspectedDevice++)
        {
            var sample = crossDeviceTimeMatrix[inspectedDevice, frame];

            Console.WriteLine($"  Device {inspectedDevice}, Frame {frame}: Raw={sample.RawValue}, Confidence={sample.Confidence}, Flags={sample.Flags}");
        }

        var deviation = DetectCrossDeviceDrift(ref crossDeviceTimeMatrix, frame, device, 250);

        Console.WriteLine();
        Console.WriteLine($"Device {device} deviation from peer average: {deviation}");

        if ((crossDeviceTimeMatrix[device, frame].Flags & DeviceSampleFlags.DeviceDrift) != 0)
        {
            Console.WriteLine("Device drift detected. Sample marked through cross-device time view.");
        }

        PrintSection("Projection proof after mutation");

        PrintProjectionProof(controllerMemory.AsSpan(), shape, source, device, frame, channel, suspiciousRow, suspiciousColumn);

        PrintSection("Raw buffer verification");

        VerifyOriginalBufferWasChanged(controllerMemory.AsSpan(), shape, device, frame, channel, suspiciousRow, suspiciousColumn);
    }

    private static void PrintProjectionProof(
        Span<byte> controllerMemory,
        ControllerMemoryShape shape,
        DeviceSampleSource source,
        int device,
        int frame,
        MeasurementChannel channel,
        int row,
        int column)
    {
        var cursor = new DeviceSampleCursor(device, frame, (int)channel, row, column);

        var projection = new DeviceSampleCursorProjection(shape);

        projection.Project(in cursor, out var sampleIndex);

        var byteOffset = checked(sampleIndex * DeviceSample.SizeInBytes);

        var rawSamples = MemoryMarshal.Cast<byte, DeviceSample>(controllerMemory);

        var frameChannelMatrix = source.CreateFrameChannelMatrix(shape, device, frame, channel);

        var crossDeviceRowMatrix = source.CreateCrossDeviceRowMatrix(shape, frame, channel, row);

        var crossDeviceTimeMatrix = source.CreateCrossDeviceTimeMatrix(shape, channel, row, column);

        var frameWindow = source.GetPointFrameWindow(shape, device, frame, channel, row, column);

        ref readonly var rawBufferSample = ref rawSamples[sampleIndex];
        ref readonly var frameChannelSample = ref frameChannelMatrix[row, column];
        ref readonly var crossDeviceRowSample = ref crossDeviceRowMatrix[device, column];
        ref readonly var crossDeviceTimeSample = ref crossDeviceTimeMatrix[device, frame];
        ref readonly var frameWindowSample = ref frameWindow.Current;

        Console.WriteLine("Projection proof:");
        Console.WriteLine($"  Cursor: Device={device}, Frame={frame}, Channel={channel}, Row={row}, Column={column}");
        Console.WriteLine($"  Flat sample index: {sampleIndex}");
        Console.WriteLine($"  Byte offset: {byteOffset}");
        Console.WriteLine();

        Console.WriteLine("  Same sample observed through different views:");
        Console.WriteLine($"    Raw buffer:              Raw={rawBufferSample.RawValue}, Confidence={rawBufferSample.Confidence}, Flags={rawBufferSample.Flags}");
        Console.WriteLine($"    Frame/channel matrix:    Raw={frameChannelSample.RawValue}, Confidence={frameChannelSample.Confidence}, Flags={frameChannelSample.Flags}");
        Console.WriteLine($"    Cross-device row matrix: Raw={crossDeviceRowSample.RawValue}, Confidence={crossDeviceRowSample.Confidence}, Flags={crossDeviceRowSample.Flags}");
        Console.WriteLine($"    Cross-device time view:  Raw={crossDeviceTimeSample.RawValue}, Confidence={crossDeviceTimeSample.Confidence}, Flags={crossDeviceTimeSample.Flags}");
        Console.WriteLine($"    Frame window current:    Raw={frameWindowSample.RawValue}, Confidence={frameWindowSample.Confidence}, Flags={frameWindowSample.Flags}");
    }

    private static int DetectCrossDeviceDrift(ref CrossDeviceTimeMatrix crossDeviceTimeMatrix, int frame, int inspectedDevice, ushort allowedDeviation)
    {
        var deviceCount = crossDeviceTimeMatrix.RowCount;
        var frameCount = crossDeviceTimeMatrix.ColumnCount;

        if (deviceCount < 2)
        {
            throw new InvalidOperationException("Cross-device drift detection requires at least two devices.");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(frame);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frame, frameCount);

        ArgumentOutOfRangeException.ThrowIfNegative(inspectedDevice);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(inspectedDevice, deviceCount);

        var peerSum = 0;

        for (var device = 0; device < deviceCount; device++)
        {
            if (device == inspectedDevice)
            {
                continue;
            }

            peerSum += crossDeviceTimeMatrix[device, frame].RawValue;
        }

        var peerCount = deviceCount - 1;
        var peerAverage = peerSum / peerCount;

        ref var inspectedSample = ref crossDeviceTimeMatrix[inspectedDevice, frame];

        var deviation = Math.Abs(inspectedSample.RawValue - peerAverage);

        if (deviation <= allowedDeviation)
        {
            return deviation;
        }

        inspectedSample.Flags |= DeviceSampleFlags.DeviceDrift;

        return deviation;
    }

    private static void VerifyOriginalBufferWasChanged(
        Span<byte> controllerMemory,
        ControllerMemoryShape shape,
        int device,
        int frame,
        MeasurementChannel channel,
        int row,
        int column)
    {
        var samples = MemoryMarshal.Cast<byte, DeviceSample>(controllerMemory);
        var projection = new DeviceSampleCursorProjection(shape);

        var cursor = new DeviceSampleCursor(device, frame, (int)channel, row, column);

        projection.Project(in cursor, out var index);

        var sample = samples[index];

        Console.WriteLine($"Raw byte buffer sample index: {index}");
        Console.WriteLine($"Raw value in original buffer: {sample.RawValue}");
        Console.WriteLine($"Confidence in original buffer: {sample.Confidence}");
        Console.WriteLine($"Flags in original buffer: {sample.Flags}");

        if ((sample.Flags & DeviceSampleFlags.Anomaly) != 0 && (sample.Flags & DeviceSampleFlags.DeviceDrift) != 0)
        {
            Console.WriteLine("Original controller memory was updated through zero-copy projected views.");
        }
    }

    private static void PrintSection(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
    }
}
