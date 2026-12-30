using System.Collections.Generic;
using UnityEngine;

namespace MainGame
{
    public class ClothingRenderer : MonoBehaviour
    {
        ClothingManager manager;
        readonly Dictionary<string, List<GameObject>> pieces = new();
        readonly Dictionary<SpriteRenderer, List<ClothingItem>> coveredParts = new();

        void Awake()
        {
            manager = GetComponent<ClothingManager>();
            var anchors = new Dictionary<string, SpriteRenderer>();
            foreach (var part in GetComponentsInChildren<SpriteRenderer>(true))
                anchors[part.name] = part;

            foreach (var item in manager.Items)
            {
                var parts = new List<GameObject>();
                pieces.Add(item.ID, parts);
                if (item.HideParts != null)
                    foreach (var name in item.HideParts)
                    {
                        if (!anchors.TryGetValue(name, out var source)) continue;
                        if (!coveredParts.TryGetValue(source, out var covers))
                            coveredParts[source] = covers = new List<ClothingItem>();
                        covers.Add(item);
                    }
                foreach (var layer in item.Layers)
                {
                    var sprite = Resources.Load<Sprite>(layer.Path);
                    if (!sprite || !anchors.TryGetValue(layer.Anchor, out var anchor))
                    {
                        Debug.LogError($"Invalid clothing layer: {item.ID}, {layer.Anchor}, {layer.Path}", this);
                        continue;
                    }

                    var part = new GameObject(item.ID);
                    part.layer = anchor.gameObject.layer;
                    part.transform.SetParent(anchor.transform, false);
                    part.transform.localPosition = new Vector3(layer.X, layer.Y, 0);
                    part.transform.localScale = Vector3.one * (layer.Width / sprite.bounds.size.x);
                    var renderer = part.AddComponent<SpriteRenderer>();
                    renderer.sprite = sprite;
                    renderer.sharedMaterial = anchor.sharedMaterial;
                    renderer.sortingLayerID = anchor.sortingLayerID;
                    renderer.sortingOrder = layer.Order;
                    parts.Add(part);
                }
            }
        }

        void OnEnable()
        {
            manager.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            manager.Changed -= Refresh;
            foreach (var source in coveredParts.Keys)
                if (source) source.forceRenderingOff = false;
        }

        void Refresh()
        {
            foreach (var (source, covers) in coveredParts)
                source.forceRenderingOff = covers.Exists(item => manager.IsEquipped(item.ID));
            foreach (var pair in pieces)
                foreach (var part in pair.Value)
                    part.SetActive(manager.IsEquipped(pair.Key));
        }
    }
}
