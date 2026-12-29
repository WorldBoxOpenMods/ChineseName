using System;
using System.Collections.Generic;
using Chinese_Name.Naming;

namespace Chinese_Name.Heraldry;

internal enum Frame
{
    Seal, Mon, Knot, Shield, Roundshield, Laurel, Spire, Steppe, Star, Lotus, Solar, Lance,
    Terrace, Spiral, Leaf, Forge, Tusk, Cat, Beast, Burrow, Wave, Wing, Flower, Crystal, Gear, Bone, Flame
}

internal enum Palette
{
    Ruby, Wine, Crimson, Copper, Amber, Gold, Ivory, Forest, Emerald, Jade, Turquoise, Azure,
    Royal, Ocean, Night, Ice, Slate, Iron, Sable, Indigo, Violet, Plum, Rose, Moss
}

internal enum Motif
{
    Sun, Moon, Star, Comet, Snow, Flame, Bolt, Cloud, Mountain, River, Wave, Spring,
    Tree, Grove, Pine, Leaf, Bamboo, Wheat, Flower, Plum, Lotus, Rose, Lily, Acorn,
    Bird, Eagle, Dragon, Horse, Wolf, Paw, Deer, Bear, Butterfly, Fish, Snake, Shell,
    Hammer, Anvil, Sword, Axe, Bow, Spear, Helm, Shield, Crown, Tower, Gate, Ship,
    Crystal, Ingot, Pearl, Wheel, Gear, Lantern, Fan, Scroll, Key, Bell, Compass, Eye,
    Knot, Spiral, Cross, Diamond, Arrow, Trident, Heart, Cup, Feather, Wings, Bones, Skull
}

