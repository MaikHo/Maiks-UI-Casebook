using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace ControlBasics;

public sealed class AsyncPreviewViewModel(Func<string, CancellationToken, Task<string>> load)
    : INotifyPropertyChanged
{
    private CancellationTokenSource? active;
    public string Status { get; private set; } = "Choose a preview";
    public string Preview { get; private set; } = "";
    public event PropertyChangedEventHandler? PropertyChanged;

    public async Task StartAsync(string option)
    {
        Dispatcher.UIThread.VerifyAccess();
        var previous = active;
        using var request = new CancellationTokenSource();
        active = request;
        previous?.Cancel();
        Show("Loading " + option, "");

        string status;
        string preview;
        try
        {
            preview = await load(option, request.Token).ConfigureAwait(false);
            status = "Ready";
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            status = "Canceled";
            preview = "";
        }
        catch (Exception)
        {
            status = "Preview failed";
            preview = "";
        }

        await Dispatcher.UIThread.InvokeAsync(() =>
        {
            // Cancellation is a request. Identity decides who may publish.
            if (!ReferenceEquals(active, request))
                return;
            active = null;
            Show(status, preview);
        });
    }

    public void Cancel()
    {
        Dispatcher.UIThread.VerifyAccess();
        if (active is not { } request)
            return;
        active = null;
        request.Cancel();
        Show("Canceled", "");
    }

    private void Show(string status, string preview)
    {
        Status = status;
        Preview = preview;
        PropertyChanged?.Invoke(this, new(nameof(Status)));
        PropertyChanged?.Invoke(this, new(nameof(Preview)));
    }
}
