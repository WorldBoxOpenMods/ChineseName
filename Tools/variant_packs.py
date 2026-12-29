#!/usr/bin/env python3
"""Build the bundled species defaults and optional naming packs from style directories."""
import argparse
import hashlib
import json

from naming_sources import CATALOGS, DEST, ROOT, check_parts, check_word, local_id, rows, style, write_or_check

SPECIES_DEFAULTS = ROOT / "Content" / "species-defaults.naming.json"


def read_pools(directory, profile, prefix=""):
    """Use the manifest order, never directory or locale sort order, for published pools."""
    tables = {path.stem for path in directory.glob("*.tsv")}
    if tables != profile["pools"].keys():
        raise ValueError(f"{directory}: mismatched pool files {tables ^ profile['pools'].keys()}")
    result = {}
    for name, info in profile["pools"].items():
        groups = {}
        originals, translations = set(), set()
        path = directory / (local_id(name) + ".tsv")
        for at, (group, text, chinese) in rows(path, ["group", "text", "chinese"]):
            check_word(at, text, chinese)
            if text.casefold() in originals or chinese in translations:
                raise ValueError(f"{at}: duplicate spelling or translation in {name}")
            originals.add(text.casefold())
            translations.add(chinese)
            groups.setdefault(local_id(group), []).append(text if text == chinese else f"{text}={chinese}")
        result[prefix + name] = {**info, "groups": groups}
    return result


def catalog(directory):
    """Profiles and shared groups are compiled together under the original lexicon ID."""
    manifest = style(directory)
    profiles, pools = {}, {}
    for key in ("styles", "shared"):
        names = manifest[key]
        if len(set(names)) != len(names):
            raise ValueError(f"{directory}: repeated {key}")
        for name in names:
            shared = key == "shared"
            source = (CATALOGS / "shared" if shared else directory) / local_id(name)
            info = style(source)
            if not shared:
                profiles[name] = info
                if info["shared"] not in manifest["shared"]:
                    raise ValueError(f"{source}: unknown shared vocabulary {info['shared']}")
            # The original shared species pools have no 'species.' prefix.
            prefix = "" if shared and name == "species" else name + "."
            additions = read_pools(source, info, prefix)
            if pools.keys() & additions.keys():
                raise ValueError(f"{source}: duplicate pool namespace")
            pools.update(additions)
    for source in directory.glob("*/style.toml"):
        if source.parent.name not in profiles:
            raise ValueError(f"Unlisted style: {source}")
    return manifest, profiles, pools


def compile_lexicon(key, content, pools):
    key = local_id(key)
    pack = {
        "format": 1,
        "id": "chinesename:" + key,
        "label": content["label"],
        "credits": content["credits"],
        "supplemental": True,
        "words": [],
        "pools": {},
        "poolLabels": {},
        "poolAliases": {},
        "wordGroups": {},
    }
    words = {}
    for pool_key, entry in pools.items():
        pool = "chinesename:" + local_id(f"{key}.{pool_key}")
        aliases = [entry["label"], *entry.get("aliases", [])]
        pack["poolLabels"][pool] = aliases[0]
        for alias in aliases:
            if not alias or len(alias) > 64 or not all(letter.isalpha() and ord(letter) < 0x10000 for letter in alias):
                raise ValueError(f"{pool}: invalid alias {alias!r}")
            if alias in pack["poolAliases"]:
                raise ValueError(f"{pool}: duplicate alias {alias}")
            pack["poolAliases"][alias] = pool

        members = {}
        groups = entry["groups"]
        if len(groups) < 2:
            raise ValueError(f"{pool}: add two contrasting groups for language preferences")
        for group_key, entries in groups.items():
            ids = []
            for entry in entries:
                term, _, chinese = entry.partition("=")
                identity = (term, chinese)
                if identity not in words:
                    digest = hashlib.sha256(entry.encode()).hexdigest()[:20]
                    words[identity] = "chinesename:" + local_id(f"{key}.w-{digest}")
                ids.append(words[identity])
                members[words[identity]] = 1
            if len(ids) < 2:
                raise ValueError(f"{pool}: empty or singleton group {group_key}")
            group_id = local_id(f"{pool_key}.{group_key}")
            if group_id in pack["wordGroups"]:
                raise ValueError(f"Duplicate group ID: {group_id}")
            pack["wordGroups"][group_id] = {"pool": pool, "words": ids}
        if len(members) > 4096 or any(len(group["words"]) == len(members)
            for group in pack["wordGroups"].values() if group["pool"] == pool):
            raise ValueError(f"{pool}: too large or some group covers the entire pool")
        pack["pools"][pool] = members
    pack["words"] = [{"id": word_id, "text": term, **({"chinese": chinese} if chinese else {})}
                     for (term, chinese), word_id in words.items()]
    return pack


