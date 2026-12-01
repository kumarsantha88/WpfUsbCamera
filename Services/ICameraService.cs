using System.Windows.Media.Imaging;
using WpfUsbCameraMVVM.Models;

namespace WpfUsbCameraMVVM.Services;

public interface ICameraService : IDisposable
{
    IReadOnlyList<CameraDevice> FindCameras(int maximumIndex = 10);
    bool Start(int cameraIndex);
    BitmapSource? GetFrame();
    void Stop();
}
