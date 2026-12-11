using System.ComponentModel;

namespace ControlBasics;

public sealed class ProgressViewModel : INotifyPropertyChanged
{
    private int phase;

    public bool IsIndeterminate => phase == 0;
    public bool CanAdvance => phase < 2;
    public int CompletedItems => phase switch { 0 => 0, 1 => 1, _ => 4 };
    public string Status => phase switch
    {
        0 => "Finding items; total unknown.",
        1 => "Processed 1 of 4 items.",
        _ => "Finished: 4 of 4 items."
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Advance()
    {
        if (!CanAdvance)
            return;

        phase++;
        PropertyChanged?.Invoke(this, new(nameof(IsIndeterminate)));
        PropertyChanged?.Invoke(this, new(nameof(CompletedItems)));
        PropertyChanged?.Invoke(this, new(nameof(Status)));
        PropertyChanged?.Invoke(this, new(nameof(CanAdvance)));
    }
}
