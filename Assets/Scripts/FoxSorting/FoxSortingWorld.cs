using UnityEngine;

public partial class FoxSortingGame
{
    Texture2D categoryIcons;
    readonly Texture2D[] vines = new Texture2D[Vines.Length];
    readonly bool[] cursorOnVine = new bool[Vines.Length];
    readonly (float time, float direction)[] vineNudges = new (float time, float direction)[Vines.Length];
    static Rect Around(Vector2 pos, float w, float h) => new(pos.x - w/2, pos.y - h/2, w, h);
    static readonly Vector2[] Lights = { new(635,227), new(1984,228), new(2784,227) };
    static readonly Vector2[] Vines = { new(714,465), new(1427,474), new(1850,481), new(2305,477), new(2813,454) };
    Vector2 touched;
    float touchedAt = -10;
    void TouchWorld(Vector2 point) { touched = point; touchedAt = Time.time; }

    void DrawWorld()
    {
        float time = Time.time;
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
        var worldMatrix = GUI.matrix;
        for (int i = 0; i < Vines.Length; i++)
        {
            Vector2 root = Vines[i] - new Vector2(0, 40);
            var bounds = new Rect(root.x - 36, root.y, 72, 100);
            float angle = VineAngle(i, bounds, cursor, time);
            GUI.matrix = worldMatrix * Matrix4x4.TRS(root, Quaternion.Euler(0, 0, angle), Vector3.one)
                                     * Matrix4x4.Translate(-root);
            GUI.DrawTexture(bounds, vines[i]);
        }
        GUI.matrix = worldMatrix;
        for (int i = 0; i < 55; i++)
        {
            float x = 120 + (i*787)%3080 + Mathf.Sin(time+i)*23;
            float y = 266 + Mathf.Repeat(i*467-time*22,1350);
            Paint(new Rect(x,y,5,5),new Color(1,.96f,.71f,.4f+.35f*Mathf.Sin(2*time+i)));
        }
        int marked = MarkedRow;
        int found = HighlightType;
        for (int i = 0; i < cabinets.Length; i++) DrawShelf(i, marked);
        var hovered = held == null && !ModalOpen && !HoverHud(pointer) ? Pick(cursor) : null;
        for (int layer = 0; layer <= (found >= 0 ? 1 : 0); layer++)
        foreach (var t in round.toys)
        {
            if (t == held || t.place >= FirstSlot || t.landingTime > 0) continue;
            bool floor = t.place == Floor;
            bool highlight = floor && t.type == found;
            if (highlight != (layer == 1)) continue;
            Vector2 p = floor ? FloorPoint(t) : Cell(t.place);
            var view = View(p);
            if (view.x < -220 || view.x > 2140 || view.y < -200 || view.y > 1280) continue;
            bool wrong = !floor && !Fits(t.type, t.place / Columns);
            bool mixed = !floor && (mixedRows & (1 << (t.place / Columns))) != 0;

            if (floor) GUI.DrawTexture(Around(t.pos+new Vector2(0,39),96,25),shadow);
            var border = wrong ? new Color(1,.065f,.08f) : mixed ? Color.yellow :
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
        SceneVignette.Draw(new Color(.20f, .08f, .06f, .31f));
        if (marked >= 0)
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

    float VineAngle(int index, Rect bounds, Vector2 cursor, float time)
    {
        bool touching = bounds.Contains(cursor);
        if (touching && !cursorOnVine[index])
            vineNudges[index] = (time, cursor.x <= bounds.center.x ? -1 : 1);
        cursorOnVine[index] = touching;

        var (startedAt, direction) = vineNudges[index];
        float age = time - startedAt;
        float nudge = direction * 5 * Mathf.Exp(-3.2f * age) * Mathf.Sin(7 * age);
        return 1.35f * Mathf.Sin(1.65f * time + .9f * index) + nudge;
    }

    static readonly string[] ArrowPixels = { "    #   ","    ##  ","####### ","########","####### ","    ##  ","    #   " };

    void DrawShelf(int i, int marked)
    {
        var c = Cabinet(i);
        GUI.DrawTexture(Around(c,780,768),cabinets[i]);
        int category = Category(i);
        var center = c + new Vector2(42 * Slope(i), -278);
        var sign = Around(center, 192, 128);

        var uv = new Rect(category % 2 * .5f, category < 2 ? .5f : 0, .5f, .5f);
        var matrix = GUI.matrix;
        var shear = Matrix4x4.identity;
        shear.m10 = .145f * Slope(i);
        GUI.matrix = matrix * Matrix4x4.Translate(center) * shear * Matrix4x4.Translate(-center);
        GUI.DrawTextureWithTexCoords(Around(center, 108, 108), categoryIcons, uv);
        GUI.matrix = matrix;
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
            if (marked == row)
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

    void UpdateFlights()
    {
        for (int i = flights.Count - 1; i >= 0; i--)
        {
            Toy toy = flights[i];
            if (Time.time < toy.landingTime) continue;
            toy.landingTime = 0;
            flash = toy.place;
            flashUntil = Time.time + .55f;
            flights.RemoveAt(i);
        }
        if (showWinAfterLanding && flights.Count == 0)
        {
            showWinAfterLanding = false;
            ShowWin();
        }
    }

    void DrawFlights()
    {
        foreach (var toy in flights)
        {
            float t = Mathf.Clamp01(1 - (toy.landingTime - Time.time) / FlightDuration);
            float arc = 4 * t * (1 - t);
            Vector2 end = View(Cell(toy.place));
            Vector2 p = Vector2.Lerp(toy.launchPoint, end, Mathf.SmoothStep(0, 1, t));
            p.y -= arc * Mathf.Min(170, end.y * .45f + 70);
            float size = Mathf.Lerp(66, 96 * round.zoom, t) + 32 * arc;
            float tilt = Mathf.Sign(end.x - toy.launchPoint.x) * arc * 16;
            DrawToy(toy.type, p, size, tilt, Color.Lerp(Color.clear, Color.white, arc));
        }
    }

    void DrawHeld()
    {
        float size = Mathf.Clamp(100*round.zoom,86,166);
        Vector2 p = pointer - new Vector2(0,size*.62f);
        if (p.y < size*.5f) p.y = pointer.y + size*.62f;
        DrawToy(held.type,p,size,tilt,Color.white);
    }
}
