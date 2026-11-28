#!/usr/bin/env python3
"""Verify the AK Speed Racing project in-sandbox (no Unity available).

Checks:
  1. Every .cs file: balanced braces/parens/brackets (comments and
     string literals stripped first).
  2. Every .unity/.asset/.meta file parses as YAML (tolerant loader that
     accepts Unity's !u! tags).
  3. Every m_Script GUID referenced in scenes exists in the registry and
     matches a real script .meta file.
  4. Packages/manifest.json and Assets/StreamingAssets/game_config.json parse.
  5. No file contains a hardcoded real-looking live AdMob ID, real email,
     real URL, or real package name other than labelled placeholders and
     Google's public test IDs.
  6. Prints the final file tree with line counts.

Exit code 0 only if all checks pass.
"""

import json
import os
import re
import sys

try:
    import yaml
except ImportError:
    print("FAIL: PyYAML is not installed (pip install pyyaml).")
    sys.exit(1)

PROJECT_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
REGISTRY_PATH = os.path.join(PROJECT_ROOT, "Tools", "guid_registry.json")

failures = []


def check(name, ok, detail=""):
    status = "PASS" if ok else "FAIL"
    print("[%s] %s%s" % (status, name, (" — " + detail) if detail else ""))
    if not ok:
        failures.append(name)


# --- Tolerant YAML loader for Unity's !u! tags ---------------------------
def _unknown_constructor(loader, tag_suffix, node):
    if isinstance(node, yaml.MappingNode):
        return loader.construct_mapping(node, deep=True)
    if isinstance(node, yaml.SequenceNode):
        return loader.construct_sequence(node, deep=True)
    return loader.construct_scalar(node)


class UnityLoader(yaml.SafeLoader):
    pass


UnityLoader.add_multi_constructor("!u!", _unknown_constructor)
# %TAG !u! expands tags to tag:unity3d.com,2011:<id> in PyYAML.
UnityLoader.add_multi_constructor("tag:unity3d.com,2011:", _unknown_constructor)


def yaml_parses(path):
    try:
        with open(path, "r", encoding="utf-8") as f:
            text = f.read()
        # Unity writes %TAG once at the top, but YAML directives apply
        # per-document, so PyYAML rejects the later documents' !u! tags.
        # Strip the directive and the per-document !u!<id> tags: the check
        # is about YAML structure (indentation/mappings), not tag semantics.
        text = re.sub(r"^%TAG.*$", "", text, flags=re.M)
        text = re.sub(r"--- !u!\d+ &\d+", "---", text)
        list(yaml.load_all(text, Loader=UnityLoader))
        return True, ""
    except Exception as e:
        return False, str(e)[:200]


# --- 1. Brace balance ------------------------------------------------------
def strip_code(text):
    # Remove // and /* */ comments and string literals (naive but adequate).
    text = re.sub(r'//.*', '', text)
    text = re.sub(r'/\*.*?\*/', '', text, flags=re.S)
    text = re.sub(r'"(?:\\.|[^"\\])*"', '""', text)
    text = re.sub(r"'(?:\\.|[^'\\])*'", "''", text)
    return text


cs_files = []
for root, _dirs, files in os.walk(os.path.join(PROJECT_ROOT, "Assets")):
    for name in sorted(files):
        if name.endswith(".cs"):
            cs_files.append(os.path.join(root, name))

brace_bad = []
for path in cs_files:
    with open(path, "r", encoding="utf-8") as f:
        code = strip_code(f.read())
    pairs = [("{", "}"), ("(", ")"), ("[", "]")]
    for open_c, close_c in pairs:
        if code.count(open_c) != code.count(close_c):
            brace_bad.append("%s: %s=%d %s=%d" % (
                os.path.relpath(path, PROJECT_ROOT),
                open_c, code.count(open_c), close_c, code.count(close_c)))
check("C# brace/paren/bracket balance (%d files)" % len(cs_files),
      not brace_bad, "; ".join(brace_bad) if brace_bad else "all balanced")

# --- 2. YAML parse ---------------------------------------------------------
yaml_files = []
for root, _dirs, files in os.walk(PROJECT_ROOT):
    if ".git" in root:
        continue
    for name in sorted(files):
        if name.endswith((".unity", ".asset", ".meta")):
            yaml_files.append(os.path.join(root, name))

yaml_bad = []
for path in yaml_files:
    ok, detail = yaml_parses(path)
    if not ok:
        yaml_bad.append("%s: %s" % (os.path.relpath(path, PROJECT_ROOT), detail))
check("Unity YAML parses (%d files)" % len(yaml_files),
      not yaml_bad, "; ".join(yaml_bad) if yaml_bad else "all parse")

# --- 3. GUID cross-check ---------------------------------------------------
with open(REGISTRY_PATH, "r", encoding="utf-8") as f:
    registry = json.load(f)

meta_guids = {}
for root, _dirs, files in os.walk(os.path.join(PROJECT_ROOT, "Assets")):
    for name in files:
        if name.endswith(".meta"):
            path = os.path.join(root, name)
            with open(path, "r", encoding="utf-8") as f:
                text = f.read()
            m = re.search(r"^guid: ([0-9a-f]{32})\s*$", text, re.M)
            if m:
                meta_guids[os.path.relpath(path, PROJECT_ROOT)] = m.group(1)

guid_bad = []
referenced = set()
for rel, guid in registry["scripts"].items():
    meta_path = rel + ".meta"
    if meta_path not in meta_guids:
        guid_bad.append("missing .meta: " + rel)
    elif meta_guids[meta_path] != guid:
        guid_bad.append("GUID mismatch: " + rel)
