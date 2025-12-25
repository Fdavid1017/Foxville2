using System;
using System.Linq;
using SaintsField;
using UnityEngine;

namespace MainGame
{
    [CreateAssetMenu(fileName = "NewOutfit", menuName = "Character/Outfit")]
    public class OutfitData : ScriptableObject
    {
        [ReadOnly]
        public readonly Guid id = Guid.NewGuid();

        public string label;
        public BodyPart[] parts;
        public Sprite preview;
        public int price;

        void OnValidate()
        {
            bool isUnique = parts.ToList().Distinct().Count() == parts.Length;
            if (!isUnique)
            {
                Debug.LogWarning($"Outfit <b>'{label}'</b> has <b>duplicate body parts</b> assigned.");
            }
        }
    }
}