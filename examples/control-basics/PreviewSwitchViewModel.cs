using System.ComponentModel;

namespace ControlBasics;

public sealed class PreviewSwitchViewModel : INotifyPropertyChanged
{
    private bool _previewEnabled;

    public bool PreviewEnabled
    {
        get => _previewEnabled;
        set
        {
            if (_previewEnabled == value)
                return;
            _previewEnabled = value;
            PropertyChanged?.Invoke(this, new(nameof(PreviewEnabled)));
            PropertyChanged?.Invoke(this, new(nameof(Status)));
        }
    }

    public string Status => PreviewEnabled ? "Preview enabled in this window" : "Preview disabled in this window";

    public event PropertyChangedEventHandler? PropertyChanged;
}
