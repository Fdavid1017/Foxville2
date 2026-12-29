using System.Threading.Tasks;
using JetBrains.Annotations;
using SaintsField;
using UnityEngine;

namespace PixelColoring
{
    public class PixelColoringSaveManager : SingletonBehaviour<PixelColoringSaveManager>
    {
        public int saveIntervalSecs = 30;

        [ReadOnly]
        public float timer;

        int _coloredPixelsCount = 0;

        [CanBeNull]
        MapData _mapData;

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
                _saveController = new SaveController<MapData>(_mapData!.SavePath);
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
            PixelArtController.OnColorCompleted.AddListener(ColorCompleted);
            PixelArtController.OnImageCompleted.AddListener(ImageCompleted);
        }

        void OnDestroy()
        {
            PixelArtController.OnColorCompleted.RemoveListener(ColorCompleted);
            PixelArtController.OnImageCompleted.RemoveListener(ImageCompleted);
        }

        void ColorCompleted(Color32 color)
        {
            petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedColorMood;
            petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedColorReward;
            TriggerAutoSave();
        }

        void ImageCompleted()
        {
            petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedColorMood;
            petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedColorReward;

            petStatsHelper.PetStatValues.Mood += config.PixelColoring.CompletedImageMood;
            petStatsHelper.PetStatValues.Money += config.PixelColoring.CompletedImageReward;
            TriggerAutoSave();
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

        Task pending = Task.CompletedTask;

        public Task Flush() => TriggerAutoSave();

        Task TriggerAutoSave()
        {
            pending = SaveAfter(pending);
            return pending;
        }

        async Task SaveAfter(Task previous)
        {
            await previous;
            if (_saveController == null || _mapData == null) return;

            int coloredPixelsNow = _mapData.GetAllColoredPixel().Count;

            if (coloredPixelsNow == _coloredPixelsCount) return;

            int newlyColoredPixels = coloredPixelsNow - _coloredPixelsCount;

            petStatsHelper.PetStatValues.Money += newlyColoredPixels * config.PixelColoring.SinglePixelReward;
            petStatsHelper.Save();

            _coloredPixelsCount = coloredPixelsNow;
            await _saveController.SaveAsync(_mapData);
        }
    }
}
