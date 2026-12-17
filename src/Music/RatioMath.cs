namespace Melodroid_3.Music;

public static class RatioMath
{
    public static double OctaveNormalize(double r)
    {
        while (r < 1.0) r *= 2.0;
        while (r >= 2.0) r *= 0.5;
        return r;
    }

    // Relative bin distance between two ratios, matching BinOverlaps' c = (hi - lo) / (hi + lo).
    public static double BinDistance(double x, double y)
        => Math.Abs(x - y) / (x + y);

    // Wave pattern length of a fraction set = LCM of its denominators, in units of the
    // reference period. Empty set → 1 (a single reference period).
    public static int WavePatternLength(IEnumerable<Fraction> fractions)
    {
        var lcm = 1;
        foreach (var f in fractions) lcm = IntegerMath.Lcm(lcm, f.Denominator);
        return lcm;
    }

    // The octave [1, 2) is cyclic — 1.0 and 2.0 identify. For v, g both in [1, 2)
    // pick the representative of v across the wrap that lies closest to g, then
    // return the signed relative offset to g. Sign follows the "v above g" → positive
    // convention used elsewhere: wrapUp (v ≈ 1, g ≈ 2) reads positive, wrapDn
    // (v ≈ 2, g ≈ 1) reads negative.
    public static double CircularSignedRelative(double v, double g)
    {
        var direct = (v - g) / g;
        var wrapUp = (2.0 * v - g) / g;
        var wrapDn = (v - 2.0 * g) / (2.0 * g);
        var best = direct;
        if (Math.Abs(wrapUp) < Math.Abs(best)) best = wrapUp;
        if (Math.Abs(wrapDn) < Math.Abs(best)) best = wrapDn;
        return best;
    }
}
