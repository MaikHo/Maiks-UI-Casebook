from argparse import ArgumentParser
from html import escape
from hashlib import sha256
import json
from pathlib import Path
import shutil

HERE = Path(__file__).resolve().parent
REPO = "https://github.com/MaikHo/Maiks-UI-Casebook"
BRAND = "Maik’s UI Casebook"
LANGUAGES = ("en", "de")
STYLESHEET_VERSION = sha256((HERE / "style.css").read_bytes()).hexdigest()[:12]
VERSION_INPUTS = (*sorted(path for path in (HERE / "content").iterdir() if path.is_file()), HERE / "strings.json", HERE / "style.css", Path(__file__))
SITE_VERSION = sha256("".join(sha256(path.read_bytes()).hexdigest() for path in VERSION_INPUTS).encode("ascii")).hexdigest()[:12]


def document(lang, title, stylesheet, body):
    return (
        '<!doctype html>\n'
        f'<html lang="{lang}"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width, initial-scale=1">'
        f'<title>{escape(title)}</title><link rel="stylesheet" href="{stylesheet}?v={STYLESHEET_VERSION}"></head>'
        f'<body>{body}</body></html>\n'
    )


def header(lang, labels, home, english_url, german_url):
    code, target, title = ("de", german_url, "Deutsch") if lang == "en" else ("en", english_url, "English")
    return (
        f'<header><a class="brand" href="{home}">{BRAND}</a>'
        f'<nav class="language-switch" aria-label="{escape(labels["language_nav"])}">'
        f'<a href="{target}?v={SITE_VERSION}" lang="{code}" hreflang="{code}">{title}</a></nav></header>'
    )


def language_page(lang, labels, catalog, *, at_root=False):
    prefix = "" if at_root else "../"
    english_url = "./" if at_root else "../"
    german_url = "./" if lang == "de" else f"{prefix}de/"
    home_url = english_url if lang == "en" else german_url
    entry_prefix = "en/" if at_root else ""
    label = {key: escape(value) for key, value in labels.items() if isinstance(value, str)}
    topics = "".join(
        f"<article><h3>{escape(title)}</h3><p>{escape(body)}</p></article>"
        for title, body in labels["topics"]
    )
    navigation = catalog_navigation(catalog, entry_prefix)
    body = (
        header(lang, labels, home_url, english_url, german_url)
        + f'<div class="reference-layout">{navigation_panel(navigation, catalog["navigation"]["site_label"])}'
        f'<main class="reference"><h1>{label["title"]}</h1><p class="lead">{label["lead"]}</p>'
        f'<h2>{label["scope"]}</h2><section class="grid">{topics}</section>'
        f'<p>{label["state"]}</p><ul class="links">'
        f'<li><a href="{REPO}/blob/main/project/roadmap.md">{label["roadmap"]}</a></li>'
        f'<li><a href="{REPO}/issues">{label["issues"]}</a></li></ul></main></div>'
        f'<footer>{label["notice"]}</footer>'
    )
    return document(lang, f"{labels['title']} | {BRAND}", f"{prefix}style.css", body)


def catalog_navigation(catalog, relative_home, *, current_id=None):
    def group(title, links):
        active_attr = ' aria-current="page"'
        items = "".join(
            f'<li><a href="{href}"{active_attr if current else ""}>{escape(text)}</a></li>'
            for href, text, current in links
        )
        return f'<h2>{escape(title)}</h2><ul>{items}</ul>' if items else ""

    nav = catalog["navigation"]
    topics = "".join(
        group(title, [
            (f'{relative_home}{other["path"]}/', other["title"], other["id"] == current_id)
            for other in catalog["entries"] if other["path"].split("/")[0] == category
        ])
        for category, title in nav["categories"].items()
    )
    examples = group(nav["examples"], [
        (f'{relative_home}{other["path"]}/#example', other["title"], False)
        for other in catalog["entries"]
    ])
    return f'<nav aria-label="{escape(nav["site_label"])}">{topics}{examples}</nav>'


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
    navigation = catalog_navigation(catalog, relative_home, current_id=entry["id"])
    outline_panel = article_outline(catalog["navigation"]["on_page"], outline)
    sections = "".join(
        f'<h2 id="{anchor}">{escape(title)}</h2><p>{escape(copy)}</p>'
        for anchor, title, copy in entry["sections"]
    )
    sources = "".join(f'<li><a href="{escape(url)}">{escape(name)}</a></li>' for name, url in entry["sources"])
    snippet = escape((HERE / "content" / f'{entry["id"]}.txt').read_text(encoding="utf-8"))
    body = (
        header(lang, labels, relative_home, english, german)
        + f'<div class="reference-layout has-outline">{navigation_panel(navigation, catalog["navigation"]["site_label"])}'
        f'<main class="reference"><p><a href="{relative_home}">{escape(catalog["back"])}</a></p>'
        f'<h1>{escape(entry["title"])}</h1><p class="lead">{escape(entry["intro"])}</p>{sections}'
        f'<h2 id="example">{escape(entry["sample"])}</h2><pre><code>{snippet}</code></pre>'
        f'<h2 id="verification">{escape(catalog["verification"])}</h2><p>{escape(entry["verification"])}</p>'
        f'<h2 id="sources">{escape(catalog["sources"])}</h2><ul>{sources}</ul></main>{outline_panel}</div>'
        f'<footer>{escape(labels["notice"])}</footer>'
    )
    return document(lang, f'{entry["title"]} | {BRAND}', "../../../style.css", body)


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
        for entry in catalogs[lang]["entries"]:
            page = target / entry["path"] / "index.html"
            page.parent.mkdir(parents=True)
            page.write_text(case_page(lang, labels[lang], catalogs[lang], entry), encoding="utf-8")
    (output / "schema").mkdir()
    shutil.copyfile(HERE.parent / "catalog/entry-v1.schema.json", output / "schema/entry-v1.json")
    shutil.copyfile(HERE.parent / "LICENSE", output / "LICENSE")
    shutil.copyfile(HERE / "style.css", output / "style.css")


if __name__ == "__main__":
    parser = ArgumentParser()
    parser.add_argument("--output", type=Path, required=True)
    build(parser.parse_args().output)
