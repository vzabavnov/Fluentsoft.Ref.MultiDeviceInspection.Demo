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

public static class ControllerMemorySourceFactory
{
    public static DeviceSampleSource Create(Span<byte> controllerMemory, ControllerMemoryShape shape)
    {
        if (controllerMemory.Length != shape.TotalByteCount)
        {
            throw new ArgumentException("Controller memory size does not match the expected shape.", nameof(controllerMemory));
        }

        var samples = MemoryMarshal.Cast<byte, DeviceSample>(controllerMemory);

        var provider = new SpanRefProvider<DeviceSample>(samples);
        var projection = new DeviceSampleCursorProjection(shape);

        return new DeviceSampleSource(provider, projection);
    }

    public static DeviceSampleRange CreateFull(Span<byte> controllerMemory, ControllerMemoryShape shape)
    {
        var source = Create(controllerMemory, shape);

        var start = new DeviceSampleCursor(0, 0, 0, 0, 0);

        var endExclusive = new DeviceSampleCursor(shape.DeviceCount, shape.FrameCount, shape.ChannelCount, shape.RowCount, shape.ColumnCount);

        return new DeviceSampleRange(source, in start, in endExclusive);
    }
}
