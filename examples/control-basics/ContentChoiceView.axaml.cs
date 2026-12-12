using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class ContentChoiceView : UserControl
{
    // casebook:begin view-connection
    public ContentChoiceView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ContentChoiceViewModel();
    }

    private void ShowNextNote(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ContentChoiceViewModel model)
            model.ShowNext();
    }
    // casebook:end view-connection
}
