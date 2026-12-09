namespace ColourCore;

/// <summary>Traditional method: choose the category whose prototype has the smallest CIEDE2000 difference.</summary>
public class DeltaE2000Classifier : IColourClassifier
{
    /// <summary>If the two closest categories are within this many units, the result is unclear.</summary>
    public const double UnclearMargin = 2.0;

    public string Method => "CIEDE2000 matching";

    public ClassificationResult Classify(ColourSample sample)
    {
        Lab lab = ColourConverter.RgbToLab(sample.R, sample.G, sample.B);
        var distances = Palette.DistancesTo(lab);

        double margin = distances[1].Distance - distances[0].Distance;
        string confidence = margin > 8 ? "High" : margin > 4 ? "Medium" : "Low";

        var scores = distances.Take(5)
            .Select(d => new ClassScore(d.Name, d.Distance, Math.Max(0, 1 - d.Distance / 40), d.Distance.ToString("0.0")))
            .ToList();

        return new ClassificationResult(Method, distances[0].Name, distances[1].Name, margin < UnclearMargin,
            confidence, ColourConverter.ToHex(sample.R, sample.G, sample.B), lab, scores);
    }
}