class StyleSets:
    def __init__(self, lexicons, bundled):
        self.lexicons = lexicons
        self.bundled = bundled

    def new_set(self, stem, label, vocabulary=None, *, human_default=False):
        lexicon = self.lexicons[(vocabulary or stem) + "-lexicon"]
        return {
            "format": 1,
            "id": "chinesename:" + stem + "-set",
            "label": label,
            **({"humanCultureDefault": True} if human_default else {}),
            "credits": ["一米（Inmny） · 命名排列整理"],
            "requires": {self.bundled["id"]: 1, lexicon["id"]: 1},
            "rules": {},
        }

    def bind(self, vocabulary, rules, name=None, shared=None):
        """Local tables take precedence over shared ones. Explicit IDs bypass lookup."""
        lexicon = self.lexicons[vocabulary + "-lexicon"]
        namespace = lexicon["id"] + "."
        pools = lexicon["pools"].keys() | self.bundled["pools"].keys()
        prefixes = [name + "."] if name else [""]
        if shared:
            prefixes.append("" if shared == "species" else shared + ".")
        bound = {}
        for category, components in rules.items():
            parts = [part.copy() for part in components]
            for part in parts:
                for field in ("pool", "fallbackPool"):
                    if field not in part or ":" in part[field]:
                        continue
                    for prefix in prefixes:
                        candidate = namespace + prefix + part[field]
                        if candidate in pools:
                            part[field] = candidate
                            break
            check_parts(parts, pools, f"{name or vocabulary}/{category}")
            bound[local_id(category)] = parts
        return bound

    def add_profile(self, pack, categories, *, profile=None, separator=None, priority=40,
                    kind="sapient", species=None, members=None, prefixes=None):
        for category, parts in categories.items():
            rule = {
                "id": pack["id"].split(":")[1] + ("." + profile if profile else ""),
                "priority": priority, "useNativeWordGroups": True, "writing": "Chinese",
                "parts": parts,
            }
            criteria = {"kind": kind} if category == "person" else {}
            if species:
                criteria["culture-species"] = species
            if criteria:
                rule["when"] = criteria
            if members:
                rule["whenOneOf"] = members
            if prefixes:
                rule["whenStartsWith"] = prefixes
            if category == "person":
                if separator is not None:
                    rule["chineseSeparator"], rule["originalSeparator"] = separator
                rule["inheritance"] = "Father"
            pack["rules"].setdefault("worldbox:" + category, []).append(rule)

    def standalone(self, stem, config):
        info = config["set"]
        pack = self.new_set(stem, info["label"], human_default=info.get("humanCultureDefault", False))
        if "heraldry" in config:
            pack["heraldry"] = config["heraldry"]
        self.add_profile(pack, self.bind(stem, config["rules"]), separator=info.get("separator"))
        for override in config.get("overrides", []):
            species = override["species"]
            self.add_profile(pack, self.bind(stem, override["rules"]), profile=species, species=species,
                             priority=50, separator=override.get("separator"))
        return pack

    def regional(self, defaults, profiles):
        for name, profile in profiles.items():
            pack = self.new_set("world-" + name, profile["label"], "world-styles",
                                human_default=profile["humanCultureDefault"])
            if "heraldry" in profile:
                pack["heraldry"] = profile["heraldry"]
            rules = merge_rules(defaults, profile, "rules", name)
            self.add_profile(pack, self.bind("world-styles", rules, name, profile["shared"]),
                             separator=profile.get("separator"))
            yield pack

    def species(self, manifest, profiles, *, defaults=False):
        pack = self.new_set("species", "物种风格")
        pack["speciesHeraldry"] = {}
        for name, profile in profiles.items():
            if "heraldry" in profile:
                for member in [*profile.get("members", []), *(p + "*" for p in profile.get("prefixes", []))]:
                    pack["speciesHeraldry"][member] = profile["heraldry"]
            if defaults and profile.get("common"):
                continue

            def layout(section):
                rules = merge_rules(manifest, profile, section, name)
                return self.bind("species", rules, name, profile["shared"])

            society = layout("rules")
            individual = layout("individual")
            branch = layout("branch")
            kind = profile.get("kind", "creature")
            separator = profile.get("separator")
            if not profile.get("members") and not profile.get("prefixes"):
                raise ValueError(f"{name}: no species match")
            if profile.get("common"):
                self.add_profile(pack, society, profile="common", priority=35, separator=separator)

            def match(key, priority, condition, values):
                if kind != "boat" or condition == "members":
                    self.add_profile(pack, society, profile=key, priority=priority, separator=separator,
                                     **{condition: {"culture-species": values}})
                matcher = {condition: {"species": values}}
                self.add_profile(pack, individual, profile=key + ".individual", priority=64, kind=kind, **matcher)
                if kind != "boat":
                    self.add_profile(pack, branch, profile=key, priority=64, **matcher)

            if profile.get("members"):
                match(name, 65, "members", profile["members"])
            for index, prefix in enumerate(profile.get("prefixes", []), 1):
                match(f"{name}.prefix-{index}", 63, "prefixes", prefix)
        return pack


