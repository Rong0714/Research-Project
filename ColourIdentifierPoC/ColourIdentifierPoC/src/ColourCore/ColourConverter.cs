namespace ColourCore;

/// <summary>Conversions between sRGB, linear RGB, CIELAB and HEX.</summary>
public static class ColourConverter
{
    /// <summary>Converts an 8-bit sRGB channel (0-255) to linear light (0-1).</summary>
    public static double SrgbToLinear(int channel)
    {
        double c = channel / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }

    /// <summary>Converts linear light (0-1) back to an 8-bit sRGB channel (0-255).</summary>
    public static int LinearToSrgb(double linear)
    {
        linear = Math.Clamp(linear, 0.0, 1.0);
        double c = linear <= 0.0031308 ? 12.92 * linear : 1.055 * Math.Pow(linear, 1 / 2.4) - 0.055;
        return (int)Math.Round(c * 255.0);
    }

    /// <summary>Converts an 8-bit sRGB colour to CIELAB (D65).</summary>
    public static Lab RgbToLab(int r, int g, int b)
    {
        double rl = SrgbToLinear(r), gl = SrgbToLinear(g), bl = SrgbToLinear(b);

        double x = (0.4124 * rl + 0.3576 * gl + 0.1805 * bl) / 0.95047;
        double y = 0.2126 * rl + 0.7152 * gl + 0.0722 * bl;
        double z = (0.0193 * rl + 0.1192 * gl + 0.9505 * bl) / 1.08883;

        double fx = F(x), fy = F(y), fz = F(z);
        return new Lab(116 * fy - 16, 500 * (fx - fy), 200 * (fy - fz));

        static double F(double t) => t > 216.0 / 24389.0 ? Math.Cbrt(t) : (24389.0 / 27.0 * t + 16) / 116.0;
    }

    /// <summary>Parses a HEX string such as "#8B5A2B" into its RGB channels.</summary>
    public static (int R, int G, int B) HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        return (Convert.ToInt32(hex[..2], 16), Convert.ToInt32(hex.Substring(2, 2), 16), Convert.ToInt32(hex.Substring(4, 2), 16));
    }

    /// <summary>Formats RGB channels as a HEX string, for example "#8B5A2B".</summary>
    public static string ToHex(int r, int g, int b) => $"#{r:X2}{g:X2}{b:X2}";
}
