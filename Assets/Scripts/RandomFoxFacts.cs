using System.Linq;
using UnityEngine;
using UnityEngine.Localization.Settings;

public static class RandomFoxFacts
{
    public static string GetRandomFact()
    {
        var table = LocalizationSettings.StringDatabase.GetTable("FoxFacts");
        if (table == null || table.Count == 0)
            return string.Empty;

        return table.Values.ElementAt(Random.Range(0, table.Count)).GetLocalizedString();
    }
}
