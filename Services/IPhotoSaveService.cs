using System.Windows.Media.Imaging;

namespace WpfUsbCameraMVVM.Services;

public interface IPhotoSaveService
{
    bool Save(BitmapSource image);
}
