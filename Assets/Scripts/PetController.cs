using System;
using System.IO;
using Configs;
using UnityEngine;

public class PetController : SingletonBehaviour<PetController>
{
    public PetStats PetStats;
    double lastRest;
    DateTime? pausedAt;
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

        if (PetStats.IsSleeping) MainGame.GameState.Instance.CurrentRoom = MainGame.Room.Bedroom;
        if (GetComponent<MainGame.FoxEmotionController>() == null)
            gameObject.AddComponent<MainGame.FoxEmotionController>();
        lastRest = Time.realtimeSinceStartupAsDouble;
        SaveStats();
        PetStats.onStatChanged.AddListener(_ => SaveStats());
    }

    public void SetSleeping(bool sleeping)
    {
        if (PetStats.IsSleeping == sleeping || sleeping && PetStats.Fatigue >= 100) return;
        if (!sleeping) FlushRest();
        if (PetStats.IsSleeping == sleeping) return;
        PetStats.IsSleeping = sleeping;
        lastRest = Time.realtimeSinceStartupAsDouble;
        PetStats.onStatChanged.Invoke(PetStats);
    }

    void Update()
    {
        if (PauseMenu.Blocked)
        {
            lastRest = Time.realtimeSinceStartupAsDouble;
            return;
        }
        if (PetStats.IsSleeping && !pausedAt.HasValue)
            FlushRest();
    }

    void FlushRest()
    {
        var now = Time.realtimeSinceStartupAsDouble;
        var seconds = (float)(now - lastRest);
        lastRest = now;
        PetStats.RestInGame(seconds);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && PetStats.IsSleeping && !pausedAt.HasValue)
        {
            FlushRest();
            if (PetStats.IsSleeping)
            {
                pausedAt = DateTime.UtcNow;
                SaveStats();
            }
        }
        else if (!paused && pausedAt.HasValue)
        {
            var hours = (float)(DateTime.UtcNow - pausedAt.Value).TotalHours;
            pausedAt = null;
            lastRest = Time.realtimeSinceStartupAsDouble;
            PetStats.UpdateStatsByTime(Mathf.Max(0, hours));
        }
    }

    void OnDisable()
    {
        if (pausedAt.HasValue) return;
        if (PetStats.IsSleeping) FlushRest();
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
