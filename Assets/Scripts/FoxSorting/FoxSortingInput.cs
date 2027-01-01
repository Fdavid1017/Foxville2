using UnityEngine;

public partial class FoxSortingGame
{
    static Vector2 Cabinet(int i) => new(435 + i % 3 * 1245, i < 3 ? 695 : 1460);
    static int Slope(int i) => i % 3 == 2 ? 1 : -1;
    static Vector2 Cell(int index)
    {
        int row = index / Columns, cabinet = row / Rows;
        float x = (index % Columns - 2) * 114;
        return Cabinet(cabinet) + new Vector2(x, (row % Rows - 1.5f) * 105 + x * .145f * Slope(cabinet) + 32);
    }

    static Vector2 SafeFloor(Vector2 point)
    {
        point.x = Mathf.Clamp(point.x, 70, WorldSize.x - 70);
        point.y = Mathf.Clamp(point.y, 585, WorldSize.y - 90);
        for (int i = 0; i < Types / Rows; i++)
        {
            Vector2 d = point - Cabinet(i);
            if (Mathf.Abs(d.x) < 390 && Mathf.Abs(d.y) < 340)
            {
                if (Mathf.Abs(d.y) > 227 && (d.y > 0 || i >= 3))
                    point.y = Cabinet(i).y + Mathf.Sign(d.y) * 340;
                else point.x = Cabinet(i).x + (i % 3 == 0 ? 390 : i % 3 == 2 ? -390 : Mathf.Sign(d.x) * 390);
            }
        }
        return point;
    }

    static int CellAt(Vector2 p)
    {
        for (int i = 0; i < Total; i++)
        {
            Vector2 d = p - Cell(i);
            if (Mathf.Abs(d.x) <= 57 && Mathf.Abs(d.y - d.x * Slope(i / 20) * .145f) <= 52.5f) return i;
        }
        return -1;
    }

    Vector2 World(Vector2 point) => round.camera + (point - Center) / round.zoom;
    Vector2 View(Vector2 point) => Center + (point - round.camera) * round.zoom;
    Vector2 FloorPoint(Toy t) => t.pos - Vector2.up * t.height;

    Toy Pick(Vector2 p)
    {
        int highlight = HighlightType;
        Toy top = null;
        for (int i = Total - 1; i >= 0; i--)
        {
            Toy t = round.toys[i];
            if (t.place != Floor || (FloorPoint(t) - p).sqrMagnitude > 52 * 52) continue;
            if (highlight < 0 || t.type == highlight) return t;
            top ??= t;
        }
        if (top != null) return top;
        int cell = CellAt(p);
        var toy = cell >= 0 ? places[cell] : null;
        return toy != null && toy.landingTime == 0 ? toy : null;
    }

    void BeginSlotDrag(int slot)
    {
        if (SlotType(slot) < 0) return;
        SelectedSlot = slot;
        pressed = places[FirstSlot + slot];
        pressedAt = Time.time;
        origin = pointer;
    }

    void Release()
    {
        Toy t = pressed;
        pressed = null;
        bool dragged = held != null;
        held = null;
        if (t == null) return;
        int target = HoverSlot(pointer);
        if (!dragged)
        {
            if (t.place >= FirstSlot) return;
            int empty = Empty(FirstSlot, Capacity);
            if (empty < 0) { Notify(Local("Full")); return; }
            Put(t, empty);
        }
        else if (target >= 0 && target < Capacity)
        {
            if (SlotType(target) >= 0) return;
            Put(t, FirstSlot + target);
        }
        else if (HoverHud(pointer)) return;
        else
        {
            Vector2 p = World(pointer);
            int cell = CellAt(p);
            if (cell >= 0)
            {
                if (places[cell] != null) return;
                Put(t, cell);
            }
            else
            {
                Put(t, Floor);
                t.pos = SafeFloor(p + new Vector2(0, 64));
                t.height = 64;
                t.rise = 45;
                t.angle = tilt;
                t.spin = Mathf.Clamp(tilt * 8 + Random.Range(-110f, 110f), -240, 240);
                t.velocity = Vector2.ClampMagnitude(throwSpeed / round.zoom, 530);
                round.toys.Remove(t);
                round.toys.Add(t);
            }
        }
        Recount();
    }

    Vector2 throwSpeed;
    void OnApplicationFocus(bool focus)
    {
        if (focus) return;
        held = pressed = null;
        panning = false;
        if (dirty) Save();
    }

    void ClampCamera()
    {
        Vector2 half = Center / round.zoom;
        round.camera.x = Mathf.Clamp(round.camera.x, half.x - 90, WorldSize.x - half.x + 90);
        round.camera.y = Mathf.Clamp(round.camera.y, half.y - 115, WorldSize.y - half.y + 145);
    }

