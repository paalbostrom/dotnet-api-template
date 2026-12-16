import json
import os
import re
import sys

SHARED_TESTS = {"Api", "Platform", "Architecture"}


def find_comments(src):
    found = []
    _scan(src, 0, found, in_hole=False)
    return found


def _line(src, i):
    return src.count("\n", 0, i) + 1


def _scan(src, i, found, in_hole):
    depth = 0
    while i < len(src):
        c = src[i]
        if src.startswith("//", i):
            end = src.find("\n", i)
            end = len(src) if end == -1 else end
            found.append((_line(src, i), src[i:end].strip()))
            i = end
        elif src.startswith("/*", i):
            end = src.find("*/", i + 2)
            end = len(src) if end == -1 else end + 2
            found.append((_line(src, i), src[i:end].split("\n")[0].strip()))
            i = end
        elif c == "'":
            i = _skip_quoted(src, i, c)
        elif c in '"$@':
            i = _skip_string(src, i, found)
        elif in_hole and c == "{":
            depth += 1
            i += 1
        elif in_hole and c == "}":
            if depth == 0:
                return i + 1
            depth -= 1
            i += 1
        else:
            i += 1
    return i


def _skip_quoted(src, i, quote):
    i += 1
    while i < len(src) and src[i] not in (quote, "\n"):
        i += 2 if src[i] == "\\" else 1
    return i + 1


def _skip_string(src, i, found):
    prefix = re.compile(r"[$@]*").match(src, i).group()
    i += len(prefix)
    if not src.startswith('"', i):
        return i + (0 if prefix else 1)
    if src.startswith('"""', i):
        quotes = re.compile(r'"+').match(src, i).group()
        end = src.find(quotes, i + len(quotes))
        return len(src) if end == -1 else end + len(quotes)
    verbatim = "@" in prefix
    i += 1
    while i < len(src):
        if verbatim and src.startswith('""', i):
            i += 2
        elif not verbatim and src[i] == "\\":
            i += 2
        elif "$" in prefix and src.startswith(("{{", "}}"), i):
            i += 2
        elif "$" in prefix and src[i] == "{":
            i = _scan(src, i + 1, found, in_hole=True)
        elif src[i] == '"' or (src[i] == "\n" and not verbatim):
            return i + 1
        else:
            i += 1
    return i


def _new_text(tool_input):
    if "content" in tool_input:
        return [tool_input["content"]]
    if "new_string" in tool_input:
        return [tool_input["new_string"]]
    return [e.get("new_string", "") for e in tool_input.get("edits", [])]


def _section(doc, title):
    match = re.search(rf"^## {title}\s*$(.*?)(?=^## |\Z)", doc, re.MULTILINE | re.DOTALL)
    body = match.group(1) if match else ""
    return re.sub(r"<!--.*?-->", "", body, flags=re.DOTALL).strip()


def _check_comments(rel, texts):
    for text in texts:
        comments = find_comments(text)
        if comments:
            listed = "\n".join(f"  line {ln}: {c}" for ln, c in comments[:5])
            return (
                f"No comments allowed in C# code ({rel}).\n{listed}\n"
                "Express intent with names, small methods and tests. "
                "Put the why in docs/features/<Feature>/README.md."
            )
    return None


def _feature_of(parts):
    if len(parts) > 3 and parts[:2] == ["src", "Features"]:
        return parts[2]
    if len(parts) > 2 and parts[0] == "tests" and parts[1].endswith(".Tests"):
        name = parts[1].removesuffix(".Tests")
        return None if name in SHARED_TESTS else name
    return None


def _check_feature_doc(rel, root):
    feature = _feature_of(rel.split("/"))
    if not feature:
        return None
    doc_rel = f"docs/features/{feature}/README.md"
    doc_path = os.path.join(root, doc_rel)
    if not os.path.isfile(doc_path):
        return (
            f"Feature '{feature}' has no {doc_rel}. Every feature starts with What and Why. "
            "Run the /feature skill or copy docs/templates/feature.md first."
        )
    with open(doc_path) as f:
        doc = f.read()
    for title in ("What", "Why"):
        if not _section(doc, title):
            return f"{doc_rel} must have a non-empty '## {title}' section before code is written."
    return None


def _test_folder(parts):
    if parts[:2] == ["src", "Features"] and len(parts) > 3:
        return ["tests", f"{parts[2]}.Tests", *parts[3:-1]]
    if parts[:2] == ["src", "Platform"]:
        return ["tests", "Platform.Tests", *parts[2:-1]]
    return None


def _check_test_first(rel, root):
    folder = _test_folder(rel.split("/"))
    if folder is None or "Migrations" in folder:
        return None
    directory = os.path.join(root, *folder)
    if os.path.isdir(directory) and any(f.endswith("Tests.cs") for f in os.listdir(directory)):
        return None
    return (
        f"TDD: no *Tests.cs exists in {'/'.join(folder)}. "
        "RED first: write a failing test, run it, see it fail, then write production code."
    )


def check(event, root):
    tool_input = event.get("tool_input", {})
    path = tool_input.get("file_path", "")
    if not path.endswith(".cs") or path.endswith(".g.cs"):
        return None
    rel = os.path.relpath(os.path.abspath(path), os.path.abspath(root)).replace(os.sep, "/")
    if "Migrations" in rel.split("/"):
        return None
    return (
        _check_comments(rel, _new_text(tool_input))
        or _check_feature_doc(rel, root)
        or _check_test_first(rel, root)
    )


def main():
    event = json.load(sys.stdin)
    root = os.environ.get("CLAUDE_PROJECT_DIR", os.getcwd())
    reason = check(event, root)
    if reason:
        print(reason, file=sys.stderr)
        sys.exit(2)


if __name__ == "__main__":
    main()
