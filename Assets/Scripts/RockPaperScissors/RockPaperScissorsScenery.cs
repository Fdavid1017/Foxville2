using UnityEngine;
using UnityEngine.UI;

public sealed partial class RockPaperScissorsGame
{
    [SerializeField] Sprite lantern, cloud, cloudBank, petal;

    RectTransform scenery;
    readonly Image[] lights = new Image[2], petals = new Image[30];
    readonly RectTransform[] shadows = new RectTransform[2];
    readonly (float x, float y, float width, float speed)[] wind =
    {
        (-410, 98, 194, 7), (-232, 147, 221, 9), (24, 116, 150, 7),
        (212, 185, 164, 5), (275, 102, 210, 7), (-60, 211, 121, 5)
    };
    Image[] clouds;

    void BuildScenery(RectTransform sky)
    {
        scenery = Box(sky, "Breeze");
        var opening = Box(scenery, "Sky", -53, 0, 952, 720);
        opening.gameObject.AddComponent<RectMask2D>();
        clouds = new Image[wind.Length];
        for (int i = 0; i < clouds.Length; i++)
        {
            var art = i % 2 == 0 ? cloudBank : cloud;
            float w = wind[i].width;
            clouds[i] = Tile(opening, "Cloud", 0, 0, w, w * art.rect.height / art.rect.width, Color.white, art);
        }
        for (int i = 0; i < lights.Length; i++)
        {
            var lamp = Tile(scenery, "Lantern", 0, 0, 93, 169, Color.white, lantern);
            lamp.rectTransform.pivot = new Vector2(.5f, 1);
            lamp.rectTransform.anchoredPosition = new Vector2(i == 0 ? -602 : 602, 239);
            lights[i] = lamp;
        }
        for (int i = 0; i < petals.Length; i++)
        {
            float size = 8 + i % 5 * 2;
            petals[i] = Tile(scenery, "Blossom", 0, 0, size, size, Color.white, petal);
        }
    }

    void BuildShadows()
    {
        var shade = new Color32(42, 8, 48, 132);
        for (int i = 0; i < shadows.Length; i++)
        {
            var shadow = shadows[i] = Box(stage, "Foot shadow", 0, 0, 220, 22);
            for (int row = -2; row <= 2; row++)
                Tile(shadow, "Shade", 0, row * 5, 224 - 23 * row * row, 5, shade);
        }
    }

    void LateUpdate()
    {
        if (!scenery || phase == Phase.Exit || versus.activeSelf) return;
        if (!FoxGraphics.Effects || PauseMenu.Blocked) return;
        float t = Time.unscaledTime;
        scenery.localScale = Vector3.one * (((RectTransform)scenery.parent).rect.width / 1280);
        for (int i = 0; i < clouds.Length; i++)
        {
            var lane = wind[i];
            float x = Mathf.Repeat(lane.x + 600 + t * lane.speed, 1200) - 600;
            float fade = lane.y > 160 ? Mathf.InverseLerp(340, 210, Mathf.Abs(x - 45)) : 1;
            var image = clouds[i];
            image.rectTransform.anchoredPosition = new Vector2(x, lane.y);
            image.color = new Color(1, .95f, .92f, fade * .78f);
        }
        for (int i = 0; i < lights.Length; i++)
        {
            float swing = 3.6f * Mathf.Sin(t * 1.65f + i * .65f) + 1.5f * Mathf.Sin(t * 2.7f + i);
            lights[i].rectTransform.localRotation = Quaternion.Euler(0, 0, swing);
            float flame = Mathf.PerlinNoise(t * 4, 17.3f + i * 6) * .8f + Mathf.PerlinNoise(t * 11, i + .4f) * .2f;
            lights[i].color = Color.Lerp(new Color(.79f, .50f, .34f), Color.white, flame * 1.35f);
        }
        for (int i = 0; i < petals.Length; i++)
        {
            float age = Mathf.Repeat(t / (9 + i % 6) + i * .618f, 1);
            float spin = t * (2 + i % 4 * .35f) + i * 7;
            float x = Mathf.Repeat(i * 347 + age * 360 + 32 * Mathf.Sin(spin * .48f), 1340) - 670;
            float y = 316 - age * 535 + 13 * Mathf.Cos(spin * .74f);
            float alpha = Mathf.Clamp01(Mathf.Min(age, 1 - age) * 7);
            petals[i].color = new Color(1, .93f, 1, alpha * .9f);
            Pose(petals[i], x, y, spin * 42, .25f + .75f * Mathf.Abs(Mathf.Cos(spin)));
        }
        if (!arena.activeSelf) return;
        for (int i = 0; i < actors.Length; i++)
        {
            var actor = actors[i].rectTransform;
            var pos = actor.anchoredPosition;
            float scale = Mathf.Lerp(1, .55f, Mathf.InverseLerp(-65, 145, pos.y));
            shadows[i].anchoredPosition = new Vector2(pos.x, -191);
            shadows[i].localScale = actors[i].enabled ? Vector3.one * scale : Vector3.zero;
        }
    }
}
