// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

using System.Runtime.InteropServices;
using Fluentsoft.Ref.MultiDeviceInspection.Demo;

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo_Tests;

public sealed class DevicePointFrameWindowTests
{
    [Fact]
    public void GetPointFrameWindow_ShouldExposePreviousCurrentAndNextSamplesByRef()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var previousIndex = GetIndex(shape, 2, 4, MeasurementChannel.Thermal, 6, 9);

        var currentIndex = GetIndex(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        var nextIndex = GetIndex(shape, 2, 6, MeasurementChannel.Thermal, 6, 9);

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());

        samples[previousIndex].RawValue = 100;
        samples[currentIndex].RawValue = 900;
        samples[nextIndex].RawValue = 120;

        var window = source.GetPointFrameWindow(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(100, window.Previous.RawValue);
        Assert.Equal(900, window.Current.RawValue);
        Assert.Equal(120, window.Next.RawValue);
    }

    [Fact]
    public void Current_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var window = source.GetPointFrameWindow(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        window.Current.RawValue = 1500;
        window.Current.Confidence = 25;
        window.Current.Flags = DeviceSampleFlags.Anomaly;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());

        var currentIndex = GetIndex(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(1500, samples[currentIndex].RawValue);
        Assert.Equal(25, samples[currentIndex].Confidence);
        Assert.Equal(DeviceSampleFlags.Anomaly, samples[currentIndex].Flags);
    }

    [Fact]
    public void PreviousAndNext_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var window = source.GetPointFrameWindow(shape, 1, 3, MeasurementChannel.Infrared, 4, 7);

        window.Previous.RawValue = 301;
        window.Previous.Flags = DeviceSampleFlags.Reviewed;

        window.Next.RawValue = 303;
        window.Next.Flags = DeviceSampleFlags.LowConfidence;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());

        var previousIndex = GetIndex(shape, 1, 2, MeasurementChannel.Infrared, 4, 7);

        var nextIndex = GetIndex(shape, 1, 4, MeasurementChannel.Infrared, 4, 7);

        Assert.Equal(301, samples[previousIndex].RawValue);
        Assert.Equal(DeviceSampleFlags.Reviewed, samples[previousIndex].Flags);

        Assert.Equal(303, samples[nextIndex].RawValue);
        Assert.Equal(DeviceSampleFlags.LowConfidence, samples[nextIndex].Flags);
    }

    [Fact]
    public void CurrentMutation_ShouldBeVisibleThroughFrameChannelMatrix()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var window = source.GetPointFrameWindow(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        window.Current.RawValue = 1777;
        window.Current.Flags = DeviceSampleFlags.Anomaly;

        var matrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        Assert.Equal(1777, matrix[6, 9].RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, matrix[6, 9].Flags);
    }

    [Fact]
    public void CurrentMutation_ShouldBeVisibleThroughCrossDeviceTimeMatrix()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var window = source.GetPointFrameWindow(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        window.Current.RawValue = 1888;
        window.Current.Flags = DeviceSampleFlags.DeviceDrift;

        var crossDeviceTimeMatrix = source.CreateCrossDeviceTimeMatrix(shape, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(1888, crossDeviceTimeMatrix[2, 5].RawValue);
        Assert.Equal(DeviceSampleFlags.DeviceDrift, crossDeviceTimeMatrix[2, 5].Flags);
    }

    [Fact]
    public void GetPointFrameWindow_WhenFrameIsFirst_ShouldThrow()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        try
        {
            _ = source.GetPointFrameWindow(shape, 0, 0, MeasurementChannel.Thermal, 1, 1);

            Assert.Fail("Expected ArgumentOutOfRangeException.");
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    [Fact]
    public void GetPointFrameWindow_WhenFrameIsLast_ShouldThrow()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        try
        {
            _ = source.GetPointFrameWindow(shape, 0, shape.FrameCount - 1, MeasurementChannel.Thermal, 1, 1);

            Assert.Fail("Expected ArgumentOutOfRangeException.");
        }
        catch (ArgumentOutOfRangeException)
        {
        }
    }

    private static int GetIndex(ControllerMemoryShape shape, int device, int frame, MeasurementChannel channel, int row, int column)
    {
        var projection = new DeviceSampleCursorProjection(shape);

        var cursor = new DeviceSampleCursor(device, frame, (int)channel, row, column);

        projection.Project(in cursor, out var index);

        return index;
    }

    private static ControllerMemoryShape CreateShape() => new(4, 8, 4, 12, 20);
}
