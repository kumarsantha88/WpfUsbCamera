using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;

namespace WpfUsbCameraMVVM.Services;

public sealed class PhotoSaveService : IPhotoSaveService
{
    public bool Save(BitmapSource image)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Save captured photo",
            Filter = "JPEG Image (*.jpg)|*.jpg|PNG Image (*.png)|*.png",
            FileName = $"USB_Camera_{DateTime.Now:yyyyMMdd_HHmmss}.jpg",
            DefaultExt = ".jpg",
            AddExtension = true
        };

        if (dialog.ShowDialog() != true)
            return false;

        BitmapEncoder encoder = Path.GetExtension(dialog.FileName)
            .Equals(".png", StringComparison.OrdinalIgnoreCase)
            ? new PngBitmapEncoder()
            : new JpegBitmapEncoder { QualityLevel = 90 };

        encoder.Frames.Add(BitmapFrame.Create(image));
        using var stream = File.Create(dialog.FileName);
        encoder.Save(stream);
        return true;
    }
}
