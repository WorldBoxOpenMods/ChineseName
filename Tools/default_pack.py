#!/usr/bin/env python3
"""Build the classic vocabulary and western-localized rules from style directories."""
import argparse
from collections import defaultdict
import hashlib
import json

from naming_sources import CATALOGS, DEST, ROOT, check_parts, check_word, local_id, rows, style, write_or_check


def word_id(pool, text):
    # Keep the original code-point IDs, including the fallback for long terms.
    suffix = "-".join(f"{ord(c):x}" for c in text)
    if len(pool.split(":")[1]) + 1 + len(suffix) > 64:
        suffix = hashlib.sha256(text.encode()).hexdigest()[:20]
    return f"{pool}.{suffix}"


def vocabulary(directories, definitions):
    groups = {key: {"pool": pool, "words": []} for key, pool in definitions.items()}
    pools = {}
    words = []
    positions = set()
    originals = defaultdict(set)
    translations = defaultdict(set)
    for directory in directories:
        for source in sorted(directory.glob("*.tsv")):
            for at, (name, membership, text, chinese, order) in rows(
                    source, ["pool", "group", "text", "chinese", "order"]):
                check_word(at, text, chinese)
                pool = "chinesename:" + local_id(name)
                key = word_id(pool, text)
                members = pools.setdefault(pool, {})
                # English and French given names have distinct originals with shared translations.
                language = membership if name == "western-given" else None
                rendered = (language, chinese)
                if (text.casefold() in originals[pool] or key in members or len(members) >= 4096 or
                        rendered in translations[pool]):
                    raise ValueError(f"{at}: duplicate or excess entry in {pool}")
                originals[pool].add(text.casefold())
                translations[pool].add(rendered)
                members[key] = 1
                if membership != "-":
                    for group in membership.split(","):
                        if group not in groups or groups[group]["pool"] != pool or key in groups[group]["words"]:
                            raise ValueError(f"{at}: invalid group {group}")
                        groups[group]["words"].append(key)
                # Preserve the published cross-pool order independently of the pool's own order.
                position = float("inf")
                if order != "-":
                    position = int(order)
                    if position < 1 or position in positions:
                        raise ValueError(f"{at}: repeated or invalid order")
                    positions.add(position)
                word = {"id": key, "text": text}
                if chinese != text:
                    word["chinese"] = chinese
                words.append((position, word, pool))
    words.sort(key=lambda row: row[0])
    ordered_pools = {pool: pools[pool] for _, _, pool in words}
    if any(not group["words"] for group in groups.values()):
        raise ValueError("Empty classic word group")
    return [word for _, word, _ in words], ordered_pools, groups


def load_rules(config, pools):
    result = {}
    for category, rules in config["rules"].items():
        seen = set()
        for rule in rules:
            key = local_id(rule["id"])
            if key in seen:
                raise ValueError(f"Duplicate rule: {category}/{key}")
            seen.add(key)
            check_parts(rule["parts"], pools, category + "/" + key)
        result["worldbox:" + local_id(category)] = rules
    return result


def build():
    classic = CATALOGS / "classic"
    western = CATALOGS / "western-localized"
    config = style(classic)
    # Western vocabulary remains in the classic namespace for existing worlds.
    words, pools, groups = vocabulary([classic, western], config["groups"])
    for key in ("poolLabels", "poolCredits"):
        if not config[key].keys() <= pools.keys():
            raise ValueError(f"Missing pool in {key}")
    if not set(config["poolAliases"].values()) <= pools.keys():
        raise ValueError("Unknown pool alias target")
    pack = {k: config[k] for k in ("format", "id", "label", "humanCultureDefault", "credits", "poolCredits")}
    if "heraldry" in config:
        pack["heraldry"] = config["heraldry"]
    pack.update(rules=load_rules(config, pools), words=words, pools=pools, poolLabels=config["poolLabels"],
                wordGroups=groups, poolAliases=config["poolAliases"], cultureVariants=config["cultureVariants"])
    localized = style(western)
    localized["rules"] = load_rules(localized, pools)
    return pack, localized


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    pack, western = build()
    for path, value in [(ROOT / "Content/default.naming.json", pack),
                        (DEST / "western-localized.naming.json", western)]:
        result = json.dumps(value, ensure_ascii=False, indent=2) + "\n"
        if len(result.encode("utf-16-le")) > 8_000_000:
            result = json.dumps(value, ensure_ascii=False, separators=(",", ":")).replace('},{"id":', '},\n{"id":') + "\n"
        if len(result.encode("utf-16-le")) > 8_000_000:
            raise ValueError(f"{path} exceeds the bundled package size budget")
        write_or_check(path, result, args.check)


if __name__ == "__main__":
    main()
