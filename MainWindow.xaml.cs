using System.Windows;
using WpfUsbCameraMVVM.Services;
using WpfUsbCameraMVVM.ViewModels;

namespace WpfUsbCameraMVVM;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = new MainViewModel(
            new CameraService(),
            new PhotoSaveService());

        DataContext = _viewModel;
        Closing += (_, _) => _viewModel.Dispose();
    }
}
