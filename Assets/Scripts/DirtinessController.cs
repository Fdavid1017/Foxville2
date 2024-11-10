using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class DirtinessController : MonoBehaviour
{
    public Sprite[] dirtSplatters;

    [SerializedDictionary("Transform parent", "Sorting Layer")]
    public SerializedDictionary<Transform, int> parents = new SerializedDictionary<Transform, int>();

    public float spawnRange = 1.5f;

    private List<GameObject> spawnedDirts = new List<GameObject>();

    public void ManageSplatters(PetStatsBase stats)
    {
        int splashesNo;
        if (stats.Cleanliness >= 75f)
        {
            splashesNo = 0;
        }
        else if (stats.Cleanliness >= 50f)
        {
            splashesNo = 5;
        }
        else if (stats.Cleanliness >= 25f)
        {
            splashesNo = 7;
        }
        else
        {
            splashesNo = 10;
        }

        Debug.Log("Splatters: " + splashesNo);
        // Manage smell cloud
        // if (stats.Dirtiness >= 0.5f && spawnedSmellyCloud == null)
        // {
        //     spawnedSmellyCloud = Instantiate(smellyCloudParticle, transform);
        // }
        // else if (stats.Dirtiness < 0.5f && spawnedSmellyCloud != null)
        // {
        //     Destroy(spawnedSmellyCloud.gameObject);
        // }

        // Manage fly
        // if (stats.Dirtiness >= 0.5f && spawnedflyGameobject == null)
        // {
        //     spawnedflyGameobject = Instantiate(flyGameobject, transform);
        // }
        // else if (stats.Dirtiness < 0.5f && spawnedflyGameobject != null)
        // {
        //     Destroy(spawnedflyGameobject);
        // }


        // Clear spawned effects if more than needed
        while (spawnedDirts.Count > splashesNo)
        {
            int index = UnityEngine.Random.Range(0, spawnedDirts.Count);
            DestroyImmediate(spawnedDirts[index].gameObject);
            spawnedDirts.RemoveAt(index);
        }

        // Spawn more object if needed
        for (int i = spawnedDirts.Count; i < splashesNo; i++)
        {
            var parentKeys = parents.Keys.ToArray();
            var parent = parentKeys[UnityEngine.Random.Range(0, parentKeys.Length)];

            GameObject newSplash = new GameObject("Splash");
            SpriteRenderer splashSprite = newSplash.AddComponent<SpriteRenderer>();
            splashSprite.sprite = dirtSplatters[UnityEngine.Random.Range(0, dirtSplatters.Length)];
            splashSprite.sortingLayerName = "Fox";
            splashSprite.sortingOrder = parents[parent];
            splashSprite.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            newSplash.transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);
            newSplash.transform.parent = parent;
            newSplash.transform.localPosition = UnityEngine.Random.insideUnitCircle * spawnRange;
            spawnedDirts.Add(newSplash);
        }
    }
}