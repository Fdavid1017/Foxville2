using UnityEngine;

namespace MainGame
{
    [RequireComponent(typeof(Animator), typeof(PetController), typeof(FoxIdleBlinkController))]
    public class FoxIdleActionController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] float yawnFatigueThreshold = 50f;
        [SerializeField] Vector2 actionInterval = new Vector2(12f, 28f);
        [SerializeField, Min(.01f)] float transitionDuration = .22f;
        [SerializeField, Range(0f, 100f)] float selfSniffThreshold = 75f;
        [SerializeField, Range(0f, 100f)] float discomfortThreshold = 50f;
        [SerializeField, Range(0f, 100f)] float flySwatThreshold = 35f;
        [SerializeField, Range(0f, 100f)] float sneezeThreshold = 15f;
        [SerializeField] Vector2 dirtyActionInterval = new Vector2(6f, 14f);

        static readonly int Idle = Animator.StringToHash("Base Layer.FoxIdle");
        static readonly int Curious = Animator.StringToHash("Base Layer.FoxCurious");
        static readonly int Yawn = Animator.StringToHash("Base Layer.FoxYawn");
        static readonly int Sniff = Animator.StringToHash("Base Layer.FoxSniff");
        static readonly int DirtySniff = Animator.StringToHash("Base Layer.FoxDirtySniff");
        static readonly int Grimace = Animator.StringToHash("Base Layer.FoxGrimace");
        static readonly int Sneeze = Animator.StringToHash("Base Layer.FoxSneeze");
        static readonly int Swat = Animator.StringToHash("Base Layer.FoxSwatFly");

        Animator animator;
        PetController pet;
        MouthController mouth;
        PetLoveDisplayController love;
        FoxIdleBlinkController blink;
        DirtinessController dirtiness;
        int activeAction;
        int lastAction;
        float wait;
        bool wasBlocked;
        bool actionEntered;
        float pendingActionWait;
        bool swatTriggered;
        bool emotionYawn;
        public bool IsActionActive => activeAction != 0;

        void Awake()
        {
            animator = GetComponent<Animator>();
            pet = GetComponent<PetController>();
            blink = GetComponent<FoxIdleBlinkController>();
            love = GetComponent<PetLoveDisplayController>();
            mouth = GetComponentInChildren<MouthController>(true);
            dirtiness = GetComponent<DirtinessController>();
        }

        void OnEnable()
        {
            Schedule();
        }

        void OnDisable()
        {
            InterruptForInteraction();
            wasBlocked = false;
        }

        bool YawnAllowed => pet.PetStats != null && pet.PetStats.Fatigue < yawnFatigueThreshold;
        float Cleanliness => pet != null && pet.PetStats != null ? pet.PetStats.Cleanliness : 100f;

        bool ActionAllowed(int action)
        {
            if (action == Yawn) return YawnAllowed;
            if (action == DirtySniff) return Cleanliness < selfSniffThreshold;
            if (action == Grimace) return Cleanliness < discomfortThreshold;
            if (action == Swat) return Cleanliness < flySwatThreshold;
            if (action == Sneeze) return Cleanliness < sneezeThreshold;
            return action == Curious || action == Sniff;
        }

        bool InteractionActive => SoapController.BathActive || ConsumableTableItemController.IsDraggingItem ||
                                  (mouth != null && mouth.IsFeeding) ||
                                  (love != null && love.IsLoveEffectActive) ||
                                  (pet.PetStats != null && pet.PetStats.IsSleeping);

        void Schedule()
        {
            var severity = Mathf.InverseLerp(selfSniffThreshold, 0f, Cleanliness);
            var interval = Vector2.Lerp(actionInterval, dirtyActionInterval, severity);
            var minimum = Mathf.Max(.1f, interval.x);
            wait = Random.Range(minimum, Mathf.Max(minimum, interval.y));
        }

        void Update()
        {
            Tick(Time.deltaTime);
        }

        internal void Tick(float deltaTime)
        {
            if (animator == null || !animator.isActiveAndEnabled || !animator.isInitialized) return;

            if (InteractionActive)
            {
                if (!wasBlocked) Schedule();
                wasBlocked = true;
                InterruptForInteraction();
                return;
            }
            wasBlocked = false;

            if (activeAction != 0)
            {
                if (!ActionAllowed(activeAction) && !(activeAction == Yawn && emotionYawn))
                {
                    InterruptForInteraction();
                    return;
                }

                var state = animator.GetCurrentAnimatorStateInfo(0);
                if (animator.IsInTransition(0))
                {
                    var next = animator.GetNextAnimatorStateInfo(0);
                    if (next.fullPathHash == activeAction) state = next;
                }
                if (state.fullPathHash != activeAction)
                {
                    // CrossFade is evaluated by the Animator after Update. An Inspector
                    // button can request it between frames, before the state is visible.
                    if (!actionEntered)
                    {
                        pendingActionWait += deltaTime;
                        if (pendingActionWait >= Mathf.Max(1f, transitionDuration * 2f))
                            InterruptForInteraction();
                    }
                    else if (!animator.IsInTransition(0))
                    {
                        InterruptForInteraction();
                    }
                    return;
                }
                actionEntered = true;

                if (state.normalizedTime >= 1f)
                {
                    InterruptForInteraction();
                    return;
                }

                if (activeAction == Yawn) UpdateYawnFace(state.normalizedTime);
                else UpdateDirtyFace(state.normalizedTime);
                return;
            }

            if (animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash != Idle) return;

            wait -= deltaTime;
            if (wait <= 0f && !TryStartAction(ChooseAction())) Schedule();
        }

        int ChooseAction()
        {
            // Dirty reactions become more frequent, without suppressing ordinary idle actions.
            var choices = new System.Collections.Generic.List<int> { Curious, Sniff };
            foreach (var candidate in new[] { Yawn, DirtySniff, Grimace, Swat, Sneeze })
                if (ActionAllowed(candidate))
                {
                    choices.Add(candidate);
                    if (candidate != Yawn && Cleanliness < discomfortThreshold) choices.Add(candidate);
                }
            int Pick()
            {
                return choices[Random.Range(0, choices.Count)];
            }
            var action = Pick();
            return action == lastAction ? Pick() : action;
        }

        public bool CanPlayCurious => CanStartAction(Curious);
        public bool CanPlayYawn => CanStartAction(Yawn);
        public bool CanPlaySniff => CanStartAction(Sniff);
        public bool CanPlayDirtySniff => CanStartAction(DirtySniff);
        public bool CanPlayGrimace => CanStartAction(Grimace);
        public bool CanPlaySneeze => CanStartAction(Sneeze);
        public bool CanPlaySwat => CanStartAction(Swat);

        public bool TryPlayCurious() => TryStartAction(Curious);
        public bool TryPlayYawn() => TryStartAction(Yawn);
        public bool TryPlayEmotionYawn()
        {
            if (!TryStartAction(Yawn, true)) return false;
            emotionYawn = true;
            return true;
        }
        public bool TryPlaySniff() => TryStartAction(Sniff);
        public bool TryPlayDirtySniff() => TryStartAction(DirtySniff);
        public bool TryPlayGrimace() => TryStartAction(Grimace);
        public bool TryPlaySneeze() => TryStartAction(Sneeze);
        public bool TryPlaySwat() => TryStartAction(Swat);

        bool CanStartAction(int action, bool emotion = false)
        {
            if (!isActiveAndEnabled || animator == null || !animator.isActiveAndEnabled || !animator.isInitialized ||
                activeAction != 0 || InteractionActive || !animator.HasState(0, action) ||
                animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash != Idle ||
                !ActionAllowed(action) && !(emotion && action == Yawn)) return false;

            return true;
        }

        internal bool TryStartAction(int action, bool emotion = false)
        {
            if (!CanStartAction(action, emotion)) return false;
            emotionYawn = false;
            activeAction = lastAction = action;
            actionEntered = false;
            pendingActionWait = 0f;
            swatTriggered = false;
            animator.CrossFadeInFixedTime(action, transitionDuration, 0, 0f);
            return true;
        }

        void UpdateYawnFace(float progress)
        {
            // Keep facial sprites under their existing controllers, not in the Animator.
            var opening = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.12f, .34f, progress));
            var closing = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.61f, .85f, progress));
            var mouthAmount = opening * closing;
            var eyeClose = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.08f, .32f, progress)) *
                           (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.68f, .9f, progress)));
            if (mouth != null) mouth.SetYawnPose(mouthAmount);
            if (blink != null) blink.SetExpression(1f - eyeClose);
        }

        static float Envelope(float progress, float start, float peak, float hold, float end)
        {
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, peak, progress)) *
                   (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(hold, end, progress)));
        }

        void UpdateDirtyFace(float progress)
        {
            if (activeAction == DirtySniff)
            {
                var squint = Envelope(progress, .1f, .25f, .72f, .9f);
                if (blink != null) blink.SetExpression(1f - .5f * squint);
            }
            else if (activeAction == Grimace)
            {
                var pose = Envelope(progress, .08f, .27f, .71f, .91f);
                if (blink != null) blink.SetExpression(1f - .74f * pose);
                if (mouth != null) mouth.SetYawnPose(.19f * pose);
            }
            else if (activeAction == Sneeze)
            {
                var anticipation = Envelope(progress, .05f, .32f, .47f, .61f);
                var sneeze = Envelope(progress, .42f, .52f, .61f, .82f);
                if (blink != null) blink.SetExpression(1f - Mathf.Max(.6f * anticipation, sneeze));
                if (mouth != null) mouth.SetYawnPose(Mathf.Max(.45f * anticipation, .9f * sneeze));
            }
            else if (activeAction == Swat)
            {
                var squint = Envelope(progress, .08f, .24f, .7f, .92f);
                if (blink != null) blink.SetExpression(1f - .64f * squint);
                if (!swatTriggered && progress >= .42f)
                {
                    swatTriggered = true;
                    if (dirtiness != null) dirtiness.ScareFlies();
                }
            }
        }

        public void InterruptForInteraction()
        {
            if (activeAction == 0) return;
            activeAction = 0;
            emotionYawn = false;
            actionEntered = false;
            pendingActionWait = 0f;
            if (mouth != null) mouth.SetYawnPose(0f);
            if (blink != null) blink.ClearExpression();
            if (animator != null && animator.isActiveAndEnabled && animator.isInitialized)
                animator.CrossFadeInFixedTime(Idle, transitionDuration, 0, 0f);
            Schedule();
        }
    }
}
