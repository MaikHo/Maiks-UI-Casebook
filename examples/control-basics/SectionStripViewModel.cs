using System.Collections.Generic;
using System.ComponentModel;

namespace ControlBasics;

// casebook:begin section-selection
public sealed record StripSection(string Title, string Summary);

public sealed class SectionStripViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<StripSection> Sections { get; } =
    [
        new("Overview", "Workspace: Demo"),
        new("Checks", "Pending checks: 2")
    ];

    private StripSection? activeSection;

    public SectionStripViewModel() => activeSection = Sections[0];

    public StripSection? ActiveSection
    {
        get => activeSection;
        set
        {
            if (ReferenceEquals(activeSection, value)) return;
            activeSection = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ActiveSection)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
// casebook:end section-selection
