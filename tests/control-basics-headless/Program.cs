using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ControlBasics;

AppBuilder.Configure<SampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();

// Optional version diagnosis: measure a real Fluent switch after a nested state change.
if (args.Contains("--toggle-switch-reentrancy"))
{
    var probe = new ToggleSwitch { IsChecked = false, KnobTransitions = new Avalonia.Animation.Transitions() };
    var probeWindow = Show(probe);
    var track = probe.GetVisualDescendants().OfType<Panel>().Single(x => x.Name == "PART_SwitchKnob");
    var knob = probe.GetVisualDescendants().OfType<Panel>().Single(x => x.Name == "PART_MovingKnobs");
    Assert(track.Bounds.Width > 0 && Canvas.GetLeft(knob) == 0, "Reentrancy probe starts unchecked");
    probe.IsCheckedChanged += (_, _) =>
    {
        if (probe.IsChecked == true)
            probe.SetCurrentValue(ToggleSwitch.IsCheckedProperty, false);
    };
    probe.IsChecked = true;
    Assert(probe.IsChecked == false && probe.Classes.Contains(":unchecked"), "Handler reverts the logical state");
    Console.WriteLine($"State={probe.IsChecked}; Unchecked={probe.Classes.Contains(":unchecked")}; Left={Canvas.GetLeft(knob)}; Travel={track.Bounds.Width}");
    probeWindow.Close();
    return;
}

// A general error notification is not a request for object-level errors.
var validationScope = new ValidationScopeProbe();
var validationInput = new TextBox { DataContext = validationScope };
using var validationBinding = validationInput.Bind(TextBox.TextProperty,
    new ReflectionBinding(nameof(ValidationScopeProbe.Value)) { Mode = BindingMode.TwoWay });
var validationWindow = Show(validationInput);
void ValidationState(string step, bool expectedModel, string? expectedField)
{
    Dispatcher.UIThread.RunJobs();
    var errors = DataValidationErrors.GetErrors(validationInput)?.Select(error => error.ToString()).ToArray()
        ?? Array.Empty<string?>();
    Assert(validationInput.Text == "Draft" && validationScope.HasErrors == expectedModel,
        step + ": value and model state");
    Assert(DataValidationErrors.GetHasErrors(validationInput) == (expectedField is not null) &&
        errors.SequenceEqual(expectedField is null ? Array.Empty<string?>() : new[] { expectedField }),
        step + ": field error collection");
    Console.WriteLine($"Validation {step}: model={expectedModel}; field={string.Join("|", errors)}; text={validationInput.Text}");
}
ValidationState("initial", false, null);
validationScope.ObjectError = "Object conflict";
validationScope.Raise(null);
ValidationState("object only", true, null);
validationScope.FieldError = "Field conflict";
validationScope.Raise("Other");
ValidationState("other property", true, null);
validationScope.Raise("");
ValidationState("all properties", true, "Field conflict");
validationScope.ObjectError = null;
validationScope.FieldError = null;
validationScope.Raise(nameof(ValidationScopeProbe.Value));
ValidationState("clear", false, null);
validationScope.FieldError = "New field conflict";
validationScope.IgnoreHasErrors = true;
validationScope.Raise(null);
ValidationState("inconsistent model", false, "New field conflict");
validationWindow.Close();

// Focus requests, routed notifications and the state of a complete visual region.
var focusA = new Button { Content = "A" };
var focusB = new Button { Content = "B" };
var focusC = new Button { Content = "C" };
var focusRegion = new StackPanel { Children = { focusA, focusB } };
var focusWindow = Show(new StackPanel { Children = { focusRegion, focusC } });
var focusGot = 0;
var focusLost = 0;
focusRegion.GotFocus += (_, _) => focusGot++;
focusRegion.LostFocus += (_, _) => focusLost++;
var focusManager = focusWindow.FocusManager!;
void FocusState(string step, bool? result, bool? expectedResult, InputElement? expected, bool within, int got, int lost)
{
    var current = focusManager.GetFocusedElement();
    var name = ReferenceEquals(current, focusA) ? "A" : ReferenceEquals(current, focusB) ? "B" :
        ReferenceEquals(current, focusC) ? "C" : current is null ? "none" : "other";
    Assert(result == expectedResult && ReferenceEquals(current, expected), $"{step}: request and actual focus target");
    Assert(!focusRegion.IsFocused && focusRegion.IsKeyboardFocusWithin == within &&
        focusRegion.Classes.Contains(":focus-within") == within, $"{step}: region state and pseudoclass");
    Assert(focusA.IsFocused == ReferenceEquals(current, focusA) && focusB.IsFocused == ReferenceEquals(current, focusB) &&
        focusC.IsFocused == ReferenceEquals(current, focusC), $"{step}: individual focus states");
    Assert(focusGot == got && focusLost == lost, $"{step}: cumulative routed focus notifications");
    Console.WriteLine($"Focus {step}: request={result?.ToString() ?? "n/a"}; current={name}; region={focusRegion.IsFocused}/{focusRegion.IsKeyboardFocusWithin}/{focusRegion.Classes.Contains(":focus-within")}; got={focusGot}; lost={focusLost}");
}
FocusState("A", focusA.Focus(), true, focusA, true, 1, 0);
FocusState("B", focusB.Focus(), true, focusB, true, 2, 1);
EventHandler<FocusChangingEventArgs> cancelC = (_, e) => { Assert(e.TryCancel(), "C focus may be cancelled"); };
focusC.GettingFocus += cancelC;
FocusState("cancel C", focusC.Focus(), false, focusB, true, 2, 1);
focusC.GettingFocus -= cancelC;
EventHandler<FocusChangingEventArgs> redirectC = (_, e) => { Assert(e.TrySetNewFocusedElement(focusA), "C may redirect to A"); };
focusC.GettingFocus += redirectC;
FocusState("redirect C to A", focusC.Focus(), false, focusA, true, 3, 2);
focusC.GettingFocus -= redirectC;
FocusState("C", focusC.Focus(), true, focusC, false, 3, 3);
FocusState("A again", focusA.Focus(), true, focusA, true, 4, 3);
focusRegion.IsVisible = false;
Dispatcher.UIThread.RunJobs();
FocusState("hide region", null, null, null, false, 4, 4);
focusWindow.Close();

var nativeWindow = new NativePreviewWindow();
nativeWindow.Show();
nativeWindow.UpdateLayout();
Dispatcher.UIThread.RunJobs();
var nativeBar = nativeWindow.FindControl<NativeMenuBar>("WindowMenu")!;
var nativeStatus = nativeWindow.FindControl<TextBlock>("PreviewStatus")!;
var nativeModel = (NativePreviewViewModel)nativeWindow.DataContext!;
Assert(!NativeMenu.GetIsNativeMenuExported(nativeWindow) && nativeBar.IsVisible && nativeStatus.Text == "No preview",
    "Headless displays the window fallback before the command");
var nativeFile = nativeBar.GetVisualDescendants().OfType<MenuItem>().Single(x => Equals(x.Header, "File"));
ClickAt(nativeWindow, nativeFile);
Assert(nativeFile.IsSubMenuOpen && nativeStatus.Text == "No preview", "Opening File does not execute Preview");
var nativePreview = (MenuItem)nativeFile.ContainerFromIndex(0)!;
Assert(ReferenceEquals(nativePreview.Command, nativeModel.ShowPreview) &&
    Equals(nativePreview.CommandParameter, "local-preview"), "Window fallback preserves the menu command and parameter");
ClickAt(TopLevel.GetTopLevel(nativePreview)!, nativePreview);
Assert(nativeStatus.Text == "Preview: local-preview", "The actual fallback item runs the command and updates the window binding");
nativeWindow.Close();
Console.WriteLine("OK: NativeMenu window fallback command and binding");

// A record with equal values is not necessarily the row owned by this collection.
var undoIdentityModel = new UndoHideViewModel();
var ownedUndoRows = undoIdentityModel.Rows.ToArray();
var externalUndoRow = new UndoRow(ownedUndoRows[1].Id, ownedUndoRows[1].Title);
Assert(externalUndoRow == ownedUndoRows[1] && !ReferenceEquals(externalUndoRow, ownedUndoRows[1]),
    "The independent record has equal values but a different identity");
undoIdentityModel.Selected = externalUndoRow;
undoIdentityModel.Hide.Execute(null);
undoIdentityModel.Undo.Execute(null);
Assert(undoIdentityModel.Rows.Zip(ownedUndoRows).All(pair => ReferenceEquals(pair.First, pair.Second)) &&
    undoIdentityModel.Rows.Count == ownedUndoRows.Length,
    "A foreign value-equal record cannot replace the original row through Hide/Undo");
Assert(undoIdentityModel.Selected is null && !undoIdentityModel.Hide.CanExecute(null) &&
    !undoIdentityModel.Undo.CanExecute(null), "External selection is rejected without creating an undo step");

undoIdentityModel.Selected = ownedUndoRows[1];
undoIdentityModel.Selected = externalUndoRow;
Assert(ReferenceEquals(undoIdentityModel.Selected, ownedUndoRows[1]) &&
    undoIdentityModel.Hide.CanExecute(null), "A foreign assignment preserves a valid selection");
undoIdentityModel.Hide.Execute(null);
Assert(undoIdentityModel.Rows.Count == 2 && undoIdentityModel.Selected is null &&
    !undoIdentityModel.Hide.CanExecute(null) && undoIdentityModel.Undo.CanExecute(null),
    "Hiding the actual row consumes selection and enables Undo");
undoIdentityModel.Selected = ownedUndoRows[1];
undoIdentityModel.Hide.Execute(null);
Assert(undoIdentityModel.Selected is null && undoIdentityModel.Rows.Count == 2,
    "The temporarily hidden instance is not a selectable member");
undoIdentityModel.Undo.Execute(null);
Assert(ReferenceEquals(undoIdentityModel.Rows[1], ownedUndoRows[1]) &&
    !undoIdentityModel.Undo.CanExecute(null), "Undo restores the collection's own object once");
undoIdentityModel.Selected = ownedUndoRows[1];
Assert(ReferenceEquals(undoIdentityModel.Selected, ownedUndoRows[1]) &&
    undoIdentityModel.Hide.CanExecute(null), "Restored instance is selectable again");
Console.WriteLine("OK: foreign value-equal and hidden rows are rejected by the undo action");

var undoView = new UndoHideView();
var undoWindow = Show(undoView);
var undoRows = undoView.FindControl<ListBox>("UndoRows")!;
var hideSelected = undoView.FindControl<Button>("HideSelected")!;
var undoLast = undoView.FindControl<Button>("UndoLast")!;
var undoModel = (UndoHideViewModel)undoView.DataContext!;
var initialRows = undoModel.Rows.ToArray();
Assert(initialRows.Length == 3 && initialRows[0].Title == initialRows[1].Title &&
    initialRows[0].Id != initialRows[1].Id && !hideSelected.IsEffectivelyEnabled &&
    !undoLast.IsEffectivelyEnabled, "Undo starts disabled and the repeated titles identify different rows");
ClickAt(undoWindow, (ListBoxItem)undoRows.ContainerFromIndex(1)!);
Assert(ReferenceEquals(undoModel.Selected, initialRows[1]) && hideSelected.IsEffectivelyEnabled,
    "The second displayed row is the selected object");
Click(undoWindow, hideSelected);
Assert(undoRows.ItemCount == 2 && undoModel.Rows.Select(x => x.Id).SequenceEqual(["A-01", "C-03"]) &&
    undoLast.IsEffectivelyEnabled, "Hide removes the selected ID, not the first matching title");
Click(undoWindow, undoLast);
Assert(undoRows.ItemCount == 3 && undoModel.Rows.Select(x => x.Id).SequenceEqual(["A-01", "B-02", "C-03"]) &&
    ReferenceEquals(undoModel.Rows[1], initialRows[1]), "Undo restores the same instance and the original index");
Assert(!undoLast.IsEffectivelyEnabled, "Undo is disabled after restoring the last item");
undoModel.Selected = new UndoRow(initialRows[1].Id, initialRows[1].Title);
Dispatcher.UIThread.RunJobs();
Assert(undoModel.Selected is null && !hideSelected.IsEffectivelyEnabled &&
    undoRows.SelectedIndex == -1, "A foreign record cannot enable Hide in the bound view");
Click(undoWindow, undoLast);
Assert(undoRows.ItemCount == 3, "A second click cannot duplicate the restored item");
undoWindow.Close();
Console.WriteLine("OK: hide selected row and restore the same item once at its original index");

var rowAction = new RowActionView();
var rowWindow = Show(rowAction);
var rowList = rowAction.FindControl<ListBox>("ReviewRows")!;
var rowModel = (RowActionViewModel)rowAction.DataContext!;
rowList.SelectedIndex = 0;
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(rowList.SelectedItem, rowModel.Rows[0]), "The first row is selected before the action");
var rowButtons = rowList.GetVisualDescendants().OfType<Button>().Where(b => Equals(b.Content, "Preview")).ToArray();
Assert(rowButtons.Length == 2, "Both row actions are rendered");
var secondButton = rowButtons.Single(b => ReferenceEquals(b.DataContext, rowModel.Rows[1]));
Assert(ReferenceEquals(secondButton.Command, rowModel.PreviewRow) &&
    ReferenceEquals(secondButton.CommandParameter, rowModel.Rows[1]),
    "The second button binds the parent command and its own row, not selection");
var previewId = rowAction.FindControl<TextBlock>("PreviewId")!;
var foreignRow = new ReviewRow("C-03", "Review");
var equalForeignRow = new ReviewRow(rowModel.Rows[1].Id, rowModel.Rows[1].Title);
Assert(equalForeignRow == rowModel.Rows[1] && !ReferenceEquals(equalForeignRow, rowModel.Rows[1]),
    "The second foreign record has equal values but a different identity");
foreach (object? invalid in new object?[] { null, "B-02", foreignRow, equalForeignRow })
{
    rowModel.PreviewRow.Execute(invalid);
    Dispatcher.UIThread.RunJobs();
    Assert(previewId.Text == "None" && rowModel.LastActionId == "None", "Direct Execute must not bypass membership validation");
    Assert(!rowModel.PreviewRow.CanExecute(invalid), "Row command rejects parameters not owned by its list");
    secondButton.SetCurrentValue(Button.CommandParameterProperty, invalid);
    Dispatcher.UIThread.RunJobs();
    Assert(!secondButton.IsEffectivelyEnabled, "Button reevaluates CanExecute after an invalid parameter");
    Click(rowWindow, secondButton);
    Assert(previewId.Text == "None", "Click with a non-member parameter must not invoke the command");
}
// A value-equal replacement updates the stored parameter without necessarily refreshing CanExecute.
secondButton.SetCurrentValue(Button.CommandParameterProperty, rowModel.Rows[1]);
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(secondButton.CommandParameter, rowModel.Rows[1]) &&
       rowModel.PreviewRow.CanExecute(secondButton.CommandParameter) && !secondButton.IsEffectivelyEnabled,
    "Value-equal owned replacement leaves the previously disabled button stale in this profile");
secondButton.SetCurrentValue(Button.CommandParameterProperty, null);
secondButton.SetCurrentValue(Button.CommandParameterProperty, rowModel.Rows[1]);
Dispatcher.UIThread.RunJobs();
Assert(secondButton.IsEffectivelyEnabled, "A distinct intermediate parameter forces a fresh CanExecute evaluation");
Click(rowWindow, secondButton);
Assert(previewId.Text == "B-02", "The actual second button previews the second row ID");
rowModel.PreviewRow.Execute(rowModel.Rows[0]);
Dispatcher.UIThread.RunJobs();
Assert(previewId.Text == "A-01", "Direct invocation with an actual owned row still works");
secondButton.SetCurrentValue(Button.CommandParameterProperty, equalForeignRow);
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(secondButton.CommandParameter, equalForeignRow) && secondButton.IsEffectivelyEnabled &&
       !rowModel.PreviewRow.CanExecute(secondButton.CommandParameter),
    "Value-equal foreign replacement leaves previously enabled button stale");
Click(rowWindow, secondButton);
rowModel.PreviewRow.Execute(equalForeignRow);
Dispatcher.UIThread.RunJobs();
Assert(previewId.Text == "A-01", "Button click and direct Execute both reject the stale-enabled foreign parameter");
secondButton.SetCurrentValue(Button.CommandParameterProperty, null);
secondButton.SetCurrentValue(Button.CommandParameterProperty, rowModel.Rows[1]);
Dispatcher.UIThread.RunJobs();
Click(rowWindow, secondButton);
Assert(previewId.Text == "B-02", "Distinct parameter replacement recovers valid operation");
Console.WriteLine("OK: row command parameter membership, stale enablement and guarded direct Execute");
rowWindow.Close();
Console.WriteLine("OK: row command and clicked row parameter");

var shipping = new ShippingTableView();
var shippingWindow = Show(shipping);
var table = shipping.FindControl<TableView>("ShippingTable")!;
var shippingModel = (ShippingTableViewModel)shipping.DataContext!;
Assert(table.ItemCount == 2, "TableView gets both typed rows");
var cellText = table.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToArray();
Assert(new[] { "North", "South", "Ready", "Queued" }.All(x => cellText.Contains(x)),
    "TableView shows both columns from the row data");
table.SelectedIndex = 1;
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(shippingModel.Selected, shippingModel.Rows[1]), "TableView selection returns the typed row");
var chosenRoute = shipping.FindControl<TextBlock>("ChosenRoute")!;
Assert(chosenRoute.Text == "South", "The selected row updates the detail binding");
shippingWindow.Close();
Console.WriteLine("OK: TableView rows, columns and typed selection");

var save = new SaveView();
var window = Show(save);
var saveButton = save.FindControl<Button>("SaveButton")!;
var status = save.FindControl<TextBlock>("StatusText")!;
Assert(status.Text == "Not saved", "Initial command status");
Click(window, saveButton);
Assert(status.Text == "Saved 1 time(s)", "Button executes the command exactly once");
var handledClicks = 0;
saveButton.Click += (_, e) =>
{
    handledClicks++;
    e.Handled = true;
};
Click(window, saveButton);
Assert(handledClicks == 1 && status.Text == "Saved 1 time(s)",
    "A handled Click reaches the handler but suppresses the button command");
window.Close();

// Only the injected recorder receives allowed requests; never invoke the OS launcher.
var helpCalls = new List<Uri>();
var helpAccepted = false;
var help = new HelpLinkView(uri =>
{
    helpCalls.Add(uri);
    return Task.FromResult(helpAccepted);
});
var helpWindow = Show(help);
var helpAddress = help.FindControl<TextBox>("HelpAddress")!;
var helpLink = help.FindControl<HyperlinkButton>("HelpLink")!;
var helpResult = help.FindControl<TextBlock>("HelpResult")!;
Assert(helpLink.NavigateUri is null && !helpLink.IsVisited && helpCalls.Count == 0,
    "No automatic navigation or launch during initialization");
foreach (var address in new[] {
    "relative/path", "data:text/plain,example", "http://docs.avaloniaui.net/",
    "https://example.invalid/", "https://docs.avaloniaui.net.example.invalid/",
    "https://docs.avaloniaui.net:8443/", "https://user@docs.avaloniaui.net/",
    "file:///synthetic.txt" })
{
    helpAddress.Text = address;
    Dispatcher.UIThread.RunJobs();
    Click(helpWindow, helpLink);
    Assert(helpCalls.Count == 0 && !helpLink.IsVisited && helpResult.Text == "Address not allowed",
        "An unapproved address never reaches the launcher");
}
helpAddress.Text = "https://docs.avaloniaui.net/";
Dispatcher.UIThread.RunJobs();
Click(helpWindow, helpLink);
Assert(helpCalls.Count == 1 && helpCalls[0].AbsoluteUri == "https://docs.avaloniaui.net/" &&
    !helpLink.IsVisited && helpResult.Text == "Launch refused or failed",
    "A rejected launch is not a visited link");
helpAccepted = true;
Click(helpWindow, helpLink);
Assert(helpCalls.Count == 2 && helpLink.IsVisited && helpLink.Classes.Contains(":visited") &&
    helpResult.Text == "Launcher accepted request",
    "Accepted launch sets visited state; no extra automatic launch");
helpAddress.Text = "https://docs.avaloniaui.net/controls/";
Dispatcher.UIThread.RunJobs();
Assert(!helpLink.IsVisited && !helpLink.Classes.Contains(":visited") && helpCalls.Count == 2,
    "Editing the address clears the previous visited state without launching");
helpWindow.Close();
Console.WriteLine("OK: HyperlinkButton explicit URI policy, controlled launch and visited state");

var name = new NameView();
window = Show(name);
var nameModel = (NameViewModel)name.DataContext!;
var input = name.FindControl<TextBox>("NameInput")!;
var greeting = name.FindControl<TextBlock>("GreetingText")!;
Assert(input.Text == "Guest" && greeting.Text == "Hello, Guest!", "Binding initial state");
Assert(input.Focus(), "Text field receives focus");
input.SelectAll();
window.KeyTextInput("Ada");
Dispatcher.UIThread.RunJobs();
Assert(input.IsFocused && nameModel.Name == "Ada" && greeting.Text == "Hello, Ada!", "Typing updates both bindings without losing focus");
nameModel.Name = "Lin";
Assert(input.Text == "Lin" && greeting.Text == "Hello, Lin!", "ViewModel updates field and greeting");
nameModel.Name = "";
Assert(string.IsNullOrEmpty(input.Text) && greeting.Text == "Enter a name", "Empty input shows a prompt");
window.Close();

// Delayed source updates do not make a TextBox a detached draft store.
var delayedModel = new NameViewModel { Name = "Original" };
var delayedInput = new TextBox();
var explicitInput = new TextBox();
var nextFocus = new Button { Content = "Other field" };
var delayRoot = new StackPanel
{
    DataContext = delayedModel,
    Children = { delayedInput, explicitInput, nextFocus }
};
using var delayedBinding = delayedInput.Bind(TextBox.TextProperty,
    new ReflectionBinding(nameof(NameViewModel.Name))
    { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.LostFocus });
using var explicitBinding = explicitInput.Bind(TextBox.TextProperty,
    new ReflectionBinding(nameof(NameViewModel.Name))
    { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.Explicit });
var delayWindow = Show(delayRoot);
void TypeName(TextBox box, string text)
{
    Assert(box.Focus(), "Focused field receives the draft");
    box.SelectAll();
    delayWindow.KeyTextInput(text);
    Dispatcher.UIThread.RunJobs();
}
TypeName(delayedInput, "Draft");
Assert(delayedInput.Text == "Draft" && delayedModel.Name == "Original" && explicitInput.Text == "Original",
    "LostFocus holds the pending edit in the target until focus changes");
Assert(nextFocus.Focus(), "Other field receives focus");
Dispatcher.UIThread.RunJobs();
Assert(delayedModel.Name == "Draft" && explicitInput.Text == "Draft", "Focus loss writes current target");
TypeName(delayedInput, "Unsaved");
delayedModel.Name = "External";
Dispatcher.UIThread.RunJobs();
Assert(delayedInput.IsFocused && delayedInput.Text == "External" && delayedModel.Name == "External",
    "A source update can replace the focused LostFocus draft");
