using UnityEngine;

public partial class FoxSortingGame
{
    readonly Texture2D[] masks = new Texture2D[Types];
    readonly Texture2D[] cabinets = new Texture2D[6];
    readonly Color[] trims = { new Color32(114,179,93,255), new Color32(114,179,93,255),
        new Color32(219,72,81,255), new Color32(153,98,190,255), new Color32(153,98,190,255), new Color32(69,151,204,255) };
    Texture2D shop, glow, shadow;
    static Texture2D PixelTexture(int w, int h) => new(w,h,TextureFormat.RGBA32,false)
        { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };

    void PrepareWorld()
    {
        shop = Resources.Load<Texture2D>("FoxSorting/Shop");
        shop.filterMode = FilterMode.Point;
        glow = PixelTexture(64,64);
        shadow = PixelTexture(64,64);
        for (int y = 0; y < 64; y++)
        for (int x = 0; x < 64; x++)
        {
            float a = Mathf.Clamp01(1 - Vector2.Distance(new Vector2(x,y), Vector2.one * 31.5f) / 32);
            glow.SetPixel(x,y,new Color(1,.79f,.25f,a*a));
            shadow.SetPixel(x,y,new Color(.28f,.09f,.12f,a > 0 ? .25f : 0));
        }
        glow.Apply(false,true);
        shadow.Apply(false,true);
        for (int i = 0; i < Types; i++)
        {
            var tex = Foxes[i];
            var pixels = tex.GetPixels32();
            for (int p = 0; p < pixels.Length; p++) pixels[p] = new Color32(255,255,255,pixels[p].a);
            masks[i] = PixelTexture(tex.width,tex.height);
            masks[i].SetPixels32(pixels);
            masks[i].Apply(false,true);
        }
        for (int i = 0; i < cabinets.Length; i++) cabinets[i] = BuildShelf(i);
    }

    void OnDestroy()
    {
        foreach (var m in masks) Destroy(m);
        foreach (var m in cabinets) Destroy(m);
        foreach (var plaque in plaques) Destroy(plaque);
        Destroy(glow);
        Destroy(shadow);
    }

