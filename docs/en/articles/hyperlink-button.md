# HyperlinkButton: automatic navigation or an application decision?

A HyperlinkButton looks like a link, but it is a button. Its appearance, click, permitted destination and actual opening of another application are separate concerns.

## Type and API <!-- casebook:type-and-api -->

`Avalonia.Controls.HyperlinkButton` derives from `Button`. `NavigateUri` is a styled property of type `Uri?` (default null). `IsVisited` is a Boolean styled property (default false). Changes to IsVisited set the `:visited` pseudo-class, a styling state rather than a browser history.

When NavigateUri is set, both the 12.2.1 and 12.2.2 implementations first call `base.OnClick()`, then capture the current URI and queue the launcher call on the UI dispatcher. Only a true launcher result sets IsVisited to true using SetCurrentValue. A false result does not automatically clear an earlier true value, nor does changing NavigateUri automatically clear it. The control does not determine whether a page was loaded or read.

## The Click handler is not a navigation veto <!-- casebook:click-vs-launch -->

For a normal Button, handling the Click event suppresses the associated command (see [Button](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/#event-order)). However, HyperlinkButton performs its own URI logic after the base method. Consequently, `e.Handled = true` alone is not a reliable veto of automatic launching. Click and Command in addition to a configured NavigateUri can also produce multiple actions.

Leave NavigateUri **unset** when the application must validate a destination, ask the user first or navigate within its own UI. Use a Click handler for view-specific navigation or a command for a domain action. Set IsVisited deliberately in that path, according to your intended meaning.

## What 12.2.2 changes in the launcher <!-- casebook:launcher-validation -->

In 12.2.1 the desktop BCL launcher implements ILauncher directly: null throws, a relative URI returns false and an absolute URI is passed to the platform. In 12.2.2 the new shared DefaultLauncher first checks input. The original BCL, Android, Browser and iOS implementations now inherit this base class. The no-op backend still returns false.

| Input | Shared DefaultLauncher in 12.2.2 |
| --- | --- |
| null / relative URI | ArgumentNullException / false, no delegation. |
| javascript, vbscript or data scheme | false, regardless of letter case. |
| Other absolute URI, e.g. HTTPS or an application-specific scheme | Passed to LaunchUriCoreAsync; no application-specific authorization. |
| File URI referring to an existing, accessible file or directory | Passed as IStorageFile or IStorageFolder to LaunchFileCoreAsync. |
| File URI referring to a missing or inaccessible path | Continues down the URI path; no general existence veto. |
| Explicit LaunchFileAsync with IStorageItem | Passed to LaunchFileCoreAsync after a null check; no general file policy. |

DefaultLauncher is marked PrivateApi. Our direct attempt to derive from it against the 12.2.2 reference assembly was rejected by the compiler. Do not use it as an extension point for product code. Use the public ILauncher interface through TopLevel and define the permitted operation **before** delegation. The upstream tests record delegated calls; they do not launch a real application.

The built-in block list is not an HTTPS allowlist or a sandbox: other schemes and file URIs can be handed to the operating system, including files referring to programs. A true desktop BCL result only establishes that the launch attempt was not detected as a failure; the process-based launcher does not evaluate every later target-program error.

## Expected result <!-- casebook:expected-result -->

Open the **HyperlinkButton** tab in the Control Basics project. No address opens at startup. Enter a relative address or another domain and click the link: “Address not allowed.” The example policy allows only HTTPS to the exact host docs.avaloniaui.net, the default port and no URI user information. Clicking deliberately with the preset address can open the system browser. “Launcher accepted request” does not mean the page loaded. Editing the text clears the previous visited state.

## Example: XAML, view and explicit launcher call <!-- casebook:example -->

The data comes directly from the TextBox text. The view needs no artificial model or view model. The startup window in Program.cs creates HelpLinkView as a tab. XAML names the controls; NavigateUri is deliberately null.

{{code path="HelpLinkView.axaml"}}

The constructor loads XAML, attaches the Click handler and optionally receives a replacement launch call. The normal tab uses the TopLevel launcher. The test supplies a recorder here.

{{code path="HelpLinkView.axaml.cs" region="help-link-constructor"}}

The rule is an application-specific allowlist, not the framework block list. The normalized host is compared exactly; a different domain with a similar prefix is not accepted. A different port or URI credentials are rejected too.

{{code path="HelpLinkView.axaml.cs" region="help-link-policy"}}

Only an explicitly allowed click calls the operation. While awaiting completion, the input and link are disabled against ordinary repeated interaction; on completion, the handler checks the captured text again. The code handles refusal and errors without treating the link as visited.

{{code path="HelpLinkView.axaml.cs" region="help-link-action"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Troubleshooting and limits <!-- casebook:diagnosis -->

| Observation | Check first |
| --- | --- |
| A custom Click handler runs, yet the URI opens. | Is NavigateUri still set? Use exactly one navigation path. |
| The link is visited, but no browser is visible. | Inspect your IsVisited definition and the platform launch result separately. |
| A link extracted from a document should be permitted. | Check the scheme, destination and user's deliberate decision before navigating; do not bind unvalidated document text to automatic navigation. |
| The allowed URL redirects later. | The example only checks the initial URI, not redirects, DNS, content or actions of the destination application. |

## Verification <!-- casebook:verification -->

The example remains on Avalonia 12.2.1 and .NET 10. The headless test clicks a real HyperlinkButton and checks eight rejected addresses, two controlled allowed calls (false/true), the visited pseudo-class, reset when the address changes and no automatic launch. The recorder opens neither browsers nor files. The 12.2.2 version observation is from pinned upstream source and upstream tests; our direct compile attempt using PrivateApi DefaultLauncher was rejected by the reference-assembly boundary as expected. No 12.2.2 runtime, network or native browser/file-launch test.

[Own headless evidence and test limits](https://github.com/MaikHo/Maiks-UI-Casebook/issues/360#issuecomment-8184147416).

## Sources <!-- casebook:sources -->

- [HyperlinkButton 12.2.1: type, properties, click and visited state](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/HyperlinkButton.cs#L12-L94)
- [HyperlinkButton 12.2.2: unchanged call structure and URI warning](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/HyperlinkButton.cs#L49-L96)
- [Button OnClick and handled event](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Button.cs#L352-L379)
- [Desktop BCL launcher 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Platform/Storage/FileIO/BclLauncher.cs)
- [DefaultLauncher 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/DefaultLauncher.cs)
- [BCL launcher 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/FileIO/BclLauncher.cs)
- [ILauncher 12.2.2: public interface and security boundaries](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/ILauncher.cs#L12-L40)
- [TopLevel.Launcher](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TopLevel.cs#L587)
- [Android](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Android/Avalonia.Android/Platform/AndroidLauncher.cs), [Browser](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Browser/Avalonia.Browser/Storage/BrowserLauncher.cs), [iOS](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/iOS/Avalonia.iOS/IOSLauncher.cs)
- [Upstream DefaultLauncher tests (#23194)](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Platform/DefaultLauncherTests.cs)
