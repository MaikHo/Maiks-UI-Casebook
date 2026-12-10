# Maik’s UI Casebook

[Submit an article draft](https://github.com/MaikHo/Maiks-UI-Casebook/issues/new?template=article.en.md) · [Contribution guide](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/CONTRIBUTING.en.md) · [Control inventory for Avalonia 12.2.1](https://maikho.github.io/Maiks-UI-Casebook/en/inventory/)

[Deutsche README](README.md) · [Open the website](https://maikho.github.io/Maiks-UI-Casebook/) · [Issues](https://github.com/MaikHo/Maiks-UI-Casebook/issues)

An independent Avalonia reference for developers who want to understand controls, use them deliberately and extend them safely.

## Available today

[Browser search](https://maikho.github.io/Maiks-UI-Casebook/en/search/) finds articles, controls and code. Articles explain how the source files fit together, and the examples link to [runnable Avalonia projects](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/examples). A website build is not a native Avalonia test. Each article records which checks its example passed.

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
2. Submit a draft in English or German. When published, the translations live separately in `docs/en/articles/` and `docs/de/articles/`, with shared IDs and stable anchors.
3. Keep C# and XAML in the complete example under `examples/`. Record the version, source, license and verification.
4. Run the tests and local build. After publication check both language paths, navigation, outlines and direct links.

**Want to write an article?** [An English or German draft is enough](https://github.com/MaikHo/Maiks-UI-Casebook/issues/new?template=article.en.md). The editors take care of translation and publishing metadata.

### Where things live

| File | Purpose |
| --- | --- |
| `README.md` / `README.en.md` | The project documentation; the Pages build renders the matching language. |
| `docs/en/articles/` and `docs/de/articles/` | Separate article source files per language. |
| `catalog/articles/` and `examples/` | Shared metadata and original source code. |
| `catalog/entry-v1.schema.json` | Schema for the public JSON catalog. |
| `site/build.py` / `tests/test_site.py` | Static build and checks for links, language, navigation and reproducibility. |

## From the repository to Pages, then to agents

![Available: repository → verified build → GitHub Pages. Catalog search is available; MCP and RAG are planned.](assets/casebook-flow-en.svg)

Available: repository → verified build → GitHub Pages. Catalog search is available; MCP and RAG are planned.

### Search, MCP and RAG: planned path

- **Catalog and CLI:** [JSON catalog](https://maikho.github.io/Maiks-UI-Casebook/catalog/index-v1.json) · [Offline search and filters](https://github.com/MaikHo/Maiks-UI-Casebook/tree/main/catalog).
- **Read-only search skill:** [Instructions with a reproducible example](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/skills/casebook-search/SKILL.md). Filter by language, version, license and test evidence, then read only the four files needed for the case.
- **Optional MCP:** An optional read-only adapter can expose search and retrieval. An agent could look up `Button` and `Command`, then fetch the relevant section. It needs no GitHub write permissions or arbitrary URL access.
- **RAG:** If keyword search misses free-form questions, retrieve semantically relevant sections and provide them with provenance. Keep language, case ID, Avalonia version, Git revision and URL. Index the source text, not navigation or duplicate HTML. Treat unsupported answers as unverified.

Browser search and the catalog are available. MCP and RAG are not included yet.

[Issue #6](https://github.com/MaikHo/Maiks-UI-Casebook/issues/6) · [Issue #11](https://github.com/MaikHo/Maiks-UI-Casebook/issues/11) · [MCP specification](https://modelcontextprotocol.io/specification/2026-07-28)

## Licensing and boundaries

Only proven MIT-licensed examples and shipped direct or transitive dependencies and assets. Preserve upstream notices and the source revision; do not copy items with unclear terms. Build-only and test-only tools are listed separately. Casebook is independent and not affiliated with Avalonia UI.

[MIT](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/LICENSE) · [Provenance rules](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/provenance.md) · [Build tools](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/build-tools.md) · [Roadmap](https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/project/roadmap.md)
