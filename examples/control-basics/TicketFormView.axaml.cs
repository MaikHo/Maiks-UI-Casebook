using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class TicketFormView : UserControl
{
    // casebook:begin load-view
    public TicketFormView() => AvaloniaXamlLoader.Load(this);
    // casebook:end load-view
}
