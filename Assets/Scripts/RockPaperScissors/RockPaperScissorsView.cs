using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class RockPaperScissorsGame
{
    static readonly Color32 Ink = new(43, 16, 55, 255);
    static readonly Color32 Gold = new(255, 215, 83, 255);
    static readonly Color32 Coral = new(255, 83, 91, 255);
    static readonly Color32 Mint = new(73, 244, 202, 255);
    static readonly Color32 Cream = new(255, 248, 215, 255);

    GameObject selection, arena, versus, parcel, sparks, result;
    RectTransform stage, vs;
    Image portrait;
    Text caption, headline, payout;
    readonly Image[] cards = new Image[3], actors = new Image[2], closeups = new Image[2], bits = new Image[32];
    readonly RectTransform[] hp = new RectTransform[2];
    readonly Text[] labels = new Text[2];

    static RectTransform Box(Transform parent, string title, float x = 0, float y = 0, float w = 1280, float h = 720)
    {
        var rect = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    static Image Tile(Transform parent, string title, float x, float y, float w, float h, Color color, Sprite art = null)
    {
        var image = Box(parent, title, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        image.sprite = art;
        image.preserveAspect = art != null;
        image.raycastTarget = false;
        return image;
    }

    Text Label(Transform parent, string value, float x, float y, int size, Color color)
    {
        var text = Box(parent, "Label", x, y, 1000, size * 1.5f).gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.text = value;
        text.color = color;
        text.raycastTarget = false;
        var outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = Ink;
        outline.effectDistance = Vector2.one * Mathf.Max(2, size * .055f);
        return text;
    }

    static void Click(Image image, UnityEngine.Events.UnityAction action)
    {
        var button = UI.FeedbackButton.AddTo(image, Gold);
        button.onClick.AddListener(action);
    }

    void ActionButton(Transform parent, string key, float x, float y, int width, UnityEngine.Events.UnityAction action)
    {
        var frame = Tile(parent, key, x, y, width, 62, Ink);
        var face = Tile(frame.transform, "Face", 0, 2, width - 8, 50, new Color32(123, 48, 101, 255));
        Tile(face.transform, "Trim", 0, 23, width - 8, 4, Coral);
        Label(face.transform, Local(key), 0, 0, 37, Cream);
        Click(face, action);
    }

    void BuildUI()
    {
        var root = Box(transform, "Dojo");
        root.gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = root.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        root.gameObject.AddComponent<GraphicRaycaster>();
        var sky = Tile(root, "Sunset", 0, 0, 1280, 720, Color.white, dojo);
        sky.preserveAspect = false;
        var fit = sky.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = 16f / 9;
        BuildScenery(sky.rectTransform);
        SceneVignette.Add(sky.rectTransform, new Color(.14f, .04f, .16f, .43f));
        var menu = Box(root, "Selection");
        selection = menu.gameObject;
        Label(menu, Local("ChooseFighter"), 0, 278, 86, Gold);
        portrait = Tile(menu, "Preview", 0, 76, 370, 310, Color.white, fighters[0]);
        caption = Label(menu, "", 0, -117, 55, Cream);
        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            var card = cards[i] = Tile(menu, "Choice", (i - 1) * 195, -237, 158, 158, Ink);
            Tile(card.transform, "Bezel", 0, 0, 146, 146, Ink);
            Tile(card.transform, "Panel", 0, 0, 136, 136, new Color32(89, 49, 108, 255));
            Tile(card.transform, "Fighter", 0, 0, 126, 126, Color.white, fighters[i]);
            Click(card, () => Choose(index));
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ => Preview(index));
            var trigger = card.gameObject.AddComponent<EventTrigger>();
            trigger.triggers.Add(enter);
            var select = new EventTrigger.Entry { eventID = EventTriggerType.Select };
            select.callback.AddListener(_ => Preview(index));
            trigger.triggers.Add(select);
        }
        var fight = Box(root, "Fight");
        arena = fight.gameObject;
        var floor = Box(fight, "Arena floor", 0, -40);
        stage = Box(floor, "Fighters");
        BuildShadows();
        var intro = Box(root, "Face off");
        versus = intro.gameObject;
        Tile(intro, "Orange", 0, 0, 6000, 4000, new Color32(255, 133, 52, 255));
        Tile(intro, "Blue", -1500, 0, 3000, 4000, new Color32(61, 69, 173, 255));
        for (int i = 0; i < 2; i++)
        {
            int side = i == 0 ? 1 : -1;
            var frame = Tile(fight, "Health", -side * 335, 276, 462, 40, Ink);
            Tile(frame.transform, "Damage", 0, 0, 446, 24, Coral);
            var fill = Tile(frame.transform, "HP", 0, 0, 446, 24, Mint).rectTransform;
            fill.pivot = new Vector2(i, .5f);
            fill.anchoredPosition = new Vector2(-side * 223, 0);
            hp[i] = fill;
            Label(fight, Local(i == 0 ? "Player" : "CPU"), -side * 500, 321, 39, Gold);
            labels[i] = Label(fight, "", -side * 215, 321, 39, Cream);
            actors[i] = Tile(stage, "Fighter", 0, 0, 312, 260, Color.white, fighters[0]);
            closeups[i] = Tile(intro, "Portrait", 0, 0, 592, 610, Color.white, fighters[0]);
        }
        Label(fight, Local("VS"), 0, 282, 64, Gold);
        vs = Box(intro, "VS");
        vs.localRotation = Quaternion.Euler(0, 0, 10);
        Label(vs, Local("VS"), -13, -23, 254, Coral);
        Label(vs, Local("VS"), 0, 0, 254, Gold);

        var gift = Box(floor, "Wrapped rock", 0, 0, 190, 166);
        parcel = gift.gameObject;
        Tile(gift, "Border", 0, 0, 190, 166, Ink);
        Tile(gift, "Wrapping", 0, 0, 176, 152, Cream);
        for (int i = -2; i <= 2; i++) Tile(gift, "Rule", 0, i * 27, 176, 4, Mint);
        Tile(gift, "Ribbon", 0, 0, 25, 152, Coral);
        Tile(gift, "Ribbon", 0, 15, 176, 24, Coral);
        for (int i = -1; i <= 1; i += 2)
        {
            Pose(Tile(gift, "Bow edge", 0, 0, 74, 37, Ink), i * 28, 93, i * 28);
            Pose(Tile(gift, "Bow", 0, 0, 64, 27, Coral), i * 28, 93, i * 28);
        }
        Tile(gift, "Knot", 0, 84, 28, 25, Gold);
        sparks = Box(floor, "Impact").gameObject;
        sparks.SetActive(false);
        for (int i = 0; i < bits.Length; i++)
            bits[i] = Tile(sparks.transform, "Spark", 0, 0, 14, 14, Cream);

        var end = Box(root, "Result");
        result = end.gameObject;
        headline = Label(end, "", 0, 177, 108, Gold);
        payout = Label(end, "", 0, 94, 52, Mint);
        ActionButton(end, "Rematch", 0, -276, 248, Select);
        ActionButton(root, "Exit", -535, -295, 148, Exit);
        versus.SetActive(false);
    }

    void Burst(float x, float t, bool confetti)
    {
        for (int i = 0; i < bits.Length; i++)
        {
            float angle = i * 2.4f;
            float radius = Mathf.Sqrt(t) * (150 + i % 5 * 40);
            float fall = confetti ? t * t * 490 - t * 240 : 0;
            var bit = bits[i];
            bit.color = confetti ? (i % 3 == 0 ? Mint : Cream) : (i % 2 == 0 ? Gold : Cream);
            float scale = confetti ? 1 - t * t : Mathf.Max(0, 1 - t * 2);
            Pose(bit, x + Mathf.Cos(angle) * radius, -60 + Mathf.Sin(angle) * radius - fall,
                angle * Mathf.Rad2Deg + (confetti ? t * 540 : 0), scale * (confetti ? 2 : 5), scale);
        }
    }
}
