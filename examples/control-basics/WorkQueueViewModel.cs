using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace ControlBasics;

public sealed record QueueItem(string Name, string Detail);

public sealed class WorkQueueViewModel : INotifyPropertyChanged
{
    private static readonly QueueItem OpenItem = new("Review export", "Open: export needs a second check.");
    private static readonly QueueItem DoneItem = new("Inventory files", "Done: file inventory checked.");
    private static readonly IReadOnlyList<QueueItem> All = new[] { OpenItem, DoneItem };
    private static readonly IReadOnlyList<QueueItem> Open = new[] { OpenItem };
    private bool _onlyOpen;
    private QueueItem? _selected;

    public IReadOnlyList<QueueItem> VisibleItems => OnlyOpen ? Open : All;

    public bool OnlyOpen
    {
        get => _onlyOpen;
        set
        {
            if (_onlyOpen == value)
                return;

            _onlyOpen = value;
            Selected = null;
            Notify(nameof(VisibleItems));
            Notify(nameof(OnlyOpen));
        }
    }

    public QueueItem? Selected
    {
        get => _selected;
        set
        {
            // This example keeps fixed item instances. Reject selections outside the visible list.
            if (value is not null && !VisibleItems.Any(item => ReferenceEquals(item, value)))
                return;

            if (ReferenceEquals(_selected, value))
                return;

            _selected = value;
            Notify(nameof(Selected));
            Notify(nameof(Detail));
        }
    }

    public string Detail => Selected?.Detail ?? "No item selected.";

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));
}
