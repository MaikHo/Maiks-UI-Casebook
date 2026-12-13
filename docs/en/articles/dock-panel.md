# DockPanel: edges, order, and remaining space

A header sits at the top, a toolbar on the left, and the report takes the remaining space. DockPanel places its direct children in the order they appear in XAML.

## What takes which space? <!-- casebook:type-and-api -->

`DockPanel.Dock` goes on the child and selects an edge. The first child takes its space; the next child uses only what remains. With the header first, it spans the full width, including the area above the tools. `LastChildFill` goes on the panel and defaults to true. The final child then fills the remainder regardless of its own `DockPanel.Dock` setting. With `False`, the final child docks like the others.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **DockPanel**. The tools sit beneath the header on the left, and the report is on the right. Set `LastChildFill` to `False` and the report takes only its requested left strip. Instead, put the tools before the header to make the toolbar take the full left edge first.

## Where do XAML and C# go? <!-- casebook:example -->

`DockLayoutView.axaml` holds the panel and all three areas. The labels are static, so there is no dummy view model or binding.

{{code path="DockLayoutView.axaml" region="dock-layout"}}

The constructor in `DockLayoutView.axaml.cs` loads the XAML. `Program.cs` creates the view and shows it in the **DockPanel** tab.

{{code path="DockLayoutView.axaml.cs" region="load-view"}}

[Complete example project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->

The Linux headless test checks the position and size of all three areas. It does not check native desktop rendering, touch, or screen-reader behavior.

[Layout foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/layout/)

## Source <!-- casebook:sources -->

Avalonia 12.2.1: [DockPanel.cs: properties and layout](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/DockPanel.cs).
