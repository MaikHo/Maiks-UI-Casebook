"""Read the editorial Markdown and shared Casebook metadata."""
import json
from pathlib import Path
import re

from catalog_export import catalog_fields
from code_includes import include

SLUG = re.compile(r"[a-z0-9]+(?:-[a-z0-9]+)*")
SECTION = re.compile(r"(.+?) <!-- casebook:([a-z0-9]+(?:-[a-z0-9]+)*) -->")
REQUIRED = {"expected-result", "example", "verification", "sources"}


def file_in(root, relative):
    file = root / relative
    if not file.resolve().is_relative_to(root.resolve()) or not file.is_file():
        raise ValueError(f"Missing file or path outside repository: {relative}")
    return file


def verify_slug(value, label):
    if not isinstance(value, str) or not SLUG.fullmatch(value):
        raise ValueError(f"Invalid {label}: {value!r}")


def inline_text(token):
    return "".join(child.content if child.type in {"text", "code_inline", "image"}
                   else " " if child.type in {"softbreak", "hardbreak"} else ""
                   for child in (token.children or []))


def sample_block(tokens, meta, lang, root, md, make_example, repo_url):
    error = f'{meta["id"]}/{lang}'
    paragraph = ["paragraph_open", "inline", "paragraph_close"]
    snippets, references, inputs, html = [], [], [], []
    example, link = tokens[:-3], tokens[-3:]
    if not example or len(example) % 6:
        raise ValueError(f"{error}: use one explanation paragraph followed by a code include on its own line")
    for start in range(0, len(example), 6):
        part = example[start:start + 6]
        if [t.type for t in part] != paragraph * 2 or not inline_text(part[1]).strip():
            raise ValueError(f"{error}: each code include needs an explanation paragraph")
        snippet, reference, path = include(root, meta["project"], part[4].content)
        if reference in references:
            raise ValueError(f"{error}: duplicate code include: {reference}")
        snippets.append(snippet)
        references.append(reference)
        inputs.append(path)
        html.append(make_example(*snippet, inline_text(part[1])))
    readme = "README.de.md" if lang == "de" else "README.md"
    guide = f'examples/{meta["project"]}/{readme}'
    target = f"../../../{guide}"
    if ([t.type for t in link] != paragraph or len(link[1].children or []) != 3
            or link[1].children[0].type != "link_open"
            or link[1].children[0].attrGet("href") != target
            or not inline_text(link[1]).strip()):
        raise ValueError(f'{meta["id"]}/{lang}: finish the example with a link to {target}')
    file_in(root, guide)
    link[1].children[0].attrSet("href", f"{repo_url}/blob/main/{guide}")
    return "".join(html) + md.renderer.render(link, md.options, {}), snippets, references, inputs


def parse_article(text, meta, lang, root, md, make_example, repo_url):
    error = f'{meta["id"]}/{lang}'
    tokens = md.parse(text)
    if ([t.type for t in tokens[:6]] !=
        ["heading_open", "inline", "heading_close", "paragraph_open", "inline", "paragraph_close"]
            or tokens[0].tag != "h1"):
        raise ValueError(f"{error}: start with a title and an introductory paragraph")
    title, intro = inline_text(tokens[1]), inline_text(tokens[4])
    if not title.strip() or not intro.strip():
        raise ValueError(f"{error}: title and introduction must not be empty")
    tokens[3].attrSet("class", "lead")
    starts = [i for i, t in enumerate(tokens) if t.level == 0 and t.type == "heading_open" and t.tag == "h2"]
    if not starts or starts[0] != 6 or any(t.level == 0 and t.type == "heading_open" and t.tag == "h1" for t in tokens[1:]):
        raise ValueError(f"{error}: use one title and start article sections with a level-two heading")
    outline, snippets, search_parts, references, inputs = [], [], [], [], []
    html = [md.renderer.render(tokens[:6], md.options, {})]
    seen = set()
    for start, end in zip(starts, starts[1:] + [len(tokens)]):
        heading, inline, close = tokens[start:start + 3]
        match = SECTION.fullmatch(inline.content)
        if not match or match[2] in seen:
            raise ValueError(f"{error}: missing or duplicate section anchor: {inline.content}")
        heading.attrSet("id", match[2])
        inline = md.parseInline(match[1])[0]
        seen.add(match[2])
        outline.append((match[2], inline_text(inline)))
        html.append(md.renderer.render([heading, inline, close], md.options, {}))
        body = tokens[start + 3:end]
        if not body:
            raise ValueError(f"{error}: empty section {match[2]}")
        if match[2] == "example":
            rendered, snippets, references, inputs = sample_block(body, meta, lang, root, md, make_example, repo_url)
            html.append(rendered)
        else:
            if any(t.type == "inline" and t.content.startswith("{{code") for t in body):
                raise ValueError(f"{error}: code includes belong in the example section")
            html.append(md.renderer.render(body, md.options, {}))
        if match[2] not in {"example", "verification", "sources"}:
            search_parts.extend([inline_text(inline), *(inline_text(t) for t in body if t.type == "inline")])
    if not REQUIRED.issubset(seen):
        raise ValueError(f"{error}: missing section(s) {', '.join(sorted(REQUIRED - seen))}")
    return dict(title=title, intro=intro, html="".join(html), outline=outline,
                search_detail=" ".join(search_parts), snippets=snippets, references=references, inputs=inputs,
                files=list(dict.fromkeys(name for name, _ in references)))


