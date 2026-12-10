using System.ComponentModel;

namespace ControlBasics;

public sealed class NameViewModel : INotifyPropertyChanged
{
    private string? _name = "Guest";

    public string? Name
    {
        get => _name;
        set
        {
            if (_name == value)
                return;

            _name = value;
            PropertyChanged?.Invoke(this, new(nameof(Name)));
            PropertyChanged?.Invoke(this, new(nameof(Greeting)));
        }
    }

    public string Greeting => string.IsNullOrWhiteSpace(Name)
        ? "Enter a name"
        : $"Hello, {Name.Trim()}!";

    public event PropertyChangedEventHandler? PropertyChanged;
}
