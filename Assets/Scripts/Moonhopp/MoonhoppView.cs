using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Kind = MoonhoppGame.Kind;

public sealed class MoonhoppView : MonoBehaviour
{
    [SerializeField] Texture2D sky, sheet;
    [SerializeField] Shader orbitShader;
    [SerializeField] Texture2D surface, jetBody, exhaust, capBody, rotor;
    [SerializeField] Texture2D[] cloudTextures;
    readonly RawImage[] clouds = new RawImage[5];

    static readonly (Rect bounds, float travel, float phase)[] CloudMotion =
    {
        (new Rect(35, 88, 262, 55), 410, -.7f),
        (new Rect(77, 212, 125, 32), 390, 2.1f),
        (new Rect(-18, 441, 159, 46), 412, 4.5f),
        (new Rect(1451, 184, 245, 56), -420, .3f),
        (new Rect(1526, 401, 168, 50), -438, 3.2f)
    };
    Material orbit;
    float previousClock, previousHeight;
    readonly List<Shard> shards = new();
    readonly List<(RectTransform part, Kind kind)> motors = new();

    class Shard
    {
        public RawImage image;
        public Vector2 velocity;
        public float spin, age;
    }
    [SerializeField] Font font;

    static readonly Color Ink = new Color32(27, 16, 69, 245);
    static readonly Color Lilac = new Color32(182, 149, 246, 255);
    static readonly Color Cream = new Color32(255, 235, 198, 255);
    static readonly Rect[] Regions =
    {
        new(28, 24, 93, 103), new(139, 37, 107, 73), new(271, 33, 85, 88),
        new(16, 163, 108, 53), new(136, 163, 109, 58), new(248, 150, 128, 77),
        new(17, 281, 104, 63), new(140, 265, 103, 81), new(271, 268, 83, 75)
    };

    RectTransform field, objects, pony, pack, cap, dialog;
    MoonhoppTrail trail;
    Text points, best, heading, summary, proceed;
    int shownScore;

    static string Local(string key, params object[] args) =>
        LocalizationHelper.GetLocalizedString("Main", key, args);

