using System;
using System.Collections.Generic;
using System.Globalization;

namespace Chinese_Name.Naming;

/// <summary>One census of living sapients, independent of the game and the rankings UI.</summary>
internal sealed class NamingStatistics
{
    // Most groups contain just one affiliation. Only allocate a set on the second distinct ID.
    internal struct DistinctIds
    {
        private long? _first;
        private HashSet<long> _others;
        internal int Count => _others?.Count ?? (_first.HasValue ? 1 : 0);

        internal void Add(long? id)
        {
            if (!id.HasValue) return;
            _first ??= id;
            if (_first != id) (_others ??= new HashSet<long> { _first.Value }).Add(id.Value);
        }
    }

    internal sealed class Surname
    {
        internal readonly Scope Area;
        internal readonly string Name;
        internal int People, Kings, Leaders, LargestPopulation;
        internal Scope LargestKingdom;
        internal DistinctIds Languages, Subspecies, Clans, Families, Kingdoms, Cities, Cultures;
        internal string CrestStyle { get; private set; }
        private int _votes;
        private Dictionary<string, int> _styles;
        private Dictionary<long, int> _countryCounts;

        internal Surname(Scope area, string name) => (Area, Name) = (area, name);

        private void Vote(string style)
        {
            if (style == null) return;
            if (CrestStyle == null || (_styles == null && style == CrestStyle))
            {
                CrestStyle = style;
                _votes++;
                return;
            }
            _styles ??= new Dictionary<string, int>(StringComparer.Ordinal) { [CrestStyle] = _votes };
            _styles.TryGetValue(style, out int votes);
            _styles[style] = ++votes;
            if (votes > _votes || votes == _votes && string.CompareOrdinal(style, CrestStyle) < 0)
                (CrestStyle, _votes) = (style, votes);
        }

        internal void Record(Scope country, long? culture, long? city, long? language,
            long? subspecies, long? clan, long? family, bool king, bool leader, string crestStyle)
        {
            Vote(crestStyle);
            if (king) Kings++;
            if (leader) Leaders++;
            Kingdoms.Add(country?.Id);
            Cultures.Add(culture);
            Cities.Add(city);
            Languages.Add(language);
            Subspecies.Add(subspecies);
            Clans.Add(clan);
            Families.Add(family);
            if (country == null) return;
            if (LargestKingdom == null || LargestKingdom == country && _countryCounts == null)
            {
                LargestKingdom = country;
                LargestPopulation++;
                return;
            }
            _countryCounts ??= new Dictionary<long, int> { [LargestKingdom.Id] = LargestPopulation };
            _countryCounts.TryGetValue(country.Id, out int count);
            _countryCounts[country.Id] = ++count;
            if (count > LargestPopulation || count == LargestPopulation && country.Id < LargestKingdom.Id)
                (LargestKingdom, LargestPopulation) = (country, count);
        }
    }

    internal sealed class Scope
    {
        internal readonly string Kind;
        internal readonly long Id;
        internal readonly string Name;
        internal readonly Dictionary<string, Surname> Population = new(StringComparer.Ordinal);
        internal int Surnamed, Named, Sharing, Largest;
        internal string Leading;
        private readonly Dictionary<string, int> _names = new(StringComparer.Ordinal);

        internal Scope(string kind, long id, string name)
        {
            Kind = kind;
            Id = id;
            Name = string.IsNullOrWhiteSpace(name) ? "#" + id.ToString(CultureInfo.InvariantCulture) : name;
        }

        internal Surname Add(string surname, string name)
        {
            if (name != null)
            {
                Named++;
                _names.TryGetValue(name, out int previous);
                _names[name] = previous + 1;
                // When a pair first forms, both people count as sharing a name.
                if (previous > 0) Sharing += previous == 1 ? 2 : 1;
            }
            if (surname == null) return null;
            Surnamed++;
            if (!Population.TryGetValue(surname, out var line))
                Population.Add(surname, line = new Surname(this, surname));
            line.People++;
            if (line.People > Largest || line.People == Largest && string.CompareOrdinal(surname, Leading) < 0)
                (Largest, Leading) = (line.People, surname);
            return line;
        }
    }

    internal sealed class FullName
    {
        internal readonly string Name;
        internal int People;
        internal DistinctIds Kingdoms, Cultures;
        internal FullName(string name) => Name = name;
    }

    private readonly Scope _world = new("world", 0, "天下");
    internal Dictionary<string, Surname> Surnames => _world.Population;
    internal int Surnamed => _world.Surnamed;
    internal readonly Dictionary<string, FullName> Names = new(StringComparer.Ordinal);
    internal readonly Dictionary<long, Scope> Kingdoms = new(), Cultures = new(), Cities = new();

    private static Scope Get(Dictionary<long, Scope> scopes, string kind, long? id, string name)
    {
        if (!id.HasValue) return null;
        if (!scopes.TryGetValue(id.Value, out var scope))
            scopes.Add(id.Value, scope = new Scope(kind, id.Value, name));
        return scope;
    }

    internal void Add(string surname, string name, long? kingdom = null, string kingdomName = null,
        long? culture = null, string cultureName = null, long? city = null, long? language = null,
        long? subspecies = null, long? clan = null, long? family = null, bool king = false, bool leader = false,
        string crestStyle = null)
    {
        if (string.IsNullOrWhiteSpace(surname)) surname = null;
        if (string.IsNullOrWhiteSpace(name)) name = null;
        if (name != null)
        {
            if (!Names.TryGetValue(name, out var entry)) Names.Add(name, entry = new FullName(name));
            entry.People++;
            entry.Kingdoms.Add(kingdom);
            entry.Cultures.Add(culture);
        }
        var country = Get(Kingdoms, "kingdom", kingdom, kingdomName);
        var tradition = Get(Cultures, "culture", culture, cultureName);
        Get(Cities, "city", city, null)?.Add(surname, name);
        AddTo(_world, null);
        AddTo(country, name);
        AddTo(tradition, name);

        void AddTo(Scope area, string fullName) => area?.Add(surname, fullName)?.Record(country,
            culture, city, language, subspecies, clan, family, king, leader, crestStyle);
    }
}
