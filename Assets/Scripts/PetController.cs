using System;
using System.Collections;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;
using Configs;

namespace MainGame
{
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

        private void Awake()
        {
            base.Awake();
            statsConfigController = new SaveController<StatsConfig>(StatsConfig.ConfigLocation, false);
            statsSaveController =
                new SaveController<SaveData<PetStatsBase.PetStatsSaveWrapper>>(PetStats.GetSaveLocation());
            var statsConfigLoaded = statsConfigController.Load(out StatsConfig statsConfig);
            var statsLoaded = statsSaveController.Load(out SaveData<PetStatsBase.PetStatsSaveWrapper> saveData);

            if (!statsConfigLoaded) throw new FileNotFoundException("Stats config cannot be loaded!");

            if (statsLoaded)
            {
                PetStats = new PetStats(saveData, statsConfig);

#if DEBUG
                SaveTime = saveData.SaveTime;
                LoadTime = saveData.LoadTime;
#endif
            }
            else
            {
                PetStats = new PetStats();
            }

            SaveStats();
            PetStats.onStatChanged.AddListener(_ => SaveStats());
        }

        private void Start()
        {
            this.animator = this.GetComponent<Animator>();
            StartCoroutine(PlayRandomHiAnimation());
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                PetStats.Hunger -= 10;
            }
        }

        private void OnDisable()
        {
            SaveStats();
        }

        private void SaveStats()
        {
            SaveData<PetStatsBase.PetStatsSaveWrapper> saveData = new SaveData<PetStatsBase.PetStatsSaveWrapper>();
            saveData.data = (PetStatsBase.PetStatsSaveWrapper)PetStats;
            statsSaveController.Save(saveData);
        }

        private IEnumerator PlayRandomHiAnimation()
        {
            while (true)
            {
                yield return new WaitForSeconds(Random.Range(0f, 180f));

                animator.SetTrigger("HiAnimation");
            }
        }
    }
}