    static RectTransform Box(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    static RectTransform Panel(Transform parent, Color color, float x, float y, float w, float h)
    {
        var rect = Box(parent, "Panel", x, y, w, h);
        rect.gameObject.AddComponent<Image>().color = color;
        return rect;
    }

    Text Label(Transform parent, string value, float y, int size, float width = 400)
    {
        var label = Box(parent, "Label", 0, y, width, size * 1.6f).gameObject.AddComponent<Text>();
        label.font = font;
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Cream;
        label.text = value;
        label.raycastTarget = false;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 16;
        label.resizeTextMaxSize = size;
        return label;
    }

    Text Action(Transform parent, float x, float y, string title, UnityAction handler)
    {
        var rect = Panel(parent, Cream, x, y, 192, 62);
        var button = UI.FeedbackButton.AddTo(rect.GetComponent<Image>(), Lilac);
        button.onClick.AddListener(handler);
        var label = Label(rect, title, 0, 37, 184);
        label.color = Ink;
        return label;
    }

    public void Build(UnityAction resume, UnityAction quit)
    {
        var root = Box(transform, "Moonhopp", 0, 0, 1600, 900);
        var canvas = root.gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        var scaler = root.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root.gameObject.AddComponent<GraphicRaycaster>();
        var background = Box(root, "Orbit", 0, 0, 0, 0);
        background.anchorMin = Vector2.zero;
        background.anchorMax = Vector2.one;
        var space = background.gameObject.AddComponent<RawImage>();
        orbit = new Material(orbitShader);
        orbit.SetTexture("_Surface", surface);
        space.material = orbit;
        space.texture = sky;
        space.raycastTarget = false;
        background.gameObject.AddComponent<RectMask2D>();
        for (int i = 0; i < clouds.Length; i++)
            clouds[i] = Layer(background, cloudTextures[i], Vector2.zero, Vector2.zero);
        MoveClouds(0);
        SceneVignette.Add(background, new Color(.04f, .02f, .14f, .48f));
        field = Panel(root, new Color(.08f, .04f, .22f, .42f), 0, 0, 660, 900);
        field.gameObject.AddComponent<RectMask2D>();
        Panel(root, Lilac, -332, 0, 4, 900);
        Panel(root, Lilac, 332, 0, 4, 900);
        objects = Box(field, "Platforms", 0, 0, 660, 900);
        trail = Box(field, "Rainbow", 0, 0, 660, 900).gameObject.AddComponent<MoonhoppTrail>();
        trail.raycastTarget = false;
        pony = Sprite(field, Kind.Pony, 78, 84);
        pack = Sprite(field, Kind.Jet, 41, 47);
        cap = Sprite(field, Kind.Cap, 52, 45);

        var left = Box(root, "Score", -565, 0, 440, 900);
        var title = Label(left, Local("Minigames.Moonhopp"), 244, 98, 436);
        var shadow = title.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(.42f, .22f, .73f, 1);
        shadow.effectDistance = new Vector2(0, -6);
        Panel(left, Lilac, 0, 170, 290, 3);
        points = Counter(left, "Moonhopp.Score", 49);
        best = Counter(left, "Moonhopp.Record", -111);

        var right = Box(root, "Controls", 565, 0, 440, 900);
        Label(right, Local("Moonhopp.Move"), 145, 39);
        Key(right, -57, 57, "Moonhopp.A");
        Key(right, 57, 57, "Moonhopp.D");
        Key(right, -57, -43);
        Key(right, 57, -43);
        Panel(right, Lilac, 0, -123, 250, 3);
        Label(right, Local("Moonhopp.Pause"), -176, 36);

        dialog = Panel(root, Lilac, 0, 0, 570, 392);
        Panel(dialog, Ink, 0, 0, 560, 382);
        heading = Label(dialog, "", 114, 65, 530);
        summary = Label(dialog, "", 4, 34, 520);
        summary.rectTransform.sizeDelta = new Vector2(520, 132);
        proceed = Action(dialog, -111, -123, "", resume);
        Action(dialog, 111, -123, Local("MoonlightCave.Quit"), quit);
        HideDialog();
    }

    Text Counter(Transform parent, string key, float y)
    {
        var frame = Panel(parent, Lilac, 0, y, 318, 124);
        Panel(frame, Ink, 0, 0, 310, 116);
        Label(frame, Local(key), 30, 30, 300).color = Lilac;
        return Label(frame, "", -17, 64, 300);
    }

    void Key(Transform parent, float x, float y, string key = null)
    {
        Panel(parent, Lilac, x, y - 6, 90, 78);
        var face = Panel(parent, Cream, x, y, 90, 78);
        if (key != null)
        {
            Label(face, Local(key), 0, 53, 86).color = Ink;
            return;
        }
        float side = Mathf.Sign(x);
        Panel(face, Ink, -5 * side, 0, 40, 10);
        for (int i = 0; i < 5; i++)
            Panel(face, Ink, side * (2.5f + 5 * i), 0, 5, 45 - i * 10);
    }

    RectTransform Sprite(Transform parent, Kind kind, float width, float height)
    {
        var rect = Box(parent, kind.ToString(), 0, 0, width, height);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 0);
        if (kind == Kind.Jet || kind == Kind.Cap)
        {
            bool jet = kind == Kind.Jet;
            var size = new Vector2(width, height);
            RawImage motor;
            if (jet)
            {
                motor = Layer(rect, exhaust, Vector2.zero, size * new Vector2(.76f, .34f));
                motor.rectTransform.pivot = new Vector2(.5f, 1);
                motor.rectTransform.anchoredPosition = new Vector2(0, -.12f * height);
                Layer(rect, jetBody, new Vector2(0, .17f * height), size * new Vector2(.88f, .63f));
            }
            else
            {
                Layer(rect, capBody, new Vector2(0, -.07f * height), size * new Vector2(.86f, .82f));
                motor = Layer(rect, rotor, new Vector2(0, .25f * height), size * new Vector2(.95f, .31f));
            }
            motors.Add((motor.rectTransform, kind));
            return rect;
        }

        var image = rect.gameObject.AddComponent<RawImage>();
        image.texture = sheet;
        var r = Regions[(int)kind];
        image.uvRect = new Rect(r.x / 380, 1 - r.yMax / 380, r.width / 380, r.height / 380);
        image.raycastTarget = false;
        return rect;
    }

    static RawImage Layer(Transform parent, Texture2D texture, Vector2 center, Vector2 size)
    {
        var image = Box(parent, texture.name, center.x, center.y, size.x, size.y).gameObject.AddComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        return image;
    }

    void MoveClouds(float clock)
    {
        for (int i = 0; i < clouds.Length; i++)
        {
            var (bounds, travel, phase) = CloudMotion[i];
            float shift = Mathf.Round(travel * (.4f + .6f * Mathf.Sin(phase + clock * .23f)));
            float left = bounds.xMin + shift;
            float right = bounds.xMax + shift;
            var cloud = clouds[i];
            cloud.rectTransform.anchorMin = new Vector2(left / 1672, 1 - bounds.yMax / 941);
            cloud.rectTransform.anchorMax = new Vector2(right / 1672, 1 - bounds.yMin / 941);
            cloud.rectTransform.offsetMin = cloud.rectTransform.offsetMax = Vector2.zero;
            float edge = Mathf.Min(bounds.center.x + shift, 1672 - bounds.center.x - shift);
            cloud.color = new Color(1, 1, 1, .7f * (1 - Mathf.SmoothStep(0, 1, (edge - 285) / 198)));
        }
    }

