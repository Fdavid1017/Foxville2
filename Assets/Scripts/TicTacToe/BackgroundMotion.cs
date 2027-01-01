using UnityEngine;
using UnityEngine.UIElements;

namespace TicTacToe
{
    static class BackgroundMotion
    {
        public static void Attach(VisualElement main)
        {
            var topBranch = main.Q(className: "leaf");
            var bottomBranch = main.Q(className: "opposite");
            topBranch.pickingMode = bottomBranch.pickingMode = PickingMode.Ignore;

            var pattern = new VisualElement { pickingMode = PickingMode.Ignore };
            pattern.AddToClassList("forest-pattern");
            main.Insert(0, pattern);

            var beetle = new VisualElement { pickingMode = PickingMode.Ignore };
            beetle.AddToClassList("forest-beetle");
            beetle.style.visibility = Visibility.Hidden;
            main.Insert(1, beetle);
            SceneVignette.Insert(main, 2, new Color(.07f, .10f, .03f, .42f));

            float nextCrossing = Time.unscaledTime + 4f;
            float crossingStart = 0f;
            float crossingDuration = 1f;
            float lane = 0f;
            bool crossing = false;
            bool movingRight = false;

            main.schedule.Execute(() =>
            {
                if (!FoxGraphics.Effects || PauseMenu.Blocked) return;
                float now = Time.unscaledTime;
                topBranch.style.rotate = new Rotate(Mathf.Sin(now * 0.88f) * 2.2f);
                bottomBranch.style.rotate = new Rotate(180f + Mathf.Sin(now * 0.73f + 1.4f) * 2f);

                float width = main.layout.width;
                float height = main.layout.height;
                if (width <= 0f || height <= 0f || float.IsNaN(width) || float.IsNaN(height)) return;

                if (!crossing)
                {
                    if (now < nextCrossing) return;
                    crossing = true;
                    movingRight = !movingRight;
                    crossingStart = now;
                    crossingDuration = (width + 96f) / 126f;
                    lane = Random.Range(0.23f, 0.77f);
                    beetle.style.visibility = Visibility.Visible;
                }

                float elapsed = now - crossingStart;
                float progress = elapsed / crossingDuration;
                if (progress >= 1f)
                {
                    crossing = false;
                    nextCrossing = now + Random.Range(9f, 17f);
                    beetle.style.visibility = Visibility.Hidden;
                    return;
                }

                float x = Mathf.Lerp(-48f, width + 48f, movingRight ? progress : 1f - progress);
                float y = height * lane + Mathf.Sin(elapsed * 1.15f) * 20f;
                float tilt = Mathf.Cos(elapsed * 1.15f) * 10f;
                beetle.style.translate = new Translate(Mathf.Round(x), Mathf.Round(y));
                beetle.style.rotate = new Rotate(movingRight ? tilt : 180f - tilt);
                beetle.EnableInClassList("forest-beetle-alt", Mathf.FloorToInt(elapsed * 9f) % 2 == 1);
            }).Every(33);
        }
    }
}
