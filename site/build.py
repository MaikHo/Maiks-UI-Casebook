from argparse import ArgumentParser
from html import escape
import json
from pathlib import Path
import shutil

HERE = Path(__file__).resolve().parent
REPO = "https://github.com/MaikHo/Maiks-UI-Casebook"
BRAND = "Maik’s UI Casebook"
LANGUAGES = ("en", "de")


def document(lang, title, stylesheet, body):
    return (
        '<!doctype html>\n'
        f'<html lang="{lang}"><head><meta charset="utf-8">'
        '<meta name="viewport" content="width=device-width, initial-scale=1">'
        f'<title>{escape(title)}</title><link rel="stylesheet" href="{stylesheet}"></head>'
        f'<body>{body}</body></html>\n'
    )


def language_page(lang, labels, *, at_root=False):
    prefix = "" if at_root else "../"
    english_url = "./" if at_root else "../"
    german_url = "./" if lang == "de" else f"{prefix}de/"
    home_url = english_url if lang == "en" else german_url
    label = {key: escape(value) for key, value in labels.items() if isinstance(value, str)}
    topics = "".join(
        f"<article><h3>{escape(title)}</h3><p>{escape(body)}</p></article>"
        for title, body in labels["topics"]
    )
    def language_link(code, url, title):
        current = ' aria-current="page"' if code == lang else ""
        return (
            f'<a href="{url}" lang="{code}" hreflang="{code}" '
            f'aria-label="{title}"{current}>{code.upper()}</a>'
        )

    switch = language_link("en", english_url, "English") + language_link("de", german_url, "Deutsch")
    body = (
        f'<header><a class="brand" href="{home_url}">{BRAND}</a>'
        f'<nav class="language-switch" aria-label="{label["language_nav"]}">{switch}</nav></header>'
        f'<main><h1>{label["title"]}</h1><p class="lead">{label["lead"]}</p>'
        f'<h2>{label["scope"]}</h2><section class="grid">{topics}</section>'
        f'<p>{label["state"]}</p><ul class="links">'
        f'<li><a href="{REPO}/blob/main/project/roadmap.md">{label["roadmap"]}</a></li>'
        f'<li><a href="{REPO}/issues">{label["issues"]}</a></li></ul></main>'
        f'<footer>{label["notice"]}</footer>'
    )
    return document(lang, f"{labels['title']} | {BRAND}", f"{prefix}style.css", body)


def build(output):
    if output.exists() and (not output.is_dir() or any(output.iterdir())):
        raise ValueError(f"Output directory must be empty: {output}")
    labels = json.loads((HERE / "strings.json").read_text(encoding="utf-8"))
    output.mkdir(parents=True, exist_ok=True)
    (output / "index.html").write_text(language_page("en", labels["en"], at_root=True), encoding="utf-8")
    for lang in LANGUAGES:
        target = output / lang
        target.mkdir()
        (target / "index.html").write_text(language_page(lang, labels[lang]), encoding="utf-8")
    (output / "schema").mkdir()
    shutil.copyfile(HERE.parent / "catalog/entry-v1.schema.json", output / "schema/entry-v1.json")
    shutil.copyfile(HERE.parent / "LICENSE", output / "LICENSE")
    shutil.copyfile(HERE / "style.css", output / "style.css")


if __name__ == "__main__":
    parser = ArgumentParser()
    parser.add_argument("--output", type=Path, required=True)
    build(parser.parse_args().output)
