using UnityEngine;
using UnityEngine.UIElements;

namespace Hangman
{
    sealed class ForestAnimation : System.IDisposable
    {
        readonly VisualElement stage;
        readonly VisualElement[] lights;
        readonly VisualElement fireflies = new() { pickingMode = PickingMode.Ignore };
        readonly Material material;
        readonly Vector2[] centers =
        {
            new(100, 484), new(200, 530), new(182, 650), new(590, 434),
            new(699, 521), new(714, 715), new(265, 842), new(547, 856)
        };
        readonly VisualElement fox;
        Texture foxSource;
        RenderTexture foxFrame;
        Texture source;
        RenderTexture frame;
        float time;
        float nextFrame;

        public ForestAnimation(VisualElement stage, VisualElement[] lights, Shader shader, Texture2D blink)
        {
            this.stage = stage;
            fox = stage.Q("Fox");
            this.lights = lights;
            material = new Material(shader);
            material.SetTexture("_Blink", blink);
            fireflies.style.position = Position.Absolute;
            fireflies.style.width = 750;
            fireflies.style.height = 941;
            fireflies.generateVisualContent += DrawFireflies;
            stage.Insert(1, fireflies);
        }

        public void Tick(float seconds)
        {
            if (seconds < nextFrame || lights[^1] == null) return;
            if (frame == null)
            {
                var background = stage.resolvedStyle.backgroundImage;
                source = background.sprite != null ? background.sprite.texture : background.texture;
                var sprite = fox.resolvedStyle.backgroundImage;
                foxSource = sprite.sprite != null ? sprite.sprite.texture : sprite.texture;
                if (source == null || foxSource == null) return;
                foxFrame = new RenderTexture(550, 550, 0);
                foxFrame.Create();
                fox.style.backgroundImage = Background.FromRenderTexture(foxFrame);
                frame = new RenderTexture(source.width, source.height, 0);
                frame.Create();
                stage.style.backgroundImage = Background.FromRenderTexture(frame);
            }

            time = seconds;
            nextFrame = seconds + 1f / 30;
            material.SetFloat("_Seconds", time);
            var previous = RenderTexture.active;
            material.SetFloat("_Fox", 0);
            Graphics.Blit(source, frame, material);
            material.SetFloat("_Fox", 1);
            Graphics.Blit(foxSource, foxFrame, material);
            RenderTexture.active = previous;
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
            Object.Destroy(foxFrame);
            Object.Destroy(frame);
            Object.Destroy(material);
        }
    }
}
