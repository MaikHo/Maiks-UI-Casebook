using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class SettingsTabsView : UserControl
{
    // casebook:begin wire-tabs
    public SettingsTabsView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new SettingsTabsViewModel();
    }
    // casebook:end wire-tabs
}
