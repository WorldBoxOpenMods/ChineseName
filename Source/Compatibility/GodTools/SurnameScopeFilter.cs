#if 一米_吃鱼_GODTOOLS
using System;
using global::GodTools.Features.Rankings;

namespace Chinese_Name.Compatibility.GodTools;

internal static class SurnameScopeFilter
{
    internal const string Board = "chinesename:surnames";

    internal static Predicate<string> Prepare(RankingQueryContext query)
    {
        if (query.BoardID != Board) return null;
        bool country = false, culture = false;
        foreach (var term in query.Conditions)
        {
            // Explicit scope expressions (including OR, NOT and parentheses) belong to GodTools.
            if (term.Field == "chinesename:scope") return null;
            country |= term.Field == "chinesename:kingdom";
            culture |= term.Field == "chinesename:culture";
        }

        if (!country && !culture)
            foreach (var term in query.DisplayConditions)
            {
                country |= term.Field == "chinesename:kingdom" || term.Field == "chinesename:scope" && term.Value == "kingdom";
                culture |= term.Field == "chinesename:culture" || term.Field == "chinesename:scope" && term.Value == "culture";
            }

        if (!country && !culture) return key => key.StartsWith("world/", StringComparison.Ordinal);
        return key => country && key.StartsWith("kingdom/", StringComparison.Ordinal) ||
                      culture && key.StartsWith("culture/", StringComparison.Ordinal);
    }
}
#endif
