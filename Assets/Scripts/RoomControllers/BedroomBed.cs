using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D), typeof(InteractableShineController))]
    public sealed class BedroomBed : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] Transform headTemplate;
        [SerializeField] Sprite leftClosed, rightClosed;

        readonly TextMeshPro[] symbols = new TextMeshPro[3];
        PetController pet;
        SpriteRenderer bed;
        Transform pose, head;
        Sprite blanket;
        readonly List<Renderer> hiddenPetRenderers = new();
        float elapsed;

        void Start()
        {
            pet = PetController.Instance;
            bed = GetComponent<SpriteRenderer>();
            GameState.Instance.onStateChanged.AddListener(RoomChanged);
            pet.PetStats.onStatChanged.AddListener(Refresh);
            Refresh(pet.PetStats);
        }

        void RoomChanged()
        {
            if (GameState.Instance.CurrentRoom != Room.Bedroom) pet.SetSleeping(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left ||
                GameState.Instance.CurrentRoom != Room.Bedroom) return;

            var stats = pet.PetStats;
            if (!stats.IsSleeping && stats.Fatigue >= 100)
            {
                MouthController.Instance.GetComponent<SickFoxVisuals>().Refuse();
                return;
            }
            FoxAudio.Play(stats.IsSleeping ? FoxAudio.Cue.Wake : FoxAudio.Cue.Sleep);
            pet.SetSleeping(!stats.IsSleeping);
        }

        void Refresh(PetStatsBase stats)
        {
            if (stats.IsSleeping == (pose != null && pose.gameObject.activeSelf)) return;
            if (stats.IsSleeping)
            {
                if (pose == null) BuildPose();
                HideAwakeFox();
                elapsed = 0;
            }
            else ShowAwakeFox();

            pose.gameObject.SetActive(stats.IsSleeping);
            GetComponent<InteractableShineController>().enabled = !stats.IsSleeping;
        }

        void HideAwakeFox()
        {
            foreach (var renderer in pet.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.forceRenderingOff) continue;
                renderer.forceRenderingOff = true;
                hiddenPetRenderers.Add(renderer);
            }
        }

        void ShowAwakeFox()
        {
            foreach (var renderer in hiddenPetRenderers)
                if (renderer != null) renderer.forceRenderingOff = false;
            hiddenPetRenderers.Clear();
        }

        void BuildPose()
        {
            pose = new GameObject("Sleeping Fox").transform;
            pose.SetParent(transform, false);
            head = new GameObject("Head").transform;
            head.SetParent(pose, false);
            head.localRotation = Quaternion.Euler(0, 0, -9);
            var center = headTemplate.Find("Head_1").localPosition;
            foreach (var source in headTemplate.GetComponentsInChildren<SpriteRenderer>(true))
            {
                var sprite = source.name switch
                {
                    "Eye_L" => leftClosed,
                    "Eye_R" => rightClosed,
                    "Head_1" or "Ear_L" or "Ear_L copy" or "Eyebrow_L" or "Eyebrow_R" or "Mouth_Top" => source.sprite,
                    _ => null
                };
                if (sprite == null) continue;
                var part = AddSprite(head, sprite, source.sortingOrder + 2);
                part.transform.localPosition = source.transform.localPosition - center;
                part.transform.localRotation = source.transform.localRotation;
                part.transform.localScale = source.transform.localScale;
                part.flipX = source.flipX;
                part.flipY = source.flipY;
            }

            // Trace the upper fold of BedNew in sprite pixels, reusing the original texture.
            var original = bed.sprite;
            blanket = Sprite.Create(original.texture, original.rect, new Vector2(.5f, .5f),
                original.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            blanket.OverrideGeometry(new Vector2[]
            {
                new(360, 300), new(360, 565), new(510, 529), new(660, 559),
                new(768, 566), new(865, 559), new(954, 533), new(1170, 572), new(1170, 300)
            }, new ushort[] { 0,1,2, 0,2,3, 0,3,4, 0,4,8, 8,4,5, 8,5,6, 8,6,7 });
            AddSprite(pose, blanket, 44);

            for (int i = 0; i < symbols.Length; i++)
            {
                var symbol = new GameObject("Z").AddComponent<TextMeshPro>();
                symbol.transform.SetParent(pose, false);
                symbol.text = "Z";
                symbol.fontStyle = FontStyles.Bold;
                symbol.fontSize = 19;
                symbol.alignment = TextAlignmentOptions.Center;
                symbol.outlineColor = new Color32(38, 65, 103, 255);
                symbol.outlineWidth = .23f;
                symbol.sortingLayerID = bed.sortingLayerID;
                symbol.sortingOrder = 45;
                symbols[i] = symbol;
            }
        }

        SpriteRenderer AddSprite(Transform parent, Sprite sprite, int order)
        {
            var part = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
            part.transform.SetParent(parent, false);
            part.sprite = sprite;
            part.sharedMaterial = bed.sharedMaterial;
            part.sortingLayerID = bed.sortingLayerID;
            part.sortingOrder = order;
            return part;
        }

        void Update()
        {
            if (pose == null || !pose.gameObject.activeSelf) return;
            elapsed += Time.deltaTime;
            head.localScale = Vector3.one * .78f;
            head.localPosition = new Vector3(-.12f, 2.45f + .045f * Mathf.Sin(elapsed * 2), 0);
            for (int i = 0; i < symbols.Length; i++)
            {
                var symbol = symbols[i];
                float age = elapsed - i * .85f;
                if (age < 0)
                {
                    symbol.alpha = 0;
                    continue;
                }
                float t = Mathf.Repeat(age / 2.55f, 1);
                symbol.transform.localPosition = new Vector3(2.9f + t + .32f * Mathf.Sin(t * 7), 4.2f + 4.5f * t, 0);
                symbol.transform.localScale = Vector3.one * (1 - t);
                symbol.transform.localRotation = Quaternion.Euler(0, 0, 12 * Mathf.Sin(t * 6));
                symbol.alpha = 1 - Mathf.SmoothStep(0, 1, t);
            }
        }

        void OnDestroy()
        {
            ShowAwakeFox();
            GameState.Instance.onStateChanged.RemoveListener(RoomChanged);
            if (pet != null) pet.PetStats.onStatChanged.RemoveListener(Refresh);
            if (blanket != null) Destroy(blanket);
        }
    }
}
