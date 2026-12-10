using System.Collections.Generic;
using System.ComponentModel;

namespace ListBoxSelection;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<Option> Options { get; } =
        [new("Small"), new("Medium"), new("Large")];

    private Option? _selectedOption;
    public Option? SelectedOption
    {
        get => _selectedOption;
        set
        {
            if (_selectedOption == value)
                return;

            _selectedOption = value;
            PropertyChanged?.Invoke(this, new(nameof(SelectedOption)));
            PropertyChanged?.Invoke(this, new(nameof(SelectedLabel)));
        }
    }

    public string SelectedLabel => SelectedOption?.Label ?? "No selection";

    public event PropertyChangedEventHandler? PropertyChanged;
}