    Texture2D BuildShelf(int id)
    {
        const int width = 390, height = 320;
        const int halfFace = 151, bayWidth = 57, depth = 22;
        const int backTop = -112, frontTop = -39, frontBottom = 119, baseY = 133;
        var tex = PixelTexture(width, height);
        var data = new Color32[width * height];
        Color32 outline = new(70, 30, 34, 255), recess = new(84, 37, 45, 255),
            backWood = new(113, 52, 48, 255), darkWood = new(123, 54, 41, 255),
            wood = new(171, 83, 49, 255), honeyWood = new(205, 110, 56, 255),
            lightWood = new(237, 151, 78, 255), gold = new(248, 177, 82, 255),
            glint = new(255, 222, 147, 255);
        Color32 trim = trims[id], trimShadow = Color.Lerp(trim, outline, .53f),
            trimLight = Color.Lerp(trim, glint, .36f), trimRim = Color.Lerp(trim, Color.white, .57f);
        int slope = Slope(id);
        int back = 28 * slope;
        var grain = new System.Random(680);

        void Face(int x0, int x1, int top0, int top1, int bottom0, int bottom1, Color32 color)
        {
            int left = Mathf.Max(-width / 2, Mathf.Min(x0, x1));
            int right = Mathf.Min(width / 2, Mathf.Max(x0, x1));
            for (int x = left; x < right; x++)
            {
                float t = (x - x0) / (float)(x1 - x0);
                int skew = Mathf.RoundToInt(x * slope * .145f);
                int top = Mathf.Max(-height / 2, Mathf.RoundToInt(Mathf.Lerp(top0, top1, t)) + skew);
                int bottom = Mathf.Min(height / 2, Mathf.RoundToInt(Mathf.Lerp(bottom0, bottom1, t)) + skew);
                for (int y = top; y < bottom; y++)
                    data[(height / 2 - 1 - y) * width + x + width / 2] = color;
            }
        }

        void Box(int left, int top, int right, int bottom, Color32 color) =>
            Face(left, right, top, top, bottom, bottom, color);

        void Rail(int left, int right, int y)
        {
            Box(left, y, right, y + 13, outline);
            Box(left + 1, y + 1, right - 1, y + 11, trimShadow);
            Box(left + 2, y + 1, right - 2, y + 8, trim);
            Box(left + 2, y + 1, right - 2, y + 4, trimLight);
            Box(left + 4, y + 1, right - 4, y + 2, trimRim);
            for (int i = 0; i < 10; i++)
            {
                int start = grain.Next(left + 5, right - 23);
                int top = y + grain.Next(3, 8);
                Box(start, top, start + grain.Next(4, 17), top + 1, i % 3 == 0 ? trimLight : trim);
            }
        }

        void FrontPost(int x)
        {
            Box(x - 9, frontTop - 1, x + 9, baseY + 3, outline);
            Box(x - 7, frontTop, x + 7, baseY + 1, darkWood);
            Box(x - 6, frontTop + 1, x + 4, baseY - 2, honeyWood);
            Box(x - 6, frontTop + 1, x - 3, baseY - 4, lightWood);
            for (int i = 0; i < 13; i++)
            {
                int gx = grain.Next(x - 4, x + 3);
                int gy = grain.Next(frontTop + 7, baseY - 21);
                Box(gx, gy, gx + 1, gy + grain.Next(4, 14), i % 3 == 0 ? wood : lightWood);
            }
            Box(x - 8, frontTop - 1, x + 7, frontTop + 3, glint);
            Box(x - 9, frontTop + 3, x + 8, frontTop + 7, lightWood);
            Box(x - 4, frontTop + 11, x + 3, frontTop + 17, darkWood);
            Box(x - 3, frontTop + 11, x + 2, frontTop + 15, gold);
            Box(x - 2, frontTop + 11, x, frontTop + 13, glint);
            Box(x - 9, baseY - 9, x + 9, baseY + 2, darkWood);
            Box(x - 8, baseY - 8, x + 7, baseY - 5, gold);
            Box(x - 8, baseY - 5, x + 5, baseY, honeyWood);
            Box(x - 7, baseY - 8, x - 2, baseY - 6, glint);
        }

        Box(back - halfFace, backTop, back + halfFace, baseY - depth, outline);
        Box(back - halfFace + 3, backTop + 3, back + halfFace - 3, baseY - depth - 3, backWood);
        for (int row = 0; row < Rows; row++)
        {
            int y = Mathf.RoundToInt(frontTop + row * 52.5f);
            int top = y - depth - 51;
            int left = back - halfFace;
            int right = back + halfFace;
            Box(left, top, right, y - depth + 2, backWood);
            int shade = row == 0 ? top + 10 : top + depth + 18;
            Box(left, top, right, shade, recess);
            Box(left, shade, right, shade + 4, Color.Lerp(recess, backWood, .38f));
            for (int i = 0; i < 21; i++)
            {
                int x = grain.Next(left + 3, right - 32);
                int grainY = grain.Next(shade + 4, y - depth);
                Box(x, grainY, x + grain.Next(3, 30), grainY + 1,
                    Color.Lerp(backWood, i % 3 == 0 ? honeyWood : recess, .25f));
            }
        }

        for (int row = Rows - 1; row >= 0; row--)
        {
            int y = Mathf.RoundToInt(frontTop + row * 52.5f);
            int top = y - depth - 51;
            Color32 floorShade = Color.Lerp(wood, darkWood, .42f);
            for (int d = 0; d < depth; d++)
            {
                int offset = Mathf.RoundToInt(back * (1 - d / (float)depth));
                Box(offset - halfFace, y - depth + d, offset + halfFace, y - depth + d + 1,
                    d < 6 ? darkWood : d < 9 ? floorShade : wood);
            }
            for (int i = 0; i < 17; i++)
            {
                int x = grain.Next(-halfFace + 18, halfFace - 46);
                int grainY = grain.Next(y - depth + 10, y);
                Box(x, grainY, x + grain.Next(4, 28), grainY + 1, Color.Lerp(wood, honeyWood, .43f));
            }

            for (int divider = 1; divider < Columns; divider++)
            {
                int frontX = Mathf.RoundToInt((divider - Columns * .5f) * bayWidth);
                int rearX = frontX + back;
                Face(rearX, frontX, top + 2, top + depth + 2, y - depth, y, recess);
                Face(rearX, frontX, top + 5, top + depth + 5, y - depth - 1, y - 1, darkWood);
                Face(rearX, frontX, y - depth - 3, y - 3, y - depth, y, honeyWood);
                Box(frontX - 1, top + depth + 4, frontX + 2, y, wood);
                Box(frontX, top + depth + 6, frontX + 1, y - 1, lightWood);
            }
        }

        Rail(back - halfFace, back + halfFace, backTop);
        for (int row = 0; row < Rows; row++)
            Rail(-halfFace, halfFace, Mathf.RoundToInt(frontTop + row * 52.5f));

        foreach (int side in new[] { -1, 1 })
        {
            int frontX = side * halfFace;
            int rearX = frontX + back;
            Face(rearX, frontX, backTop - 1, frontTop - 1, baseY - depth + 2, baseY + 2, outline);
            Face(rearX, frontX, backTop + 3, frontTop + 3, frontBottom - depth + 13, frontBottom + 13, darkWood);
            Face(rearX, frontX, backTop + 8, frontTop + 8, frontBottom - depth + 6, frontBottom + 6, wood);
            Face(rearX, frontX, backTop + 17, frontTop + 17, frontBottom - depth + 2, frontBottom + 2, darkWood);
            Face(rearX, frontX, backTop + 23, frontTop + 23, frontBottom - depth - 3, frontBottom - 3, wood);
            for (int segment = 1; segment < 4; segment++)
            {
                int x = rearX - slope * segment * 7;
                Box(x, backTop + 16 + segment * 18, x + 1, frontBottom - depth - 5 + segment * 5, darkWood);
                Box(x + 1, backTop + 16 + segment * 18, x + 2, frontBottom - depth - 5 + segment * 5, honeyWood);
            }
            Face(rearX, frontX, backTop + 1, frontTop + 1, backTop + 5, frontTop + 5, lightWood);
            Face(rearX, frontX, backTop + 1, frontTop + 1, backTop + 2, frontTop + 2, glint);
        }

        foreach (int side in new[] { -1, 1 })
        {
            int x = side * halfFace + back;
            Box(x - 7, backTop - 6, x + 8, backTop + 17, outline);
            Box(x - 5, backTop - 7, x + 6, backTop + 15, honeyWood);
            Box(x - 7, backTop - 9, x + 8, backTop, darkWood);
            Box(x - 5, backTop - 11, x + 6, backTop - 5, gold);
            Box(x - 3, backTop - 12, x + 4, backTop - 9, glint);
            Box(x - 5, backTop + 5, x + 6, backTop + 8, gold);
            Box(x - 5, backTop + 5, x, backTop + 6, glint);
            FrontPost(side * halfFace);
        }

        tex.SetPixels32(data);
        tex.Apply(false, true);
        return tex;
    }
}
