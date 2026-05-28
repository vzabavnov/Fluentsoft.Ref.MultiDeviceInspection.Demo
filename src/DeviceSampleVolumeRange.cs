// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DeviceSampleVolumeRange(
    DeviceFrameVolumeSource source,
    scoped in DeviceSampleVolumeCursor start,
    scoped in DeviceSampleVolumeCursor endExclusive)
{
    private readonly DeviceFrameVolumeSource _source = source;
    private readonly DeviceSampleVolumeCursorDriver _driver = new(in start, in endExclusive);

    public DeviceSampleVolumeEnumerator GetEnumerator() => _source.GetEnumerator(_driver);

    public DeviceSampleVolumeRefEnumerable AsRefEnumerable() => _source.AsRefEnumerable(_driver);

    public DeviceSampleVolumeValueEnumerable AsValueEnumerable() => _source.AsValueEnumerable(_driver);

    public DeviceSampleVolumeRefReadOnlyEnumerable AsRefReadOnlyEnumerable() => _source.AsReadOnlyEnumerable(_driver);
}
