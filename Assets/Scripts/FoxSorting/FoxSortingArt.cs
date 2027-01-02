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
        for (int i = 0; i < vines.Length; i++)
            vines[i] = Resources.Load<Texture2D>($"FoxSorting/Vine{i + 1}");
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

        Destroy(glow);
        Destroy(shadow);
    }

    Texture2D BuildShelf(int id)
    {
        const int width = 390, height = 384;
        const int halfFace = 148, depth = 23;
        const int backTop = -114, frontTop = -39, baseY = 133;
        const int frontRim = backTop + depth;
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
        int back = 35 * slope;
        var grain = new System.Random(680);

        // Project the cabinet footprint onto the floor before painting the wood.
        for (int x = -width / 2; x < width / 2; x++)
        {
            int skew = Mathf.RoundToInt(x * slope * .145f);
            for (int y = -depth - 5; y <= 24; y++)
            {
                float rear = Mathf.Clamp01(-y / (float)depth);
                float side = Mathf.Abs(x - rear * back) - halfFace;
                float edge = Mathf.Max(side, y, -depth - y);
                float contact = .36f * Mathf.Clamp01((9 - edge) / 12);
                float cast = .19f * Mathf.Clamp01((22 - y) / 16) *
                             Mathf.Clamp01((10 - side) / 11) * Mathf.Clamp01((y + depth) / 6f);
                float foot = .32f * Mathf.Clamp01((14 - Mathf.Abs(Mathf.Abs(x) - halfFace)) / 6f) *
                             Mathf.Clamp01((9 - Mathf.Abs(y - 1)) / 7f);
                float alpha = Mathf.Round((contact + cast + foot) * 24) / 24;
                int py = height / 2 - 1 - (baseY + skew + y);
                data[py * width + x + width / 2] = new Color(.26f, .075f, .10f, alpha);
            }
        }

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

        void Post(int x, int top, int bottom)
        {
            Box(x-10, top, x+10, bottom, outline);
            Box(x-8, top+1, x+8, bottom-2, darkWood);
            Box(x-7, top+1, x+5, bottom-3, wood);
            Box(x-6, top+1, x-2, bottom-4, honeyWood);
            Box(x-7, top+1, x-6, bottom-4, lightWood);
            for (int n = 0; n < 11; n++)
            {
                int gx = grain.Next(x-4,x+5);
                int gy = grain.Next(top+6,bottom-22);
                Box(gx,gy,gx+1,gy+grain.Next(3,14),n%3 == 0 ? darkWood : honeyWood);
            }
            foreach (int y in new[] { top+3, bottom-11 })
            {
                Box(x-11,y-2,x+11,y+8,outline);
                Box(x-10,y,x+10,y+6,honeyWood);
                Box(x-9,y,x+7,y+3,gold);
                Box(x-7,y,x-1,y+2,glint);
            }
        }

        // The inner wall sits behind every plank. The outer wall covers their ends.
        int inner = -slope * halfFace;
        Face(inner+back,inner,backTop,frontRim,baseY-depth,baseY,outline);
        Face(inner+back,inner,backTop+3,frontRim+3,baseY-depth-3,baseY-3,backWood);
        Box(back-halfFace,backTop,back+halfFace,baseY-depth,outline);
        Box(back-halfFace+2,backTop+2,back+halfFace-2,baseY-depth-2,backWood);
        for (int row = Rows-1; row >= 0; row--)
        {
            int y = Mathf.RoundToInt(frontTop + row * 52.5f);
            int rear = y-depth;
            int left = back-halfFace, right = back+halfFace;
            Box(left,rear-51,right,rear,recess);
            Box(left,rear-29,right,rear,Color.Lerp(recess,backWood,.52f));
            Box(left,rear-19,right,rear,backWood);
            for (int x = left+12; x < right; x += 38)
                Box(x,rear-48,x+1,rear,Color.Lerp(recess,outline,.4f));
            for (int d = 0; d < depth; d++)
            {
                int shift = Mathf.RoundToInt(back*(1-d/(float)depth));
                var shade = d < 3 ? darkWood : d < 9 ? wood : d < 19 ? honeyWood : lightWood;
                Box(shift-halfFace,rear+d,shift+halfFace,rear+d+1,shade);
            }
            for (int n = 0; n < 21; n++)
            {
                int x = grain.Next(-halfFace+25,halfFace-49);
                int gy = grain.Next(rear+6,y-2);
                Box(x,gy,x+grain.Next(4,22),gy+1,grain.Next(2)==0 ? wood : lightWood);
            }
            Box(-halfFace,y-1,halfFace,y+13,outline);
            Box(-halfFace,y,halfFace,y+10,darkWood);
            Box(-halfFace,y,halfFace,y+7,wood);
            Box(-halfFace,y,halfFace,y+2,glint);
            Box(-halfFace,y+3,halfFace,y+8,trim);
            Box(-halfFace,y+3,halfFace,y+4,trimLight);
            Box(-halfFace,y+8,halfFace,y+10,trimShadow);
            for (int col = 1; col < Columns; col++)
            {
                int x = Mathf.RoundToInt((col-2.5f)*57);
                Face(x+back,x,rear,rear+depth,rear+1,y+1,wood);
                Box(x-1,y+4,x+1,y+7,trimShadow);
            }
        }

        // One outer cheek and one shaded inner return join the rear rail to the front posts.
        foreach (int side in new[] { -1, 1 })
        {
            int front = side * halfFace;
            int rear = front + back;
            int top = frontRim;
            bool exterior = side == slope;
            if (exterior)
            {
                Face(rear,front,backTop,top,baseY-depth,baseY,outline);
                Face(rear,front,backTop+2,top+2,baseY-depth-3,baseY-3,darkWood);
                Face(rear,front,backTop+5,top+5,baseY-depth-8,baseY-8,wood);
                int x0 = rear-slope*7, x1 = front+slope*7;
                int inset = Mathf.RoundToInt(7f * depth / Mathf.Abs(back));
                Face(x0,x1,backTop+inset+13,top-inset+13,baseY-depth+inset-16,baseY-inset-16,outline);
                Face(x0,x1,backTop+inset+15,top-inset+15,baseY-depth+inset-18,baseY-inset-18,honeyWood);
                Face(x0,x1,backTop+inset+17,top-inset+17,baseY-depth+inset-20,baseY-inset-20,darkWood);
                for (int a=0; a<3; a++)
                {
                    int x = x0-slope*(1+a*7);
                    Box(x,top+14,x+1,baseY-depth-18,wood);
                }
            }
            Face(rear,front,backTop-1,top-1,backTop+12,top+12,outline);
            Face(rear,front,backTop,top,backTop+9,top+9,wood);
            for (int d = 0; d <= depth; d++)
            {
                int x = rear - Mathf.RoundToInt(back*d/(float)depth);
                int y = backTop+d;
                int left = exterior ? Mathf.Max(x-10,back-halfFace) : x-10;
                int right = exterior ? Mathf.Min(x+10,back+halfFace) : x+10;
                Box(left,y,right,y+1,outline);
                Box(left+2,y,right-2,y+1,honeyWood);
                Box(left+3,y,left+6,y+1,glint);
                Box(left+6,y,right-3,y+1,lightWood);
            }
            Post(front,top-5,baseY+2);
        }

        // The arched crest grows out of the same sloping top rail.
        int crest = 21*slope;
        Box(crest-69,-121,crest+69,-106,outline);
        Box(crest-67,-119,crest+67,-106,honeyWood);
        for (int x = -61; x <= 61; x++)
        {
            int px = crest+x;
            float u = x/61f;
            int top = -108-Mathf.RoundToInt(65*Mathf.Sqrt(1-u*u));
            int rear = px + slope*6;
            Box(rear,top-4,rear+1,-103,outline);
            Box(rear,top-2,rear+1,-104,darkWood);
        }
        for (int x = -61; x <= 61; x++)
        {
            int px = crest+x;
            float u = x/61f;
            int top = -108-Mathf.RoundToInt(65*Mathf.Sqrt(1-u*u));
            Box(px,top,px+1,-103,outline);
            Box(px,top+2,px+1,-104,honeyWood);
            Box(px,top+3,px+1,-105,lightWood);
            Box(px,top+5,px+1,-106,trimShadow);
            Box(px,top+7,px+1,-107,trim);
            Box(px,top+10,px+1,-108,trimLight);
            Box(px,top+12,px+1,-109,Paper);
        }
        Rail(back-halfFace,back+halfFace,backTop);
        for (int side = -1; side <= 1; side+=2)
        {
            int pin = crest+side*45;
            Box(pin-3,-112,pin+3,-106,outline);
            Box(pin-2,-111,pin+2,-107,gold);
            Box(pin-2,-111,pin,-109,glint);
        }
        tex.SetPixels32(data);
        tex.Apply(false,true);
        return tex;
    }
}
