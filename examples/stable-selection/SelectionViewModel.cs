using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace StableSelection;

public sealed class SelectionViewModel : INotifyPropertyChanged
{
    private SelectionItem[] _items =
    [
        new("inventory", "Review", "Original inventory"),
        new("export", "Review", "Original export")
    ];
    private SelectionItem? _selected;

    public IReadOnlyList<SelectionItem> Items => _items;

    public SelectionItem? Selected
    {
        get => _selected;
        set
        {
            if (ReferenceEquals(_selected, value))
                return;
            _selected = value;
            Notify(nameof(Selected));
            Notify(nameof(Detail));
        }
    }

    public string Detail => Selected?.Detail ?? "No item selected.";

    public void Reload(bool includeExport)
    {
        var selectedId = Selected?.Id;
        var inventory = new SelectionItem("inventory", "Review", "Updated inventory");
        var export = new SelectionItem("export", "Review", "Updated export");
        _items = includeExport ? [export, inventory] : [inventory];
        var restored = Array.Find(_items, item => item.Id == selectedId);
        // Publish the new list and its own selection before notifying observers.
        _selected = restored;
        Notify(nameof(Items));
        // ItemsSource may synchronously feed selection changes back through the binding.
        Selected = restored;
        // Reassert the final item after ItemsSource changed, including a cleared selection.
        Notify(nameof(Selected));
        Notify(nameof(Detail));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));
}
