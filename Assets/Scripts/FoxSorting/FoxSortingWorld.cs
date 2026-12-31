using UnityEngine;

public partial class FoxSortingGame
{
    Texture2D categoryIcons;
    readonly Texture2D[] plaques = new Texture2D[4];

    Texture2D CreatePlaque(Color trim)
    {
        var plaque = PixelTexture(96, 64);
        var pixels = new Color32[96 * 64];
        for (int x = 0; x < 96; x++)
        {
            float dx = (x - 47.5f) / 48;
            int height = 16 + Mathf.RoundToInt(47 * Mathf.Sqrt(1 - dx * dx));
            for (int y = 0; y < height; y++)
            {
                int edge = Mathf.Min(Mathf.Min(x, 95 - x), Mathf.Min(y, height - 1 - y));
                pixels[y * 96 + x] = edge < 2 ? Ink : edge == 2 ? Color.Lerp(trim, Paper, .48f) :
                    edge < 6 ? trim : edge == 6 ? Biscuit : Paper;
            }
        }
        plaque.SetPixels32(pixels);
        plaque.Apply(false, true);
        return plaque;
    }
    static Rect Around(Vector2 pos, float w, float h) => new(pos.x - w/2, pos.y - h/2, w, h);
    static readonly Vector2[] Lights = { new(635,227), new(1984,228), new(2784,227) };
    static readonly Vector2[] Vines = { new(714,465), new(1427,474), new(1850,481), new(2305,477), new(2813,454) };
    Vector2 touched;
    float touchedAt = -10;
    void TouchWorld(Vector2 point) { touched = point; touchedAt = Time.unscaledTime; }

    void DrawWorld()
    {
        float time = Time.unscaledTime;
        var matrix = GUI.matrix;
        Vector2 cursor = World(pointer);
        GUI.matrix = matrix * Matrix4x4.TRS(View(Vector2.zero), Quaternion.identity, Vector3.one * round.zoom);
        Paint(new Rect(-3000,-3000,9600,7900), new Color32(60,30,44,255));
        GUI.DrawTexture(new Rect(Vector2.zero,WorldSize), shop);
        foreach (var light in Lights)
        {
            float pulse = Mathf.Sin(9*time+light.x) * .065f + Mathf.Sin(17*time) * .04f;
            float amount = Vector2.Distance(cursor,light) < 85 ? .95f : .52f;
            GUI.color = new Color(1,1,1,amount+pulse);
            GUI.DrawTexture(Around(light,290,295),glow);
        }
        GUI.color = Color.white;
        foreach (var vine in Vines)
        {
            float sway = Vector2.Distance(cursor,vine) < 92 ? 9 : 3;
            for (int i = 0; i < 10; i++)
            {
                var rect = new Rect(vine.x-36,vine.y-40+i*10,72,10);
                var uv = new Rect(rect.x/3360,1-rect.yMax/1890,rect.width/3360,rect.height/1890);
                rect.x += Mathf.Round(Mathf.Sin(time*2.7f+vine.x+i*.13f) * sway * i/10);
                GUI.DrawTextureWithTexCoords(rect,shop,uv);
            }
        }
        for (int i = 0; i < 55; i++)
        {
            float x = 120 + (i*787)%3080 + Mathf.Sin(time+i)*23;
            float y = 266 + Mathf.Repeat(i*467-time*22,1350);
            Paint(new Rect(x,y,5,5),new Color(1,.96f,.71f,.4f+.35f*Mathf.Sin(2*time+i)));
        }
        for (int i = 0; i < cabinets.Length; i++) DrawShelf(i,time);
        var hovered = held == null && !ModalOpen && !HoverHud(pointer) ? Pick(cursor) : null;
        foreach (var t in round.toys)
        {
            if (t == held || t.place >= FirstSlot) continue;
            bool floor = t.place == Floor;
            Vector2 p = floor ? FloorPoint(t) : Cell(t.place);
            var view = View(p);
            if (view.x < -220 || view.x > 2140 || view.y < -200 || view.y > 1280) continue;
            bool wrong = !floor && !Fits(t.type, t.place / Columns);
            bool mixed = !floor && (mixedRows & (1 << (t.place / Columns))) != 0;
            bool highlight = floor && t.type == found && time < foundUntil;
            if (floor) GUI.DrawTexture(Around(t.pos+new Vector2(0,39),96,25),shadow);
            var border = mixed ? Color.yellow : wrong ? new Color(1,.065f,.08f) :
                highlight ? Color.yellow : hovered == t ? Color.white : Color.clear;
            DrawToy(t.type,p,hovered == t ? 108 : 96,t.angle,border);
            if (wrong) InkText(Around(p+new Vector2(35,-33),30,30),"×",32,TextAnchor.MiddleCenter,Color.red);
            if (highlight) Spark(p+new Vector2(0,-62),10);
            if (!floor && !mixed && !wrong && flash == t.place && time < flashUntil)
                Burst(p,1-(flashUntil-time)/.55f);
        }
        if (time - touchedAt < .6f) Burst(touched,(time-touchedAt)/.6f);
        if (held != null && !HoverHud(pointer))
        {
            int target = CellAt(cursor);
            if (target >= 0 && (places[target] == null || places[target] == held))
            {
                var p = Cell(target);
                GUI.color = new Color(.8f,1,1,.62f);
                DrawToy(held.type,p,95,0,Color.clear);
                GUI.color = Color.white;
                Paint(new Rect(p.x-43,p.y+42,86,5),Color.cyan);
            }
        }
        GUI.matrix = matrix;
        if (marked >= 0 && time < markedUntil)
        {
            Vector2 destination = View(Cell(marked * Columns+2));
            Vector2 limit = new(Mathf.Clamp(destination.x,70,1850),Mathf.Clamp(destination.y,163,884));
            if ((destination-limit).sqrMagnitude > 1)
            {
                Vector2 dir = destination-limit;
                GUI.matrix = matrix * Matrix4x4.TRS(limit, Quaternion.Euler(0,0,Mathf.Atan2(dir.y,dir.x)*Mathf.Rad2Deg), Vector3.one) * Matrix4x4.Translate(-limit);
                DrawPixels(ArrowPixels,Around(limit,75,68),Honey);
                GUI.matrix = matrix;
            }
        }
        if (hovered != null)
        {
            var tooltip = Around(new Vector2(Mathf.Clamp(pointer.x,150,1770),pointer.y < 195 ? pointer.y+95 : pointer.y-91),270,48);
            CutRect(tooltip,7,Ink);
            InkText(tooltip,TypeLabel(hovered.type),28,TextAnchor.MiddleCenter,Paper);
        }
    }

