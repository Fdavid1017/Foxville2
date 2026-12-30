using System;
using System.IO;
using Configs;
using UnityEngine;

public class PetController : SingletonBehaviour<PetController>
{
    public PetStats PetStats;
    static bool startupSicknessChecked;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStartupCheck()
    {
        startupSicknessChecked = false;
    }

    SaveController<StatsConfig> statsConfigController;
    SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;

    new void Awake()
    {
        base.Awake();
        statsConfigController = new SaveController<StatsConfig>(StatsConfig.ConfigLocation, false);
        statsSaveController =
            new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());
        var statsConfigLoaded = statsConfigController.Load(out var statsConfig);
        var statsLoaded = statsSaveController.Load(out var saveData);

        if (!statsConfigLoaded) throw new FileNotFoundException("Stats config cannot be loaded!");

        PetStats.SetConfig(statsConfig);
        if (statsLoaded)
        {
            PetStats.UpdateFromSave(saveData, statsConfig);

#if DEBUG
            SaveTime = saveData.SaveTime;
            LoadTime = saveData.LoadTime;
#endif
        }

        if (!startupSicknessChecked)
        {
            PetStats.RollStartupSickness();
            startupSicknessChecked = true;
        }

        SaveStats();
        PetStats.onStatChanged.AddListener(_ => SaveStats());
    }

    void OnDisable()
    {
        SaveStats();
    }

    void SaveStats()
    {
        var saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>();
        saveData.data = (PetStatsBase.PetStatsSaveWrapper)PetStats;
        statsSaveController.Save(saveData);
    }

#if DEBUG
    public DateTime SaveTime = DateTime.Now;
    public DateTime LoadTime = DateTime.Now;
#endif
}
