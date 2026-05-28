// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public readonly struct ControllerMemoryShape
{
    public ControllerMemoryShape(int deviceCount, int frameCount, int channelCount, int rowCount, int columnCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(deviceCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(frameCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(channelCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rowCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columnCount);

        DeviceCount = deviceCount;
        FrameCount = frameCount;
        ChannelCount = channelCount;
        RowCount = rowCount;
        ColumnCount = columnCount;
    }

    public int DeviceCount { get; }

    public int FrameCount { get; }

    public int ChannelCount { get; }

    public int RowCount { get; }

    public int ColumnCount { get; }

    public int SamplesPerFrame => checked(ChannelCount * RowCount * ColumnCount);

    public int SamplesPerDevice => checked(FrameCount * SamplesPerFrame);

    public int TotalSampleCount => checked(DeviceCount * SamplesPerDevice);

    public int TotalByteCount => checked(TotalSampleCount * DeviceSample.SizeInBytes);
}
