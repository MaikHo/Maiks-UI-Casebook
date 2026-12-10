from argparse import ArgumentParser
from html import escape
from hashlib import sha256
import json
from pathlib import Path
import shutil
import re

from markdown_it import MarkdownIt
from pygments import highlight
from pygments.formatters import HtmlFormatter
from pygments.lexers import BashLexer, CSharpLexer, XmlLexer

HERE = Path(__file__).resolve().parent
REPO = "https://github.com/MaikHo/Maiks-UI-Casebook"
BRAND = "Maik’s UI Casebook"
PUBLIC_BASE = "https://maikho.github.io/Maiks-UI-Casebook/"
LANGUAGES = ("en", "de")
PROJECT_READMES = {"de": "README.md", "en": "README.en.md"}
LEXERS = {"csharp": CSharpLexer, "xml": XmlLexer, "sh": BashLexer}
CONTROL_GROUPS = {"button": "interaction", "listbox": "interaction", "templated-control": "templates"}
SAMPLES = {
    "layout": ("control-basics", ("LayoutView.axaml.cs", "LayoutView.axaml")),
    "binding": ("control-basics", ("NameViewModel.cs", "NameView.axaml.cs", "NameView.axaml")),
    "listbox": ("listbox-selection", ("Option.cs", "MainWindowViewModel.cs", "MainWindow.axaml.cs", "MainWindow.axaml")),
    "button": ("control-basics", ("SaveViewModel.cs", "SaveView.axaml.cs", "SaveView.axaml")),
    "property-system": ("control-basics", ("StatusBadge.cs", "PropertiesView.axaml.cs", "PropertiesView.axaml")),
    "templated-control": ("control-basics", ("ActionBadge.cs", "TemplateView.axaml.cs", "TemplateView.axaml")),
}


def example_sources(entry):
    project, files = SAMPLES[entry["id"]]
    if set(entry["part_notes"]) != set(files) or not all(note.strip() for note in entry["part_notes"].values()):
        raise ValueError(f'Every source block needs an explanation: {entry["id"]}')
    return [(name, "xml" if name.endswith(".axaml") else "csharp",
             (HERE.parent / "examples" / project / name).read_text(encoding="utf-8")) for name in files]


def code_example(label, syntax, code, explanation=""):
    note = f'<p>{escape(explanation)}</p>' if explanation else ""
    return (f'<figure class="code-example"><figcaption>{escape(label)}</figcaption>{note}'
            f'<pre><code>{color_code(code, syntax)}</code></pre></figure>')


def color_code(code, language, _attributes=""):
    lexer = LEXERS.get(language)
    if lexer is None:
        return escape(code)
    return highlight(code, lexer(stripnl=False, ensurenl=False), HtmlFormatter(nowrap=True, classprefix="tok-"))


MARKDOWN = MarkdownIt("commonmark", {"html": False, "highlight": color_code}).enable("table")
SHARE_VERSION = sha256((HERE / "share.js").read_bytes()).hexdigest()[:12]
COPY_VERSION = sha256((HERE / "code-copy.js").read_bytes()).hexdigest()[:12]
SEARCH_VERSION = sha256((HERE / "search.js").read_bytes()).hexdigest()[:12]
STYLESHEET_VERSION = sha256((HERE / "style.css").read_bytes()).hexdigest()[:12]
VERSION_INPUTS = (*sorted(path for path in (HERE / "content").iterdir() if path.is_file()), HERE / "strings.json", HERE / "style.css", HERE / "share.js", HERE / "search.js", HERE / "code-copy.js", *(HERE.parent / "examples" / project / name for project, files in SAMPLES.values() for name in files), HERE / "requirements.txt", Path(__file__), *(HERE.parent / name for name in PROJECT_READMES.values()), *sorted((HERE.parent / "assets").glob("casebook-flow-*.svg")))
SITE_VERSION = sha256("".join(sha256(path.read_bytes()).hexdigest() for path in VERSION_INPUTS).encode("ascii")).hexdigest()[:12]


def document(lang, title, stylesheet, body, *, search=False):
    assets = stylesheet.removesuffix("style.css")
    script = assets + "share.js"
    copy_script = f'<script src="{assets}code-copy.js?v={COPY_VERSION}" defer></script>'
    search_script = f'<script src="../../search.js?v={SEARCH_VERSION}" defer></script>' if search else ""
    return (
        '<!doctype html>\n'
        f'<html lang="{lang}"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width, initial-scale=1">'
        f'<title>{escape(title)}</title><link rel="stylesheet" href="{stylesheet}?v={STYLESHEET_VERSION}"></head>'
        f'<body>{body}<script src="{script}?v={SHARE_VERSION}" defer></script>{search_script}{copy_script}</body></html>\n'
    )