    void Update()
    {
        if (PauseMenu.Blocked) { held = pressed = null; panning = false; plateFeedback.Clear(); return; }
        if ((pressed != null || ModalOpen) && PauseMenu.TakeEscape())
        {
            if (pressed != null) held = pressed = null;
            else ToggleMenu();
            return;
        }
        UpdateFlights();
        if (minigameCoins != round.coins) Changed();
        if (dirty && Time.time >= saveAt) Save();
        float dt = Mathf.Min(.04f, Time.unscaledDeltaTime);
        if (ModalOpen) { held = pressed = null; panning = false; return; }
        Vector2 movement = new((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0),
            (Input.GetKey(KeyCode.S) ? 1 : 0) - (Input.GetKey(KeyCode.W) ? 1 : 0));
        if (held != null)
        {
            if (pointer.x < 38) movement.x--;
            if (pointer.x > 1882) movement.x++;
            if (pointer.y < 38) movement.y--;
            if (pointer.y > 1042) movement.y++;
            Vector2 speed = (pointer - previous) / Mathf.Max(.001f, dt);
            throwSpeed = Vector2.Lerp(throwSpeed, speed, 1 - Mathf.Exp(-15 * dt));
            float goal = Mathf.Clamp(-speed.x * .022f, -32, 32);
            tiltVelocity += ((goal - tilt) * 190 - tiltVelocity * 10) * dt;
            tilt += tiltVelocity * dt;
        }
        previous = pointer;
        if (movement != Vector2.zero)
        {
            round.camera += movement.normalized * (820 * dt / round.zoom);
            ClampCamera();
            Changed();
        }
        foreach (var t in round.toys)
        {
            if (t.place != Floor || t == pressed || (t.height <= 0 && t.rise == 0)) continue;
            t.rise -= 1450 * dt;
            t.height += t.rise * dt;
            t.angle += t.spin * dt;
            t.pos = SafeFloor(t.pos + t.velocity * dt);
            if (t.height <= 0)
            {
                t.height = 0;
                t.rise = t.rise < -135 ? -t.rise * .29f : 0;
                t.velocity *= .45f;
                t.spin *= .45f;
            }
            Changed();
        }
    }

    void OnGUI()
    {
        var e = Event.current;
        bool repaintForPause = PauseMenu.CapturingBackdrop && e.type == EventType.Repaint;
        if (PauseMenu.Blocked && !repaintForPause) return;
        Matrix4x4 old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        Vector2 margin = (new Vector2(Screen.width, Screen.height) - Center * (2 * scale)) * .5f;
        GUI.matrix = Matrix4x4.TRS(margin, Quaternion.identity, new Vector3(scale, scale, 1));
        if (repaintForPause)
        {
            DrawWorld();
            DrawHud();
            if (!ModalOpen) DrawFlights();
            GUI.matrix = old;
            return;
        }
        pointer = e.mousePosition;
        if (e.type == EventType.MouseUp && e.button == 0 && pressed != null)
        {
            if (!ModalOpen) Release();
            e.Use();
        }
        if (e.type == EventType.MouseUp && e.button == 1) panning = false;
        if (e.type == EventType.Repaint) DrawWorld();
        DrawHud();
        if (!ModalOpen && e.type == EventType.Repaint) DrawFlights();
        if (!ModalOpen)
        {
            if (pressed != null && held == null && (Time.time - pressedAt > .22f ||
                (e.type == EventType.MouseDrag && (pointer - origin).sqrMagnitude > 25)))
            {
                FoxAudio.Play(FoxAudio.Cue.Slide, .32f);
                held = pressed;
                tilt = tiltVelocity = 0;
                previous = pointer;
                throwSpeed = Vector2.zero;
            }
            if (panning && e.type == EventType.MouseDrag)
            {
                round.camera -= e.delta / round.zoom;
                ClampCamera();
                Changed();
            }
            if (!HoverHud(pointer) && e.type == EventType.ScrollWheel)
            {
                var before = World(pointer);
                round.zoom = Mathf.Clamp(round.zoom * Mathf.Exp(-e.delta.y * .05f), .575f, 1.85f);
                round.camera += before - World(pointer);
                ClampCamera();
                Changed();
                e.Use();
            }
            if (e.type == EventType.MouseDown && !HoverHud(pointer))
            {
                if (e.button == 1) panning = true;
                if (e.button == 0)
                {
                    origin = pointer;
                    pressedAt = Time.time;
                    pressed = Pick(World(pointer));
                    if (pressed == null) TouchWorld(World(pointer));
                }
            }
            if (held != null && e.type == EventType.Repaint) DrawHeld();
        }
        GUI.matrix = old;
    }
}
