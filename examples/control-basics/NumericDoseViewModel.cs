using System.ComponentModel;

namespace ControlBasics;

public sealed class NumericDoseViewModel : INotifyPropertyChanged
{
    private decimal? _previewQuantity = 2m;

    public decimal? PreviewQuantity
    {
        get => _previewQuantity;
        set
        {
            if (_previewQuantity == value)
                return;
            _previewQuantity = value;
            PropertyChanged?.Invoke(this, new(nameof(PreviewQuantity)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
