using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using Chinese_Name.Heraldry;
using Chinese_Name.Naming;
using HarmonyLib;
using NeoModLoader.services;
using UnityEngine.UI;

namespace Chinese_Name.Compatibility.GodTools;

/// <summary>GodTools 1.1.3 requests Source.Icon for every captured row, including hidden scopes.
/// Bind at the recycled portrait instead. Live copies retain the original key string by reference.</summary>
internal static class RankingCrests
{
    private sealed class Badge
    {
        internal string Surname;
        internal HeraldryProfile Profile;
    }

    private static ConditionalWeakTable<string, Badge> _badges = new();
    private static FieldInfo _key, _icon, _frame;
    private static bool _enabled;

    internal static string Key(NamingStatistics.Surname line)
    {
        var key = line.Area.Kind + "/" + line.Area.Id.ToString(CultureInfo.InvariantCulture) + "/" + line.Name;
        if (_enabled)
            _badges.Add(key, new Badge { Surname = line.Name, Profile = NamingCensus.Profile(line.CrestStyle) });
        return key;
    }

    internal static void Clear() => _badges = new ConditionalWeakTable<string, Badge>();

    internal static bool Install(Type registry)
    {
        try
        {
            var window = registry.Assembly.GetType("GodTools.UI.WindowRankings", true);
            var bind = AccessTools.Method(window, "BindPortrait");
            var args = bind?.GetParameters();
            if (args == null || args.Length < 2) return false;
            _icon = AccessTools.Field(args[0].ParameterType, "Icon");
            _frame = args[0].ParameterType.GetField("IconFrame", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            _key = AccessTools.Field(args[1].ParameterType, "Key");
            if (_icon?.FieldType != typeof(Image) || _key?.FieldType != typeof(string)) return false;
            new Harmony("chinesename.godtools.crests").Patch(bind,
                postfix: new HarmonyMethod(typeof(RankingCrests), nameof(Bind)));
            return _enabled = true;
        }
        catch (Exception e)
        {
            LogService.LogWarning("ChineseName: surname portraits unavailable. " + e.Message);
            return false;
        }
    }

    private static void Bind(object __0, object __1)
    {
        if (_key.GetValue(__1) is not string key || !_badges.TryGetValue(key, out var badge)) return;
        // BindPortrait restores the frame each time GodTools recycles this row for another board.
        if (_frame?.GetValue(__0) is Image frame) frame.enabled = false;
        HeraldryService.BindWorld((Image)_icon.GetValue(__0), badge.Surname, badge.Profile);
    }

    internal static void Inspect(string key)
    {
        if (!_badges.TryGetValue(key, out var badge)) return;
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
