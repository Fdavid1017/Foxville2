using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D), typeof(InteractableShineController))]
    public sealed class BedroomBed : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] TextMeshPro[] symbols = new TextMeshPro[3];
        PetController pet;
        SpriteRenderer bed;
        [SerializeField] Transform pose, head;
        [SerializeField] SpriteRenderer blanketFront;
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
            if (stats.IsSleeping == pose.gameObject.activeSelf) return;
            if (stats.IsSleeping)
            {
                HideAwakeFox();
                elapsed = 0;
            }
            else ShowAwakeFox();

            pose.gameObject.SetActive(stats.IsSleeping);
            blanketFront.sortingOrder = stats.IsSleeping ? 44 : bed.sortingOrder + 1;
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

        void Update()
        {
            if (!pose.gameObject.activeSelf) return;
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
        }
    }
}
