using System;

public class PetStatsHelper
{
    public readonly PetStatsBase PetStatValues;

    SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;

    public PetStatsHelper()
    {
        statsSaveController =
            new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());

        var statsLoaded = statsSaveController.Load(out SaveData<PetStatsBase.PetStatsSaveWrapper> saveData);

        if (!statsLoaded)
        {
            throw new Exception("Pet stats cannot be loaded!");
        }

        PetStatValues = (PetStatsBase)saveData.data;
    }

    public void Save()
    {
        SaveData<PetStatsBase.PetStatsSaveWrapper> saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>();
        saveData.data = (PetStatsBase.PetStatsSaveWrapper)PetStatValues;
        statsSaveController.Save(saveData);
    }
}