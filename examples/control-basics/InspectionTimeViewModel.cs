using System;
using System.ComponentModel;

namespace ControlBasics;

public sealed class InspectionTimeViewModel : INotifyPropertyChanged
{
    private TimeSpan? inspectionTime;

    // casebook:begin optional-time
    public TimeSpan? InspectionTime
    {
        get => inspectionTime;
        set
        {
            if (inspectionTime == value)
                return;

            inspectionTime = value;
            PropertyChanged?.Invoke(this, new(nameof(InspectionTime)));
        }
    }
    // casebook:end optional-time

    public event PropertyChangedEventHandler? PropertyChanged;
}
