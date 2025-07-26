using UnityEngine.Localization;

public static class LocalizationHelper
{
    public static string GetLocalizedString(string table, string key)
    {
        var localizedString = new LocalizedString(table, key);
        return localizedString.GetLocalizedString();
    }
}