"""Offline search of a locally saved Casebook v1 catalog."""
import argparse
import json
from pathlib import Path


def select(entries, lang, query="", **filters):
    words = query.casefold().split()
    matches = []
    for entry in sorted(entries, key=lambda row: row["id"]):
        if entry["schemaVersion"] != 1:
            raise ValueError("Unsupported Casebook catalog version")
        localized = entry["translations"][lang]
        symbols = entry["symbols"]
        versions = entry["versions"]
        values = {
            "id": [entry["id"]],
            "kind": [entry["kind"]],
            "namespace": [s["namespace"] for s in symbols],
            "base": [s["baseType"] for s in symbols if "baseType" in s],
            "avalonia": [versions.get("avalonia", "")],
            "dotnet": [versions.get("dotnet", "")],
            "license": [entry["license"]],
            "verification": [entry["verification"]["status"]],
        }
        if any(value is not None and value.casefold() not in {x.casefold() for x in values[name]}
               for name, value in filters.items()):
            continue
        terms = [entry["id"], localized["title"], *entry["tags"], *entry["categories"],
                 *(value for symbol in symbols for value in symbol.values()), *entry["files"]]
        haystack = " ".join(terms).casefold()
        if all(word in haystack for word in words):
            matches.append(entry)
    return matches


def main():
    parser = argparse.ArgumentParser(description="Search the Casebook v1 JSON catalog locally.")
    parser.add_argument("query", nargs="?", default="")
    parser.add_argument("--catalog", type=Path, default=Path("site/dist/catalog/index-v1.json"))
    parser.add_argument("--lang", choices=("de", "en"), default="en")
    parser.add_argument("--format", choices=("text", "json"), default="text")
    for option in ("id", "kind", "namespace", "base", "avalonia", "dotnet", "license", "verification"):
        parser.add_argument("--" + option, metavar="VALUE")
    args = vars(parser.parse_args())
    source, lang, fmt, query = (args.pop(field) for field in ("catalog", "lang", "format", "query"))
    try:
        index = json.loads(source.read_text(encoding="utf-8"))
        if not isinstance(index, list):
            raise ValueError("Expected an array of v1 entries")
        matches = select(index, lang, query, **args)
        if fmt == "json":
            print(json.dumps(matches, ensure_ascii=False, indent=2))
        elif not matches:
            print("Keine Treffer." if lang == "de" else "No results.")
        else:
            for entry in matches:
                display = entry["translations"][lang]
                source_ref = display.get("sourceUrl") or f'{display["path"]} (sha256:{display["sourceSha256"]})'
                print(f'{entry["id"]} | {display["title"]} | {display["publicPath"]}\n  {source_ref}')
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as error:
        parser.exit(2, f"{source}: {error}\n")


if __name__ == "__main__":
    main()
