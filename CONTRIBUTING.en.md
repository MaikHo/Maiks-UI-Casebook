# Contribute an article

An English **or** German draft is enough. Open an [article draft issue](https://github.com/MaikHo/Maiks-UI-Casebook/issues/new?template=article.en.md),
or fork the repository and open a pull request. Say what the reader will
learn, show the expected result, and attach or link the sample files. Include
the Avalonia version, sources and checks if you know them. Mark missing
details as pending; never publish credentials or confidential code.
The editors handle the second language, shared metadata and verification.

## Include code from an example

In a draft you can simply link the file and say which part to show.
For an article in the repository, explain each code block in a paragraph,
then put the include on its own line with a blank line before and after it:

| What to show | Placeholder |
| --- | --- |
| An entire file | `{{code path="PropertiesView.axaml"}}` |
| A named excerpt | `{{code path="StatusBadge.cs" region="property-declarations"}}` |

Paths are relative to the example project, not the Markdown file. Mark the
excerpt directly in C# with `// casebook:begin property-declarations` and
`// casebook:end property-declarations`, or in XAML with
`<!-- casebook:begin property-declarations -->` and
`<!-- casebook:end property-declarations -->`. Put each marker on its own
line. Names must be unique within a file. The copy button returns only the
excerpt, without its markers. The full-file form preserves the original
source. External URLs, paths outside the project and line-number selectors
are not supported. Missing files or regions stop the build.

The Markdown placeholder names only `StatusBadge.cs` and `property-declarations`. The builder reads `"project": "control-basics"` from the [article metadata](catalog/articles/property-system.json), so it looks under `examples/control-basics/`, not next to the Markdown file. In `StatusBadge.cs`, it takes the lines between the two markers for `property-declarations`. That is what **Copy** returns on the published page.

Follow the [article source](docs/en/articles/property-system.md) to
[StatusBadge.cs](examples/control-basics/StatusBadge.cs) and
[the rendered example](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/property-system/#example).
The page also links to the complete example project.

### If the build reports an error

| Message excerpt | What to check |
| --- | --- |
| `Invalid code include` | Put the placeholder on its own line with blank lines around it and no backticks. Use straight double quotes. The path must point to a relative `.cs` or `.axaml` file, such as `Controls/StatusBadge.cs`. |
| `missing file or path outside owned example files` | Check `project` in the metadata first, then the path from that example directory. Match the directory and file names in the repository. |
| `unknown region` | Compare the article’s `region` with both source markers. Use the same lowercase name, such as `property-declarations`, and leave at least one line of code between the markers. |
| `language versions must include the same code in the same order` | Compare each block’s `path` and optional `region` in both versions. The explanations can differ; the excerpts and their order must match. |

These rules are for articles in the repository. A first draft in an issue still needs only one language, a link to the file, and a note on which part to show.
