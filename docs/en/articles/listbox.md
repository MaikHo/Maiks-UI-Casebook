# ListBox: display and select items

Choose a ListBox when displaying items is not enough and the user also needs to select them.

## Type and API <!-- casebook:type-and-api -->

ListBox derives from SelectingItemsControl. ItemsSource supplies the items. In single-select mode, SelectedItem binds the chosen item to the ViewModel; SelectionMode controls the permitted selection.

## Data item, container and appearance <!-- casebook:containers -->

ListBox inherits from SelectingItemsControl, then ItemsControl and TemplatedControl. An option object is the data value; ListBoxItem is the selection container. The `:selected` and `:pressed` pseudoclasses belong to the ListBoxItem, not the model. The DataTemplate renders the content; a ListBoxItem style renders the container. Selection in the view model remains independent of the selected item’s color.

## Choose where to customize <!-- casebook:customize -->

Change ItemTemplate for content, the container style for selection or focus, and ItemsPanel only when the arrangement needs to change. A custom ControlTemplate replaces the outer list. When ListBox applies it, it looks for an IScrollable named PART_ScrollViewer. Without it, the public Scroll reference is null. That does not prove that no scrolling is possible. Replacing the default panel does not automatically preserve its virtualization.

## Keep data and selection separate <!-- casebook:items-and-selection -->

ItemsSource is the list, not the chosen item. Bind that choice separately. For multiple selection, plan for multiple selected values rather than a single SelectedItem property.

