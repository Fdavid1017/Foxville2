using System.Collections.Generic;
using MainGame.RoomControllers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MainGame
{
    public class SoapController : MonoBehaviour
    {
        public enum BathPhase { Scrub, Rinse, Finish, Complete }

        [Range(0f, 100f)] public float dragSpeed = 12f;
        public BathroomController bathroomController;
        [Header("Bath sprites")]
        [SerializeField] Sprite soap, roundBubble, ovalBubble, foamCluster, foamScatter, waterDrop;
        [Header("Bath tuning")]
        [SerializeField, Min(.1f)] float scrubDistance = 8f;
        [SerializeField, Min(.1f)] float rinseSeconds = 4f;
        [SerializeField, Min(.1f)] float strokeSpeed = .3f;
        [SerializeField, Min(.03f)] float foamSpacing = .32f;
        [SerializeField, Min(.1f)] float foamSize = .6f;
        [SerializeField, Min(1)] int maxFoam = 24;
        [SerializeField, Min(1)] int maxFloatingEffects = 36;
        [SerializeField, Min(.1f)] float bubblesPerSecond = 10f;
        [SerializeField] Vector2 bubbleSize = new(.18f, .52f);
        [SerializeField] Vector2 bubbleLifetime = new(1.7f, 3.2f);
        [SerializeField, Min(.1f)] float bubbleRise = .65f;
        [SerializeField, Range(0f, 20f)] float soapTilt = 10f;
        [SerializeField, Range(0f, 15f)] float earMotion = 5f;
        [SerializeField, Range(0f, 20f)] float tailMotion = 9f;
        [SerializeField, Range(0f, 3f)] float shakeHeadMotion = 1.1f;
        [SerializeField, Min(.5f)] float finishDuration = 1.6f;

        public BathPhase Phase { get; private set; }
        public float Progress => Phase == BathPhase.Scrub ? Mathf.Clamp01(scrubbed / Mathf.Max(.1f, scrubDistance)) :
            Phase == BathPhase.Rinse ? Mathf.Clamp01(rinsed / Mathf.Max(.1f, rinseSeconds)) : 1f;
        public static bool BathActive { get; private set; }

        sealed class Effect
        {
            public SpriteRenderer renderer;
            public Vector3 velocity;
            public float age, life, width, phase, rotation;
            public bool bubble;
        }

        sealed class Foam
        {
            public SpriteRenderer renderer;
            public float amount;
        }

        readonly List<Effect> effects = new();
        readonly List<Foam> foam = new();
        readonly List<RaycastResult> pointerHits = new();
        readonly List<KeyValuePair<SpriteRenderer, int>> fur = new();
        readonly List<Transform> ears = new();
        readonly List<KeyValuePair<Transform, Quaternion>> pose = new();

        Camera mainCamera;
        SpriteRenderer spriteRenderer;
        BoxCollider2D hitbox;
        PetController pet;
        DirtinessController dirtiness;
        FoxIdleBlinkController blink;
        FoxIdleActionController idle;
        Transform head, tail;
        Vector3 home, bathHome, homeScale, target, lastFoam;
        Quaternion homeRotation;
        string homeLayer;
        int homeOrder, pointer = -2;
        float scrubbed, rinsed, initialCleanliness, bubbleClock, reaction, elapsed, saveClock, previousCleanliness, lastAspect;
        bool session, dragging, hasFoamPoint, returning, preview, relocatedTool;
#if UNITY_EDITOR
        bool previewRinsing;
#endif

        void Awake()
        {
            mainCamera = Camera.main;
            spriteRenderer = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<BoxCollider2D>();
            home = transform.localPosition;
            homeScale = transform.localScale;
            homeRotation = transform.localRotation;
            homeLayer = spriteRenderer.sortingLayerName;
            homeOrder = spriteRenderer.sortingOrder;
            // Keep serialized references authoritative; unassigned soap falls back to the existing renderer.
            if (soap == null) soap = spriteRenderer.sprite;
        }

        public void BeginBath()
        {
            if (session) return;
            pet = PetController.Instance;
            if (pet == null || pet.PetStats == null || pet.PetStats.IsSleeping) return;
            dirtiness = pet.GetComponent<DirtinessController>();
            blink = pet.GetComponent<FoxIdleBlinkController>();
            idle = pet.GetComponent<FoxIdleActionController>();
            effects.RemoveAll(item => item.renderer == null);
            foam.RemoveAll(item => item.renderer == null);
            fur.Clear();
            ears.Clear();
            head = tail = null;
            if (dirtiness != null)
                foreach (var part in dirtiness.parents)
                {
                    if (part.Key == null) continue;
                    var renderer = part.Key.GetComponent<SpriteRenderer>();
                    if (renderer == null || renderer.sprite == null) continue;
                    fur.Add(new KeyValuePair<SpriteRenderer, int>(renderer, part.Value));
                    if (part.Key.name.StartsWith("Ear")) ears.Add(part.Key);
                    if (part.Key.name == "Tail") tail = part.Key;
                    if (part.Key.name.StartsWith("Head")) head = part.Key.parent;
                }
            fur.Sort((a, b) => b.Value.CompareTo(a.Value));
            session = BathActive = true;
            preview = false;
#if UNITY_EDITOR
            previewRinsing = false;
#endif
            Phase = BathPhase.Scrub;
            scrubbed = rinsed = elapsed = bubbleClock = reaction = saveClock = 0f;
            initialCleanliness = previousCleanliness = pet.PetStats.Cleanliness;
            hasFoamPoint = false;
            idle?.InterruptForInteraction();
            dirtiness?.SetBathing(true);
            SetTool(soap);
            FitToolToView();
            ResetTool();
        }

        public void EndBath()
        {
            if (!session) return;
            if (!preview && Phase == BathPhase.Rinse) CommitCleanliness();
            session = BathActive = false;
#if UNITY_EDITOR
            previewRinsing = false;
#endif
            ResetPose();
            if (blink != null) blink.ClearExpression();
            if (dirtiness != null) dirtiness.SetBathing(false);
            ClearEffects();
            SetTool(soap);
            ResetTool();
        }

        void OnDisable() => EndBath();
        void OnDestroy()
        {
            foreach (var item in effects) if (item.renderer != null) Destroy(item.renderer.gameObject);
            foreach (var item in foam) if (item.renderer != null) Destroy(item.renderer.gameObject);
        }

        void OnApplicationFocus(bool focused) { if (!focused) Release(); }
        void OnApplicationPause(bool paused) { if (paused) Release(); }

        void SetTool(Sprite sprite)
        {
            if (sprite == null) return;
            var width = soap != null ? soap.bounds.size.x : sprite.bounds.size.x;
            spriteRenderer.sprite = sprite;
            var scale = homeScale * (width / Mathf.Max(.01f, sprite.bounds.size.x));
            if (sprite == waterDrop) scale *= .64f;
            transform.localScale = scale;
            if (hitbox != null)
            {
                hitbox.offset = sprite.bounds.center;
                hitbox.size = sprite.bounds.size * 1.15f;
            }
        }

        void FitToolToView()
        {
            if (mainCamera == null) mainCamera = Camera.main;
            bathHome = home;
            relocatedTool = false;
            if (mainCamera == null) return;
            lastAspect = mainCamera.aspect;
            var worldHome = transform.parent != null ? transform.parent.TransformPoint(home) : home;
            var viewport = mainCamera.WorldToViewportPoint(worldHome);
            // Keep the tool reachable when a mobile display rotates or uses a narrow aspect.
            var halfWidth = Mathf.Max(.12f, spriteRenderer.bounds.extents.x);
            var viewWidth = 2f * mainCamera.orthographicSize * mainCamera.aspect;
            var edge = Mathf.Clamp(halfWidth / Mathf.Max(.1f, viewWidth) + .04f, .12f, .4f);
            var x = Mathf.Clamp(viewport.x, edge, 1f - edge);
            var y = Mathf.Clamp(viewport.y, .23f, .82f);
            relocatedTool = !Mathf.Approximately(x, viewport.x) || !Mathf.Approximately(y, viewport.y);
            if (!relocatedTool) return;
            var newHome = mainCamera.ViewportToWorldPoint(new Vector3(x, y, viewport.z));
            bathHome = transform.parent != null ? transform.parent.InverseTransformPoint(newHome) : newHome;
        }

        void ResetTool()
        {
            dragging = returning = false;
            pointer = -2;
            transform.localPosition = session ? bathHome : home;
            transform.localRotation = homeRotation;
            spriteRenderer.sortingLayerName = session && relocatedTool ? "Foreground" : homeLayer;
            spriteRenderer.sortingOrder = session && relocatedTool ? 100 : homeOrder;
        }

        void Release()
        {
            if (!dragging) return;
            dragging = false;
            returning = true;
            pointer = -2;
            hasFoamPoint = false;
        }

        void Update()
        {
            if (PauseMenu.Blocked) return;
            if (!session) return;
            ResetPose();
            if (bathroomController == null || !bathroomController.InBathtub || pet == null ||
                pet.PetStats == null || pet.PetStats.IsSleeping)
            {
                if (bathroomController != null && bathroomController.InBathtub) bathroomController.OnBathtubClick(false);
                else EndBath();
                return;
            }
            if (mainCamera != null && !Mathf.Approximately(lastAspect, mainCamera.aspect))
            {
                FitToolToView();
                if (!dragging) returning = true;
            }
            float dt = Time.deltaTime;
            UpdateEffects(dt);
            ReadInput();
#if UNITY_EDITOR
            if (previewRinsing && Phase == BathPhase.Rinse && fur.Count > 0)
            {
                var center = fur[0].Key.bounds.center;
                center.x += Mathf.Sin(Time.time * 4f) * .8f;
                center.y += .5f;
                ProcessStroke(center, dt * 2f, dt);
            }
#endif
            if (dragging && (Phase == BathPhase.Scrub || Phase == BathPhase.Rinse))
            {
                var old = transform.position;
                transform.position = Vector3.MoveTowards(old, target, Mathf.Max(.1f, dragSpeed) * dt);
                var delta = transform.position - old;
                var angle = Mathf.Clamp(-delta.x / Mathf.Max(dt, .001f) * 2f, -soapTilt, soapTilt);
                transform.localRotation = Quaternion.Slerp(transform.localRotation,
                    homeRotation * Quaternion.Euler(0, 0, angle), 1f - Mathf.Exp(-12f * dt));
                ProcessStroke(transform.position, delta.magnitude, dt);
            }
            else if (returning)
            {
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, bathHome, Mathf.Max(.1f, dragSpeed) * dt);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, homeRotation, 1f - Mathf.Exp(-10f * dt));
                if (Vector3.Distance(transform.localPosition, bathHome) < .02f)
                {
                    if (Phase == BathPhase.Finish || Phase == BathPhase.Complete) SetTool(soap);
                    ResetTool();
                }
            }
            else if (Phase == BathPhase.Scrub || Phase == BathPhase.Rinse)
            {
                transform.localRotation = homeRotation * Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 2f) * 2f);
            }

            reaction = Mathf.MoveTowards(reaction, 0f, dt * .7f);
            if (Phase == BathPhase.Finish)
            {
                elapsed += dt;
                if (elapsed >= finishDuration)
                {
                    Phase = BathPhase.Complete;
                    blink?.ClearExpression();
                    if (!returning)
                    {
                        SetTool(soap);
                        ResetTool();
                    }
                }
            }
        }

        bool OverUI(Vector2 screen, int id)
        {
            if (EventSystem.current == null) return false;
            pointerHits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screen, pointerId = id }, pointerHits);
            return pointerHits.Count > 0 && pointerHits[0].module is GraphicRaycaster;
        }

        Vector3 World(Vector2 screen, float z)
        {
            var ray = mainCamera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.forward, new Vector3(0, 0, z));
            return plane.Raycast(ray, out var distance) ? ray.GetPoint(distance) : transform.position;
        }

        void ReadInput()
        {
            if (mainCamera == null) mainCamera = Camera.main;
            if (mainCamera == null) return;
            if (Input.touchCount > 0)
            {
                bool found = false;
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var touch = Input.GetTouch(i);
                    if (touch.phase == TouchPhase.Began) Press(touch.position, touch.fingerId);
                    if (pointer != touch.fingerId) continue;
                    found = true;
                    if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) Release();
                    else target = World(touch.position, transform.position.z);
                }
                if (dragging && !found) Release();
            }
            else
            {
                if (Input.GetMouseButtonDown(0)) Press(Input.mousePosition, -1);
                if (dragging && pointer == -1 && Input.GetMouseButton(0)) target = World(Input.mousePosition, transform.position.z);
                else if (dragging) Release();
            }
        }

        void Press(Vector2 screen, int id)
        {
            if (OverUI(screen, id)) return;
            var point = World(screen, transform.position.z);
            if (PopAt(point)) return;
            if (dragging || (Phase != BathPhase.Scrub && Phase != BathPhase.Rinse)) return;
            if (hitbox == null || !hitbox.OverlapPoint(point)) return;
            dragging = true;
            returning = false;
            pointer = id;
            target = point;
            hasFoamPoint = false;
            spriteRenderer.sortingLayerName = "Foreground";
            spriteRenderer.sortingOrder = 100;
        }

        bool PopAt(Vector3 point)
        {
            for (int i = effects.Count - 1; i >= 0; i--)
            {
                var fx = effects[i];
                if (!fx.bubble || !fx.renderer.gameObject.activeSelf) continue;
                if (Vector2.Distance(point, fx.renderer.transform.position) > Mathf.Max(.12f, fx.width * .55f)) continue;
                var center = fx.renderer.transform.position;
                fx.renderer.gameObject.SetActive(false);
                for (int j = 0; j < 5; j++)
                    SpawnEffect(waterDrop, center, Random.insideUnitCircle.normalized * .85f, .07f, .3f, false);
                return true;
            }
            return false;
        }

        KeyValuePair<SpriteRenderer, int>? FindFur(Vector3 point)
        {
            foreach (var part in fur)
            {
                var renderer = part.Key;
                if (renderer == null || !renderer.isVisible || !renderer.enabled) continue;
                var local = renderer.transform.InverseTransformPoint(new Vector3(point.x, point.y, renderer.transform.position.z));
                var bounds = renderer.sprite.bounds;
                var offset = local - bounds.center;
                if (Mathf.Pow(offset.x / Mathf.Max(.01f, bounds.extents.x), 2f) +
                    Mathf.Pow(offset.y / Mathf.Max(.01f, bounds.extents.y), 2f) <= 1f)
                    return part;
            }
            return null;
        }

        void ProcessStroke(Vector3 point, float distance, float dt)
        {
            if (distance < Mathf.Max(.01f, strokeSpeed) * dt) return;
            var part = FindFur(point);
            if (!part.HasValue) { hasFoamPoint = false; return; }
            var p = part.Value;
            point.z = p.Key.transform.position.z;
            reaction = 1f;
            if (Phase == BathPhase.Scrub)
            {
                FoxAudio.Play(FoxAudio.Cue.Scrub, .24f, .16f);
                scrubbed += distance;
                if (!hasFoamPoint || Vector2.Distance(lastFoam, point) >= foamSpacing)
                {
                    AddFoam(p, point);
                    lastFoam = point;
                    hasFoamPoint = true;
                }
                bubbleClock += Mathf.Clamp(distance / Mathf.Max(dt, .001f) / 3f, .15f, 2f) * bubblesPerSecond * dt;
                while (bubbleClock >= 1f)
                {
                    bubbleClock -= 1f;
                    SpawnBubble(point);
                }
                if (scrubbed >= scrubDistance) BeginRinse();
            }
            else
            {
                // A moving stream washes the nearest foam first. Over the whole rinse, all patches gradually dissolve.
                FoxAudio.Play(FoxAudio.Cue.Splash, .23f, .35f);
                rinsed += dt * Mathf.Clamp(distance / Mathf.Max(dt, .001f), .45f, 2f);
                float progress = Progress;
                Foam nearest = null;
                float best = float.MaxValue;
                foreach (var item in foam)
                {
                    if (!item.renderer.gameObject.activeSelf) continue;
                    var d = Vector2.Distance(point, item.renderer.transform.position);
                    if (d < best) { best = d; nearest = item; }
                    item.amount = Mathf.Min(item.amount, 1f - progress);
                }
                if (nearest != null && best < 1f) nearest.amount = Mathf.Max(0f, nearest.amount - dt * 2f);
                bubbleClock += dt * 12f;
                if (bubbleClock >= 1f)
                {
                    bubbleClock = 0f;
                    SpawnEffect(waterDrop, point, new Vector2(Random.Range(-.25f, .25f), -1.6f), .14f, .6f, false);
                }
                saveClock += dt;
                if (saveClock >= .35f) { saveClock = 0f; CommitCleanliness(); }
                if (progress >= 1f) CompleteBath();
            }
        }

        void AddFoam(KeyValuePair<SpriteRenderer, int> part, Vector3 point)
        {
            var sprite = Random.value < .7f ? foamCluster : foamScatter;
            if (sprite == null) return;
            Foam item = null;
            foreach (var candidate in foam)
            {
                if (!candidate.renderer.gameObject.activeSelf) { item ??= candidate; continue; }
                if (candidate.renderer.transform.parent == part.Key.transform &&
                    Vector2.Distance(candidate.renderer.transform.position, point) < foamSpacing * .8f)
                {
                    candidate.amount = Mathf.Min(1f, candidate.amount + .35f);
                    return;
                }
            }
            if (item == null)
            {
                if (foam.Count >= maxFoam) return;
                item = new Foam { renderer = NewRenderer("Bath foam") };
                foam.Add(item);
            }
            var r = item.renderer;
            r.transform.SetParent(null, false);
            r.transform.position = point;
            r.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f));
            r.sprite = sprite;
            SetWidth(r, foamSize * Random.Range(.8f, 1.2f));
            r.sortingLayerID = part.Key.sortingLayerID;
            r.sortingOrder = part.Value;
            r.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            r.transform.SetParent(part.Key.transform, true);
            item.amount = .6f;
            r.color = new Color(1f, 1f, 1f, 0f);
            r.gameObject.SetActive(true);
        }

        void BeginRinse()
        {
            if (Phase != BathPhase.Scrub) return;
            FoxAudio.Play(FoxAudio.Cue.Bubble);
            Phase = BathPhase.Rinse;
            bubbleClock = 0f;
            SetTool(waterDrop);
            reaction = 1f;
        }

        void CommitCleanliness()
        {
            if (preview || pet == null || pet.PetStats == null) return;
            var desired = Mathf.Lerp(initialCleanliness, 100f, Progress);
            // PetStats persists on change: batch updates rather than saving every frame.
            if (desired > previousCleanliness + .01f || desired >= 100f && previousCleanliness < 100f)
            {
                pet.PetStats.Cleanliness = Mathf.Max(pet.PetStats.Cleanliness, desired);
                previousCleanliness = desired;
            }
        }

        void CompleteBath()
        {
            if (Phase != BathPhase.Rinse) return;
            rinsed = Mathf.Max(.1f, rinseSeconds);
            CommitCleanliness();
            FoxAudio.Play(FoxAudio.Cue.Cure);
            Phase = BathPhase.Finish;
            elapsed = 0f;
            Release();
            if (!returning) SetTool(soap);
            foreach (var item in foam) item.amount = 0f;
            var center = head != null ? head.position : pet.transform.position;
            if (fur.Count > 0) center = fur[0].Key.bounds.center;
            for (int i = 0; i < 16; i++)
            {
                var angle = Random.Range(0f, Mathf.PI * 2f);
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                SpawnEffect(waterDrop, center + (Vector3)(direction * .45f), direction * Random.Range(1.5f, 3f), Random.Range(.1f, .24f), .75f, false);
            }
            dirtiness?.PlayBathSparkles();
        }

        SpriteRenderer NewRenderer(string label)
        {
            var obj = new GameObject(label);
            obj.SetActive(false);
            var r = obj.AddComponent<SpriteRenderer>();
            r.sharedMaterial = spriteRenderer.sharedMaterial;
            return r;
        }

        static void SetWidth(SpriteRenderer r, float width) =>
            r.transform.localScale = Vector3.one * (width / Mathf.Max(.01f, r.sprite.bounds.size.x));

        void SpawnBubble(Vector3 at)
        {
            var sprite = Random.value < .7f ? roundBubble : ovalBubble;
            SpawnEffect(sprite, at + (Vector3)(Random.insideUnitCircle * .22f),
                new Vector2(Random.Range(-.23f, .23f), Random.Range(.7f, 1.25f) * bubbleRise),
                Random.Range(bubbleSize.x, bubbleSize.y), Random.Range(bubbleLifetime.x, bubbleLifetime.y), true);
        }

        void SpawnEffect(Sprite sprite, Vector3 at, Vector2 velocity, float width, float life, bool bubble)
        {
            if (sprite == null) return;
            Effect item = null;
            foreach (var candidate in effects)
                if (!candidate.renderer.gameObject.activeSelf) { item = candidate; break; }
            if (item == null)
            {
                if (effects.Count >= maxFloatingEffects) return;
                item = new Effect { renderer = NewRenderer("Bath floating effect") };
                effects.Add(item);
            }
            var r = item.renderer;
            r.transform.SetParent(transform.parent, true);
            r.transform.position = at;
            r.sprite = sprite;
            // Set world width even though the bathroom parent may be scaled.
            r.transform.SetParent(null, true);
            SetWidth(r, width);
            r.transform.SetParent(transform.parent, true);
            r.transform.rotation = Quaternion.identity;
            r.sortingLayerName = "Foreground";
            r.sortingOrder = 95;
            r.maskInteraction = SpriteMaskInteraction.None;
            item.velocity = velocity;
            item.age = 0f;
            item.life = Mathf.Max(.1f, life);
            item.width = width;
            item.bubble = bubble;
            item.phase = Random.Range(0f, 6.28f);
            item.rotation = Random.Range(-30f, 30f);
            r.color = Color.white;
            r.gameObject.SetActive(true);
        }

        void UpdateEffects(float dt)
        {
            foreach (var item in effects)
            {
                var r = item.renderer;
                if (!r.gameObject.activeSelf) continue;
                item.age += dt;
                if (item.age >= item.life) { r.gameObject.SetActive(false); continue; }
                var v = item.velocity;
                if (item.bubble) v.x += Mathf.Sin(item.age * 4f + item.phase) * .16f;
                else { item.velocity.y -= dt * 2.5f; }
                r.transform.position += v * dt;
                r.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(item.age * 3f + item.phase) * item.rotation);
                r.color = new Color(1, 1, 1, Mathf.Min(1f, (item.life - item.age) * 4f));
            }
            foreach (var item in foam)
            {
                var r = item.renderer;
                if (!r.gameObject.activeSelf) continue;
                var color = r.color;
                color.a = Mathf.MoveTowards(color.a, item.amount, dt * 3f);
                r.color = color;
                if (color.a <= 0f && item.amount <= 0f) r.gameObject.SetActive(false);
            }
        }

        void ClearEffects()
        {
            foreach (var item in effects) if (item.renderer != null) item.renderer.gameObject.SetActive(false);
            foreach (var item in foam)
            {
                if (item.renderer == null) continue;
                item.renderer.gameObject.SetActive(false);
                item.renderer.transform.SetParent(null, true);
            }
        }

        void ResetPose()
        {
            foreach (var p in pose) if (p.Key != null) p.Key.localRotation = p.Value;
            pose.Clear();
        }

        void AddPose(Transform part, float angle)
        {
            if (part == null) return;
            pose.Add(new KeyValuePair<Transform, Quaternion>(part, part.localRotation));
            part.localRotation *= Quaternion.Euler(0, 0, angle);
        }

        void LateUpdate()
        {
            if (!session) return;
            float amount = Phase == BathPhase.Finish ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(elapsed / finishDuration)) : reaction;
            if (amount <= .001f) { blink?.ClearExpression(); return; }
            float wave = Mathf.Sin(Time.time * (Phase == BathPhase.Finish ? 27f : 5f)) * amount;
            for (int i = 0; i < ears.Count; i++) AddPose(ears[i], wave * earMotion * (i % 2 == 0 ? 1f : -1f));
            AddPose(tail, wave * tailMotion);
            if (Phase == BathPhase.Finish) AddPose(head, wave * shakeHeadMotion);
            blink?.SetExpression(Mathf.Lerp(1f, Phase == BathPhase.Finish ? .08f : .45f, amount));
        }

#if UNITY_EDITOR
        public void PreviewScrub()
        {
            if (!session || fur.Count == 0) return;
            preview = true;
            previewRinsing = false;
            ClearEffects();
            scrubbed = rinsed = 0f;
            SetTool(soap);
            ResetTool();
            Phase = BathPhase.Scrub;
            foreach (var part in fur)
            {
                AddFoam(part, part.Key.bounds.center);
                SpawnBubble(part.Key.bounds.center);
            }
            reaction = 1f;
        }
        public void PreviewRinse()
        {
            if (!session) return;
            if (Phase != BathPhase.Scrub) PreviewScrub();
            if (!preview) PreviewScrub();
            preview = true;
            BeginRinse();
            previewRinsing = true;
        }
        public void PreviewFinish()
        {
            if (!session) return;
            preview = true;
            previewRinsing = false;
            if (Phase != BathPhase.Rinse) Phase = BathPhase.Rinse;
            CompleteBath();
        }
        public void PreviewPop()
        {
            if (!session) return;
            foreach (var effect in effects)
                if (effect.bubble && effect.renderer.gameObject.activeSelf)
                { PopAt(effect.renderer.transform.position); return; }
        }
#endif
    }
}
