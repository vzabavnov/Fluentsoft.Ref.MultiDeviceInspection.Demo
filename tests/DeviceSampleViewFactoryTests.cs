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
using Fluentsoft.System.Ref;

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo_Tests;

public sealed class DeviceSampleViewFactoryTests
{
    [Fact]
    public void FrameChannelMatrixSource_ShouldMutateOriginalControllerMemory()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var matrixSource = DeviceSampleViewFactory.CreateFrameChannelMatrixSource(
            source,
            2,
            5,
            MeasurementChannel.Thermal);

        var matrixCursor = new MatrixCursor(
            6,
            9);

        ref var sample = ref matrixSource.GetReference(matrixCursor);

        sample.RawValue = 1234;
        sample.Confidence = 77;
        sample.Flags = DeviceSampleFlags.Anomaly;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());
        var projection = new DeviceSampleCursorProjection(shape);

        var expectedCursor = new DeviceSampleCursor(
            2,
            5,
            (int)MeasurementChannel.Thermal,
            6,
            9);

        projection.Project(in expectedCursor, out var expectedIndex);

        Assert.Equal(1234, samples[expectedIndex].RawValue);
        Assert.Equal(77, samples[expectedIndex].Confidence);
        Assert.Equal(DeviceSampleFlags.Anomaly, samples[expectedIndex].Flags);
    }

    [Fact]
    public void CrossDeviceRowMatrixSource_ShouldObserveValueWrittenThroughFrameChannelMatrixSource()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var frameChannelSource = DeviceSampleViewFactory.CreateFrameChannelMatrixSource(
            source,
            2,
            5,
            MeasurementChannel.Thermal);

        var frameChannelCursor = new MatrixCursor(
            6,
            9);

        ref var writtenSample = ref frameChannelSource.GetReference(frameChannelCursor);

        writtenSample.RawValue = 1500;
        writtenSample.Flags = DeviceSampleFlags.Anomaly;

        var crossDeviceRowSource = DeviceSampleViewFactory.CreateCrossDeviceRowMatrixSource(
            source,
            5,
            MeasurementChannel.Thermal,
            6);

        var crossDeviceCursor = new MatrixCursor(
            2,
            9);

        ref var observedSample = ref crossDeviceRowSource.GetReference(crossDeviceCursor);

        Assert.Equal(1500, observedSample.RawValue);
        Assert.Equal(DeviceSampleFlags.Anomaly, observedSample.Flags);
    }

    [Fact]
    public void CrossDeviceTimeMatrixSource_ShouldObserveValueWrittenThroughFrameChannelMatrixSource()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var frameChannelSource = DeviceSampleViewFactory.CreateFrameChannelMatrixSource(
            source,
            2,
            5,
            MeasurementChannel.Thermal);

        var frameChannelCursor = new MatrixCursor(
            6,
            9);

        ref var writtenSample = ref frameChannelSource.GetReference(frameChannelCursor);

        writtenSample.RawValue = 1777;
        writtenSample.Confidence = 33;
        writtenSample.Flags = DeviceSampleFlags.LowConfidence;

        var crossDeviceTimeSource = DeviceSampleViewFactory.CreateCrossDeviceTimeMatrixSource(
            source,
            MeasurementChannel.Thermal,
            6,
            9);

        var crossDeviceTimeCursor = new MatrixCursor(
            2,
            5);

        ref var observedSample = ref crossDeviceTimeSource.GetReference(crossDeviceTimeCursor);

        Assert.Equal(1777, observedSample.RawValue);
        Assert.Equal(33, observedSample.Confidence);
        Assert.Equal(DeviceSampleFlags.LowConfidence, observedSample.Flags);
    }

    [Fact]
    public void CrossDeviceRowMatrixSource_ShouldMapMatrixRowToDeviceAndColumnToColumn()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var crossDeviceRowSource = DeviceSampleViewFactory.CreateCrossDeviceRowMatrixSource(
            source,
            4,
            MeasurementChannel.Infrared,
            3);

        var matrixCursor = new MatrixCursor(
            1,
            11);

        ref var sample = ref crossDeviceRowSource.GetReference(matrixCursor);

        sample.RawValue = 901;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());
        var projection = new DeviceSampleCursorProjection(shape);

        var expectedCursor = new DeviceSampleCursor(
            1,
            4,
            (int)MeasurementChannel.Infrared,
            3,
            11);

        projection.Project(in expectedCursor, out var expectedIndex);

        Assert.Equal(901, samples[expectedIndex].RawValue);
    }

    [Fact]
    public void CrossDeviceTimeMatrixSource_ShouldMapMatrixRowToDeviceAndColumnToFrame()
    {
        var shape = CreateShape();
        var memory = new byte[shape.TotalByteCount];
        var source = ControllerMemorySourceFactory.Create(memory.AsSpan(), shape);

        var crossDeviceTimeSource = DeviceSampleViewFactory.CreateCrossDeviceTimeMatrixSource(
            source,
            MeasurementChannel.Visible,
            8,
            13);

        var matrixCursor = new MatrixCursor(
            3,
            6);

        ref var sample = ref crossDeviceTimeSource.GetReference(matrixCursor);

        sample.RawValue = 602;

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(memory.AsSpan());
        var projection = new DeviceSampleCursorProjection(shape);

        var expectedCursor = new DeviceSampleCursor(
            3,
            6,
            (int)MeasurementChannel.Visible,
            8,
            13);

        projection.Project(in expectedCursor, out var expectedIndex);

        Assert.Equal(602, samples[expectedIndex].RawValue);
    }

    private static ControllerMemoryShape CreateShape() =>
        new(
            4,
            8,
            4,
            12,
            20);
}
