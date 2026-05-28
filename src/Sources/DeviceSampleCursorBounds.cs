// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DeviceSampleCursorBounds : ICursorBoundsSupport<DeviceSampleCursor>
{
    private readonly ref ControllerMemoryShape _shape;

    public DeviceSampleCursorBounds(ref ControllerMemoryShape shape)
    {
        _shape = ref shape;
    }

    public DeviceSampleCursor Start => new(0, 0, 0, 0, 0);

    public DeviceSampleCursor EndExclusive => new(_shape.DeviceCount, _shape.FrameCount, _shape.ChannelCount, _shape.RowCount, _shape.ColumnCount);

    public void GetCursorBounds(out DeviceSampleCursor start, out DeviceSampleCursor endExclusive)
    {
        start = Start;
        endExclusive = EndExclusive;
    }
}
