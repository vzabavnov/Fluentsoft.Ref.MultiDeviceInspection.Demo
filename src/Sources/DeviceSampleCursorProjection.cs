// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly struct DeviceSampleCursorProjection(ControllerMemoryShape shape) : IReversibleCursorProjection<DeviceSampleCursor, int>
{
    public void Project(in DeviceSampleCursor cursor, out int projectedCursor)
    {
        projectedCursor = checked(
            (((cursor.Device * shape.FrameCount + cursor.Frame) * shape.ChannelCount + cursor.Channel) *
                shape.RowCount + cursor.Row)
            * shape.ColumnCount + cursor.Column);
    }

    public void ReverseProject(scoped in int projectedCursor, out DeviceSampleCursor cursor)
    {
        var column = projectedCursor % shape.ColumnCount;
        var index = projectedCursor / shape.ColumnCount;

        var row = index % shape.RowCount;
        index /= shape.RowCount;

        var channel = index % shape.ChannelCount;
        index /= shape.ChannelCount;

        var frame = index % shape.FrameCount;
        index /= shape.FrameCount;

        var device = index;
        cursor = new DeviceSampleCursor(device, frame, channel, row, column);
    }
}
