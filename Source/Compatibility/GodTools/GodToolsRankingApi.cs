using System;
using System.Collections.Generic;
using System.Reflection;
using NeoModLoader.api;
using NeoModLoader.services;

namespace Chinese_Name.Compatibility.GodTools;

/// <summary>GodTools publishes its registry after the four built-in sources are ready.</summary>
internal static class GodToolsRankingApi
{
    private const string Slot = "GodTools.Rankings.Registry/v1";
    internal const string Namespace = "GodTools.Features.Rankings.";
    private static bool _connected;

    internal static void WhenReady(ModDeclare owner)
    {
        var domain = AppDomain.CurrentDomain;
        var published = domain.GetData(Slot);
        if (published is Type registry) Connect(registry);
        else if (published == null || published is Action<Type>)
            domain.SetData(Slot, (Action<Type>)published + Connect);

        void Connect(Type type)
        {
            if (_connected) return;
            _connected = true;
            try
            {
                var valueType = type.Assembly.GetType(Namespace + "RankingValue", true);
                var bridge = typeof(NamingRankings<>).MakeGenericType(valueType);
                ((IProvider)Activator.CreateInstance(bridge, type, owner)).Register();
            }
            catch (Exception e)
            {
                LogService.LogWarning("ChineseName could not register GodTools rankings.");
                LogService.LogException(e);
            }
        }
    }

    internal interface IProvider { void Register(); }
}

// Close TValue over GodTools' own RankingValue type. Reflection is limited to registration.
internal class GodToolsRankingApi<TValue> where TValue : class
{
    private const string GroupId = "chinesename:naming";
    protected const string Prefix = "chinesename:";
    private readonly Type _registry;
    private readonly ModDeclare _owner;
    protected readonly Func<int, string, TValue> Integer;
    protected readonly Func<double, string, string, TValue> Number;
    protected readonly Func<string, string, double?, TValue> Choice;
    protected readonly Func<string, TValue> Text;

    protected GodToolsRankingApi(Type registry, ModDeclare owner)
    {
        _registry = registry;
        _owner = owner;
        Integer = Bind<Func<int, string, TValue>>("Integer");
        Number = Bind<Func<double, string, string, TValue>>("Numeric");
        Choice = Bind<Func<string, string, double?, TValue>>("Choice");
        Text = Bind<Func<string, TValue>>("Text");
    }

    private static T Bind<T>(string name) where T : Delegate =>
        (T)Delegate.CreateDelegate(typeof(T), typeof(TValue).GetMethod(name, BindingFlags.Public | BindingFlags.Static));

    private Type Api(string name) => _registry.Assembly.GetType(GodToolsRankingApi.Namespace + name, true);

    private static void Set(object target, string property, object value) =>
        target.GetType().GetProperty(property).SetValue(target, value);

    private object Definition(string type, string id, string name = null, Type row = null)
    {
        var definition = Activator.CreateInstance(row == null ? Api(type) : Api(type + "`1").MakeGenericType(row));
        Set(definition, "ID", id);
        Set(definition, "Owner", _owner);
        if (name != null) Set(definition, "Name", name);
        return definition;
    }

    private void Register(string method, object definition, Type row = null, string source = null)
    {
        var register = _registry.GetMethod(method, BindingFlags.Public | BindingFlags.Static);
        if (row != null) register = register.MakeGenericMethod(row);
        var args = source == null ? new[] { definition } : new[] { source, definition };
        if (!(bool)register.Invoke(null, args))
            throw new InvalidOperationException($"GodTools rejected {method} for {source} " +
                definition.GetType().GetProperty("ID").GetValue(definition));
    }

    protected void Group() => Register("RegisterGroup", Definition("RankingGroup", GroupId, "姓名"));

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

    protected void Source<T>(string id, Func<IEnumerable<T>> read, Func<T, string> key, Func<T, string> name)
    {
        var source = Definition("RankingSource", id, row: typeof(T));
        Set(source, "Read", read);
        Set(source, "Key", key);
        Set(source, "Name", name);
        if (id == SurnameScopeFilter.Board) Set(source, "Inspect", (Action<string>)RankingCrests.Inspect);
        Register("RegisterSource", source, typeof(T));
    }

    protected void Field<T>(string source, string key, string name, string kind, Func<T, TValue> read,
        string description = null, MetaType? affiliation = null)
    {
        var field = Definition("RankingField", Prefix + key, name, typeof(T));
        Set(field, "IconPath", Icon(key));
        Set(field, "Kind", Enum.Parse(Api("RankingFieldKind"), kind));
        Set(field, "Read", read);
        if (description != null) Set(field, "Description", description);
        if (affiliation.HasValue) Set(field, "AffiliationType", affiliation);
        Register("RegisterField", field, typeof(T), source);
    }

    protected void Board(string id, string name, int order, params string[] columns)
    {
        var board = Definition("RankingBoard", id, name);
        Set(board, "IconPath", Icon(id.Substring(Prefix.Length)));
        Set(board, "SourceID", id);
        Set(board, "GroupID", GroupId);
        Set(board, "Order", order);
        Set(board, "Columns", Array.ConvertAll(columns, key => Prefix + key));
        Set(board, "DefaultSort", Prefix + columns[0]);
        var layout = Activator.CreateInstance(Api("RankingRowLayout"));
        Set(layout, "ShowPortrait", id == SurnameScopeFilter.Board && RankingCrests.Install(_registry));
        Set(board, "RowLayout", layout);
        Register("RegisterBoard", board);
    }
}
