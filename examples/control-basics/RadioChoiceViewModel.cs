using System.ComponentModel;

namespace ControlBasics;

public enum PreviewDensity
{
    Compact,
    Detailed
}

public sealed class RadioChoiceViewModel : INotifyPropertyChanged
{
    private PreviewDensity density = PreviewDensity.Compact;

    public PreviewDensity Density
    {
        get => density;
        set
        {
            if (density == value)
                return;

            density = value;
            PropertyChanged?.Invoke(this, new(nameof(Density)));
            PropertyChanged?.Invoke(this, new(nameof(IsCompact)));
            PropertyChanged?.Invoke(this, new(nameof(IsDetailed)));
        }
    }

    public bool IsCompact
    {
        get => Density == PreviewDensity.Compact;
        set { if (value) Density = PreviewDensity.Compact; }
    }

    public bool IsDetailed
    {
        get => Density == PreviewDensity.Detailed;
        set { if (value) Density = PreviewDensity.Detailed; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