TypeName(delayedInput, "Pending old");
var switchedModel = new NameViewModel { Name = "New context" };
delayRoot.DataContext = switchedModel;
Dispatcher.UIThread.RunJobs();
Assert(delayedInput.IsFocused && delayedInput.Text == "New context" &&
    delayedModel.Name == "External" && switchedModel.Name == "New context", "Context switch replaces pending old target text");
Assert(nextFocus.Focus(), "Focus moves after context switch");
Dispatcher.UIThread.RunJobs();
Assert(delayedModel.Name == "External" && switchedModel.Name == "New context", "No old draft written on later focus loss");
TypeName(explicitInput, "Explicit draft");
Assert(nextFocus.Focus(), "Explicit field loses focus");
Dispatcher.UIThread.RunJobs();
Assert(explicitInput.Text == "Explicit draft" && switchedModel.Name == "New context",
    "Explicit trigger does not commit on focus loss");
var expression = BindingOperations.GetBindingExpressionBase(explicitInput, TextBox.TextProperty)!;
expression.UpdateTarget();
Dispatcher.UIThread.RunJobs();
Assert(explicitInput.Text == "New context" && switchedModel.Name == "New context", "UpdateTarget replaces pending text");
TypeName(explicitInput, "Commit");
expression.UpdateSource();
Dispatcher.UIThread.RunJobs();
Assert(explicitInput.Text == "Commit" && switchedModel.Name == "Commit" && delayedInput.Text == "Commit",
    "UpdateSource writes the current text and other bound control observes it");
delayWindow.Close();
Console.WriteLine("OK: LostFocus and Explicit target drafts, source/context replacement and explicit refresh/commit");

// A local null is a value, not removal of the local DataContext override.
var parentModel = new NameViewModel { Name = "First" };
var replacementModel = new NameViewModel { Name = "Second" };
var localModel = new NameViewModel { Name = null };
var contextText = new TextBlock();
using var contextBinding = contextText.Bind(TextBlock.TextProperty, new ReflectionBinding(nameof(NameViewModel.Name))
{
    Mode = BindingMode.OneWay,
    FallbackValue = "No source",
    TargetNullValue = "No name"
});
var contextBranch = new Border { Child = contextText };
var contextRoot = new StackPanel { DataContext = parentModel, Children = { contextBranch } };
var bindingContextWindow = Show(contextRoot);
Assert(ReferenceEquals(contextText.DataContext, parentModel) && contextText.Text == "First",
    "Without a local override the child inherits the parent object");
contextBranch.DataContext = localModel;
Assert(ReferenceEquals(contextText.DataContext, localModel) && contextText.Text == "No name",
    "A real object with a null Name uses TargetNullValue");
localModel.Name = "Local";
Assert(contextText.Text == "Local", "The local model is still the binding source");
contextBranch.DataContext = null;
Assert(contextBranch.IsSet(StyledElement.DataContextProperty) && contextText.DataContext is null &&
    contextText.Text == "No source", "Explicit local null blocks inheritance and the missing path uses FallbackValue");
contextRoot.DataContext = replacementModel;
parentModel.Name = "Old changed";
localModel.Name = "Detached changed";
Assert(contextText.DataContext is null && contextText.Text == "No source",
    "Neither the previous source nor replacement parent overrides explicit null");
contextBranch.ClearValue(StyledElement.DataContextProperty);
Assert(!contextBranch.IsSet(StyledElement.DataContextProperty) &&
    ReferenceEquals(contextText.DataContext, replacementModel) && contextText.Text == "Second",
    "ClearValue restores current inheritance, not the previous local object");
replacementModel.Name = "Current changed";
Assert(contextText.Text == "Current changed", "Binding follows the current parent model");
bindingContextWindow.Close();
Console.WriteLine("OK: DataContext local null, TargetNullValue, FallbackValue and ClearValue inheritance");

// Logical ownership, visual placement and the DataContext inheritance source differ.
var ownerContext = new NameViewModel { Name = "Owner" };
var presenterContext = new NameViewModel { Name = "Presenter" };
var directContent = new TextBlock();
using var directContentBinding = directContent.Bind(TextBlock.TextProperty,
    new ReflectionBinding(nameof(NameViewModel.Name)) { Mode = BindingMode.OneWay });
var contentHost = new ContentControl { Content = directContent, DataContext = ownerContext };
var contentWindow = Show(contentHost);
var actualPresenter = contentHost.Presenter!;
Assert(actualPresenter is not null && ReferenceEquals(actualPresenter.Child, directContent) &&
    ReferenceEquals(directContent.Parent, contentHost) &&
    ReferenceEquals(directContent.GetVisualParent(), actualPresenter),
    "ContentControl owns the child logically, but the presenter hosts it visually");
Assert(ReferenceEquals(directContent.DataContext, ownerContext) && directContent.Text == "Owner",
    "Without a presenter override, direct control content inherits the owner's context");
// Explicit RelativeSource chooses a tree; an ancestor is not the inherited context.
using var logicalOwnerBinding = directContent.Bind(Control.TagProperty,
    new ReflectionBinding("DataContext.Name")
    {
        RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
        {
            Tree = TreeType.Logical, AncestorType = typeof(ContentControl)
        },
        FallbackValue = "Missing owner"
    });
using var visualPresenterBinding = directContent.Bind(ToolTip.TipProperty,
    new ReflectionBinding("DataContext.Name")
    {
        RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
        {
            AncestorType = typeof(Avalonia.Controls.Presenters.ContentPresenter)
        },
        FallbackValue = "Missing presenter"
    });
Assert(Equals(directContent.Tag, "Owner") && Equals(ToolTip.GetTip(directContent), "Owner"),
    "Logical owner and default visual presenter are initially found");
actualPresenter!.DataContext = presenterContext;
Assert(Equals(directContent.Tag, "Owner") && Equals(ToolTip.GetTip(directContent), "Presenter"),
    "Explicit ancestor bindings use different sources when the presenter context changes");
Assert(ReferenceEquals(directContent.Parent, contentHost) &&
    ReferenceEquals(directContent.GetVisualParent(), actualPresenter) &&
    ReferenceEquals(directContent.DataContext, presenterContext) && directContent.Text == "Presenter",
    "Presenter override changes the inherited binding without changing either tree parent");
ownerContext.Name = "Owner changed";
Assert(directContent.Text == "Presenter", "Logical owner change is not the active source");
Assert(Equals(directContent.Tag, "Owner changed") && Equals(ToolTip.GetTip(directContent), "Presenter"),
    "Explicit logical ancestor reacts while inherited and visual sources stay unchanged");
visualPresenterBinding.Dispose();
using var missingLogicalPresenterBinding = directContent.Bind(ToolTip.TipProperty,
    new ReflectionBinding("DataContext.Name")
    {
        RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor)
        {
            Tree = TreeType.Logical, AncestorType = typeof(Avalonia.Controls.Presenters.ContentPresenter)
        },
        FallbackValue = "Missing presenter"
    });
Assert(Equals(ToolTip.GetTip(directContent), "Missing presenter"),
    "The visual presenter is not a logical ancestor and the binding falls back");
actualPresenter.ClearValue(StyledElement.DataContextProperty);
Assert(ReferenceEquals(directContent.DataContext, ownerContext) && directContent.Text == "Owner changed",
    "Removing the presenter override restores the current owner context");
var itemContext = new NameViewModel { Name = "Item" };
contentHost.ContentTemplate = new FuncDataTemplate<NameViewModel>((_, _) =>
{
    var generated = new TextBlock();
    generated.Bind(TextBlock.TextProperty,
        new ReflectionBinding(nameof(NameViewModel.Name)) { Mode = BindingMode.OneWay });
    return generated;
});
contentHost.Content = itemContext;
contentWindow.UpdateLayout();
Dispatcher.UIThread.RunJobs();
var generatedContent = (TextBlock)actualPresenter.Child!;
Assert(!ReferenceEquals(generatedContent, directContent) &&
    ReferenceEquals(generatedContent.Parent, contentHost) &&
    ReferenceEquals(generatedContent.GetVisualParent(), actualPresenter) &&
    ReferenceEquals(generatedContent.DataContext, itemContext) && generatedContent.Text == "Item",
    "DataTemplate content gets the item context while keeping the distinct parents");
itemContext.Name = "Item changed";
Assert(generatedContent.Text == "Item changed", "Generated content follows the item source");
contentWindow.Close();
Console.WriteLine("OK: logical owner, visual presenter, inherited binding context and four RelativeSource states");

// Converter return values are not interchangeable, and their direction matters.
var converterModel = new NameViewModel { Name = "Ready" };
var converterDisplay = new TextBlock();
using var converterDisplayBinding = converterDisplay.Bind(TextBlock.TextProperty,
    new ReflectionBinding(nameof(NameViewModel.Name))
    {
        Source = converterModel,
        Mode = BindingMode.OneWay,
        FallbackValue = "Unavailable",
        TargetNullValue = "No name",
        Converter = new Avalonia.Data.Converters.FuncValueConverter<object, object?>(value => value switch
        {
            "hold" => BindingOperations.DoNothing,
            "missing" => AvaloniaProperty.UnsetValue,
            _ => value
        })
    });
var converterDisplayWindow = Show(converterDisplay);
Assert(converterDisplay.Text == "Ready", "Converter starts with the valid value");
converterModel.Name = "hold";
Assert(converterDisplay.Text == "Ready" && converterModel.Name == "hold",
    "DoNothing retains the target value but does not restore the source");
converterModel.Name = "missing";
Assert(converterDisplay.Text == "Unavailable", "UnsetValue uses the configured FallbackValue");
converterModel.Name = null;
Assert(converterDisplay.Text == "No name", "A real null uses TargetNullValue");
converterModel.Name = "Recovered";
Assert(converterDisplay.Text == "Recovered", "A later valid result updates normally");
converterDisplayWindow.Close();

var converterInputModel = new NameViewModel { Name = "Accepted" };
var converterInput = new TextBox();
using var converterInputBinding = converterInput.Bind(TextBox.TextProperty,
    new ReflectionBinding(nameof(NameViewModel.Name))
    {
        Source = converterInputModel,
        Mode = BindingMode.TwoWay,
        UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
        FallbackValue = "Unavailable",
        Converter = new Avalonia.Data.Converters.FuncValueConverter<object?, object?>(
            value => value,
            value => value switch
            {
                "draft" => BindingOperations.DoNothing,
                "missing" => AvaloniaProperty.UnsetValue,
                "invalid" => new BindingNotification(new FormatException("Synthetic invalid name"), BindingErrorType.DataValidationError),
                _ => value
            })
    });
var converterInputWindow = Show(converterInput);
Assert(converterInput.Text == "Accepted", "TwoWay binding starts with the source");
converterInput.SetCurrentValue(TextBox.TextProperty, "draft");
Assert(converterInput.Text == "draft" && converterInputModel.Name == "Accepted",
    "ConvertBack DoNothing preserves the source and does not clear the target draft");
converterInput.SetCurrentValue(TextBox.TextProperty, "invalid");
Assert(converterInputModel.Name == "Accepted", "A validation error notification prevents the source write");
var reverseUnsetThrows = false;
try
{
    converterInput.SetCurrentValue(TextBox.TextProperty, "missing");
}
catch (MissingMethodException ex) when (ex.StackTrace?.Contains("ReflectionConverter.TryConvert", StringComparison.Ordinal) == true)
{
    reverseUnsetThrows = true;
}
Assert(reverseUnsetThrows && converterInputModel.Name == "Accepted",
    "12.2.1 ReflectionBinding ConvertBack UnsetValue tries to instantiate System.String");
converterInput.SetCurrentValue(TextBox.TextProperty, "Next");
Assert(converterInputModel.Name == "Next" && converterInput.Text == "Next",
    "A later valid target update reaches the source");
converterInputWindow.Close();
Console.WriteLine("OK: converter DoNothing, UnsetValue and null in both directions");

var threadProbe = new TextBlock { Text = "before" };
bool rejected = Task.Run(() =>
{
    try
    {
        _ = threadProbe.Text;
        return false;
    }
    catch (InvalidOperationException)
    {
        Dispatcher.UIThread.Post(() => threadProbe.Text = "after");
        return true;
    }
}).GetAwaiter().GetResult();
Assert(rejected && threadProbe.Text == "before", "Direct worker access rejected; queued update not applied yet");
Dispatcher.UIThread.RunJobs();
Assert(threadProbe.Text == "after", "Posted update runs on the UI thread");

var properties = new PropertiesView();
window = Show(properties);
var fromStyle = properties.FindControl<StatusBadge>("FromStyle")!;
var local = properties.FindControl<StatusBadge>("FromLocalValue")!;
Assert(fromStyle.Caption == "From style" && fromStyle.CaptionLength == 10, "Style value and Direct Property");
Assert(local.Caption == "Local" && local.CaptionLength == 5, "Local override and Direct Property");
Assert(Texts(fromStyle).Contains("10") && Texts(local).Contains("5"), "Direct values appear in the template");
local.ClearValue(StatusBadge.CaptionProperty);
Assert(local.Caption == "From style" && local.CaptionLength == 10 && Texts(local).Contains("10"), "Clearing local value restores the style and updates the template");
// Equal-priority conditional styles and the order of matching setters.
var cascadeView = new PropertiesView();
cascadeView.Styles.Add(new Style(s => s.OfType<StatusBadge>().Class("warning").Class("urgent"))
{
    Setters = { new Setter(StatusBadge.CaptionProperty, "Specific") }
});
cascadeView.Styles.Add(new Style(s => s.OfType<StatusBadge>().Class("warning"))
{
    Setters = { new Setter(StatusBadge.CaptionProperty, "Later") }
});
var cascadeWindow = Show(cascadeView);
var cascadeBadge = cascadeView.FindControl<StatusBadge>("FromStyle")!;
void CascadeState(string step, string expected)
{
    Dispatcher.UIThread.RunJobs();
    cascadeWindow.UpdateLayout();
    Assert(cascadeBadge.Caption == expected && cascadeBadge.CaptionLength == expected.Length &&
        Texts(cascadeBadge).Contains(expected) && Texts(cascadeBadge).Contains(expected.Length.ToString()),
        $"{step}: effective style and visible template: {cascadeBadge.Caption}");
    Console.WriteLine($"Style {step}: {cascadeBadge.Caption}, {cascadeBadge.CaptionLength}");
}
CascadeState("base", "From style");
cascadeBadge.Classes.Add("warning");
CascadeState("warning", "Later");
cascadeBadge.Classes.Add("urgent");
CascadeState("both", "Later");
cascadeBadge.Caption = "Local";
CascadeState("local", "Local");
cascadeBadge.ClearValue(StatusBadge.CaptionProperty);
CascadeState("clear", "Later");
cascadeBadge.Classes.Remove("warning");
CascadeState("no warning", "From style");
cascadeView.Styles.Add(new Style(s => s.OfType<StatusBadge>().Class("warning").Class("urgent"))
{
    Setters = { new Setter(StatusBadge.CaptionProperty, "Last specific") }
});
cascadeBadge.Classes.Add("warning");
CascadeState("new last", "Last specific");
cascadeWindow.Close();
window.Activate();
Dispatcher.UIThread.RunJobs();

// Bind the second badge to an independent source. A programmatic current value
// changes the effective caption without disconnecting the OneWay binding.
var captionSource = new StatusBadge { Caption = "Source" };
using (local.Bind(StatusBadge.CaptionProperty, new ReflectionBinding(nameof(StatusBadge.Caption))
       {
           Source = captionSource,
           Mode = BindingMode.OneWay
       }))
{
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Source" && local.CaptionLength == 6 && Texts(local).Contains("Source"),
        "OneWay binding initially supplies the caption");
    local.SetCurrentValue(StatusBadge.CaptionProperty, "Temporary");
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Temporary" && local.CaptionLength == 9 &&
        Texts(local).Contains("Temporary") && Texts(local).Contains("9") && captionSource.Caption == "Source",
        "SetCurrentValue changes the visible effective value without modifying the OneWay source");
    captionSource.Caption = "Changed";
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Changed" && local.CaptionLength == 7 &&
        Texts(local).Contains("Changed") && Texts(local).Contains("7"),
        "The next source change replaces the current value through the still active binding");
}
Console.WriteLine("OK: Styled Property effective value, OneWay source and later binding update");
// A temporary Animation-priority value and the underlying local value are independent.
local.Caption = "Local";
Assert(local.GetBaseValue(StatusBadge.CaptionProperty).Value == "Local", "Local base value before override");
var temporary = local.SetValue(StatusBadge.CaptionProperty, "Overlay", BindingPriority.Animation);
Assert(temporary is not null && local.IsAnimating(StatusBadge.CaptionProperty) &&
    local.Caption == "Overlay" && local.CaptionLength == 7 &&
    local.GetBaseValue(StatusBadge.CaptionProperty).Value == "Local" &&
    Texts(local).Contains("Overlay"), "Animation priority masks the local value");
local.Caption = "Changed base";
Assert(local.Caption == "Overlay" && local.CaptionLength == 7 &&
    local.GetBaseValue(StatusBadge.CaptionProperty).Value == "Changed base",
    "A local assignment updates the base while overlay remains effective");
local.ClearValue(StatusBadge.CaptionProperty);
Assert(local.Caption == "Overlay" && local.GetBaseValue(StatusBadge.CaptionProperty).Value == "Changed base",
    "ClearValue during this animation-priority override does not remove the masked local value");
temporary!.Dispose();
Assert(!local.IsAnimating(StatusBadge.CaptionProperty) && local.Caption == "Changed base" &&
    local.CaptionLength == 12 && local.GetBaseValue(StatusBadge.CaptionProperty).Value == "Changed base" &&
    Texts(local).Contains("Changed base") && Texts(local).Contains("12"), "Disposal reveals the updated base");
local.ClearValue(StatusBadge.CaptionProperty);
Assert(local.Caption == "From style" && local.CaptionLength == 10 &&
    local.GetBaseValue(StatusBadge.CaptionProperty).Value == "From style" && Texts(local).Contains("10"),
    "ClearValue with the local value effective restores the style");
var unset = new StatusBadge();
Assert(unset.Caption == "Ready" && !unset.GetBaseValue(StatusBadge.CaptionProperty).HasValue,
    "The metadata default is effective but is not returned as an explicit base value");
Console.WriteLine("OK: Animation-priority value, masked local base and disposal");

// Local input intent, effective ancestor state and command permission are separate.
var availabilityCommand = new AvailabilityProbeCommand();
var availabilityButton = new Button { Content = "Run", Command = availabilityCommand };
var availabilityParent = new Border { Child = availabilityButton };
var availabilityWindow = Show(availabilityParent);
void CheckAvailability(bool localEnabled, bool effectiveEnabled, bool canExecute, int expectedCalls)
{
    Dispatcher.UIThread.RunJobs();
    Assert(availabilityButton.IsEnabled == localEnabled &&
        availabilityButton.IsEffectivelyEnabled == effectiveEnabled &&
        availabilityButton.Classes.Contains(":disabled") == !effectiveEnabled &&
        availabilityCommand.CanExecute(null) == canExecute,
        "Expected local, effective, pseudoclass and command states");
    Click(availabilityWindow, availabilityButton);
    Assert(availabilityCommand.Calls == expectedCalls, "Only enabled button clicks execute");
}
CheckAvailability(true, true, true, 1);
availabilityParent.IsEnabled = false;
CheckAvailability(true, false, true, 1);
availabilityCommand.SetAllowed(false);
availabilityParent.IsEnabled = true;
CheckAvailability(true, false, false, 1);
availabilityButton.IsEnabled = false;
availabilityCommand.SetAllowed(true);
CheckAvailability(false, false, true, 1);
availabilityButton.IsEnabled = true;
CheckAvailability(true, true, true, 2);
availabilityParent.IsEnabled = false;
availabilityButton.IsEnabled = false;
availabilityParent.IsEnabled = true;
CheckAvailability(false, false, true, 2);
availabilityButton.IsEnabled = true;
CheckAvailability(true, true, true, 3);
availabilityWindow.Close();
Console.WriteLine("OK: Local IsEnabled, effective ancestor state, command and click are separate");

// MaxLength limits insertion, not arbitrary values assigned to Text.
var limitedText = new TextBox { MaxLength = 3 };
var limitWindow = Show(limitedText);
Assert(limitedText.Focus(), "MaxLength probe obtains input focus");
limitWindow.KeyTextInput("ABCDE");
Dispatcher.UIThread.RunJobs();
Assert(limitedText.Text == "ABC", "Input is truncated to the three UTF-16 units");
limitedText.Text = "ABCDE";
Assert(limitedText.Text == "ABCDE", "Programmatically supplied text can exceed MaxLength");
limitedText.MaxLength = 2;
Assert(limitedText.Text == "ABCDE", "Lowering MaxLength does not truncate existing text");
limitedText.Text = "ABC";
limitedText.MaxLength = 3;
limitedText.SelectionStart = 1;
limitedText.SelectionEnd = 3;
limitWindow.KeyTextInput("XYZ");
Dispatcher.UIThread.RunJobs();
Assert(limitedText.Text == "AXY", "Selection replacement uses the available units after removing the selection");
limitedText.Text = "";
limitedText.MaxLength = 1;
limitWindow.KeyTextInput("\U0001F600");
Dispatcher.UIThread.RunJobs();
Assert(limitedText.Text is { Length: 1 } && char.IsHighSurrogate(limitedText.Text[0]),
    "One UTF-16 unit may retain only the high surrogate of an emoji");
limitedText.Text = "";
limitWindow.KeyTextInput("e\u0301");
Dispatcher.UIThread.RunJobs();
Assert(limitedText.Text == "e", "One UTF-16 unit may remove a combining mark");
limitedText.MaxLength = 0;
limitedText.Text = "";
limitWindow.KeyTextInput("ABCDE");
Dispatcher.UIThread.RunJobs();
Assert(limitedText.Text == "ABCDE", "Zero means no length limit");
limitWindow.Close();
Console.WriteLine("OK: TextBox MaxLength limits text input in UTF-16 units, not all property values");



// A lookup snapshot and a live resource expression have separate lifetimes.
const string captionKey = "Casebook.Caption.ResourceProbe";
properties.Resources[captionKey] = "Parent";
using (local.Bind(StatusBadge.CaptionProperty,
    new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension(captionKey)))
{
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Parent" && local.CaptionLength == 6 && Texts(local).Contains("Parent"),
        "The dynamic expression resolves the containing view's resource");
    Assert(local.TryFindResource(captionKey, out var initialResource) && Equals(initialResource, "Parent"),
        "A direct lookup resolves the same initial resource");
    fromStyle.Caption = (string)initialResource!;
    properties.Resources[captionKey] = "Changed";
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Changed" && local.CaptionLength == 7 && Texts(local).Contains("Changed") &&
        fromStyle.Caption == "Parent", "The live expression updates but an assigned lookup snapshot does not");
    local.Resources[captionKey] = "Near";
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Near" && local.CaptionLength == 4 && Texts(local).Contains("Near"),
        "A nearer resource shadows the view resource");
    properties.Resources[captionKey] = "Later";
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Near" && fromStyle.Caption == "Parent", "The shadowed resource does not change the effective caption");
    local.Resources[captionKey] = null;
    Dispatcher.UIThread.RunJobs();
    Assert(local.TryFindResource(captionKey, out var nullResource) && nullResource is null &&
        local.Caption == "Ready" && local.CaptionLength == 5 && Texts(local).Contains("Ready"),
        "A present null shadows the parent lookup, but the live expression publishes UnsetValue");
    local.Resources.Remove(captionKey);
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Later" && local.CaptionLength == 5 && Texts(local).Contains("Later"),
        "Removing the nearer resource reveals the latest parent value");
    properties.Resources.Remove(captionKey);
    Dispatcher.UIThread.RunJobs();
    Assert(!local.TryFindResource(captionKey, out _) && local.Caption == "Ready" &&
        local.CaptionLength == 5 && Texts(local).Contains("Ready"),
        "A missing key exposes the metadata default, not the existing style, in this local resource expression");
    properties.Resources[captionKey] = "Restored";
    Dispatcher.UIThread.RunJobs();
    Assert(local.Caption == "Restored" && local.CaptionLength == 8 && Texts(local).Contains("Restored"),
        "The same live expression observes a restored resource");
}
properties.Resources[captionKey] = "After disposal";
Dispatcher.UIThread.RunJobs();
Assert(local.Caption == "From style" && local.CaptionLength == 10 && fromStyle.Caption == "Parent",
    "Disposal ends the resource expression without changing the assigned snapshot");
