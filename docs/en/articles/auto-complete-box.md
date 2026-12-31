# AutoCompleteBox: Suggest entries and select an object

The sample topic search suggests items from a local list. The typed text and selected object are separate states. A later action should use the selected object's ID, not the contents of the search field.

## Try it <!-- casebook:expected-result -->

Run `dotnet run --project examples/control-basics` and open **AutoCompleteBox**. Type **S**: the list stays closed. Add **e**: **Setup** and **Settings** are possible matches, but the partial text has not selected an object. Replace the text with **ZZ** to get no matches. Type **Sett**, then press Down and Enter to accept **Settings**. The status shows **Selected ID: doc:settings**.

## How the files fit together <!-- casebook:example -->

A `TopicChoice` has a stable ID and a title. The ViewModel owns the candidates, the typed text in `Query`, and the selected object in `SelectedTopic`. It also notifies the view when the derived status text changes.

{{code path="TopicSearchViewModel.cs" region="search-state"}}

The view creates the ViewModel for this sample and uses it as the data context for the XAML bindings.

{{code path="TopicSearchView.axaml.cs" region="wire-search"}}

`MinimumPrefixLength` sets the point at which the control starts preparing suggestions. `StartsWithOrdinal` matches the start of the title without case sensitivity or culture-specific comparison. `ValueMemberBinding` reads the title from each `TopicChoice`; `SelectedItem` binds to the whole object. The control can match an exact string to an object automatically. If a business action requires explicit user confirmation, keep it separate. The sample performs no such action.

{{code path="TopicSearchView.axaml"}}

[Full sample project](../../../examples/control-basics/README.md)

## Exact text is not explicit confirmation <!-- casebook:exact-text-selection -->

Suggestion filtering and assignment to `SelectedItem` do not necessarily use the same comparison in Avalonia 12.2.1. `RefreshView` uses `FilterMode`; with text completion disabled, `UpdateTextCompletion` then searches the filtered list using `EqualsCaseSensitive`. `TryGetMatch` returns the first match. The existing sample uses `StartsWithOrdinal` and no text completion.

| Input / state | Suggestions | Selected ID |
| --- | --- | --- |
| `settings` after a previous selection | Settings | none |
| Type `Setup`, without Enter | Setup | doc:setup |
| `S` after Setup | below minimum length, list closed | none |
| `Shared` with two identically titled test objects | both | doc:first (first filtered instance) |

The last case is an isolated diagnostic with two artificial objects, not a change to the normal candidate list. A match, or even a non-null `SelectedTopic`, therefore does not prove that the user expressly confirmed that ID. Display distinguishing details for ambiguous titles and perform business actions only on a separately confirmed, validated ID. The topic search itself performs no such action.

## Verification and limits <!-- casebook:verification -->

[Binding foundations](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/binding/)

Linux Headless checks the initial state, the two-character threshold, the suggestions returned by `Populated`, a non-match, and object selection by keyboard input. It also checks the four table states with actual keyboard input and bound selection ([Headless test program](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/control-basics-headless/Program.cs)). It does not cover the native popup, screen readers, or an asynchronous data source.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: AutoCompleteBox.cs](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Controls/AutoCompleteBox/AutoCompleteBox.cs)
