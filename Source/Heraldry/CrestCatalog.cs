using System;
using System.Collections.Generic;
using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;

namespace Chinese_Name.Heraldry;

/// <summary>Read only. Resolve active dependencies once per census, never generate a culture or a name.</summary>
internal sealed class CrestCatalog
{
    private readonly WorldNaming _world;
    private readonly Dictionary<string, NamingPack> _active;
    private readonly Dictionary<(string pack, string species), string> _resolved = new();
    private readonly Dictionary<string, HeraldryProfile> _profiles = new(StringComparer.Ordinal);
    private readonly Dictionary<string, HeraldryProfile> _species;
    private const string Classic = "chinesename:classic";

    internal CrestCatalog()
    {
        var service = NamingApi.Current;
        _world = service.ActiveWorld;
        _active = service.ActivePacks(_world);
        _species = service.DescribePackage("chinesename:species-lexicon")?.SpeciesHeraldry;
    }

    internal HeraldryProfile Profile(string key) =>
        key != null && _profiles.TryGetValue(key, out var profile) ? profile : null;

    private NamingPack Pack(string id)
    {
        if (id == null) return null;
        if (!_world.AppliedPresets.TryGetValue(id, out var pack)) _active.TryGetValue(id, out pack);
        return pack?.Supplemental == false ? pack : null;
    }

    private static HeraldryProfile Species(Dictionary<string, HeraldryProfile> choices, string asset)
    {
        if (choices == null || asset == null) return null;
        if (choices.TryGetValue(asset, out var exact)) return exact;
        int longest = 0;
        HeraldryProfile match = null;
        foreach (var pair in choices)
        {
            if (pair.Key.Length <= longest || !pair.Key.EndsWith("*", StringComparison.Ordinal) ||
                !asset.StartsWith(pair.Key.Substring(0, pair.Key.Length - 1), StringComparison.Ordinal)) continue;
            longest = pair.Key.Length;
            match = pair.Value;
        }
        return match;
    }

    internal string Resolve(Actor actor)
    {
        string id = null;
        if (actor.culture != null)
        {
            if (_world.Cultures.TryGetValue(actor.culture.id, out var settings)) id = settings.Pack;
        }
        else if (actor.asset?.id == "human" && actor.subspecies != null)
            actor.subspecies.data.get(SubspeciesNaming.InitialPackKey, out id);

        string asset = actor.culture?.data?.original_actor_asset;
        if (string.IsNullOrEmpty(asset)) asset = actor.asset?.id;
        var lookup = (id, asset);
        if (_resolved.TryGetValue(lookup, out var key)) return key;
        var pack = Pack(id);
        var innate = asset == "human" ? null : Species(_species, asset);
        var chosen = Species(pack?.SpeciesHeraldry, asset);
        if (chosen == null && pack != null && pack.Id != Classic &&
            (pack.Id != "chinesename:fantasy-race-set" || innate == null))
            chosen = pack.Heraldry;
        chosen ??= innate ?? pack?.Heraldry ?? Pack(_world.CulturePack)?.Heraldry ?? Pack(Classic)?.Heraldry;
        key = chosen == null ? "generic" : chosen.Style + "/" +
            string.Join(",", chosen.Palettes ?? Array.Empty<string>()) + "/" +
            string.Join(",", chosen.Motifs ?? Array.Empty<string>());
        _profiles[key] = chosen;
        return _resolved[lookup] = key;
    }

    private const string CustomKey = "chinesename.crest.v1/";
    internal static int Variant(string surname)
    {
        int value = 0;
        World.world?.map_stats?.custom_data?.get(CustomKey + surname, out value);
        return value;
    }

    internal static void Customize(string surname, int variant)
    {
        var map = World.world.map_stats;
        if (variant == 0) map.custom_data?.removeInt(CustomKey + surname);
        else
        {
            map.custom_data ??= new SaveCustomData();
            map.custom_data.set(CustomKey + surname, variant);
        }
    }
}
