using System.Collections.Generic;
using System.ComponentModel;

namespace ControlBasics;

// casebook:begin tree-data
public sealed record TopicNode(string Title, string Detail, IReadOnlyList<TopicNode> Children);

public sealed class TopicTreeViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<TopicNode> Roots { get; } =
    [
        new("Guides", "Choose a guide.",
        [
            new("Setup", "Start with a local workspace.", []),
            new("Appearance", "Change how the example looks.", [])
        ]),
        new("Reference", "Choose a reference topic.",
        [
            new("Keyboard", "Find keyboard shortcuts.", [])
        ])
    ];

    private TopicNode? selectedNode;
    public TopicNode? SelectedNode
    {
        get => selectedNode;
        set
        {
            if (ReferenceEquals(selectedNode, value)) return;
            selectedNode = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedNode)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDetail)));
        }
    }

    public string SelectedDetail => SelectedNode?.Detail ?? "Select a topic.";
    public event PropertyChangedEventHandler? PropertyChanged;
}
// casebook:end tree-data
