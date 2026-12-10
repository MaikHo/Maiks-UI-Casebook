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

Follow the [article source](docs/en/articles/property-system.md) to
[StatusBadge.cs](examples/control-basics/StatusBadge.cs) and
[the rendered example](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/property-system/#example).
The page also links to the complete example project.
