using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

// casebook:begin preview-toggle-model
public sealed class PreviewToggleViewModel : INotifyPropertyChanged
{
    private bool _isPreviewOn;
    private string _mode = "Standard";

    public bool IsPreviewOn
    {
        get => _isPreviewOn;
        set
        {
            if (_isPreviewOn == value) return;
            _isPreviewOn = value;
            Notify(nameof(IsPreviewOn));
            Notify(nameof(Status));
        }
    }

    public string Mode => _mode;
    public int PrimaryRuns { get; private set; }
    public bool? LastCommandState { get; private set; }
    public string Status => $"Preview {(IsPreviewOn ? "on" : "off")} · {Mode} · commands: {PrimaryRuns}";
    public ICommand ObservePreview { get; }
    public ICommand SelectDetail { get; }

    public PreviewToggleViewModel()
    {
        // Only observe the already changed state; do not toggle it a second time.
        ObservePreview = new ActionCommand(() =>
        {
            LastCommandState = IsPreviewOn;
            PrimaryRuns++;
            Notify(nameof(Status));
        });
        SelectDetail = new ActionCommand(() =>
        {
            _mode = "Detail";
            Notify(nameof(Mode));
            Notify(nameof(Status));
        });
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));

    private sealed class ActionCommand(Action action) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => action();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
// casebook:end preview-toggle-model
