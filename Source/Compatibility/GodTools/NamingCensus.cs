using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;
using Chinese_Name.Heraldry;
using UnityEngine;

namespace Chinese_Name.Compatibility.GodTools;

internal static class NamingCensus
{
    private static NamingStatistics _current;
    private static int _frame;
    private static MapStats _map;
    private static CrestCatalog _catalog;
    internal static HeraldryProfile Profile(string key) => _catalog?.Profile(key);

    internal static void Invalidate()
    {
        _map = null;
        _current = null;
        _catalog = null;
    }

    internal static bool Eligible(Actor actor) => actor?.data != null && actor.asset != null &&
        !actor.asset.is_boat && actor.isAlive() && actor.isSapient();

    // GodTools captures all rows synchronously and owns the longer-lived table cache.
    // A manual refresh on the next frame must work even when world time is paused.
    internal static NamingStatistics Current
    {
        get
        {
            var world = World.world;
            if (_current != null && ReferenceEquals(_map, world?.map_stats) && _frame == Time.frameCount)
                return _current;
            var stats = new NamingStatistics();
            if (world?.map_stats == null || world.units == null) return stats;
            var catalog = new CrestCatalog();
            foreach (var actor in world.units.getSimpleList())
            {
                if (!Eligible(actor)) continue;
                var kingdom = actor.kingdom?.data != null && actor.kingdom.isCiv() ? actor.kingdom : null;
                var culture = actor.culture;
                string surname = VanillaNames.SurnameOf(actor);
                stats.Add(surname, actor.data.name,
                    kingdom?.id, kingdom?.data.name, culture?.id, culture?.data?.name, actor.city?.id,
                    actor.language?.id, actor.subspecies?.id, actor.clan?.id, actor.family?.id,
                    actor.isKing(), actor.isCityLeader(), string.IsNullOrWhiteSpace(surname) ? null : catalog.Resolve(actor));
            }
            _catalog = catalog;
            _map = world.map_stats;
            _frame = Time.frameCount;
            return _current = stats;
        }
    }
}
