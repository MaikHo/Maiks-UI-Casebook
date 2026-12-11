using System.ComponentModel;

namespace ControlBasics;

public sealed class DetailsViewModel : INotifyPropertyChanged
{
    private bool showDetails;

    // casebook:begin expanded-state
    public bool ShowDetails
    {
        get => showDetails;
        set
        {
            if (showDetails == value)
                return;

            showDetails = value;
            PropertyChanged?.Invoke(this, new(nameof(ShowDetails)));
        }
    }
    // casebook:end expanded-state

    public event PropertyChangedEventHandler? PropertyChanged;
}
