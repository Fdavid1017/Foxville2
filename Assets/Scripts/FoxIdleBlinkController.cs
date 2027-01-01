using UnityEngine;

namespace MainGame
{
    [RequireComponent(typeof(PetLoveDisplayController))]
    public class FoxIdleBlinkController : MonoBehaviour
    {
        [SerializeField] Sprite leftClosed;
        [SerializeField] Sprite rightClosed;
        [SerializeField] Vector2 blinkInterval = new Vector2(3.2f, 7.5f);

        const float CloseTime = 0.085f;
        const float HoldTime = 0.045f;
        const float OpenTime = 0.115f;
        const float BlinkDuration = CloseTime + HoldTime + OpenTime;

        Eye left;
        Eye right;
        GameObject leftHeart;
        GameObject rightHeart;
        float wait;
        float elapsed;
        bool blinking;
        bool doubleBlink;
        bool expressionActive;
        float restingOpenness = 1f;
        float appliedRestingOpenness = 1f;

        class Eye
        {
            public readonly SpriteRenderer Renderer;
            readonly SpriteRenderer pupil;
            readonly Sprite open;
            readonly Sprite closed;
            readonly Vector3 eyeScale;
            readonly Vector3 pupilScale;
            readonly bool pupilEnabled;

            public Eye(GameObject eye, GameObject pupilObject, Sprite closedSprite)
            {
                Renderer = eye.GetComponent<SpriteRenderer>();
                pupil = pupilObject.GetComponent<SpriteRenderer>();
                open = Renderer.sprite;
                closed = closedSprite;
                eyeScale = Renderer.transform.localScale;
                pupilScale = pupil.transform.localScale;
                pupilEnabled = pupil.enabled;
            }

            public void SetPose(float openness, bool shut)
            {
                Renderer.sprite = shut && closed != null ? closed : open;
                // The SpriteMask is on the eye itself, so it contracts with the sclera.
                var eyeHeight = shut && closed != null ? 1f : openness;
                Renderer.transform.localScale = new Vector3(eyeScale.x, eyeScale.y * eyeHeight, eyeScale.z);
                pupil.transform.localScale = new Vector3(pupilScale.x, pupilScale.y * openness, pupilScale.z);
                pupil.enabled = pupilEnabled && !shut && openness > .16f;
            }
        }

        void Awake()
        {
            var parts = GetComponent<PetLoveDisplayController>().FoxEyeParts;
            left = new Eye(parts.leftEye, parts.leftEyePupil, leftClosed);
            right = new Eye(parts.rightEye, parts.rightEyePupil, rightClosed);
            leftHeart = parts.leftHeartEye;
            rightHeart = parts.rightHeartEye;
        }

        void OnEnable()
        {
            ScheduleBlink();
        }

        void Update()
        {
            Tick(Time.deltaTime);
        }

        void OnDisable()
        {
            CancelBlink();
        }

        void ScheduleBlink()
        {
            wait = Random.Range(blinkInterval.x, blinkInterval.y);
        }

        public void CancelBlink()
        {
            if (left == null || right == null) return;
            expressionActive = false;
            left.SetPose(restingOpenness, false);
            right.SetPose(restingOpenness, false);
            appliedRestingOpenness = restingOpenness;
            blinking = false;
            doubleBlink = false;
            elapsed = 0f;
            ScheduleBlink();
        }

        public void SetExpression(float openness)
        {
            if (left == null || right == null || leftHeart.activeInHierarchy || rightHeart.activeInHierarchy ||
                !left.Renderer.gameObject.activeInHierarchy || !right.Renderer.gameObject.activeInHierarchy) return;
            expressionActive = true;
            blinking = false;
            doubleBlink = false;
            openness = Mathf.Clamp01(openness);
            var shut = openness <= .13f;
            left.SetPose(Mathf.Max(.13f, openness), shut);
            right.SetPose(Mathf.Max(.13f, openness), shut);
        }

        public void ClearExpression()
        {
            if (expressionActive) CancelBlink();
        }

        public void SetRestingOpenness(float openness)
        {
            restingOpenness = Mathf.Clamp(openness, .14f, 1f);
        }

        internal void Tick(float deltaTime)
        {
            if (left == null || right == null) return;
            if (leftHeart.activeInHierarchy || rightHeart.activeInHierarchy ||
                !left.Renderer.gameObject.activeInHierarchy || !right.Renderer.gameObject.activeInHierarchy)
            {
                if (blinking || expressionActive) CancelBlink();
                return;
            }
            if (expressionActive) return;

            if (!blinking)
            {
                wait -= deltaTime;
                if (wait > 0f)
                {
                    if (!Mathf.Approximately(appliedRestingOpenness, restingOpenness))
                    {
                        left.SetPose(restingOpenness, false);
                        right.SetPose(restingOpenness, false);
                        appliedRestingOpenness = restingOpenness;
                    }
                    return;
                }
                blinking = true;
                elapsed = -wait;
            }
            else
            {
                elapsed += deltaTime;
            }

            if (elapsed >= BlinkDuration)
            {
                left.SetPose(restingOpenness, false);
                right.SetPose(restingOpenness, false);
                appliedRestingOpenness = restingOpenness;
                blinking = false;
                if (!doubleBlink && Random.value < .14f)
                {
                    doubleBlink = true;
                    wait = Random.Range(.14f, .22f);
                }
                else
                {
                    doubleBlink = false;
                    ScheduleBlink();
                }
                return;
            }

            var shut = elapsed >= CloseTime && elapsed < CloseTime + HoldTime;
            var openness = elapsed < CloseTime
                ? Mathf.SmoothStep(restingOpenness, .13f, elapsed / CloseTime)
                : Mathf.SmoothStep(.13f, restingOpenness, (elapsed - CloseTime - HoldTime) / OpenTime);
            left.SetPose(openness, shut);
            right.SetPose(openness, shut);
        }
    }
}
