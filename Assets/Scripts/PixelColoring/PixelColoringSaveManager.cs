using System.Threading.Tasks;
using System;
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
        int pendingMoney;
        float pendingMood;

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
                _saveController = new SaveController<MapData>(_mapData!.SavePath, atomic: true);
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
            pendingMood += config.PixelColoring.CompletedColorMood;
            if (_mapData[color].Count >= config.PixelColoring.MinimumColorPixels)
                pendingMoney += config.PixelColoring.CompletedColorReward;
            SaveInBackground();
        }

        void ImageCompleted(Color32 lastColor)
        {
            pendingMood += config.PixelColoring.CompletedImageMood;
            if (_mapData.Width * _mapData.Height >= config.PixelColoring.MinimumImagePixels)
                pendingMoney += config.PixelColoring.CompletedImageReward;

            ColorCompleted(lastColor);
        }

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= saveIntervalSecs)
            {
                timer = 0;
                SaveInBackground();
            }
        }

        Task pending = Task.CompletedTask;

        public Task Flush()
        {
            pending = SaveAfter(pending);
            return pending;
        }

        async void SaveInBackground()
        {
            try { await Flush(); }
            catch (Exception exception) { Debug.LogWarning($"Pixel Coloring save: {exception.Message}", this); }
        }

        async Task SaveAfter(Task previous)
        {
            try { await previous; }
            catch (Exception) { }

            if (!this || _saveController == null || _mapData == null) return;

            int coloredPixelsNow = _mapData.GetAllColoredPixel().Count;
            int money = pendingMoney;
            float mood = pendingMood;
            if (coloredPixelsNow == _coloredPixelsCount && money == 0 && mood == 0) return;

            await _saveController.SaveAsync(_mapData.CreateSaveSnapshot());
            int pixelsPerCoin = config.PixelColoring.PixelsPerCoin;
            int pixelMoney = 0;
            if (pixelsPerCoin > 0)
                pixelMoney = coloredPixelsNow / pixelsPerCoin - _coloredPixelsCount / pixelsPerCoin;

            var stats = petStatsHelper.PetStatValues;
            int oldMoney = stats.Money;
            float oldMood = stats.Mood;
            stats.Money += money + pixelMoney;
            stats.Mood += mood;
            try { petStatsHelper.Save(); }
            catch (Exception)
            {
                stats.Money = oldMoney;
                stats.Mood = oldMood;
                throw;
            }

            _coloredPixelsCount = coloredPixelsNow;
            pendingMoney -= money;
            pendingMood -= mood;
        }
    }
}