properties.Resources.Remove(captionKey);
fromStyle.ClearValue(StatusBadge.CaptionProperty);
Console.WriteLine("OK: dynamic resource lookup, shadowing, removal, restoration and disposal");


window.Close();

var narrow = ReadLayout(320);
var wide = ReadLayout(560);
Assert(narrow.LabelColumn > 0 && Math.Abs(narrow.LabelColumn - wide.LabelColumn) < 0.1,
    "Auto label column stays the same");
Assert(wide.Editor > narrow.Editor && Math.Abs(wide.Editor - narrow.Editor - 240) < 2,
    "Star editor column receives the additional width");
Assert(narrow.Stacked && wide.Stacked, "Notes remain stacked in the right cell");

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

// A stale programmatic selection must not restore a detail that is no longer visible.
var workQueueModel = new WorkQueueViewModel();
var activeItem = workQueueModel.VisibleItems[0];
var completedItem = workQueueModel.VisibleItems[1];
workQueueModel.Selected = completedItem;
workQueueModel.OnlyOpen = true;
workQueueModel.Selected = completedItem;
Assert(workQueueModel.Selected is null && workQueueModel.Detail == "No item selected.",
    "A stale selection cannot resurrect an item excluded by the current filter");
workQueueModel.Selected = new QueueItem(activeItem.Name, activeItem.Detail);
Assert(workQueueModel.Selected is null, "A foreign value-equivalent record is not a visible instance");
workQueueModel.Selected = activeItem;
workQueueModel.Selected = completedItem;
Assert(ReferenceEquals(workQueueModel.Selected, activeItem) && workQueueModel.Detail.StartsWith("Open:"),
    "An excluded item cannot displace the current visible selection");
workQueueModel.Selected = new QueueItem(activeItem.Name, activeItem.Detail);
Assert(ReferenceEquals(workQueueModel.Selected, activeItem),
    "A value-equivalent object outside the fixed collection cannot replace the visible instance");
workQueueModel.Selected = null;
Assert(workQueueModel.Selected is null && workQueueModel.Detail == "No item selected.",
    "Explicit null still clears the visible selection");
workQueueModel.OnlyOpen = false;
workQueueModel.Selected = completedItem;
Assert(ReferenceEquals(workQueueModel.Selected, completedItem) && workQueueModel.Detail.StartsWith("Done:"),
    "The completed item can be selected again when it becomes visible");

var queue = new WorkQueueView();
window = Show(queue);
var filter = queue.FindControl<CheckBox>("OnlyOpenFilter")!;
var workItems = queue.FindControl<ListBox>("QueueItems")!;
var details = queue.FindControl<TextBlock>("QueueDetail")!;
var boundQueueModel = (WorkQueueViewModel)queue.DataContext!;
var previouslyVisible = boundQueueModel.VisibleItems[1];
Assert(workItems.ItemCount == 2 && details.Text == "No item selected.", "Work queue initial state");
workItems.SelectedIndex = 1;
Assert(details.Text?.StartsWith("Done:") == true, "Selected work item drives detail");
Click(window, filter);
Assert(workItems.ItemCount == 1 && workItems.SelectedIndex == -1 && details.Text == "No item selected.",
    "Filtering removes completed entries and clears stale detail");
boundQueueModel.Selected = previouslyVisible;
Dispatcher.UIThread.RunJobs();
Assert(workItems.SelectedIndex == -1 && boundQueueModel.Selected is null && details.Text == "No item selected.",
    "A programmatic hidden selection does not restore stale bound details");
workItems.SelectedIndex = 0;
Assert(details.Text?.StartsWith("Open:") == true, "Filtered list still updates detail");
boundQueueModel.Selected = previouslyVisible;
Dispatcher.UIThread.RunJobs();
Assert(workItems.SelectedIndex == 0 && ReferenceEquals(boundQueueModel.Selected, boundQueueModel.VisibleItems[0])
    && details.Text?.StartsWith("Open:") == true, "A hidden selection does not displace a visible selection");
Click(window, filter);
Assert(workItems.ItemCount == 2 && workItems.SelectedIndex == -1 && details.Text == "No item selected.",
    "Disabling filter restores the list and clears selection and detail");
workItems.SelectedIndex = 1;
Assert(ReferenceEquals(boundQueueModel.Selected, previouslyVisible) && details.Text?.StartsWith("Done:") == true,
    "The completed item can be selected in the view again");
window.Close();
Console.WriteLine("OK: Work Queue rejects hidden and foreign programmatic selections, preserves valid selection, and restores normal selection after unfiltering");

var threshold = new ThresholdView();
window = Show(threshold);
var model = (ThresholdViewModel)threshold.DataContext!;
var draft = threshold.FindControl<NumericUpDown>("DraftInput")!;
var hint = threshold.FindControl<TextBlock>("DraftHint")!;
var apply = threshold.FindControl<Button>("ApplyButton")!;
var applied = threshold.FindControl<TextBlock>("AppliedValue")!;
Assert(draft.Value == 40 && model.Applied == 40 && apply.IsEffectivelyEnabled, "Initial threshold state");
var editor = draft.GetVisualDescendants().OfType<TextBox>().Single();
Assert(editor.Focus(), "Numeric text editor receives keyboard focus");
editor.SelectAll();
window.KeyTextInput("65");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(model.Draft == 65 && model.Applied == 40 && applied.Text == "Applied: 40 %",
    "A valid draft updates the ViewModel without applying itself");
Click(window, apply);
Assert(model.Applied == 65 && applied.Text == "Applied: 65 %", "Button applies the valid draft");
draft.Value = 95;
Dispatcher.UIThread.RunJobs();
Assert(model.Draft == 95 && !apply.IsEffectivelyEnabled && hint.Text == "Allowed range: 10–90 %.",
    "Business range is narrower than the editing range");
model.ApplyCommand.Execute(null);
Assert(model.Applied == 65, "Direct command invocation is also guarded");
model.Draft = null;
Dispatcher.UIThread.RunJobs();
Assert(draft.Value is null && !apply.IsEffectivelyEnabled && hint.Text == "Enter a value.",
    "An empty draft round-trips and does not change the applied value");
model.Draft = 10;
Dispatcher.UIThread.RunJobs();
Assert(draft.Value == 10 && apply.IsEffectivelyEnabled, "A valid boundary enables the button again");
Click(window, apply);
Assert(model.Applied == 10, "Lower boundary is inclusive");
// Value is not the raw editing text. Observe a failed parse after a valid, unapplied draft.
Assert(editor.Focus(), "Threshold editor regains focus");
editor.SelectAll();
window.KeyTextInput("72");
Dispatcher.UIThread.RunJobs();
Assert(model.Draft == 72 && model.Applied == 10 && apply.IsEffectivelyEnabled,
    "A valid text edit can update Draft even before Enter");
editor.SelectAll();
window.KeyTextInput("not a number");
Dispatcher.UIThread.RunJobs();
Assert(editor.Text == "not a number" && draft.Value == 72 && model.Draft == 72
    && model.Applied == 10 && apply.IsEffectivelyEnabled,
    "Invalid raw text preserves the last parsed draft and does not disable a Value-only command");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(editor.Text == "not a number" && model.Draft == 72 && model.Applied == 10
    && apply.IsEffectivelyEnabled, "Failed Enter leaves the raw invalid text visible");
Click(window, apply);
Dispatcher.UIThread.RunJobs();
Assert(editor.Text == "72" && draft.Value == 72 && model.Draft == 72
    && model.Applied == 72 && applied.Text == "Applied: 72 %",
    "Actual Apply click loses editor focus, restores parsed text and applies the earlier draft");
Console.WriteLine("OK: NumericUpDown invalid raw text, retained Value, failed Enter and focus-loss Apply of the previous draft");
window.Close();

var profiles = new ProfileSelectionView();
window = Show(profiles);
var profileModel = (ProfileSelectionViewModel)profiles.DataContext!;
var picker = profiles.FindControl<ComboBox>("ProfilePicker")!;
var profileDetail = profiles.FindControl<TextBlock>("ProfileDetail")!;
Assert(picker.ItemCount == 2 && picker.SelectedItem is null && profileDetail.Text == "No output profile selected.",
    "Both profiles are available without an initial selection");
Assert(picker.Focus(), "Profile picker receives focus");
window.KeyPressQwerty(PhysicalKey.F4, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(picker.IsDropDownOpen, "F4 opens the ComboBox");
window.KeyPressQwerty(PhysicalKey.ArrowDown, Avalonia.Input.RawInputModifiers.None);
window.KeyPressQwerty(PhysicalKey.ArrowDown, Avalonia.Input.RawInputModifiers.None);
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(!picker.IsDropDownOpen && profileModel.SelectedProfile is { } selected
    && ReferenceEquals(profileModel.Profiles[1], selected)
    && profileDetail.Text == "print: Full-resolution output for printing."
    && Texts(picker).Contains(selected.Name),
    "Keyboard selection updates the actual model object and shows its label and details");
profileModel.SelectedProfile = null;
Dispatcher.UIThread.RunJobs();
Assert(picker.SelectedItem is null && profileDetail.Text == "No output profile selected.",
    "Clearing the ViewModel clears both the UI selection and the details");

var savedProfileId = profiles.FindControl<TextBox>("SavedProfileId")!;
var restoreProfile = profiles.FindControl<Button>("RestoreProfileButton")!;
var profileChanges = 0;
profileModel.PropertyChanged += (_, e) =>
{
    if (e.PropertyName == nameof(ProfileSelectionViewModel.SelectedProfile))
        profileChanges++;
};
void RestoreProfileState(string id, int expectedIndex, int changes)
{
    savedProfileId.Text = id;
    ClickAt(window, restoreProfile);
    Dispatcher.UIThread.RunJobs();
    var expected = expectedIndex < 0 ? null : profileModel.Profiles[expectedIndex];
    Assert(ReferenceEquals(profileModel.SelectedProfile, expected) &&
        ReferenceEquals(picker.SelectedItem, expected) && picker.SelectedIndex == expectedIndex,
        "Restored ID resolves to the current list instance, or clears selection");
    Assert(profileDetail.Text == (expected is null ? "No output profile selected." :
        $"{expected.Id}: {expected.Description}") && profileChanges == changes,
        "Restored ID updates the dependent detail and does not duplicate selection notifications");
    if (expected is not null)
        Assert(Texts(picker).Contains(expected.Name), "Restored label comes from the current item template");
    Console.WriteLine($"Profile restore {id}: index={picker.SelectedIndex}; changes={profileChanges}; detail={profileDetail.Text}");
}
RestoreProfileState("print", 1, 1);
RestoreProfileState("print", 1, 1);
RestoreProfileState("missing", -1, 2);
RestoreProfileState("preview", 0, 3);
RestoreProfileState("Preview", -1, 4);
RestoreProfileState("print", 1, 5);
RestoreProfileState("", -1, 6);
window.Close();

// A separate synthetic ComboBox uses the same OutputProfile model but a scalar selection key.
var firstDuplicate = new OutputProfile("shared", "First profile", "First object");
var secondDuplicate = new OutputProfile("shared", "Second profile", "Second object");
var uniqueProfile = new OutputProfile("unique", "Unique profile", "Unique object");
var itemTemplate = new FuncDataTemplate<OutputProfile>((item, _) => new TextBlock { Text = item?.Name ?? string.Empty });
var selectionTemplate = new FuncDataTemplate<OutputProfile>((item, _) => new TextBlock { Text = item is null ? string.Empty : "ID: " + item.Id });
var valuePicker = new ComboBox
{
    ItemsSource = new[] { firstDuplicate, secondDuplicate, uniqueProfile },
    SelectedValueBinding = new Binding(nameof(OutputProfile.Id)),
    ItemTemplate = itemTemplate,
    SelectionBoxItemTemplate = selectionTemplate
};
var valueWindow = Show(valuePicker);
valuePicker.SelectedValue = "shared";
Dispatcher.UIThread.RunJobs();
valueWindow.UpdateLayout();
Assert(ReferenceEquals(valuePicker.SelectedItem, firstDuplicate) && valuePicker.SelectedIndex == 0 &&
    Equals(valuePicker.SelectedValue, "shared") && ReferenceEquals(valuePicker.SelectionBoxItem, firstDuplicate) &&
    Texts(valuePicker).Contains("ID: shared"),
    "Assigning a matching scalar key selects the first matching item, with a separate closed-box template");
valuePicker.SelectedIndex = 1;
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(valuePicker.SelectedItem, secondDuplicate) && Equals(valuePicker.SelectedValue, "shared"),
    "Different selected objects can share the same scalar key");
valuePicker.SelectedValue = "shared";
Assert(ReferenceEquals(valuePicker.SelectedItem, secondDuplicate),
    "Reassigning the unchanged scalar key does not force the first object to be selected");
valuePicker.SelectedValue = "unique";
Assert(ReferenceEquals(valuePicker.SelectedItem, uniqueProfile) && valuePicker.SelectedIndex == 2,
    "A different matching key selects the corresponding object");
valuePicker.SelectedValue = "missing";
Dispatcher.UIThread.RunJobs();
Assert(valuePicker.SelectedItem is null && valuePicker.SelectedIndex == -1 &&
    Equals(valuePicker.SelectedValue, "missing") && valuePicker.SelectionBoxItem is null,
    "An unmatched scalar request can remain even when no object is selected");
valuePicker.SelectedValue = "shared";
valuePicker.SelectionBoxItemTemplate = null;
Dispatcher.UIThread.RunJobs();
valueWindow.UpdateLayout();
Assert(ReferenceEquals(valuePicker.SelectedItem, firstDuplicate) &&
    ReferenceEquals(valuePicker.SelectionBoxItemTemplate, itemTemplate) && Texts(valuePicker).Contains("First profile"),
    "Removing the closed-box override restores the item template without changing selection");
valuePicker.SelectedValue = null;
Assert(valuePicker.SelectedIndex == -1 && valuePicker.SelectedItem is null &&
    valuePicker.SelectedValue is null && valuePicker.SelectionBoxItem is null, "Explicit null clears the selection");
valueWindow.Close();
Console.WriteLine("OK: ComboBox value key, duplicate/missing match and selection-box presentation");

var preview = new PreviewSwitchView();
var switchControl = preview.FindControl<ToggleSwitch>("PreviewSwitch")!;
// Check the final geometry, not an intermediate animation frame.
switchControl.KnobTransitions = new Avalonia.Animation.Transitions();
window = Show(preview);
var switchModel = (PreviewSwitchViewModel)preview.DataContext!;
var switchStatus = preview.FindControl<TextBlock>("PreviewStatus")!;
var switchTrack = switchControl.GetVisualDescendants().OfType<Panel>()
    .Single(x => x.Name == "PART_SwitchKnob");
var switchKnob = switchControl.GetVisualDescendants().OfType<Panel>()
    .Single(x => x.Name == "PART_MovingKnobs");
var switchTravel = switchTrack.Bounds.Width;
Assert(switchTravel > 0, "The actual Fluent switch track has a nonzero travel");
Assert(switchControl.IsChecked == false && !switchModel.PreviewEnabled &&
       switchStatus.Text == "Preview disabled in this window", "ToggleSwitch starts off");
Assert(switchControl.Classes.Contains(":unchecked") && Canvas.GetLeft(switchKnob) == 0,
    "Initial pseudo-class and final knob position agree with the unchecked state");
Click(window, switchControl);
Assert(switchControl.IsChecked == true && switchModel.PreviewEnabled &&
       switchStatus.Text == "Preview enabled in this window", "Turning on updates the view model and text");
Assert(switchControl.Classes.Contains(":checked") && Canvas.GetLeft(switchKnob) == switchTravel,
    "Actual click on updates the checked style and knob separately");
Click(window, switchControl);
Assert(switchControl.IsChecked == false && !switchModel.PreviewEnabled &&
       switchStatus.Text == "Preview disabled in this window", "Turning off updates the view model and text again");
Assert(switchControl.Classes.Contains(":unchecked") && Canvas.GetLeft(switchKnob) == 0,
    "Actual click off returns the knob and unchecked style");
switchModel.PreviewEnabled = true;
Dispatcher.UIThread.RunJobs();
Assert(switchControl.IsChecked == true && switchStatus.Text == "Preview enabled in this window",
    "View model can turn the switch on");
Assert(switchControl.Classes.Contains(":checked") && Canvas.GetLeft(switchKnob) == switchTravel,
    "ViewModel-driven on updates the knob and checked style");
switchModel.PreviewEnabled = false;
Dispatcher.UIThread.RunJobs();
Assert(switchControl.IsChecked == false && switchStatus.Text == "Preview disabled in this window",
    "View model can turn the switch off");
Assert(switchControl.Classes.Contains(":unchecked") && Canvas.GetLeft(switchKnob) == 0,
    "ViewModel-driven off updates the knob and unchecked style");
window.Close();

var displayName = new DisplayNameView();
window = Show(displayName);
var nameState = (DisplayNameViewModel)displayName.DataContext!;
var nameInput = displayName.FindControl<TextBox>("DisplayNameInput")!;
var applyName = displayName.FindControl<Button>("ApplyNameButton")!;
var appliedName = displayName.FindControl<TextBlock>("AppliedNameText")!;
Assert(nameInput.Text == "Guest" && appliedName.Text == "Guest"
    && !DataValidationErrors.GetHasErrors(nameInput), "Valid initial display name");
Assert(nameInput.Focus(), "Display name input receives focus");
nameInput.SelectAll();
window.KeyTextInput("Al");
Dispatcher.UIThread.RunJobs();
Assert(nameState.DraftName == "Al" && DataValidationErrors.GetHasErrors(nameInput)
    && Texts(displayName).Contains("Use at least three characters.")
    && !applyName.IsEffectivelyEnabled && appliedName.Text == "Guest",
    "Typed short name reaches binding validation, shows the message and disables Apply");
nameInput.SelectAll();
window.KeyTextInput("  Ada  ");
Dispatcher.UIThread.RunJobs();
Assert(!DataValidationErrors.GetHasErrors(nameInput) && applyName.IsEffectivelyEnabled
    && appliedName.Text == "Guest", "Correction clears the error without applying the draft");
Click(window, applyName);
Assert(nameState.AppliedName == "Ada" && appliedName.Text == "Ada", "Apply commits the trimmed name");
Assert(nameInput.Focus(), "Display name input can be edited again");
nameInput.SelectAll();
window.KeyTextInput(" ");
Dispatcher.UIThread.RunJobs();
Assert(DataValidationErrors.GetHasErrors(nameInput) && Texts(displayName).Contains("Enter a display name.")
    && !applyName.IsEffectivelyEnabled, "Whitespace-only input is rejected with a different message");
nameState.ApplyCommand.Execute(null);
Assert(nameState.AppliedName == "Ada" && appliedName.Text == "Ada",
    "Invalid input after Apply cannot replace the last valid value");
// .NET strings contain UTF-16 code units; the form's minimum is text elements.
foreach (var (unicodeDraft, expectedLength, expectedValid) in new[]
{
    ("😀a", 3, false),
    ("a\u0301b", 3, false),
    ("👩‍💻", 5, false),
    ("😀ab", 4, true),
    ("a\u0301bc", 4, true),
    ("  👩‍💻ab  ", 7, true)
})
{
    var previous = nameState.AppliedName;
    Assert(nameInput.Focus(), "Unicode display name input receives focus");
    nameInput.SelectAll();
    window.KeyTextInput(unicodeDraft);
    Dispatcher.UIThread.RunJobs();
    var trimmed = unicodeDraft.Trim();
    Assert(trimmed.Length == expectedLength, "Fixture has the expected UTF-16 length");
    Assert((new System.Globalization.StringInfo(trimmed).LengthInTextElements >= 3) == expectedValid, "Fixture text-element threshold matches expected rule");
    Assert(nameState.DraftName == unicodeDraft && nameInput.Text == unicodeDraft, "Unicode draft survives actual input and binding");
    Assert(!DataValidationErrors.GetHasErrors(nameInput) == expectedValid
        && applyName.IsEffectivelyEnabled == expectedValid
        && nameState.ApplyCommand.CanExecute(null) == expectedValid,
        "Validation and button use text elements, not the UTF-16 length: " + unicodeDraft);
    Assert(appliedName.Text == previous, "Typing never applies a Unicode draft");
    if (expectedValid)
        Click(window, applyName);
    else
        nameState.ApplyCommand.Execute(null); // direct caller cannot bypass validation
    Assert(nameState.AppliedName == (expectedValid ? trimmed : previous)
        && appliedName.Text == nameState.AppliedName,
        "Apply trims only; rejected text cannot replace the prior value");
}
Console.WriteLine("OK: Unicode minimum length and raw draft preservation (six cases)");
window.Close();

var numericView = new NumericDoseView();
window = Show(numericView);
var numericModel = (NumericDoseViewModel)numericView.DataContext!;
var numeric = numericView.FindControl<NumericUpDown>("QuantityInput")!;
var numericInput = numeric.GetVisualDescendants().OfType<TextBox>().Single(x => x.Name == "PART_TextBox");
var numericIncrease = numeric.GetVisualDescendants().OfType<RepeatButton>().Single(x => x.Name == "PART_IncreaseButton");
Assert(numeric.Value == 2m && numericInput.Text == "2,00", "NumericUpDown starts from the model with German formatting");
numericInput.Text = "2,25";
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 2.25m && numericModel.PreviewQuantity == 2.25m,
    "Typed decimal is not rounded to the spinner increment");
Click(window, numericIncrease);
Assert(numeric.Value == 2.75m && numericModel.PreviewQuantity == 2.75m,
    "The spinner adds exactly the configured increment");
numericInput.Text = "6,00";
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 5m && numericModel.PreviewQuantity == 5m,
    "Typed numeric overflow is clamped when ClipValueToMinMax is enabled");
numericModel.PreviewQuantity = 3.25m;
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 3.25m && numericInput.Text == "3,25",
    "A model update is formatted and shown");
numeric.ClipValueToMinMax = false;
numericInput.Text = "6,00";
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 3.25m && numericModel.PreviewQuantity == 3.25m,
    "Disabling clipping rejects an out-of-range text edit");
