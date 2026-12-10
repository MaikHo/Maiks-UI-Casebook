using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace ControlBasics;

public sealed class ActionBadge : TemplatedControl
{
    private Button? _actionButton;
    private int _count;

    public static readonly DirectProperty<ActionBadge, string> StatusProperty =
        AvaloniaProperty.RegisterDirect<ActionBadge, string>(nameof(Status), badge => badge.Status);

    private string _status = "Not activated";
    public string Status => _status;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_actionButton is not null)
            _actionButton.Click -= OnAction;
        base.OnApplyTemplate(e);
        _actionButton = e.NameScope.Find<Button>("PART_Action");
        if (_actionButton is not null)
            _actionButton.Click += OnAction;
    }

    private void OnAction(object? sender, RoutedEventArgs e)
    {
        _count++;
        SetAndRaise(StatusProperty, ref _status, $"Activated {_count} time(s)");
    }
}
