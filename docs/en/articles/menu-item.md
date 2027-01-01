# MenuItem: Connect a menu action and a shortcut

A `MenuItem` can open a submenu or run an action. Here **File** only opens the submenu. **Preview** increments a counter without writing any files.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **MenuItem** tab. Click **File → Preview**. The status shows **Preview opened: 1**. Move keyboard focus to **Allow preview** without toggling it and press **Ctrl+P** with the menu closed. The status now shows **Preview opened: 2**. Clear the checkbox: the menu entry is disabled and the shortcut no longer changes the counter.

## How the files fit together <!-- casebook:example -->

`MenuPreviewViewModel.cs` holds the counter and the permission flag. Its `ICommand` checks the flag in `CanExecute`. When the checkbox changes, `CanExecuteChanged` tells the menu entry to recheck whether it should be enabled. This temporary preview state does not need a separate model.

{{code path="MenuPreviewViewModel.cs" region="menu-preview-state"}}

`MenuPreviewView.axaml.cs` creates the view model and assigns it as the `DataContext`. The menu entry and the `KeyBinding` therefore resolve the same command object.

{{code path="MenuPreviewView.axaml.cs" region="wire-menu-preview"}}

`InputGesture` displays **Ctrl+P** next to the entry. It does not register the shortcut. The separate `KeyBinding` runs the command when keyboard focus is inside the view and the keystroke reaches the binding. Do not register a second binding for the same shortcut alongside it. If another control handles the key first, check focus and binding scope rather than changing just the label.

{{code path="MenuPreviewView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->
[Binding fundamentals](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/) · [Button and Command](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/)


The Linux headless test clicks the actual menu entry and checks **Ctrl+P** with the menu closed. Removing the `KeyBinding` keeps the hint but stops the key from triggering the command. A separate check disables the command. This example uses an Avalonia `Menu` inside a window, not a `NativeMenu`. The test does not verify native menu bars, platform-specific shortcuts or screen readers.

For a shared system menu and window fallback, see [NativeMenu](https://maikho.github.io/Maiks-UI-Casebook/en/controls/native-menu/).

For the menu root, Opened and submenu state, see [Menu](https://maikho.github.io/Maiks-UI-Casebook/en/controls/menu/).

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: MenuItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuItem.cs)
- [Avalonia: menus and shortcuts](https://docs.avaloniaui.net/docs/how-to/menu-how-to)
