using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MainGame
{
    internal sealed class KitchenFeedingPresentation
    {
        readonly Image food;
        readonly Image[] particles = new Image[7];
        readonly AudioSource sound;
        readonly AudioClip bite;
        readonly AudioClip sip;

        internal KitchenFeedingPresentation(RectTransform parent, Sprite disc, AudioSource sound)
        {
            this.sound = sound;
            sound.playOnAwake = false;
            sound.spatialBlend = 0f;
            bite = Resources.Load<AudioClip>("Feeding/Bite");
            sip = Resources.Load<AudioClip>("Feeding/Sip");

            food = KitchenConsumablesController.CreateImage("Held food", parent, Vector2.zero,
                new Vector2(37f, 43f), null, Color.white);
            food.preserveAspect = true;
            food.enabled = false;
            for (var index = 0; index < particles.Length; index++)
            {
                particles[index] = KitchenConsumablesController.CreateImage("Feeding particle", parent,
                    Vector2.zero, Vector2.one, disc, Color.white);
                particles[index].enabled = false;
            }
        }

        internal void Lift(Sprite icon, Vector2 position)
        {
            food.sprite = icon;
            food.color = Color.white;
            food.rectTransform.anchoredPosition = position;
            food.rectTransform.localScale = Vector3.one;
            food.rectTransform.localRotation = Quaternion.identity;
            food.enabled = true;
        }

        internal void Follow(Vector2 target)
        {
            var rect = food.rectTransform;
            var displacement = target - rect.anchoredPosition;
            var smooth = 1f - Mathf.Exp(-24f * Time.unscaledDeltaTime);
            rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, smooth);
            var tilt = Mathf.Clamp(-displacement.x * 1.15f, -15f, 15f);
            rect.localRotation = Quaternion.Slerp(rect.localRotation, Quaternion.Euler(0f, 0f, tilt), smooth);
        }

        internal IEnumerator ReturnTo(Vector2 target, Action completed)
        {
            var rect = food.rectTransform;
            var start = rect.anchoredPosition;
            var startRotation = rect.localRotation;
            const float duration = .28f;
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                var progress = elapsed / duration;
                var ease = Mathf.SmoothStep(0f, 1f, progress);
                rect.anchoredPosition = Vector2.LerpUnclamped(start, target, ease) +
                                        Vector2.up * (8f * Mathf.Sin(progress * Mathf.PI));
                rect.localRotation = Quaternion.Slerp(startRotation, Quaternion.identity, ease);
                yield return null;
            }

            food.enabled = false;
            completed();
        }

        internal IEnumerator React(ConsumableItem item, MouthController mouth, Func<Vector2> anchor, Action completed)
        {
            var drink = item.Category == ConsumableCategory.Drink;
            var rect = food.rectTransform;
            var start = rect.anchoredPosition;
            var startRotation = rect.localRotation;
            var clip = drink ? sip : bite;
            var intakeTime = drink ? .39f : .15f;
            var duration = drink ? 1.05f : .68f;
            var cuePlayed = false;

            mouth.SetFeedingPose(true);
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                if (mouth == null || !mouth.isActiveAndEnabled) break;
                var center = anchor();
                var approach = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / .12f));
                var tipping = drink ? Mathf.Sin(Mathf.PI * .72f * Mathf.Clamp01(elapsed / intakeTime)) : 0f;
                var end = center + new Vector2(8f, -6f) * tipping;
                var swallow = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(intakeTime - .03f, intakeTime + .13f, elapsed));
                rect.anchoredPosition = Vector2.Lerp(start, end, approach);
                rect.localRotation = Quaternion.Slerp(startRotation, Quaternion.Euler(0f, 0f, -37f * tipping), approach);
                rect.localScale = Vector3.one * Mathf.Lerp(1f, .34f, swallow);
                food.color = new Color(1f, 1f, 1f, 1f - swallow);

                if (!cuePlayed && elapsed >= .09f)
                {
                    if (clip != null)
                    {
                        sound.volume = FoxAudio.Effects;
                        sound.pitch = FoxAudio.RandomPitch();
                        sound.PlayOneShot(clip, drink ? 1f : .45f);
                    }
                    cuePlayed = true;
                }

                var chew = Mathf.Max(0f, elapsed - intakeTime);
                var shape = drink ? Mathf.Lerp(.64f, 1f, swallow) :
                    Mathf.Lerp(1f, .30f + .30f * Mathf.Abs(Mathf.Cos(chew * 22f)), swallow);
                if (elapsed < intakeTime + (drink ? .16f : .29f))
                    mouth.SetFeedingMotion(Vector3.zero, shape, Mathf.Lerp(1f, 1.12f, swallow));
                else
                    mouth.SetFeedingPose(false);

                var particleTime = elapsed - intakeTime - (drink ? .11f : 0f);
                if (particleTime >= 0f)
                    AnimateParticles(center, particleTime / (drink ? .52f : .43f), drink, item.ID == "pizza");
                yield return null;
            }

            HideEffects();
            completed();
        }

        void AnimateParticles(Vector2 center, float progress, bool drink, bool pizza)
        {
            var count = drink ? 3 : pizza ? particles.Length : 5;
            for (var index = 0; index < count; index++)
            {
                var particle = particles[index];
                var time = Mathf.Clamp01(progress - index * (drink ? .09f : .024f));
                particle.enabled = time > 0f && time < 1f;
                if (!particle.enabled) continue;

                var rect = particle.rectTransform;
                var angle = (index * 117f + 32f) * Mathf.Deg2Rad;
                var trajectory = drink ? new Vector2(10f + index * 6f, 12f + index * 2f) :
                    new Vector2(Mathf.Cos(angle) * 23f, 12f + Mathf.Sin(angle) * 15f);
                rect.anchoredPosition = center + trajectory * Mathf.Sin(time * 1.57f) +
                                        Vector2.down * (drink ? 0f : time * time * 21f);
                var size = drink ? Mathf.Lerp(3f, 8f, time) : 2.7f + index % 3 * .8f;
                rect.sizeDelta = new Vector2(size, size * (drink ? .72f : .83f));
                rect.localRotation = Quaternion.Euler(0f, 0f, index * 30f + time * 85f);
                var tint = drink ? new Color(.93f, .97f, .87f) :
                    Color.Lerp(new Color(.98f, .70f, .37f), new Color(.71f, .38f, .14f), index % 3 / 2f);
                tint.a = (drink ? .74f : 1f) * (1f - Mathf.SmoothStep(.0f, 1f, time));
                particle.color = tint;
            }
        }

        internal void Clear()
        {
            HideEffects();
            sound.Stop();
        }

        void HideEffects()
        {
            food.enabled = false;
            foreach (var particle in particles) particle.enabled = false;
        }

        internal static Sprite CreateDisc(float feather = 1f)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Platter interface circle",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var offset = new Vector2(x + .5f - size * .5f, y + .5f - size * .5f);
                    var alpha = (byte)(255f * Mathf.Clamp01((size * .5f - .5f - offset.magnitude) / feather));
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(.5f, .5f));
        }
    }
}
