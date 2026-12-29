using System;
using Chinese_Name.Naming.Game;
using HarmonyLib;
using NeoModLoader.api;
using NeoModLoader.services;

namespace Chinese_Name;

internal sealed class ModClass : BasicMod<ModClass>
{
    protected override void OnModLoad()
    {
        WorldNamingStore.Initialize(GetDeclaration().FolderPath);
        NativeNamingGlyphs.Register();
        var harmony = new Harmony(GetDeclaration().UID + ".naming");
        Type[] patches =
        {
            typeof(WorldNamingStore.NewWorld), typeof(VanillaNames.ActorNames), typeof(VanillaNames.FirstName),
            typeof(VanillaNames.CityName), typeof(PlaceNames.Expansion), typeof(PlaceNames.MigrantFounding), typeof(PlaceNames.Rebellion),
            typeof(VanillaNames.Birth), typeof(VanillaNames.CopyIdentity), typeof(VanillaNames.MaterializeIdentity),
            typeof(IndependentNames.WorldNames), typeof(KingdomNames.Founding), typeof(AllianceNames.ManagedCreation),
            typeof(AllianceNames.DirectCreation), typeof(AllianceNames.Founders), typeof(AllianceNames.MemberFallback),
            typeof(IndependentNames.WarName),
            typeof(PlaceNames.CityFounded),
            typeof(IndependentNames.BookName), typeof(IndependentNames.PlotName), typeof(IndependentNames.ArmyName),
            typeof(IndependentNames.SubspeciesName), typeof(SpecialNames.VoidEvent), typeof(SpecialNames.StartupAngles),
            typeof(IndependentNames.ItemOrigin), typeof(IndependentNames.LegendaryName), typeof(IndependentNames.ReforgeName),
            typeof(IndependentNames.UndeadNames),
            typeof(IndependentNames.KingdomMotto), typeof(IndependentNames.ClanMotto), typeof(IndependentNames.AllianceMotto),
            typeof(NamingLineage.HumanCultureFounding), typeof(NamingLineage.CultureSplit),
            typeof(NamingLineage.NewLanguage), typeof(NamingLineage.RenameSkeletonSubspecies),
            typeof(LegacyCultureCards.Load), typeof(LegacyCultureCards.Save),
            typeof(NamingLineage.UpliftName), typeof(NativeSurnameEditor.Attach), typeof(OnomasticsEditor.Keyboard),
            typeof(Heraldry.FamilyCrests),
            typeof(NativeOnomastics.DrawGroup), typeof(NativeOnomastics.BeginArrangementDraw), typeof(NativeNamingTab.ReadDraft), typeof(NativeNamingTab.AttachEditor),
            typeof(NativeNamingTab.DraftPreview), typeof(NativeNamingTab.InvalidatePreview), typeof(NativeNamingTab.CloseWordEditorOnLoad), typeof(NativeNamingTab.WordGroupSelection),
            typeof(NativeNamingTab.BoundGroups), typeof(NativeNamingTab.GlyphPalette), typeof(NativeNamingTab.Categories),
            typeof(NativeNamingTab.ResetGlyphs), typeof(NativeNamingTab.GlyphImport), typeof(NativeNamingTab.PreparePooledGlyph),
            typeof(NativeNamingTab.WordGroupCharacters),
            typeof(OnomasticsEditor.PalettePosition)
        };
        foreach (var patch in patches)
        {
            try { harmony.CreateClassProcessor(patch).Patch(); }
            catch (Exception error)
            {
                LogService.LogWarning("ChineseName could not install " + patch.Name + ". That entry uses vanilla naming.");
                LogService.LogException(error);
            }
        }
    }

    public override void PostInit()
    {
        base.PostInit();
        NamingLineage.ConnectLanguageSplit();
        NativeNamingSettings.Register();
        OnomasticsEditor.RegisterArrangementTooltip();
#if 一米_吃鱼_GODTOOLS
        // GodTools initializes the built-in ranking sources in OnModLoad.
        try { new Compatibility.GodTools.NamingRankings(GetDeclaration()).Register(); }
        catch (Exception error)
        {
            LogService.LogWarning("ChineseName could not register GodTools rankings.");
            LogService.LogException(error);
        }
#endif
    }
}