Use a ListBox when the choices should stay visible. If the list should appear only when opened, see the [ComboBox example](https://maikho.github.io/Maiks-UI-Casebook/en/examples/profile-selection/#state). For single selection, the binding pattern still uses `ItemsSource` and `SelectedItem`. For multiple selections, the ViewModel needs a collection rather than just a `SelectedItem` property.

## Selection mode and actual selection set <!-- casebook:selection-mode-model -->

`SelectionMode` describes the intended selection interaction. The actual selected indexes come from `ListBox.Selection`. `Selection.SingleSelect` controls the selection model; `SelectedItem` and `SelectedIndex` report a primary value. They are not three independent business sources. An unchanged `SelectedItem` in particular does not imply an unchanged selection set.

The [Headless developer probe #456](https://github.com/MaikHo/Maiks-UI-Casebook/issues/456) extends the existing Small, Medium and Large example. The window still creates its MainWindowViewModel and binds `SelectedItem` to `SelectedOption`. After the original single-selection check, the test uses `list.Selection` in the real window and checks mode, model, indexes, `SelectedItems.Count`, primary value, status label, all realized `ListBoxItem.IsSelected` values and `:selected`, plus cumulative `SelectionChanged` events. The primary index remains 2 (Large) throughout all nine subsequent states.

| Action | SelectionMode | SingleSelect | Selected indexes | Cumulative SelectionChanged |
| --- | --- | --- | --- | --- |
| Set Multiple mode, Select(2) | Multiple | false | 2 | 1 |
| Add Select(0) | Multiple | false | 0, 2 | 2 |
| Change mode to Single | Single | true | 2 | 3 |
| Set only Selection.SingleSelect to false | Single | false | 2 | 3 |
| SelectRange(0, 1) | Single | false | 0, 1, 2 | 4 |
| Assign the same Single mode again | Single | false | 0, 1, 2 | 4 |
| Change mode to Multiple | Multiple | false | 0, 1, 2 | 4 |
| Change mode back to Single | Single | true | 2 | 5 |
| SelectRange(0, 1) in the single model | Single | true | 2 (InvalidOperationException) | 5 |

All three containers actually displayed the corresponding selection set even though the existing ViewModel and status label reported Large throughout. `SelectingItemsControl` updates the existing model's SingleSelect property on a **change** to SelectionMode; when initializing the model, it prepares the mode accordingly. `SelectionModel.SingleSelect=true` reduces the multiple selection to the previous primary index in this test. A subsequent direct model change does not automatically reconcile the visible mode in this probe. Assigning the same mode value again does not cause a new value change, either. Avoid introducing a second independent writer of selection mode. If an application must process exactly one record, validate the actual business selection set and the specific record; neither the mode nor the status label constitutes business approval. When multiple selection is intended, let the ViewModel represent an appropriate collection.

Three original files are byte-identical between 12.2.1 and 12.2.2. Nine actual states in the existing locked Fluent Headless 12.2.1 test, no new delivered dependency and no change to the application example. Programmatic selection here is not a Ctrl/Shift-click, native input, virtualization, screen-reader or 12.2.2 runtime test.

## Layout and large lists <!-- casebook:layout -->

Avalonia 12.2.1 uses a VirtualizingStackPanel by default. If replacing ItemsPanel or the control template, recheck scrolling and virtualization with realistic data.

## Accessibility: selection is not the position in the list <!-- casebook:automation-set-position -->

A screen reader may need an element’s position within a group and the size of that group. `AutomationProperties.PositionInSet` is a **one-based** position; `SizeOfSet` is the number of elements in that set. Both differ from `SelectedIndex` (zero-based) and the number of currently realized `ListBoxItem` containers. `-1` means unset. If your data model contains 1,000 filtered items and only a window is visible, the 41st item still occupies position 41 of 1,000 when that filtered list is the relevant set. After sorting, filtering or reusing a container, any explicitly supplied values must describe the new data item; do not use its position in the visible window.

The attached properties already existed in 12.2.1; Linux AT-SPI read them directly from the control, while the Windows adapter did not yet expose the corresponding peer query. [Avalonia #23122](https://github.com/AvaloniaUI/Avalonia/pull/23122) introduces `AutomationPeer.GetPositionInSet()` and `GetSizeOfSet()` with overridable core methods in 12.2.2. `ControlAutomationPeer` uses the attached properties by default and reports their changes. Custom peers can supply values appropriate to the logical set. Windows UI Automation passes positive values through and returns `null` for unset or non-positive values; Linux AT-SPI exposes positive values as `posinset` and `setsize`, omitting others. The peer documentation specifies no macOS mapping for these two values. The change does not promise that every standard control or custom template automatically calculates the right metadata or that every screen reader announces it in the same way.

**Test idea for your own virtualized list:** First test the model and selection (for example, a different SelectedIndex after filtering), then the realized container after scrolling and recycling. For 1,000 logical items, explicitly supplied position 41 and size 1,000 should reach the peer, not 1 and the visible window’s size. When the values are unavailable, do not report a misleading set. Lastly test actual UIA or AT-SPI output and, separately, screen reader behavior on the target system. The original 12.2.2 tests cover positive and missing values, peer overrides and PropertyChanged for the attached properties. This is a source review, not our own 12.2.2 runtime or screen reader test. The existing example remains pinned to 12.2.1.

## Scroll provider and changing control templates <!-- casebook:scroll-provider-template -->

A list can genuinely scroll even when its `AutomationPeer` reports otherwise. The `ListBox` container manages selection; the `ScrollViewer` in the `ControlTemplate` manages the viewport. `ListBox.Scroll` is set from `PART_ScrollViewer` when the template is applied. `IScrollProvider` is a distinct automation interface, not `SelectedIndex` or the count of realized containers.

In 12.2.1, `ItemsControlAutomationPeer` has a lazy `Scroller` property but its public scroll values and methods read the backing field directly, before it has been populated. From 12.2.2 those members use the property. The specialized `ListBoxAutomationPeer` obtains the provider from the actual scroll host and invalidates its cache when `ListBox.ScrollProperty` changes after a template replacement. An ItemsControl without such a host still reports that it cannot scroll. A missing provider before layout or `NoScroll = -1` therefore does not prove that the visual list cannot scroll.

Our original Headless view (16 ListBoxItems at 25 layout units each, extent 400, viewport 120) creates the peer before applying the template and reuses it afterward. The available movement is 400 − 120 = 280. The following values were actually measured in both package versions:

| Observation | Avalonia 12.2.1 | Avalonia 12.2.2 |
| --- | --- | --- |
| Provider before template | false / −1 | false / −1 |
| After layout: `VerticallyScrollable` / percent | false / −1 | true / 0 |
| `SetScrollPercent(ScrollPatternIdentifiers.NoScroll, 50)` → actual Y offset | 0 | 140 |
| Direct `ScrollViewer.Offset = new Vector(0, 70)` → provider percent | −1 | 25 |
| New template, same provider instance, 100% → new Y offset | 0 | 280 |

The direct offset works in both versions. This separates working scroll geometry from broken automation forwarding. In 12.2.2, scrolling the new viewer leaves the old viewer's previous offset intact. When diagnosing a custom ControlTemplate, check the actual template part and measured extent/viewport first, then the provider before and after layout and template replacement, then actual assistive technology. Do not emulate scrolling by changing `SelectedIndex`. Our non-virtualized diagnostic template is deliberately not a replacement for a production template. This does not verify native input, UIA/AT-SPI output or screen readers.

[Optional diagnostic with both locked projects and run commands](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/listbox-scroll-provider/README.md) · [ScrollViewer](https://maikho.github.io/Maiks-UI-Casebook/en/controls/scroll-viewer/)

Original evidence: [12.2.1: ItemsControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/Peers/ItemsControlAutomationPeer.cs#L9-L53) · [12.2.2: ItemsControlAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ItemsControlAutomationPeer.cs#L7-L37) · [12.2.2: ListBoxAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ListBoxAutomationPeer.cs#L6-L39) · [12.2.2: ScrollViewerAutomationPeer](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ScrollViewerAutomationPeer.cs#L48-L70) · [12.2.2: ListBox.OnApplyTemplate](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/ListBox.cs#L159-L163) · [12.2.2: original tests](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ListBoxAutomationPeerTests.cs#L32-L108)

## Expected result <!-- casebook:expected-result -->

The sample shows three sizes: Small, Medium, and Large. Select Medium and the text below the list becomes “Medium”. With no selection, it reads “No selection”.

## Example: bind the selection <!-- casebook:example -->

Model: Each Option object is one row in the list. This sample needs only its Label, for example “Medium”.

{{code path="Option.cs"}}

ViewModel: Options contains three Option objects. SelectedOption holds just the current selection. SelectedLabel returns the name or “No selection”. PropertyChanged updates the text when the selection changes.

{{code path="MainWindowViewModel.cs"}}

View code: Create the ViewModel and assign it to the window’s DataContext. That is where the ListBox reads its bindings. The XAML x:DataType checks types; it doesn't create an object.

{{code path="MainWindow.axaml.cs"}}

View: ItemsSource supplies the list. Each DataTemplate has one Option as its data context, so it binds directly to Label. SelectedItem writes back to the ViewModel. The text below shows the current selection.

{{code path="MainWindow.axaml"}}

[Complete project and run command](../../../examples/listbox-selection/README.md)

## Verification <!-- casebook:verification -->

The standalone sample pins Avalonia 12.2.1. The build and Linux headless test check the initial state, selection in both directions, and clearing the selection. The tests also check the realized ListBoxItem and its IsSelected and :selected state when selecting, switching and clearing. Large lists, alternate themes and native windows are not covered.

## Sources <!-- casebook:sources -->

- [ListBox.cs](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L20-L72>)
- [ListBox template lookup](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L155-L164>)
- [Avalonia ListBox reference](<https://docs.avaloniaui.net/controls/data-display/collections/listbox>)
- [ListBoxItem: container, IsSelected and pseudoclasses](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBoxItem.cs#L12-L43>)
- [SelectingItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs#L25-L53>)
- [ItemsControl](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ItemsControl.cs>)
- [ListBox: PART_ScrollViewer](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/ListBox.cs#L159-L164>)
- [SelectableMixin](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Mixins/SelectableMixin.cs#L28-L54>)
- [AutomationProperties (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Automation/AutomationProperties.cs#L257-L286>)
- [AutomationPeer (12.2.2)](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/AutomationPeer.cs#L376-L416>)
- [ControlAutomationPeer](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L220-L221>)
- [PropertyChanged](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Automation/Peers/ControlAutomationPeer.cs#L327-L340>)
- [Windows UIA](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs#L137-L143>)
- [Windows UIA unset](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs#L450-L459>)
- [Linux AT-SPI](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L178-L184>)
- [Peer tests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/ControlAutomationPeerTests.cs#L263-L319>)
- [Windows integration tests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.IntegrationTests.Win32/Automation/AutomationNodeTests.cs#L198-L233>)
- [AT-SPI tests](<https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Controls.UnitTests/Automation/AtSpiAccessibleHandlerTests.cs#L87-L111>)
- [AT-SPI (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.FreeDesktop.AtSpi/AtSpiNode.cs#L174-L183>)
- [Windows UIA (12.2.1)](<https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Windows/Avalonia.Win32.Automation/AutomationNode.cs>)

- [Avalonia 12.2.1: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Avalonia 12.2.1: SelectionModel.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/Selection/SelectionModel.cs)
- [Avalonia 12.2.2: SelectingItemsControl.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Primitives/SelectingItemsControl.cs)
- [Avalonia 12.2.2: SelectionModel.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/Selection/SelectionModel.cs)
