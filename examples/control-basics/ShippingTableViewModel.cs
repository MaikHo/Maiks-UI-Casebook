using System.Collections.Generic;

namespace ControlBasics;

public sealed class ShippingTableViewModel : System.ComponentModel.INotifyPropertyChanged
{
    private ShippingRow? _selected;
    public IReadOnlyList<ShippingRow> Rows { get; } = [new("North", "Ready"), new("South", "Queued")];

    public ShippingRow? Selected
    {
        get => _selected;
        set
        {
            if (ReferenceEquals(_selected, value)) return;
            _selected = value;
            PropertyChanged?.Invoke(this, new(nameof(Selected)));
        }
    }

    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
}
