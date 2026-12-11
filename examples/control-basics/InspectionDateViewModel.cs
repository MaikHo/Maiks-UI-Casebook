using System;
using System.ComponentModel;

namespace ControlBasics;

public sealed class InspectionDateViewModel : INotifyPropertyChanged
{
    private DateTimeOffset? inspectionDate;

    // casebook:begin optional-date
    public DateTimeOffset? InspectionDate
    {
        get => inspectionDate;
        set
        {
            if (inspectionDate is { } current && value is { } next ? current.EqualsExact(next) : inspectionDate is null && value is null)
                return;

            inspectionDate = value;
            PropertyChanged?.Invoke(this, new(nameof(InspectionDate)));
        }
    }
    // casebook:end optional-date

    public event PropertyChangedEventHandler? PropertyChanged;
}
