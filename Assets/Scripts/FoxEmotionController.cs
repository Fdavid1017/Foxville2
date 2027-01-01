using UnityEngine;

namespace MainGame
{
    [DisallowMultipleComponent]
    public sealed class FoxEmotionController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] float enterThreshold = 25f;
        [SerializeField, Range(0f, 100f)] float exitThreshold = 33f;
        [SerializeField, Min(0f)] float reactionCooldown = 15f;

        readonly FoxEmotionState state = new();
        readonly float[] lastReaction = { -1000f, -1000f, -1000f, -1000f };
        PetController pet;
        FoxIdleActionController idle;
        FoxIdleBlinkController blink;
        MouthController mouth;
        PetLoveDisplayController love;
        Transform leftBrow, rightBrow;
        Quaternion leftRest, rightRest;
        SpriteRenderer leftEye, rightEye, rightTear;
        Sprite rightOpen;
        FoxEyeController[] gaze;
        FoxEmotion current, pending;
        float reactionTime, expression;
        bool browsApplied, reactionFace;

        void Start()
        {
            pet = GetComponent<PetController>();
            idle = GetComponent<FoxIdleActionController>();
            blink = GetComponent<FoxIdleBlinkController>();
            mouth = GetComponentInChildren<MouthController>(true);
            love = GetComponent<PetLoveDisplayController>();
            if (love == null) return;
            leftEye = love.FoxEyeParts.leftEye.GetComponent<SpriteRenderer>();
            rightEye = love.FoxEyeParts.rightEye.GetComponent<SpriteRenderer>();
            rightOpen = rightEye.sprite;
            gaze = new[] { love.FoxEyeParts.leftEyePupil.GetComponent<FoxEyeController>(),
                love.FoxEyeParts.rightEyePupil.GetComponent<FoxEyeController>() };
            var head = leftEye.transform.parent;
            leftBrow = head.Find("Eyebrow_L");
            rightBrow = head.Find("Eyebrow_R");
            if (leftBrow != null) leftRest = leftBrow.localRotation;
            if (rightBrow != null) rightRest = rightBrow.localRotation;
            var tear = Resources.Load<Sprite>("FoxExpressions/Tear");
            if (tear != null)
            {
                var side = leftEye.transform.position.x < rightEye.transform.position.x ? -1f : 1f;
                rightTear = CreateTear(rightEye, tear, -side);
            }
        }

        static SpriteRenderer CreateTear(SpriteRenderer eye, Sprite sprite, float side)
        {
            var tear = new GameObject("Tear").AddComponent<SpriteRenderer>();
            tear.transform.SetParent(eye.transform, false);
            tear.sprite = sprite;
            var bounds = eye.sprite.bounds;
            tear.transform.localPosition = bounds.center + new Vector3(side * bounds.size.x * .34f, -bounds.size.y * .32f, 0f);
            var scale = bounds.size.y * .52f / sprite.bounds.size.y;
            tear.transform.localScale = Vector3.one * scale;
            tear.sortingLayerID = eye.sortingLayerID;
            tear.sortingOrder = eye.sortingOrder + 3;
            tear.enabled = false;
            return tear;
        }

        void LateUpdate()
        {
            if (pet == null || pet.PetStats == null || blink == null) return;
            var stats = pet.PetStats;
            var selected = state.Update(stats.Hunger, stats.Fatigue, stats.Mood, enterThreshold, exitThreshold);
            if (selected != current)
            {
                current = selected;
                pending = selected != FoxEmotion.None && Time.time - lastReaction[(int)selected] >= reactionCooldown
                    ? selected : FoxEmotion.None;
                EndReaction();
            }

            var blocked = stats.IsSleeping || stats.IsSick || SoapController.BathActive ||
                          ConsumableTableItemController.IsDraggingItem || (mouth != null && mouth.IsFeeding) ||
                          (love != null && love.IsLoveEffectActive) || (idle != null && idle.IsActionActive);
            if (blocked)
            {
                EndReaction();
                ApplyRest(FoxEmotion.None, 0f);
                return;
            }

            expression = Mathf.MoveTowards(expression, 1f, Time.deltaTime * 4f);
            ApplyRest(current, expression);

            if (pending != FoxEmotion.None && reactionTime <= 0f)
            {
                if (pending == FoxEmotion.Tired)
                {
                    if (idle == null || !idle.TryPlayEmotionYawn()) return;
                    lastReaction[(int)pending] = Time.time;
                    pending = FoxEmotion.None;
                    return;
                }
                lastReaction[(int)pending] = Time.time;
                pending = FoxEmotion.None;
                reactionTime = .85f;
            }

            if (reactionTime <= 0f) return;
            reactionTime = Mathf.Max(0f, reactionTime - Time.deltaTime);
            var progress = 1f - reactionTime / .85f;
            var pulse = Mathf.Sin(progress * Mathf.PI);
            if (current == FoxEmotion.Hungry)
                pulse *= .45f + .55f * Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 2f));
            blink.SetExpression(current == FoxEmotion.Hungry ? 1f - .5f * pulse : 1f - .65f * pulse);
            if (current == FoxEmotion.Hungry) mouth?.SetYawnPose(.24f * pulse);
            reactionFace = true;
            if (reactionTime <= 0f) EndReaction();
        }

        void ApplyRest(FoxEmotion emotion, float amount)
        {
            if (emotion == FoxEmotion.None) expression = 0f;
            blink.SetRestingOpenness(emotion == FoxEmotion.Tired ? Mathf.Lerp(1f, .52f, amount) :
                emotion == FoxEmotion.Sad ? Mathf.Lerp(1f, .88f, amount) : 1f);
            var sad = emotion == FoxEmotion.Sad ? amount : 0f;
            mouth?.SetSadPose(sad > .05f);
            if (gaze != null)
                foreach (var eye in gaze)
                    if (eye != null) eye.VerticalGazeBias = -.12f * sad;
            if (leftBrow != null && rightBrow != null)
            {
                if (sad > 0f)
                {
                    var sign = leftBrow.position.x < rightBrow.position.x ? 1f : -1f;
                    leftBrow.localRotation = leftRest * Quaternion.Euler(0f, 0f, sign * 18f * sad);
                    rightBrow.localRotation = rightRest * Quaternion.Euler(0f, 0f, -sign * 18f * sad);
                    browsApplied = true;
                }
                else if (browsApplied)
                {
                    leftBrow.localRotation = leftRest;
                    rightBrow.localRotation = rightRest;
                    browsApplied = false;
                }
            }
            if (rightTear != null) rightTear.enabled = sad > .05f && rightEye.sprite == rightOpen;
            if (rightTear != null) rightTear.color = new Color(1f, 1f, 1f, sad);
        }

        void EndReaction()
        {
            reactionTime = 0f;
            if (!reactionFace) return;
            blink?.ClearExpression();
            mouth?.SetYawnPose(0f);
            reactionFace = false;
        }

        void OnDisable()
        {
            EndReaction();
            if (blink != null) ApplyRest(FoxEmotion.None, 0f);
        }
    }
}
