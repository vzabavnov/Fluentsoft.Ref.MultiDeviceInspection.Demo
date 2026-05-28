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

internal static class ControllerMemorySimulator
{
    public static byte[] CreateControllerMemory(ControllerMemoryShape shape)
    {
        var memory = new byte[shape.TotalByteCount];

        Fill(memory.AsSpan(), shape);

        return memory;
    }

    private static void Fill(Span<byte> controllerMemory, ControllerMemoryShape shape)
    {
        if (controllerMemory.Length != shape.TotalByteCount)
        {
            throw new ArgumentException("Controller memory size does not match the expected shape.", nameof(controllerMemory));
        }

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(controllerMemory);
        var projection = new DeviceSampleCursorProjection(shape);

        for (var device = 0; device < shape.DeviceCount; device++)
        for (var frame = 0; frame < shape.FrameCount; frame++)
        for (var channel = 0; channel < shape.ChannelCount; channel++)
        for (var row = 0; row < shape.RowCount; row++)
        for (var column = 0; column < shape.ColumnCount; column++)
        {
            var baseline = (ushort)(900 + channel * 40 + row * 3 + column);
            var rawValue = (ushort)(baseline + device * 4 + frame * 2);
            var confidence = (byte)(92 - device * 3);

            var cursor = new DeviceSampleCursor(device, frame, channel, row, column);

            projection.Project(in cursor, out var index);

            samples[index] = new DeviceSample { RawValue = rawValue, Baseline = baseline, Confidence = confidence, Flags = DeviceSampleFlags.None };
        }

        InjectThermalSpike(samples, shape);
        InjectLowConfidenceRegion(samples, shape);
    }

    private static void InjectThermalSpike(Span<DeviceSample> samples, ControllerMemoryShape shape)
    {
        SetRawValue(samples,
            shape,
            2,
            4,
            MeasurementChannel.Thermal,
            6,
            9,
            1010,
            91);

        SetRawValue(samples,
            shape,
            2,
            5,
            MeasurementChannel.Thermal,
            6,
            9,
            1800,
            93);

        SetRawValue(samples,
            shape,
            2,
            6,
            MeasurementChannel.Thermal,
            6,
            9,
            1025,
            90);
    }

    private static void InjectLowConfidenceRegion(Span<DeviceSample> samples, ControllerMemoryShape shape)
    {
        SetRawValue(samples,
            shape,
            2,
            5,
            MeasurementChannel.Thermal,
            5,
            8,
            1130,
            28);

        SetRawValue(samples,
            shape,
            2,
            5,
            MeasurementChannel.Thermal,
            7,
            10,
            1120,
            31);
    }

    private static void SetRawValue(
        Span<DeviceSample> samples,
        ControllerMemoryShape shape,
        int device,
        int frame,
        MeasurementChannel channel,
        int row,
        int column,
        ushort rawValue,
        byte confidence)
    {
        var projection = new DeviceSampleCursorProjection(shape);

        var cursor = new DeviceSampleCursor(device, frame, (int)channel, row, column);

        projection.Project(in cursor, out var index);

        samples[index].RawValue = rawValue;
        samples[index].Confidence = confidence;
    }
}
