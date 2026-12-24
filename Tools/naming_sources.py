"""Shared source and validation helpers for the two naming pack builders."""
import csv
from pathlib import Path
import re
import tomllib


ROOT = Path(__file__).resolve().parents[1]
CATALOGS = ROOT / "ChineseNamePackages"
DEST = ROOT / "Examples" / "Packages"
LOCAL_ID = re.compile(r"[a-z][a-z0-9_.-]{0,63}")


def local_id(text):
    if not LOCAL_ID.fullmatch(text):
        raise ValueError(f"Invalid identifier: {text}")
    return text


def style(directory):
    with (directory / "style.toml").open("rb") as file:
        return tomllib.load(file)


def rows(path, columns):
    with path.open(encoding="utf-8", newline="") as file:
        table = csv.reader(file, delimiter="\t", strict=True)
        if next(table, None) != columns:
            raise ValueError(f"{path}: expected columns {columns}")
        for row in table:
            if len(row) != len(columns) or any(s != s.strip() for s in row):
                raise ValueError(f"{path}:{table.line_num}: invalid row")
            yield f"{path}:{table.line_num}", row


def check_word(at, text, chinese):
    for value in (text, chinese):
        if (not value or len(value.encode("utf-16-le")) > 256 or
                any(ord(c) < 32 or c in "<>|;:=" for c in value)):
            raise ValueError(f"{at}: invalid term {value!r}")


def check_parts(parts, pools, context):
    ids = set()
    for part in parts:
        key = local_id(part["id"])
        if sum(source in part for source in ("pool", "input", "literal", "provider")) != 1:
            raise ValueError(f"{context}: expected exactly one source for part {key}")
        if key in ids:
            raise ValueError(f"{context}: duplicate part {key}")
        ids.add(key)
        for ref in ("pool", "fallbackPool"):
            if ref not in part:
                continue
            pool = part[ref]
            if ref == "pool" and "poolInput" in part:
                # The engine appends the contextual key, e.g. equipment-name.sword.
                prefix = pool if pool.endswith("-") else pool + "."
                if any(k.startswith(prefix) for k in pools):
                    continue
            if pool not in pools:
                raise ValueError(f"{context}: unknown pool {pool}")
    if not ids:
        raise ValueError(f"{context}: missing parts")


def write_or_check(path, data, check):
    if check:
        if not path.exists() or path.read_bytes() != data.encode("utf-8"):
            raise SystemExit(f"Regenerate {path.relative_to(ROOT)}")
    else:
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(data, encoding="utf-8", newline="\n")
