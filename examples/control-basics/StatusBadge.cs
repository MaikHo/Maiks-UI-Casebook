using Avalonia;
using Avalonia.Controls.Primitives;

namespace ControlBasics;

public sealed class StatusBadge : TemplatedControl
{
    // casebook:begin property-declarations
    public static readonly StyledProperty<string> CaptionProperty =
        AvaloniaProperty.Register<StatusBadge, string>(nameof(Caption), "Ready");

    public string Caption
    {
        get => GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    public static readonly DirectProperty<StatusBadge, int> CaptionLengthProperty =
        AvaloniaProperty.RegisterDirect<StatusBadge, int>(
            nameof(CaptionLength), badge => badge.CaptionLength);

    private int _captionLength = "Ready".Length;
    public int CaptionLength => _captionLength;
    // casebook:end property-declarations

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CaptionProperty)
            SetAndRaise(CaptionLengthProperty, ref _captionLength, Caption?.Length ?? 0);
    }
}