numericInput.Text = string.Empty;
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value is null && numericModel.PreviewQuantity is null, "Clearing the field propagates null, not zero");
// Display precision is not the precision of the bound decimal.
numeric.ClipValueToMinMax = true;
numericModel.PreviewQuantity = 2.346m;
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 2.346m && numericModel.PreviewQuantity == 2.346m && numericInput.Text == "2,35",
    "F2 shows a rounded spelling without changing the imported decimal");
numericInput.Focus();
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 2.346m && numericModel.PreviewQuantity == 2.346m,
    "Enter on the exact formatted text retains the original value");
numericInput.Text = "2,350";
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 2.350m && numericModel.PreviewQuantity == 2.350m,
    "A different parseable spelling updates the underlying decimal");
numericModel.PreviewQuantity = 2.346m;
Dispatcher.UIThread.RunJobs();
numeric.FormatString = "F1";
Dispatcher.UIThread.RunJobs();
Assert(numeric.Value == 2.346m && numericModel.PreviewQuantity == 2.346m && numericInput.Text == "2,3",
    "Changing the display format does not quantize the value");
Click(window, numericIncrease);
Assert(numeric.Value == 2.846m && numericModel.PreviewQuantity == 2.846m && numericInput.Text == "2,8",
    "Spin uses the retained decimal, not the rounded spelling");
Console.WriteLine("OK: NumericUpDown F2 display, unchanged Enter, changed spelling, F1 and spinner precision");
Console.WriteLine("OK: NumericUpDown text, spinner, clipping and two-way binding");
window.Close();

var sliderView = new SliderPreviewView();
window = Show(sliderView);
var sliderModel = (SliderPreviewViewModel)sliderView.DataContext!;
var slider = sliderView.FindControl<Slider>("PreviewSlider")!;
var sliderText = sliderView.FindControl<TextBlock>("PreviewValueText")!;
Assert(slider.Value == 20 && sliderText.Text == "Preview: 20 %", "Slider displays the initial ViewModel value");
Assert(slider.Focus(), "Slider receives keyboard focus");
window.KeyPressQwerty(PhysicalKey.ArrowRight, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(slider.Value == 30 && sliderModel.PreviewValue == 30 && sliderText.Text == "Preview: 30 %",
    "ArrowRight advances to the next tick instead of stopping at 22 or returning to 20");
window.KeyPressQwerty(PhysicalKey.ArrowLeft, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(slider.Value == 20 && sliderModel.PreviewValue == 20, "ArrowLeft moves to the previous tick");
sliderModel.PreviewValue = 23;
Dispatcher.UIThread.RunJobs();
Assert(slider.Value == 23 && sliderText.Text == "Preview: 23 %",
    "A model update between ticks is not rounded by the Slider binding");
sliderModel.PreviewValue = 120;
Dispatcher.UIThread.RunJobs();
Assert(slider.Value == 100, "RangeBase still clamps a bound value outside the range");
window.Close();

var progressView = new ProgressView();
window = Show(progressView);
var itemProgress = progressView.FindControl<ProgressBar>("ItemProgress")!;
var progressStatus = progressView.FindControl<TextBlock>("ProgressStatus")!;
var progressNext = progressView.FindControl<Button>("AdvanceProgress")!;
Assert(itemProgress.IsIndeterminate && itemProgress.ShowProgressText
    && progressStatus.IsEffectivelyVisible && progressStatus.Text == "Finding items; total unknown.",
    "Unknown total has indeterminate mode and a visible status");
Click(window, progressNext);
Assert(!itemProgress.IsIndeterminate && itemProgress.Minimum == 0 && itemProgress.Maximum == 4
    && itemProgress.Value == 1 && progressStatus.Text == "Processed 1 of 4 items.",
    "The first step switches to determinate progress and shows a count");
Click(window, progressNext);
Assert(!itemProgress.IsIndeterminate && itemProgress.Value == itemProgress.Maximum
    && progressStatus.IsEffectivelyVisible && progressStatus.Text == "Finished: 4 of 4 items."
    && !progressNext.IsEffectivelyEnabled, "Completion is displayed and stops the demo");
var progressModel = (ProgressViewModel)progressView.DataContext!;
// A display range is not proof of completed work. Change only the view's bounds.
void VerifyProgress(string label, double minimum, double maximum, double value,
    double percentage, bool indeterminate)
{
    Dispatcher.UIThread.RunJobs();
    window.UpdateLayout();
    Assert(progressModel.CompletedItems == 4 && progressModel.Status == "Finished: 4 of 4 items.",
        $"{label}: the OneWay binding leaves the operation's completed count unchanged");
    Assert(itemProgress.Minimum == minimum && itemProgress.Maximum == maximum &&
        itemProgress.Value == value && itemProgress.Percentage == percentage &&
        itemProgress.IsIndeterminate == indeterminate,
        $"{label}: actual RangeBase and ProgressBar values");
    Console.WriteLine($"OK: ProgressBar {label}: Model=4; Min={minimum}; Max={maximum}; Value={value}; Percent={percentage}; Indeterminate={indeterminate}");
}
VerifyProgress("complete", 0, 4, 4, 100, false);
itemProgress.Maximum = 2;
VerifyProgress("reduced range", 0, 2, 2, 100, false);
itemProgress.Maximum = 8;
VerifyProgress("expanded range", 0, 8, 4, 50, false);
itemProgress.Minimum = 8;
VerifyProgress("equal bounds", 8, 8, 8, 100, false);
itemProgress.IsIndeterminate = true;
itemProgress.Minimum = 0;
itemProgress.Maximum = 16;
VerifyProgress("unknown total", 0, 16, 4, 100, true);
itemProgress.IsIndeterminate = false;
VerifyProgress("known total", 0, 16, 4, 25, false);
window.Close();

var reviewChoice = new ReviewChoiceView();
window = Show(reviewChoice);
var reviewChoiceModel = (ReviewChoiceViewModel)reviewChoice.DataContext!;
var draftChoice = reviewChoice.FindControl<CheckBox>("DraftChoice")!;
var draftDecision = reviewChoice.FindControl<TextBlock>("DraftDecision")!;
var onlyUnread = reviewChoice.FindControl<CheckBox>("OnlyUnread")!;
Assert(draftChoice.IsChecked == false && draftDecision.Text == "No: leave the draft out.",
    "The draft check box starts with an explicit no");
Click(window, draftChoice);
Assert(draftChoice.IsChecked == true && reviewChoiceModel.IncludeDraft == true
    && draftDecision.Text == "Yes: include the draft.", "First click writes true to the model");
Click(window, draftChoice);
Assert(draftChoice.IsChecked is null && reviewChoiceModel.IncludeDraft is null
    && draftDecision.Text == "Not decided yet.", "Second click writes null and reports uncertainty");
Click(window, draftChoice);
Assert(draftChoice.IsChecked == false && reviewChoiceModel.IncludeDraft == false
    && draftDecision.Text == "No: leave the draft out.", "Third click writes false");
reviewChoiceModel.IncludeDraft = null;
Dispatcher.UIThread.RunJobs();
Assert(draftChoice.IsChecked is null && draftDecision.Text == "Not decided yet.",
    "A model update returns through the bindings to the rendered view");
// Disabling the third click state is not a coercion of the nullable value.
var checkedChanges = 0;
draftChoice.IsCheckedChanged += (_, _) => checkedChanges++;
draftChoice.IsThreeState = false;
Dispatcher.UIThread.RunJobs();
Assert(draftChoice.IsChecked is null && reviewChoiceModel.IncludeDraft is null
    && draftChoice.Classes.Contains(":indeterminate") && checkedChanges == 0,
    "Switching to binary mode does not coerce null or raise IsCheckedChanged");
Click(window, draftChoice);
Assert(draftChoice.IsChecked == false && reviewChoiceModel.IncludeDraft == false
    && draftChoice.Classes.Contains(":unchecked") && checkedChanges == 1,
    "A click from indeterminate enters false even in binary mode");
Click(window, draftChoice);
Assert(draftChoice.IsChecked == true && reviewChoiceModel.IncludeDraft == true
    && draftChoice.Classes.Contains(":checked") && checkedChanges == 2,
    "Next binary click enters true");
Click(window, draftChoice);
Assert(draftChoice.IsChecked == false && reviewChoiceModel.IncludeDraft == false
    && checkedChanges == 3, "Binary click from true returns directly to false");
reviewChoiceModel.IncludeDraft = null;
Dispatcher.UIThread.RunJobs();
Assert(draftChoice.IsChecked is null && draftDecision.Text == "Not decided yet."
    && draftChoice.Classes.Contains(":indeterminate") && checkedChanges == 4,
    "A null model value still reaches the binary-mode CheckBox");
draftChoice.IsThreeState = true;
Dispatcher.UIThread.RunJobs();
Assert(draftChoice.IsChecked is null && checkedChanges == 4,
    "Re-enabling three-state also leaves the current value unchanged");
Console.WriteLine("OK: CheckBox binary mode changes the click cycle without coercing nullable model state");
Assert(!onlyUnread.IsThreeState && onlyUnread.IsChecked == false, "Binary check box starts unchecked");
Click(window, onlyUnread);
Assert(onlyUnread.IsChecked == true && reviewChoiceModel.IncludeDraft is null,
    "The binary check box checks without affecting the draft choice");
Click(window, onlyUnread);
Assert(onlyUnread.IsChecked == false && reviewChoiceModel.IncludeDraft is null,
    "The binary click cycle returns straight to false");
window.Close();

var radio = new RadioChoiceView();
window = Show(radio);
var density = (RadioChoiceViewModel)radio.DataContext!;
var compact = radio.FindControl<RadioButton>("Compact")!;
var detailed = radio.FindControl<RadioButton>("Detailed")!;
var export = radio.FindControl<RadioButton>("Export")!;
var leftA = radio.FindControl<RadioButton>("LeftA")!;
var leftB = radio.FindControl<RadioButton>("LeftB")!;
var rightA = radio.FindControl<RadioButton>("RightA")!;
var rightB = radio.FindControl<RadioButton>("RightB")!;
Assert(compact.IsChecked == true && detailed.IsChecked == false
    && density.Density == PreviewDensity.Compact, "Bound selection starts with Compact");
Click(window, export);
Click(window, detailed);
Assert(detailed.IsChecked == true && compact.IsChecked == false
    && density.Density == PreviewDensity.Detailed && export.IsChecked == true,
    "Same name spans containers while a different named group stays selected");
Click(window, detailed);
Assert(detailed.IsChecked == true && density.Density == PreviewDensity.Detailed,
    "Clicking the same selected option does not clear it");
density.Density = PreviewDensity.Compact;
Dispatcher.UIThread.RunJobs();
Assert(compact.IsChecked == true && detailed.IsChecked == false,
    "Model updates both projections back into the view");
Click(window, leftA);
Click(window, rightA);
Click(window, leftB);
Assert(leftA.IsChecked == false && leftB.IsChecked == true
    && rightA.IsChecked == true && rightB.IsChecked == false,
    "Unnamed groups use logical siblings, not the whole window");
Click(window, rightB);
Assert(rightB.IsChecked == true && rightA.IsChecked == false
    && leftB.IsChecked == true && compact.IsChecked == true && export.IsChecked == true,
    "Other unnamed siblings form a separate group without touching named groups");
window.Close();

// Independent oracle: bindings can deselect the other item without a working GroupName.
var namedLeft = new RadioButton { GroupName = "Standalone", Content = "Left" };
var namedRight = new RadioButton { GroupName = "Standalone", Content = "Right" };
var namedOther = new RadioButton { GroupName = "Independent", Content = "Other" };
window = Show(new StackPanel
{
    Children =
    {
        new StackPanel { Children = { namedLeft, namedOther } },
        new StackPanel { Children = { namedRight } }
    }
});
Click(window, namedLeft);
Click(window, namedOther);
Assert(namedLeft.IsChecked == true && namedOther.IsChecked == true,
    "Different names may both remain selected");
Click(window, namedRight);
Assert(namedLeft.IsChecked == false && namedRight.IsChecked == true && namedOther.IsChecked == true,
    "Same named group deselects across containers even without bindings");
window.Close();

// Moving a checked radio between named groups only registers it; it does not reconcile existing checks.
var regroupA = new RadioButton { GroupName = "Dynamic-A", Content = "A" };
var regroupB = new RadioButton { GroupName = "Dynamic-B", Content = "B" };
var regroupC = new RadioButton { GroupName = "Dynamic-A", Content = "C" };
window = Show(new StackPanel { Children = { regroupA, regroupB, regroupC } });
Click(window, regroupA);
Click(window, regroupB);
Assert(regroupA.IsChecked == true && regroupB.IsChecked == true && regroupC.IsChecked == false,
    "Separate groups start with two independent selections");
regroupB.GroupName = "Dynamic-A";
Dispatcher.UIThread.RunJobs();
Assert(regroupA.IsChecked == true && regroupB.IsChecked == true && regroupC.IsChecked == false,
    "Changing GroupName alone does not normalize existing checked values");
Click(window, regroupB);
Assert(regroupA.IsChecked == true && regroupB.IsChecked == true,
    "Clicking an already checked member does not initiate a new checked transition");
Click(window, regroupC);
Assert(regroupA.IsChecked == false && regroupB.IsChecked == false && regroupC.IsChecked == true,
    "A new checked transition reconciles the current named group");
regroupC.IsChecked = false;
Assert(regroupA.IsChecked == false && regroupB.IsChecked == false && regroupC.IsChecked == false,
    "Programmatic deselection does not select a replacement automatically");
Click(window, regroupA);
Assert(regroupA.IsChecked == true && regroupB.IsChecked == false && regroupC.IsChecked == false,
    "The group can obtain an exclusive selection again");
window.Close();
Console.WriteLine("OK: RadioButton regrouping, unchanged click, new check and explicit empty selection");

var pendingPreviews = new List<(string Option, CancellationToken Token, TaskCompletionSource<string> Result)>();
var asyncPreview = new AsyncPreviewView((option, token) =>
{
    var result = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    pendingPreviews.Add((option, token, result));
    // Deliberately ignores cancellation: the late result must reach the publication gate.
    return result.Task;
});
window = Show(asyncPreview);
var startA = asyncPreview.FindControl<Button>("PreviewA")!;
var startB = asyncPreview.FindControl<Button>("PreviewB")!;
var cancel = asyncPreview.FindControl<Button>("CancelPreviewButton")!;
var previewStatus = asyncPreview.FindControl<TextBlock>("PreviewStatusText")!;
var previewResult = asyncPreview.FindControl<TextBlock>("PreviewResultText")!;
Click(window, startA);
var a = asyncPreview.LastRequest;
Assert(pendingPreviews.Count == 1 && pendingPreviews[0].Option == "A"
    && previewStatus.Text == "Loading A" && previewResult.Text == "", "A starts from the actual view");
Click(window, cancel);
Assert(pendingPreviews[0].Token.IsCancellationRequested && previewStatus.Text == "Canceled"
    && previewResult.Text == "", "Cancel invalidates A and never presents it as ready");
Click(window, startB);
var b = asyncPreview.LastRequest;
Assert(pendingPreviews.Count == 2 && pendingPreviews[1].Option == "B"
    && previewStatus.Text == "Loading B", "B is the new active request");
pendingPreviews[1].Result.SetResult("Preview B");
FinishOnUi(b);
Assert(previewStatus.Text == "Ready" && previewResult.Text == "Preview B", "B publishes successfully");
pendingPreviews[0].Result.SetResult("Preview A");
FinishOnUi(a);
Assert(previewStatus.Text == "Ready" && previewResult.Text == "Preview B", "Completed late A cannot overwrite B");

Click(window, startA);
var failed = asyncPreview.LastRequest;
pendingPreviews[2].Result.SetException(new InvalidOperationException("Synthetic failure"));
FinishOnUi(failed);
Assert(previewStatus.Text == "Preview failed" && previewResult.Text == "", "Failure is not a ready preview");

Click(window, startB);
var canceled = asyncPreview.LastRequest;
Click(window, cancel);
pendingPreviews[3].Result.SetCanceled();
FinishOnUi(canceled);
Assert(previewStatus.Text == "Canceled" && previewResult.Text == "", "Cooperative cancellation is not a ready preview");
// A second Start also invalidates the first request, without a separate Cancel click.
Click(window, startA);
var superseded = asyncPreview.LastRequest;
Click(window, startB);
var replacement = asyncPreview.LastRequest;
Assert(pendingPreviews.Count == 6 && pendingPreviews[4].Token.IsCancellationRequested
    && previewStatus.Text == "Loading B", "B directly supersedes A and signals cancellation");
pendingPreviews[5].Result.SetResult("Replacement B");
FinishOnUi(replacement);
Assert(previewStatus.Text == "Ready" && previewResult.Text == "Replacement B",
    "Replacement B publishes");
pendingPreviews[4].Result.SetException(new InvalidOperationException("Synthetic late failure"));
FinishOnUi(superseded);
Assert(previewStatus.Text == "Ready" && previewResult.Text == "Replacement B",
    "A late failure cannot overwrite the replacement");
window.Close();

// A completed Task is legal and does not require the loader to start on a worker.
bool immediateLoaderOnUi = false;
var immediatePreview = new AsyncPreviewView((option, token) =>
{
    immediateLoaderOnUi = Dispatcher.UIThread.CheckAccess();
    return Task.FromResult("Immediate " + option);
});
window = Show(immediatePreview);
Click(window, immediatePreview.FindControl<Button>("PreviewA")!);
FinishOnUi(immediatePreview.LastRequest);
Assert(immediateLoaderOnUi
    && immediatePreview.FindControl<TextBlock>("PreviewStatusText")!.Text == "Ready"
    && immediatePreview.FindControl<TextBlock>("PreviewResultText")!.Text == "Immediate A",
    "Already completed loader begins on UI thread and publishes its current result");
window.Close();

// Cancellation callbacks run synchronously and may start another request on the UI thread.
var reentryFailures = new List<string>();
foreach (var replace in new[] { false, true })
{
    AsyncPreviewViewModel? reentryModel = null;
    var oldResult = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    var newestResult = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    Task? newest = null;
    var loaded = new List<string>();
    bool callbackOnUi = false;
    var reentryView = new AsyncPreviewView((option, token) =>
    {
        loaded.Add(option);
        if (option == "C") return newestResult.Task;
        if (option != "A") return Task.FromResult("Preview " + option);
        token.Register(() =>
        {
            callbackOnUi = Dispatcher.UIThread.CheckAccess();
            newest = reentryModel!.StartAsync("C");
        });
        return oldResult.Task;
    });
    reentryModel = (AsyncPreviewViewModel)reentryView.DataContext!;
    window = Show(reentryView);
    Click(window, reentryView.FindControl<Button>("PreviewA")!);
    var old = reentryView.LastRequest;
    Click(window, reentryView.FindControl<Button>(replace ? "PreviewB" : "CancelPreviewButton")!);
    Assert(newest is not null && callbackOnUi, "Callback synchronously starts C on UI thread");
    var reentryStatus = reentryView.FindControl<TextBlock>("PreviewStatusText")!;
    var result = reentryView.FindControl<TextBlock>("PreviewResultText")!;
    var expected = new[] { "A", "C" };
    if (!loaded.SequenceEqual(expected) || reentryStatus.Text != "Loading C" || result.Text != "")
        reentryFailures.Add($"{(replace ? "replace" : "cancel")}: calls={string.Join(",", loaded)}, status={reentryStatus.Text}, text={result.Text}");
    newestResult.SetResult("Preview C");
    FinishOnUi(newest!);
    if (replace) FinishOnUi(reentryView.LastRequest);
    Assert(reentryStatus.Text == "Ready" && result.Text == "Preview C", "C eventually publishes");
    oldResult.SetResult("Late A");
    FinishOnUi(old);
    if (reentryStatus.Text != "Ready" || result.Text != "Preview C")
        reentryFailures.Add("Late A did not preserve C");
    window.Close();
}
Assert(reentryFailures.Count == 0, "Reentrant cancellation: " + string.Join("; ", reentryFailures));
Console.WriteLine("OK: cancellation callback reentry preserves C and never invokes the retired B loader");

// A subscriber can also retire B during the synchronous Loading B notification.
var notifyCalls = new List<string>();
var notifyC = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
var notifyView = new AsyncPreviewView((option, token) =>
{
    notifyCalls.Add(option);
    return option == "C" ? notifyC.Task : Task.FromResult("Preview " + option);
});
var notifyModel = (AsyncPreviewViewModel)notifyView.DataContext!;
Task? notifyNewest = null;
notifyModel.PropertyChanged += (_, e) =>
{
    if (e.PropertyName == nameof(AsyncPreviewViewModel.Status) && notifyModel.Status == "Loading B")
        notifyNewest = notifyModel.StartAsync("C");
};
window = Show(notifyView);
Click(window, notifyView.FindControl<Button>("PreviewB")!);
FinishOnUi(notifyView.LastRequest);
Assert(notifyNewest is not null && notifyCalls.SequenceEqual(new[] { "C" }) &&
       notifyView.FindControl<TextBlock>("PreviewStatusText")!.Text == "Loading C",
    "A reentrant PropertyChanged subscriber can retire B before B invokes its loader");
notifyC.SetResult("Preview C");
FinishOnUi(notifyNewest!);
Assert(notifyView.FindControl<TextBlock>("PreviewStatusText")!.Text == "Ready" &&
       notifyView.FindControl<TextBlock>("PreviewResultText")!.Text == "Preview C",
    "The current request still publishes after notification reentry");
window.Close();
Console.WriteLine("OK: PropertyChanged reentry retires B before invoking its loader");

var detailsView = new DetailsView();
window = Show(detailsView);
var detailsModel = (DetailsViewModel)detailsView.DataContext!;
var expander = detailsView.FindControl<Expander>("Details")!;
var detailText = detailsView.FindControl<TextBlock>("DetailText")!;
var detailsHeader = expander.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single();
Assert(!expander.IsExpanded && !detailsModel.ShowDetails && !(window.GetVisualDescendants().Contains(detailText) && detailText.IsEffectivelyVisible),
    "Expander starts closed and the detail is not effectively visible");
Click(window, detailsHeader);
window.UpdateLayout();
Assert(expander.IsExpanded && detailsModel.ShowDetails && (window.GetVisualDescendants().Contains(detailText) && detailText.IsEffectivelyVisible),
    "Expander header click opens content and updates the ViewModel");
detailsModel.ShowDetails = false;
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(!expander.IsExpanded && !(window.GetVisualDescendants().Contains(detailText) && detailText.IsEffectivelyVisible),
    "ViewModel closes Expander and hides the detail");
Assert(detailsHeader.Focus(), "Expander header receives keyboard focus");
window.KeyPressQwerty(PhysicalKey.Space, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Space, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(expander.IsExpanded && detailsModel.ShowDetails && (window.GetVisualDescendants().Contains(detailText) && detailText.IsEffectivelyVisible),
    "Space opens the focused Expander header");
// Observe the effective state, the two binding endpoints, and posted callbacks separately.
expander.ContentTransition = null;
var expansionEvents = new List<string>();
var vetoCollapse = true;
var vetoExpand = true;
expander.Expanding += (_, e) => { expansionEvents.Add("Expanding"); e.Cancel = vetoExpand; };
expander.Collapsing += (_, e) => { expansionEvents.Add("Collapsing"); e.Cancel = vetoCollapse; };
expander.Expanded += (_, _) => expansionEvents.Add("Expanded");
expander.Collapsed += (_, _) => expansionEvents.Add("Collapsed");
string SnapshotExpansion() => $"{expander.IsExpanded}/{detailsModel.ShowDetails}/{detailsHeader.IsChecked}: {string.Join(",", expansionEvents)}";
Click(window, detailsHeader);
Assert(SnapshotExpansion() == "True/True/False: Collapsing",
    "Veto close: expected state and event trace");
Console.WriteLine("Veto close: " + SnapshotExpansion());
vetoCollapse = false;
expansionEvents.Clear();
expander.SetCurrentValue(Expander.IsExpandedProperty, false);
Dispatcher.UIThread.RunJobs();
Assert(SnapshotExpansion() == "False/False/False: Collapsing,Collapsing,Collapsing,Collapsed",
    "Accepted close: expected state and event trace");
Console.WriteLine("Accepted close: " + SnapshotExpansion());
expansionEvents.Clear();
expander.SetCurrentValue(Expander.IsExpandedProperty, true);
Dispatcher.UIThread.RunJobs();
Assert(SnapshotExpansion() == "False/False/False: Expanding",
    "Veto open: expected state and event trace");
Console.WriteLine("Veto open: " + SnapshotExpansion());
vetoExpand = false;
expansionEvents.Clear();
expander.SetCurrentValue(Expander.IsExpandedProperty, true);
Dispatcher.UIThread.RunJobs();
Assert(SnapshotExpansion() == "True/True/True: Expanding,Expanding,Expanding,Expanding,Expanded",
    "Accepted open: expected state and event trace");
Console.WriteLine("Accepted open: " + SnapshotExpansion());
expansionEvents.Clear();
expander.SetCurrentValue(Expander.IsExpandedProperty, false);
expander.SetCurrentValue(Expander.IsExpandedProperty, true);
Assert(SnapshotExpansion() == "True/True/True: Collapsing,Collapsing,Collapsing,Collapsing,Expanding,Expanding,Expanding,Expanding",
    "Rapid before: expected state and event trace");
Console.WriteLine("Rapid before: " + SnapshotExpansion());
Dispatcher.UIThread.RunJobs();
Assert(SnapshotExpansion() == "True/True/True: Collapsing,Collapsing,Collapsing,Collapsing,Expanding,Expanding,Expanding,Expanding,Expanded,Expanded",
    "Rapid after: expected state and event trace");
Console.WriteLine("Rapid after: " + SnapshotExpansion());
window.Close();

var dateView = new InspectionDateView();
window = Show(dateView);
var dateModel = (InspectionDateViewModel)dateView.DataContext!;
var datePicker = dateView.FindControl<DatePicker>("DateInput")!;
var resetDate = dateView.FindControl<Button>("ResetDate")!;
Assert(dateModel.InspectionDate is null && datePicker.SelectedDate is null,
    "The optional date starts empty");
var fromModel = new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.FromHours(2));
dateModel.InspectionDate = fromModel;
Dispatcher.UIThread.RunJobs();
Assert(datePicker.SelectedDate?.Date == fromModel.Date && datePicker.SelectedDate?.Offset == fromModel.Offset,
    "The picker displays the model's date without a UTC conversion");

var flyout = datePicker.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_FlyoutButton");
var popup = datePicker.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().Single();
Click(window, flyout);
Assert(popup.IsOpen && popup.Child is DatePickerPresenter, "The date selection popup opens");
var presenter = (DatePickerPresenter)popup.Child!;
var nextDay = presenter.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_DayDownButton");
var confirmDate = presenter.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_AcceptButton");
nextDay.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
confirmDate.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Dispatcher.UIThread.RunJobs();
Assert(!popup.IsOpen && dateModel.InspectionDate?.Date == fromModel.AddDays(1).Date
    && datePicker.SelectedDate?.Date == dateModel.InspectionDate?.Date,
    "Selecting and confirming the next calendar day updates the ViewModel");

Click(window, resetDate);
Assert(datePicker.SelectedDate is null && dateModel.InspectionDate is null,
    "The reset button keeps null rather than substituting today");
// Compare equal UTC instants with different calendar days.
var earlyDate = new DateTimeOffset(2026, 12, 14, 0, 0, 0, TimeSpan.FromHours(2));
var previousDate = new DateTimeOffset(2026, 12, 13, 22, 0, 0, TimeSpan.Zero);
Assert(earlyDate == previousDate && !earlyDate.EqualsExact(previousDate),
    "Equal instants are not equal calendar representations");
var dateChanges = 0;
datePicker.SelectedDateChanged += (_, _) => dateChanges++;
var dayText = datePicker.GetVisualDescendants().OfType<TextBlock>().Single(x => x.Name == "PART_DayTextBlock");
var emptyDayText = dayText.Text;
void VerifyDate(string label, DateTimeOffset? model, DateTimeOffset? picker, string? day, int events)
{
    Assert((model is { } m ? dateModel.InspectionDate?.EqualsExact(m) == true : dateModel.InspectionDate is null)
        && (picker is { } p ? datePicker.SelectedDate?.EqualsExact(p) == true : datePicker.SelectedDate is null)
        && dayText.Text == (day ?? emptyDayText) && dateChanges == events,
        $"Date representation and event trace: {label}");
    Console.WriteLine($"Date identity {label}: {dateModel.InspectionDate:yyyy-MM-dd HH:mm zzz}/{datePicker.SelectedDate:yyyy-MM-dd HH:mm zzz}; day={dayText.Text}; events={dateChanges}");
}
dateModel.InspectionDate = earlyDate;
Dispatcher.UIThread.RunJobs();
VerifyDate("first", earlyDate, earlyDate, earlyDate.ToString(datePicker.DayFormat), 1);
dateModel.InspectionDate = previousDate;
Dispatcher.UIThread.RunJobs();
VerifyDate("same instant", previousDate, earlyDate, earlyDate.ToString(datePicker.DayFormat), 1);
dateModel.InspectionDate = null;
Dispatcher.UIThread.RunJobs();
VerifyDate("clear", null, null, null, 2);
dateModel.InspectionDate = previousDate;
Dispatcher.UIThread.RunJobs();
VerifyDate("assign after clear", previousDate, previousDate, previousDate.ToString(datePicker.DayFormat), 3);
datePicker.SetCurrentValue(DatePicker.SelectedDateProperty, earlyDate);
Dispatcher.UIThread.RunJobs();
VerifyDate("target same instant", previousDate, earlyDate, previousDate.ToString(datePicker.DayFormat), 3);
// A genuinely different instant still notifies and refreshes the display.
var distinctDate = earlyDate.AddDays(1);
datePicker.SetCurrentValue(DatePicker.SelectedDateProperty, distinctDate);
Dispatcher.UIThread.RunJobs();
VerifyDate("distinct target", distinctDate, distinctDate, distinctDate.ToString(datePicker.DayFormat), 4);
window.Close();

// CalendarDatePicker has a text draft and a distinct committed date.
var calendarInputView = new CalendarInputView();
window = Show(calendarInputView);
var calendarInputModel = (CalendarInputViewModel)calendarInputView.DataContext!;
var calendarInput = calendarInputView.FindControl<CalendarDatePicker>("CalendarInput")!;
var calendarText = calendarInput.GetVisualDescendants().OfType<TextBox>().Single(x => x.Name == "PART_TextBox");
var calendarError = calendarInputView.FindControl<TextBlock>("DateError")!;
Assert(calendarInput.SelectedDate is null && calendarInputModel.MaintenanceDate is null,
    "CalendarDatePicker starts with no committed date");
calendarInputModel.MaintenanceDate = new DateTime(2027, 6, 14);
Dispatcher.UIThread.RunJobs();
Assert(calendarText.Text == "2027-06-14", "Model date appears in the custom text format");
Assert(calendarText.Focus(), "CalendarDatePicker text field can receive focus");
calendarText.SelectAll();
window.KeyTextInput("2027-06-16");
Dispatcher.UIThread.RunJobs();
Assert(calendarText.Text == "2027-06-16" && calendarInputModel.MaintenanceDate == new DateTime(2027, 6, 14),
    "Typing a valid text draft does not yet update the model");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(calendarInput.SelectedDate == new DateTime(2027, 6, 16) && calendarInputModel.MaintenanceDate == calendarInput.SelectedDate,
    "Enter commits a valid text draft to the model");
calendarText.SelectAll();
window.KeyTextInput("2027-02-30");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(calendarInputModel.MaintenanceDate == new DateTime(2027, 6, 16) && calendarText.Text == "2027-06-16" &&
    !string.IsNullOrEmpty(calendarError.Text), "Invalid date reports error and restores previous selection");
// A changed valid date dismisses the previous attempt's message.
calendarText.SelectAll();
window.KeyTextInput("2027-06-17");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(calendarInputModel.MaintenanceDate == new DateTime(2027, 6, 17) &&
    string.IsNullOrEmpty(calendarError.Text), "A different valid date updates the model and clears the previous message");
Click(window, calendarInputView.FindControl<Button>("ResetCalendarDate")!);
Dispatcher.UIThread.RunJobs();
Assert(calendarInput.SelectedDate is null && calendarInputModel.MaintenanceDate is null &&
    string.IsNullOrEmpty(calendarError.Text), "Clear removes committed date and message");
Assert(calendarText.Focus(), "Text field regains focus after reset");
window.KeyTextInput("2027-02-30");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(calendarInputModel.MaintenanceDate is null && calendarText.Text == "2027-02-30" &&
    !string.IsNullOrEmpty(calendarError.Text), "Invalid first date retains null, even when the invalid draft remains visible");
Click(window, calendarInputView.FindControl<Button>("ResetCalendarDate")!);
Dispatcher.UIThread.RunJobs();
Assert(calendarInputModel.MaintenanceDate is null && string.IsNullOrEmpty(calendarText.Text) &&
    string.IsNullOrEmpty(calendarError.Text), "Clear also removes an invalid text draft when selection was already null");
window.Close();
Console.WriteLine("OK: CalendarDatePicker text draft, Enter, typed invalid date with and without selection, recovery and reset");

var timeView = new InspectionTimeView();
window = Show(timeView);
var timeModel = (InspectionTimeViewModel)timeView.DataContext!;
var timePicker = timeView.FindControl<TimePicker>("TimeInput")!;
var resetTime = timeView.FindControl<Button>("ResetTime")!;
Assert(timePicker.SelectedTime is null && timeModel.InspectionTime is null, "The optional time starts empty");
var timeFlyout = timePicker.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_FlyoutButton");
var timePopup = timePicker.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.Popup>().Single();
Click(window, timeFlyout);
Assert(timePopup.IsOpen && timeModel.InspectionTime is null, "Opening an empty picker does not set a time");
var timePresenter = (TimePickerPresenter)timePopup.Child!;
timePresenter.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
Dispatcher.UIThread.RunJobs();
Assert(!timePopup.IsOpen && timeModel.InspectionTime is null, "Escaping the empty picker keeps null");

var initialTime = new TimeSpan(9, 0, 0);
timeModel.InspectionTime = initialTime;
Dispatcher.UIThread.RunJobs();
Assert(timePicker.SelectedTime == initialTime, "The model sets the selected time");
Click(window, timeFlyout);
Assert(timePopup.IsOpen, "The existing time can be edited");
timePresenter = (TimePickerPresenter)timePopup.Child!;
var minutes = timePresenter.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.DateTimePickerPanel>().Single(b => b.Name == "PART_MinuteSelector");
minutes.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Down });
Dispatcher.UIThread.RunJobs();
Assert(minutes.SelectedValue == 15 && timeModel.InspectionTime == initialTime,
    "The minute selector advances by 15 without immediately changing the model");
