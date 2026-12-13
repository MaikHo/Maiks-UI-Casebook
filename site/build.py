from argparse import ArgumentParser
from html import escape
from hashlib import sha256
import json
from os import environ
from pathlib import Path
import shutil
import re

from markdown_it import MarkdownIt
from content import load_catalogs
from catalog_export import render_catalog
from control_inventory import EXPORT as INVENTORY_EXPORT, INPUT as INVENTORY_INPUT, LABELS as INVENTORY_LABELS
from control_inventory import read_inventory, render_inventory
from pygments import highlight
from pygments.formatters import HtmlFormatter
from pygments.lexers import BashLexer, CSharpLexer, XmlLexer

HERE = Path(__file__).resolve().parent
REPO = "https://github.com/MaikHo/Maiks-UI-Casebook"
BRAND = "Maik’s UI Casebook"
PUBLIC_BASE = "https://maikho.github.io/Maiks-UI-Casebook/"
LANGUAGES = ("en", "de")
PROJECT_READMES = {"de": "README.md", "en": "README.en.md"}
SOFTWARE_GUIDES = {lang: f"docs/{lang}/software.md" for lang in LANGUAGES}
LEXERS = {"csharp": CSharpLexer, "xml": XmlLexer, "sh": BashLexer}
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
LABELS = json.loads((HERE / "strings.json").read_text(encoding="utf-8"))
CATALOGS, ARTICLE_INPUTS = load_catalogs(HERE.parent, LABELS, MARKDOWN, code_example, REPO)
VERSION_INPUTS = (*ARTICLE_INPUTS, HERE / "strings.json", HERE / "style.css", HERE / "share.js",
                  HERE / "search.js", HERE / "code-copy.js", HERE / "requirements.txt", Path(__file__),
                  HERE / "content.py", HERE / "code_includes.py", HERE / "control_inventory.py", HERE.parent / INVENTORY_INPUT, *(HERE.parent / name for name in PROJECT_READMES.values()),
                  *(HERE.parent / name for name in SOFTWARE_GUIDES.values()),
                  *sorted((HERE.parent / "assets").glob("casebook-flow-*.svg")))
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
    navigation = catalog_navigation(catalog, entry_prefix, labels["project"], labels["software"])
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


