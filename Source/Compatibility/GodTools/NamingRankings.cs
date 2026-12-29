using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Chinese_Name.Naming;
using Chinese_Name.Naming.Game;
using NeoModLoader.api;
using static Chinese_Name.Naming.NamingStatistics;

namespace Chinese_Name.Compatibility.GodTools;

internal sealed class NamingRankings<T> : GodToolsRankingApi<T>, GodToolsRankingApi.IProvider where T : class
{
    private const string Actors = "godtools:actors";
    private const string Global = SurnameScopeFilter.Board;
    private readonly Type _registry;
    private const string Duplicates = Prefix + "duplicate-names";
    private const string ScopeShare = "占本地已记录有效姓氏的在世智慧生物人数的百分比。";
    private static NamingStatistics Stats => NamingCensus.Current;

    public NamingRankings(Type registry, ModDeclare owner) : base(registry, owner) => _registry = registry;

    public void Register()
    {
        Group();
        RegisterSurnames();
        RegisterDuplicates();
        RegisterActors();
        RegisterScope<Kingdom>("godtools:kingdoms", item => Find(Stats.Kingdoms, item.id));
        RegisterScope<City>("godtools:cities", item => Find(Stats.Cities, item.id));
        RegisterScope<Culture>("godtools:cultures", item => Find(Stats.Cultures, item.id));
    }

    private static Scope Find(Dictionary<long, Scope> lookup, long id) =>
        lookup.TryGetValue(id, out var scope) ? scope : null;

    private T Count(int count) => Integer(count, null);
    private T Category(string text) => string.IsNullOrWhiteSpace(text) ? null : Choice(text, text, null);
    private T Affiliation(Scope scope) => scope == null ? null :
        Choice(scope.Id.ToString(CultureInfo.InvariantCulture), scope.Name, null);

    private T Share(int count, int total)
    {
        if (total == 0) return null;
        double percent = 100.0 * count / total;
        return Number(percent, percent.ToString("0.##", CultureInfo.CurrentCulture) + "%", null);
    }

    private void RegisterSurnames()
    {
        bool regional = SurnameScopeFilter.Install(_registry);
        IEnumerable<Surname> Rows()
        {
            var data = Stats;
            foreach (var surname in data.Surnames.Values) yield return surname;
            if (!regional) yield break;
            foreach (var area in data.Kingdoms.Values.Concat(data.Cultures.Values))
                foreach (var surname in area.Population.Values)
                    yield return surname;
        }

        Source<Surname>(Global, Rows, RankingCrests.Key,
            s => s.Area.Kind == "world" ? s.Name : s.Name + " · " + s.Area.Name);
        if (regional)
        {
            Field<Surname>(Global, "scope", "统计范围", "Category", s =>
                Choice(s.Area.Kind, s.Area.Kind switch { "kingdom" => "各国", "culture" => "各文化", _ => "天下" }, null),
                "默认显示天下。筛选国家或文化可直接查看当地排名。");
            Field<Surname>(Global, "kingdom", "国家", "Category",
                s => s.Area.Kind == "kingdom" ? Affiliation(s.Area) : null, affiliation: MetaType.Kingdom);
            Field<Surname>(Global, "culture", "文化", "Category",
                s => s.Area.Kind == "culture" ? Affiliation(s.Area) : null, affiliation: MetaType.Culture);
            Field<Surname>(Global, "global-share", "全球该姓占比", "Number",
                s => Share(s.People, Stats.Surnames[s.Name].People), "本地该姓人数占全球该姓人数的百分比。");
        }
        Field<Surname>(Global, "surname", "姓氏", "Category", s => Category(s.Name));
        Field<Surname>(Global, "population", "人数", "Integer", s => Count(s.People));
        Field<Surname>(Global, "share", "人口占比", "Number", s => Share(s.People, s.Area.Surnamed),
            "占当前范围内有姓人口的百分比。");
        Field<Surname>(Global, "kingdoms", "国家数", "Integer", s => Count(s.Kingdoms.Count));
        Field<Surname>(Global, "cities", "城市数", "Integer", s => Count(s.Cities.Count));
        Field<Surname>(Global, "cultures", "文化数", "Integer", s => Count(s.Cultures.Count));
        Field<Surname>(Global, "languages", "语言数", "Integer", s => Count(s.Languages.Count));
        Field<Surname>(Global, "subspecies", "亚种数", "Integer", s => Count(s.Subspecies.Count));
        Field<Surname>(Global, "clans", "氏族数", "Integer", s => Count(s.Clans.Count));
        Field<Surname>(Global, "families", "家庭数", "Integer", s => Count(s.Families.Count));
        Field<Surname>(Global, "kings", "国王数", "Integer", s => Count(s.Kings));
        Field<Surname>(Global, "leaders", "城主数", "Integer", s => Count(s.Leaders));
        Field<Surname>(Global, "largest-kingdom", "主要分布国", "Category", s => Affiliation(s.LargestKingdom),
            "该姓人口最多的国家。人数相同时取编号较小者。", MetaType.Kingdom);
        Field<Surname>(Global, "concentration", "集中度", "Number",
            s => s.LargestKingdom == null ? null : Share(s.LargestPopulation, s.People),
            "本统计范围内人数最多的国家占该姓人数的百分比。");
        Board(Global, "姓氏榜", 100, "population", "share", "cultures", "clans", "kingdoms");
    }