    static readonly string[] ArrowPixels = { "    #   ","    ##  ","####### ","########","####### ","    ##  ","    #   " };

    void DrawShelf(int i, float time)
    {
        var c = Cabinet(i);
        GUI.DrawTexture(Around(c+new Vector2(0,235),730,115),shadow);
        GUI.DrawTexture(Around(c,780,640),cabinets[i]);
        int category = Category(i);
        var center = c + new Vector2(56 * Slope(i), -265);
        var sign = Around(center, 192, 128);
        GUI.DrawTexture(sign, plaques[category]);
        var uv = new Rect(category % 2 * .5f, category < 2 ? .5f : 0, .5f, .5f);
        GUI.DrawTextureWithTexCoords(Around(center, 110, 110), categoryIcons, uv);
        if (Complete(i))
        {
            DrawPixels(StarPixels, Around(center + new Vector2(75, -31), 64, 64), Ink);
            DrawPixels(StarPixels, Around(center + new Vector2(75, -31), 55, 55), Honey);
        }
        if (!ModalOpen && sign.Contains(World(pointer)))
        {
            var label = Around(center - new Vector2(0, 94), 210, 47);
            CutRect(label, 8, Ink);
            InkText(label, CategoryLabel(i), 32, color: Paper);
        }
        for (int r = 0; r < Rows; r++)
        {
            int row = i * Rows + r;
            if (marked == row && time < markedUntil)
            {
                for (int k = 0; k < Columns; k++)
                {
                    Vector2 cell = Cell(row * Columns+k);
                    GUI.DrawTexture(Around(cell,172,140),glow);
                    Paint(new Rect(cell.x-50,cell.y+40,100,6),Color.yellow);
                }
                Spark(Cell(row * Columns) - new Vector2(60,0),14);
            }
        }
    }

    static void Spark(Vector2 p,float size)
    {
        Paint(Around(p,size*2,size*.48f),Honey);
        Paint(Around(p,size*.48f,size*2),Paper);
    }

    static void Burst(Vector2 center,float t)
    {
        for (int i=0;i<7;i++)
        {
            var dir = new Vector2(Mathf.Cos(i*.898f),Mathf.Sin(i*.898f));
            Spark(center+dir*(33+t*66),12*(1-t));
        }
    }

    void DrawToy(int type, Vector2 p, float size, float angle, Color border)
    {
        var matrix = GUI.matrix;
        if (angle != 0) GUI.matrix = matrix * Matrix4x4.TRS(p, Quaternion.Euler(0,0,angle), Vector3.one) * Matrix4x4.Translate(-p);
        var tex = Foxes[type];
        float factor = size / Mathf.Max(tex.width,tex.height);
        var rect = Around(p,factor*tex.width,factor*tex.height);
        if (border.a > 0)
        {
            GUI.color = border;
            for (int i=0;i<8;i++)
            {
                var copy = rect;
                copy.position += new Vector2(Mathf.Cos(i*Mathf.PI/4),Mathf.Sin(i*Mathf.PI/4))*5;
                GUI.DrawTexture(copy,masks[type]);
            }
            GUI.color = Color.white;
        }
        GUI.DrawTexture(rect,tex);
        GUI.matrix = matrix;
    }

    void DrawHeld()
    {
        float size = Mathf.Clamp(100*round.zoom,86,166);
        Vector2 p = pointer - new Vector2(0,size*.62f);
        if (p.y < size*.5f) p.y = pointer.y + size*.62f;
        DrawToy(held.type,p,size,tilt,Color.white);
    }
}
