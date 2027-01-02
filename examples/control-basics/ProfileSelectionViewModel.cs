using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel;

namespace ControlBasics;

public sealed class ProfileSelectionViewModel : INotifyPropertyChanged
{
    private OutputProfile? selectedProfile;

    public IReadOnlyList<OutputProfile> Profiles { get; } =
    [
        new("preview", "Preview", "Quick preview at reduced resolution."),
        new("print", "Print", "Full-resolution output for printing.")
    ];

    public OutputProfile? SelectedProfile
    {
        get => selectedProfile;
        set
        {
            if (ReferenceEquals(selectedProfile, value))
                return;

            selectedProfile = value;
            PropertyChanged?.Invoke(this, new(nameof(SelectedProfile)));
            PropertyChanged?.Invoke(this, new(nameof(Detail)));
        }
    }

    // A persisted key is not a new model object. Resolve it in the current list.
    public void RestoreProfile(string? savedId)
    {
        SelectedProfile = Profiles.FirstOrDefault(profile =>
            string.Equals(profile.Id, savedId, StringComparison.Ordinal));
    }

    public string Detail => SelectedProfile is { } profile
        ? $"{profile.Id}: {profile.Description}"
        : "No output profile selected.";

    public event PropertyChangedEventHandler? PropertyChanged;
}
