using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace ControlBasics;

public sealed partial class ProfileSelectionView : UserControl
{
    public ProfileSelectionView()
    {
        AvaloniaXamlLoader.Load(this);
        DataContext = new ProfileSelectionViewModel();
    }

    private void RestoreProfile(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ProfileSelectionViewModel model)
            model.RestoreProfile(this.FindControl<TextBox>("SavedProfileId")!.Text);
    }
}
