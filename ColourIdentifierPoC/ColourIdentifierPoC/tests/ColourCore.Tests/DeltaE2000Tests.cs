using ColourCore;

namespace ColourCore.Tests;

public class DeltaE2000Tests
{
    // Reference pairs from Sharma, Wu and Dalal (2005), supplementary test data.
    [Theory]
    [InlineData(50.0000, 2.6772, -79.7751, 50.0000, 0.0000, -82.7485, 2.0425)]
    [InlineData(50.0000, 3.1571, -77.2803, 50.0000, 0.0000, -82.7485, 2.8615)]
    [InlineData(50.0000, 2.8361, -74.0200, 50.0000, 0.0000, -82.7485, 3.4412)]
    [InlineData(50.0000, -1.3802, -84.2814, 50.0000, 0.0000, -82.7485, 1.0000)]
    [InlineData(50.0000, -1.1848, -84.8006, 50.0000, 0.0000, -82.7485, 1.0000)]
    [InlineData(50.0000, 2.5000, 0.0000, 73.0000, 25.0000, -18.0000, 27.1492)]
    [InlineData(60.2574, -34.0099, 36.2677, 60.4626, -34.1751, 39.4387, 1.2644)]
    [InlineData(22.7233, 20.0904, -46.6940, 23.0331, 14.9730, -42.5619, 2.0373)]
    public void MatchesPublishedReferenceValues(double l1, double a1, double b1, double l2, double a2, double b2, double expected)
    {
        double actual = DeltaE2000.Compute(new Lab(l1, a1, b1), new Lab(l2, a2, b2));
        Assert.Equal(expected, actual, 4);
    }

    [Fact]
    public void IdenticalColoursHaveZeroDifference()
    {
        var c = new Lab(40, 10, -20);
        Assert.Equal(0, DeltaE2000.Compute(c, c), 6);
    }
}
