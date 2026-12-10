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


def document(lang, title, stylesheet, body):
    return (
        '<!doctype html>\n'
        f'<html lang="{lang}"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width, initial-scale=1">'
        f'<title>{escape(title)}</title><link rel="stylesheet" href="{stylesheet}?v={STYLESHEET_VERSION}"></head>'
        f'<body>{body}</body></html>\n'
    )


def header(lang, labels, home, english_url, german_url):
    def language_link(code, url, title):
        current = ' aria-current="page"' if code == lang else ""
        return (
            f'<a href="{url}" lang="{code}" hreflang="{code}" '
            f'aria-label="{title}"{current}>{title}</a>'
        )

    switch = language_link("en", english_url, "English") + " " + language_link("de", german_url, "Deutsch")
    current_label = "English" if lang == "en" else "Deutsch"
    return (
        f'<header><a class="brand" href="{home}">{BRAND}</a>'
        f'<details class="language-switch"><summary>{current_label}</summary>'
        f'<nav aria-label="{escape(labels["language_nav"])}">{switch}</nav></details></header>'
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
    case_links = "".join(
        f'<li><a href="{entry_prefix}{entry["path"]}/">{escape(entry["title"])}</a></li>'
        for entry in catalog["entries"]
    )
    case_list = f'<h2>{escape(catalog["browse"])}</h2><ul class="links">{case_links}</ul>'
    body = (
        header(lang, labels, home_url, english_url, german_url)
        + f'<main><h1>{label["title"]}</h1><p class="lead">{label["lead"]}</p>'
        f'{case_list}'
        f'<h2>{label["scope"]}</h2><section class="grid">{topics}</section>'
        f'<p>{label["state"]}</p><ul class="links">'
        f'<li><a href="{REPO}/blob/main/project/roadmap.md">{label["roadmap"]}</a></li>'
        f'<li><a href="{REPO}/issues">{label["issues"]}</a></li></ul></main>'
        f'<footer>{label["notice"]}</footer>'
    )
    return document(lang, f"{labels['title']} | {BRAND}", f"{prefix}style.css", body)


def case_page(lang, labels, catalog, entry):
    other = "de" if lang == "en" else "en"
    path = entry["path"]
    relative_home = "../../"
    parallel = f"../../../{other}/{path}/"
    english = "./" if lang == "en" else parallel
    german = "./" if lang == "de" else parallel
    cases = "".join(
        f'<li><a href="{relative_home}{other_entry["path"]}/">{escape(other_entry["title"])}</a></li>'
        for other_entry in catalog["entries"] if other_entry["id"] != entry["id"]
    )
    sections = "".join(f"<h2>{escape(title)}</h2><p>{escape(copy)}</p>" for title, copy in entry["sections"])
    sources = "".join(f'<li><a href="{escape(url)}">{escape(name)}</a></li>' for name, url in entry["sources"])
    snippet = escape((HERE / "content" / f'{entry["id"]}.txt').read_text(encoding="utf-8"))
    body = (
        header(lang, labels, relative_home, english, german)
        + f'<main class="reference"><p><a href="{relative_home}">{escape(catalog["back"])}</a></p>'
        f'<h1>{escape(entry["title"])}</h1><p class="lead">{escape(entry["intro"])}</p>{sections}'
        f'<h2>{escape(entry["sample"])}</h2><pre><code>{snippet}</code></pre>'
        f'<h2>{escape(catalog["verification"])}</h2><p>{escape(entry["verification"])}</p>'
        f'<h2>{escape(catalog["sources"])}</h2><ul>{sources}</ul>'
        f'<h2>{escape(catalog["related"])}</h2><ul>{cases}</ul></main>'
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