def current_release(href):
    path, separator, fragment = href.partition("#")
    return f"{path}?v={SITE_VERSION}{separator}{fragment}" if path else href


def header(lang, labels, home, english_url, german_url, page, *, search_href=None):
    code, target, title = ("de", german_url, "Deutsch") if lang == "en" else ("en", english_url, "English")
    canonical = escape(PUBLIC_BASE + page)
    search_href = search_href if search_href is not None else f"{home}search/"
    return (
        f'<header><a class="brand" href="{current_release(home)}">{BRAND}</a>'
        f'<div class="header-actions"><a class="search-link" href="{current_release(search_href)}"><svg aria-hidden="true" viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2"><circle cx="10.5" cy="10.5" r="6.5"/><path d="m16 16 4 4"/></svg>{escape(labels["search"])}</a><nav class="language-switch" aria-label="{escape(labels["language_nav"])}">'
        f'<a href="{current_release(target)}" lang="{code}" hreflang="{code}">{title}</a></nav>'
        f'<div class="share"><details class="share-details"'
        f' data-copied="{escape(labels["share_copied"])}" data-manual="{escape(labels["share_manual"])}">'
        f'<summary class="share-button">{escape(labels["share"])}</summary>'
        f'<div class="share-panel"><input class="share-url" aria-label="{escape(labels["share_url"])}"'
        f' value="{canonical}" readonly></div></details>'
        f'<span class="share-status" role="status"></span></div></div></header>'
    )


def language_page(lang, labels, catalog, *, at_root=False):
    prefix = "" if at_root else "../"
    english_url = "./" if at_root else "../"
    german_url = "./" if lang == "de" else f"{prefix}de/"
    home_url = english_url if lang == "en" else german_url
    entry_prefix = "en/" if at_root else ""
    label = {key: escape(value) for key, value in labels.items() if isinstance(value, str)}
    count = len(catalog["entries"])
    state = label["state"].format(count=count)
    topics = "".join(
        f"<article><h3>{escape(title)}</h3><p>{escape(body)}</p></article>"
        for title, body in labels["topics"]
    )
    navigation = catalog_navigation(catalog, entry_prefix, labels["project"])
    body = (
        header(lang, labels, home_url, english_url, german_url, "" if at_root else f"{lang}/", search_href=f"{entry_prefix}search/")
        + f'<div class="reference-layout">{navigation_panel(navigation, catalog["navigation"]["site_label"])}<div class="reading-surface">'
        f'<main class="reference"><h1>{label["title"]}</h1><p class="lead">{label["lead"]}</p>'
        f'<h2>{label["scope"]}</h2><section class="topic-list">{topics}</section>'
        f'<p>{state}</p><ul class="links">'
        f'<li><a href="{REPO}/blob/main/project/roadmap.md">{label["roadmap"]}</a></li>'
        f'<li><a href="{REPO}/issues">{label["issues"]}</a></li></ul></main></div></div>'
        f'<footer>{label["notice"]}</footer>'
    )
    return document(lang, f"{labels['title']} | {BRAND}", f"{prefix}style.css", body)


def catalog_navigation(catalog, relative_home, project_label, *, current_id=None, in_project=False):
    def item_link(entry):
        href = current_release(f'{relative_home}{entry["path"]}/')
        active = ' aria-current="page"' if entry["id"] == current_id else ""
        return f'<li><a href="{href}"{active}>{escape(entry["title"])}</a></li>'

    def group(title, items, *, active, css="topic-group"):
        if not items:
            return ""
        opened = " open" if active else ""
        return f'<details class="{css}"{opened}><summary>{escape(title)}</summary><ul>{items}</ul></details>'

    nav = catalog["navigation"]
    topics = []
    for category, title in nav["categories"].items():
        entries = [entry for entry in catalog["entries"] if entry["path"].split("/")[0] == category]
        if category == "controls":
            buckets = {group_id: [] for group_id in nav["control_groups"]}
            for entry in entries:
                group_id = CONTROL_GROUPS.get(entry["id"], "other")
                buckets[group_id].append(entry)
            links = "".join(
                f'<li>{group(nav["control_groups"][group_id], "".join(map(item_link, bucket)), active=any(e["id"] == current_id for e in bucket), css="topic-subgroup")}</li>'
                for group_id, bucket in buckets.items() if bucket
            )
        else:
            links = "".join(map(item_link, entries))
        topics.append(group(title, links, active=any(e["id"] == current_id for e in entries)))
    project_link = f'{relative_home}project/'
    current = ' aria-current="page"' if in_project else ""
    project = f'<p class="project-link"><a href="{current_release(project_link)}"{current}>{escape(project_label)}</a></p>'
    return f'<nav aria-label="{escape(nav["site_label"])}">{project}{"".join(topics)}</nav>'


