namespace ColourCore;

/// <summary>
/// The CIEDE2000 colour-difference formula, following Sharma, Wu and Dalal (2005).
/// Returns how different two CIELAB colours look to a typical observer.
/// </summary>
public static class DeltaE2000
{
    public static double Compute(Lab first, Lab second)
    {
        double l1 = first.L, a1 = first.A, b1 = first.B;
        double l2 = second.L, a2 = second.A, b2 = second.B;

        double c1 = Math.Sqrt(a1 * a1 + b1 * b1);
        double c2 = Math.Sqrt(a2 * a2 + b2 * b2);
        double cBar = (c1 + c2) / 2.0;
        double cBar7 = Math.Pow(cBar, 7);
        double g = 0.5 * (1 - Math.Sqrt(cBar7 / (cBar7 + Math.Pow(25, 7))));

        double a1p = (1 + g) * a1, a2p = (1 + g) * a2;
        double c1p = Math.Sqrt(a1p * a1p + b1 * b1);
        double c2p = Math.Sqrt(a2p * a2p + b2 * b2);
        double h1p = Hue(a1p, b1), h2p = Hue(a2p, b2);

        double dLp = l2 - l1;
        double dCp = c2p - c1p;
        double dhp = 0;
        if (c1p * c2p != 0)
        {
            dhp = h2p - h1p;
            if (dhp > 180) dhp -= 360;
            else if (dhp < -180) dhp += 360;
        }
        double dHp = 2 * Math.Sqrt(c1p * c2p) * Math.Sin(ToRadians(dhp / 2));

        double lBarP = (l1 + l2) / 2.0;
        double cBarP = (c1p + c2p) / 2.0;
        double hBarP = h1p + h2p;
        if (c1p * c2p != 0)
        {
            hBarP = Math.Abs(h1p - h2p) <= 180
                ? (h1p + h2p) / 2.0
                : (h1p + h2p + (h1p + h2p < 360 ? 360 : -360)) / 2.0;
        }

        double t = 1 - 0.17 * Math.Cos(ToRadians(hBarP - 30))
                     + 0.24 * Math.Cos(ToRadians(2 * hBarP))
                     + 0.32 * Math.Cos(ToRadians(3 * hBarP + 6))
                     - 0.20 * Math.Cos(ToRadians(4 * hBarP - 63));
        double dTheta = 30 * Math.Exp(-Math.Pow((hBarP - 275) / 25, 2));
        double cBarP7 = Math.Pow(cBarP, 7);
        double rC = 2 * Math.Sqrt(cBarP7 / (cBarP7 + Math.Pow(25, 7)));
        double sL = 1 + 0.015 * Math.Pow(lBarP - 50, 2) / Math.Sqrt(20 + Math.Pow(lBarP - 50, 2));
        double sC = 1 + 0.045 * cBarP;
        double sH = 1 + 0.015 * cBarP * t;
        double rT = -Math.Sin(ToRadians(2 * dTheta)) * rC;

        double termL = dLp / sL, termC = dCp / sC, termH = dHp / sH;
        return Math.Sqrt(termL * termL + termC * termC + termH * termH + rT * termC * termH);
    }

    private static double Hue(double a, double b)
    {
        if (a == 0 && b == 0) return 0;
        double h = Math.Atan2(b, a) * 180 / Math.PI;
        return h < 0 ? h + 360 : h;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180;
}
