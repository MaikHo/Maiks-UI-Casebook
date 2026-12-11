using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

// casebook:begin export-actions
public sealed record ExportFormat(string Id, string Label);

public sealed class ExportActionsViewModel : INotifyPropertyChanged
{
    public ExportFormat DefaultFormat { get; } = new("pdf", "Preview PDF");
    public ExportFormat AlternateFormat { get; } = new("txt", "Preview text");
    public ICommand DefaultCommand { get; }
    public ICommand AlternateCommand { get; }
    public string Status => LastFormat is null ? "No preview" : $"Preview {LastFormat.Id}: {PreviewCount}";
    public ExportFormat? LastFormat { get; private set; }
    public int PreviewCount { get; private set; }

    public ExportActionsViewModel()
    {
        DefaultCommand = new PreviewCommand(() => Preview(DefaultFormat));
        AlternateCommand = new PreviewCommand(() => Preview(AlternateFormat));
    }

    private void Preview(ExportFormat format)
    {
        LastFormat = format;
        PreviewCount++;
        PropertyChanged?.Invoke(this, new(nameof(Status)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class PreviewCommand(Action preview) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => preview();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
// casebook:end export-actions
