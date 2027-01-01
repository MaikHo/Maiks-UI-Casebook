using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;

namespace ControlBasics;

public sealed class RowActionViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<ReviewRow> Rows { get; } = [new("A-01", "Review"), new("B-02", "Review")];
    public string LastActionId { get; private set; } = "None";
    public ICommand PreviewRow { get; }

    public RowActionViewModel()
    {
        PreviewRow = new RowCommand(
            row => Rows.Any(owned => ReferenceEquals(owned, row)),
            row =>
            {
                LastActionId = row.Id;
                PropertyChanged?.Invoke(this, new(nameof(LastActionId)));
            });
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class RowCommand(Func<ReviewRow, bool> isMember, Action<ReviewRow> preview) : ICommand
    {
        public bool CanExecute(object? parameter) => parameter is ReviewRow row && isMember(row);
        public void Execute(object? parameter)
        {
            // Direct invocation must enforce the same rule as the bound button.
            if (parameter is ReviewRow row && isMember(row)) preview(row);
        }
        // The example has a fixed list; mutable lists need explicit CanExecuteChanged notifications.
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
