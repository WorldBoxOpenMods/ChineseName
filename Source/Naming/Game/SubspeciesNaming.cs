namespace Chinese_Name.Naming.Game;

internal static class SubspeciesNaming
{
    internal const string InitialPackKey = "chinesename.initial-culture-pack.v1";

    internal static string InitialPack(Actor actor)
    {
        if (actor?.asset?.id != "human" || actor.culture != null || actor.subspecies == null) return null;
        var data = actor.subspecies.data;
        data.get(InitialPackKey, out string pack);
        if (pack != null) return pack;
        var world = WorldNamingStore.LineageWorld();
        if (world == null) return null;
        ulong seed = unchecked((ulong)World.world.map_stats.life_dna ^ (ulong)actor.subspecies.id);
        pack = NamingApi.Current.PickHumanCulturePack(world, seed);
        if (pack != null) data.set(InitialPackKey, pack);
        return pack;
    }
}
