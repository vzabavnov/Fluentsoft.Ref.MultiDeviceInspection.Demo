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

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = SizeInBytes)]
public struct DeviceSample
{
    public const int SizeInBytes = 6;

    public ushort RawValue;
    public ushort Baseline;
    public byte Confidence;
    public DeviceSampleFlags Flags;

    public readonly int Delta => RawValue - Baseline;

    public readonly bool HasFlag(DeviceSampleFlags flag)
    {
        return (Flags & flag) == flag;
    }

    public void AddFlag(DeviceSampleFlags flag)
    {
        Flags |= flag;
    }

    public void RemoveFlag(DeviceSampleFlags flag)
    {
        Flags &= ~flag;
    }
}