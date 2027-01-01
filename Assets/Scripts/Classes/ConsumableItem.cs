using System;
using UnityEngine;

namespace MainGame
{
    [Serializable]
    public class ConsumableItem : IConsumableItem
    {
        public const float CleanlinessIncrease = 0.05f;

        public string _id;
        public string _iconPath;
        public int _price;
        public ConsumableCategory _category;
        public int _moodModifier;
        public int _hungerModifier;
        public int _fatigueModifier;
        public bool _loved;
        public string _smoothieColor;

        [NonSerialized]
        Sprite _icon;

        public static string ConsumableItemJsonPath => $"{Application.streamingAssetsPath}/Consumables.json";

        public string ID => _id;

        public string IconPath => _iconPath;

        public int Price => _price;

        public ConsumableCategory Category => _category;

        public int MoodModifier => _moodModifier;

        public int HungerModifier => _hungerModifier;

        public int FatigueModifier => _fatigueModifier;

        public bool Loved => _loved;

        public virtual Sprite Icon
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
