using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class NativePreviewWindow : Window
{
    public NativePreviewWindow()
    {
        AvaloniaXamlLoader.Load(this);
        var model = new NativePreviewViewModel();
        DataContext = model;

        var fileMenu = new NativeMenu();
        fileMenu.Items.Add(new NativeMenuItem("Preview")
        {
            Command = model.ShowPreview,
            CommandParameter = "local-preview"
        });
        var windowMenu = new NativeMenu();
        windowMenu.Items.Add(new NativeMenuItem("File") { Menu = fileMenu });
        NativeMenu.SetMenu(this, windowMenu);
    }
}
