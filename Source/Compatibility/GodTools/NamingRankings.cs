#if 一米_吃鱼_GODTOOLS
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;
using NeoModLoader.api;
using global::GodTools.Features.Rankings;
using static global::GodTools.Features.Rankings.RankingValue;
using static Chinese_Name.Naming.NamingStatistics;

namespace Chinese_Name.Compatibility.GodTools;

internal sealed class NamingRankings(ModDeclare owner)
{
    private const string Actors = "godtools:actors";
    private const string Global = SurnameScopeFilter.Board;
    private const string GroupId = "chinesename:naming";
    private const string Prefix = "chinesename:";
    private const string Duplicates = Prefix + "duplicate-names";
    private const string ScopeShare = "占本地已记录有效姓氏的在世智慧生物人数的百分比。";
    private static NamingStatistics Stats => NamingCensus.Current;

    public void Register()
    {
        Require(RankingRegistry.RegisterGroup(new RankingGroup { ID = GroupId, Name = "姓名", Owner = owner }), GroupId);
        RegisterSurnames();
        RegisterDuplicates();
        RegisterActors();
        RegisterScope<Kingdom>("godtools:kingdoms", item => Find(Stats.Kingdoms, item.id));
        RegisterScope<City>("godtools:cities", item => Find(Stats.Cities, item.id));
        RegisterScope<Culture>("godtools:cultures", item => Find(Stats.Cultures, item.id));
    }

    private static Scope Find(Dictionary<long, Scope> lookup, long id) =>
        lookup.TryGetValue(id, out var scope) ? scope : null;

    private static RankingValue Count(int count) => Integer(count);
    private static RankingValue Category(string text) => string.IsNullOrWhiteSpace(text) ? null : Choice(text, text, null);
    private static RankingValue Affiliation(Scope scope) => scope == null ? null :
        Choice(scope.Id.ToString(CultureInfo.InvariantCulture), scope.Name, null);

    private static RankingValue Share(int count, int total)
    {
        if (total == 0) return null;
        double percent = 100.0 * count / total;
        return Numeric(percent, percent.ToString("0.##", CultureInfo.CurrentCulture) + "%", null);
    }

    private void RegisterSurnames()
    {
        IEnumerable<Surname> Rows()
        {
            RankingCrests.Clear();
            var data = Stats;
            foreach (var surname in data.Surnames.Values) yield return surname;
            foreach (var area in data.Kingdoms.Values.Concat(data.Cultures.Values))
                foreach (var surname in area.Population.Values)
                    yield return surname;
        }

        Require(RankingRegistry.RegisterSource(new RankingSource<Surname>
        {
            ID = Global, Owner = owner, Read = Rows, Key = RankingCrests.Key,
            Name = s => s.Area.Kind == "world" ? s.Name : s.Name + " · " + s.Area.Name,
            PrepareRows = SurnameScopeFilter.Prepare,
            BindPortrait = RankingCrests.Bind,
            UnbindPortrait = RankingCrests.Unbind,
            Inspect = RankingCrests.Inspect
        }), Global);
        Field<Surname>(Global, "scope", "统计范围", RankingFieldKind.Category, s =>
            Choice(s.Area.Kind, s.Area.Kind switch { "kingdom" => "各国", "culture" => "各文化", _ => "天下" }, null),
            "默认显示天下。筛选国家或文化可直接查看当地排名。");
        Field<Surname>(Global, "kingdom", "国家", RankingFieldKind.Category,
            s => s.Area.Kind == "kingdom" ? Affiliation(s.Area) : null, affiliation: MetaType.Kingdom);
        Field<Surname>(Global, "culture", "文化", RankingFieldKind.Category,
            s => s.Area.Kind == "culture" ? Affiliation(s.Area) : null, affiliation: MetaType.Culture);
        Field<Surname>(Global, "global-share", "全球该姓占比", RankingFieldKind.Number,
            s => Share(s.People, Stats.Surnames[s.Name].People), "本地该姓人数占全球该姓人数的百分比。");
        Field<Surname>(Global, "surname", "姓氏", RankingFieldKind.Category, s => Category(s.Name));
        Field<Surname>(Global, "population", "人数", RankingFieldKind.Integer, s => Count(s.People));
        Field<Surname>(Global, "share", "人口占比", RankingFieldKind.Number, s => Share(s.People, s.Area.Surnamed),
            "占当前范围内有姓人口的百分比。");
        Field<Surname>(Global, "kingdoms", "国家数", RankingFieldKind.Integer, s => Count(s.Kingdoms.Count));
        Field<Surname>(Global, "cities", "城市数", RankingFieldKind.Integer, s => Count(s.Cities.Count));
        Field<Surname>(Global, "cultures", "文化数", RankingFieldKind.Integer, s => Count(s.Cultures.Count));
        Field<Surname>(Global, "languages", "语言数", RankingFieldKind.Integer, s => Count(s.Languages.Count));
        Field<Surname>(Global, "subspecies", "亚种数", RankingFieldKind.Integer, s => Count(s.Subspecies.Count));
        Field<Surname>(Global, "clans", "氏族数", RankingFieldKind.Integer, s => Count(s.Clans.Count));
        Field<Surname>(Global, "families", "家庭数", RankingFieldKind.Integer, s => Count(s.Families.Count));
        Field<Surname>(Global, "kings", "国王数", RankingFieldKind.Integer, s => Count(s.Kings));
        Field<Surname>(Global, "leaders", "城主数", RankingFieldKind.Integer, s => Count(s.Leaders));
        Field<Surname>(Global, "largest-kingdom", "主要分布国", RankingFieldKind.Category, s => Affiliation(s.LargestKingdom),
            "该姓人口最多的国家。人数相同时取编号较小者。", MetaType.Kingdom);
        Field<Surname>(Global, "concentration", "集中度", RankingFieldKind.Number,
            s => s.LargestKingdom == null ? null : Share(s.LargestPopulation, s.People),
            "本统计范围内人数最多的国家占该姓人数的百分比。");
        Board(Global, "姓氏榜", 100, "population", "share", "cultures", "clans", "kingdoms");
    }

