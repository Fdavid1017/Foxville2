using System;
using System.Threading.Tasks;
using JetBrains.Annotations;
using SaintsField;
using UnityEngine;

namespace PixelColoring
{
    public class PixelColoringSaveManager : SingletonBehaviour<PixelColoringSaveManager>
    {
        public int SaveIntervalSecs = 120;

        [CanBeNull]
        MapData _mapData;

        public MapData MapData
        {
            get => _mapData;
            set
            {
                _mapData = value;
                _saveController = new SaveController<MapData>(_mapData!.SavePath, true);
            }
        }

        [ReadOnly]
        public float _timer;

        [CanBeNull]
        SaveController<MapData> _saveController;

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= SaveIntervalSecs)
            {
                _timer = 0;
                TriggerAutoSave();
            }
        }

        async void TriggerAutoSave()
        {
            if (_saveController == null || _mapData == null) return;

            await _saveController.SaveAsync(_mapData);
        }
    }
}