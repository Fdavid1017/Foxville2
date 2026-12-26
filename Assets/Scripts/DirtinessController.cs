using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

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
        [SerializeField] ParticleSystem cleanSparkles;
        [SerializeField, Min(.01f)] float splatterScaleMultiplier = 1.4f;
        [SerializeField, Min(.01f)] float splatterFadeSpeed = 2.5f;
        [SerializeField, Min(.01f)] float flyAvoidRadius = .55f;
        [SerializeField, Min(.01f)] float flyAvoidSpeed = 2.4f;
        [SerializeField, Min(.01f)] float flyTapRadius = .32f;
        [SerializeField, Min(0f)] float flyReturnDelay = 1.5f;

        readonly List<SpriteRenderer> spawnedDirts = new();
        readonly List<Transform> validParents = new();
        readonly List<Sprite> validSprites = new();
        readonly List<RaycastResult> pointerHits = new();
        ParticleSystem.Particle[] particles;
        Camera mainCamera;
        float targetSplashes;
        float cleanliness = 100f;
        float flyResumeTime;
        bool bathing;

        public static float SplatterCoverage(float cleanliness)
        {
            if (cleanliness >= 75f) return 0f;
            if (cleanliness >= 50f) return Mathf.Lerp(0f, 8f, Mathf.InverseLerp(75f, 50f, cleanliness));
            if (cleanliness >= 35f) return Mathf.Lerp(8f, 10f, Mathf.InverseLerp(50f, 35f, cleanliness));
            if (cleanliness >= 15f) return Mathf.Lerp(10f, 13f, Mathf.InverseLerp(35f, 15f, cleanliness));
            return Mathf.Lerp(13f, 15f, Mathf.InverseLerp(15f, 0f, cleanliness));
        }

        void Start()
        {
            mainCamera = Camera.main;
            var pet = GetComponent<PetController>();
            if (pet != null && pet.PetStats != null) ManageSplatters(pet.PetStats);
        }

        public void ManageSplatters(PetStatsBase stats)
        {
            if (stats == null) return;
            cleanliness = Mathf.Clamp(stats.Cleanliness, 0f, 100f);
            targetSplashes = SplatterCoverage(cleanliness);
            if (isActiveAndEnabled) UpdateEffects();
        }

        void Update()
        {
            UpdateSpots(Time.deltaTime);
            UpdateFlyInteraction(Time.deltaTime);
            if (flyResumeTime > 0f && Time.time >= flyResumeTime)
            {
                flyResumeTime = 0f;
                UpdateEffects();
            }
        }

        void OnEnable() => UpdateEffects();

        void OnDisable()
        {
            flyResumeTime = 0f;
            foreach (var effect in new[]{smellCloud, flyParticles, cleanSparkles})
                if (effect != null) effect.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        static void SetEffect(ParticleSystem effect, bool active, float rate, int max)
        {
            if (effect == null) return;
            var emission = effect.emission;
            emission.rateOverTime = rate;
            if (active)
            {
                var main = effect.main;
                main.maxParticles = max;
                emission.enabled = true;
                if (!effect.isPlaying) effect.Play(false);
            }
            else if (effect.isPlaying)
                effect.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        }

        public void SetBathing(bool active)
        {
            bathing = active;
            if (active)
            {
                if (smellCloud != null) smellCloud.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                if (flyParticles != null) flyParticles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            if (isActiveAndEnabled) UpdateEffects();
        }

        public void PlayBathSparkles()
        {
            if (cleanSparkles != null) cleanSparkles.Emit(6);
        }

        void UpdateEffects()
        {
            var smell = Mathf.InverseLerp(50f, 0f, cleanliness);
            var flies = Mathf.InverseLerp(35f, 0f, cleanliness);
            var sparkle = Mathf.InverseLerp(90f, 100f, cleanliness);
            SetEffect(smellCloud, !bathing && cleanliness < 50f, Mathf.Lerp(.65f, 6f, smell), 15);
            SetEffect(flyParticles, !bathing && cleanliness < 35f, Mathf.Lerp(.35f, 1.6f, flies), 6);
            SetEffect(cleanSparkles, !bathing && cleanliness > 90f, Mathf.Lerp(.1f, .65f, sparkle), 2);
            if (flyParticles != null && flyResumeTime > Time.time && cleanliness < 35f)
            {
                var emission = flyParticles.emission;
                emission.enabled = false;
            }
        }

        internal void UpdateSpots(float deltaTime)
        {
            spawnedDirts.RemoveAll(s => s == null);
            var needed = Mathf.CeilToInt(targetSplashes);
            if (spawnedDirts.Count < needed)
            {
                validParents.Clear();
                foreach (var pair in parents) if (pair.Key != null) validParents.Add(pair.Key);
                validSprites.Clear();
                if (dirtSplatters != null)
                    foreach (var sprite in dirtSplatters) if (sprite != null) validSprites.Add(sprite);
                if (validParents.Count > 0 && validSprites.Count > 0)
                    while (spawnedDirts.Count < needed) SpawnSpot();
            }

            for (var i = spawnedDirts.Count - 1; i >= 0; i--)
            {
                var renderer = spawnedDirts[i];
                var desired = Mathf.Clamp01(targetSplashes - i);
                var color = renderer.color;
                color.a = Mathf.MoveTowards(color.a, desired, deltaTime * splatterFadeSpeed);
                renderer.color = color;
                if (i >= needed && color.a <= 0f)
                {
                    if (Application.isPlaying) Destroy(renderer.gameObject);
                    else DestroyImmediate(renderer.gameObject);
                    spawnedDirts.RemoveAt(i);
                }
            }
        }

        void SpawnSpot()
        {
            var parent = validParents[Random.Range(0, validParents.Count)];
            var spot = new GameObject("Splash");
            var renderer = spot.AddComponent<SpriteRenderer>();
            renderer.sprite = validSprites[Random.Range(0, validSprites.Count)];
            renderer.sortingLayerName = "Fox";
            renderer.sortingOrder = parents[parent];
            renderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            renderer.color = new Color(1f, 1f, 1f, 0f);
            // Keep the original world size convention, with the requested multiplier.
            spot.transform.localScale = Vector3.one * (.15f * splatterScaleMultiplier);
            spot.transform.SetParent(parent, true);
            spot.transform.localPosition = Random.insideUnitCircle * spawnRange;
            spawnedDirts.Add(renderer);
        }

        void UpdateFlyInteraction(float deltaTime)
        {
            if (flyParticles == null || cleanliness >= 35f || flyParticles.particleCount == 0 ||
                ConsumableTableItemController.IsDraggingItem) return;
            if (mainCamera == null) mainCamera = Camera.main;
            if (mainCamera == null) return;

            if (Input.touchCount > 0)
            {
                for (var i = 0; i < Input.touchCount; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled ||
                        PointerOverUI(touch.position, touch.fingerId)) continue;
                    RepelPointer(touch.position, touch.phase == TouchPhase.Began, deltaTime);
                }
            }
            else if (Input.mousePresent && !PointerOverUI(Input.mousePosition, -1))
                RepelPointer(Input.mousePosition, Input.GetMouseButtonDown(0), deltaTime);
        }

        bool PointerOverUI(Vector2 position, int pointerId)
        {
            if (EventSystem.current == null) return false;
            // The main camera also has a Physics2DRaycaster. A fox collider is not UI.
            pointerHits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
            {
                position = position,
                pointerId = pointerId
            }, pointerHits);
            return pointerHits.Count > 0 && pointerHits[0].module is GraphicRaycaster;
        }

        void RepelPointer(Vector2 screenPosition, bool tap, float deltaTime)
        {
            var ray = mainCamera.ScreenPointToRay(screenPosition);
            var plane = new Plane(mainCamera.transform.forward, flyParticles.transform.position);
            if (plane.Raycast(ray, out var distance)) RepelFlies(ray.GetPoint(distance), tap, deltaTime);
        }

        internal int RepelFlies(Vector3 pointer, bool tap, float deltaTime)
        {
            if (flyParticles == null) return 0;
            var count = ReadParticles();
            var transform = flyParticles.transform;
            var scared = 0;
            for (var i = 0; i < count; i++)
            {
                var particle = particles[i];
                var world = transform.TransformPoint(particle.position);
                var away = (Vector2)(world - pointer);
                var distance = away.magnitude;
                if (distance > flyAvoidRadius && (!tap || distance > flyTapRadius)) continue;
                var direction = distance > .001f ? away / distance : Vector2.up;
                var clicked = tap && distance <= flyTapRadius;
                var offset = direction * (clicked ? .20f : flyAvoidSpeed * deltaTime * Mathf.Clamp01(1f - distance / flyAvoidRadius));
                particle.position += transform.InverseTransformVector(offset);
                if (clicked)
                {
                    particle.velocity = transform.InverseTransformVector(direction * flyAvoidSpeed * 1.8f);
                    particle.remainingLifetime = Mathf.Min(particle.remainingLifetime, .35f);
                    scared++;
                }
                particles[i] = particle;
            }
            flyParticles.SetParticles(particles, count);
            if (scared > 0) PauseFlyEmission();
            return scared;
        }

        public void ScareFlies()
        {
            if (flyParticles == null || cleanliness >= 35f) return;
            var count = ReadParticles();
            for (var i = 0; i < count; i++)
            {
                var p = particles[i];
                var away = ((Vector2)p.position).normalized;
                if (away.sqrMagnitude < .01f) away = Vector2.up;
                p.velocity = away * flyAvoidSpeed * 1.8f;
                p.remainingLifetime = Mathf.Min(.45f, p.remainingLifetime);
                particles[i] = p;
            }
            flyParticles.SetParticles(particles, count);
            if (count > 0) PauseFlyEmission();
        }

        int ReadParticles()
        {
            var size = Mathf.Max(1, flyParticles.main.maxParticles);
            if (particles == null || particles.Length < size) particles = new ParticleSystem.Particle[size];
            return flyParticles.GetParticles(particles);
        }

        void PauseFlyEmission()
        {
            flyResumeTime = Time.time + flyReturnDelay;
            var emission = flyParticles.emission;
            emission.enabled = false;
        }
    }
}
