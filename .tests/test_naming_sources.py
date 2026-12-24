"""Source-level regressions for the published naming IDs and per-style overrides."""
import copy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "Tools"))

import default_pack
import variant_packs as variants
from naming_sources import CATALOGS


class NamingSources(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.classic, cls.western = default_pack.build()
        cls.world, cls.regions, pools = variants.catalog(CATALOGS / "world")
        cls.species, cls.themes, species_pools = variants.catalog(CATALOGS / "species")
        cls.lexicons = {
            "world-styles-lexicon": variants.compile_lexicon("world-styles-lexicon", cls.world, pools),
            "species-lexicon": variants.compile_lexicon("species-lexicon", cls.species, species_pools),
        }
        cls.styles = variants.StyleSets(cls.lexicons, cls.classic)

    def test_published_references(self):
        self.assertIn("chinesename:surname.6b27-9633", self.classic["pools"]["chinesename:surname"])
        self.assertEqual(self.western["requires"], {"chinesename:classic": 1})
        for namespace, group, word in [
            ("world-styles", "french.given.masculine", "fef08169622d685134b7"),
            ("species", "dwarf.given.marks", "cdc9577809ffe45d66d1"),
        ]:
            pack = self.lexicons[namespace + "-lexicon"]
            pool = pack["id"] + "." + group.rsplit(".", 1)[0]
            word_id = pack["id"] + ".w-" + word
            self.assertEqual(pack["wordGroups"][group]["pool"], pool)
            self.assertIn(word_id, pack["wordGroups"][group]["words"])
            self.assertEqual(pack["pools"][pool][word_id], 1)

    def test_regional_override_is_local(self):
        profiles = copy.deepcopy(self.regions)
        profiles["french"]["rules"]["person"].reverse()
        lexicons = self.lexicons.copy()
        lexicon = self.lexicons["world-styles-lexicon"]
        local = lexicon["id"] + ".french.motto"
        shared = lexicon["id"] + ".europe.motto"
        lexicons["world-styles-lexicon"] = {
            **lexicon, "pools": {**lexicon["pools"], local: lexicon["pools"][shared]}}
        changed = variants.StyleSets(lexicons, self.classic)
        before = {p["id"]: p for p in self.styles.regional(self.world, self.regions)}
        after = {p["id"]: p for p in changed.regional(self.world, profiles)}
        french = "chinesename:world-french-set"
        self.assertEqual([k for k in before if before[k] != after[k]], [french])
        self.assertEqual(after[french]["rules"]["worldbox:person"][0]["parts"][0]["id"], "surname")
        self.assertEqual(before[french]["rules"]["worldbox:motto"][0]["parts"][0]["pool"], shared)
        self.assertEqual(after[french]["rules"]["worldbox:motto"][0]["parts"][0]["pool"], local)

    def test_species_override_reaches_both_packs(self):
        profiles = copy.deepcopy(self.themes)
        profiles["dwarf"]["rules"]["city"][1]["literal"] = "厅"
        for defaults in (True, False):
            result = self.styles.species(self.species, profiles, defaults=defaults)
            cities = {r["id"]: r for r in result["rules"]["worldbox:city"]}
            self.assertEqual(cities["species-set.dwarf"]["parts"][1]["literal"], "厅")
            self.assertEqual(cities["species-set.elf"]["parts"][1]["literal"], "庭")
            self.assertEqual("species-set.common" in cities, not defaults)

    def test_missing_pool_is_an_error(self):
        profiles = copy.deepcopy(self.regions)
        profiles["french"]["rules"]["person"][0]["pool"] = "typo"
        with self.assertRaisesRegex(ValueError, "unknown pool typo"):
            list(self.styles.regional(self.world, profiles))


if __name__ == "__main__":
    unittest.main()
