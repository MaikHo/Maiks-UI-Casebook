# Avalonia Control Basics

[Deutsch](README.de.md)

From the repository root, with the .NET 10 SDK and a desktop session:

```sh
dotnet restore examples/control-basics --locked-mode
dotnet run --project examples/control-basics --no-restore
```

- **Button:** Click Save. The status changes to “Saved 1 time(s)”. No file is written.
- **Binding:** Type a name and watch the greeting while the field keeps focus.
- **Layout:** Widen the window and compare the label column with the text field column.
- **Property System:** Compare “From style” with “Local”. The Direct Property displays the length of each caption.
- **TemplatedControl:** Click Activate. The named button in the template triggers the control’s behavior.

`Program.cs` starts the window and wires the sample views as tabs.
The example source is MIT. Avalonia 12.2.1 packages are restored from NuGet;
GitHub Pages does not distribute sample binaries.

`Work Queue` shows filtering, selection and details in a small standalone case. Its data is synthetic; switching the filter clears the old selection. A subsequent assignment of an object outside the visible list is ignored; the valid selection remains.

Threshold keeps the draft separate from the confirmed value. Change 40 to 65, click Apply, then try the invalid value 95.

**Output Profile:** Choose a profile in the ComboBox. The name is shown in the selector; the details come from the selected object.

**ToggleSwitch:** Turn the preview on and off. The text reports the current state in the window; nothing is saved.

Display Name shows validation errors while you type. An invalid draft never changes the last applied name.

Slider shows a preview level as a percentage. Focus the control and use the arrow keys. Nothing is saved.

Async Preview separates requesting cancellation from deciding whether a result may update the display. Start A, cancel, then start B.

ProgressBar shows an unknown total first, then 1 of 4 and 4 of 4. Click **Next demo step** twice.

**CheckBox:** Click the draft choice three times to see no → yes → undecided → no. The second check box is an independent two-state control; it does not filter real data.

**RadioButton:** Choose Compact or Detailed across the two columns. Export preview is independent. The unnamed A/B pairs apply only within their own row.

**DatePicker:** Choose, confirm, and clear an optional inspection date. An empty selection does not mean today.
**CalendarDatePicker:** Type a date in yyyy-MM-dd, confirm with Enter, and observe that an invalid entry leaves the previously committed date unchanged.

**TimePicker:** Choose an optional time, cancel an edit, or clear the time.
**MaskedTextBox:** Enter required and optional digits, then check a separate business rule.

**TabControl:** In the sample tab, switch from General to Display. The header and page content use different templates and come from the same selected data object.

**TreeView:** Expand Guides and select Setup or Appearance. The selection is a data object, not the position of a visible row.

**AutoCompleteBox:** Type part of a title, choose a suggestion, and check the selected topic object's ID.

**SplitButton:** Run the PDF preview with the primary button. Open the menu and choose the text preview; opening alone does not change the result. No file is written.

**ToggleSplitButton:** Toggle Preview using the primary part and choose Detail mode separately in the flyout. The primary command observes the new state; opening and choosing an option do not toggle it.

**ScrollViewer:** Jump to the last review step and back. Increase the window height to see when scrolling is no longer needed.

**MenuItem:** Open the preview from the menu or with Ctrl+P. Turn off permission and compare both paths. The same tab demonstrates the Menu root and submenu; opening File alone is not a preview action.

**GridSplitter:** Drag the divider between Sources and Preview. Use the arrow keys as well and check the minimum width.

**Calendar:** In June 2027, click the 14th and 16th for a continuous range. Clicking the unavailable 18th leaves the selection unchanged.

**RepeatButton:** Hold to advance the preview, then release to stop repeating. The preview stops at step 8.

**TextBlock:** Compare wrapping and single-line ellipsis at 140 layout units; both display the same complete source text.

**SelectableTextBlock:** Select `abc-017` in the diagnostic line, check the selection preview, then copy with the platform shortcut.

**SplitView:** Switch **Tools** on and off. Check that the preview remains visible.

**TabStrip:** object selection and a separately bound content area.

**Viewbox:** Fit, clip, stretch or keep the same child at its original size.

**ItemsControl:** Two status cards share one template without selection; Approve review replaces the immutable review record and updates its card.

**Label:** Press Alt+T or click the Group label to move focus.

**TextBox:** Enter adds a newline in Notes but not in Title. Reference cannot be edited.

## ToggleButton: two states and three states

Open the **ToggleButton** tab and click both buttons. The first alternates between on and off; the second also visits the indeterminate state. Compare the XAML and view constructor in the [control reference](../../docs/en/articles/toggle-button.md).

## Border: frame and padding

Open **Border** and compare the frame thickness, inner padding, and outer margin. Find the snippets in the [control reference](../../docs/en/articles/border.md).

## DockPanel: header, tools, and content

Open **DockPanel**. The first child takes the top strip, the second takes a left strip, and the last fills the rest. See the [control reference](../../docs/en/articles/dock-panel.md).

## UniformGrid: Equal-sized tiles

Open **UniformGrid**. A sits at the top right, with B and C below. The hidden tile takes no slot. See the [control reference](../../docs/en/articles/uniform-grid.md).

The **Image** tab compares two stretch modes using the same local drawing. [Image reference](../../docs/en/articles/image.md)

The **PathIcon** tab shows the same vector shape in two colors next to visible button labels. [PathIcon reference](../../docs/en/articles/path-icon.md)

**HyperlinkButton:** Enter an address and deliberately click Open help address. Only HTTPS to the documentation host with the default port and no user information is allowed; an allowed click can open the system browser. Headless tests only the controlled replacement call. [Control reference](../../docs/en/articles/hyperlink-button.md).
