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

public sealed class DeviceSampleCursorProjectionTests
{
    private static readonly ControllerMemoryShape Shape = new(4, 8, 4, 12, 20);


    [Fact]
    public void Create_ShouldReturnSourceThatMutatesOriginalByteBuffer()
    {
        var shape = new ControllerMemoryShape(2, 2, 2, 2, 2);

        var memory = new byte[shape.TotalByteCount];

        var source = ControllerMemorySourceFactory.Create(memory, shape);

        var cursor = new DeviceSampleCursor(1, 0, 1, 1, 0);

        ref var sample = ref source.GetReference(in cursor);

        sample.RawValue = 1234;
        sample.Flags = DeviceSampleFlags.Anomaly;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory);
        var projection = new DeviceSampleCursorProjection(shape);

        projection.Project(in cursor, out var index);

        Assert.Equal(1234, samples[index].RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, samples[index].Flags);
    }

    [Fact]
    public void Create_WhenControllerMemorySizeDoesNotMatchShape_ShouldThrow()
    {
        var shape = new ControllerMemoryShape(2, 2, 2, 2, 2);

        var memory = new byte[shape.TotalByteCount + 1];

        Assert.Throws<ArgumentException>(() => ControllerMemorySourceFactory.Create(memory, shape));
    }

    [Fact]
    public void Source_ShouldReturnRefToOriginalControllerMemory()
    {
        var shape = new ControllerMemoryShape(2, 2, 2, 2, 2);

        var memory = new byte[shape.TotalSampleCount * DeviceSample.SizeInBytes];

        var source = ControllerMemorySourceFactory.Create(memory, shape);

        var cursor = new DeviceSampleCursor(1, 0, 1, 1, 0);

        ref var sample = ref source.GetReference(in cursor);

        sample.RawValue = 1234;
        sample.Flags = DeviceSampleFlags.Anomaly;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory);
        var projection = new DeviceSampleCursorProjection(shape);

        projection.Project(in cursor, out var index);

        Assert.Equal(1234, samples[index].RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, samples[index].Flags);
    }

    [Fact]
    public void Project_FirstCursor_ShouldReturnZero()
    {
        var projection = new DeviceSampleCursorProjection(Shape);
        var cursor = new DeviceSampleCursor(0, 0, 0, 0, 0);

        projection.Project(in cursor, out var projectedCursor);

        Assert.Equal(0, projectedCursor);
    }

    [Fact]
    public void Project_LastCursor_ShouldReturnLastIndex()
    {
        var projection = new DeviceSampleCursorProjection(Shape);

        var cursor = new DeviceSampleCursor(Shape.DeviceCount - 1, Shape.FrameCount - 1, Shape.ChannelCount - 1, Shape.RowCount - 1, Shape.ColumnCount - 1);

        projection.Project(in cursor, out var projectedCursor);

        Assert.Equal(Shape.TotalSampleCount - 1, projectedCursor);
    }

    [Fact]
    public void Project_KnownCursor_ShouldReturnExpectedIndex()
    {
        var projection = new DeviceSampleCursorProjection(Shape);

        var cursor = new DeviceSampleCursor(2, 3, 1, 5, 7);

        projection.Project(in cursor, out var projectedCursor);

        Assert.Equal(18587, projectedCursor);
    }

    [Fact]
    public void ReverseProject_KnownIndex_ShouldReturnExpectedCursor()
    {
        var projection = new DeviceSampleCursorProjection(Shape);

        var projectedCursor = 18587;

        projection.ReverseProject(in projectedCursor, out var cursor);

        Assert.Equal(2, cursor.Device);
        Assert.Equal(3, cursor.Frame);
        Assert.Equal(1, cursor.Channel);
        Assert.Equal(5, cursor.Row);
        Assert.Equal(7, cursor.Column);
    }

    [Fact]
    public void Project_ThenReverseProject_ShouldReturnOriginalCursor_ForAllValidCursors()
    {
        var projection = new DeviceSampleCursorProjection(Shape);

        for (var device = 0; device < Shape.DeviceCount; device++)
        for (var frame = 0; frame < Shape.FrameCount; frame++)
        for (var channel = 0; channel < Shape.ChannelCount; channel++)
        for (var row = 0; row < Shape.RowCount; row++)
        for (var column = 0; column < Shape.ColumnCount; column++)
        {
            var cursor = new DeviceSampleCursor(device, frame, channel, row, column);

            projection.Project(in cursor, out var projectedCursor);
            projection.ReverseProject(in projectedCursor, out var reversedCursor);

            Assert.Equal(cursor.Device, reversedCursor.Device);
            Assert.Equal(cursor.Frame, reversedCursor.Frame);
            Assert.Equal(cursor.Channel, reversedCursor.Channel);
            Assert.Equal(cursor.Row, reversedCursor.Row);
            Assert.Equal(cursor.Column, reversedCursor.Column);
        }
    }

    [Fact]
    public void ReverseProject_ThenProject_ShouldReturnOriginalIndex_ForAllValidIndexes()
    {
        var projection = new DeviceSampleCursorProjection(Shape);

        for (var projectedCursor = 0; projectedCursor < Shape.TotalSampleCount; projectedCursor++)
        {
            projection.ReverseProject(in projectedCursor, out var cursor);
            projection.Project(in cursor, out var reversedProjectedCursor);

            Assert.Equal(projectedCursor, reversedProjectedCursor);
        }
    }
}