var confirmTime = timePresenter.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_AcceptButton");
confirmTime.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Dispatcher.UIThread.RunJobs();
var confirmedTime = initialTime.Add(TimeSpan.FromMinutes(15));
Assert(!timePopup.IsOpen && timePicker.SelectedTime == confirmedTime && timeModel.InspectionTime == confirmedTime,
    "Confirmation publishes the selected quarter hour to the model");

Click(window, timeFlyout);
timePresenter = (TimePickerPresenter)timePopup.Child!;
minutes = timePresenter.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.DateTimePickerPanel>().Single(b => b.Name == "PART_MinuteSelector");
minutes.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Down });
Dispatcher.UIThread.RunJobs();
Assert(minutes.SelectedValue == 30, "The second edit changes the popup's minute");
timePresenter.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
Dispatcher.UIThread.RunJobs();
Assert(!timePopup.IsOpen && timePicker.SelectedTime == confirmedTime && timeModel.InspectionTime == confirmedTime,
    "Escape closes the popup without publishing the second edit");
Click(window, resetTime);
Assert(timePicker.SelectedTime is null && timeModel.InspectionTime is null, "The reset button keeps null rather than midnight");
// The inspection form receives an off-grid value from another source.
var importedTime = new TimeSpan(9, 8, 42).Add(TimeSpan.FromMilliseconds(500));
timeModel.InspectionTime = importedTime;
Dispatcher.UIThread.RunJobs();
Assert(timePicker.SelectedTime == importedTime, "An imported value is not validated by MinuteIncrement");
Click(window, timeFlyout);
timePresenter = (TimePickerPresenter)timePopup.Child!;
minutes = timePresenter.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.DateTimePickerPanel>().Single(b => b.Name == "PART_MinuteSelector");
Console.WriteLine($"TIME IMPORT: model={timeModel.InspectionTime:c}; minute draft={minutes.SelectedValue}; seconds={timePicker.UseSeconds}");
Assert(timeModel.InspectionTime == importedTime && minutes.SelectedValue == 0, "Opening can show an earlier grid minute without applying it");
timePresenter.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
Dispatcher.UIThread.RunJobs();
Assert(timeModel.InspectionTime == importedTime, "Escaping preserves the imported seconds and fractions");
Click(window, timeFlyout);
timePresenter = (TimePickerPresenter)timePopup.Child!;
confirmTime = timePresenter.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_AcceptButton");
confirmTime.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Dispatcher.UIThread.RunJobs();
Console.WriteLine($"TIME CONFIRM: model={timeModel.InspectionTime:c}");
Assert(timeModel.InspectionTime == new TimeSpan(9, 0, 0), "Confirm without edits adopts the popup minute and loses hidden seconds/fractions");
timePicker.UseSeconds = true;
timeModel.InspectionTime = new TimeSpan(9, 15, 42).Add(TimeSpan.FromMilliseconds(500));
Dispatcher.UIThread.RunJobs();
Click(window, timeFlyout);
timePresenter = (TimePickerPresenter)timePopup.Child!;
confirmTime = timePresenter.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_AcceptButton");
confirmTime.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Dispatcher.UIThread.RunJobs();
Console.WriteLine($"TIME SECONDS: model={timeModel.InspectionTime:c}");
Assert(timeModel.InspectionTime == new TimeSpan(9, 15, 42), "Visible seconds survive but fractions do not");
window.Close();

var codeView = new InspectionCodeView();
window = Show(codeView);
var codeModel = (InspectionCodeViewModel)codeView.DataContext!;
var codeInput = codeView.FindControl<MaskedTextBox>("CodeInput")!;
var applyCode = codeView.FindControl<Button>("ApplyCodeButton")!;
Assert(codeInput.MaskCompleted == false && codeModel.AcceptedCode is null, "Mask starts incomplete");
codeInput.Focus();
codeInput.CaretIndex = 0;
window.KeyTextInput("A");
Dispatcher.UIThread.RunJobs();
Assert(codeInput.Text?.Contains('A') != true && codeInput.MaskCompleted == false,
    "The first mandatory digit does not accept a letter");
window.KeyTextInput("1");
Dispatcher.UIThread.RunJobs();
Assert(codeInput.MaskCompleted == false && codeModel.Draft == codeInput.Text,
    "Partial keyboard input is reflected in the ViewModel");
Click(window, applyCode);
Assert(codeModel.AcceptedCode is null, "Partial input is not applied");
codeInput.Focus();
codeInput.CaretIndex = 1;
window.KeyTextInput("2");
window.KeyTextInput("3");
window.KeyTextInput("4");
Dispatcher.UIThread.RunJobs();
Assert(codeInput.MaskCompleted == true && codeInput.MaskFull == false && codeInput.Text == "12-34_" && codeModel.Draft == "12-34_",
    "Required positions suffice even if the optional digit is blank");
Click(window, applyCode);
Assert(codeModel.AcceptedCode == "12-34", "Applying stores the code, not the blank optional slot");
codeInput.Focus();
codeInput.CaretIndex = 5;
window.KeyTextInput("5");
Dispatcher.UIThread.RunJobs();
Assert(codeInput.MaskCompleted == true && codeInput.MaskFull == true && codeModel.Draft == "12-345",
    "The optional digit fills the mask");
Click(window, applyCode);
Assert(codeModel.AcceptedCode == "12-345", "The optional digit is stored if given");
codeModel.Draft = "00-123";
Dispatcher.UIThread.RunJobs();
Assert(codeInput.MaskCompleted == true && codeInput.MaskFull == true,
    "A reserved prefix still passes the mask");
Click(window, applyCode);
Assert(codeModel.AcceptedCode == "12-345", "A reserved prefix cannot replace the accepted code");
// Mask completeness does not verify the application's ASCII-only identifier.
foreach (var asciiOnly in new[] { false, true })
{
    codeInput.AsciiOnly = asciiOnly;
    codeModel.Draft = "";
    Dispatcher.UIThread.RunJobs();
    codeInput.Focus();
    codeInput.CaretIndex = 0;
    foreach (var digit in "١٢٣٤٥")
        window.KeyTextInput(digit.ToString());
    Dispatcher.UIThread.RunJobs();
    Console.WriteLine($"MASK UNICODE: AsciiOnly={asciiOnly}; text={codeInput.Text}; draft={codeModel.Draft}; completed={codeInput.MaskCompleted}; full={codeInput.MaskFull}");
    Assert(codeInput.Text == "١٢-٣٤٥" && codeModel.Draft == codeInput.Text &&
           codeInput.MaskCompleted == true && codeInput.MaskFull == true,
        "Arabic-Indic digits satisfy the digit mask even with AsciiOnly");
    Click(window, applyCode);
    Assert(codeModel.AcceptedCode == "12-345", "The ASCII domain grammar rejects Unicode digits");
}
codeModel.Draft = "";
Dispatcher.UIThread.RunJobs();
codeInput.Focus();
codeInput.CaretIndex = 0;
foreach (var digit in "１２３４")
    window.KeyTextInput(digit.ToString());
Dispatcher.UIThread.RunJobs();
Assert(codeInput.Text == "１２-３４_" && codeModel.Draft == codeInput.Text &&
       codeInput.MaskCompleted == true && codeInput.MaskFull == false,
    "Fullwidth digits satisfy mandatory positions with optional slot empty");
Click(window, applyCode);
Assert(codeModel.AcceptedCode == "12-345", "Fullwidth digits do not change the accepted domain code");
codeModel.Draft = "23-456";
Dispatcher.UIThread.RunJobs();
Click(window, applyCode);
Assert(codeModel.AcceptedCode == "23-456", "ASCII recovery updates the domain value");
Console.WriteLine("OK: Unicode digits satisfy mask; ASCII grammar still gates acceptance");
window.Close();

var settingsView = new SettingsTabsView();
window = Show(settingsView);
var settingsModel = (SettingsTabsViewModel)settingsView.DataContext!;
var settingsTabs = settingsView.FindControl<TabControl>("SettingsTabs")!;
bool ShowsSettingsDetail(string detail) => settingsTabs.GetVisualDescendants()
    .OfType<TextBlock>().Any(x => x.IsEffectivelyVisible && x.Text == detail);

Assert(ReferenceEquals(settingsTabs.SelectedItem, settingsModel.Pages[0]) &&
       ReferenceEquals(settingsTabs.SelectedContent, settingsModel.Pages[0]) &&
       ShowsSettingsDetail("Default workspace: Demo") && !ShowsSettingsDetail("Theme: System"),
    "TabControl starts with the selected object and the General detail, not the Display detail");
var displayTab = settingsTabs.GetVisualDescendants().OfType<TabItem>()
    .Single(x => x.GetVisualDescendants().OfType<TextBlock>().Any(y => y.Text == "Display"));
var displayCenter = displayTab.TranslatePoint(new Point(displayTab.Bounds.Width / 2, displayTab.Bounds.Height / 2), window)!.Value;
window.MouseDown(displayCenter, MouseButton.Left);
window.MouseUp(displayCenter, MouseButton.Left);
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(settingsModel.SelectedPage, settingsModel.Pages[1]) &&
       ReferenceEquals(settingsTabs.SelectedContent, settingsModel.Pages[1]) &&
       ShowsSettingsDetail("Theme: System") && !ShowsSettingsDetail("Default workspace: Demo"),
    "Clicking the Display header updates the TwoWay binding and shows only the Display detail");
settingsModel.SelectedPage = settingsModel.Pages[0];
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(settingsTabs.SelectedItem, settingsModel.Pages[0]) &&
       ShowsSettingsDetail("Default workspace: Demo") && !ShowsSettingsDetail("Theme: System"),
    "Changing SelectedPage in the ViewModel returns to the General detail");
// The example's fixed-page ViewModel must preserve an owned selected instance.
settingsModel.SelectedPage = null;
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(settingsModel.SelectedPage, settingsModel.Pages[0]) &&
       ReferenceEquals(settingsTabs.SelectedItem, settingsModel.Pages[0]) &&
       ShowsSettingsDetail("Default workspace: Demo"), "Reject null before a bound fixed-page selection diverges");
var externalPage = new SettingsPage(settingsModel.Pages[1].Title, settingsModel.Pages[1].Detail);
Assert(externalPage == settingsModel.Pages[1] && !ReferenceEquals(externalPage, settingsModel.Pages[1]),
    "An external record may be value-equal but is not owned by the page list");
settingsModel.SelectedPage = externalPage;
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(settingsModel.SelectedPage, settingsModel.Pages[0]) &&
       ReferenceEquals(settingsTabs.SelectedContent, settingsModel.Pages[0]), "Reject foreign page instances");
settingsModel.SelectedPage = settingsModel.Pages[1];
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(settingsTabs.SelectedItem, settingsModel.Pages[1]) && ShowsSettingsDetail("Theme: System"),
    "An owned selection still works after rejected requests");
window.Close();

// A deliberately unguarded binding source demonstrates the framework boundary.
var rawSelection = new TextBlock { Tag = settingsModel.Pages[0] };
var rawTabs = new TabControl { ItemsSource = settingsModel.Pages };
using var rawSelectionBinding = rawTabs.Bind(SelectingItemsControl.SelectedItemProperty,
    new Binding("Tag") { Source = rawSelection, Mode = BindingMode.TwoWay });
window = Show(rawTabs);
Assert(rawTabs.SelectedIndex == 0 && ReferenceEquals(rawTabs.SelectedContent, settingsModel.Pages[0]),
    "Unguarded control starts on General");
rawSelection.Tag = null;
Dispatcher.UIThread.RunJobs();
Assert(rawSelection.Tag is null && rawTabs.SelectedIndex == 0 &&
       ReferenceEquals(rawTabs.SelectedItem, settingsModel.Pages[0]) && ReferenceEquals(rawTabs.SelectedContent, settingsModel.Pages[0]),
    "AlwaysSelected preserves the first tab but does not restore an unchanged selection to the source");
