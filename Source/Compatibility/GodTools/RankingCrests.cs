#if 一米_吃鱼_GODTOOLS
using System;
using System.Collections.Generic;
using System.Globalization;
using Chinese_Name.Heraldry;
using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;
using UnityEngine.UI;

namespace Chinese_Name.Compatibility.GodTools;

internal static class RankingCrests
{
    // Keep just the captured styles. Scrolling must not trigger a fresh population census.
    private static readonly Dictionary<string, (string Surname, HeraldryProfile Profile)> Badges =
        new(StringComparer.Ordinal);

    internal static string Key(NamingStatistics.Surname line)
    {
        var key = line.Area.Kind + "/" + line.Area.Id.ToString(CultureInfo.InvariantCulture) + "/" + line.Name;
        Badges[key] = (line.Name, NamingCensus.Profile(line.CrestStyle));
        return key;
    }

    internal static void Clear() => Badges.Clear();

    internal static void Bind(string key, Image icon)
    {
        if (Badges.TryGetValue(key, out var badge))
            HeraldryService.BindWorld(icon, badge.Surname, badge.Profile);
    }

    internal static void Unbind(Image icon) => HeraldryService.Bind(icon, null, null);

    internal static void Inspect(string key)
    {
        if (!Badges.TryGetValue(key, out var badge)) return;
        var stats = NamingCensus.Current;
        var parts = key.Split(new[] { '/' }, 3);
        if (!long.TryParse(parts[1], out long id)) return;
        var rows = stats.Surnames;
        if (parts[0] != "world")
        {
            var areas = parts[0] == "kingdom" ? stats.Kingdoms : stats.Cultures;
            if (!areas.TryGetValue(id, out var area)) return;
            rows = area.Population;
        }
        if (rows.TryGetValue(badge.Surname, out var row))
            CrestPanel.Open(row, badge.Profile);
    }
}
#endif
