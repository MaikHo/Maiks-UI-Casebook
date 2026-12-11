using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class AsyncPreviewView : UserControl
{
    private readonly AsyncPreviewViewModel model;

    public AsyncPreviewView() : this(DemoPreviewAsync) { }

    public AsyncPreviewView(Func<string, CancellationToken, Task<string>> load)
    {
        AvaloniaXamlLoader.Load(this);
        model = new AsyncPreviewViewModel(load);
        DataContext = model;
    }

    public Task LastRequest { get; private set; } = Task.CompletedTask;

    private void StartA(object? sender, RoutedEventArgs e) => LastRequest = model.StartAsync("A");
    private void StartB(object? sender, RoutedEventArgs e) => LastRequest = model.StartAsync("B");
    private void CancelPreview(object? sender, RoutedEventArgs e) => model.Cancel();

    private static async Task<string> DemoPreviewAsync(string option, CancellationToken token)
    {
        // Simulates waiting on an operation; tests supply a controlled delegate instead.
        await Task.Delay(TimeSpan.FromSeconds(1), token);
        return "Preview " + option;
    }
}