    static RawImage Slice(RawImage source, Rect region)
    {
        var parent = source.rectTransform;
        Vector2 size = parent.sizeDelta * region.size;
        Vector2 center = (region.center - parent.pivot) * parent.sizeDelta;
        var part = Box(parent, "Shard", center.x, center.y, size.x, size.y);
        part.anchorMin = part.anchorMax = parent.pivot;
        var image = part.gameObject.AddComponent<RawImage>();
        image.raycastTarget = false;
        image.texture = source.texture;
        var uv = source.uvRect;
        image.uvRect = new Rect(uv.min + region.min * uv.size, uv.size * region.size);
        return image;
    }

    public void Shatter(RectTransform platform)
    {
        var source = platform.GetComponent<RawImage>();
        for (int row = 0; row < 2; row++)
        for (int col = 0; col < 5; col++)
        {
            float offset = col - 2;
            var piece = Slice(source, new Rect(col * .2f, row * .5f, .2f, .5f));
            piece.transform.SetParent(objects, true);
            shards.Add(new Shard
            {
                image = piece,
                velocity = new Vector2(offset * 59 + (row == 0 ? -23 : 23), 55 + row * 96 - offset * offset * 16),
                spin = (col % 2 == 0 ? 1 : -1) * (180 + row * 120 + col * 27)
            });
        }
    }

    public void Animate(float clock, float height)
    {
        float dt = clock - previousClock;
        float scroll = height - previousHeight;
        previousClock = clock;
        previousHeight = height;
        orbit.SetFloat("_Clock", clock);
        orbit.SetFloat("_Drop", Mathf.Min(370, height * .11f));
        MoveClouds(clock);
        for (int i = motors.Count - 1; i >= 0; i--)
        {
            var (part, kind) = motors[i];
            if (!part)
            {
                motors.RemoveAt(i);
                continue;
            }
            if (kind == Kind.Jet)
                part.localScale = new Vector3(1, 1.08f + .3f * Mathf.Sin(clock * 33) + .17f * Mathf.Sin(clock * 51), 1);
            else
                part.localScale = new Vector3(Mathf.Cos(clock * 20), 1, 1);
        }
        for (int i = shards.Count - 1; i >= 0; i--)
        {
            var shard = shards[i];
            shard.age += dt;
            if (shard.age >= .8f)
            {
                Destroy(shard.image.gameObject);
                shards.RemoveAt(i);
                continue;
            }
            shard.velocity.y -= 1050 * dt;
            var rect = shard.image.rectTransform;
            rect.anchoredPosition += shard.velocity * dt - Vector2.up * scroll;
            rect.Rotate(0, 0, shard.spin * dt);
            shard.image.color = new Color(1, 1, 1, Mathf.Clamp01((.8f - shard.age) * 3));
        }
    }

    void OnDestroy() => Destroy(orbit);

    public RectTransform Spawn(Kind kind)
    {
        if (kind == Kind.Satellite) return Sprite(objects, kind, 75, 53);
        if (kind == Kind.Cap || kind == Kind.Jet) return Sprite(objects, kind, 49, 49);
        var rect = Sprite(objects, kind, 142, kind == Kind.Lava ? 82 : 54);
        rect.pivot = new Vector2(.5f, kind == Kind.Ice ? .78f : .95f);
        return rect;
    }

    public void ResetRound(int record)
    {
        foreach (var shard in shards) Destroy(shard.image.gameObject);
        shards.Clear();
        previousClock = previousHeight = 0;
        shownScore = -1;
        best.text = record.ToString("D4");
        trail.Clear();
    }

    public void Draw(float x, float y, int direction, bool flying, bool jet, int score, float scroll)
    {
        pony.anchoredPosition = new Vector2(x, y + 42);
        pony.localScale = new Vector3(direction, 1, 1);
        trail.Follow(new Vector2(x - 25 * direction, y + 29 - 450), scroll);
        pack.gameObject.SetActive(jet);
        cap.gameObject.SetActive(flying && !jet);
        pack.anchoredPosition = new Vector2(x - direction * 24, y + 37);
        cap.anchoredPosition = new Vector2(x + direction * 9, y + 78);
        if (shownScore == score) return;
        shownScore = score;
        points.text = score.ToString("D4");
    }

    public void HideDialog() => dialog.gameObject.SetActive(false);

    public void Dialog(bool dead, int score, int record, int coins)
    {
        dialog.gameObject.SetActive(true);
        best.text = record.ToString("D4");
        heading.text = Local(dead ? "Moonhopp.Over" : "MoonlightCave.Paused");
        summary.text = Local("MoonlightCave.Points", score) + "\n" + Local("MoonlightCave.Record", record);
        if (dead) summary.text += "\n" + Local("Minigames.CoinsEarned", coins);
        proceed.text = Local(dead ? "MoonlightCave.Retry" : "MoonlightCave.Resume");
    }
}
