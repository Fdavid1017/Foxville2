using System.Collections.Generic;
using UnityEngine;

namespace MainGame
{
    [DisallowMultipleComponent]
    public sealed class SickFoxVisuals : MonoBehaviour
    {
        const float RecoveryDuration = 2.5f;
        const float RefusalDuration = .72f;

        static readonly int SickAmount = Shader.PropertyToID("_SickAmount");
        static readonly int SickEyes = Shader.PropertyToID("_SickEyes");

        readonly List<(SpriteRenderer renderer, Material original, Material sick)> recolored = new();
        MouthController mouth;
        SpriteRenderer smile;
        Sprite normalMouthSprite;
        Sprite thermometerMouthSprite;
        SpriteRenderer thermometer;
        Material furMaterial;
        Material eyeMaterial;
        FoxIdleBlinkController blink;
        FoxIdleActionController idle;
        DirtinessController dirtiness;
        Transform head;
        Quaternion headRest;
        Vector3 headPosition;
        Vector3 headPivot;
        Vector3 smileRest;
        float sickness;
        float refusal;
        bool wasSick;
        bool ownsExpression;
        bool hasActiveMaterials;
        bool mouthOverridden;

        internal void Initialize(MouthController controller, SpriteRenderer closedMouth)
        {
            var fox = GetComponentInParent<PetController>();
            head = transform.parent;
            if (fox == null || head == null || head.parent == null || closedMouth == null) return;

            mouth = controller;
            smile = closedMouth;
            normalMouthSprite = smile.sprite;
            headRest = head.localRotation;
            headPosition = head.localPosition;
            var headSprite = head.Find("Head_1");
            if (headSprite != null) headPivot = headSprite.localPosition;
            smileRest = smile.transform.localScale;

            blink = fox.GetComponent<FoxIdleBlinkController>();
            idle = fox.GetComponent<FoxIdleActionController>();
            dirtiness = fox.GetComponent<DirtinessController>();

            var shader = Resources.Load<Shader>("SickFox");
            if (shader != null)
            {
                furMaterial = new Material(shader);
                eyeMaterial = new Material(shader);
                eyeMaterial.SetFloat(SickEyes, 1f);
                foreach (var renderer in fox.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (renderer.transform.parent == head && (renderer.name is "Pupill_L" or "Pupill_R"))
                        recolored.Add((renderer, renderer.sharedMaterial, eyeMaterial));
                    else if (IsFur(renderer.transform))
                        recolored.Add((renderer, renderer.sharedMaterial, furMaterial));
                }
            }

            var sprite = Resources.Load<Sprite>("Medicine/Thermometer");
            thermometerMouthSprite = Resources.Load<Sprite>("Medicine/ThermometerMouth");
            if (sprite == null || normalMouthSprite == null) return;

            thermometer = new GameObject("Sick Thermometer").AddComponent<SpriteRenderer>();
            thermometer.enabled = false;
            thermometer.sprite = sprite;
            thermometer.sortingLayerID = smile.sortingLayerID;
            thermometer.sortingOrder = smile.sortingOrder + 1;
            thermometer.sharedMaterial = smile.sharedMaterial;
            thermometer.gameObject.layer = smile.gameObject.layer;

            var anchor = smile.transform;
            var mouthSize = Vector3.Scale(normalMouthSprite.bounds.size, anchor.localScale);
            var scale = mouthSize.x * 1.45f / sprite.bounds.size.x;
            var angle = Quaternion.Euler(0f, 0f, -7f);
            var grip = new Vector3(Mathf.Lerp(sprite.bounds.min.x, sprite.bounds.max.x, .1f), sprite.bounds.center.y);
            thermometer.transform.SetParent(anchor.parent, false);
            thermometer.transform.localScale = Vector3.one * scale;
            thermometer.transform.localRotation = angle;
            thermometer.transform.localPosition = anchor.localPosition +
                new Vector3(mouthSize.x * .27f, mouthSize.y * .18f) - angle * (grip * scale);
        }

        bool IsFur(Transform part)
        {
            if (part.parent == head)
                return part.name is "Head_1" or "Ear_L" or "Ear_L copy";

            var body = head.parent.Find("Body");
            if (body == null) return false;
            if (part.parent == body)
                return part.name is "Body_1" or "Chest" or "Tail" or "Arm_L" or "Arm_R" or "Leg_L" or "Leg_R";
            return part.name == "Belly" && part.parent == body.Find("Body_1");
        }