rawSelection.Tag = settingsModel.Pages[1];
Dispatcher.UIThread.RunJobs();
Assert(rawTabs.SelectedIndex == 1 && ReferenceEquals(rawTabs.SelectedContent, settingsModel.Pages[1]),
    "A valid source value still selects Display");
rawTabs.SelectedIndex = -1;
Dispatcher.UIThread.RunJobs();
Assert(rawTabs.SelectedIndex == 0 && ReferenceEquals(rawSelection.Tag, settingsModel.Pages[0]) &&
       ReferenceEquals(rawTabs.SelectedContent, settingsModel.Pages[0]),
    "Losing the second selection chooses the first and returns its changed value to the source");
window.Close();
Console.WriteLine("OK: fixed-page selection guard and AlwaysSelected source divergence with TwoWay binding");

var topicView = new TopicTreeView();
window = Show(topicView);
var topicTree = topicView.FindControl<TreeView>("TopicTree")!;
var topicDetail = topicView.FindControl<TextBlock>("TopicDetail")!;
var topicModel = (TopicTreeViewModel)topicView.DataContext!;
TextBlock? VisibleLabel(string text) => topicTree.GetVisualDescendants().OfType<TextBlock>()
    .FirstOrDefault(x => x.IsEffectivelyVisible && x.Text == text);

Assert(topicModel.SelectedNode is null && topicDetail.Text == "Select a topic." &&
       VisibleLabel("Guides") is not null && VisibleLabel("Setup") is null,
    "TreeView shows roots, not collapsed children, and no selected detail");
var guides = VisibleLabel("Guides")!.FindAncestorOfType<TreeViewItem>()!;
guides.IsExpanded = true;
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
var setup = VisibleLabel("Setup");
Assert(setup is not null && topicModel.SelectedNode is null,
    "Expanding Guides reveals its child without selecting anything");
void ClickTopic(TextBlock label)
{
    var center = label.TranslatePoint(new Point(label.Bounds.Width / 2, label.Bounds.Height / 2), window)!.Value;
    window.MouseDown(center, MouseButton.Left);
    window.MouseUp(center, MouseButton.Left);
    Dispatcher.UIThread.RunJobs();
}
ClickTopic(setup!);
Assert(ReferenceEquals(topicModel.SelectedNode, topicModel.Roots[0].Children[0]) &&
       topicDetail.Text == "Start with a local workspace.",
    "Selecting Setup binds the child object and shows its detail");
ClickTopic(VisibleLabel("Appearance")!);
Assert(ReferenceEquals(topicTree.SelectedItem, topicModel.Roots[0].Children[1]) &&
       topicDetail.Text == "Change how the example looks.",
    "Selecting Appearance replaces the previous detail");
guides.IsExpanded = false;
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(VisibleLabel("Appearance") is null &&
       ReferenceEquals(topicModel.SelectedNode, topicModel.Roots[0].Children[1]) &&
       topicDetail.Text == "Change how the example looks.",
    "Collapsing Guides hides children but keeps selected data and detail in this example");

// Selection data, visible containers and automatic scrolling have separate lifetimes.
topicTree.AutoScrollToSelectedItem = true;
var treeChanges = 0;
topicTree.SelectionChanged += (_, _) => treeChanges++;
void TreeState(string step, TopicNode? expected, string visibleSelection, bool expanded, int changes, string detail)
{
    Dispatcher.UIThread.RunJobs();
    window.UpdateLayout();
    var labels = topicTree.GetVisualDescendants().OfType<TreeViewItem>()
        .Where(x => x.IsEffectivelyVisible && x.IsSelected)
        .Select(x => ((TopicNode)x.DataContext!).Title);
    var actual = string.Join(",", labels);
    Assert(ReferenceEquals(topicModel.SelectedNode, expected) &&
           ReferenceEquals(topicTree.SelectedItem, expected) &&
           topicTree.SelectedItems.Count == (expected is null ? 0 : 1) &&
           (expected is null || ReferenceEquals(topicTree.SelectedItems[0], expected)) &&
           guides.IsExpanded == expanded && actual == visibleSelection &&
           treeChanges == changes && topicDetail.Text == detail,
        $"TreeView {step}: data selection, container selection, expansion, event count and detail");
    Console.WriteLine($"Tree {step}: model={expected?.Title ?? "-"}; count={topicTree.SelectedItems.Count}; expanded={expanded}; visible={actual}; changes={changes}; detail={detail}");
}
var setupNode = topicModel.Roots[0].Children[0];
var appearanceNode = topicModel.Roots[0].Children[1];
TreeState("collapsed", appearanceNode, "", false, 0, appearanceNode.Detail);
topicModel.SelectedNode = setupNode;
TreeState("hidden", setupNode, "", false, 1, setupNode.Detail);
guides.IsExpanded = true;
TreeState("expanded", setupNode, "Setup", true, 1, setupNode.Detail);
var externalNode = new TopicNode("External", "Not in Roots.", []);
topicModel.SelectedNode = externalNode;
TreeState("external", externalNode, "", true, 2, externalNode.Detail);
ClickTopic(VisibleLabel("Appearance")!);
TreeState("click", appearanceNode, "Appearance", true, 3, appearanceNode.Detail);
topicModel.SelectedNode = null;
TreeState("cleared", null, "", true, 4, "Select a topic.");
window.Close();

var topicSearchView = new TopicSearchView();
window = Show(topicSearchView);
var topicSearch = topicSearchView.FindControl<AutoCompleteBox>("TopicSearch")!;
var topicSearchStatus = topicSearchView.FindControl<TextBlock>("SelectedTopicInfo")!;
var searchModel = (TopicSearchViewModel)topicSearchView.DataContext!;
TopicChoice[] observedSuggestions = [];
topicSearch.Populated += (_, e) => observedSuggestions = e.Data.Cast<TopicChoice>().ToArray();
var searchInput = topicSearch.GetVisualDescendants().OfType<TextBox>().Single();
Assert(searchModel.SelectedTopic is null && topicSearchStatus.Text == "No topic selected" &&
       !topicSearch.IsDropDownOpen, "AutoCompleteBox starts without a selection or open list");
Assert(searchInput.Focus(), "AutoCompleteBox inner text field receives focus");
window.KeyTextInput("S");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "S" && !topicSearch.IsDropDownOpen && searchModel.SelectedTopic is null,
    "One character updates the editable text but does not open suggestions");
window.KeyTextInput("e");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "Se" && topicSearch.IsDropDownOpen && searchModel.SelectedTopic is null &&
       observedSuggestions.SequenceEqual(searchModel.Topics.Take(2)),
    "A matching prefix opens suggestions without selecting a topic");
searchInput.SelectAll();
window.KeyTextInput("ZZ");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "ZZ" && !topicSearch.IsDropDownOpen && searchModel.SelectedTopic is null &&
       observedSuggestions.Length == 0,
    "A non-matching prefix does not create or select a topic");
searchInput.SelectAll();
window.KeyTextInput("Sett");
Dispatcher.UIThread.RunJobs();
Assert(topicSearch.IsDropDownOpen && searchModel.SelectedTopic is null,
    "Unique non-exact prefix offers a suggestion without a selection");
window.KeyPressQwerty(PhysicalKey.ArrowDown, Avalonia.Input.RawInputModifiers.None);
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(ReferenceEquals(searchModel.SelectedTopic, searchModel.Topics[1]) &&
       topicSearchStatus.Text == "Selected ID: doc:settings" && !topicSearch.IsDropDownOpen,
    "Accepting Settings binds the object and closes the suggestions");
searchInput.SelectAll();
window.KeyTextInput("settings");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "settings" && searchModel.SelectedTopic is null &&
       observedSuggestions.SequenceEqual(searchModel.Topics.Skip(1).Take(1)),
    "Case-insensitive suggestions do not imply case-insensitive exact object selection");
searchInput.SelectAll();
window.KeyTextInput("Setup");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "Setup" && ReferenceEquals(searchModel.SelectedTopic, searchModel.Topics[0]) &&
       topicSearchStatus.Text == "Selected ID: doc:setup",
    "Typing an exact title alone selects an object without Enter");
searchInput.SelectAll();
window.KeyTextInput("S");
Dispatcher.UIThread.RunJobs();
Assert(searchModel.Query == "S" && searchModel.SelectedTopic is null &&
       topicSearchStatus.Text == "No topic selected" && !topicSearch.IsDropDownOpen,
    "Editing below the prefix threshold clears the previously selected object");
// Diagnostic only: duplicate visible titles cannot identify a unique topic ID.
TopicChoice[] duplicateTitles = [new("doc:first", "Shared"), new("doc:second", "Shared")];
topicSearch.SetCurrentValue(AutoCompleteBox.ItemsSourceProperty, duplicateTitles);
searchInput.SelectAll();
window.KeyTextInput("Shared");
Dispatcher.UIThread.RunJobs();
Assert(observedSuggestions.SequenceEqual(duplicateTitles) &&
       ReferenceEquals(searchModel.SelectedTopic, duplicateTitles[0]) &&
       topicSearchStatus.Text == "Selected ID: doc:first",
    "An exact duplicate title selects the first matching object in the filtered view");
window.Close();
Console.WriteLine("OK: AutoCompleteBox case-sensitive exact selection, text edit and ambiguous title");

var exportView = new ExportActionsView();
window = Show(exportView);
var split = exportView.FindControl<SplitButton>("PreviewSplit")!;
var exportModel = (ExportActionsViewModel)exportView.DataContext!;
var exportStatus = exportView.FindControl<TextBlock>("PreviewStatus")!;
var primaryPreview = split.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_PrimaryButton");
var secondaryPreview = split.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_SecondaryButton");
var alternatives = (Flyout)split.Flyout!;
var textPreview = (Button)alternatives.Content!;
Assert(exportModel.PreviewCount == 0 && exportStatus.Text == "No preview", "SplitButton starts without a preview");
Click(window, primaryPreview);
Assert(exportModel.PreviewCount == 1 && ReferenceEquals(exportModel.LastFormat, exportModel.DefaultFormat) &&
       exportStatus.Text == "Preview pdf: 1" && !alternatives.IsOpen,
    "The primary part runs the PDF command once without opening the flyout");
Click(window, secondaryPreview);
Assert(alternatives.IsOpen && exportModel.PreviewCount == 1 && exportStatus.Text == "Preview pdf: 1",
    "Opening the alternatives does not run either command");
var overlayHost = TopLevel.GetTopLevel(textPreview)!;
var midpoint = textPreview.TranslatePoint(new Point(textPreview.Bounds.Width / 2, textPreview.Bounds.Height / 2), overlayHost)!.Value;
overlayHost.MouseDown(midpoint, MouseButton.Left);
overlayHost.MouseUp(midpoint, MouseButton.Left);
Dispatcher.UIThread.RunJobs();
Assert(exportModel.PreviewCount == 2 && ReferenceEquals(exportModel.LastFormat, exportModel.AlternateFormat) &&
       exportStatus.Text == "Preview txt: 2", "The flyout entry runs only the separate text command");
alternatives.Hide();
Dispatcher.UIThread.RunJobs();
Assert(split.Focus(), "SplitButton accepts focus");
window.KeyPressQwerty(PhysicalKey.F4, Avalonia.Input.RawInputModifiers.None);
window.KeyReleaseQwerty(PhysicalKey.F4, Avalonia.Input.RawInputModifiers.None);
Dispatcher.UIThread.RunJobs();
Assert(alternatives.IsOpen && exportModel.PreviewCount == 2, "F4 opens the flyout without running a command");
alternatives.Hide();
split.Command = new DisabledPreviewCommand();
Dispatcher.UIThread.RunJobs();
Assert(!split.IsEffectivelyEnabled && !secondaryPreview.IsEffectivelyEnabled,
    "Disabling the primary command disables the entire SplitButton");
window.Close();

var toggleSplitView = new PreviewToggleView();
window = Show(toggleSplitView);
var toggleSplit = toggleSplitView.FindControl<ToggleSplitButton>("PreviewToggle")!;
var toggleSplitModel = (PreviewToggleViewModel)toggleSplitView.DataContext!;
var toggleSplitStatus = toggleSplitView.FindControl<TextBlock>("ToggleStatus")!;
var togglePrimary = toggleSplit.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_PrimaryButton");
var toggleSecondary = toggleSplit.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "PART_SecondaryButton");
var toggleFlyout = (Flyout)toggleSplit.Flyout!;
var detailAction = (Button)toggleFlyout.Content!;
var observedOrder = new List<string>();
toggleSplit.IsCheckedChanged += (_, _) => observedOrder.Add("checked");
toggleSplit.Click += (_, _) => observedOrder.Add("click");
Assert(!toggleSplit.IsChecked && !toggleSplitModel.IsPreviewOn && toggleSplitModel.PrimaryRuns == 0
       && toggleSplitStatus.Text == "Preview off · Standard · commands: 0", "Initial state");
Click(window, togglePrimary);
Assert(toggleSplit.IsChecked && toggleSplitModel.IsPreviewOn && toggleSplit.Classes.Contains(":checked")
       && toggleSplitModel.LastCommandState == true && toggleSplitModel.PrimaryRuns == 1
       && observedOrder.SequenceEqual(new[] { "checked", "click" }), "Primary toggles and observes new bound state before click command");
Assert(toggleSplitStatus.Text == "Preview on · Standard · commands: 1", "View reflects model state and action count");
Click(window, toggleSecondary);
Assert(toggleFlyout.IsOpen && toggleSplit.IsChecked && toggleSplitModel.PrimaryRuns == 1
       && observedOrder.Count == 2, "Secondary opens options without toggling or invoking primary");
var detailHost = TopLevel.GetTopLevel(detailAction)!;
ClickAt(detailHost, detailAction);
Assert(toggleSplitModel.Mode == "Detail" && toggleSplit.IsChecked && toggleSplitModel.PrimaryRuns == 1
       && toggleSplitStatus.Text == "Preview on · Detail · commands: 1", "Flyout choice only changes the independent preview mode");
toggleFlyout.Hide();
Dispatcher.UIThread.RunJobs();
toggleSplitModel.IsPreviewOn = false;
Dispatcher.UIThread.RunJobs();
Assert(!toggleSplit.IsChecked && !toggleSplit.Classes.Contains(":checked") && toggleSplitModel.PrimaryRuns == 1
       && observedOrder.SequenceEqual(new[] { "checked", "click", "checked" }), "Source update toggles visual state without a click or primary command");
EventHandler<RoutedEventArgs> suppressCommand = (_, args) => args.Handled = true;
toggleSplit.Click += suppressCommand;
Click(window, togglePrimary);
Assert(toggleSplit.IsChecked && toggleSplitModel.IsPreviewOn && toggleSplitModel.PrimaryRuns == 1
       && observedOrder.SequenceEqual(new[] { "checked", "click", "checked", "checked", "click" }),
       "Handled Click suppresses the command but does not roll back the preceding state change");
toggleSplit.Click -= suppressCommand;
Click(window, togglePrimary);
Assert(!toggleSplit.IsChecked && !toggleSplitModel.IsPreviewOn && !toggleSplit.Classes.Contains(":checked")
       && toggleSplitModel.PrimaryRuns == 2 && toggleSplitModel.LastCommandState == false
       && observedOrder.TakeLast(2).SequenceEqual(new[] { "checked", "click" }),
       "A subsequent unhandled primary click toggles off and observes the false state");
toggleSplit.Command = new DisabledPreviewCommand();
Dispatcher.UIThread.RunJobs();
Assert(!toggleSplit.IsEffectivelyEnabled && !toggleSecondary.IsEffectivelyEnabled, "Primary command disable applies to both parts");
window.Close();
Console.WriteLine("OK: ToggleSplitButton bound state, primary event order, separate flyout, handled click and disable");

var scrollView = new ScrollAreaView();
window = Show(scrollView);
var scroller = scrollView.FindControl<ScrollViewer>("NotesScroller")!;
var goToEnd = scrollView.FindControl<Button>("GoToEnd")!;
var goToStart = scrollView.FindControl<Button>("GoToStart")!;
Assert(scroller.Viewport.Height > 0 && scroller.Extent.Height > scroller.Viewport.Height
    && scroller.Offset.Y == 0, "ScrollViewer starts at the top with visible overflow");
Click(window, goToEnd);
Assert(scroller.Offset.Y > 0 && Math.Abs(scroller.Offset.Y -
    (scroller.Extent.Height - scroller.Viewport.Height)) < 0.01,
    "The end command reaches the bottom of the real viewport");
Click(window, goToStart);
Assert(scroller.Offset.Y == 0, "The start command restores the top");
scroller.Content = new Border { Height = 40 };
window.UpdateLayout();
Dispatcher.UIThread.RunJobs();
Assert(scroller.Extent.Height <= scroller.Viewport.Height, "Short content fits the viewport");
Click(window, goToEnd);
Assert(scroller.Offset.Y == 0, "Content without overflow does not scroll");
window.Close();

var menuView = new MenuPreviewView();
window = Show(menuView);
var previewMenuRoot = menuView.FindControl<Menu>("PreviewMenu")!;
var menu = menuView.FindControl<MenuItem>("FileMenu")!;
var menuPreview = menuView.FindControl<MenuItem>("PreviewEntry")!;
var permitPreview = menuView.FindControl<CheckBox>("AllowPreview")!;
var menuStatus = menuView.FindControl<TextBlock>("MenuPreviewStatus")!;
var menuModel = (MenuPreviewViewModel)menuView.DataContext!;
Assert(menuStatus.Text == "No preview" && permitPreview.IsChecked == true,
    "The menu sample starts without a preview and allows the command");
int menuOpenedCount = 0, menuClosedCount = 0;
previewMenuRoot.Opened += (_, e) =>
{
    Assert(ReferenceEquals(e.Source, previewMenuRoot), "Opened source is the root menu");
    menuOpenedCount++;
};
previewMenuRoot.Closed += (_, e) =>
{
    Assert(ReferenceEquals(e.Source, previewMenuRoot), "Closed source is the root menu");
    menuClosedCount++;
};
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && previewMenuRoot.SelectedIndex == -1,
    "The menu root is initially closed and unselected");
previewMenuRoot.Open();
previewMenuRoot.Open();
Dispatcher.UIThread.RunJobs();
Assert(previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && menuOpenedCount == 1
    && menuModel.PreviewCount == 0, "Open twice opens the root once without opening the submenu or running a command");
Assert(previewMenuRoot.SelectedIndex == 0, "Default interaction handler selects the first root item on Opened");
previewMenuRoot.Close();
previewMenuRoot.Close();
Dispatcher.UIThread.RunJobs();
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && previewMenuRoot.SelectedIndex == -1
    && menuClosedCount == 1 && menuModel.PreviewCount == 0, "Close twice resets selection once without an action");
ClickAt(window, menu);
Assert(previewMenuRoot.IsOpen && menu.IsSubMenuOpen && menuOpenedCount == 2
    && menuModel.PreviewCount == 0, "Clicking File opens the root and submenu without executing Preview");
previewMenuRoot.Close();
Dispatcher.UIThread.RunJobs();
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && previewMenuRoot.SelectedIndex == -1
    && menuClosedCount == 2 && menuModel.PreviewCount == 0, "Close on an open submenu dismisses it without an action");
ClickAt(window, menu);
Assert(previewMenuRoot.IsOpen && menu.IsSubMenuOpen && menuModel.PreviewCount == 0,
    "Opening File again does not execute Preview");
ClickAt(TopLevel.GetTopLevel(menuPreview)!, menuPreview);
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && menuStatus.Text == "Preview opened: 1"
    && menuOpenedCount == 3 && menuClosedCount == 3,
    "A pointer click on the real menu entry runs its command once and closes the menu");
menu.IsSubMenuOpen = true;
Dispatcher.UIThread.RunJobs();
Assert(previewMenuRoot.IsOpen && menu.IsSubMenuOpen && menuOpenedCount == 3
    && menuModel.PreviewCount == 1, "Direct submenu change sets root IsOpen without raising Menu.Opened");
previewMenuRoot.Close();
Dispatcher.UIThread.RunJobs();
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && previewMenuRoot.SelectedIndex == -1
    && menuClosedCount == 4 && menuModel.PreviewCount == 1, "Explicit close resets direct submenu change");
Assert(permitPreview.Focus(), "A control in the preview view accepts focus");
PressPreviewShortcut(window);
Assert(!menu.IsSubMenuOpen && menuStatus.Text == "Preview opened: 2",
    "Ctrl+P runs the same command with the menu closed");
var previewKeyBinding = menuView.KeyBindings.Single();
menuView.KeyBindings.Remove(previewKeyBinding);
PressPreviewShortcut(window);
Assert(menuPreview.InputGesture is not null && menuStatus.Text == "Preview opened: 2",
    "InputGesture alone displays the shortcut but does not execute the command");
menuView.KeyBindings.Add(previewKeyBinding);
Click(window, permitPreview);
Assert(!menuModel.PreviewAllowed && !menuModel.OpenPreview.CanExecute(null),
    "Turning off the checkbox makes the same command unavailable");
PressPreviewShortcut(window);
Assert(menuStatus.Text == "Preview opened: 2", "The disabled command cannot run from Ctrl+P");
ClickAt(window, menu);
Assert(menu.IsSubMenuOpen && !menuPreview.IsEffectivelyEnabled,
    "The leaf is disabled when it becomes visible and the command cannot execute");
ClickAt(window, menuStatus);
Assert(!previewMenuRoot.IsOpen && !menu.IsSubMenuOpen && menuModel.PreviewCount == 2,
    "Clicking outside the menu closes it without changing preview count");
Console.WriteLine("OK: Menu root Open/Close, duplicate calls, selection and submenu independent of command");
window.Close();

static void PressPreviewShortcut(Window window)
{
    window.KeyPressQwerty(PhysicalKey.P, Avalonia.Input.RawInputModifiers.Control);
    window.KeyReleaseQwerty(PhysicalKey.P, Avalonia.Input.RawInputModifiers.Control);
    Dispatcher.UIThread.RunJobs();
}

static void ClickAt(TopLevel root, Control target)
{
    var midpoint = target.TranslatePoint(new Point(target.Bounds.Width / 2, target.Bounds.Height / 2), root)
        ?? throw new Exception("Target not in the root");
    root.MouseDown(midpoint, MouseButton.Left);
    root.MouseUp(midpoint, MouseButton.Left);
    Dispatcher.UIThread.RunJobs();
}

var splitPane = new SplitPaneView();
window = Show(splitPane);
var paneGrid = splitPane.FindControl<Grid>("SplitPane")!;
var paneDivider = splitPane.FindControl<GridSplitter>("PaneDivider")!;
(double Left, double Divider, double Right) Widths() =>
    (paneGrid.ColumnDefinitions[0].ActualWidth, paneGrid.ColumnDefinitions[1].ActualWidth,
        paneGrid.ColumnDefinitions[2].ActualWidth);
var initialPanes = Widths();
Assert(initialPanes.Left > 120 && initialPanes.Right > 120 && initialPanes.Divider == 12,
    "The splitter starts between two resizable panels");
