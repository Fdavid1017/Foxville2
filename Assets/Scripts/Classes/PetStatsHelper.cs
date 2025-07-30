using System;

public class PetStatsHelper
{
    public readonly PetStatsBase PetStatValues;

    SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;

    public PetStatsHelper()
    {
        statsSaveController =
            new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());

        var statsLoaded = statsSaveController.Load(out var saveData);

        if (!statsLoaded) throw new Exception("Pet stats cannot be loaded!");

        PetStatValues = (PetStatsBase)saveData.data;
    }

    public void Save()
    {
        var saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>();
        saveData.data = (PetStatsBase.PetStatsSaveWrapper)PetStatValues;
        statsSaveController.Save(saveData);
    }
}