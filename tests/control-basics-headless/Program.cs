using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ControlBasics;

AppBuilder.Configure<SampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();

var save = new SaveView();
var window = Show(save);
var saveButton = save.FindControl<Button>("SaveButton")!;
var status = save.FindControl<TextBlock>("StatusText")!;
Assert(status.Text == "Not saved", "Initial command status");
Click(window, saveButton);
Assert(status.Text == "Saved 1 time(s)", "Button executes the command exactly once");
window.Close();

var properties = new PropertiesView();
window = Show(properties);
var fromStyle = properties.FindControl<StatusBadge>("FromStyle")!;
var local = properties.FindControl<StatusBadge>("FromLocalValue")!;
Assert(fromStyle.Caption == "From style" && fromStyle.CaptionLength == 10, "Style value and Direct Property");
Assert(local.Caption == "Local" && local.CaptionLength == 5, "Local override and Direct Property");
Assert(Texts(fromStyle).Contains("10") && Texts(local).Contains("5"), "Direct values appear in the template");
local.ClearValue(StatusBadge.CaptionProperty);
Assert(local.Caption == "From style" && local.CaptionLength == 10 && Texts(local).Contains("10"), "Clearing local value restores the style and updates the template");
window.Close();

var template = new TemplateView();
window = Show(template);
var badge = template.FindControl<ActionBadge>("Badge")!;
var oldButton = badge.GetVisualDescendants().OfType<Button>().Single();
Assert(Texts(badge).Contains("Not activated"), "Initial template text");
Click(window, oldButton);
Assert(badge.Status == "Activated 1 time(s)" && Texts(badge).Contains(badge.Status), "Part click updates rendered status");

badge.Template = new FuncControlTemplate<ActionBadge>((_, _) => new TextBlock { Text = "No button" });
badge.ApplyTemplate();
oldButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Assert(badge.Status == "Activated 1 time(s)", "Old part detached and missing part tolerated");

badge.Template = new FuncControlTemplate<ActionBadge>((_, scope) =>
{
    var part = new Button { Name = "PART_Action", Content = "Other button" };
    scope.Register("PART_Action", part);
    return part;
});
badge.ApplyTemplate();
var otherButton = badge.GetVisualDescendants().OfType<Button>().Single();
otherButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Assert(badge.Status == "Activated 2 time(s)", "New part connected exactly once");
window.Close();

Console.WriteLine("OK: Button command, styled/direct values and rendered template, replaced and absent template parts");

static Window Show(Control content)
{
    var window = new Window { Width = 480, Height = 220, Content = content };
    window.Show();
    window.UpdateLayout();
    Dispatcher.UIThread.RunJobs();
    return window;
}

static void Click(Window window, Button button)
{
    var middle = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), window)
        ?? throw new Exception("Button not in the window");
    window.MouseDown(middle, MouseButton.Left);
    window.MouseUp(middle, MouseButton.Left);
    Dispatcher.UIThread.RunJobs();
}

static string?[] Texts(Control root) => root.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToArray();

static void Assert(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}