def merge_rules(manifest, profile, section, name):
    defaults = manifest[section]
    overrides = profile.get(section, {})
    unknown = overrides.keys() - defaults.keys()
    if unknown:
        raise ValueError(f"{name}: unknown {section} categories {sorted(unknown)}")
    return defaults | overrides


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    bundled = json.loads((ROOT / "Content/default.naming.json").read_text(encoding="utf-8"))
    aliases = {alias.casefold() for alias in bundled["poolAliases"]}
    lexicons, standalone = {}, {}
    for source in sorted(CATALOGS.glob("*/style.toml")):
        directory = source.parent
        if directory.name in ("world", "species", "classic", "western-localized"):
            continue
        config = style(directory)
        key = directory.name + "-lexicon"
        lexicons[key] = compile_lexicon(key, config, read_pools(directory, config))
        if "set" in config:
            standalone[directory.name] = config

    regional, regions, regional_pools = catalog(CATALOGS / "world")
    species, themes, species_pools = catalog(CATALOGS / "species")
    lexicons["world-styles-lexicon"] = compile_lexicon("world-styles-lexicon", regional, regional_pools)
    lexicons["species-lexicon"] = compile_lexicon("species-lexicon", species, species_pools)
    for name, pack in lexicons.items():
        current = {alias.casefold() for alias in pack["poolAliases"]}
        conflict = aliases.intersection(current)
        if conflict:
            parser.error("Duplicate optional alias: " + ", ".join(sorted(conflict)))
        aliases.update(current)
        write(name, pack, args.check)
        print(f"{pack['label']} · {len(pack['pools'])} pools, {len(pack['words'])} words, {len(pack['wordGroups'])} groups")

    styles = StyleSets(lexicons, bundled)
    default_styles = styles.species(species, themes, defaults=True)
    species_defaults = {
        **lexicons["species-lexicon"],
        "label": "内置物种风格",
        "cultureBases": [bundled["id"]],
        "fallbackPools": True,
        "rules": default_styles["rules"],
        "speciesHeraldry": default_styles["speciesHeraldry"],
    }
    write_file(SPECIES_DEFAULTS, species_defaults, args.check)
    sets = [styles.standalone(name, config) for name, config in standalone.items()]
    for pack in (*sets, *styles.regional(regional, regions), styles.species(species, themes)):
        write(pack["id"].split(":")[1], pack, args.check)
        print(f"{pack['label']} · {len(pack['rules'])} naming categories")


def write(name, pack, check):
    write_file(DEST / (name + ".naming.json"), pack, check)


def write_file(path, pack, check):
    data = json.dumps(pack, ensure_ascii=False, indent=2) + "\n"
    # Keep bundled files within the original four-million UTF-16 unit budget.
    if len(data.encode("utf-16-le")) // 2 > 4_000_000:
        data = compact_lexicon(pack)
    if len(data.encode("utf-16-le")) // 2 > 4_000_000:
        raise ValueError(f"{path.name} exceeds the bundled package size budget")
    write_or_check(path, data, check)


def compact_lexicon(pack):
    """Generated lexicons have unit weights and every member belongs to a group."""
    prefix = pack["id"] + ".w-"
    terms = {}
    for word in pack["words"]:
        text = word["text"]
        if "chinese" in word:
            text += "=" + word["chinese"]
        terms[word["id"]] = word["id"].removeprefix(prefix) + "=" + text
    groups = {}
    members = {pool: set() for pool in pack["pools"]}
    for key, group in pack["wordGroups"].items():
        members[group["pool"]].update(group["words"])
        groups[key] = {"pool": group["pool"], "entries": "|".join(terms[k] for k in group["words"])}
    for pool, weights in pack["pools"].items():
        if members[pool] != weights.keys() or any(weight != 1 for weight in weights.values()):
            raise ValueError(f"{pool}: compact layout would drop members or weights")
    return json.dumps({**pack, "words": [], "pools": {}, "wordGroups": groups}, ensure_ascii=False, indent=2) + "\n"


if __name__ == "__main__":
    main()
