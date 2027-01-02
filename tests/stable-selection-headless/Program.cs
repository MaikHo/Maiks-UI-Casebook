using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using StableSelection;

AppBuilder.Configure<SelectionSampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var view = new MainWindow();
view.Show();
view.UpdateLayout();
Dispatcher.UIThread.RunJobs();
var model = (SelectionViewModel)view.DataContext!;
var list = view.FindControl<ListBox>("ResultList")!;
var detail = view.FindControl<TextBlock>("DetailText")!;
list.SelectedIndex = 1;
Dispatcher.UIThread.RunJobs();
var original = model.Selected!;
Require(original.Id == "export" && detail.Text == "Original export", "Selection reaches the ViewModel");
Click("KeepExport");
Require(model.Selected?.Id == "export"
    && ReferenceEquals(model.Items[0], model.Selected)
    && ReferenceEquals(list.SelectedItem, model.Selected)
    && !ReferenceEquals(original, model.Selected)
    && list.SelectedIndex == 0
    && detail.Text == "Updated export", "Stable ID preserves the new export object");
var prior = model.Selected!;
Click("KeepExport");
Require(Equals(prior, model.Selected)
    && !ReferenceEquals(prior, model.Selected)
    && ReferenceEquals(model.Items[0], model.Selected)
    && ReferenceEquals(list.SelectedItem, model.Selected)
    && detail.Text == "Updated export", "Equal record values still refer to the current object");
Click("DropExport");
Require(model.Selected is null && list.SelectedItem is null && detail.Text == "No item selected.",
    "Missing ID clears selection and detail");
Click("KeepExport");
Require(model.Selected is null && list.SelectedItem is null && detail.Text == "No item selected.",
    "Returning ID does not silently resurrect cleared selection");
var detached = new SelectionViewModel();
detached.Selected = detached.Items[1];
var observedReloads = 0;
detached.PropertyChanged += (_, e) =>
{
    if (e.PropertyName != nameof(SelectionViewModel.Items)) return;
    observedReloads++;
    var expected = observedReloads <= 2 ? detached.Items[0] : null;
    Require(ReferenceEquals(expected, detached.Selected) &&
        detached.Detail == (expected?.Detail ?? "No item selected."),
        "An Items subscriber must observe the expected current selection and detail");
    Console.WriteLine($"Items notification {observedReloads}: selected={detached.Selected?.Id ?? "none"}; detail={detached.Detail}");
};
detached.Reload(true);
var detachedPrior = detached.Selected!;
detached.Reload(true);
Require(Equals(detachedPrior, detached.Selected)
    && !ReferenceEquals(detachedPrior, detached.Selected)
    && ReferenceEquals(detached.Items[0], detached.Selected),
    "ViewModel alone requires the current instance even when record values are equal");
detached.Reload(false);
Require(detached.Selected is null && detached.Detail == "No item selected." && observedReloads == 3,
    "Removal publishes a coherent empty selection");
view.Close();
Console.WriteLine("OK: stable selection, equal records, cleared and returning IDs, detached ViewModel");

void Click(string name)
{
    var button = view.FindControl<Button>(name)!;
    view.UpdateLayout();
    var position = button.TranslatePoint(new Point(button.Bounds.Width / 2, button.Bounds.Height / 2), view)
        ?? throw new Exception("Reload button is not attached");
    view.MouseDown(position, MouseButton.Left);
    view.MouseUp(position, MouseButton.Left);
    Dispatcher.UIThread.RunJobs();
}

static void Require(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}
