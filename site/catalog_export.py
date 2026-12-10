"""Generate the v1 public search catalog from the validated article inventory."""
from hashlib import sha256
import json
from pathlib import Path
import re
from urllib.parse import urlsplit

KINDS = {"control-reference", "snippet", "article", "architecture"}
STATES = {"discovered", "extracted", "documented", "reviewed", "build-verified",
          "test-verified", "runtime-verified", "deprecated"}
PROOF_REQUIRED = STATES - {"discovered", "extracted", "documented"}


def require(ok, key, reason):
    if not ok:
        raise ValueError(f"{key}: {reason}")


def fields(obj, required, optional=()):
    return isinstance(obj, dict) and set(required) <= set(obj) <= set(required) | set(optional)


def text(value):
    return isinstance(value, str) and bool(value.strip())


def texts(values):
    return isinstance(values, list) and all(text(x) for x in values) and len(values) == len(set(values))


def https(value):
    if not text(value):
        return False
    parsed = urlsplit(value)
    return parsed.scheme == "https" and bool(parsed.hostname) and parsed.username is None and parsed.password is None


def catalog_fields(meta):
    key, info = meta["id"], meta["catalog"]
    require(fields(info, ("kind", "tags", "versions", "symbols", "license", "provenance", "verification")), key, "invalid catalog fields")
    require(info["kind"] in KINDS and info["license"] == "MIT" and texts(info["tags"]), key, "invalid kind, tags or license")
    v = info["versions"]
    require(fields(v, (), ("avalonia", "dotnet")) and all(text(x) for x in v.values()), key, "invalid versions")
    symbols = info["symbols"]
    require(isinstance(symbols, list) and all(fields(s, ("name", "namespace", "assembly", "package"), ("baseType",))
            and all(text(x) for x in s.values()) for s in symbols), key, "invalid symbols")
    proof = info["verification"]
    require(fields(proof, ("status", "evidence")) and proof["status"] in STATES
            and texts(proof["evidence"]) and all(https(x) for x in proof["evidence"])
            and (proof["status"] not in PROOF_REQUIRED or proof["evidence"]), key, "invalid verification or missing evidence")
    source = info["provenance"]
    require(fields(source, ("origin", "sources", "notices")) and source["origin"] in {"original", "adapted", "verbatim"}
            and texts(source["notices"]) and isinstance(source["sources"], list), key, "invalid provenance")
    require(all(fields(s, ("url", "revision", "path")) and https(s["url"]) and text(s["revision"]) and text(s["path"])
                for s in source["sources"])
            and (source["origin"] == "original" or bool(source["sources"] and source["notices"])), key, "missing citation or notice")
    return info


def render_catalog(catalogs, root: Path, repo_url, revision=None):
    if revision is not None and not re.fullmatch(r"[a-f0-9]{40}", revision):
        raise ValueError("Catalog revision must be the full lowercase Git SHA")
    by_language = {lang: {e["id"]: e for e in catalogs[lang]["entries"]} for lang in ("de", "en")}
    result = []
    for key, entry in sorted(by_language["en"].items()):
        # Input and URLs are distinct: Markdown lives in the repository; publicPath is on Pages.
        translations = {}
        for lang, lookup in by_language.items():
            source_path = f"docs/{lang}/articles/{key}.md"
            target = dict(title=lookup[key]["title"], path=source_path, publicPath=f'{lang}/{entry["path"]}/',
                          sourceSha256=sha256((root / source_path).read_bytes()).hexdigest())
            if revision:
                target["sourceUrl"] = f"{repo_url}/blob/{revision}/{source_path}"
            translations[lang] = target
        cats = [entry["path"].split("/")[0]]
        if entry["group"]:
            cats.append(entry["group"])
        result.append(dict(schemaVersion=1, id=key, translations=translations, categories=cats,
                           files=[f'examples/{entry["project"]}/{file}' for file in entry["files"]],
                           **catalog_fields(entry)))
    return json.dumps(result, ensure_ascii=False, indent=2, sort_keys=True) + "\n"