var grip = paneDivider.TranslatePoint(new Point(paneDivider.Bounds.Width / 2, 20), window)!.Value;
window.MouseMove(grip);
window.MouseDown(grip, MouseButton.Left);
var dragged = new Point(grip.X + 32, grip.Y);
window.MouseMove(dragged);
window.MouseUp(dragged, MouseButton.Left);
window.UpdateLayout();
Dispatcher.UIThread.RunJobs();
var afterPointer = Widths();
Assert(Math.Abs(afterPointer.Left - initialPanes.Left - 32) < 0.01 &&
    Math.Abs(initialPanes.Right - afterPointer.Right - 32) < 0.01 && afterPointer.Divider == 12,
    "Dragging increases one panel and shrinks the other without changing the splitter");
Assert(paneDivider.Focus(), "The splitter can receive keyboard focus");
void SplitRight()
{
    window.KeyPressQwerty(PhysicalKey.ArrowRight, Avalonia.Input.RawInputModifiers.None);
    window.KeyReleaseQwerty(PhysicalKey.ArrowRight, Avalonia.Input.RawInputModifiers.None);
    window.UpdateLayout();
    Dispatcher.UIThread.RunJobs();
}
SplitRight();
var afterKey = Widths();
Assert(Math.Abs(afterKey.Left - afterPointer.Left - 10) < 0.01 &&
    Math.Abs(afterPointer.Right - afterKey.Right - 10) < 0.01 && afterKey.Divider == 12,
    "The focused splitter moves by the configured keyboard increment");
for (var step = 0; step < 60 && Widths().Right > 120.01; step++)
    SplitRight();
var atMinimum = Widths();
Assert(Math.Abs(atMinimum.Right - 120) < 0.01 && atMinimum.Divider == 12,
    "The right panel reaches, but does not cross, its minimum");
SplitRight();
Assert(Widths() == atMinimum, "The same key cannot shrink the right panel below its minimum");
window.Close();

var bookingView = new BookingCalendarView();
window = Show(bookingView);
var booking = bookingView.FindControl<Calendar>("BookingCalendar")!;
var bookingSummary = bookingView.FindControl<TextBlock>("SelectionSummary")!;
DateTime June(int day) => new(2027, 6, day);
CalendarDayButton BookingDay(int day) => booking.GetVisualDescendants().OfType<CalendarDayButton>()
    .Single(b => b.IsVisible && b.DataContext is DateTime date && date == June(day));
Assert(booking.DisplayDate.Month == 6 && booking.DisplayDate.Year == 2027
    && booking.SelectedDates.Count == 0 && bookingSummary.Text == "No dates selected",
    "The configured month is visible without preselecting a date");
Click(window, BookingDay(14));
Click(window, BookingDay(16));
var expectedBookingDays = new[] { June(14), June(15), June(16) };
Assert(booking.SelectedDates.OrderBy(d => d).SequenceEqual(expectedBookingDays)
    && bookingSummary.Text == "2027-06-14 to 2027-06-16",
    "Two pointer clicks select the inclusive range and update the visible summary");
Click(window, BookingDay(18));
Assert(booking.SelectedDates.OrderBy(d => d).SequenceEqual(expectedBookingDays)
    && !booking.SelectedDates.Contains(June(18)) && bookingSummary.Text == "2027-06-14 to 2027-06-16",
    "Clicking the unavailable date does not change the selection or the summary");
window.Close();

var stepView = new PreviewStepView();
window = Show(stepView);
var nextStep = stepView.FindControl<RepeatButton>("NextStep")!;
var stepSummary = stepView.FindControl<TextBlock>("StepSummary")!;
var stepCenter = nextStep.TranslatePoint(new Point(nextStep.Bounds.Width / 2, nextStep.Bounds.Height / 2), window)!.Value;
Assert(stepSummary.Text == "Step 0 / 8" && nextStep.Delay == 450 && nextStep.Interval == 125,
    "The preview starts at zero with the prescribed delay and interval");
window.MouseMove(stepCenter);
window.MouseDown(stepCenter, MouseButton.Left);
Dispatcher.UIThread.RunJobs();
Assert(nextStep.IsPressed && stepSummary.Text == "Step 1 / 8", "Press advances a step before release");
window.MouseUp(stepCenter, MouseButton.Left);
Dispatcher.UIThread.RunJobs();
Assert(!nextStep.IsPressed && stepSummary.Text == "Step 1 / 8", "Release resets pressed state without another step");
for (var index = 0; index < 12; index++)
    Click(window, nextStep);
Assert(stepSummary.Text == "Step 8 / 8", "Repeated input cannot advance past the last preview step");
window.Close();

var textWidth = new TextWidthView();
window = Show(textWidth, 900);
var wrappedText = textWidth.FindControl<TextBlock>("WrappedText")!;
var ellipsisText = textWidth.FindControl<TextBlock>("EllipsisText")!;
const string fullStatus = "Preview complete: review the generated report.";
Assert(wrappedText.Text == fullStatus && ellipsisText.Text == fullStatus,
    "The different layouts share the complete source text");
Assert(wrappedText.TextLayout.TextLines.Count > 1 &&
       ellipsisText.TextLayout.TextLines.Count == 1 &&
       ellipsisText.TextLayout.TextLines[0].HasCollapsed,
    "At the same narrow width Wrap wraps and CharacterEllipsis collapses one line");
wrappedText.Width = 800;
ellipsisText.Width = 800;
window.UpdateLayout();
Assert(wrappedText.TextLayout.TextLines.Count == 1 &&
       ellipsisText.TextLayout.TextLines.Count == 1 &&
       !ellipsisText.TextLayout.TextLines[0].HasCollapsed &&
       wrappedText.Text == fullStatus && ellipsisText.Text == fullStatus,
    "A larger width restores the complete layout without changing the source");
Console.WriteLine("OK: TextBlock narrow wrapping, one collapsed line, wide layout and preserved source text");
window.Close();

var diagnostic = new DiagnosticTextView();
window = Show(diagnostic);
var diagnosticLine = diagnostic.FindControl<SelectableTextBlock>("DiagnosticLine")!;
const string originalDiagnostic = "Preview abc-017: Ready";
var copyRequests = 0;
diagnosticLine.CopyingToClipboard += (_, args) =>
{
    copyRequests++;
    args.Handled = true;
};
Assert(diagnosticLine.Focus(), "The selectable diagnostic has keyboard focus");
window.KeyPressQwerty(PhysicalKey.A, Avalonia.Input.RawInputModifiers.Control);
Dispatcher.UIThread.RunJobs();
Assert(diagnosticLine.CanCopy && diagnosticLine.SelectedText == originalDiagnostic,
    "Select-all selects the original diagnostic");
diagnosticLine.SelectionStart = 8;
diagnosticLine.SelectionEnd = 15;
Dispatcher.UIThread.RunJobs();
Assert(diagnosticLine.SelectedText == "abc-017" && Texts(diagnostic).Contains("Selected: abc-017"),
    "The selected substring is displayed by the element binding");
window.KeyPressQwerty(PhysicalKey.C, Avalonia.Input.RawInputModifiers.Control);
Dispatcher.UIThread.RunJobs();
Assert(copyRequests == 1 && diagnosticLine.Text == originalDiagnostic,
    "Copy raises one request without changing diagnostic text");
diagnosticLine.ClearSelection();
window.KeyPressQwerty(PhysicalKey.C, Avalonia.Input.RawInputModifiers.Control);
Dispatcher.UIThread.RunJobs();
Assert(!diagnosticLine.CanCopy && diagnosticLine.SelectedText == "" && copyRequests == 1 &&
    diagnosticLine.Text == originalDiagnostic, "Copy with empty selection has no effect");
// Text replacement changes what the numerical selection denotes.
void ObserveDiagnostic(string step, int start, int end, string selection, bool canCopy, int requests)
{
    Dispatcher.UIThread.RunJobs();
    Assert(diagnosticLine.SelectionStart == start && diagnosticLine.SelectionEnd == end,
        step + ": selection endpoints");
    Assert(diagnosticLine.SelectedText == selection && diagnosticLine.CanCopy == canCopy &&
        Texts(diagnostic).Contains("Selected: " + selection), step + ": selection, copy state and bound text");
    diagnosticLine.Copy();
    Assert(copyRequests == requests, step + ": copy request count");
    Console.WriteLine($"Selection replacement {step}: {start},{end}; selected={selection}; copy={canCopy}; requests={requests}");
}
diagnosticLine.SelectionStart = 15;
diagnosticLine.SelectionEnd = 8;
ObserveDiagnostic("reverse", 15, 8, "abc-017", true, 2);
diagnosticLine.Text = "Preview xyz-999: Busy";
ObserveDiagnostic("same length", 15, 8, "xyz-999", true, 3);
diagnosticLine.Text = "Short";
ObserveDiagnostic("shorter", 5, 5, "", false, 3);
diagnosticLine.Text = originalDiagnostic;
ObserveDiagnostic("restored text", 15, 8, "abc-017", true, 4);
// Select zero explicitly at the beginning of each new diagnostic, not just at a temporarily clamped index.
diagnosticLine.SelectionStart = 0;
diagnosticLine.SelectionEnd = 0;
ObserveDiagnostic("reset endpoints", 0, 0, "", false, 4);
diagnosticLine.Text = "Preview xyz-999: Busy";
ObserveDiagnostic("after reset", 0, 0, "", false, 4);
window.Close();

var toolView = new ToolPaneView();
window = Show(toolView);
var toolModel = (ToolPaneViewModel)toolView.DataContext!;
var toolPane = toolView.FindControl<SplitView>("ToolPane")!;
var toggleTools = toolView.FindControl<Avalonia.Controls.Primitives.ToggleButton>("ToggleTools")!;
var toolText = toolView.FindControl<TextBlock>("ToolText")!;
var mainPreview = toolView.FindControl<TextBlock>("MainPreview")!;
// Disable Fluent template animation only in this test so layout assertions do not depend on frame time.
var paneRoot = toolPane.GetVisualDescendants().OfType<Panel>().Single(x => x.Name == "PART_PaneRoot");
paneRoot.Transitions = null;
bool VisibleInWindow(Control control) =>
    window.GetVisualDescendants().Contains(control) && control.IsEffectivelyVisible &&
    control.Bounds.Width > 0 && control.Bounds.Height > 0;

Assert(!new SplitView().IsPaneOpen && !toolModel.ToolsOpen && !toolPane.IsPaneOpen &&
       !VisibleInWindow(toolText) && VisibleInWindow(mainPreview),
    "SplitView starts closed and its preview remains visible");
Click(window, toggleTools);
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(toolModel.ToolsOpen && toolPane.IsPaneOpen && VisibleInWindow(toolText) &&
       VisibleInWindow(mainPreview) && mainPreview.Text == "Preview abc-017",
    "Tools toggle opens the side pane without replacing the preview");

toolPane.SetCurrentValue(SplitView.IsPaneOpenProperty, false);
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(!toolModel.ToolsOpen && !toolPane.IsPaneOpen && toggleTools.IsChecked == false &&
       !VisibleInWindow(toolText) && VisibleInWindow(mainPreview),
    "SplitView close propagates to the ViewModel and toggle");

toolModel.ToolsOpen = true;
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(toolPane.IsPaneOpen && toggleTools.IsChecked == true,
    "ViewModel reopens SplitView after the close");
window.Close();

var stripView = new SectionStripView();
window = Show(stripView);
var stripModel = (SectionStripViewModel)stripView.DataContext!;
var sectionsStrip = stripView.FindControl<Avalonia.Controls.Primitives.TabStrip>("SectionsStrip")!;
var sectionContent = stripView.FindControl<ContentControl>("SectionContent")!;
Assert(ReferenceEquals(sectionsStrip.SelectedItem, stripModel.Sections[0]) &&
       ReferenceEquals(sectionContent.Content, stripModel.Sections[0]) &&
       Texts(sectionContent).Contains("Workspace: Demo"),
    "TabStrip starts with the first object and shows its separate content");
var checksHeader = sectionsStrip.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.TabStripItem>()
    .Single(item => ReferenceEquals(item.DataContext, stripModel.Sections[1]));
var checksCenter = checksHeader.TranslatePoint(
    new Point(checksHeader.Bounds.Width / 2, checksHeader.Bounds.Height / 2), window)!.Value;
window.MouseDown(checksCenter, MouseButton.Left);
window.MouseUp(checksCenter, MouseButton.Left);
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(ReferenceEquals(sectionsStrip.SelectedItem, stripModel.Sections[1]) &&
       ReferenceEquals(stripModel.ActiveSection, stripModel.Sections[1]),
    "Selecting the Checks header updates the ViewModel object");
Assert(ReferenceEquals(sectionContent.Content, stripModel.Sections[1]) &&
       Texts(sectionContent).Contains("Pending checks: 2") &&
       !Texts(sectionContent).Contains("Workspace: Demo"),
    "TabStrip selection drives separate content");
stripModel.ActiveSection = stripModel.Sections[0];
Dispatcher.UIThread.RunJobs();
window.UpdateLayout();
Assert(ReferenceEquals(sectionsStrip.SelectedItem, stripModel.Sections[0]) &&
       Texts(sectionContent).Contains("Workspace: Demo"),
    "ViewModel selection updates both the TabStrip and separate content");
window.Close();

var badgeView = new BadgeScaleView();
window = Show(badgeView, 560);
void VerifyBadge(string prefix, double expectedWidth, double expectedHeight)
{
    var child = badgeView.FindControl<Border>(prefix + "Badge")!;
    Assert(child.Bounds.Size == new Size(100, 50), $"{prefix}: authored child size stays 100 x 50");
    var origin = child.TranslatePoint(new Point(0, 0), window)!.Value;
    var corner = child.TranslatePoint(new Point(100, 50), window)!.Value;
    var size = corner - origin;
    Assert(Math.Abs(size.X - expectedWidth) < 0.1 && Math.Abs(size.Y - expectedHeight) < 0.1,
        $"{prefix}: transformed bounds are {expectedWidth} x {expectedHeight}; got {size.X} x {size.Y}");
}
Assert(new Viewbox().Stretch == Avalonia.Media.Stretch.Uniform &&
       new Viewbox().StretchDirection == Avalonia.Media.StretchDirection.Both,
    "Viewbox defaults preserve ratio and scale in both directions");
VerifyBadge("Fit", 120, 60);
VerifyBadge("Cover", 200, 100);
VerifyBadge("Fill", 120, 100);
VerifyBadge("Down", 100, 50);
var coverBox = badgeView.FindControl<Viewbox>("CoverBox")!;
Assert(coverBox.ClipToBounds, "UniformToFill Viewbox enables clipping");
window.Close();

var contentView = new ContentChoiceView();
window = Show(contentView);
var contentModel = (ContentChoiceViewModel)contentView.DataContext!;
var boundNote = contentView.FindControl<ContentControl>("BoundNote")!;
var directNote = contentView.FindControl<ContentControl>("DirectNote")!;
var fixedBadge = contentView.FindControl<Border>("FixedBadge")!;
Assert(ReferenceEquals(boundNote.Content, contentModel.Current) && Texts(boundNote).Contains("Draft note"),
    "ContentControl renders the initial data object through its template");
Click(window, contentView.FindControl<Button>("NextNote")!);
Assert(contentModel.Current.Message == "Reviewed note" &&
       ReferenceEquals(boundNote.Content, contentModel.Current) &&
       Texts(boundNote).Contains("Reviewed note") && !Texts(boundNote).Contains("Draft note"),
    "ContentControl updates the displayed template when Current changes");
Assert(ReferenceEquals(directNote.Content, fixedBadge) &&
       directNote.GetVisualDescendants().Any(child => ReferenceEquals(child, fixedBadge)) &&
       Texts(directNote).Contains("Local example"),
    "ContentControl presents the same directly embedded control");
window.Close();

var noticeView = new NoticeListView();
window = Show(noticeView);
var noticeModel = (NoticeListViewModel)noticeView.DataContext!;
var noticeItems = noticeView.FindControl<ItemsControl>("NoticeItems")!;
Assert(ReferenceEquals(noticeItems.ItemsSource, noticeModel.Notices) && noticeItems.ItemCount == 2,
    "ItemsControl receives both objects from the view model");
var noticeTexts = Texts(noticeItems).ToArray();
Assert(noticeTexts.SequenceEqual(new[] { "Build", "Passed", "Review", "Pending" }),
    "ItemsControl renders each notice title and detail in its own template");
// The action replaces only the immutable review record and sends one Replace event.
var firstNotice = noticeModel.Notices[0];
var pendingNotice = noticeModel.Notices[1];
var noticeEvents = new List<System.Collections.Specialized.NotifyCollectionChangedEventArgs>();
((System.Collections.Specialized.INotifyCollectionChanged)noticeModel.Notices).CollectionChanged +=
    (_, e) => noticeEvents.Add(e);
var approveReview = noticeView.FindControl<Button>("ApproveReviewButton")!;
Assert(ReferenceEquals(approveReview.Command, noticeModel.ApproveReview), "View binds the actual approval command");
Click(window, approveReview);
Assert(ReferenceEquals(noticeItems.ItemsSource, noticeModel.Notices) && noticeItems.ItemCount == 2 &&
    ReferenceEquals(noticeModel.Notices[0], firstNotice) &&
    !ReferenceEquals(noticeModel.Notices[1], pendingNotice) && pendingNotice.Detail == "Pending" &&
    noticeModel.Notices[1].Detail == "Approved", "Approval replaces only the review record");
Assert(noticeEvents.Count == 1 && noticeEvents[0].Action == System.Collections.Specialized.NotifyCollectionChangedAction.Replace &&
    noticeEvents[0].OldStartingIndex == 1 && noticeEvents[0].NewStartingIndex == 1 &&
    ReferenceEquals(noticeEvents[0].OldItems![0], pendingNotice) &&
    ReferenceEquals(noticeEvents[0].NewItems![0], noticeModel.Notices[1]), "One Replace event carries the exact old and new records");
Assert(Texts(noticeItems).SequenceEqual(new[] { "Build", "Passed", "Review", "Approved" }),
    "Replacing a notice updates the visible card");
Console.WriteLine($"Notice approval: source={noticeModel.Notices[1].Detail}; visual={string.Join("/", Texts(noticeItems))}; changes={noticeEvents.Count}");
var approvedNotice = noticeModel.Notices[1];
Click(window, approveReview);
Assert(ReferenceEquals(noticeModel.Notices[1], approvedNotice) && noticeEvents.Count == 1 &&
    Texts(noticeItems).SequenceEqual(new[] { "Build", "Passed", "Review", "Approved" }),
    "Repeated approval is a no-op");
Console.WriteLine($"Notice repeated: source={noticeModel.Notices[1].Detail}; visual={string.Join("/", Texts(noticeItems))}; changes={noticeEvents.Count}");
window.Close();

var ticketForm = new TicketFormView();
window = Show(ticketForm);
var ticketBox = ticketForm.FindControl<TextBox>("TicketBox")!;
var groupBox = ticketForm.FindControl<TextBox>("GroupBox")!;
var ticketLabel = ticketForm.FindControl<Label>("TicketLabel")!;
Assert(!ticketLabel.IsTabStop, "Label does not add a separate tab stop");
Assert(groupBox.Focus(), "Group field starts focused");
window.KeyPressQwerty(PhysicalKey.T, Avalonia.Input.RawInputModifiers.Alt);
Dispatcher.UIThread.RunJobs();
Assert(ticketBox.IsFocused, "Label access key moves focus to the designated input");
ClickAt(window, ticketForm.FindControl<Label>("GroupLabel")!);
Assert(groupBox.IsFocused, "Clicking the label moves focus to its target");
// A point inside the label's padding is not necessarily a hit on its text.
ticketLabel.Padding = new Thickness(20);
window.UpdateLayout();
Dispatcher.UIThread.RunJobs();
Assert(ticketLabel.Bounds.Width > 40 && ticketLabel.Bounds.Height > 40,
    "The padding probe has a real laid-out label");
var paddingPoint = ticketLabel.TranslatePoint(new Point(5, 5), window)
    ?? throw new Exception("Label not attached");
void ClickLabelPadding()
{
    window.MouseDown(paddingPoint, MouseButton.Left);
    window.MouseUp(paddingPoint, MouseButton.Left);
    Dispatcher.UIThread.RunJobs();
}
Assert(groupBox.Focus(), "Start outside the label's target");
ClickLabelPadding();
Assert(ticketBox.IsFocused, "The example's transparent background makes padding clickable");
ticketLabel.Background = null;
Assert(groupBox.Focus(), "Restore initial focus before removing the background");
window.UpdateLayout();
Dispatcher.UIThread.RunJobs();
ClickLabelPadding();
Assert(!ticketBox.IsFocused, "A null background is not a painted hit area in the padding");
ticketLabel.Background = Brushes.Transparent;
Assert(groupBox.Focus(), "Restore initial focus before reinstating the background");
window.UpdateLayout();
Dispatcher.UIThread.RunJobs();
ClickLabelPadding();
Assert(ticketBox.IsFocused, "Transparent restores the padding hit without adding a visible fill");
window.Close();
Console.WriteLine("OK: Label padding hit: transparent, null, transparent");

var textEntry = new TextEntryView();
window = Show(textEntry);
var titleBox = textEntry.FindControl<TextBox>("TitleBox")!;
var notesBox = textEntry.FindControl<TextBox>("NotesBox")!;
var referenceBox = textEntry.FindControl<TextBox>("ReferenceBox")!;
Assert(titleBox.Focus(), "Title field can receive input");
window.KeyTextInput("A");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyTextInput("B");
Dispatcher.UIThread.RunJobs();
Assert(titleBox.Text == "AB", "Single-line TextBox does not store a newline on Enter");
Assert(notesBox.Focus(), "Notes field can receive input");
window.KeyTextInput("A");
window.KeyPressQwerty(PhysicalKey.Enter, Avalonia.Input.RawInputModifiers.None);
window.KeyTextInput("B");
Dispatcher.UIThread.RunJobs();
Assert(notesBox.Text?.Replace("\r\n", "\n") == "A\nB", "Multiline TextBox stores a newline on Enter");
Assert(referenceBox.Focus(), "Read-only reference remains focusable");
window.KeyTextInput("X");
Dispatcher.UIThread.RunJobs();
Assert(referenceBox.Text == "CASE-120", "Read-only TextBox rejects keyboard text");
window.Close();

var toggleStates = new ToggleStatesView();
window = Show(toggleStates);
var binaryToggle = toggleStates.FindControl<Avalonia.Controls.Primitives.ToggleButton>("BinaryToggle")!;
var ternaryToggle = toggleStates.FindControl<Avalonia.Controls.Primitives.ToggleButton>("TernaryToggle")!;
Assert(binaryToggle.IsChecked == false && ternaryToggle.IsChecked == false, "Both ToggleButtons start unchecked");
foreach (bool expected in new[] { true, false, true, false })
{
    ClickAt(window, binaryToggle);
    Assert(binaryToggle.IsChecked == expected, "Two-state ToggleButton alternates without null");
}

foreach (bool? expected in new bool?[] { true, null, false })
{
    ClickAt(window, ternaryToggle);
    Assert(ternaryToggle.IsChecked == expected, "Three-state ToggleButton cycles through null");
}
window.Close();

var borderView = new BorderSpacingView();
window = Show(borderView);
var host = borderView.FindControl<Grid>("Host")!;
var frame = borderView.FindControl<Border>("Frame")!;
var note = borderView.FindControl<StackPanel>("Note")!;
Assert(ReferenceEquals(frame.Child, note) && note.Children.Count == 2,
    "Border owns one container that holds two labels");
