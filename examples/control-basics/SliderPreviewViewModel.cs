using System.ComponentModel;

namespace ControlBasics;

public sealed class SliderPreviewViewModel : INotifyPropertyChanged
{
    private double _previewValue = 20;

    public double PreviewValue
    {
        get => _previewValue;
        set
        {
            if (_previewValue.Equals(value))
                return;

            _previewValue = value;
            PropertyChanged?.Invoke(this, new(nameof(PreviewValue)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
