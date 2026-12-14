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
Click("DropExport");
Require(model.Selected is null && list.SelectedItem is null && detail.Text == "No item selected.",
    "Missing ID clears selection and detail");
view.Close();
Console.WriteLine("OK: stable selection follows the new object and clears when the ID disappears");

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
