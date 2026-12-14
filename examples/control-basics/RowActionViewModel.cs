using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

public sealed class RowActionViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<ReviewRow> Rows { get; } = [new("A-01", "Review"), new("B-02", "Review")];
    public string LastActionId { get; private set; } = "None";
    public ICommand PreviewRow { get; }

    public RowActionViewModel() => PreviewRow = new RowCommand(row =>
    {
        LastActionId = row.Id;
        PropertyChanged?.Invoke(this, new(nameof(LastActionId)));
    });

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class RowCommand(Action<ReviewRow> preview) : ICommand
    {
        public bool CanExecute(object? parameter) => parameter is ReviewRow;
        public void Execute(object? parameter)
        {
            if (parameter is ReviewRow row) preview(row);
        }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
