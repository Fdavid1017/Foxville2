public static class NumberPrintExtension
{
    public static string ToPrintFormat(this int value) =>
        value.ToString("N0", new System.Globalization.CultureInfo("hu-HU"));
    
    public static string ToPrintFormat(this float value) =>
        value.ToString("N0", new System.Globalization.CultureInfo("hu-HU"));
}