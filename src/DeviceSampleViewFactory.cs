// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

namespace Fluentsoft.Ref.MultiDeviceInspection.Demo;

public static class DeviceSampleViewFactory
{
    extension(DeviceSampleSource source)
    {
        public DevicePointFrameWindow GetPointFrameWindow(ControllerMemoryShape shape, int device, int frame, MeasurementChannel channel, int row, int column)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(frame, 0);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(frame, shape.FrameCount - 1);

            var previousCursor = new DeviceSampleCursor(device, frame - 1, (int)channel, row, column);
            var currentCursor = new DeviceSampleCursor(device, frame, (int)channel, row, column);
            var nextCursor = new DeviceSampleCursor(device, frame + 1, (int)channel, row, column);

            return new DevicePointFrameWindow(ref source.GetReference(in previousCursor), ref source.GetReference(in currentCursor), ref source.GetReference(in nextCursor));
        }

        public DeviceFrameChannelMatrixSource CreateFrameChannelMatrixSource(int device, int frame, MeasurementChannel channel)
        {
            var projection = new DeviceFrameChannelMatrixProjection(device, frame, (int)channel);

            return new DeviceFrameChannelMatrixSource(source, projection);
        }

        public CrossDeviceRowMatrixSource CreateCrossDeviceRowMatrixSource(int frame, MeasurementChannel channel, int row)
        {
            var projection = new CrossDeviceRowMatrixProjection(frame, (int)channel, row);

            return new CrossDeviceRowMatrixSource(source, projection);
        }

        public CrossDeviceTimeMatrixSource CreateCrossDeviceTimeMatrixSource(MeasurementChannel channel, int row, int column)
        {
            var projection = new CrossDeviceTimeMatrixProjection((int)channel, row, column);

            return new CrossDeviceTimeMatrixSource(source, projection);
        }

        public DeviceFrameChannelMatrix CreateFrameChannelMatrix(ControllerMemoryShape shape, int device, int frame, MeasurementChannel channel)
        {
            var matrixSource = source.CreateFrameChannelMatrixSource(device, frame, channel);

            return new DeviceFrameChannelMatrix(matrixSource, new MatrixBounds(shape.RowCount, shape.ColumnCount));
        }

        public CrossDeviceRowMatrix CreateCrossDeviceRowMatrix(ControllerMemoryShape shape, int frame, MeasurementChannel channel, int row)
        {
            var matrixSource = source.CreateCrossDeviceRowMatrixSource(frame, channel, row);

            return new CrossDeviceRowMatrix(matrixSource, new MatrixBounds(shape.DeviceCount, shape.ColumnCount));
        }

        public CrossDeviceTimeMatrix CreateCrossDeviceTimeMatrix(ControllerMemoryShape shape, MeasurementChannel channel, int row, int column)
        {
            var matrixSource = source.CreateCrossDeviceTimeMatrixSource(channel, row, column);

            return new CrossDeviceTimeMatrix(matrixSource, new MatrixBounds(shape.DeviceCount, shape.FrameCount));
        }

        public DeviceFrameVolumeSource CreateDeviceFrameVolumeSource(int device, int frame)
        {
            var projection = new DeviceFrameVolumeProjection(device, frame);

            return new DeviceFrameVolumeSource(source, projection);
        }

        public DeviceSampleVolumeRange CreateDeviceFrameVolume(ControllerMemoryShape shape, int device, int frame)
        {
            var volumeSource = source.CreateDeviceFrameVolumeSource(device, frame);

            var start = new DeviceSampleVolumeCursor(0, 0, 0);

            var endExclusive = new DeviceSampleVolumeCursor(shape.ChannelCount, shape.RowCount, shape.ColumnCount);

            return new DeviceSampleVolumeRange(volumeSource, in start, in endExclusive);
        }
    }
}
