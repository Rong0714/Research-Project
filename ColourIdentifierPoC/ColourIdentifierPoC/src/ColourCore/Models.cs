namespace ColourCore;

/// <summary>
/// Input to a classifier: the representative colour of the tapped area and the
/// estimated light colour of the whole photo (average linear R, G and B).
/// </summary>
public record ColourSample(int R, int G, int B, double LightR, double LightG, double LightB, bool CorrectionApplied);

/// <summary>One row of the score list shown to the user.</summary>
public record ClassScore(string Name, double Value, double Bar, string Label);

/// <summary>The result of identifying a colour.</summary>
public record ClassificationResult(
    string Method,
    string Top,
    string Second,
    bool IsUnclear,
    string Confidence,
    string Hex,
    Lab Lab,
    IReadOnlyList<ClassScore> Scores);

/// <summary>Common interface so the app can swap between identification methods.</summary>
public interface IColourClassifier
{
    string Method { get; }
    ClassificationResult Classify(ColourSample sample);
}
