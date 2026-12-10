using System;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

public sealed class SaveViewModel : INotifyPropertyChanged
{
    private int _saveCount;
    public string Status => _saveCount == 0 ? "Not saved" : $"Saved {_saveCount} time(s)";
    public ICommand SaveCommand { get; }

    public SaveViewModel() => SaveCommand = new SaveAction(Save);

    private void Save()
    {
        _saveCount++;
        PropertyChanged?.Invoke(this, new(nameof(Status)));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    // This demonstration command is always available.
    private sealed class SaveAction(Action execute) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
