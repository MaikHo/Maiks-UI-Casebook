using System;
using System.ComponentModel;

namespace ControlBasics;

public sealed class CalendarInputViewModel : INotifyPropertyChanged
{
    private DateTime? maintenanceDate;
    // casebook:begin date-value
    public DateTime? MaintenanceDate
    {
        get => maintenanceDate;
        set
        {
            if (maintenanceDate == value)
                return;
            maintenanceDate = value;
            PropertyChanged?.Invoke(this, new(nameof(MaintenanceDate)));
        }
    }
    // casebook:end date-value

    public event PropertyChangedEventHandler? PropertyChanged;
}
