using System;
using UnityEngine;

public class PetStatsHelper
{
    public readonly PetStatsBase PetStatValues;

    readonly SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;
    int savedMoney;

    public PetStatsHelper()
    {
        statsSaveController =
            new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());

        var statsLoaded = statsSaveController.Load(out var saveData);

        if (!statsLoaded) throw new Exception("Pet stats cannot be loaded!");

        PetStatValues = (PetStatsBase)saveData.data;
        savedMoney = PetStatValues.Money;
    }

    public void Save()
    {
        var saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>
        {
            data = (PetStatsBase.PetStatsSaveWrapper)PetStatValues
        };
        statsSaveController.Save(saveData);
        MoneyFeedback.RecordReward(savedMoney, PetStatValues.Money);
        savedMoney = PetStatValues.Money;
    }

    public static int AwardMoney(int amount)
    {
        if (amount <= 0) return 0;

        try
        {
            var stats = new PetStatsHelper();
            stats.PetStatValues.Money += amount;
            stats.Save();
            return amount;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Minigame reward unavailable: {exception.Message}");
            return 0;
        }
    }
}
