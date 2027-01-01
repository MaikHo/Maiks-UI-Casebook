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
// A separate synthetic Closing handler demonstrates what changes when a later
// application adds a veto. The example itself does not install this handler.
(view, pending) = Open("Blair");
Change(view, "Vetoed result");
var vetoCount = 0;
view.Closing += (_, e) =>
{
    if (++vetoCount == 1) e.Cancel = true;
};
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || !view.IsVisible || vetoCount != 1)
    throw new Exception("Closing veto must keep the dialog and its task pending.");
RequireName("Blair");
Click(view, "CancelButton"); // Explicitly resets the stored result.
Finish(pending);
RequireName("Blair"); // Cancel must discard even a stored result after a veto.

(view, pending) = Open("Blair");
Change(view, "Second vetoed result");
vetoCount = 0;
view.Closing += (_, e) =>
{
    if (++vetoCount == 1) e.Cancel = true;
};
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || !view.IsVisible || vetoCount != 1)
    throw new Exception("Second closing veto must leave the result pending.");
view.Close(null); // Explicit result reset; not a native title-bar close simulation.
Finish(pending);
RequireName("Blair");

// The raw framework path remains a negative comparison, not a sample button.
(view, pending) = Open("Blair");
Change(view, "Raw parameterless result");
vetoCount = 0;
view.Closing += (_, e) => { if (++vetoCount == 1) e.Cancel = true; };
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || !view.IsVisible) throw new Exception("Confirm veto must remain pending.");
view.Close();
Finish(pending);
RequireName("Raw parameterless result");

// A vetoed cancel still clears the previously stored value; a subsequent
// programmatic parameterless close must not publish that previous result.
(view, pending) = Open("Raw parameterless result");
Change(view, "Not confirmed");
vetoCount = 0;
view.Closing += (_, e) => { if (++vetoCount <= 2) e.Cancel = true; };
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
Click(view, "CancelButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || !view.IsVisible || vetoCount != 2)
    throw new Exception("Both vetoed attempts must remain pending.");
RequireName("Raw parameterless result");
view.Close();
Finish(pending);
RequireName("Raw parameterless result");

// A new explicit confirmation supplies a new result after a vetoed cancel.
(view, pending) = Open("Raw parameterless result");
Change(view, "Old attempted name");
vetoCount = 0;
view.Closing += (_, e) => { if (++vetoCount <= 2) e.Cancel = true; };
Click(view, "ConfirmButton");
Dispatcher.UIThread.RunJobs();
Click(view, "CancelButton");
Dispatcher.UIThread.RunJobs();
if (pending.IsCompleted || !view.IsVisible || vetoCount != 2)
    throw new Exception("Both vetoed attempts must remain pending.");
Change(view, "Latest confirmed name");
Click(view, "ConfirmButton");
Finish(pending);
RequireName("Latest confirmed name");

owner.Close();
Console.WriteLine("OK: dialog binding, no commit on normal cancel/close, validation, confirmed result, new draft; explicit Cancel, raw parameterless contrast, vetoed Cancel and reconfirmation");
