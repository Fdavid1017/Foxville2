using UnityEngine;

namespace MainGame
{
    [RequireComponent(typeof(Animator), typeof(PetController), typeof(FoxIdleBlinkController))]
    public class FoxIdleActionController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] float yawnFatigueThreshold = 50f;
        [SerializeField] Vector2 actionInterval = new Vector2(12f, 28f);
        [SerializeField, Min(.01f)] float transitionDuration = .22f;

        static readonly int Idle = Animator.StringToHash("Base Layer.FoxIdle");
        static readonly int Curious = Animator.StringToHash("Base Layer.FoxCurious");
        static readonly int Yawn = Animator.StringToHash("Base Layer.FoxYawn");
        static readonly int Sniff = Animator.StringToHash("Base Layer.FoxSniff");

        Animator animator;
        PetController pet;
        MouthController mouth;
        PetLoveDisplayController love;
        FoxIdleBlinkController blink;
        int activeAction;
        int lastAction;
        float wait;
        bool wasBlocked;
        bool actionEntered;
        float pendingActionWait;

        void Awake()
        {
            animator = GetComponent<Animator>();
            pet = GetComponent<PetController>();
            blink = GetComponent<FoxIdleBlinkController>();
            love = GetComponent<PetLoveDisplayController>();
            mouth = GetComponentInChildren<MouthController>(true);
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

        bool InteractionActive => ConsumableTableItemController.IsDraggingItem ||
                                  (mouth != null && mouth.IsFeeding) ||
                                  (love != null && love.IsLoveEffectActive) ||
                                  (pet.PetStats != null && pet.PetStats.IsSleeping);

        void Schedule()
        {
            var minimum = Mathf.Max(.1f, actionInterval.x);
            wait = Random.Range(minimum, Mathf.Max(minimum, actionInterval.y));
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
                if (activeAction == Yawn && !YawnAllowed)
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
                return;
            }

            if (animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash != Idle) return;

            wait -= deltaTime;
            if (wait <= 0f && !TryStartAction(ChooseAction(YawnAllowed))) Schedule();
        }

        int ChooseAction(bool allowYawn)
        {
            // Reroll a repeat once, rather than forcing a predictable alternating sequence.
            int Pick()
            {
                var choice = Random.Range(0, allowYawn ? 3 : 2);
                return choice == 0 ? Curious : choice == 1 ? Sniff : Yawn;
            }
            var action = Pick();
            return action == lastAction ? Pick() : action;
        }

        public bool CanPlayCurious => CanStartAction(Curious);
        public bool CanPlayYawn => CanStartAction(Yawn);
        public bool CanPlaySniff => CanStartAction(Sniff);

        public bool TryPlayCurious() => TryStartAction(Curious);
        public bool TryPlayYawn() => TryStartAction(Yawn);
        public bool TryPlaySniff() => TryStartAction(Sniff);

        bool CanStartAction(int action)
        {
            if (!isActiveAndEnabled || animator == null || !animator.isActiveAndEnabled || !animator.isInitialized ||
                activeAction != 0 || InteractionActive || !animator.HasState(0, action) ||
                animator.IsInTransition(0) || animator.GetCurrentAnimatorStateInfo(0).fullPathHash != Idle ||
                (action != Curious && action != Sniff && action != Yawn) ||
                (action == Yawn && !YawnAllowed)) return false;

            return true;
        }

        internal bool TryStartAction(int action)
        {
            if (!CanStartAction(action)) return false;
            activeAction = lastAction = action;
            actionEntered = false;
            pendingActionWait = 0f;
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

        public void InterruptForInteraction()
        {
            if (activeAction == 0) return;
            activeAction = 0;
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
