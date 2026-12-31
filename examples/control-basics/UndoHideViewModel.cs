using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace ControlBasics;

public sealed class UndoHideViewModel : INotifyPropertyChanged
{
    private readonly ObservableCollection<UndoRow> _rows =
        [new("A-01", "Review"), new("B-02", "Review"), new("C-03", "Done")];
    private readonly ActionCommand _hideCommand;
    private readonly ActionCommand _undoCommand;
    private UndoRow? _selected;
    private (UndoRow Row, int Index)? _lastHidden;

    public UndoHideViewModel()
    {
        Rows = new ReadOnlyObservableCollection<UndoRow>(_rows);
        _hideCommand = new ActionCommand(HideSelected, () => Selected is not null);
        _undoCommand = new ActionCommand(UndoHide, () => _lastHidden is not null);
    }

    public ReadOnlyObservableCollection<UndoRow> Rows { get; }
    public ICommand Hide => _hideCommand;
    public ICommand Undo => _undoCommand;

    public UndoRow? Selected
    {
        get => _selected;
        set
        {
            // A record's value equality is not membership in this list.
            if (value is not null && IndexOfOwnedRow(value) < 0) return;
            if (ReferenceEquals(_selected, value)) return;
            _selected = value;
            PropertyChanged?.Invoke(this, new(nameof(Selected)));
            _hideCommand.Refresh();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private int IndexOfOwnedRow(UndoRow row)
    {
        for (var index = 0; index < _rows.Count; index++)
            if (ReferenceEquals(_rows[index], row))
                return index;

        return -1;
    }

    private void HideSelected()
    {
        if (Selected is not { } row) return;
        var index = IndexOfOwnedRow(row);
        if (index < 0) return;

        _lastHidden = (row, index);
        Selected = null;
        _rows.RemoveAt(index);
        _undoCommand.Refresh();
    }

    private void UndoHide()
    {
        if (_lastHidden is not { } hidden) return;

        _lastHidden = null;
        _rows.Insert(hidden.Index, hidden.Row);
        _undoCommand.Refresh();
    }

    private sealed class ActionCommand(Action execute, Func<bool> enabled) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => enabled();
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter)) execute();
        }
        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
