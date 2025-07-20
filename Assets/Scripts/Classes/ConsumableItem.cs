using System;
using UnityEngine;

namespace MainGame
{
    [Serializable]
    public class ConsumableItem : IConsumableItem
    {
        public static readonly float CLEANLINESS_INCREASE = 0.05f;
        public static string ConsumableItemJsonPath => $"{Application.streamingAssetsPath}/Consumables.json";

        public string _id;
        public string _iconPath;
        public string _displayName;
        public int _price;
        public ConsumableCategory _category;
        public int _moodModifier = 0;
        public int _hungerModifier = 0;
        public int _fatigueModifier = 0;

        [NonSerialized]
        Sprite _icon = null;

        public string ID => _id;

        public string IconPath => _iconPath;

        public string DisplayName => _displayName;

        public int Price => _price;

        public ConsumableCategory Category => _category;

        public int MoodModifier => _moodModifier;

        public int HungerModifier => _hungerModifier;

        public int FatigueModifier => _fatigueModifier;

        public Sprite Icon
        {
            get
            {
                if (_icon == null)
                {
                    _icon = Resources.Load<Sprite>(IconPath);
                    if (!_icon) throw new ArgumentNullException($"Icon could not be loaded from {IconPath}");
                }

                return _icon;
            }
        }
    }
}