using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using ListBoxSelection;

AppBuilder.Configure<SampleApp>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var view = new MainWindow();
view.Show();
var vm = (MainWindowViewModel)view.DataContext!;
var content = (StackPanel)view.Content!;
var list = (ListBox)content.Children[0];
var result = (TextBlock)content.Children[1];
if (list.ItemCount != 3 || result.Text != "No selection" || vm.SelectedOption != null)
    throw new Exception($"Initial state: {list.ItemCount}; {result.Text}; {vm.SelectedOption}");
list.SelectedIndex = 1;
if (vm.SelectedOption?.Label != "Medium" || result.Text != "Medium")
    throw new Exception($"ListBox -> VM -> TextBlock: {vm.SelectedOption}; {result.Text}");
vm.SelectedOption = vm.Options[2];
if (list.SelectedIndex != 2 || result.Text != "Large")
    throw new Exception($"VM -> ListBox and TextBlock: {list.SelectedIndex}; {result.Text}");
list.SelectedIndex = -1;
if (vm.SelectedOption != null || result.Text != "No selection")
    throw new Exception($"Clear selection: {vm.SelectedOption}; {result.Text}");
view.Close();
Console.WriteLine("INITIAL=3/NONE; LISTBOX->VM->TEXT=Medium; VM->LISTBOX->TEXT=Large; CLEAR=NONE");
