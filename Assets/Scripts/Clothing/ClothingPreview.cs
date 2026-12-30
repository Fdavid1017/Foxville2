using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MainGame
{
    public class ClothingPreview : MonoBehaviour
    {
        const int PreviewLayer = 31;
        static readonly Vector3 PreviewOrigin = new Vector3(10000, 10000, 0);

        class Copy
        {
            public SpriteRenderer Source;
            public SpriteRenderer Renderer;
            public ClothingItem Item;
            public List<ClothingItem> Covers;
        }

        readonly List<Copy> copies = new();
        readonly List<(SpriteMask source, SpriteMask target)> masks = new();
        readonly Dictionary<string, SpriteRenderer> anchors = new();
        ClothingManager manager;
        ClothingItem selected;
        GameObject root;
        Camera previewCamera;
        Material material;
        public RenderTexture Texture { get; private set; }

        void Awake()
        {
            manager = GetComponent<ClothingManager>();
            var items = new Dictionary<string, ClothingItem>();
            foreach (var item in manager.Items)
                items[item.ID] = item;

            root = new GameObject("Clothing preview") { hideFlags = HideFlags.DontSave };
            material = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.DontSave };
            foreach (var source in GetComponentsInChildren<SpriteRenderer>(true))
            {
                items.TryGetValue(source.name, out var item);
                if (item == null) anchors[source.name] = source;
                var part = new GameObject(source.name) { layer = PreviewLayer };
                part.transform.SetParent(root.transform, false);
                var renderer = part.AddComponent<SpriteRenderer>();
                renderer.sharedMaterial = material;
                var copy = new Copy { Source = source, Renderer = renderer, Item = item };
                if (item == null)
                    copy.Covers = items.Values.Where(i => i.HideParts != null && i.HideParts.Contains(source.name)).ToList();
                copies.Add(copy);
            }

            foreach (var source in GetComponentsInChildren<SpriteMask>(true))
            {
                var part = new GameObject(source.name + " mask") { layer = PreviewLayer };
                part.transform.SetParent(root.transform, false);
                var mask = part.AddComponent<SpriteMask>();
                mask.isCustomRangeActive = source.isCustomRangeActive;
                mask.frontSortingLayerID = source.frontSortingLayerID;
                mask.backSortingLayerID = source.backSortingLayerID;
                mask.frontSortingOrder = source.frontSortingOrder;
                mask.backSortingOrder = source.backSortingOrder;
                mask.alphaCutoff = source.alphaCutoff;
                masks.Add((source, mask));
            }

            var cameraObject = new GameObject("Clothing preview camera") { layer = PreviewLayer };
            cameraObject.transform.SetParent(root.transform, false);
            previewCamera = cameraObject.AddComponent<Camera>();
            previewCamera.orthographic = true;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = Color.clear;
            previewCamera.cullingMask = 1 << PreviewLayer;
            previewCamera.nearClipPlane = 0.1f;
            previewCamera.farClipPlane = 100;
            Texture = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32)
            {
                name = "Clothing preview",
                antiAliasing = 4,
                hideFlags = HideFlags.DontSave
            };
            Texture.Create();
            previewCamera.targetTexture = Texture;
            Sync();
            Frame();
        }

        public void Show(ClothingItem item)
        {
            selected = item;
            Sync();
            Frame();
        }

        void LateUpdate() => Sync();

        Vector3 PreviewPosition(Vector3 position) => PreviewOrigin + position - transform.position;

        void Sync()
        {
            foreach (var (source, target) in masks)
            {
                target.enabled = source && source.enabled && source.gameObject.activeInHierarchy;
                if (!target.enabled) continue;
                target.sprite = source.sprite;
                CopyTransform(source.transform, target.transform);
            }
            foreach (var copy in copies)
            {
                var source = copy.Source;
                var renderer = copy.Renderer;
                if (!source) { renderer.enabled = false; continue; }
                var active = copy.Item == null
                    ? source.gameObject.activeInHierarchy
                    : source.transform.parent.gameObject.activeInHierarchy && Visible(copy.Item);
                renderer.enabled = active && source.enabled && (copy.Covers == null || !copy.Covers.Exists(Visible));
                renderer.sprite = source.sprite;
                renderer.color = source.color;
                renderer.flipX = source.flipX;
                renderer.flipY = source.flipY;
                renderer.sortingLayerID = source.sortingLayerID;
                renderer.sortingOrder = source.sortingOrder;
                renderer.maskInteraction = source.maskInteraction;
                CopyTransform(source.transform, renderer.transform);
            }
        }

        bool Visible(ClothingItem item)
        {
            if (selected == null) return manager.IsEquipped(item.ID);
            if (selected.Category == item.Category) return selected.ID == item.ID;
            if (selected.Blocks != null && selected.Blocks.Contains(item.Category)) return false;
            if (item.Blocks != null && item.Blocks.Contains(selected.Category)) return false;
            return manager.IsEquipped(item.ID);
        }

        void CopyTransform(Transform source, Transform target)
        {
            target.position = PreviewPosition(source.position);
            target.rotation = source.rotation;
            target.localScale = source.lossyScale;
        }

        void Frame()
        {
            if (!previewCamera) return;
            var hasBounds = false;
            var bounds = new Bounds();
            foreach (var copy in copies)
            {
                if ((!copy.Renderer.enabled && copy.Item == null) || !copy.Renderer.sprite) continue;
                if (copy.Renderer.maskInteraction != SpriteMaskInteraction.None) continue;
                if (!hasBounds) bounds = copy.Renderer.bounds;
                else bounds.Encapsulate(copy.Renderer.bounds);
                hasBounds = true;
            }
            if (!hasBounds) return;
            previewCamera.transform.position = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z - 20);
            previewCamera.orthographicSize = Mathf.Max(bounds.extents.x, bounds.extents.y) * 1.08f;
        }

        public Vector2 Anchor(ClothingCategory category)
        {
            if (!previewCamera || !manager) return new Vector2(0.5f, 0.5f);
            foreach (var item in manager.Items)
            {
                if (item.Category != category || item.Layers == null) continue;
                var sum = Vector2.zero;
                var count = 0;
                foreach (var layer in item.Layers)
                {
                    if (!anchors.TryGetValue(layer.Anchor, out var anchor)) continue;
                    var point = anchor.transform.TransformPoint(new Vector3(layer.X, layer.Y, 0));
                    var viewport = previewCamera.WorldToViewportPoint(PreviewPosition(point));
                    sum += new Vector2(viewport.x, 1 - viewport.y);
                    count++;
                }
                if (count > 0) return sum / count;
            }
            return new Vector2(0.5f, 0.5f);
        }

        void OnDestroy()
        {
            if (root) Destroy(root);
            if (material) Destroy(material);
            if (Texture)
            {
                Texture.Release();
                Destroy(Texture);
            }
        }
    }
}
