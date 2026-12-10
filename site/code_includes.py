"""Resolve article code placeholders to reviewed files in one example project."""
import re

SEGMENT = r"[A-Za-z0-9][A-Za-z0-9_-]*"
REGION = r"[a-z0-9]+(?:-[a-z0-9]+)*"
PATH = rf'(?:{SEGMENT}/)*{SEGMENT}(?:\.[A-Za-z0-9_-]+)*\.(?:cs|axaml)'
DIRECTIVE = re.compile(rf'\{{\{{code path="({PATH})"(?: region="({REGION})")?\}}\}}')
MARKERS = {
    "xml": re.compile(rf'<!-- casebook:(begin|end) ({REGION}) -->'),
    "csharp": re.compile(rf'// casebook:(begin|end) ({REGION})'),
}


def source_file(root, project, name):
    """The cleaned path must stay in the standalone project, without symlink aliases."""
    workspace = root.resolve()
    folder = workspace / "examples" / project
    path = folder / name
    if not path.is_relative_to(folder) or path.resolve() != path or not path.is_file():
        raise ValueError(f"{project}/{name}: missing file or path outside owned example files")
    return path


def regions(code, syntax, name):
    marker = MARKERS[syntax]
    blocks = {}
    pending = None
    for i, line in enumerate(code.splitlines(keepends=True)):
        line = line.strip()
        if not (line.startswith("// casebook:") if syntax == "csharp" else line.startswith("<!-- casebook:")):
            continue
        result = marker.fullmatch(line)
        if not result:
            raise ValueError(f"{name}:{i + 1}: invalid region marker")
        mode, key = result.groups()
        if mode == "begin":
            if pending or key in blocks:
                raise ValueError(f"{name}:{i + 1}: nested or duplicate region: {key}")
            pending = (key, i + 1)
        elif not pending or pending[0] != key or pending[1] == i:
            raise ValueError(f"{name}:{i + 1}: mismatched or empty region: {key}")
        else:
            blocks[key] = (pending[1], i)
            pending = None
    if pending:
        raise ValueError(f"{name}: unclosed region: {pending[0]}")
    return blocks


def include(root, project, directive):
    spec = DIRECTIVE.fullmatch(directive)
    if not spec:
        raise ValueError(f'Invalid code include, expected {{{{code path="Example.cs"}}}} with optional region: {directive}')
    name, region = spec.groups()
    path = source_file(root, project, name)
    syntax = "xml" if name.endswith(".axaml") else "csharp"
    code = path.read_text(encoding="utf-8")
    blocks = regions(code, syntax, name)
    if region:
        if region not in blocks:
            raise ValueError(f"{name}: unknown region: {region}")
        start, end = blocks[region]
        code = "".join(code.splitlines(keepends=True)[start:end])
        if not code.strip():
            raise ValueError(f"{name}: blank region: {region}")
    caption = f"{name} · {region}" if region else name
    return (caption, syntax, code), (name, region), path
