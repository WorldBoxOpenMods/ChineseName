namespace Chinese_Name.Naming;

/// <summary>Optional, data-only preferences for a naming pack. Unknown choices fall back to the defaults.</summary>
public sealed class HeraldryProfile
{
    public string Style { get; set; }
    public string[] Palettes { get; set; }
    public string[] Motifs { get; set; }
}
