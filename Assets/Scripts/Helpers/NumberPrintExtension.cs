using System.Globalization;

public static class NumberPrintExtension
{
    public static string ToPrintFormat(this int value)
    {
        return value.ToString("N0", new CultureInfo("hu-HU"));
    }

    public static string ToPrintFormat(this float value)
    {
        return value.ToString("N0", new CultureInfo("hu-HU"));
    }
}