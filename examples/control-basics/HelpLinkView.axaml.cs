using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace ControlBasics;

public sealed partial class HelpLinkView : UserControl
{
    private readonly TextBox _address;
    private readonly HyperlinkButton _link;
    private readonly TextBlock _result;
    private readonly Func<Uri, Task<bool>> _launch;

    // casebook:begin help-link-constructor
    public HelpLinkView() : this(null) { }

    public HelpLinkView(Func<Uri, Task<bool>>? launch)
    {
        AvaloniaXamlLoader.Load(this);
        _address = this.FindControl<TextBox>("HelpAddress")!;
        _link = this.FindControl<HyperlinkButton>("HelpLink")!;
        _result = this.FindControl<TextBlock>("HelpResult")!;
        // A test supplies a recorder instead of starting another application.
        _launch = launch ?? LaunchWithTopLevelAsync;
        _link.Click += OnOpenHelp;
        _address.TextChanged += (_, _) => _link.IsVisited = false;
    }

    private Task<bool> LaunchWithTopLevelAsync(Uri target) =>
        TopLevel.GetTopLevel(this)?.Launcher.LaunchUriAsync(target) ?? Task.FromResult(false);
    // casebook:end help-link-constructor

    // casebook:begin help-link-policy
    private static bool IsAllowedHelpUri(Uri target) =>
        target.IsAbsoluteUri &&
        target.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) &&
        target.IdnHost.Equals("docs.avaloniaui.net", StringComparison.OrdinalIgnoreCase) &&
        target.IsDefaultPort && string.IsNullOrEmpty(target.UserInfo);
    // casebook:end help-link-policy

    // casebook:begin help-link-action
    private async void OnOpenHelp(object? sender, RoutedEventArgs args)
    {
        // NavigateUri remains unset: the application alone decides whether to launch.
        if (!_link.IsEnabled)
            return;
        _link.IsVisited = false;
        var submitted = _address.Text;
        if (!Uri.TryCreate(submitted, UriKind.Absolute, out var target) || !IsAllowedHelpUri(target))
        {
            _result.Text = "Address not allowed";
            return;
        }

        _address.IsEnabled = _link.IsEnabled = false;
        _result.Text = "Launch requested";
        try
        {
            var accepted = await _launch(target);
            if (_address.Text != submitted)
            {
                _result.Text = "Address changed";
                return;
            }
            _link.IsVisited = accepted;
            _result.Text = accepted ? "Launcher accepted request" : "Launch refused or failed";
        }
        catch (Exception)
        {
            // Keep the example's UI usable if a platform adapter throws.
            _result.Text = "Launch refused or failed";
        }
        finally
        {
            _address.IsEnabled = _link.IsEnabled = true;
        }
    }
    // casebook:end help-link-action
}
