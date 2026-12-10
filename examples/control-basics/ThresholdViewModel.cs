using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

public sealed class ThresholdViewModel : INotifyPropertyChanged
{
    private readonly ApplyAction _applyAction;
    private decimal? _draft = 40;

    public ThresholdViewModel() => _applyAction = new ApplyAction(this);

    public decimal? Draft
    {
        get => _draft;
        set
        {
            if (_draft == value)
                return;
            _draft = value;
            Notify(nameof(Draft));
            Notify(nameof(Hint));
            _applyAction.Refresh();
        }
    }

    public decimal Applied { get; private set; } = 40;
    public string AppliedText => $"Applied: {Applied} %";
    public string Hint => Draft switch
    {
        null => "Enter a value.",
        < 10 or > 90 => "Allowed range: 10–90 %.",
        _ => "Apply to confirm the draft."
    };

    public ICommand ApplyCommand => _applyAction;

    private void Apply()
    {
        // Validate again here: a caller can invoke ICommand.Execute directly.
        if (Draft is not decimal value || value is < 10 or > 90)
            return;
        Applied = value;
        Notify(nameof(Applied));
        Notify(nameof(AppliedText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));

    private sealed class ApplyAction(ThresholdViewModel owner) : ICommand
    {
        public bool CanExecute(object? parameter) => owner.Draft is >= 10 and <= 90;
        public void Execute(object? parameter) => owner.Apply();
        public event EventHandler? CanExecuteChanged;
        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
