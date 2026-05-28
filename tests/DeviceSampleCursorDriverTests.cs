// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

using Fluentsoft.Ref.MultiDeviceInspection.Demo;

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo_Tests;

public sealed class DeviceSampleCursorDriverTests
{
    [Fact]
    public void Driver_ShouldVisitAllCursors()
    {
        var shape = new ControllerMemoryShape(2, 3, 2, 2, 4);

        var start = new DeviceSampleCursor(0, 0, 0, 0, 0);

        var endExclusive = new DeviceSampleCursor(shape.DeviceCount, shape.FrameCount, shape.ChannelCount, shape.RowCount, shape.ColumnCount);

        var driver = new DeviceSampleCursorDriver(in start, in endExclusive);

        var cursor = default(DeviceSampleCursor);

        driver.Init(ref cursor);

        var count = 0;

        while (driver.MoveNext(ref cursor))
        {
            count++;
        }

        Assert.Equal(shape.TotalSampleCount, count);
    }

    [Fact]
    public void Driver_WithProjection_ShouldProduceSequentialIndexes()
    {
        var shape = new ControllerMemoryShape(2, 3, 2, 2, 4);

        var start = new DeviceSampleCursor(0, 0, 0, 0, 0);

        var endExclusive = new DeviceSampleCursor(shape.DeviceCount, shape.FrameCount, shape.ChannelCount, shape.RowCount, shape.ColumnCount);

        var driver = new DeviceSampleCursorDriver(in start, in endExclusive);

        var projection = new DeviceSampleCursorProjection(shape);

        var cursor = default(DeviceSampleCursor);
        driver.Init(ref cursor);

        var expectedIndex = 0;

        while (driver.MoveNext(ref cursor))
        {
            projection.Project(in cursor, out var projectedCursor);

            Assert.Equal(expectedIndex, projectedCursor);

            expectedIndex++;
        }

        Assert.Equal(shape.TotalSampleCount, expectedIndex);
    }

    [Fact]
    public void Driver_ShouldStartFromFirstCursor()
    {
        var start = new DeviceSampleCursor(1, 2, 1, 3, 4);

        var endExclusive = new DeviceSampleCursor(2, 3, 2, 4, 6);

        var driver = new DeviceSampleCursorDriver(in start, in endExclusive);

        var cursor = default(DeviceSampleCursor);
        driver.Init(ref cursor);

        Assert.True(driver.MoveNext(ref cursor));

        AssertCursorEqual(start, cursor);
    }

    [Fact]
    public void Driver_ShouldEnumerateOnlySelectedDevice()
    {
        var shape = new ControllerMemoryShape(4, 3, 2, 2, 4);

        var start = new DeviceSampleCursor(2, 0, 0, 0, 0);

        var endExclusive = new DeviceSampleCursor(3, shape.FrameCount, shape.ChannelCount, shape.RowCount, shape.ColumnCount);

        var driver = new DeviceSampleCursorDriver(in start, in endExclusive);

        var cursor = default(DeviceSampleCursor);
        driver.Init(ref cursor);

        var count = 0;

        while (driver.MoveNext(ref cursor))
        {
            Assert.Equal(2, cursor.Device);
            count++;
        }

        Assert.Equal(
            shape.FrameCount * shape.ChannelCount * shape.RowCount * shape.ColumnCount,
            count);
    }

    [Fact]
    public void Driver_ShouldEnumerateSelectedRegion()
    {
        var start = new DeviceSampleCursor(1, 2, 1, 3, 4);

        var endExclusive = new DeviceSampleCursor(2, 3, 2, 6, 9);

        var driver = new DeviceSampleCursorDriver(in start, in endExclusive);

        var cursor = default(DeviceSampleCursor);
        driver.Init(ref cursor);

        var count = 0;

        while (driver.MoveNext(ref cursor))
        {
            Assert.Equal(1, cursor.Device);
            Assert.Equal(2, cursor.Frame);
            Assert.Equal(1, cursor.Channel);

            Assert.InRange(cursor.Row, 3, 5);
            Assert.InRange(cursor.Column, 4, 8);

            count++;
        }

        Assert.Equal(3 * 5, count);
    }

    [Fact]
    public void Driver_AfterLastCursor_ShouldReturnFalse()
    {
        var start = new DeviceSampleCursor(0, 0, 0, 0, 0);
        var endExclusive = new DeviceSampleCursor(1, 1, 1, 1, 2);

        var driver = new DeviceSampleCursorDriver(
            in start,
            in endExclusive);

        var cursor = default(DeviceSampleCursor);
        driver.Init(ref cursor);

        Assert.True(driver.MoveNext(ref cursor));
        AssertCursorEqual(new DeviceSampleCursor(0, 0, 0, 0, 0), cursor);

        Assert.True(driver.MoveNext(ref cursor));
        AssertCursorEqual(new DeviceSampleCursor(0, 0, 0, 0, 1), cursor);

        Assert.False(driver.MoveNext(ref cursor));
    }

    private static void AssertCursorEqual(
        DeviceSampleCursor expected,
        DeviceSampleCursor actual)
    {
        Assert.Equal(expected.Device, actual.Device);
        Assert.Equal(expected.Frame, actual.Frame);
        Assert.Equal(expected.Channel, actual.Channel);
        Assert.Equal(expected.Row, actual.Row);
        Assert.Equal(expected.Column, actual.Column);
    }
}
