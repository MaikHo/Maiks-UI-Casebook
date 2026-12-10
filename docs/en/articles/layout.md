# Layout: combine Grid and StackPanel

A form should align its columns without spreading out the labels when the window gets wider. This example shows how Grid allocates space and where StackPanel is enough.

## Grid for rows and columns, StackPanel for one direction <!-- casebook:panel-choice -->

Grid puts labels and fields side by side in each row. Two notes in the second right-hand cell just stack vertically. A StackPanel is enough; another Grid would add unnecessary structure.

## Which column grows? <!-- casebook:column-sizing -->

Auto uses the wider of the two labels in this example. The star column gets the remaining space after labels and the column gap. When the window widens, the left column stays the same and the field on the right grows. A very long label can still make an Auto column wider. The Grid does not automatically switch to one column at narrow widths.

## Where does layout belong? <!-- casebook:where-to-put-code -->

Set Grid.Row and Grid.Column on the child in the Grid. Indices start at zero; an element defaults to row and column zero. Layout belongs in the view. A ViewModel would be useful for application state, validation or saving, not for spacing.

## Expected result <!-- casebook:expected-result -->

Open the Layout tab. Name and Notes share a column on the left. Widen the window: the text field on the right grows but the left column does not. The notes stay stacked below. You can edit the field, but nothing is saved.

## Example: a form with two columns <!-- casebook:example -->

View code: Loads the XAML. Program.cs creates this view for the Layout tab. The layout needs no DataContext.

{{code path="LayoutView.axaml.cs"}}

View: The outer Grid aligns fields by row and column. Grid.Column=1 places the editor beside the label. The StackPanel in the second right-hand cell stacks the notes; it does not align the whole form.

{{code path="LayoutView.axaml"}}

[Complete project and run command](../../../examples/control-basics/README.md)

## Verification <!-- casebook:verification -->

Checked with Avalonia 12.2.1: .NET build and Linux headless layout at two window widths. No native window test.

## Sources <!-- casebook:sources -->

- [Avalonia: Work with Grid layouts](<https://docs.avaloniaui.net/docs/how-to/grid-how-to>)
- [Avalonia: Choose a layout panel](<https://docs.avaloniaui.net/docs/layout/choosing-a-layout-panel>)
