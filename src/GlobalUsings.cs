// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

global using Fluentsoft.System.Ref;
global using CrossDeviceRowMatrix =
    Fluentsoft.System.Ref.RefMatrix<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.CrossDeviceRowMatrixProjection>;
global using CrossDeviceRowMatrixSource =
    Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.MatrixCursor, Fluentsoft.System.Ref.RefSource<
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.CrossDeviceRowMatrixProjection>;
global using CrossDeviceTimeMatrix =
    Fluentsoft.System.Ref.RefMatrix<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.CrossDeviceTimeMatrixProjection>;
global using CrossDeviceTimeMatrixSource =
    Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.MatrixCursor, Fluentsoft.System.Ref.RefSource<
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.CrossDeviceTimeMatrixProjection>;
global using DeviceFrameChannelMatrix =
    Fluentsoft.System.Ref.RefMatrix<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameChannelMatrixProjection>;
global using DeviceFrameChannelMatrixSource =
    Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.MatrixCursor, Fluentsoft.System.Ref.RefSource<
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameChannelMatrixProjection>;
global using DeviceFrameVolumeSource =
    Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursor, Fluentsoft.System.
        Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int,
            Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameVolumeProjection>;
global using DeviceSampleEnumerator =
    Fluentsoft.System.Ref.RefEnumerator<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
        Fluentsoft.System.Ref.RefMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>,
        Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleRefEnumerable =
    Fluentsoft.System.Ref.RefEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
        Fluentsoft.System.Ref.RefMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>,
        Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleRefReadOnlyEnumerable =
    Fluentsoft.System.Ref.RefReadOnlyEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.System.Ref.RefToRefReadOnlyProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int>, int,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorDriver,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefReadOnlyMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>,
        Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleSource =
    Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>;
global using DeviceSampleValueEnumerable =
    Fluentsoft.System.Ref.ValueEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor,
        Fluentsoft.System.Ref.RefToValueProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample,
            Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int>, int,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorDriver,
        Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.ValueMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>,
        Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleVolumeEnumerator = Fluentsoft.System.Ref.RefEnumerator<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursor, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameVolumeProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleVolumeRefEnumerable = Fluentsoft.System.Ref.RefEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursor, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameVolumeProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleVolumeRefReadOnlyEnumerable = Fluentsoft.System.Ref.RefReadOnlyEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursor, Fluentsoft.System.Ref.RefToRefReadOnlyProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameVolumeProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefReadOnlyMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
global using DeviceSampleVolumeValueEnumerable = Fluentsoft.System.Ref.ValueEnumerable<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursor, Fluentsoft.System.Ref.RefToValueProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.RefSource<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.System.Ref.SpanRefProvider<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, int, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursorProjection>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor>, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleCursor, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceFrameVolumeProjection, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSampleVolumeCursorDriver, Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample, Fluentsoft.System.Ref.ValueMapperSelf<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>, Fluentsoft.System.Ref.PredicateTrue<Fluentsoft.Ref.MultiDeviceInspection.Demo.DeviceSample>>;
