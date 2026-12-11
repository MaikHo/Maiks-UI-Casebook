using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ProgressView : UserControl
{
    private readonly ProgressViewModel model = new();

    public ProgressView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = model;
    }

    private void AdvanceDemo(object? sender, RoutedEventArgs e) => model.Advance();
}
