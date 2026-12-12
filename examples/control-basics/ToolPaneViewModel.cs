using System.ComponentModel;

namespace ControlBasics;

public sealed class ToolPaneViewModel : INotifyPropertyChanged
{
    private bool toolsOpen;

    // casebook:begin pane-state
    public bool ToolsOpen
    {
        get => toolsOpen;
        set
        {
            if (toolsOpen == value)
                return;

            toolsOpen = value;
            PropertyChanged?.Invoke(this, new(nameof(ToolsOpen)));
        }
    }
    // casebook:end pane-state

    public event PropertyChangedEventHandler? PropertyChanged;
}
