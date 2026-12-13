using System.ComponentModel;

namespace DialogEdit;

// casebook:begin dialog-model
public sealed record DisplayProfile(string Name);

public sealed class MainWindowModel : INotifyPropertyChanged
{
    public DisplayProfile Profile { get; private set; } = new("Avery");
    public string ConfirmedName => Profile.Name;
    public event PropertyChangedEventHandler? PropertyChanged;

    public void Apply(DisplayProfile? accepted)
    {
        if (accepted is null || accepted == Profile) return;
        Profile = accepted;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ConfirmedName)));
    }
}

public sealed class EditNameModel(string initialName) : INotifyPropertyChanged
{
    public string Text { get; set; } = initialName;
    public string? Error { get; private set; }
    public event PropertyChangedEventHandler? PropertyChanged;

    public DisplayProfile? Confirm()
    {
        var name = Text.Trim();
        if (name.Length > 0) return new DisplayProfile(name);
        Error = "Enter a display name.";
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Error)));
        return null;
    }
}
// casebook:end dialog-model
