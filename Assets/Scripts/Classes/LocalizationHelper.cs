using UnityEngine.Localization;

public static class LocalizationHelper
{
    public static string GetLocalizedString(string table, string key, params object[] arguments)
    {
        var localizedString = new LocalizedString(table, key);
        return arguments == null || arguments.Length == 0
            ? localizedString.GetLocalizedString()
            : localizedString.GetLocalizedString(arguments);
    }
}
