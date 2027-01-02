#nullable enable
using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using ListBoxSelection;

AppBuilder.Configure<SampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var view = new MainWindow();
view.Show();
view.UpdateLayout();
Dispatcher.UIThread.RunJobs();
var vm = (MainWindowViewModel)view.DataContext!;
var content = (StackPanel)view.Content!;
var list = (ListBox)content.Children[0];
var result = (TextBlock)content.Children[1];
if (list.ItemCount != 3 || result.Text != "No selection" || vm.SelectedOption != null)
    throw new Exception($"Initial state: {list.ItemCount}; {result.Text}; {vm.SelectedOption}");
var medium = (ListBoxItem?)list.ContainerFromIndex(1) ?? throw new Exception("Medium container not realized");
var large = (ListBoxItem?)list.ContainerFromIndex(2) ?? throw new Exception("Large container not realized");
list.SelectedIndex = 1;
RequireSelection(medium, true);
RequireSelection(large, false);
if (vm.SelectedOption?.Label != "Medium" || result.Text != "Medium")
    throw new Exception($"ListBox -> VM -> TextBlock: {vm.SelectedOption}; {result.Text}");
vm.SelectedOption = vm.Options[2];
RequireSelection(medium, false);
RequireSelection(large, true);
if (list.SelectedIndex != 2 || result.Text != "Large")
    throw new Exception($"VM -> ListBox and TextBlock: {list.SelectedIndex}; {result.Text}");
list.SelectedIndex = -1;
RequireSelection(large, false);
if (vm.SelectedOption != null || result.Text != "No selection")
    throw new Exception($"Clear selection: {vm.SelectedOption}; {result.Text}");
// SelectionMode, selection model and bound primary item are not interchangeable.
var all = Enumerable.Range(0, 3).Select(i => (ListBoxItem)list.ContainerFromIndex(i)!).ToArray();
var events = 0;
list.SelectionChanged += (_, _) => events++;
void State(string step, SelectionMode mode, bool single, int[] expected, int expectedEvents) {
    if (list.SelectionMode != mode || list.Selection.SingleSelect != single ||
        !list.Selection.SelectedIndexes.SequenceEqual(expected) || list.SelectedIndex != 2 ||
        !ReferenceEquals(vm.SelectedOption, vm.Options[2]) || result.Text != "Large" ||
        list.SelectedItems?.Count != expected.Length || events != expectedEvents)
        throw new Exception($"{step}: inconsistent selection/model/label/events");
    for (var index = 0; index < all.Length; index++) RequireSelection(all[index], expected.Contains(index));
    var indexes = string.Join(",", list.Selection.SelectedIndexes);
    Console.WriteLine($"{step}: mode={list.SelectionMode}; single={list.Selection.SingleSelect}; indices={indexes}; primary={list.SelectedIndex}; label={result.Text}; events={events}; containers={string.Join(",",all.Select(x=>x.IsSelected))}");
}
list.SelectionMode = SelectionMode.Multiple;
list.Selection.Select(2); State("select large", SelectionMode.Multiple, false, new[] { 2 }, 1);
list.Selection.Select(0); State("add small", SelectionMode.Multiple, false, new[] { 0,2 }, 2);
list.SelectionMode = SelectionMode.Single; State("mode single", SelectionMode.Single, true, new[] { 2 }, 3);
list.Selection.SingleSelect = false; State("model multiple", SelectionMode.Single, false, new[] { 2 }, 3);
list.Selection.SelectRange(0, 1); State("range under single mode", SelectionMode.Single, false, new[] { 0,1,2 }, 4);
list.SelectionMode = SelectionMode.Single; State("same single mode", SelectionMode.Single, false, new[] { 0,1,2 }, 4);
list.SelectionMode = SelectionMode.Multiple; State("mode multiple", SelectionMode.Multiple, false, new[] { 0,1,2 }, 4);
list.SelectionMode = SelectionMode.Single; State("mode single again", SelectionMode.Single, true, new[] { 2 }, 5);
try { list.Selection.SelectRange(0, 1); throw new Exception("range accepted"); }
catch (InvalidOperationException) { State("range rejected", SelectionMode.Single, true, new[] { 2 }, 5); }
view.Close();
Console.WriteLine("INITIAL=3/NONE; LISTBOX->VM->TEXT=Medium; VM->LISTBOX->TEXT=Large; CLEAR=NONE");


static void RequireSelection(ListBoxItem item, bool selected)
{
    if (item.IsSelected != selected || item.Classes.Contains(":selected") != selected)
        throw new Exception($"Container selection and :selected should be {selected}");
}
