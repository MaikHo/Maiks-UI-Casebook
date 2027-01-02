# TreeView: Display a hierarchy and select a node

This sample shows a small topic browser. Groups and entries appear on the left, while the selected node's details appear on the right. The sample defines its data in code and does not read the file system.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open the **TreeView** sample tab. Expand **Guides** with its arrow. **Setup** and **Appearance** appear without selecting either. Click **Setup** to see **Start with a local workspace.** Select **Appearance** to change the detail. Collapse **Guides** to hide its children. In this example, the selected node and its detail are retained.

## Data selection is not visible selection <!-- casebook:tree-selection-visibility -->

`AutoScrollToSelectedItem` can scroll to an existing container. It does not guarantee that ancestors expand or that the selected object belongs to the hierarchy. In the example above, `SelectedNode` receives the data value via TwoWay binding; the detail is derived from this data value and needs no visible `TreeViewItem`.

The following actual Linux Fluent Headless probe on Avalonia 12.2.1 enables AutoScrollToSelectedItem. It then counts selection changes and checks exact object identity in the ViewModel, SelectedItem and SelectedItems as well as effectively visible selected containers. The starting point is the previously selected, subsequently collapsed Appearance row.

| Action | Data selection | Visible selection | Guides expanded | Selection events since start |
| --- | --- | --- | --- | --- |
| Collapsed | Appearance | none | no | 0 |
| Select Setup from the ViewModel | Setup | none | no | 1 |
| Expand Guides | Setup | Setup | yes | 1 |
| Assign a foreign TopicNode | External | none | yes | 2 |
| Click Appearance | Appearance | Appearance | yes | 3 |
| Set SelectedNode to null | none | none | yes | 4 |

The foreign node actually displays “Not in Roots.” in the detail despite having no corresponding item in the hierarchy. The fixed topic browser creates its own regular nodes; an application restoring external IDs should resolve the appropriate node **from the current tree** in its domain logic rather than treating SelectedItem or its event as proof of membership. To reveal a selection, explicitly expand its ancestors when necessary. A selection event alone proves neither visibility nor actual scrolling.

The pinned source sets SelectedItem and synchronizes SelectedItems. For automatic scrolling it looks up an existing container via `TreeContainerFromItem`, calling `BringIntoView` only if a container exists. Preparing a newly realized container applies the current selection state. Both source files TreeView.cs and TreeViewItem.cs are byte-identical in the inspected 12.2.1 and 12.2.2 versions. The runtime probe covers only 12.2.1; native pixels, focus/scroll position, dynamic tree changes and screen readers have not additionally been tested.

[Executable test](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)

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
- [Avalonia 12.2.1: TreeViewItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/TreeViewItem.cs)
- [Avalonia 12.2.2: TreeView.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeView.cs)
- [Avalonia 12.2.2: TreeViewItem.cs](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Controls/TreeViewItem.cs)
