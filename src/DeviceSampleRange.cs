// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly ref struct DeviceSampleRange(DeviceSampleSource source, scoped in DeviceSampleCursor start, scoped in DeviceSampleCursor endExclusive)
{
    private readonly DeviceSampleSource _source = source;
    private readonly DeviceSampleCursorDriver _driver = new(in start, in endExclusive);

    internal DeviceSampleSource Source => _source;

    public DeviceSampleEnumerator GetEnumerator() => _source.GetEnumerator(_driver);

    public DeviceSampleRefEnumerable AsRefEnumerable() => _source.AsRefEnumerable(_driver);

    public DeviceSampleValueEnumerable AsValueEnumerable() => _source.AsValueEnumerable(_driver);

    public DeviceSampleRefReadOnlyEnumerable AsRefReadOnlyEnumerable() => _source.AsReadOnlyEnumerable(_driver);
}
