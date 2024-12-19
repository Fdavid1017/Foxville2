using UnityEngine;

namespace MainGame
{
    public interface IInventoryItem
    {
        string ID { get; }
        string IconPath { get; }
        string DisplayName { get; }
        int Price { get; }

        Sprite Icon { get; }
    }

    public interface IConsumableItem : IInventoryItem
    {
        ConsumableCategory Category { get; }
        int MoodModifier { get; }
        int HungerModifier { get; }
        int FatigueModifier { get; }
    }
}