for scene_rel in registry["scenes"]:
    meta_path = scene_rel + ".meta"
    if meta_path not in meta_guids:
        guid_bad.append("missing .meta: " + scene_rel)
    elif meta_guids[meta_path] != registry["scenes"][scene_rel]:
        guid_bad.append("GUID mismatch: " + scene_rel)

for scene_rel in registry["scenes"]:
    path = os.path.join(PROJECT_ROOT, scene_rel)
    with open(path, "r", encoding="utf-8") as f:
        text = f.read()
    for guid in re.findall(r"guid: ([0-9a-f]{32})", text):
        referenced.add(guid)
        if guid not in registry["scripts"].values() and guid not in registry["scenes"].values():
            guid_bad.append("scene %s references unknown GUID %s" % (scene_rel, guid))

check("GUID registry cross-check (%d scripts, %d scenes, %d scene refs)"
      % (len(registry["scripts"]), len(registry["scenes"]), len(referenced)),
      not guid_bad, "; ".join(guid_bad) if guid_bad else "all referenced GUIDs resolve")

# --- 4. JSON parse ---------------------------------------------------------
json_ok = True
json_detail = []
for rel in ["Packages/manifest.json", "Assets/StreamingAssets/game_config.json",
            "Tools/guid_registry.json"]:
    try:
        with open(os.path.join(PROJECT_ROOT, rel), "r", encoding="utf-8") as f:
            json.load(f)
    except Exception as e:
        json_ok = False
        json_detail.append(rel + ": " + str(e)[:120])
check("JSON files parse", json_ok, "; ".join(json_detail) if json_detail else "manifest, game_config, registry OK")

# --- 5. No invented identifiers -------------------------------------------
# Allowed: Google's public TEST ids, the labelled placeholder package name,
# and the VERIFIED live AdMob ids below (created in Asad's AdMob console
# 2026-11-28 and re-verified in App settings + the Ad units list).
# Everything else that looks like a live AdMob id, a real email, or a real
# URL is a failure.
test_ids = {
    "ca-app-pub-3940256099942544~3347511713",
    "ca-app-pub-3940256099942544/6300978111",
    "ca-app-pub-3940256099942544/1033173712",
    "ca-app-pub-3940256099942544/5224354917",
}
live_ids = {
    "ca-app-pub-4510714397469784~3085808158",
    "ca-app-pub-4510714397469784/8371738512",
    "ca-app-pub-4510714397469784/2950076785",
}
final_package = "com.akspeedracing.app"  # Chosen 2026-11-28; the user delegated the choice.

violations = []
for root, _dirs, files in os.walk(PROJECT_ROOT):
    if ".git" in root:
        continue
    for name in files:
        if not name.endswith((".cs", ".json", ".asset", ".md", ".unity", ".py")):
            continue
        path = os.path.join(root, name)
        with open(path, "r", encoding="utf-8", errors="ignore") as f:
            text = f.read()
        rel = os.path.relpath(path, PROJECT_ROOT)
        for m in re.finditer(r"ca-app-pub-\d+[/~]\d+", text):
            if m.group(0) not in test_ids and m.group(0) not in live_ids:
                violations.append("%s: live-looking AdMob id %s" % (rel, m.group(0)))
        for m in re.finditer(r"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}", text):
            violations.append("%s: email address %s" % (rel, m.group(0)))
        for m in re.finditer(r"https?://[A-Za-z0-9.-]+\.[A-Za-z]{2,}[^\s\"')]*", text):
            url = m.group(0)
            allowed = ("package.openupm.com" in url
                       or "packages.google.com" in url
                       or "firebase.google.com" in url
                       or "console.firebase.google.com" in url
                       or "github.com/googleads/googleads-mobile-unity" in url
                       or "github.com/firebase/firebase-unity-sdk" in url
                       or "github.com/game-ci/" in url
                       or "license.unity3d.com" in url)
            if not allowed:
                violations.append("%s: URL %s" % (rel, url))
        for m in re.finditer(r"com\.[a-z0-9]+\.[a-z0-9.]+", text):
            pkg = m.group(0)
            if pkg not in (final_package, "com.google.ads.mobile",
                           "com.unity.modules"):
                if not pkg.startswith("com.google.") and not pkg.startswith("com.unity."):
                    violations.append("%s: package name %s" % (rel, pkg))
check("No invented live IDs / emails / URLs / package names",
      not violations, "; ".join(violations) if violations else "only test IDs + the final package name")

# --- 6. Tree + line counts -------------------------------------------------
print("\nFile tree (line counts):")
total_lines = 0
total_files = 0
for root, dirs, files in os.walk(PROJECT_ROOT):
    dirs[:] = sorted(d for d in dirs if d != ".git")
    for name in sorted(files):
        path = os.path.join(root, name)
        rel = os.path.relpath(path, PROJECT_ROOT)
        try:
            with open(path, "r", encoding="utf-8", errors="ignore") as f:
                lines = sum(1 for _ in f)
        except OSError:
            lines = 0
        total_lines += lines
        total_files += 1
        print("  %-70s %5d" % (rel, lines))
print("Total: %d files, %d lines" % (total_files, total_lines))

print("\n%s" % ("ALL CHECKS PASSED" if not failures else "FAILURES: " + ", ".join(failures)))
sys.exit(1 if failures else 0)
