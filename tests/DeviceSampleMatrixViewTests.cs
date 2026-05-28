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

public sealed class DeviceSampleMatrixViewTests
{
    [Fact]
    public void CreateFrameChannelMatrix_ShouldHaveExpectedSize()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        Assert.Equal(shape.RowCount, matrix.RowCount);
        Assert.Equal(shape.ColumnCount, matrix.ColumnCount);
        Assert.Equal(shape.RowCount * shape.ColumnCount, matrix.Count);
    }

    [Fact]
    public void CreateCrossDeviceRowMatrix_ShouldHaveExpectedSize()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateCrossDeviceRowMatrix(shape, 5, MeasurementChannel.Thermal, 6);

        Assert.Equal(shape.DeviceCount, matrix.RowCount);
        Assert.Equal(shape.ColumnCount, matrix.ColumnCount);
    }

    [Fact]
    public void CreateCrossDeviceTimeMatrix_ShouldHaveExpectedSize()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateCrossDeviceTimeMatrix(shape, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(shape.DeviceCount, matrix.RowCount);
        Assert.Equal(shape.FrameCount, matrix.ColumnCount);
    }

    [Fact]
    public void FrameChannelMatrixIndexer_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        matrix[6, 9].RawValue = 1234;
        matrix[6, 9].Confidence = 77;
        matrix[6, 9].Flags = DeviceSampleFlags.Anomaly;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());
        var index = GetIndex(shape, 2, 5, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(1234, samples[index].RawValue);
        Assert.Equal(77, samples[index].Confidence);
        Assert.Equal(DeviceSampleFlags.Anomaly, samples[index].Flags);
    }

    [Fact]
    public void CrossDeviceRowMatrix_ShouldObserveValueWrittenThroughFrameChannelMatrix()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var frameChannelMatrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        frameChannelMatrix[6, 9].RawValue = 1500;
        frameChannelMatrix[6, 9].Flags = DeviceSampleFlags.Anomaly;

        var crossDeviceRowMatrix = source.CreateCrossDeviceRowMatrix(shape, 5, MeasurementChannel.Thermal, 6);

        Assert.Equal(1500, crossDeviceRowMatrix[2, 9].RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, crossDeviceRowMatrix[2, 9].Flags);
    }

    [Fact]
    public void CrossDeviceTimeMatrix_ShouldObserveValueWrittenThroughFrameChannelMatrix()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var frameChannelMatrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        frameChannelMatrix[6, 9].RawValue = 1777;
        frameChannelMatrix[6, 9].Confidence = 33;
        frameChannelMatrix[6, 9].Flags = DeviceSampleFlags.LowConfidence;

        var crossDeviceTimeMatrix = source.CreateCrossDeviceTimeMatrix(shape, MeasurementChannel.Thermal, 6, 9);

        Assert.Equal(1777, crossDeviceTimeMatrix[2, 5].RawValue);
        Assert.Equal(33, crossDeviceTimeMatrix[2, 5].Confidence);
        Assert.Equal(DeviceSampleFlags.LowConfidence, crossDeviceTimeMatrix[2, 5].Flags);
    }

    [Fact]
    public void MatrixAsRefEnumerable_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 1, 3, MeasurementChannel.Infrared);

        foreach (ref var sample in matrix.AsRefEnumerable())
        {
            sample.Flags = DeviceSampleFlags.Reviewed;
            sample.Confidence = 88;
        }

        var crossDeviceRowMatrix = source.CreateCrossDeviceRowMatrix(shape, 3, MeasurementChannel.Infrared, 4);

        for (var column = 0; column < shape.ColumnCount; column++)
        {
            Assert.Equal(DeviceSampleFlags.Reviewed, crossDeviceRowMatrix[1, column].Flags);
            Assert.Equal(88, crossDeviceRowMatrix[1, column].Confidence);
        }
    }

    [Fact]
    public void SubMatrix_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 2, 5, MeasurementChannel.Thermal);

        var region = matrix.GetSubMatrix(5, 8, 3, 4);

        region[1, 1].RawValue = 2200;
        region[1, 1].Flags = DeviceSampleFlags.DeviceDrift;

        var crossDeviceRowMatrix = source.CreateCrossDeviceRowMatrix(shape, 5, MeasurementChannel.Thermal, 6);

        Assert.Equal(2200, crossDeviceRowMatrix[2, 9].RawValue);
        Assert.Equal(DeviceSampleFlags.DeviceDrift, crossDeviceRowMatrix[2, 9].Flags);
    }

    [Fact]
    public void MatrixGetRow_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 3, 4, MeasurementChannel.Visible);

        var row = matrix.GetRow(7);

        row[0, 11].RawValue = 311;
        row[0, 11].Flags = DeviceSampleFlags.Reviewed;

        var crossDeviceRowMatrix = source.CreateCrossDeviceRowMatrix(shape, 4, MeasurementChannel.Visible, 7);

        Assert.Equal(311, crossDeviceRowMatrix[3, 11].RawValue);
        Assert.Equal(DeviceSampleFlags.Reviewed, crossDeviceRowMatrix[3, 11].Flags);
    }

    [Fact]
    public void MatrixGetColumn_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrix = source.CreateFrameChannelMatrix(shape, 0, 2, MeasurementChannel.Acoustic);

        var column = matrix.GetColumn(13);

        column[8, 0].RawValue = 913;
        column[8, 0].Flags = DeviceSampleFlags.Anomaly;

        var crossDeviceTimeMatrix = source.CreateCrossDeviceTimeMatrix(shape, MeasurementChannel.Acoustic, 8, 13);

        Assert.Equal(913, crossDeviceTimeMatrix[0, 2].RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, crossDeviceTimeMatrix[0, 2].Flags);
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