    private void RegisterDuplicates()
    {
        Require(RankingRegistry.RegisterSource(new RankingSource<FullName>
        {
            ID = Duplicates, Owner = owner, Read = () => Stats.Names.Values.Where(n => n.People >= 2),
            Key = n => n.Name, Name = n => n.Name
        }), Duplicates);
        Field<FullName>(Duplicates, "full-name", "完整姓名", RankingFieldKind.Text, n => Text(n.Name));
        Field<FullName>(Duplicates, "population", "同名人数", RankingFieldKind.Integer, n => Count(n.People));
        Field<FullName>(Duplicates, "kingdoms", "国家数", RankingFieldKind.Integer, n => Count(n.Kingdoms.Count));
        Field<FullName>(Duplicates, "cultures", "文化数", RankingFieldKind.Integer, n => Count(n.Cultures.Count));
        Board(Duplicates, "天下同名榜", 400, "population", "kingdoms", "cultures");
    }

    private void RegisterActors()
    {
        Field<Actor>(Actors, "surname", "姓氏", RankingFieldKind.Category,
            a => NamingCensus.Eligible(a) ? Category(VanillaNames.SurnameOf(a)) : null);
        Field<Actor>(Actors, "given", "给名", RankingFieldKind.Text,
            a => NamingCensus.Eligible(a) ? Text(VanillaNames.GivenNameOf(a)) : null,
            "根据已保存的姓名部件读取。自定义全名或缺少部件时留空。");
        Field<Actor>(Actors, "has-surname", "是否有姓氏", RankingFieldKind.Category, a =>
        {
            if (!NamingCensus.Eligible(a) || VanillaNames.SurnameOf(a) is not string surname) return null;
            return string.IsNullOrWhiteSpace(surname) ? Choice("no", "无姓", null) : Choice("yes", "有姓", null);
        }, "尚未记录姓氏时留空。");
        Field<Actor>(Actors, "same-surname", "同姓人数", RankingFieldKind.Integer, a =>
            NamingCensus.Eligible(a) && VanillaNames.SurnameOf(a) is { Length: > 0 } surname &&
            Stats.Surnames.TryGetValue(surname, out var line) ? Count(line.People) : null, "全球同姓的在世人数，含本人。");
        Field<Actor>(Actors, "same-name", "同名人数", RankingFieldKind.Integer, a =>
            NamingCensus.Eligible(a) && a.data.name is { Length: > 0 } name &&
            Stats.Names.TryGetValue(name, out var group) ? Count(group.People) : null, "全球同名的在世人数，含本人。");
        Field<Actor>(Actors, "name-length", "姓名长度", RankingFieldKind.Integer, a =>
            NamingCensus.Eligible(a) && a.data.name is { Length: > 0 } name ?
                Count(new StringInfo(name).LengthInTextElements) : null);
    }

