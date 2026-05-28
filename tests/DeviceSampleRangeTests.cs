// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

using Fluentsoft.Ref.MultiDeviceInspection.Demo;
using Fluentsoft.System.Ref;
using System.Runtime.InteropServices;

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo_Tests;

public sealed class DeviceSampleRangeTests
{
    [Fact]
    public void Project_ShouldProjectMatrixCursorToDeviceSampleCursor()
    {
        var projection = new DeviceFrameChannelMatrixProjection(device: 2, frame: 5, channel: (int)MeasurementChannel.Thermal);

        var cursor = new MatrixCursor(row: 6, column: 9);

        projection.Project(in cursor, out var projectedCursor);

        Assert.Equal(2, projectedCursor.Device);
        Assert.Equal(5, projectedCursor.Frame);
        Assert.Equal((int)MeasurementChannel.Thermal, projectedCursor.Channel);
        Assert.Equal(6, projectedCursor.Row);
        Assert.Equal(9, projectedCursor.Column);
    }

    [Fact]
    public void Project_ThenReverseProject_ShouldReturnOriginalMatrixCursor()
    {
        var projection = new DeviceFrameChannelMatrixProjection(device: 2, frame: 5, channel: (int)MeasurementChannel.Thermal);

        var cursor = new MatrixCursor(row: 6, column: 9);

        projection.Project(in cursor, out var projectedCursor);
        projection.ReverseProject(in projectedCursor, out var reversedCursor);

        Assert.Equal(cursor.Row, reversedCursor.Row);
        Assert.Equal(cursor.Column, reversedCursor.Column);
    }

    [Fact]
    public void CreateFull_ShouldEnumerateAllSamples()
    {
        var shape = new ControllerMemoryShape(2, 3, 2, 2, 4);

        var memory = new byte[shape.TotalByteCount];

        var range = ControllerMemorySourceFactory.CreateFull(memory, shape);

        var count = 0;

        foreach (ref var _ in range)
        {
            count++;
        }

        Assert.Equal(shape.TotalSampleCount, count);
    }

    [Fact]
    public void GetEnumerator_ShouldMutateOriginalByteBuffer()
    {
        var shape = new ControllerMemoryShape(1, 1, 1, 1, 3);

        var memory = new byte[shape.TotalByteCount];

        var range = ControllerMemorySourceFactory.CreateFull(memory, shape);

        ushort value = 100;

        foreach (ref var sample in range)
        {
            sample.RawValue = value++;
            sample.Flags = DeviceSampleFlags.Reviewed;
        }

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory);

        Assert.Equal(100, samples[0].RawValue);
        Assert.Equal(101, samples[1].RawValue);
        Assert.Equal(102, samples[2].RawValue);

        foreach (var sample in samples)
        {
            Assert.Equal(DeviceSampleFlags.Reviewed, sample.Flags);
        }
    }

    [Fact]
    public void AsRefEnumerable_ShouldMutateOriginalByteBuffer()
    {
        var shape = new ControllerMemoryShape(1, 1, 1, 2, 2);

        var memory = new byte[shape.TotalByteCount];

        var range = ControllerMemorySourceFactory.CreateFull(memory, shape);

        foreach (ref var sample in range.AsRefEnumerable())
        {
            sample.Flags = DeviceSampleFlags.Anomaly;
            sample.Confidence = 42;
        }

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory);

        foreach (var sample in samples)
        {
            Assert.Equal(DeviceSampleFlags.Anomaly, sample.Flags);
            Assert.Equal(42, sample.Confidence);
        }
    }

    [Fact]
    public void AsValueEnumerable_ShouldReadAllSamplesAsValues()
    {
        var shape = new ControllerMemoryShape(1, 1, 1, 1, 4);

        var memory = new byte[shape.TotalByteCount];
        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());

        for (var i = 0; i < samples.Length; i++)
        {
            samples[i].RawValue = (ushort)(10 + i);
        }

        var range = ControllerMemorySourceFactory.CreateFull(memory, shape);

        var sum = 0;
        var count = 0;

        foreach (var sample in range.AsValueEnumerable())
        {
            sum += sample.RawValue;
            count++;
        }

        Assert.Equal(shape.TotalSampleCount, count);
        Assert.Equal(46, sum);
    }

    [Fact]
    public void AsRefReadOnlyEnumerable_ShouldReadAllSamples()
    {
        var shape = new ControllerMemoryShape(1, 1, 1, 2, 2);

        var memory = new byte[shape.TotalByteCount];
        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());

        samples[0].Confidence = 10;
        samples[1].Confidence = 20;
        samples[2].Confidence = 30;
        samples[3].Confidence = 40;

        var range = ControllerMemorySourceFactory.CreateFull(memory, shape);

        var sum = 0;
        var count = 0;

        foreach (ref readonly var sample in range.AsRefReadOnlyEnumerable())
        {
            sum += sample.Confidence;
            count++;
        }

        Assert.Equal(shape.TotalSampleCount, count);
        Assert.Equal(100, sum);
    }

    [Fact]
    public void CreateFull_WhenControllerMemorySizeDoesNotMatchShape_ShouldThrow()
    {
        var shape = new ControllerMemoryShape(1, 1, 1, 1, 1);

        var memory = new byte[shape.TotalByteCount + 1];

        try
        {
            _ = ControllerMemorySourceFactory.CreateFull(memory, shape);

            Assert.Fail("Expected ArgumentException.");
        }
        catch (ArgumentException exception)
        {
            Assert.Equal("controllerMemory", exception.ParamName);
        }
    }
}
