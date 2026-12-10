using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class WorkQueueView : UserControl
{
    public WorkQueueView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new WorkQueueViewModel();
    }
}
