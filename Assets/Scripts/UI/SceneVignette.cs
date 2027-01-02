using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public sealed class SceneVignette : RawImage
{
    static Texture2D mask;
    [SerializeField] Color tint;

    static Texture2D Mask
    {
        get
        {
            if (mask != null) return mask;
            const int size = 128;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var offset = new Vector2(x, y) * (2f / (size - 1)) - Vector2.one;
                float fade = Mathf.SmoothStep(0f, 1f, (offset.magnitude - .49f) / .86f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(fade * 255f));
            }

            mask = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Scene vignette",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            mask.SetPixels32(pixels);
            mask.Apply(false, true);
            return mask;
        }
    }

    public static void Bind(VisualElement overlay, Color tint)
    {
        overlay.style.backgroundImage = Background.FromTexture2D(Mask);
        overlay.style.unityBackgroundImageTintColor = tint;

        void Refresh() => overlay.style.display = FoxGraphics.Effects ? DisplayStyle.Flex : DisplayStyle.None;
        overlay.RegisterCallback<AttachToPanelEvent>(evt =>
        {
            FoxGraphics.EffectsChanged += Refresh;
            Refresh();
        });
        overlay.RegisterCallback<DetachFromPanelEvent>(evt => FoxGraphics.EffectsChanged -= Refresh);
        if (overlay.panel != null)
        {
            FoxGraphics.EffectsChanged += Refresh;
            Refresh();
        }
    }

    public static void Draw(Color tint)
    {
        if (!FoxGraphics.Effects) return;
        var transform = GUI.matrix;
        GUI.matrix = Matrix4x4.identity;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Mask,
            ScaleMode.StretchToFill, true, 0f, tint, 0f, 0f);
        GUI.matrix = transform;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (Application.isPlaying) texture = Mask;
        FoxGraphics.EffectsChanged += Refresh;
        Refresh();
    }

    protected override void OnDisable()
    {
        FoxGraphics.EffectsChanged -= Refresh;
        base.OnDisable();
    }

    void Refresh() => color = FoxGraphics.Effects ? tint : Color.clear;
}
