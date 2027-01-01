# Menu: root state, submenu and command

An Avalonia `Menu` is the menu bar inside a view or window. Opening this menu is not the same as opening a particular submenu or executing its business command. The existing MenuItem sample demonstrates all three using one local counter.

## Expected result <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the MenuItem tab. Click File: the submenu appears while the status remains No preview. Click outside the menu without choosing Preview: no counter change. Open File again and select Preview: the submenu closes and the status changes to Preview opened: 1. The checkbox and Ctrl+P use the same permission and command. See the [MenuItem shortcut reference](https://maikho.github.io/Maiks-UI-Casebook/en/controls/menu-item/) for details.

## Separate state and route <!-- casebook:menu-state -->

Menu derives from MenuBase, which exposes the read-only public IsOpen state through a DirectProperty. MenuItem exposes IsSubMenuOpen for its own submenu. The default items panel of Menu is horizontal. In the actual default interaction handler, Menu.Open() sets the root open, raises Opened and selects the first top-level item; it does not automatically show that item's submenu. Menu.Close() closes child menu items, resets selection and raises Closed. Repeating Open or Close when it is already in that state does not raise the respective event again.

The route used to open a submenu matters: the pointer interaction opens the root first and then the submenu. OnSubmenuOpened can also set the root's IsOpen directly. In the tested case, directly setting File.IsSubMenuOpen to true opens the root and submenu without another Menu.Opened event. Do not equate root Opened with every possible change of IsOpen. For state observation use the appropriate property; for a domain action use its command. See [Routed Events](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/routed-events/).

| Headless action (in sequence) | Root IsOpen | File IsSubMenuOpen | Root events / preview count |
| --- | --- | --- | --- |
| Initial | false | false | Opened 0 / Closed 0 / Preview 0 |
| Open() twice | true | false | 1 / 0 / 0 |
| Close() twice | false | false | 1 / 1 / 0 |
| Click File | true | true | 2 / 1 / 0 |
| Close() | false | false | 2 / 2 / 0 |
| Click File, then Preview | false | false | 3 / 3 / 1 |
| Set File.IsSubMenuOpen = true | true | true | 3 / 3 / 1 |
| Close() | false | false | 3 / 4 / 1 |

The first Open() selects index 0 in this default handler. Each actual Close() resets the root's SelectedIndex to −1. These are control states, not confirmation of a saved change or a general guarantee about custom interaction handlers.

## How the files fit together <!-- casebook:example -->

The ViewModel owns the preview counter and permission flag, not the menu lifecycle. The CanExecute predicate prevents the shared preview action when permission is off; no separate domain model is needed for this temporary sample state.

{{code path="MenuPreviewViewModel.cs" region="menu-preview-state"}}

The View creates the ViewModel when it is instantiated and sets the DataContext, so the bound command and permission refer to that instance.

{{code path="MenuPreviewView.axaml.cs" region="wire-menu-preview"}}

The XAML names the actual menu root PreviewMenu and the File submenu. Only the leaf PreviewEntry and the optional keyboard binding refer to OpenPreview. The root menu remains a UI concern.

{{code path="MenuPreviewView.axaml"}}

[Example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The existing Fluent 12.2.1 Linux Headless program actually opens, closes and clicks the root and submenu, checks source identity of Opened/Closed, selection, the bound status, and repeated calls. It additionally checks the direct submenu change, a click outside the menu and the existing disabled command and keyboard shortcut cases. Menu, MenuBase and DefaultMenuInteractionHandler sources at 12.2.1 and 12.2.2 are unchanged; no 12.2.2 Headless run or native window, system menu or screen-reader evaluation is claimed. No new package or version is delivered. For native platform export and a window fallback use the separate [NativeMenu reference](https://maikho.github.io/Maiks-UI-Casebook/en/controls/native-menu/).

## Sources <!-- casebook:sources -->

- [Menu 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Menu.cs)
- [MenuBase 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuBase.cs)
- [DefaultMenuInteractionHandler 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Platform/DefaultMenuInteractionHandler.cs)
- [MenuItem 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/MenuItem.cs)
- [Menu 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Menu.cs)
- [MenuBase 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/MenuBase.cs)
- [DefaultMenuInteractionHandler 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Platform/DefaultMenuInteractionHandler.cs)
