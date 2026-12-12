using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class PreviewStepView : UserControl
{
    // casebook:begin step-action
    private const int LastStep = 8;
    private int _step;

    private void Advance(object? sender, RoutedEventArgs e)
    {
        if (_step == LastStep)
            return;

        _step++;
        this.FindControl<TextBlock>("StepSummary")!.Text = $"Step {_step} / {LastStep}";
    }
    // casebook:end step-action

    public PreviewStepView()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
