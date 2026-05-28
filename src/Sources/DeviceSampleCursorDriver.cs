// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DeviceSampleCursorDriver(scoped in DeviceSampleCursor start, scoped in DeviceSampleCursor endExclusive) : ICursorDriver<DeviceSampleCursor>
{
    private readonly DeviceSampleCursor _start = start;
    private readonly DeviceSampleCursor _endExclusive = endExclusive;

    public void Init(ref DeviceSampleCursor cursor)
    {
        cursor = _start;
        cursor.Column--;
    }

    public bool MoveNext(ref DeviceSampleCursor cursor)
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
        cursor.Channel++;

        if (cursor.Channel < _endExclusive.Channel)
        {
            return true;
        }

        cursor.Channel = _start.Channel;
        cursor.Frame++;

        if (cursor.Frame < _endExclusive.Frame)
        {
            return true;
        }

        cursor.Frame = _start.Frame;
        cursor.Device++;

        return cursor.Device < _endExclusive.Device;
    }
}