def catalog_navigation(catalog, relative_home, project_label, software_label, *, current_id=None, in_project=False, in_inventory=False, in_software=False):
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
                group_id = entry["group"]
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
    inventory_href = current_release(f"{relative_home}inventory/")
    inventory_active = ' aria-current="page"' if in_inventory else ""
    inventory = f'<p class="project-link"><a href="{inventory_href}"{inventory_active}>{escape(nav["inventory"])}</a></p>'
    software_href = current_release(f"{relative_home}software/")
    software_active = ' aria-current="page"' if in_software else ""
    software = f'<p class="project-link"><a href="{software_href}"{software_active}>{escape(software_label)}</a></p>'
    return f'<nav aria-label="{escape(nav["site_label"])}">{project}{inventory}{software}{"".join(topics)}</nav>'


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
    navigation = catalog_navigation(catalog, relative_home, labels["project"], labels["software"], current_id=entry["id"])
    outline_panel = article_outline(catalog["navigation"]["on_page"], entry["outline"])
    body = (
        header(lang, labels, relative_home, english, german, f"{lang}/{path}/")
        + f'<div class="reference-layout">{navigation_panel(navigation, catalog["navigation"]["site_label"])}<div class="reading-surface has-outline">'
        f'<main class="reference"><p><a href="{current_release(relative_home)}">{escape(catalog["back"])}</a></p>'
        f'{entry["html"]}</main>{outline_panel}</div></div>'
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
    nav = catalog_navigation(catalog, "../", labels["project"], labels["software"], in_project=True)
    body = (
        header(lang, labels, "../", english, german, f"{lang}/project/")
        + f'<div class="reference-layout">{navigation_panel(nav, catalog["navigation"]["site_label"])}<div class="reading-surface has-outline">'
        f'<main class="reference project-guide">{main}</main>'
        f'{article_outline(catalog["navigation"]["on_page"], outline)}</div></div>'
        f'<footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{labels["project"]} | {BRAND}', "../../style.css", body)


def software_page(lang, labels, catalog):
    other = "de" if lang == "en" else "en"
    alternate = f"../../{other}/software/"
    english, german = ("./", alternate) if lang == "en" else (alternate, "./")
    text = (HERE.parent / SOFTWARE_GUIDES[lang]).read_text(encoding="utf-8")
    main, outline = render_readme(lang, text)
    nav = catalog_navigation(catalog, "../", labels["project"], labels["software"], in_software=True)
    body = (
        header(lang, labels, "../", english, german, f"{lang}/software/")
        + f'<div class="reference-layout">{navigation_panel(nav, catalog["navigation"]["site_label"])}<div class="reading-surface has-outline">'
        f'<main class="reference project-guide">{main}</main>'
        f'{article_outline(labels["software_contents"], outline)}</div></div>'
        f'<footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{labels["software"]} | {BRAND}', "../../style.css", body)


def search_page(lang, labels, catalog):
    other = "de" if lang == "en" else "en"
    alternate = f"../../{other}/search/"
    english, german = ("./", alternate) if lang == "en" else (alternate, "./")
    rows = []
    for entry in catalog["entries"]:
        snippet = " ".join(code for _, _, code in entry["snippets"])
        detail = entry["search_detail"]
        content = " ".join((entry["id"], entry["intro"], detail, snippet))
        rows.append((entry["title"], entry["intro"], f'../{entry["path"]}/', content))
    readme = (HERE.parent / PROJECT_READMES[lang]).read_text(encoding="utf-8")
    rows.append((labels["project"], "", "../project/", readme))
    software = (HERE.parent / SOFTWARE_GUIDES[lang]).read_text(encoding="utf-8")
    rows.append((labels["software"], "", "../software/", software))
    items = "".join(
        f'<li data-search-text="{escape(content)}"><a href="{current_release(href)}">{escape(title)}</a>'
        + (f'<p>{escape(intro)}</p>' if intro else "") + "</li>"
        for title, intro, href, content in rows
    )
    nav = catalog_navigation(catalog, "../", labels["project"], labels["software"])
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



def inventory_page(lang, labels, catalog, data):
    other = "de" if lang == "en" else "en"
    alternate = f"../../{other}/inventory/"
    english, german = ("./", alternate) if lang == "en" else (alternate, "./")
    nav = catalog_navigation(catalog, "../", labels["project"], labels["software"], in_inventory=True)
    body = (header(lang, labels, "../", english, german, f"{lang}/inventory/")
            + f'<div class="reference-layout">{navigation_panel(nav, catalog["navigation"]["site_label"])}'
            f'<div class="reading-surface"><main class="reference project-guide">{render_inventory(data, lang)}</main>'
            f'</div></div><footer>{escape(labels["notice"])}</footer>')
    return document(lang, f'{INVENTORY_LABELS[lang]["title"]} | {BRAND}', "../../style.css", body)


def build(output, *, revision=None):
    if output.exists() and (not output.is_dir() or any(output.iterdir())):
        raise ValueError(f"Output directory must be empty: {output}")
    labels, catalogs = LABELS, CATALOGS
    published_index = render_catalog(catalogs, HERE.parent, REPO, revision)
    inventory = read_inventory(HERE.parent, catalogs)
    output.mkdir(parents=True, exist_ok=True)
    (output / "catalog").mkdir()
    (output / "catalog/index-v1.json").write_text(published_index, encoding="utf-8")
    (output / "catalog" / INVENTORY_EXPORT).write_text(json.dumps(inventory, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")
    (output / "index.html").write_text(language_page("en", labels["en"], catalogs["en"], at_root=True), encoding="utf-8")
    for lang in LANGUAGES:
        target = output / lang
        target.mkdir()
        (target / "index.html").write_text(language_page(lang, labels[lang], catalogs[lang]), encoding="utf-8")
        software = target / "software"
        software.mkdir()
        (software / "index.html").write_text(software_page(lang, labels[lang], catalogs[lang]), encoding="utf-8")
        inventory_dir = target / "inventory"
        inventory_dir.mkdir()
        (inventory_dir / "index.html").write_text(inventory_page(lang, labels[lang], catalogs[lang], inventory), encoding="utf-8")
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
    parser.add_argument("--revision", default=environ.get("GITHUB_SHA"))
    args = parser.parse_args()
    build(args.output, revision=args.revision)
