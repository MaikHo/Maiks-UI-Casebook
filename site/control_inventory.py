"""Publish the pinned controls inventory separately from the article catalog."""
from html import escape
import json
from pathlib import Path
import re

VERSION = "12.2.1"
EXPORT = f"controls-{VERSION}.json"
INPUT = Path("inventory") / EXPORT
UPSTREAM = "https://github.com/AvaloniaUI/Avalonia"

LABELS = {
    "de": {
        "title": "Avalonia-Control-Inventar",
        "intro": "Auswahl öffentlicher Typen aus Avalonia.Controls, geprüft am Quellstand 12.2.1. Die Liste zeigt keine vollständige API. Eine Quelle macht einen Typ auffindbar, belegt aber weder einen Fachartikel noch einen Test.",
        "groups": {"base": "Basis und Fenster", "input": "Eingabe", "data": "Daten und Auswahl", "display": "Anzeige",
                   "layout": "Layout und Container", "overlay": "Menüs und Überlagerungen"},
        "columns": ("Typ", "Namespace und Basisklasse", "Stand", "Quelle"),
        "states": {"inventoried": "Inventarisiert", "documented": "Dokumentiert", "tested": "Beispiel geprüft"},
        "source": "Deklaration", "abstract": "abstrakt", "article": "Zum Artikel", "json": "JSON-Inventar",
        "bounds": "Interne Implementierungstypen, separate Pakete wie DataGrid und kommerzielle Controls wie TreeDataGrid sind nicht Teil dieses Kerninventars. Auch öffentliche Typen können fehlen. „Beispiel geprüft“ bezeichnet die am Artikel verlinkten Tests und keine Freigabe sämtlicher Eigenschaften oder Plattformen.",
        "package": "NuGet-Paket",
    },
    "en": {
        "title": "Avalonia control inventory",
        "intro": "A selection of public Avalonia.Controls types checked against source release 12.2.1. This is not a complete API list. A source link identifies a type, but does not prove that a case study or a test exists.",
        "groups": {"base": "Base types and windows", "input": "Input", "data": "Data and selection", "display": "Display",
                   "layout": "Layout and containers", "overlay": "Menus and overlays"},
        "columns": ("Type", "Namespace and base class", "Status", "Source"),
        "states": {"inventoried": "Inventoried", "documented": "Documented", "tested": "Example tested"},
        "source": "Declaration", "abstract": "abstract", "article": "Read the article", "json": "JSON inventory",
        "bounds": "Internal implementation types, separate packages such as DataGrid, and commercial controls such as TreeDataGrid are outside this core inventory. Other public types may also be absent. “Example tested” refers to the checks linked from the article, not coverage of every property or platform.",
        "package": "NuGet package",
    },
}


def read_inventory(root, catalogs):
    data = json.loads((root / INPUT).read_text(encoding="utf-8"))
    revision = data["sourceCommit"]
    if data["version"] != VERSION or not re.fullmatch(r"[a-f0-9]{40}", revision):
        raise ValueError("Invalid inventory version or pinned source commit")
    articles = {}
    for entry in catalogs["en"]["entries"]:
        for symbol in entry["catalog"]["symbols"]:
            identity = (symbol["namespace"], symbol["name"])
            if entry["catalog"]["kind"] != "control-reference":
                continue
            if identity in articles:
                raise ValueError(f"Duplicate control reference: {identity}")
            articles[identity] = entry
    seen = set()
    for row in data["types"]:
        identity = (row["namespace"], row["name"])
        if (identity in seen or row["group"] not in LABELS["en"]["groups"] or
                not re.fullmatch(r"src/Avalonia\.Controls/(?:[A-Za-z0-9_.-]+/)*[A-Za-z0-9_.-]+\.cs", row["sourcePath"]) or
                ".." in row["sourcePath"].split("/") or type(row["declarationLine"]) is not int or row["declarationLine"] < 1):
            raise ValueError(f"Duplicate or invalid control record: {identity}")
        seen.add(identity)
        entry = articles.get(identity)
        row["status"] = "inventoried"
        row["sourceUrl"] = f'{UPSTREAM}/blob/{revision}/{row["sourcePath"]}#L{row["declarationLine"]}'
        if entry:
            row["status"] = "documented"
            row["articles"] = {lang: f'{lang}/{entry["path"]}/' for lang in ("de", "en")}
            proof = entry["catalog"]["verification"]
            if (entry["catalog"]["versions"].get("avalonia") == VERSION and proof["evidence"]
                    and proof["status"] in {"test-verified", "runtime-verified"}):
                row["status"] = "tested"
                row["evidence"] = proof["evidence"]
    return data


def render_inventory(data, lang):
    labels = LABELS[lang]
    groups = []
    column_heads = "".join(f'<th scope="col">{escape(title)}</th>' for title in labels["columns"])
    for key, title in labels["groups"].items():
        rows = []
        for row in (r for r in data["types"] if r["group"] == key):
            about = f'<code>{escape(row["name"])}</code>'
            if row["abstract"]:
                about += f' <small>{labels["abstract"]}</small>'
            status = escape(labels["states"][row["status"]])
            if "articles" in row:
                route = row["articles"][lang].split("/", 1)[1]
                status += f'<br><a href="../{escape(route)}">{labels["article"]}</a>'
            rows.append(
                f'<tr><th scope="row">{about}</th><td><code>{escape(row["namespace"])}</code><br>'
                f'<code>{escape(row["baseType"])}</code></td><td>{status}</td>'
                f'<td><a href="{escape(row["sourceUrl"])}">{labels["source"]}</a></td></tr>')
        if rows:
            groups.append(f'<section><h2 id="{key}">{escape(title)}</h2><table><thead><tr>{column_heads}</tr></thead>'
                          f'<tbody>{"".join(rows)}</tbody></table></section>')
    counts = " · ".join(f'{escape(title)}: {sum(row["status"] == key for row in data["types"])}'
                        for key, title in labels["states"].items())
    return (f'<h1>{labels["title"]}</h1><p class="lead">{labels["intro"]}</p>'
            f'<p>{labels["package"]}: <code>{escape(data["package"])} {VERSION}</code> · '
            f'<code>{escape(data["assembly"])}</code> · <a href="../../catalog/{EXPORT}">{labels["json"]}</a></p>'
            f'<p>{labels["bounds"]}</p><p>{counts}</p>{"".join(groups)}')
