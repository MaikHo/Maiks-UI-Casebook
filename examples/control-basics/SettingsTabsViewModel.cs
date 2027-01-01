using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ControlBasics;

// casebook:begin page-state
public sealed record SettingsPage(string Title, string Detail);

public sealed class SettingsTabsViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<SettingsPage> Pages { get; } =
    [
        new("General", "Default workspace: Demo"),
        new("Display", "Theme: System")
    ];

    private SettingsPage? selectedPage;

    public SettingsTabsViewModel() => selectedPage = Pages[0];

    public SettingsPage? SelectedPage
    {
        get => selectedPage;
        set
        {
            // This fixed list always has a selected page. Reject non-members before the binding sees them.
            if (value is null || !Pages.Any(page => ReferenceEquals(page, value)) ||
                ReferenceEquals(selectedPage, value)) return;
            selectedPage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedPage)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
// casebook:end page-state
