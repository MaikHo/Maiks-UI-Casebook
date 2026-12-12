using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class DiagnosticTextView : UserControl
{
    public DiagnosticTextView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
