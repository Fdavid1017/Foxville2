using UnityEngine;
using UnityEngine.UIElements;

namespace Hangman
{
    sealed class ForestAnimation : System.IDisposable
    {
        readonly VisualElement stage;
        readonly VisualElement[] lights;
        readonly VisualElement fireflies = new() { pickingMode = PickingMode.Ignore };
        readonly Image[] foliage;
        static readonly Rect[] FoliageBounds =
        {
            new(-8, 739, 272, 208), new(56, 713, 152, 84), new(523, 29, 208, 120)
        };
        readonly Vector2[] centers =
        {
            new(100, 484), new(200, 530), new(182, 650), new(590, 434),
            new(699, 521), new(714, 715), new(265, 842), new(547, 856)
        };
        // Paw-aligned frame origins in the 1254 x 1254 sheet, measured from the top left.
        static readonly Vector2[] FrameOrigins =
        {
            new(40, 4), new(443, 4), new(846, 4),
            new(40, 416), new(443, 416), new(846, 416),
            new(40, 837), new(443, 837), new(846, 837)
        };
        static readonly int[] IdleFrames =
        {
            0, 0, 0, 0, 1, 2, 3, 4, 5, 5, 5, 5, 4, 3, 2, 1,
            0, 0, 0, 0, 6, 7, 7, 8, 0, 0, 0, 0, 1, 2, 2, 1
        };
        readonly Image fox;
        int currentFrame = -1;
        float nextPose;
        float time;
        float nextFrame;

        public ForestAnimation(VisualElement stage, VisualElement[] lights, Sprite[] foliageSprites, Texture2D foxSheet)
        {
            this.stage = stage;
            fox = stage.Q<Image>("Fox");
            fox.image = foxSheet;
            AdvancePose(0);
            this.lights = lights;
            foliage = new Image[foliageSprites.Length];
            for (int i = 0; i < foliage.Length; i++)
            {
                var bounds = FoliageBounds[i];
                var leaves = new Image { sprite = foliageSprites[i], scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore };
                leaves.style.position = Position.Absolute;
                leaves.style.left = bounds.x;
                leaves.style.top = bounds.y;
                leaves.style.width = bounds.width;
                leaves.style.height = bounds.height;
                leaves.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(i == 2 ? 0 : 100));
                stage.Insert(i, leaves);
                foliage[i] = leaves;
            }

            fireflies.style.position = Position.Absolute;
            fireflies.style.width = 750;
            fireflies.style.height = 941;
            fireflies.generateVisualContent += DrawFireflies;
            stage.Insert(foliage.Length + 1, fireflies);
        }

        public void Tick(float seconds)
        {
            if (seconds < nextFrame || lights[^1] == null) return;
            if (seconds >= nextPose) AdvancePose(seconds);
            time = seconds;
            nextFrame = seconds + 1f / 30;
            float wind = Mathf.Sin(time * 1.6f) + .4f * Mathf.Sin(time * 2.7f);
            foliage[0].style.rotate = new Rotate(Angle.Degrees(-wind * 1.35f));
            foliage[1].style.rotate = new Rotate(Angle.Degrees(-Mathf.Sin(time * 1.8f + 1) * 1.5f));
            foliage[2].style.rotate = new Rotate(Angle.Degrees(wind * 1.1f));
            fireflies.MarkDirtyRepaint();

            for (int i = 0; i < lights.Length; i++)
            {
                var light = lights[i];
                float angle = 3 * Mathf.Sin(time * 1.65f + i * 0.39f) + Mathf.Sin(time * 2.8f + i);
                light.style.rotate = new Rotate(Angle.Degrees(angle));
                if (light.ClassListContains("out"))
                {
                    light.style.unityBackgroundImageTintColor = StyleKeyword.Null;
                    continue;
                }
                float dip = Mathf.Pow(Mathf.PerlinNoise(time * 4, i + 0.37f), 4);
                light.style.unityBackgroundImageTintColor = new Color(1, 1 - dip * 0.55f, 1 - dip);
            }
        }

        void AdvancePose(float seconds)
        {
            currentFrame = (currentFrame + 1) % IdleFrames.Length;
            int pose = IdleFrames[currentFrame];
            fox.sourceRect = new Rect(FrameOrigins[pose], new Vector2(380, 380));
            fox.MarkDirtyRepaint();
            nextPose = seconds + (pose >= 6 ? 0.06f : 0.13f);
        }

        void DrawFireflies(MeshGenerationContext context)
        {
            var painter = context.painter2D;
            for (int i = 0; i < centers.Length; i++)
            {
                float phase = time * (0.62f + i * 0.035f) + i * 4;
                var point = centers[i] + new Vector2(32 * Mathf.Sin(phase), 23 * Mathf.Cos(phase * 1.7f));
                float glow = 0.55f + 0.45f * Mathf.Sin(phase * 2.4f);
                for (int ring = 7; ring > 0; ring--)
                {
                    painter.fillColor = new Color(1, 0.91f, 0.45f, ring <= 2 ? glow : glow * 0.6f / (ring * ring));
                    painter.BeginPath();
                    painter.Arc(point, ring * 2, Angle.Degrees(0), Angle.Degrees(360));
                    painter.Fill();
                }
            }
        }

        public void Dispose()
        {
            fireflies.generateVisualContent -= DrawFireflies;
            foreach (var leaves in foliage) leaves.RemoveFromHierarchy();
        }
    }
}
