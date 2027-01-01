using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;

namespace ControlBasics;

public sealed class DisplayNameViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    private readonly ApplyAction _applyAction;
    private string? _draftName = "Guest";
    private string? _nameError;

    public DisplayNameViewModel() => _applyAction = new ApplyAction(this);

    public string? DraftName
    {
        get => _draftName;
        set
        {
            if (_draftName == value)
                return;

            _draftName = value;
            var error = ValidateName(value);
            if (_nameError != error)
            {
                _nameError = error;
                ErrorsChanged?.Invoke(this, new(nameof(DraftName)));
                Notify(nameof(HasErrors));
            }

            Notify(nameof(DraftName));
            _applyAction.Refresh();
        }
    }

    public string AppliedName { get; private set; } = "Guest";
    public bool HasErrors => _nameError is not null;
    public ICommand ApplyCommand => _applyAction;

    public IEnumerable GetErrors(string? propertyName) =>
        (string.IsNullOrEmpty(propertyName) || propertyName == nameof(DraftName))
        && _nameError is { } error
            ? new[] { error }
            : Array.Empty<string>();

    private static string? ValidateName(string? value) => value?.Trim() switch
    {
        null or "" => "Enter a display name.",
        { } text when new StringInfo(text).LengthInTextElements < 3 => "Use at least three characters.",
        _ => null
    };

    private void Apply()
    {
        if (HasErrors)
            return;

        AppliedName = DraftName!.Trim();
        Notify(nameof(AppliedName));
    }

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));

    private sealed class ApplyAction(DisplayNameViewModel owner) : ICommand
    {
        public bool CanExecute(object? parameter) => !owner.HasErrors;
        public void Execute(object? parameter) => owner.Apply();
        public event EventHandler? CanExecuteChanged;
        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
