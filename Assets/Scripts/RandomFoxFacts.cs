using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;
using Random = System.Random;

public static class RandomFoxFacts
{
    static string[] facts;

    static string FactsJsonPath => $"{Application.streamingAssetsPath}/FoxFacts.json";

    static void SetFactsList()
    {
        if (!File.Exists(FactsJsonPath))
            throw new Exception("Words JSON file not found at " + FactsJsonPath);

        var json = File.ReadAllText(FactsJsonPath);
        facts = JsonConvert.DeserializeObject<string[]>(json);
        if (facts == null || facts.Length == 0)
            throw new Exception("No words found in the JSON file.");
    }

    public static string GetRandomFact()
    {
        if (facts == null || facts.Length == 0) SetFactsList();
        return facts![new Random().Next(0, facts.Length + 1)].ToUpper();
    }
}