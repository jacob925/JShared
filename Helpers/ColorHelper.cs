using Color = System.Drawing.Color;

namespace Helpers;

public static class ColorHelper
{
    public static Color ContrastingColor(this Color color)
    {
        double luminosity = (0.2126 * color.R + 0.7152 * color.G + 0.0722 * color.B) / color.A;
        return luminosity > 0.4 ? LightContrastingColor : DarkContrastingColor;

    }

    /// <summary>
    /// Get the hex representation of a color. This should conform to standard CSS values.
    /// </summary>
    /// <param name="c">The supplied color</param>
    /// <returns>a hex string representing the given color</returns>
    public static string ToHex(this Color c)
    {
        if (c.A != 255)
            return $"#{c.A:X2}{c.R:X2}{c.G:X2}{c.B:X2}";
        return $"#{c.R:X2}{c.G:X2}{c.B:X2}";
    }

    public static Color LightContrastingColor = Color.Black;
    public static Color DarkContrastingColor = Color.White;
}