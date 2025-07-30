using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace MainGame
{
    public class DirtinessController : MonoBehaviour
    {
        public Sprite[] dirtSplatters;

        [SerializedDictionary("Transform parent", "Sorting Layer")]
        public SerializedDictionary<Transform, int> parents = new();

        public float spawnRange = 1.5f;
        public ParticleSystem smellCloud;
        public ParticleSystem flyParticles;

        List<GameObject> spawnedDirts = new();

        public void ManageSplatters(PetStatsBase stats)
        {
            int splashesNo;
            switch (stats.Cleanliness)
            {
                case >= 75f:
                    splashesNo = 0;
                    break;
                case >= 50f:
                    splashesNo = 8;
                    break;
                case >= 25f:
                    splashesNo = 11;
                    break;
                default:
                    splashesNo = 15;
                    break;
            }

            // Manage smell cloud
            if (stats.Cleanliness <= 50f)
            {
                var particlesMain = smellCloud.main;
                switch (stats.Cleanliness)
                {
                    case >= 25f:
                        particlesMain.maxParticles = 5;
                        break;
                    default:
                        particlesMain.maxParticles = 15;
                        break;
                }

                smellCloud.Play(true);
            }
            else
            {
                smellCloud.Stop(true);
            }

            // Manage fly
            if (stats.Cleanliness <= 35f)
                flyParticles.Play();
            else
                flyParticles.Stop();

            // Clear spawned effects if more than needed
            while (spawnedDirts.Count > splashesNo)
            {
                var index = Random.Range(0, spawnedDirts.Count);
                DestroyImmediate(spawnedDirts[index].gameObject);
                spawnedDirts.RemoveAt(index);
            }

            // Spawn more object if needed
            for (var i = spawnedDirts.Count; i < splashesNo; i++)
            {
                var parentKeys = parents.Keys.ToArray();
                var parent = parentKeys[Random.Range(0, parentKeys.Length)];

                var newSplash = new GameObject("Splash");
                var splashSprite = newSplash.AddComponent<SpriteRenderer>();
                splashSprite.sprite = dirtSplatters[Random.Range(0, dirtSplatters.Length)];
                splashSprite.sortingLayerName = "Fox";
                splashSprite.sortingOrder = parents[parent];
                splashSprite.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                newSplash.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
                newSplash.transform.parent = parent;
                newSplash.transform.localPosition = Random.insideUnitCircle * spawnRange;
                spawnedDirts.Add(newSplash);
            }
        }
    }
}