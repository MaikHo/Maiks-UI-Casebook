using System.Collections.Generic;
using System.ComponentModel;

namespace ControlBasics;

// casebook:begin search-state
public sealed record TopicChoice(string Id, string Title);

public sealed class TopicSearchViewModel : INotifyPropertyChanged
{
    public IReadOnlyList<TopicChoice> Topics { get; } =
    [
        new("doc:setup", "Setup"),
        new("doc:settings", "Settings"),
        new("doc:binding", "Binding")
    ];

    private string? query;
    public string? Query
    {
        get => query;
        set
        {
            if (query == value) return;
            query = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Query)));
        }
    }

    private TopicChoice? selectedTopic;
    public TopicChoice? SelectedTopic
    {
        get => selectedTopic;
        set
        {
            if (ReferenceEquals(selectedTopic, value)) return;
            selectedTopic = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedTopic)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectionInfo)));
        }
    }

    public string SelectionInfo => SelectedTopic is null
        ? "No topic selected"
        : $"Selected ID: {SelectedTopic.Id}";
    public event PropertyChangedEventHandler? PropertyChanged;
}
// casebook:end search-state
