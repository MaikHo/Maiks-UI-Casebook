# Maik’s UI Casebook

[Deutsche README](README.md) · [Open the website](https://maikho.github.io/Maiks-UI-Casebook/) · [Issues](https://github.com/MaikHo/Maiks-UI-Casebook/issues)

An independent Avalonia reference for developers who want to understand controls, use them deliberately and extend them safely.

## Available today

[Button: Click or Command?](https://maikho.github.io/Maiks-UI-Casebook/en/controls/button/) and [Styled and direct properties](https://maikho.github.io/Maiks-UI-Casebook/en/foundations/property-system/) are available in English and German. The snippets are checked against Avalonia source; they are not standalone, built Avalonia apps. A website preview does not count as a native UI test. [ListBox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/listbox/) and [TemplatedControl](https://maikho.github.io/Maiks-UI-Casebook/en/controls/templated-control/) are also available.

## Build and verify locally

You need Git and Python 3.12. Building the website does not require the .NET SDK, a model, API keys or a JavaScript build system. Use a Python virtual environment and install the hash-pinned build packages.

```sh
git clone https://github.com/MaikHo/Maiks-UI-Casebook.git
cd Maiks-UI-Casebook
python3 -m venv .venv
# macOS / Linux
. .venv/bin/activate
python -m pip install --only-binary=:all: --require-hashes -r site/requirements.txt
python -m unittest discover -s tests -v
python site/build.py --output site/dist
python -m http.server 8080 --directory site/dist
```

Windows PowerShell: `.\.venv\Scripts\Activate.ps1`.

Open http://localhost:8080/. The German version is at `/de/`. Use a new or empty output directory when rebuilding. Pull request checks never publish; a successful `main` build produces the artifact for GitHub Pages.

## Add a case

1. Find or create an issue with a goal and acceptance criteria. Keep related changes in one branch and pull request.
2. Create separate English and German entries under `site/content/`. Keep the same case ID and path in both. Use stable section IDs so prose edits do not break links.
3. Put shared C#/XAML in `site/content/<id>.txt`. Record the framework version, original source, provenance, license and verification level. Distinguish source review, build, automated testing and native execution.
4. Run the tests and local build. After publication check both language paths, navigation, outlines and direct links.

### Where things live

| File | Purpose |
| --- | --- |
| `README.md` / `README.en.md` | The project documentation; the Pages build renders the matching language. |
| `site/content/de.json` / `en.json` | Localized articles, case ID, path, sources and verification. |
| `site/content/<id>.txt` | Shared snippet; no language-specific code duplication. |
| `catalog/entry-v1.schema.json` | Versioned design for the future catalog. The current build renders the content files; catalog search is not available yet. |
| `site/build.py` / `tests/test_site.py` | Static build and checks for links, language, navigation and reproducibility. |

## From the repository to Pages, then to agents

![Available: repository → verified build → GitHub Pages. Planned: catalog search → MCP or RAG.](assets/casebook-flow-en.svg)

Available: repository → verified build → GitHub Pages. Planned: catalog search → MCP or RAG.

### Search, MCP and RAG: planned path

- **Catalog (#6):** Start with exact search by ID, type, API name, language, version and verification level. Return a source, immutable revision and link. An index is derived data, not the source of truth.
- **MCP (#11):** An optional read-only adapter can expose search and retrieval. An agent could look up `Button` and `Command`, then fetch the relevant section. It needs no GitHub write permissions or arbitrary URL access.
- **RAG:** If keyword search misses free-form questions, retrieve semantically relevant sections and provide them with provenance. Keep language, case ID, Avalonia version, Git revision and URL. Index the source text, not navigation or duplicate HTML. Treat unsupported answers as unverified.

Catalog search, an MCP server and a RAG index are not available today. The website works independently of them.

[Issue #6](https://github.com/MaikHo/Maiks-UI-Casebook/issues/6) · [Issue #11](https://github.com/MaikHo/Maiks-UI-Casebook/issues/11) · [MCP specification](https://modelcontextprotocol.io/specification/2026-07-28)

## Licensing and boundaries

Only proven MIT-licensed examples and shipped direct or transitive dependencies and assets. Preserve upstream notices and the source revision; do not copy items with unclear terms. Build-only and test-only tools are listed separately. Casebook is independent and not affiliated with Avalonia UI.

[MIT](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/LICENSE) · [Provenance rules](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/provenance.md) · [Build tools](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/build-tools.md) · [Roadmap](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/roadmap.md)