def navigation_panel(navigation, label):
    return (
        f'<aside class="article-sidebar">{navigation}</aside>'
        f'<details class="article-menu" open><summary>{escape(label)}</summary>{navigation}</details>'
    )


def article_outline(title, outline):
    items = "".join(f'<li><a href="#{anchor}">{escape(text)}</a></li>' for anchor, text in outline)
    return (
        f'<aside class="article-outline"><details open><summary>{escape(title)}</summary>'
        f'<nav aria-label="{escape(title)}"><ol>{items}</ol></nav></details></aside>'
    )


def case_page(lang, labels, catalog, entry):
    other = "de" if lang == "en" else "en"
    path = entry["path"]
    relative_home = "../../"
    parallel = f"../../../{other}/{path}/"
    english = "./" if lang == "en" else parallel
    german = "./" if lang == "de" else parallel
    outline = [(anchor, title) for anchor, title, _ in entry["sections"]]
    outline.extend([("example", entry["sample"]), ("verification", catalog["verification"]), ("sources", catalog["sources"])])
    navigation = catalog_navigation(catalog, relative_home, labels["project"], current_id=entry["id"])
    outline_panel = article_outline(catalog["navigation"]["on_page"], outline)
    sections = "".join(
        f'<h2 id="{anchor}">{escape(title)}</h2><p>{escape(copy)}</p>'
        for anchor, title, copy in entry["sections"]
    )
    sources = "".join(f'<li><a href="{escape(url)}">{escape(name)}</a></li>' for name, url in entry["sources"])
    sample = "".join(code_example(name, syntax, code, entry.get("part_notes", {}).get(name, ""))
                     for name, syntax, code in example_sources(entry))
    project, _ = SAMPLES[entry["id"]]
    guide = "README.de.md" if lang == "de" else "README.md"
    sample += (f'<p><a href="{REPO}/blob/main/examples/{project}/{guide}">'
               f'{escape(entry["sample_project"])}</a></p>')
    body = (
        header(lang, labels, relative_home, english, german, f"{lang}/{path}/")
        + f'<div class="reference-layout">{navigation_panel(navigation, catalog["navigation"]["site_label"])}<div class="reading-surface has-outline">'
        f'<main class="reference"><p><a href="{current_release(relative_home)}">{escape(catalog["back"])}</a></p>'
        f'<h1>{escape(entry["title"])}</h1><p class="lead">{escape(entry["intro"])}</p>{sections}'
        f'<h2 id="example">{escape(entry["sample"])}</h2>{sample}'
        f'<h2 id="verification">{escape(catalog["verification"])}</h2><p>{escape(entry["verification"])}</p>'
        f'<h2 id="sources">{escape(catalog["sources"])}</h2><ul>{sources}</ul></main>{outline_panel}</div></div>'
        f'<footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{entry["title"]} | {BRAND}', "../../../style.css", body)


def render_readme(lang, text):
    other = "de" if lang == "en" else "en"
    tokens = MARKDOWN.parse(text)
    seen = set()
    outline = []
    for index, token in enumerate(tokens):
        if token.type == "heading_open" and token.tag in ("h2", "h3"):
            title = tokens[index + 1].content
            slug = re.sub(r"[^\w-]+", "-", title.lower()).strip("-") or "section"
            base, count = slug, 2
            while slug in seen:
                slug = f"{base}-{count}"
                count += 1
            seen.add(slug)
            token.attrSet("id", slug)
            outline.append((slug, title))
        for child in token.children or ():
            if child.type == "link_open" and child.attrGet("href") == PROJECT_READMES[other]:
                child.attrSet("href", current_release(f"../../{other}/project/"))
    return MARKDOWN.renderer.render(tokens, MARKDOWN.options, {}), outline


