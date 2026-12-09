namespace ColourCore;

/// <summary>
/// Reference (prototype) colours for the 12 colour categories.
/// In the final project these are calculated from the labelled training photos.
/// </summary>
public static class Palette
{
    private static readonly Dictionary<string, string[]> Hex = new()
    {
        ["black"] = ["#141414", "#2A2A2A"],
        ["white"] = ["#F4F4F2", "#E4E4E0"],
        ["grey"] = ["#8A8A8A", "#5E5E5E", "#B5B5B5"],
        ["red"] = ["#C62828", "#9E1B1B", "#E04040"],
        ["orange"] = ["#F08A24", "#E06A10"],
        ["yellow"] = ["#F5D63D", "#E8C020"],
        ["green"] = ["#3C9A45", "#1F6B2C", "#8CC152"],
        ["blue"] = ["#2F63B8", "#1B3A7A", "#6FA3E0"],
        ["purple"] = ["#7B3FA0", "#5A2A80", "#A77BD0"],
        ["pink"] = ["#F2A0BE", "#E0608F"],
        ["brown"] = ["#7A4A28", "#5A3318", "#9A6A3C"],
        ["beige"] = ["#DDC9A3", "#CDB488", "#E9DCC0"],
    };

    /// <summary>Prototype colours per category, converted to CIELAB.</summary>
    public static IReadOnlyDictionary<string, Lab[]> Prototypes { get; } = Hex.ToDictionary(
        kv => kv.Key,
        kv => kv.Value.Select(h =>
        {
            var (r, g, b) = ColourConverter.HexToRgb(h);
            return ColourConverter.RgbToLab(r, g, b);
        }).ToArray());

    /// <summary>Distance from a colour to the nearest prototype of each category, closest first.</summary>
    public static List<(string Name, double Distance)> DistancesTo(Lab colour) =>
        Prototypes
            .Select(kv => (Name: kv.Key, Distance: kv.Value.Min(p => DeltaE2000.Compute(colour, p))))
            .OrderBy(x => x.Distance)
            .ToList();
}
