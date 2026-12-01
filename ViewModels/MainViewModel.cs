using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using WpfUsbCameraMVVM.Commands;
using WpfUsbCameraMVVM.Models;
using WpfUsbCameraMVVM.Services;

namespace WpfUsbCameraMVVM.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged, IDisposable
{
    private readonly ICameraService _cameraService;
    private readonly IPhotoSaveService _photoSaveService;
    private readonly DispatcherTimer _previewTimer;

    private CameraDevice? _selectedCamera;
    private BitmapSource? _previewImage;
    private BitmapSource? _capturedImage;
    private string _status = "Click Detect to find USB cameras.";
    private bool _isRunning;

    public MainViewModel(ICameraService cameraService, IPhotoSaveService photoSaveService)
    {
        _cameraService = cameraService;
        _photoSaveService = photoSaveService;

        DetectCommand = new RelayCommand(DetectCameras, () => !IsRunning);
        StartCommand = new RelayCommand(StartCamera,
            () => !IsRunning && SelectedCamera != null);
        StopCommand = new RelayCommand(StopCamera, () => IsRunning);
        CaptureCommand = new RelayCommand(CapturePhoto, () => IsRunning && PreviewImage != null);
        SaveCommand = new RelayCommand(SavePhoto, () => CapturedImage != null);

        _previewTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(40)
        };
        _previewTimer.Tick += PreviewTimer_Tick;
    }

    public ObservableCollection<CameraDevice> Cameras { get; } = new();

    public CameraDevice? SelectedCamera
    {
        get => _selectedCamera;
        set
        {
            if (_selectedCamera == value) return;
            _selectedCamera = value;
            OnPropertyChanged();
            RefreshCommands();
        }
    }

    public BitmapSource? PreviewImage
    {
        get => _previewImage;
        private set
        {
            _previewImage = value;
            OnPropertyChanged();
            (CaptureCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }

    public BitmapSource? CapturedImage
    {
        get => _capturedImage;
        private set
        {
            _capturedImage = value;
            OnPropertyChanged();
            (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }

    public string Status
    {
        get => _status;
        private set { _status = value; OnPropertyChanged(); }
    }

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            _isRunning = value;
            OnPropertyChanged();
            RefreshCommands();
        }
    }

    public ICommand DetectCommand { get; }
    public ICommand StartCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand CaptureCommand { get; }
    public ICommand SaveCommand { get; }

    private void DetectCameras()
    {
        try
        {
            Status = "Detecting camera devices...";
            Cameras.Clear();

            foreach (var device in _cameraService.FindCameras())
                Cameras.Add(device);

            SelectedCamera = Cameras.FirstOrDefault();
            Status = Cameras.Count == 0
                ? "No camera found. Check USB connection and Windows camera permissions."
                : $"Found {Cameras.Count} camera(s). Select your USB camera and click Start.";
        }
        catch (Exception ex)
        {
            Status = $"Camera detection failed: {ex.Message}";
        }
    }

    private void StartCamera()
    {
        if (SelectedCamera == null) return;

        try
        {
            if (!_cameraService.Start(SelectedCamera.Index))
            {
                Status = "Could not open this camera. Close apps using it and try again.";
                return;
            }

            CapturedImage = null;
            PreviewImage = null;
            IsRunning = true;
            _previewTimer.Start();
            Status = $"{SelectedCamera.DisplayName} is running.";
        }
        catch (Exception ex)
        {
            _cameraService.Stop();
            Status = $"Unable to start camera: {ex.Message}";
        }
    }

    private void PreviewTimer_Tick(object? sender, EventArgs e)
    {
        try
        {
            var frame = _cameraService.GetFrame();
            if (frame != null)
                PreviewImage = frame;
        }
        catch (Exception ex)
        {
            StopCamera();
            Status = $"Camera preview failed: {ex.Message}";
        }
    }

    private void CapturePhoto()
    {
        if (PreviewImage == null) return;
        CapturedImage = PreviewImage;
        Status = "Photo captured. Click Save Photo to store it.";
    }

    private void SavePhoto()
    {
        if (CapturedImage == null) return;
        try
        {
            Status = _photoSaveService.Save(CapturedImage)
                ? "Photo saved successfully."
                : "Save cancelled.";
        }
        catch (Exception ex)
        {
            Status = $"Could not save photo: {ex.Message}";
        }
    }

    private void StopCamera()
    {
        _previewTimer.Stop();
        _cameraService.Stop();
        IsRunning = false;
        PreviewImage = null;
        Status = "Camera stopped.";
    }

    private void RefreshCommands()
    {
        (DetectCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (StartCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (StopCommand as RelayCommand)?.RaiseCanExecuteChanged();
        (CaptureCommand as RelayCommand)?.RaiseCanExecuteChanged();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public void Dispose()
    {
        _previewTimer.Stop();
        _cameraService.Dispose();
    }
}
