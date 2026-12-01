using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using System.Windows.Media.Imaging;
using WpfUsbCameraMVVM.Models;

namespace WpfUsbCameraMVVM.Services;

public sealed class CameraService : ICameraService
{
    private VideoCapture? _capture;

    public IReadOnlyList<CameraDevice> FindCameras(int maximumIndex = 10)
    {
        var devices = new List<CameraDevice>();

        // USB webcam and built-in camera are both exposed as camera indexes.
        for (int index = 0; index < maximumIndex; index++)
        {
            using var probe = new VideoCapture(index, VideoCaptureAPIs.DSHOW);
            if (probe.IsOpened())
                devices.Add(new CameraDevice { Index = index });
        }

        return devices;
    }

    public bool Start(int cameraIndex)
    {
        Stop();

        // DirectShow works with many Windows USB webcams.
        _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);

        // If DSHOW fails for your camera, try VideoCaptureAPIs.MSMF.
        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.MSMF);
        }

        if (!_capture.IsOpened())
        {
            Stop();
            return false;
        }

        _capture.FrameWidth = 1280;
        _capture.FrameHeight = 720;
        return true;
    }

    public BitmapSource? GetFrame()
    {
        if (_capture?.IsOpened() != true)
            return null;

        using var frame = new Mat();
        if (!_capture.Read(frame) || frame.Empty())
            return null;

        var bitmap = BitmapSourceConverter.ToBitmapSource(frame);
        bitmap.Freeze();
        return bitmap;
    }

    public void Stop()
    {
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
    }

    public void Dispose() => Stop();
}