def load_catalogs(root, labels, md, make_example, repo_url):
    languages = ("en", "de")
    catalogs = {lang: {**labels[lang]["catalog"], "entries": []} for lang in languages}
    folders = {lang: root / "docs" / lang / "articles" for lang in languages}
    meta_dir = root / "catalog" / "articles"
    paths = sorted(meta_dir.glob("*.json"))
    if not paths:
        raise ValueError("No article metadata found")
    ids, routes, inputs, metadata = set(), set(), set(), []
    for path in paths:
        m = json.loads(file_in(root, path.relative_to(root)).read_text(encoding="utf-8"))
        if set(m) != {"id", "path", "group", "order", "project", "catalog"}:
            raise ValueError(f"{path.name}: unexpected or missing metadata fields")
        key = m["id"]
        verify_slug(key, "article ID")
        if key[0].isdigit():
            raise ValueError(f"{key}: article ID must begin with a letter")
        verify_slug(m["project"], "example project")
        if path.stem != key or key in ids:
            raise ValueError(f"Duplicate or misnamed article ID: {key}")
        route = m["path"]
        if not isinstance(route, str) or len(route.split("/")) != 2 or any(not SLUG.fullmatch(part) for part in route.split("/")) or route in routes:
            raise ValueError(f"Duplicate or invalid article path: {route!r}")
        category = route.split("/")[0]
        for c in catalogs.values():
            nav = c["navigation"]
            if category not in nav["categories"] or (m["group"] not in nav["control_groups"] if category == "controls" else m["group"] is not None):
                raise ValueError(f"{key}: unknown category or group: {category}/{m['group']}")
        if type(m["order"]) is not int or m["order"] < 0:
            raise ValueError(f"{key}: invalid article order")
        ids.add(key)
        routes.add(route)
        inputs.add(path)
        catalog_fields(m)
        metadata.append(m)
    for lang in languages:
        actual = {f.stem for f in folders[lang].glob("*.md")}
        if actual != ids:
            raise ValueError(f"{lang}: article pair mismatch; missing {sorted(ids - actual)}, extra {sorted(actual - ids)}")
    for m in sorted(metadata, key=lambda x: (x["order"], x["id"])):
        pair = []
        for lang in languages:
            article = file_in(root, folders[lang].relative_to(root) / f'{m["id"]}.md')
            inputs.add(article)
            entry = parse_article(article.read_text(encoding="utf-8"), m, lang, root, md, make_example, repo_url)
            inputs.update(entry.pop("inputs"))
            catalogs[lang]["entries"].append({**m, **entry})
            pair.append(([anchor for anchor, _ in entry["outline"]], entry["references"]))
        if pair[0][0] != pair[1][0]:
            raise ValueError(f'{m["id"]}: language versions must have the same section anchors in the same order')
        if pair[0][1] != pair[1][1]:
            raise ValueError(f'{m["id"]}: language versions must include the same code in the same order')
    return catalogs, sorted(inputs)