Assert(frame.TranslatePoint(new Point(0, 0), host) == new Point(16, 16) &&
       frame.Bounds.Size == new Size(184, 96), "Border margin stays outside the fixed frame");
Assert(note.Bounds == new Rect(10, 10, 156, 68),
    $"Border thickness and padding place the child at (10, 10, 156, 68), got {note.Bounds}");
window.Close();

var dockView = new DockLayoutView();
window = Show(dockView);
var dockHeading = dockView.FindControl<Border>("Heading")!;
var dockTools = dockView.FindControl<Border>("Tools")!;
var dockBody = dockView.FindControl<Border>("ContentArea")!;
Assert(dockHeading.Bounds == new Rect(0, 0, 240, 24), "First docked child spans the top");
Assert(dockTools.Bounds == new Rect(0, 24, 64, 116), "Second child docks in remaining area");
Assert(dockBody.Bounds == new Rect(64, 24, 176, 116),
    $"DockPanel last child fills remaining area, got {dockBody.Bounds}");
window.Close();

var uniformView = new UniformTilesView();
window = Show(uniformView);
var firstTile = uniformView.FindControl<Border>("FirstTile")!;
var hiddenTile = uniformView.FindControl<Border>("HiddenTile")!;
var secondTile = uniformView.FindControl<Border>("SecondTile")!;
var thirdTile = uniformView.FindControl<Border>("ThirdTile")!;
Assert(!hiddenTile.IsVisible, "Hidden tile must remain hidden");
Assert(firstTile.Bounds == new Rect(120, 0, 100, 60),
    $"UniformGrid first tile starts in column 2, got {firstTile.Bounds}");
Assert(secondTile.Bounds == new Rect(0, 70, 100, 60), "Hidden tile must not consume a cell");
Assert(thirdTile.Bounds == new Rect(120, 70, 100, 60), "Third tile stays in row 2");
window.Close();

var relativeView = new RelativeStatusView();
window = Show(relativeView);
var relativeHeader = relativeView.FindControl<Border>("HeaderBlock")!;
var relativeStatus = relativeView.FindControl<Border>("StatusBlock")!;
var relativeAction = relativeView.FindControl<Button>("ActionButton")!;
Assert(relativeHeader.Bounds == new Rect(0, 0, 140, 30),
    $"RelativePanel heading starts at the top left, got {relativeHeader.Bounds}");
Assert(relativeStatus.Bounds == new Rect(0, 30, 100, 34),
    $"RelativePanel status is below the heading, got {relativeStatus.Bounds}");
Assert(relativeAction.Bounds == new Rect(100, 30, 80, 34),
    $"RelativePanel action is right of the status and top-aligned, got {relativeAction.Bounds}");
window.Close();

Console.WriteLine("OK: RelativePanel named sibling relationships");

var wrapView = new WrapCardsView();
window = Show(wrapView);
void VerifyCard(string name, Rect expected)
{
    var card = wrapView.FindControl<Border>(name)!;
    Assert(card.Bounds == expected, $"WrapPanel {name}: expected {expected}, got {card.Bounds}");
}
VerifyCard("NarrowSecond", new Rect(72, 0, 64, 30));
VerifyCard("NarrowThird", new Rect(0, 36, 64, 30));
VerifyCard("WideSecond", new Rect(72, 0, 64, 30));
VerifyCard("WideThird", new Rect(144, 0, 64, 30));
window.Close();

Console.WriteLine("OK: WrapPanel wrap and distinct item/line spacing");

var stackCards = new StackCardsView();
window = Show(stackCards);
var horizontalStack = stackCards.FindControl<StackPanel>("HorizontalCards")!;
var horizontalSecond = stackCards.FindControl<Border>("HorizontalSecond")!;
var horizontalThird = stackCards.FindControl<Border>("HorizontalThird")!;
Assert(horizontalSecond.Bounds == new Rect(48, 0, 40, 20),
    "StackPanel places the second horizontal child after the spacing");
Assert(horizontalStack.Bounds.Width == 88 && horizontalThird.Bounds == new Rect(96, 0, 40, 20),
    "StackPanel keeps the third child on the same row outside the narrow viewport");
var verticalSecond = stackCards.FindControl<Border>("VerticalSecond")!;
var verticalThird = stackCards.FindControl<Border>("VerticalThird")!;
Assert(verticalSecond.Bounds.Y == 32 && verticalThird.Bounds.Y == 60,
    "StackPanel spacing and an individual top margin are additive");
window.Close();
Console.WriteLine("OK: StackPanel orientation, spacing, margin and no wrap");

var canvasView = new CanvasAnchorsView();
window = Show(canvasView);
void VerifyCanvasMarker(string name, Rect expected)
{
    var marker = canvasView.FindControl<Border>(name)!;
    Assert(marker.Bounds == expected, $"Canvas {name}: expected {expected}, got {marker.Bounds}");
}
VerifyCanvasMarker("NarrowOrigin", new Rect(0, 0, 24, 16));
VerifyCanvasMarker("WideOrigin", new Rect(0, 0, 24, 16));
VerifyCanvasMarker("NarrowLeading", new Rect(28, 16, 24, 16));
VerifyCanvasMarker("WideLeading", new Rect(28, 16, 24, 16));
VerifyCanvasMarker("NarrowTrailing", new Rect(124, 70, 24, 16));
VerifyCanvasMarker("WideTrailing", new Rect(164, 70, 24, 16));
window.Close();

Console.WriteLine("OK: Canvas fixed leading offsets, trailing offsets and defaults");

var contextView = new ContextPreviewView();
var contextWindow = Show(contextView);
var contextHost = contextView.FindControl<Border>("ContextHost")!;
var menuEnabled = contextView.FindControl<CheckBox>("OfferContext")!;
var directPreview = contextView.FindControl<Button>("PreviewButton")!;
var contextStatus = contextView.FindControl<TextBlock>("PreviewStatus")!;
var contextMenu = contextHost.ContextMenu!;
var contextPreviewItem = contextMenu.Items.OfType<MenuItem>().Single();

contextHost.RaiseEvent(new ContextRequestedEventArgs());
Dispatcher.UIThread.RunJobs();
Assert(contextMenu.IsOpen && contextStatus.Text == "Preview opened: 0",
    "ContextRequested opens the attached menu without executing its action");
contextPreviewItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
Dispatcher.UIThread.RunJobs();
Assert(contextStatus.Text == "Preview opened: 1", "The context entry runs the preview once");
contextMenu.Close();
Dispatcher.UIThread.RunJobs();

menuEnabled.IsChecked = false;
contextHost.RaiseEvent(new ContextRequestedEventArgs());
Dispatcher.UIThread.RunJobs();
Assert(!contextMenu.IsOpen && contextStatus.Text == "Preview opened: 1",
    "Opening cancellation suppresses the requested menu and does not run its action");
Click(contextWindow, directPreview);
Assert(contextStatus.Text == "Preview opened: 2", "The visible button runs the same preview independently");
contextWindow.Close();
Console.WriteLine("OK: ContextMenu opening, cancellation and shared preview action");

var previewTipView = new PreviewTipView();
var tipWindow = Show(previewTipView);
var tipButton = previewTipView.FindControl<Button>("PreviewHost")!;
var tipStatus = previewTipView.FindControl<TextBlock>("PreviewStatus")!;
var tipResult = previewTipView.FindControl<TextBlock>("PreviewResult")!;
Assert(tipStatus.IsVisible && tipStatus.Text == "Preview format: text only" && !ToolTip.GetIsOpen(tipButton),
    "Preview format remains visible without an open tooltip");
var tipContent = ToolTip.GetTip(tipButton) as TextBlock;
Assert(tipContent?.Text == "Opens a temporary preview; no file is written.", "Tooltip carries the supplemental text");
ToolTip.SetIsOpen(tipButton, true);
Dispatcher.UIThread.RunJobs();
Assert(ToolTip.GetIsOpen(tipButton) && tipContent?.IsAttachedToVisualTree() == true &&
    tipResult.Text == "Preview not opened", "Explicit open attaches the tooltip without executing the action");
ToolTip.SetIsOpen(tipButton, false);
Dispatcher.UIThread.RunJobs();
Assert(!ToolTip.GetIsOpen(tipButton) && tipContent?.IsAttachedToVisualTree() == false && tipStatus.IsVisible,
    "Closing detaches the tooltip but leaves the preview format visible");
// The opening event has distinct routing and cancellation flags. Use the actual attached event on the view's button.
EventHandler<CancelRoutedEventArgs> cancelTipOpening = (_, args) => args.Cancel = true;
ToolTip.AddToolTipOpeningHandler(tipButton, cancelTipOpening);
ToolTip.SetIsOpen(tipButton, true);
Dispatcher.UIThread.RunJobs();
Assert(!ToolTip.GetIsOpen(tipButton) && tipContent?.IsAttachedToVisualTree() == false && tipStatus.IsVisible &&
    tipResult.Text == "Preview not opened", "Cancel rejects opening without hiding essential information or executing the button");
ToolTip.RemoveToolTipOpeningHandler(tipButton, cancelTipOpening);
EventHandler<CancelRoutedEventArgs> handleTipOpening = (_, args) => args.Handled = true;
ToolTip.AddToolTipOpeningHandler(tipButton, handleTipOpening);
ToolTip.SetIsOpen(tipButton, true);
Dispatcher.UIThread.RunJobs();
Assert(ToolTip.GetIsOpen(tipButton) && tipContent?.IsAttachedToVisualTree() == true &&
    tipResult.Text == "Preview not opened", "Handled alone does not set Cancel or execute the button");
ToolTip.RemoveToolTipOpeningHandler(tipButton, handleTipOpening);
ToolTip.SetIsOpen(tipButton, false);
Dispatcher.UIThread.RunJobs();
Assert(!ToolTip.GetIsOpen(tipButton) && tipContent?.IsAttachedToVisualTree() == false,
    "The accepted tooltip can close independently");
Click(tipWindow, tipButton);
Assert(tipResult.Text == "Temporary text preview opened", "The button still works with the tooltip closed");
tipWindow.Close();
Console.WriteLine("OK: ToolTip supplemental hint, explicit open/close, Cancel versus Handled and independent action");

// Headless layout checks a common synthetic source and the actual controls from the view.
var imageView = new ImageFitView();
var imageWindow = Show(imageView);
var fitImage = imageView.FindControl<Image>("FitImage")!;
var fillImage = imageView.FindControl<Image>("FillImage")!;
var sampleImage = fitImage.Source;
Assert(sampleImage is DrawingImage && sampleImage.Size == new Size(160, 80) &&
    ReferenceEquals(sampleImage, fillImage.Source), "Image modes use the same local non-square drawing");
Assert(fitImage.Stretch == Stretch.Uniform && fillImage.Stretch == Stretch.UniformToFill,
    "The view selects different stretch modes");
var viewport = new Size(120, 120);
fitImage.InvalidateMeasure();
fillImage.InvalidateMeasure();
fitImage.Measure(viewport);
fillImage.Measure(viewport);
Assert(fitImage.DesiredSize == new Size(120, 60), "Uniform fits the full image into the square");
Assert(fillImage.DesiredSize == viewport, "UniformToFill requests the full square footprint");
fitImage.Source = null;
fitImage.Measure(viewport);
Assert(fitImage.DesiredSize == default, "An empty Source measures to zero without explicit size");
imageWindow.Close();
Console.WriteLine("OK: Image local source, fit/fill sizing and empty source");

// Record the actual IImage.Draw arguments of Image.Render, not reconstructed geometry.
foreach (var (mode, direction, desired, bounds, sourceRect, destinationRect) in new[]
{
    (Stretch.Uniform, StretchDirection.Both, new Size(120, 60), new Size(120, 60), new Rect(0, 0, 160, 80), new Rect(0, 0, 120, 60)),
    (Stretch.UniformToFill, StretchDirection.Both, new Size(120, 120), new Size(120, 120), new Rect(40, 0, 80, 80), new Rect(0, 0, 120, 120)),
    (Stretch.Fill, StretchDirection.Both, new Size(120, 120), new Size(120, 120), new Rect(0, 0, 160, 80), new Rect(0, 0, 120, 120)),
    (Stretch.None, StretchDirection.Both, new Size(120, 80), new Size(120, 80), new Rect(20, 0, 120, 80), new Rect(0, 0, 120, 80)),
    (Stretch.Uniform, StretchDirection.UpOnly, new Size(120, 80), new Size(120, 60), new Rect(20, 10, 120, 60), new Rect(0, 0, 120, 60)),
    (Stretch.UniformToFill, StretchDirection.DownOnly, new Size(120, 80), new Size(120, 120), new Rect(20, 0, 120, 80), new Rect(0, 20, 120, 80)),
})
{
    var source = new ImageRectangleProbe();
    var image = new Image { Source = source, Stretch = mode, StretchDirection = direction };
    image.Measure(viewport);
    image.Arrange(new Rect(viewport));
    using (var context = new DrawingGroup().Open()) image.Render(context);
    Assert(image.DesiredSize == desired && image.Bounds.Size == bounds && source.Calls == 1 &&
        source.SourceRect == sourceRect && source.DestinationRect == destinationRect,
        $"Actual measure, arrange, source and destination rectangles for {mode}/{direction}");
    image.Source = null;
    using (var context = new DrawingGroup().Open()) image.Render(context);
    Assert(source.Calls == 1, "A removed source is not drawn");
}
var zeroImageSource = new ImageRectangleProbe();
var zeroImage = new Image { Source = zeroImageSource };
zeroImage.Measure(default);
zeroImage.Arrange(default);
using (var context = new DrawingGroup().Open()) zeroImage.Render(context);
Assert(zeroImage.Bounds.Size == default && zeroImageSource.Calls == 0, "Zero bounds skip the draw call");
Console.WriteLine("OK: Image six actual Measure/Arrange/Render rectangles, removed source and zero bounds");


var popupView = new PreviewPopupView();
var popupWindow = Show(popupView);
var popupAnchor = popupView.FindControl<Button>("PreviewPopupAnchor")!;
var optionsPopup = popupView.FindControl<Popup>("PreviewOptionsPopup")!;
var popupContent = (Border)optionsPopup.Child!;
Assert(!optionsPopup.IsOpen && ReferenceEquals(optionsPopup.PlacementTarget, popupAnchor) &&
       optionsPopup.IsLightDismissEnabled, "Popup starts closed with the intended anchor and light-dismiss flag");
Click(popupWindow, popupAnchor);
Dispatcher.UIThread.RunJobs();
Assert(optionsPopup.IsOpen && popupContent.IsAttachedToVisualTree(), "Opening attaches the options to an overlay");
((Button)popupContent.Child!).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
Dispatcher.UIThread.RunJobs();
Assert(!optionsPopup.IsOpen && !popupContent.IsAttachedToVisualTree(), "Explicit close detaches the options");
popupWindow.Close();
Console.WriteLine("OK: Popup explicit anchor, opening and closing");

var flyoutView = new PreviewFlyoutView();
var flyoutWindow = Show(flyoutView);
var flyoutButton = flyoutView.FindControl<Button>("ShowPreviewButton")!;
var attachedPreview = (Flyout)flyoutButton.Flyout!;
Assert(!attachedPreview.IsOpen &&
       attachedPreview.Content is TextBlock { Text: "Preview only. Nothing is saved." },
       "Button Flyout starts closed and contains the preview text");
Click(flyoutWindow, flyoutButton);
Dispatcher.UIThread.RunJobs();
Assert(attachedPreview.IsOpen && ReferenceEquals(attachedPreview.Target, flyoutButton),
       "Clicking the button opens the Flyout at that button");
attachedPreview.Hide();
Dispatcher.UIThread.RunJobs();
Assert(!attachedPreview.IsOpen, "Hide closes the opened Flyout");
flyoutWindow.Close();
Console.WriteLine("OK: Button Flyout content, click target and explicit Hide");

var menuFlyoutView = new PreviewMenuFlyoutView();
var menuFlyoutWindow = Show(menuFlyoutView);
var actionsButton = menuFlyoutView.FindControl<Button>("ActionsButton")!;
var menuFlyout = (MenuFlyout)actionsButton.Flyout!;
var currentPreview = menuFlyoutView.FindControl<TextBlock>("CurrentPreview")!;
Assert(!menuFlyout.IsOpen && menuFlyout.Items.Count == 2 &&
       currentPreview.Text == "No preview selected", "MenuFlyout starts closed and has two named choices");
Click(menuFlyoutWindow, actionsButton);
Dispatcher.UIThread.RunJobs();
Assert(menuFlyout.IsOpen && ReferenceEquals(menuFlyout.Target, actionsButton) &&
       currentPreview.Text == "No preview selected", "Opening MenuFlyout does not run an action");
((MenuItem)menuFlyout.Items[1]!).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
Dispatcher.UIThread.RunJobs();
Assert(currentPreview.Text == "Detailed preview", "Only the selected MenuItem dispatches its preview");
menuFlyout.Hide();
Dispatcher.UIThread.RunJobs();
menuFlyoutWindow.Close();
Console.WriteLine("OK: MenuFlyout opens without executing a choice, then routes the selected MenuItem");


var pathIconPreview = new PathIconPreviewView();
window = Show(pathIconPreview);
var bluePathIcon = pathIconPreview.FindControl<PathIcon>("BlueIcon")!;
var orangePathIcon = pathIconPreview.FindControl<PathIcon>("OrangeIcon")!;
var caption = pathIconPreview.FindControl<TextBlock>("BlueCaption")!;
var blueShape = bluePathIcon.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
var orangeShape = orangePathIcon.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
Assert(bluePathIcon.Data is StreamGeometry triangle && triangle.Bounds.Width == 12 && triangle.Bounds.Height == 10 &&
       ReferenceEquals(bluePathIcon.Data, orangePathIcon.Data), "Both icons resolve the same triangle resource");
Assert(ReferenceEquals(blueShape.Data, bluePathIcon.Data) && ReferenceEquals(orangeShape.Data, orangePathIcon.Data),
       "Fluent template passes each icon geometry into its Path");
Assert(blueShape.Fill is ISolidColorBrush blueFill && blueFill.Color == Colors.SteelBlue &&
       orangeShape.Fill is ISolidColorBrush orangeFill && orangeFill.Color == Colors.DarkOrange,
       "Fluent template fills the same shape with each icon foreground");
Assert(caption.Text == "Preview A" && caption.IsEffectivelyVisible && caption.Bounds.Width > 0,
       "Preview A has a visible label separate from the icon");
window.Close();
Console.WriteLine("OK: PathIcon shared geometry, Fluent fills and visible label");


Console.WriteLine("OK: UniformGrid equal cells, offsets and hidden child");
Console.WriteLine("OK: DockPanel docking order and last-child fill");
Console.WriteLine("OK: Border child bounds, ToggleButton pointer states, TextBox keyboard input and read-only state, Label access key and pointer focus, ItemsControl collection and per-item template, ContentControl data template and direct control, Viewbox scale, TabStrip selection and separate content, SplitView layout and TwoWay pane state, SelectableTextBlock select, copy-request and clear, RepeatButton press, release and bounded action, Calendar two-click date range and blackout date, GridSplitter pointer, keyboard, fixed divider width and minimum, MenuItem pointer, real shortcut, display-only and disabled command, ScrollViewer overflow and bounds, SplitButton independent actions, Button command, live TwoWay and OneWay binding, styled/direct values and rendered template, replaced and absent template parts, auto/star layout widths, child column, UI-thread dispatch, work queue filter, threshold draft/apply, ComboBox selection, ToggleSwitch state, display name validation/apply, Slider keyboard/model updates, ProgressBar mode and status, CheckBox binary/three-state binding, RadioButton group scope and selection binding, Expander pointer/keyboard binding and visibility, DatePicker optional selection and reset, TimePicker confirmation, dismissal and reset, MaskedTextBox required/optional positions and separate validation, TabControl header/content selection, TreeView expansion and object selection, AutoCompleteBox prefix and object selection, and async preview cancellation/publication");

static void FinishOnUi(Task request)
{
    if (!request.IsCompleted)
    {
        using var watchdog = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        _ = request.ContinueWith(_ => Dispatcher.UIThread.Post(watchdog.Cancel),
            CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        Dispatcher.UIThread.MainLoop(watchdog.Token);
        Assert(request.IsCompleted, "UI dispatcher failed to finish a controlled request");
    }
    request.GetAwaiter().GetResult();
    Dispatcher.UIThread.RunJobs();
}

static Window Show(Control content, double width = 480)
{
    var window = new Window { Width = width, Height = 220, Content = content };
    window.Show();
    window.UpdateLayout();
    Dispatcher.UIThread.RunJobs();
    return window;
}

static (double LabelColumn, double Editor, bool Stacked) ReadLayout(double width)
{
    var view = new LayoutView();
    var window = Show(view, width);
    var grid = view.FindControl<Grid>("FormGrid")!;
    var editor = view.FindControl<TextBox>("NameField")!;
    var notes = view.FindControl<StackPanel>("NotesPanel")!;
    Assert(Grid.GetColumn(new TextBlock()) == 0 && Grid.GetColumn(editor) == 1 && Grid.GetColumn(notes) == 1,
        "Grid.Column is stored on the child and defaults to zero");
    var result = (
        grid.ColumnDefinitions[0].ActualWidth,
        editor.Bounds.Width,
        notes.Bounds.X == editor.Bounds.X
            && notes.Children[1].Bounds.Top > notes.Children[0].Bounds.Bottom);
    window.Close();
    return result;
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

sealed class DisabledPreviewCommand : System.Windows.Input.ICommand
{
    public bool CanExecute(object? parameter) => false;
    public void Execute(object? parameter) => throw new InvalidOperationException("Disabled command must not run");
    public event EventHandler? CanExecuteChanged { add { } remove { } }
}

sealed class ImageRectangleProbe : IImage
{
    public Size Size => new(160, 80);
    public Rect SourceRect { get; private set; }
    public Rect DestinationRect { get; private set; }
    public int Calls { get; private set; }
    public void Draw(DrawingContext context, Rect sourceRect, Rect destRect)
    {
        Calls++;
        SourceRect = sourceRect;
        DestinationRect = destRect;
    }
}

sealed class AvailabilityProbeCommand : System.Windows.Input.ICommand
{
    private bool allowed = true;
    public int Calls { get; private set; }
    public bool CanExecute(object? parameter) => allowed;
    public void Execute(object? parameter) => Calls++;
    public event EventHandler? CanExecuteChanged;
    public void SetAllowed(bool value)
    {
        allowed = value;
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}

sealed class ValidationScopeProbe : System.ComponentModel.INotifyDataErrorInfo
{
    public string Value { get; set; } = "Draft";
    public string? ObjectError { get; set; }
    public string? FieldError { get; set; }
    public bool IgnoreHasErrors { get; set; }
    public bool HasErrors => !IgnoreHasErrors && (ObjectError is not null || FieldError is not null);
    public System.Collections.IEnumerable GetErrors(string? propertyName) =>
        (string.IsNullOrEmpty(propertyName) ? ObjectError : propertyName == nameof(Value) ? FieldError : null)
        is { } error ? new[] { error } : Array.Empty<string>();
    public event EventHandler<System.ComponentModel.DataErrorsChangedEventArgs>? ErrorsChanged;
    public void Raise(string? propertyName) => ErrorsChanged?.Invoke(this, new(propertyName));
}
