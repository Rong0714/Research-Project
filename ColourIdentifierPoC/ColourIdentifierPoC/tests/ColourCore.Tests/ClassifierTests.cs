using ColourCore;

namespace ColourCore.Tests;

public class ClassifierTests
{
    // Neutral (grey) light, as if lighting correction had already been applied.
    private static ColourSample Sample(int r, int g, int b) => new(r, g, b, 0.2, 0.2, 0.2, true);

    [Theory]
    [InlineData(200, 30, 30, "red")]
    [InlineData(40, 90, 180, "blue")]
    [InlineData(245, 245, 243, "white")]
    [InlineData(20, 20, 20, "black")]
    public void DeltaE2000ClassifierNamesClearColours(int r, int g, int b, string expected)
    {
        Assert.Equal(expected, new DeltaE2000Classifier().Classify(Sample(r, g, b)).Top);
    }

    [Theory]
    [InlineData(200, 30, 30, "red")]
    [InlineData(60, 150, 70, "green")]
    public void SimulatedMlClassifierNamesClearColours(int r, int g, int b, string expected)
    {
        Assert.Equal(expected, new SimulatedMlClassifier().Classify(Sample(r, g, b)).Top);
    }

    [Fact]
    public void ProbabilitiesAreBetweenZeroAndOne()
    {
        var result = new SimulatedMlClassifier().Classify(Sample(150, 110, 70));
        Assert.All(result.Scores, s => Assert.InRange(s.Value, 0, 1));
    }
}
