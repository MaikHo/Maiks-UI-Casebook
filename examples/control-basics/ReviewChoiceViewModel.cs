using System.ComponentModel;

namespace ControlBasics;

public sealed class ReviewChoiceViewModel : INotifyPropertyChanged
{
    private bool? includeDraft = false;

    public bool? IncludeDraft
    {
        get => includeDraft;
        set
        {
            if (includeDraft == value)
                return;

            includeDraft = value;
            PropertyChanged?.Invoke(this, new(nameof(IncludeDraft)));
            PropertyChanged?.Invoke(this, new(nameof(DecisionText)));
        }
    }

    public string DecisionText => IncludeDraft switch
    {
        true => "Yes: include the draft.",
        false => "No: leave the draft out.",
        null => "Not decided yet."
    };

    public event PropertyChangedEventHandler? PropertyChanged;
}
