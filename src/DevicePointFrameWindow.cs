// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DevicePointFrameWindow
{
    private readonly ref DeviceSample _previous;
    private readonly ref DeviceSample _current;
    private readonly ref DeviceSample _next;

    public DevicePointFrameWindow(ref DeviceSample previous, ref DeviceSample current, ref DeviceSample next)
    {
        _previous = ref previous;
        _current = ref current;
        _next = ref next;
    }

    public ref DeviceSample Previous => ref _previous;

    public ref DeviceSample Current => ref _current;

    public ref DeviceSample Next => ref _next;
}
