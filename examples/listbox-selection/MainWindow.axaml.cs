using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ListBoxSelection;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new MainWindowViewModel();
    }
}
