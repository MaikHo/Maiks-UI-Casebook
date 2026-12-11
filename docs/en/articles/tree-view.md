# TreeView: Display a hierarchy and select a node

This sample shows a small topic browser. Groups and entries appear on the left, while the selected node's details appear on the right. The sample defines its data in code and does not read the file system.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **TreeView** sample tab. Expand **Guides** with its arrow. **Setup** and **Appearance** appear without selecting either. Click **Setup** to see **Start with a local workspace.** Select **Appearance** to change the detail. Collapse **Guides** to hide its children. In this example, the selected node and its detail are retained.

## How the files fit together <!-- casebook:example -->

A `TopicNode` has a title, a detail, and a list of children. A leaf has an empty list. The ViewModel owns the roots and stores the selected **object**, not its position, in `SelectedNode`. A selection change also notifies the view that the derived detail has changed.

{{code path="TopicTreeViewModel.cs" region="tree-data"}}


The view creates the ViewModel for this sample. Its outer XAML bindings then read `Roots`, `SelectedNode`, and `SelectedDetail` from that ViewModel.

{{code path="TopicTreeView.axaml.cs" region="wire-tree"}}


The outer `ItemsSource` supplies the roots. Inside the `TreeDataTemplate`, the data context is **one node**: `Title` provides the label and `Children` supplies the next level. `SelectedItem` uses a two-way binding to `SelectedNode`. Expanding a branch and selecting a node are different operations.

{{code path="TopicTreeView.axaml"}}

[Full sample project](../../../examples/control-basics/README.md)

## Verification and limits <!-- casebook:verification -->
[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

Linux Headless checks cover the initial state, programmatic expansion, selection by pointer click, changing details, and collapsing a branch without losing the selection in this sample. Native windows, keyboard navigation, and screen readers were not tested.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: TreeView.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TreeView.cs)
