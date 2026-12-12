using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

// casebook:begin menu-preview-state
public sealed class MenuPreviewViewModel : INotifyPropertyChanged
{
    private bool _previewAllowed = true;
    private readonly PreviewCommand _openPreview;

    public MenuPreviewViewModel() =>
        _openPreview = new PreviewCommand(() => PreviewAllowed, ShowPreview);

    public event PropertyChangedEventHandler? PropertyChanged;
    public ICommand OpenPreview => _openPreview;
    public int PreviewCount { get; private set; }
    public string Status => PreviewCount == 0 ? "No preview" : $"Preview opened: {PreviewCount}";

    public bool PreviewAllowed
    {
        get => _previewAllowed;
        set
        {
            if (_previewAllowed == value)
                return;
            _previewAllowed = value;
            PropertyChanged?.Invoke(this, new(nameof(PreviewAllowed)));
            _openPreview.NotifyCanExecuteChanged();
        }
    }

    private void ShowPreview()
    {
        PreviewCount++;
        PropertyChanged?.Invoke(this, new(nameof(Status)));
    }

    private sealed class PreviewCommand(Func<bool> isAllowed, Action preview) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => isAllowed();
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
                preview();
        }

        public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
// casebook:end menu-preview-state
