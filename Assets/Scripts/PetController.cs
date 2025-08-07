using System;
using System.Collections;
using System.IO;
using Configs;
using MainGame.FoxParts;
using UnityEngine;
using Random = UnityEngine.Random;

public class PetController : SingletonBehaviour<PetController>
{
    static readonly int HiAnimation = Animator.StringToHash("HiAnimation");

    public PetStats PetStats;
    public FoxEyeParts FoxEyeParts;

    Animator animator;
    SaveController<StatsConfig> statsConfigController;
    SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>> statsSaveController;

    GameObject[] eyeBaseParts => new[]
    {
        FoxEyeParts.leftEye,
        FoxEyeParts.leftEyePupil,
        FoxEyeParts.leftEyelash,
        FoxEyeParts.rightEye,
        FoxEyeParts.rightEyePupil,
        FoxEyeParts.rightEyelash
    };

    GameObject[] eyeLoveParts => new[]
    {
        FoxEyeParts.leftEye,
        FoxEyeParts.leftEyePupil,
        FoxEyeParts.leftEyelash,
        FoxEyeParts.rightEye,
        FoxEyeParts.rightEyePupil,
        FoxEyeParts.rightEyelash
    };

#if DEBUG
    public DateTime SaveTime = DateTime.Now;
    public DateTime LoadTime = DateTime.Now;
#endif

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

            animator.SetTrigger(HiAnimation);
        }
    }

    public void EnableLoveEffect()
    {
        foreach (var part in eyeBaseParts)
        {
            part.SetActive(false);
        }

        foreach (var part in eyeLoveParts)
        {
            part.SetActive(true);
        }
    }

    public void DisableLoveEffect()
    {
        foreach (var part in eyeBaseParts)
        {
            part.SetActive(true);
        }

        foreach (var part in eyeLoveParts)
        {
            part.SetActive(false);
        }
    }
}