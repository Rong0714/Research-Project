namespace ColourCore;

/// <summary>
/// PROOF OF CONCEPT ONLY. Stands in for the trained LightGBM model so the rest of the
/// system can be built and demonstrated. It turns colour distances into class probabilities
/// and uses the light-colour features to partly compensate for lighting, which is what the
/// real model is expected to learn. Replace with the exported ONNX model in the final app.
/// </summary>
public class SimulatedMlClassifier : IColourClassifier
{
    private const double Temperature = 3.5;
    private const double LightingCompensation = 0.7;

    public string Method => "ML model (simulated)";

    public ClassificationResult Classify(ColourSample sample)
    {
        int r = sample.R, g = sample.G, b = sample.B;

        if (!sample.CorrectionApplied)
        {
            // Partial grey-world style compensation using the light features.
            double mean = (sample.LightR + sample.LightG + sample.LightB) / 3;
            double[] light = [sample.LightR, sample.LightG, sample.LightB];
            double[] gains = light.Select(c => 1 + (Math.Clamp(mean / Math.Max(c, 1e-6), 0.6, 1.6) - 1) * LightingCompensation).ToArray();
            r = ColourConverter.LinearToSrgb(ColourConverter.SrgbToLinear(r) * gains[0]);
            g = ColourConverter.LinearToSrgb(ColourConverter.SrgbToLinear(g) * gains[1]);
            b = ColourConverter.LinearToSrgb(ColourConverter.SrgbToLinear(b) * gains[2]);
        }

        var distances = Palette.DistancesTo(ColourConverter.RgbToLab(r, g, b));
        var weights = distances.Select(d => (d.Name, W: Math.Exp(-d.Distance / Temperature))).ToList();
        double total = weights.Sum(w => w.W);
        var probabilities = weights.Select(w => (w.Name, P: w.W / total)).OrderByDescending(x => x.P).ToList();

        double p1 = probabilities[0].P, p2 = probabilities[1].P;
        bool unclear = p1 < 0.55 || p1 - p2 < 0.15;
        string confidence = p1 > 0.75 ? "High" : p1 > 0.55 ? "Medium" : "Low";

        var scores = probabilities.Take(5)
            .Select(p => new ClassScore(p.Name, p.P, p.P, $"{Math.Round(p.P * 100)}%"))
            .ToList();

        return new ClassificationResult(Method, probabilities[0].Name, probabilities[1].Name, unclear, confidence,
            ColourConverter.ToHex(sample.R, sample.G, sample.B), ColourConverter.RgbToLab(sample.R, sample.G, sample.B), scores);
    }
}
