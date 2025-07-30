using System;
using System.Collections;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;
using Configs;

public class PetController : SingletonBehaviour<PetController>
{
    public PetStats PetStats;

#if DEBUG
    public DateTime SaveTime = DateTime.Now;
    public DateTime LoadTime = DateTime.Now;
#endif

    Animator animator;
    SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;
    SaveController<StatsConfig> statsConfigController;

    new void Awake()
    {
        base.Awake();
        statsConfigController = new SaveController<StatsConfig>(StatsConfig.ConfigLocation, false);
        statsSaveController =
            new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());
        var statsConfigLoaded = statsConfigController.Load(out var statsConfig);
        var statsLoaded = statsSaveController.Load(out var saveData);

        if (!statsConfigLoaded) throw new FileNotFoundException("Stats config cannot be loaded!");

        if (statsLoaded)
        {
            PetStats.UpdateFromSave(saveData, statsConfig);

#if DEBUG
            SaveTime = saveData.SaveTime;
            LoadTime = saveData.LoadTime;
#endif
        }

        SaveStats();
        PetStats.onStatChanged.AddListener(_ => SaveStats());
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        StartCoroutine(PlayRandomHiAnimation());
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

    IEnumerator PlayRandomHiAnimation()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0f, 180f));

            animator.SetTrigger("HiAnimation");
        }
    }
}