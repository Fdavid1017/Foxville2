using System;
using System.Threading.Tasks;
using JetBrains.Annotations;
using SaintsField;
using UnityEngine;
using UnityEngine.Serialization;

namespace PixelColoring
{
    public class PixelColoringSaveManager : SingletonBehaviour<PixelColoringSaveManager>
    {
        public int saveIntervalSecs = 30;

        [CanBeNull]
        MapData _mapData;

        int _coloredPixelsCount = 0;

        [ReadOnly]
        public float timer;

        [CanBeNull]
        SaveController<MapData> _saveController;

        MinigameRewardConfig config;
        PetStatsHelper petStatsHelper;

        public MapData MapData
        {
            get => _mapData;
            set
            {
                _mapData = value;
                _saveController = new SaveController<MapData>(_mapData!.SavePath, true);
                _coloredPixelsCount = _mapData.GetAllColoredPixel().Count;
            }
        }

        void Awake()
        {
            base.Awake();

            config = new MinigameRewardConfig();
            config.Load();

            petStatsHelper = new PetStatsHelper();
        }

        void Start()
        {
            PixelArtController.OnColorCompleted.AddListener((_) =>
            {
                petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedColorMood;
                petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedColorReward;
                TriggerAutoSave();
            });

            PixelArtController.OnImageCompleted.AddListener(() =>
            {
                petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedColorMood;
                petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedColorReward;

                petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedImageMood;
                petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedImageReward;
                TriggerAutoSave();
            });
        }

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= saveIntervalSecs)
            {
                timer = 0;
                TriggerAutoSave();
            }
        }

        async void TriggerAutoSave()
        {
            if (_saveController == null || _mapData == null) return;

            int coloredPixelsNow = _mapData.GetAllColoredPixel().Count;

            if (coloredPixelsNow == _coloredPixelsCount) return;

            int newlyColoredPixels = coloredPixelsNow - _coloredPixelsCount;

            petStatsHelper.PetStatValues.Money += (newlyColoredPixels * config.PixelColoring.SinglePixelReward);
            petStatsHelper.Save();

            _coloredPixelsCount = coloredPixelsNow;
            await _saveController.SaveAsync(_mapData);
        }
    }
}