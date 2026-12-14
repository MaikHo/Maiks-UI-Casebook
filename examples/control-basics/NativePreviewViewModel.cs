using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

public sealed class NativePreviewViewModel : INotifyPropertyChanged
{
    public string Status { get; private set; } = "No preview";
    public ICommand ShowPreview { get; }

    public NativePreviewViewModel() => ShowPreview = new PreviewCommand(label =>
    {
        Status = $"Preview: {label}";
        PropertyChanged?.Invoke(this, new(nameof(Status)));
    });

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class PreviewCommand(Action<string> show) : ICommand
    {
        public bool CanExecute(object? parameter) => parameter is string;
        public void Execute(object? parameter)
        {
            if (parameter is string label) show(label);
        }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
