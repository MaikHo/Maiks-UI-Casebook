using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DialogEdit;

AppBuilder.Configure<DialogSampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var owner = new MainWindow();
owner.Show();
Dispatcher.UIThread.RunJobs();

void RequireName(string name)
{
    Dispatcher.UIThread.RunJobs();
    if (owner.Model.ConfirmedName != name || owner.FindControl<TextBlock>("ConfirmedNameText")!.Text != name)
        throw new Exception($"Expected confirmed name {name}; got {owner.Model.ConfirmedName}.");
}

(EditNameWindow Dialog, Task Pending) Open(string startsWith)
{
    var pending = owner.EditNameAsync();
    Dispatcher.UIThread.RunJobs();
    var child = owner.OwnedWindows.OfType<EditNameWindow>().Single();
    if (child.FindControl<TextBox>("DraftText")!.Text != startsWith)
        throw new Exception("A new dialog must start from the confirmed name.");
    return (child, pending);
}

static void Change(EditNameWindow view, string value)
{
    view.FindControl<TextBox>("DraftText")!.SetCurrentValue(TextBox.TextProperty, value);
    Dispatcher.UIThread.RunJobs();
    if (((EditNameModel)view.DataContext!).Text != value)
        throw new Exception("Editing TextBox did not update the draft binding.");
}

static void Click(EditNameWindow view, string node) =>
    view.FindControl<Button>(node)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

static void Finish(Task pending)
{
    Dispatcher.UIThread.RunJobs();
    if (!pending.IsCompleted) throw new Exception("Dialog result did not complete after closing.");
    pending.GetAwaiter().GetResult();
    Dispatcher.UIThread.RunJobs();
}

RequireName("Avery");
var (view, pending) = Open("Avery");
Change(view, "Discard me");
RequireName("Avery");
Click(view, "CancelButton");
Finish(pending);
RequireName("Avery");

(view, pending) = Open("Avery");
Change(view, "Do not apply on close");
view.Close();
Finish(pending);
RequireName("Avery");

(view, pending) = Open("Avery");
Change(view, "   ");
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || view.FindControl<TextBlock>("DraftError")!.Text != "Enter a display name.")
    throw new Exception("An invalid draft must remain open with feedback.");
RequireName("Avery");
Change(view, " Blair ");
Click(view, "ConfirmButton");
Finish(pending);
RequireName("Blair");

(view, pending) = Open("Blair");
view.Close();
Finish(pending);
RequireName("Blair");
owner.Close();
Console.WriteLine("OK: dialog binding, no commit on cancel or close, validation, confirmed result, new draft");
