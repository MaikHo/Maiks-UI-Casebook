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


def language_page(lang, labels):
    other = "de" if lang == "en" else "en"
    label = {key: escape(value) for key, value in labels.items() if isinstance(value, str)}
    topics = "".join(
        f"<article><h3>{escape(title)}</h3><p>{escape(body)}</p></article>"
        for title, body in labels["topics"]
    )
    body = (
        f'<header><a href="../">{BRAND}</a>'
        f'<a href="../{other}/" lang="{other}" hreflang="{other}">{label["other"]}</a></header>'
        f'<main><h1>{label["title"]}</h1><p class="lead">{label["lead"]}</p>'
        f'<h2>{label["scope"]}</h2><section class="grid">{topics}</section>'
        f'<p>{label["state"]}</p><ul class="links">'
        f'<li><a href="{REPO}/blob/main/project/roadmap.md">{label["roadmap"]}</a></li>'
        f'<li><a href="{REPO}/issues">{label["issues"]}</a></li></ul></main>'
        f'<footer>{label["notice"]}</footer>'
    )
    return document(lang, f"{labels['title']} | {BRAND}", "../style.css", body)


def build(output):
    if output.exists() and (not output.is_dir() or any(output.iterdir())):
        raise ValueError(f"Output directory must be empty: {output}")
    labels = json.loads((HERE / "strings.json").read_text(encoding="utf-8"))
    output.mkdir(parents=True, exist_ok=True)
    (output / "index.html").write_text(document(
        "en", BRAND, "style.css",
        f'<main><h1>{BRAND}</h1><ul class="links">'
        '<li><a href="en/" lang="en" hreflang="en">English</a></li>'
        '<li><a href="de/" lang="de" hreflang="de">Deutsch</a></li>'
        '</ul></main>'
    ), encoding="utf-8")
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
