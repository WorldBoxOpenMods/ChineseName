using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using NeoModLoader.services;

namespace Chinese_Name.Compatibility.GodTools;

/// <summary>
/// GodTools v1 asks sources for every row before applying a preset. Keep the complete
/// dataset for the filter pickers, but rank only the requested geographical level.
/// </summary>
internal static class SurnameScopeFilter
{
    internal const string Board = "chinesename:surnames";
    private static FieldInfo _board, _conditions, _display, _condition, _field, _value, _rows, _key;

    internal static bool Install(Type registry)
    {
        try
        {
            Type Api(string name) => registry.Assembly.GetType(GodToolsRankingApi.Namespace + name, true);
            FieldInfo Field(string type, string name) => AccessTools.Field(Api(type), name)
                ?? throw new MissingFieldException(type, name);
            _board = Field("RankingPreset", "BoardID");
            _conditions = Field("RankingPreset", "Conditions");
            _display = Field("RankingPreset", "DisplayConditions");
            _condition = Field("RankingToken", "Condition");
            _field = Field("RankingCondition", "Field");
            _value = Field("RankingCondition", "Value");
            _rows = Field("RankingDataset", "Rows");
            _key = Field("RankingRow", "Key");
            var evaluate = AccessTools.Method(Api("RankingQuery"), "TryEvaluate");
            if (evaluate == null || evaluate.GetParameters()[0].ParameterType != Api("RankingDataset") ||
                evaluate.GetParameters()[1].ParameterType != Api("RankingPreset"))
                throw new MissingMethodException("GodTools RankingQuery.TryEvaluate");
            new Harmony("chinesename.godtools.surname-scope").Patch(evaluate,
                prefix: new HarmonyMethod(typeof(SurnameScopeFilter), nameof(Select)),
                finalizer: new HarmonyMethod(typeof(SurnameScopeFilter), nameof(Restore)));
            return true;
        }
        catch (Exception e)
        {
            LogService.LogWarning("ChineseName: only global surname totals are available with this GodTools version. " + e.Message);
            return false;
        }
    }

    private static void Select(object __0, object __1, out IList __state)
    {
        __state = null;
        if (__1 == null || _board.GetValue(__1) as string != Board) return;
        bool country = false, culture = false;
        // An explicit scope in the ranking predicate is authoritative. Leave the
        // full expression (including OR, NOT and parentheses) to GodTools.
        if (Inspect((IEnumerable)_conditions.GetValue(__1), true)) return;
        if (!(country || culture)) Inspect((IEnumerable)_display.GetValue(__1), false);

        bool Inspect(IEnumerable tokens, bool ranking)
        {
            if (tokens == null) return false;
            foreach (object token in tokens)
            {
                if (token == null) continue;
                var condition = _condition.GetValue(token);
                if (condition == null) continue;
                switch (_field.GetValue(condition) as string)
                {
                    case "chinesename:kingdom": country = true; break;
                    case "chinesename:culture": culture = true; break;
                    case "chinesename:scope":
                        if (ranking) return true;
                        string value = _value.GetValue(condition) as string;
                        country |= value == "kingdom";
                        culture |= value == "culture";
                        break;
                }
            }
            return false;
        }

        var rows = (IList)_rows.GetValue(__0);
        var chosen = (IList)Activator.CreateInstance(rows.GetType());
        foreach (object row in rows)
        {
            var key = (string)_key.GetValue(row);
            bool include = key.StartsWith("kingdom/", StringComparison.Ordinal) ? country :
                key.StartsWith("culture/", StringComparison.Ordinal) ? culture : !(country || culture);
            if (include) chosen.Add(row);
        }
        __state = rows;
        _rows.SetValue(__0, chosen);
    }

    // Restore even on an exception so a second preset can reuse the same capture.
    private static void Restore(object __0, IList __state)
    {
        if (__state != null) _rows.SetValue(__0, __state);
    }
}
