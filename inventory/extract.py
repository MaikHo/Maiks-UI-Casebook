"""Generate a selected Avalonia source inventory, not a C# compiler or API diff."""
import argparse
import json
from pathlib import Path
import re
import subprocess

HERE = Path(__file__).resolve().parent
VERSION = "12.2.1"
COMMIT = "f82550b9cd828c89a362de308cf57e433b6f147f"
DECLARATION = re.compile(
    r"^\s*public\s+((?:(?:abstract|partial|sealed)\s+)*)class\s+(\w+)\s*:\s*([\w.]+)",
    re.MULTILINE,
)
NAMESPACE = re.compile(r"^\s*namespace\s+([\w.]+)\s*[;{]", re.MULTILINE)


def git(root, *args):
    return subprocess.check_output(["git", "-C", str(root), *args], text=True, encoding="utf-8").strip()


def build(root):
    if git(root, "rev-parse", "HEAD") != COMMIT:
        raise ValueError(f"Expected Avalonia {VERSION} at {COMMIT}")
    if git(root, "status", "--porcelain", "--untracked-files=no", "--", "src/Avalonia.Controls"):
        raise ValueError("Upstream source must not have local modifications")
    selection = json.loads((HERE / f"selection-{VERSION}.json").read_text(encoding="utf-8"))
    wanted = {name: group for group, names in selection.items() for name in names}
    if len(wanted) != sum(map(len, selection.values())):
        raise ValueError("A component is selected twice")
    rows = {}
    files = git(root, "ls-files", "src/Avalonia.Controls").splitlines()
    for path in files:
        if not path.endswith(".cs"):
            continue
        contents = (root / path).read_text(encoding="utf-8-sig")
        for match in DECLARATION.finditer(contents):
            flags, name, parent = match.groups()
            if name not in wanted:
                continue
            namespaces = NAMESPACE.findall(contents)
            if name in rows or len(namespaces) != 1:
                raise ValueError(f"Ambiguous source for {name}: {path}")
            line = contents.count("\n", 0, match.start(2)) + 1
            rows[name] = dict(name=name, namespace=namespaces[0], baseType=parent,
                              group=wanted[name], abstract="abstract" in flags.split(),
                              sourcePath=path, declarationLine=line)
    if set(rows) != set(wanted):
        raise ValueError(f"Not found in supported declarations: {sorted(set(wanted) - rows.keys())}")
    return dict(version=VERSION, sourceCommit=COMMIT, package="Avalonia", assembly="Avalonia.Controls",
                types=[rows[key] for key in sorted(rows)])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("upstream", type=Path)
    args = parser.parse_args()
    print(json.dumps(build(args.upstream), indent=2, ensure_ascii=False))


if __name__ == "__main__":
    main()