    private void RegisterDuplicates()
    {
        Source<FullName>(Duplicates, () => Stats.Names.Values.Where(n => n.People >= 2), n => n.Name, n => n.Name);
        Field<FullName>(Duplicates, "full-name", "完整姓名", "Text", n => Text(n.Name));
        Field<FullName>(Duplicates, "population", "同名人数", "Integer", n => Count(n.People));
        Field<FullName>(Duplicates, "kingdoms", "国家数", "Integer", n => Count(n.Kingdoms.Count));
        Field<FullName>(Duplicates, "cultures", "文化数", "Integer", n => Count(n.Cultures.Count));
        Board(Duplicates, "天下同名榜", 400, "population", "kingdoms", "cultures");
    }

    private void RegisterActors()
    {
        Field<Actor>(Actors, "surname", "姓氏", "Category",
            a => NamingCensus.Eligible(a) ? Category(VanillaNames.SurnameOf(a)) : null);
        Field<Actor>(Actors, "given", "给名", "Text",
            a => NamingCensus.Eligible(a) ? Text(VanillaNames.GivenNameOf(a)) : null,
            "根据已保存的姓名部件读取。自定义全名或缺少部件时留空。");
        Field<Actor>(Actors, "has-surname", "是否有姓氏", "Category", a =>
        {
            if (!NamingCensus.Eligible(a) || VanillaNames.SurnameOf(a) is not string surname) return null;
            return string.IsNullOrWhiteSpace(surname) ? Choice("no", "无姓", null) : Choice("yes", "有姓", null);
        }, "尚未记录姓氏时留空。");
        Field<Actor>(Actors, "same-surname", "同姓人数", "Integer", a =>
            NamingCensus.Eligible(a) && VanillaNames.SurnameOf(a) is { Length: > 0 } surname &&
            Stats.Surnames.TryGetValue(surname, out var line) ? Count(line.People) : null, "全球同姓的在世人数，含本人。");
        Field<Actor>(Actors, "same-name", "同名人数", "Integer", a =>
            NamingCensus.Eligible(a) && a.data.name is { Length: > 0 } name &&
            Stats.Names.TryGetValue(name, out var group) ? Count(group.People) : null, "全球同名的在世人数，含本人。");
        Field<Actor>(Actors, "name-length", "姓名长度", "Integer", a =>
            NamingCensus.Eligible(a) && a.data.name is { Length: > 0 } name ?
                Count(new StringInfo(name).LengthInTextElements) : null);
    }

    private void RegisterScope<TEntity>(string source, Func<TEntity, Scope> scope)
    {
        Field<TEntity>(source, "surname-count", "姓氏数量", "Integer", item => Count(scope(item)?.Population.Count ?? 0));
        Field<TEntity>(source, "top-surname", "第一大姓", "Category", item => Category(scope(item)?.Leading),
            "人数相同时按姓氏原文的序号顺序取首项。");
        Field<TEntity>(source, "top-count", "第一大姓人数", "Integer", item => Count(scope(item)?.Largest ?? 0));
        Field<TEntity>(source, "top-share", "第一大姓占比", "Number",
            item => scope(item) is { } local ? Share(local.Largest, local.Surnamed) : null, ScopeShare);
        Field<TEntity>(source, "exclusive-surnames", "独有姓氏数", "Integer", item =>
            Count(scope(item)?.Population.Count(pair => Stats.Surnames[pair.Key].People == pair.Value.People) ?? 0),
            "全球该姓人口全部集中于此的姓氏数量。");
        Field<TEntity>(source, "duplicate-rate", "重名率", "Number",
            item => scope(item) is { } local ? Share(local.Sharing, local.Named) : null,
            "本地有完整姓名的人中，与其他本地居民同名的人所占百分比。同名两人都计入。");
    }
}
