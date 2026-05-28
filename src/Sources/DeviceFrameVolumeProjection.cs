// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly struct DeviceFrameVolumeProjection(int device, int frame) : IReversibleCursorProjection<DeviceSampleVolumeCursor, DeviceSampleCursor>
{
    public void Project(in DeviceSampleVolumeCursor cursor, out DeviceSampleCursor projectedCursor)
    {
        projectedCursor = new DeviceSampleCursor(device, frame, cursor.Layer, cursor.Row, cursor.Column);
    }

    public void ReverseProject(scoped in DeviceSampleCursor projectedCursor, out DeviceSampleVolumeCursor cursor)
    {
        cursor = new DeviceSampleVolumeCursor(projectedCursor.Channel, projectedCursor.Row, projectedCursor.Column);
    }
}