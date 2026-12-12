using System.ComponentModel;

namespace ControlBasics;

// casebook:begin content-model
public sealed record ContentNote(string Message);

public sealed class ContentChoiceViewModel : INotifyPropertyChanged
{
    private readonly ContentNote _first = new("Draft note");
    private readonly ContentNote _second = new("Reviewed note");

    public ContentChoiceViewModel() => Current = _first;

    public ContentNote Current { get; private set; }

    public void ShowNext()
    {
        Current = ReferenceEquals(Current, _first) ? _second : _first;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Current)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
// casebook:end content-model