        public void Refuse()
        {
            if (mouth == null) return;
            idle?.InterruptForInteraction();
            FoxAudio.Play(FoxAudio.Cue.Wrong, .36f);
            refusal = RefusalDuration;
        }

        void LateUpdate()
        {
            if (mouth == null) return;
            var stats = PetController.Instance?.PetStats;
            if (stats == null) return;

            var sick = stats.IsSick;
            if (wasSick && !sick)
            {
                refusal = 0f;
                dirtiness?.PlayBathSparkles();
            }

            wasSick = sick;
            sickness = sick ? 1f : Mathf.MoveTowards(sickness, 0f, Time.deltaTime / RecoveryDuration);
            ApplyMaterials(sickness);

            var restingFace = !stats.IsSleeping && !mouth.IsOpen && smile.enabled;
            var refusing = refusal > 0f && restingFace;
            if (thermometer != null)
            {
                thermometer.enabled = sick && restingFace && !refusing;
                smile.sprite = thermometer.enabled && thermometerMouthSprite != null
                    ? thermometerMouthSprite
                    : normalMouthSprite;
            }

            if (refusal > 0f)
            {
                var t = 1f - refusal / RefusalDuration;
                var weight = refusing ? Mathf.Sin(t * Mathf.PI) : 0f;
                var rotation = Quaternion.Euler(0f, weight * 23f, weight * Mathf.Sin(t * Mathf.PI * 6f) * 9f);
                refusal = Mathf.Max(0f, refusal - Time.deltaTime);
                MoveHead(refusal > 0f ? rotation : Quaternion.identity);
            }
            else if (mouthOverridden)
            {
                MoveHead(Quaternion.identity);
            }

            var celebrating = !sick && sickness > .55f && restingFace;
            if (refusing || celebrating)
            {
                smile.transform.localScale = Vector3.Scale(smileRest, refusing
                    ? new Vector3(.82f, .34f, 1f)
                    : new Vector3(1.16f, 1.14f, 1f));
                mouthOverridden = true;
            }
            else if (mouthOverridden)
            {
                smile.transform.localScale = smileRest;
                mouthOverridden = false;
            }

            if (restingFace && (sickness > 0f || refusing))
            {
                var openness = refusing ? .22f : celebrating
                    ? Mathf.Lerp(1f, .65f, Mathf.Sin(Mathf.InverseLerp(.55f, 1f, sickness) * Mathf.PI))
                    : Mathf.Lerp(1f, .64f, sickness);
                blink?.SetExpression(openness);
                ownsExpression = true;
            }
            else if (ownsExpression)
            {
                blink?.ClearExpression();
                ownsExpression = false;
            }
        }

        void MoveHead(Quaternion rotation)
        {
            head.localRotation = headRest * rotation;
            head.localPosition = headPosition + headRest * (headPivot - rotation * headPivot);
        }

        void ApplyMaterials(float amount)
        {
            if (furMaterial == null) return;
            var active = amount > 0f;
            if (hasActiveMaterials != active)
            {
                foreach (var (renderer, original, sick) in recolored)
                    if (renderer != null) renderer.sharedMaterial = active ? sick : original;
                hasActiveMaterials = active;
            }
            if (!active) return;

            furMaterial.SetFloat(SickAmount, amount);
            eyeMaterial.SetFloat(SickAmount, amount);
        }

        void OnDisable()
        {
            if (mouth == null) return;
            if (thermometer != null)
            {
                thermometer.enabled = false;
                smile.sprite = normalMouthSprite;
            }
            if (ownsExpression) blink?.ClearExpression();
            ownsExpression = false;

            if (mouthOverridden) smile.transform.localScale = smileRest;
            if (head != null && (refusal > 0f || mouthOverridden)) MoveHead(Quaternion.identity);
            mouthOverridden = false;
            ApplyMaterials(0f);
            refusal = 0f;
        }

        void OnDestroy()
        {
            if (furMaterial != null) Destroy(furMaterial);
            if (eyeMaterial != null) Destroy(eyeMaterial);
        }
    }
}
