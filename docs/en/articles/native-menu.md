# NativeMenu: one menu for the system and the window

`NativeMenu.Menu` attaches a menu to a window. `NativeMenuBar` presents the same entries inside the window when Avalonia does not report a native export for that window. A regular `Menu` is a separate Avalonia menu in the window. For a right-click menu, see [ContextMenu](https://maikho.github.io/Maiks-UI-Casebook/en/controls/context-menu/).

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics -- --native-menu`. Choose **File → Preview** and look at the text below the menu: `No preview` becomes `Preview: local-preview`. The command only changes the text in the window. Where **File** appears depends on whether the window menu is exported.

## Files in reading order <!-- casebook:example -->

**View model:** The command takes a string parameter, updates the status, and notifies the binding. This preview needs no separate model.

{{code path="NativePreviewViewModel.cs"}}

**Window code:** The constructor supplies the view model as the `DataContext` and connects its command directly to the menu item. `NativeMenu.SetMenu(this, windowMenu)` is the C# counterpart of the `NativeMenu.Menu` attached property. There is one menu definition, not separate system and window copies.

{{code path="NativePreviewWindow.axaml.cs"}}

**XAML:** `NativeMenuBar` provides the place for the window fallback. The text block reads the status from the same view model. `x:DataType` checks the binding; the constructor supplies the actual object.

{{code path="NativePreviewWindow.axaml"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

For a regular Avalonia menu with a keyboard shortcut, see [MenuItem](https://maikho.github.io/Maiks-UI-Casebook/en/controls/menu-item/). [Control inventory](https://maikho.github.io/Maiks-UI-Casebook/en/inventory/).

The headless probe checks the window fallback without native export. It clicks the rendered menu item, checks the command and its parameter, and reads the updated text in the window. Native export, keyboard interaction, and screen readers are untested. No new shipped dependencies.

## Sources <!-- casebook:sources -->

Avalonia's docs differ on Linux support: the [menu guide](https://docs.avaloniaui.net/docs/how-to/menu-how-to#nativemenu-macos) points to macOS, while the [NativeMenu reference](https://docs.avaloniaui.net/controls/menus/nativemenu) also mentions some Linux environments. The 12.2.1 source shows that `NativeMenuBar` checks the window's export status, not the OS name. The FreeDesktop exporter's existence does not prove that a particular desktop configuration uses it.

[Avalonia 12.2.1: NativeMenuBar](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NativeMenuBar.cs) · [Presenter with command and parameter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/NativeMenuBarPresenter.cs) · [FreeDesktop exporter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.FreeDesktop/DBusMenuExporter.cs) · [Avalonia native exporter](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Native/AvaloniaNativeMenuExporter.cs)
