# USB Camera WPF MVVM (.NET 8)

A small WPF application that detects built-in/USB cameras, previews video, captures a still image, and saves JPG/PNG.

## Requirements
- Windows 10/11
- Visual Studio 2022 with .NET desktop development workload
- .NET 8 SDK
- USB webcam (or built-in webcam)

## Run
1. Extract the ZIP.
2. Open `WpfUsbCameraMVVM.csproj` in Visual Studio 2022.
3. Restore NuGet packages.
4. Build and press F5.
5. Click Detect, select the USB camera, click Start.
6. Click Capture Photo, then Save Photo.

## Architecture
- Models/CameraDevice.cs: camera selection model
- Services/ICameraService.cs and CameraService.cs: OpenCvSharp camera access
- Services/IPhotoSaveService.cs and PhotoSaveService.cs: save dialog and image encoding
- ViewModels/MainViewModel.cs: UI state, commands, preview timer, workflow
- Commands/RelayCommand.cs: ICommand implementation
- MainWindow.xaml: view and bindings

## USB camera notes
- The code probes indexes 0 through 9. Windows/OpenCV camera indexes are not guaranteed to map to a particular physical device. Select the index that shows the expected camera.
- DirectShow is attempted first; Media Foundation is used as a fallback when opening the selected index.
- If a USB camera is not found, check Windows Settings > Privacy & security > Camera and enable camera access for desktop apps.
- Close Teams, Zoom, browsers, or the Windows Camera app if they are using the device.
- Some cameras need their manufacturer's driver.
- The sample reads frames on the WPF DispatcherTimer for simplicity. For a production app, move frame acquisition to a background task and marshal only UI updates to the dispatcher.