/// <summary>Every input to the rasterizer, including independent decorative variations.</summary>
internal readonly struct CrestDesign : IEquatable<CrestDesign>
{
    internal readonly Frame Frame;
    internal readonly Palette Palette;
    internal readonly Motif Motif;
    internal readonly byte Trim, Division, Ornament;
    internal readonly bool Mirror;

    internal CrestDesign(Frame frame, Palette palette, Motif motif, byte trim, byte division, byte ornament, bool mirror)
    {
        Frame = frame;
        Palette = palette;
        Motif = motif;
        Trim = trim;
        Division = division;
        Ornament = ornament;
        Mirror = mirror;
    }

    private int Code => (int)Frame | ((int)Palette << 5) | ((int)Motif << 10) | (Trim << 17) |
        (Division << 20) | (Ornament << 23) | (Mirror ? 1 << 27 : 0);
    public bool Equals(CrestDesign other) => Code == other.Code;
    public override bool Equals(object other) => other is CrestDesign d && Equals(d);
    public override int GetHashCode() => Code;

    // Preserve the original selection pools if new art is added later.
    private const uint MotifCount = 72;
    private const int PaletteCount = 24;
    // v1 world choices: 16 bits of variation, then one-based palette and motif indices.
    // An unset component still follows its culture or surname.
    internal static int NextColor(int choice, CrestDesign shown) =>
        (choice & ~(31 << 16)) | ((((int)shown.Palette + 1) % PaletteCount + 1) << 16);

    internal static int NextMotif(int choice, CrestDesign shown) =>
        (choice & ~(127 << 21)) | ((((int)shown.Motif + 1) % (int)MotifCount + 1) << 21);
    private static readonly Dictionary<string, Motif> Meanings = new(StringComparer.Ordinal)
    {
        ["日"] = Motif.Sun,
        ["阳"] = Motif.Sun,
        ["月"] = Motif.Moon,
        ["星"] = Motif.Star,
        ["白"] = Motif.Star,
        ["雷"] = Motif.Bolt,
        ["雪"] = Motif.Snow,
        ["云"] = Motif.Cloud,
        ["山"] = Motif.Mountain,
        ["岳"] = Motif.Mountain,
        ["石"] = Motif.Crystal,
        ["江"] = Motif.River,
        ["河"] = Motif.River,
        ["水"] = Motif.Wave,
        ["海"] = Motif.Wave,
        ["李"] = Motif.Tree,
        ["林"] = Motif.Grove,
        ["松"] = Motif.Pine,
        ["木"] = Motif.Tree,
        ["叶"] = Motif.Leaf,
        ["柳"] = Motif.Leaf,
        ["竹"] = Motif.Bamboo,
        ["田"] = Motif.Wheat,
        ["米"] = Motif.Wheat,
        ["花"] = Motif.Flower,
        ["梅"] = Motif.Plum,
        ["朱"] = Motif.Bird,
        ["燕"] = Motif.Bird,
        ["凤"] = Motif.Wings,
        ["龙"] = Motif.Dragon,
        ["马"] = Motif.Horse,
        ["司马"] = Motif.Horse,
        ["熊"] = Motif.Bear,
        ["鹿"] = Motif.Deer,
        ["鱼"] = Motif.Fish,
        ["张"] = Motif.Bow,
        ["武"] = Motif.Sword,
        ["王"] = Motif.Crown,
        ["金"] = Motif.Ingot,
        ["钟"] = Motif.Bell,
        ["诸葛"] = Motif.Fan,
        ["欧阳"] = Motif.Sun,
        ["慕容"] = Motif.Lotus,
        ["方"] = Motif.Diamond,
        ["鹰"] = Motif.Eagle,
        ["城"] = Motif.Tower,
        ["莲"] = Motif.Lotus,
        ["矛"] = Motif.Spear,
        ["涛"] = Motif.Spiral,
        ["锤"] = Motif.Hammer,
        ["战斧"] = Motif.Axe,
        ["猫"] = Motif.Paw,
        ["狼"] = Motif.Wolf,
        ["栗"] = Motif.Acorn,
        ["轮"] = Motif.Gear,
        ["骨"] = Motif.Skull,
        ["火"] = Motif.Flame,
        ["银叶"] = Motif.Leaf,
        ["星汀"] = Motif.Star,
        ["铁砧"] = Motif.Anvil,
        ["铜砧"] = Motif.Anvil,
        ["铁锤"] = Motif.Hammer,
        ["铁脊"] = Motif.Hammer,
        ["獠牙"] = Motif.Bones,
        ["橘林"] = Motif.Paw,
        ["赤原"] = Motif.Axe,
        ["灰狼"] = Motif.Wolf,
        ["岩心"] = Motif.Crystal,
        ["星火"] = Motif.Flame,
        ["史密斯"] = Motif.Hammer,
        ["Smith"] = Motif.Hammer,
        ["伍德"] = Motif.Grove,
        ["Wood"] = Motif.Grove,
        ["希尔"] = Motif.Mountain,
        ["Hill"] = Motif.Mountain,
        ["布鲁克斯"] = Motif.River,
        ["沃尔夫"] = Motif.Wolf
    };

    private static uint Hash(string text, uint seed)
    {
        unchecked
        {
            foreach (char c in text) seed = (seed ^ c) * 16777619u;
            return seed;
        }
    }

    private static uint Mix(uint seed, uint salt)
    {
        unchecked
        {
            uint x = seed ^ salt;
            x ^= x >> 16;
            x *= 0x7feb352du;
            x ^= x >> 15;
            x *= 0x846ca68bu;
            return x ^ (x >> 16);
        }
    }

    private static T Parse<T>(string name, T fallback) where T : struct, Enum =>
        !string.IsNullOrEmpty(name) && name.Length < 48 && char.IsLetter(name[0]) && !name.Contains(",") &&
        Enum.TryParse<T>(name, true, out var result) && Enum.IsDefined(typeof(T), result) ? result : fallback;

    private static string Pick(string[] choices, uint index) =>
        choices == null || choices.Length == 0 ? null : choices[index % choices.Length];

    private static Palette Default(Frame frame, uint index)
    {
        var options = frame switch
        {
            Frame.Seal => "Ruby Jade Wine Night Gold",
            Frame.Mon => "Sable Night Ruby Indigo",
            Frame.Forge or Frame.Gear => "Iron Copper Slate Sable",
            Frame.Tusk or Frame.Bone => "Crimson Wine Iron Sable",
            Frame.Cat or Frame.Flower => "Plum Rose Violet Amber",
            Frame.Leaf or Frame.Burrow => "Forest Moss Jade Emerald",
            Frame.Wing or Frame.Solar => "Royal Ocean Azure Gold",
            Frame.Crystal or Frame.Wave => "Ice Azure Ocean Turquoise",
            Frame.Flame => "Ruby Amber Crimson Copper",
            Frame.Star or Frame.Spire => "Plum Night Indigo Violet",
            _ => "Royal Crimson Emerald Indigo Copper Slate"
        };
        return Parse(Pick(options.Split(' '), index), Palette.Royal);
    }

    internal static CrestDesign Create(string surname, HeraldryProfile profile, int variant = 0)
    {
        Frame frame = profile?.Style switch
        {
            "east-asian-seal" => Frame.Seal,
            "dwarven-metal" => Frame.Forge,
            _ => Parse(profile?.Style, Frame.Shield)
        };
        uint seed = Hash(surname, 2166136261u);
        uint salt = (uint)(variant & 65535);
        if (salt != 0) seed = Mix(seed, salt);
        uint style = Mix(seed, (uint)frame + 0x6f123cb1u);
        uint paint = Mix(style, 0x983e45abu);
        Palette color = Parse(Pick(profile?.Palettes, paint), Default(frame, paint));
        if (salt != 0 || !Meanings.TryGetValue(surname, out var motif))
        {
            uint pick = Mix(seed, 0x6234b297u);
            motif = Parse(Pick(profile?.Motifs, pick), (Motif)(pick % MotifCount));
        }
        int chosenColor = (variant >> 16) & 31, chosenMotif = (variant >> 21) & 127;
        if (chosenColor > 0 && chosenColor <= PaletteCount) color = (Palette)(chosenColor - 1);
        if (chosenMotif > 0 && chosenMotif <= MotifCount) motif = (Motif)(chosenMotif - 1);
        return new CrestDesign(frame, color, motif, (byte)(Mix(style, 1) % 8),
            (byte)(Mix(style, 2) % 6), (byte)(Mix(style, 3) % 16), (Mix(seed, 4) & 1) != 0);
    }
}
