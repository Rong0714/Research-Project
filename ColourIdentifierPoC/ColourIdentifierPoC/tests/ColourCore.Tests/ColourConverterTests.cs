using ColourCore;

namespace ColourCore.Tests;

public class ColourConverterTests
{
    [Fact]
    public void WhiteHasLightness100AndNoColour()
    {
        Lab lab = ColourConverter.RgbToLab(255, 255, 255);
        Assert.Equal(100, lab.L, 1);
        Assert.Equal(0, lab.A, 1);
        Assert.Equal(0, lab.B, 1);
    }

    [Fact]
    public void BlackHasLightnessZero()
    {
        Assert.Equal(0, ColourConverter.RgbToLab(0, 0, 0).L, 3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(37)]
    [InlineData(128)]
    [InlineData(255)]
    public void LinearConversionRoundTrips(int channel)
    {
        Assert.Equal(channel, ColourConverter.LinearToSrgb(ColourConverter.SrgbToLinear(channel)));
    }

    [Fact]
    public void HexRoundTrips()
    {
        var (r, g, b) = ColourConverter.HexToRgb("#8B5A2B");
        Assert.Equal("#8B5A2B", ColourConverter.ToHex(r, g, b));
    }
}