def project_page(lang, labels, catalog):
    other = "de" if lang == "en" else "en"
    text = (HERE.parent / PROJECT_READMES[lang]).read_text(encoding="utf-8")
    main, outline = render_readme(lang, text)
    parallel = f"../../{other}/project/"
    english, german = ("./", parallel) if lang == "en" else (parallel, "./")
    nav = catalog_navigation(catalog, "../", labels["project"], in_project=True)
    body = (
        header(lang, labels, "../", english, german, f"{lang}/project/")
        + f'<div class="reference-layout">{navigation_panel(nav, catalog["navigation"]["site_label"])}<div class="reading-surface has-outline">'
        f'<main class="reference project-guide">{main}</main>'
        f'{article_outline(catalog["navigation"]["on_page"], outline)}</div></div>'
        f'<footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{labels["project"]} | {BRAND}', "../../style.css", body)


def search_page(lang, labels, catalog):
    other = "de" if lang == "en" else "en"
    alternate = f"../../{other}/search/"
    english, german = ("./", alternate) if lang == "en" else (alternate, "./")
    rows = []
    for entry in catalog["entries"]:
        snippet = " ".join(code for _, _, code in example_sources(entry))
        detail = " ".join(text for _, title, copy in entry["sections"] for text in (title, copy))
        content = " ".join((entry["id"], entry["intro"], detail, snippet))
        rows.append((entry["title"], entry["intro"], f'../{entry["path"]}/', content))
    readme = (HERE.parent / PROJECT_READMES[lang]).read_text(encoding="utf-8")
    rows.append((labels["project"], "", "../project/", readme))
    items = "".join(
        f'<li data-search-text="{escape(content)}"><a href="{current_release(href)}">{escape(title)}</a>'
        + (f'<p>{escape(intro)}</p>' if intro else "") + "</li>"
        for title, intro, href, content in rows
    )
    nav = catalog_navigation(catalog, "../", labels["project"])
    body = (
        header(lang, labels, "../", english, german, f"{lang}/search/", search_href="./")
        + f'<div class="reference-layout">{navigation_panel(nav, catalog["navigation"]["site_label"])}'
        f'<div class="reading-surface"><main class="reference"><h1>{escape(labels["search"])}</h1>'
        f'<div data-search-form hidden><label for="casebook-query">{escape(labels["search_label"])}</label>'
        '<input id="casebook-query" type="search" maxlength="160" autocomplete="off">'
        f'<p data-search-empty role="status" hidden>{escape(labels["search_empty"])}</p></div>'
        f'<ul class="search-results">{items}</ul></main></div></div><footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{labels["search"]} | {BRAND}', "../../style.css", body, search=True)


def build(output):
    if output.exists() and (not output.is_dir() or any(output.iterdir())):
        raise ValueError(f"Output directory must be empty: {output}")
    labels = json.loads((HERE / "strings.json").read_text(encoding="utf-8"))
    catalogs = {lang: json.loads((HERE / "content" / f"{lang}.json").read_text(encoding="utf-8")) for lang in LANGUAGES}
    output.mkdir(parents=True, exist_ok=True)
    (output / "index.html").write_text(language_page("en", labels["en"], catalogs["en"], at_root=True), encoding="utf-8")
    for lang in LANGUAGES:
        target = output / lang
        target.mkdir()
        (target / "index.html").write_text(language_page(lang, labels[lang], catalogs[lang]), encoding="utf-8")
        search = target / "search"
        search.mkdir()
        (search / "index.html").write_text(search_page(lang, labels[lang], catalogs[lang]), encoding="utf-8")
        project = target / "project"
        (project / "assets").mkdir(parents=True)
        (project / "index.html").write_text(project_page(lang, labels[lang], catalogs[lang]), encoding="utf-8")
        asset = f"casebook-flow-{lang}.svg"
        shutil.copyfile(HERE.parent / "assets" / asset, project / "assets" / asset)
        for entry in catalogs[lang]["entries"]:
            page = target / entry["path"] / "index.html"
            page.parent.mkdir(parents=True)
            page.write_text(case_page(lang, labels[lang], catalogs[lang], entry), encoding="utf-8")
    (output / "schema").mkdir()
    shutil.copyfile(HERE.parent / "catalog/entry-v1.schema.json", output / "schema/entry-v1.json")
    shutil.copyfile(HERE.parent / "LICENSE", output / "LICENSE")
    shutil.copyfile(HERE / "style.css", output / "style.css")
    shutil.copyfile(HERE / "share.js", output / "share.js")
    shutil.copyfile(HERE / "search.js", output / "search.js")
    shutil.copyfile(HERE / "code-copy.js", output / "code-copy.js")


if __name__ == "__main__":
    parser = ArgumentParser()
    parser.add_argument("--output", type=Path, required=True)
    build(parser.parse_args().output)
