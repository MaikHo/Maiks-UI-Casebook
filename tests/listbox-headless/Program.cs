using System;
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
view.Close();
Console.WriteLine("INITIAL=3/NONE; LISTBOX->VM->TEXT=Medium; VM->LISTBOX->TEXT=Large; CLEAR=NONE");


static void RequireSelection(ListBoxItem item, bool selected)
{
    if (item.IsSelected != selected || item.Classes.Contains(":selected") != selected)
        throw new Exception($"Container selection and :selected should be {selected}");
}