    private void RegisterScope<TEntity>(string source, Func<TEntity, Scope> scope)
    {
        Field<TEntity>(source, "surname-count", "姓氏数量", RankingFieldKind.Integer, item => Count(scope(item)?.Population.Count ?? 0));
        Field<TEntity>(source, "top-surname", "第一大姓", RankingFieldKind.Category, item => Category(scope(item)?.Leading),
            "人数相同时按姓氏原文的序号顺序取首项。");
        Field<TEntity>(source, "top-count", "第一大姓人数", RankingFieldKind.Integer, item => Count(scope(item)?.Largest ?? 0));
        Field<TEntity>(source, "top-share", "第一大姓占比", RankingFieldKind.Number,
            item => scope(item) is { } local ? Share(local.Largest, local.Surnamed) : null, ScopeShare);
        Field<TEntity>(source, "exclusive-surnames", "独有姓氏数", RankingFieldKind.Integer, item =>
            Count(scope(item)?.Population.Count(pair => Stats.Surnames[pair.Key].People == pair.Value.People) ?? 0),
            "全球该姓人口全部集中于此的姓氏数量。");
        Field<TEntity>(source, "duplicate-rate", "重名率", RankingFieldKind.Number,
            item => scope(item) is { } local ? Share(local.Sharing, local.Named) : null,
            "本地有完整姓名的人中，与其他本地居民同名的人所占百分比。同名两人都计入。");
    }

    private static void Require(bool success, string id)
    {
        if (!success) throw new InvalidOperationException("GodTools rejected " + id);
    }

    private void Field<TRow>(string source, string key, string name, RankingFieldKind kind,
        Func<TRow, RankingValue> read, string description = null, MetaType? affiliation = null)
    {
        Require(RankingRegistry.RegisterField(source, new RankingField<TRow>
        {
            ID = Prefix + key, Name = name, Kind = kind, Owner = owner, IconPath = Icon(key),
            Read = read, Description = description, AffiliationType = affiliation
        }), source + "/" + key);
    }

    private void Board(string id, string name, int order, params string[] columns)
    {
        Require(RankingRegistry.RegisterBoard(new RankingBoard
        {
            ID = id, SourceID = id, GroupID = GroupId, Name = name, Owner = owner,
            IconPath = Icon(id.Substring(Prefix.Length)), Order = order,
            Columns = Array.ConvertAll(columns, key => Prefix + key), DefaultSort = Prefix + columns[0],
            RowLayout = new RankingRowLayout { ShowPortrait = id == Global, ShowPortraitFrame = false }
        }), id);
    }

    private static string Icon(string key) => "ui/icons/icon" + (key switch
    {
        "surnames" or "surname" or "surname-count" or "families" => "FamilyList",
        "kingdom" or "kingdoms" or "largest-kingdom" => "KingdomList",
        "culture" or "cultures" => "CultureList",
        "cities" => "CityList",
        "languages" => "LanguageList",
        "subspecies" => "SubspeciesList",
        "clans" or "same-surname" => "ClanList",
        "kings" or "top-surname" => "Crown",
        "leaders" => "Leaders",
        "global-share" => "WorldLog",
        "scope" => "Books",
        "concentration" or "exclusive-surnames" => "FavoriteStar",
        "duplicate-names" or "same-name" or "duplicate-rate" => "Inspect",
        "full-name" or "given" => "Edit",
        "name-length" => "Levels",
        "has-surname" => "Books",
        "population" or "top-count" => "Population",
        _ => "Statistics"
    });
}
#endif
