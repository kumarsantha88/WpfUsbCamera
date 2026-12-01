namespace WpfUsbCameraMVVM.Models;

public sealed class CameraDevice
{
    public int Index { get; init; }
    public string DisplayName => $"Camera {Index}";
    public override string ToString() => DisplayName;
}
