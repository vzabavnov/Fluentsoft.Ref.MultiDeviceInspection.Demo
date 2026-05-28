// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DeviceSampleVolumeCursorDriver(scoped in DeviceSampleVolumeCursor start, scoped in DeviceSampleVolumeCursor endExclusive)
    : ICursorDriver<DeviceSampleVolumeCursor>
{
    private readonly DeviceSampleVolumeCursor _start = start;
    private readonly DeviceSampleVolumeCursor _endExclusive = endExclusive;

    public void Init(ref DeviceSampleVolumeCursor cursor)
    {
        cursor = _start;
        cursor.Column--;
    }

    public bool MoveNext(ref DeviceSampleVolumeCursor cursor)
    {
        cursor.Column++;

        if (cursor.Column < _endExclusive.Column)
        {
            return true;
        }

        cursor.Column = _start.Column;
        cursor.Row++;

        if (cursor.Row < _endExclusive.Row)
        {
            return true;
        }

        cursor.Row = _start.Row;
        cursor.Layer++;

        return cursor.Layer < _endExclusive.Layer;
    }
}
