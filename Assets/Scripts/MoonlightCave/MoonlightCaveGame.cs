using System.Collections.Generic;
using UnityEngine;

public sealed class MoonlightCaveGame : MonoBehaviour
{
    const float Water = -3.7f;
    const float Spacing = 5.3f;
    const float Radius = .32f;
    const float ColumnWidth = 1.48f;
    const float Gap = 3.25f;

    class Gate
    {
        public SpriteRenderer Top, Bottom;
        public readonly SpriteRenderer[] Ripple = new SpriteRenderer[20];
        public float X, Center;
        public bool Passed;
    }

    readonly List<Gate> gates = new();
    readonly List<Sprite> sprites = new();
    readonly List<SpriteRenderer> sky = new(), shore = new();
    SpriteRenderer rider;
    Sprite[] frames, columns;
    Vector2[][] riderSamples;
    bool[] solidStone;
    int stoneWidth;
    int Frame => (int)(wingTime * 13) % frames.Length;
    float Tilt => velocity * 1.9f;
    readonly Dictionary<(int, int), Sprite[]> sections = new();
    MoonlightHud hud;
    Camera view;
    float distance, height, velocity, animationTime, wingTime, previousCenter;
    int score, lastColumn = -1;
    bool running, paused, dead;
    float Edge => view.orthographicSize * view.aspect;
    float PlayerX => -Edge * .48f;

    void Start()
    {
        view = Camera.main;
        view.orthographicSize = 5;
        view.transform.position = new Vector3(0, 0, -10);
        LoadArtwork();
        rider = Draw("Moonlight rider", 5);
        hud = gameObject.AddComponent<MoonlightHud>();
        hud.Retry = ResetRound;
        hud.TogglePause = TogglePause;
        ResetRound();
    }

    Sprite Slice(Texture2D texture, Rect rect, Vector2 pivot, float pixels = 100)
    {
        var sprite = Sprite.Create(texture, rect, pivot, pixels, 0, SpriteMeshType.FullRect);
        sprites.Add(sprite);
        return sprite;
    }

    void LoadArtwork()
    {
        var sheet = Resources.Load<Texture2D>("MoonlightCave/Rider");
        frames = new Sprite[6];
        for (int i = 0; i < frames.Length; i++)
            frames[i] = Slice(sheet, new Rect(i % 3 * 512, (1 - i / 3) * 512, 512, 512),
                new Vector2(.56f, .52f), 370);

        var stone = Resources.Load<Texture2D>("MoonlightCave/Columns");
        riderSamples = new Vector2[frames.Length][];
        var pixels = sheet.GetPixels32();
        for (int i = 0; i < frames.Length; i++)
            riderSamples[i] = SampleBody(frames[i], pixels, sheet.width);
        stoneWidth = stone.width;
        solidStone = System.Array.ConvertAll(stone.GetPixels32(), pixel => pixel.a >= 128);
        int[] left = { 136, 490, 827, 1144, 1472, 1792 };
        int[] right = { 367, 707, 1047, 1363, 1686, 2013 };
        columns = new Sprite[left.Length];
        var pivot = new Vector2(.5f, 0);
        for (int i = 0; i < columns.Length; i++)
        {
            int width = right[i] - left[i];
            columns[i] = Slice(stone, new Rect(left[i], 16, width, 700), pivot);
        }

        var cave = Resources.Load<Texture2D>("MoonlightCave/Cave");
        var bank = Resources.Load<Texture2D>("MoonlightCave/Shore");
        Layer(sky, Slice(cave, new Rect(0, 25, cave.width, 746), Vector2.one / 2, 74.6f), -3);
        foreach (var tile in sky) tile.color = new Color(.86f, .9f, 1);
        Layer(shore, Slice(bank, new Rect(0, 0, bank.width, 138), Vector2.one / 2, 105), -2);
        for (int i = 0; i < Mathf.CeilToInt(2 * Edge / Spacing) + 2; i++)
        {
            var gate = new Gate { Top = Draw("Ceiling", 2), Bottom = Draw("Pillar", 2) };
            for (int j = 0; j < gate.Ripple.Length; j++)
            {
                var strip = gate.Ripple[j] = Draw("Reflection", 1);
                strip.color = new Color(.65f, .78f, 1, .77f * (1 - j / 20f));
            }
            gates.Add(gate);
        }
    }

    void Layer(List<SpriteRenderer> layer, Sprite tile, int order)
    {
        int count = Mathf.CeilToInt(2 * Edge / tile.bounds.size.x) + 2;
        for (int i = 0; i < count; i++)
        {
            var item = Draw(tile.texture.name, order);
            item.sprite = tile;
            layer.Add(item);
        }
    }

    void ResetRound()
    {
        running = paused = dead = false;
        score = 0;
        velocity = distance = previousCenter = 0;
        height = .45f;
        float x = PlayerX + 6;
        foreach (Gate gate in gates)
        {
            Place(gate, x);
            x += Spacing;
        }
        hud.Ready();
        Render();
    }

    void TogglePause()
    {
        if (!running) return;
        paused = !paused;
        hud.Pause(paused);
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused && running && !paused) TogglePause();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        if (dead || paused) return;
        bool flap = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)
            || (Input.GetMouseButtonDown(0) && !hud.BlocksInput);
        if (flap) Flap();
        float dt = Mathf.Min(.06f, Time.deltaTime);
        animationTime += dt;
        wingTime += dt;
        if (running)
        {
            while (dt > 0 && !dead)
            {
                float step = Mathf.Min(dt, .01f);
                Advance(step);
                dt -= step;
            }
        }
        else height = .45f + .11f * Mathf.Sin(animationTime * 3);
        Render();
    }

    void Flap()
    {
        if (!running) hud.Playing(0);
        running = true;
        FoxAudio.Play(FoxAudio.Cue.Flap, .38f);
        velocity = 6.6f;
        wingTime = 0;
    }

    static Vector2[] SampleBody(Sprite frame, Color32[] pixels, int width)
    {
        // Keep the original forgiving radius so scarf and wing tips never snag.
        var samples = new List<Vector2>();
        Rect rect = frame.rect;
        for (int y = 0; y < rect.height; y += 6)
        for (int x = 0; x < rect.width; x += 6)
        {
            Vector2 point = (new Vector2(x + .5f, y + .5f) - frame.pivot) / frame.pixelsPerUnit;
            if (point.sqrMagnitude > Radius * Radius) continue;
            if (pixels[((int)rect.y + y) * width + (int)rect.x + x].a >= 128)
                samples.Add(point);
        }
        return samples.ToArray();
    }

    bool TouchesStone(Gate gate)
    {
        float offset = PlayerX - gate.X;
        if (Mathf.Abs(offset) > ColumnWidth / 2 + Radius ||
            Mathf.Abs(height - gate.Center) < Gap / 2 - Radius) return false;

        bool upper = height > gate.Center;
        var column = upper ? gate.Top : gate.Bottom;
        Rect rect = column.sprite.rect;
        float scaleX = rect.width / ColumnWidth;
        float scaleY = column.sprite.pixelsPerUnit / column.transform.localScale.y;
        float sin = Mathf.Sin(Tilt * Mathf.Deg2Rad);
        float cos = Mathf.Cos(Tilt * Mathf.Deg2Rad);
        foreach (var point in riderSamples[Frame])
        {
            float x = offset + point.x * cos - point.y * sin;
            float y = height + point.x * sin + point.y * cos;
            int u = Mathf.FloorToInt((x + ColumnWidth / 2) * scaleX);
            int v = Mathf.FloorToInt((upper ? 5 - y : y - Water) * scaleY);
            if (u < 0 || u >= rect.width || v < 0 || v >= rect.height) continue;
            if (solidStone[((int)rect.y + v) * stoneWidth + (int)rect.x + u]) return true;
        }
        return false;
    }

    void Advance(float dt)
    {
        velocity = Mathf.Max(-10, velocity - 19 * dt);
        height += velocity * dt;
        float travel = dt * Mathf.Lerp(2.65f, 5.85f, distance / 190);
        distance += travel;
        bool hit = height - Radius <= Water || height + Radius >= 5;
        foreach (Gate gate in gates)
        {
            gate.X -= travel;
            hit |= TouchesStone(gate);
            if (!gate.Passed && gate.X < PlayerX - ColumnWidth * .5f - Radius)
            {
                gate.Passed = true;
                FoxAudio.Play(FoxAudio.Cue.Point, .36f);
                hud.Playing(++score);
            }
            if (gate.X < -Edge - ColumnWidth) Place(gate, gate.X + gates.Count * Spacing);
        }
        if (!hit) return;
        running = false;
        FoxAudio.Play(height - Radius <= Water ? FoxAudio.Cue.Splash : FoxAudio.Cue.Hit);
        dead = true;
        hud.Dead(score);
    }

    SpriteRenderer Draw(string label, int order)
    {
        var item = new GameObject(label).AddComponent<SpriteRenderer>();
        item.transform.SetParent(transform, false);
        item.sortingOrder = order;
        return item;
    }

    int NextColumn()
    {
        lastColumn = (lastColumn + Random.Range(1, columns.Length)) % columns.Length;
        return lastColumn;
    }

    void Place(Gate gate, float x)
    {
        gate.X = x;
        gate.Passed = false;
        gate.Center = previousCenter = Random.Range(Mathf.Max(-1.15f, previousCenter - 1.45f),
            Mathf.Min(2.35f, previousCenter + 1.45f));
        float length = gate.Center - Gap / 2 - Water;
        var bottom = Section(NextColumn(), length);
        SetColumn(gate.Bottom, bottom[0], length, false);
        float ceiling = 5 - gate.Center - Gap / 2;
        SetColumn(gate.Top, Section(NextColumn(), ceiling)[0], ceiling, true);
        for (int i = 0; i < gate.Ripple.Length; i++)
        {
            SpriteRenderer strip = gate.Ripple[i];
            strip.sprite = bottom[i + 1];
            strip.transform.localScale = gate.Bottom.transform.localScale;
            strip.flipY = true;
        }
    }

    Sprite[] Section(int index, float length)
    {
        // Keep crystal tips proportional by shortening the shaft at the waterline.
        int rows = Mathf.Clamp(Mathf.RoundToInt(length * 7.5f), 10, 35);
        if (sections.TryGetValue((index, rows), out var cached)) return cached;
        var source = columns[index];
        Rect rect = source.rect;
        rect.yMin = rect.yMax - rows * 20;
        var pieces = new Sprite[21];
        var pivot = new Vector2(.5f, 0);
        pieces[0] = Slice(source.texture, rect, pivot);
        rect.height = rows;
        for (int i = 1; i < pieces.Length; i++)
        {
            pieces[i] = Slice(source.texture, rect, pivot);
            rect.y += rows;
        }
        sections.Add((index, rows), pieces);
        return pieces;
    }

    static void SetColumn(SpriteRenderer item, Sprite sprite, float length, bool inverted)
    {
        item.sprite = sprite;
        item.flipY = inverted;
        item.transform.localScale = new Vector3(ColumnWidth / sprite.bounds.size.x,
            length / sprite.bounds.size.y, 1);
    }

    void Render()
    {
        Scroll(sky, distance * .075f, 0);
        Scroll(shore, distance * .31f, Water + .65f);
        rider.sprite = frames[Frame];
        rider.transform.position = new Vector3(PlayerX, height);
        rider.transform.rotation = Quaternion.Euler(0, 0, Tilt);
        foreach (Gate gate in gates)
        {
            gate.Top.transform.position = new Vector3(gate.X, 5);
            gate.Bottom.transform.position = new Vector3(gate.X, Water);
            float y = Water;
            for (int i = 0; i < gate.Ripple.Length; i++)
            {
                var strip = gate.Ripple[i];
                float wave = Mathf.Sin(4 * animationTime + i * 1.7f + gate.X) * (.009f + i * .006f);
                strip.transform.position = new Vector3(gate.X + wave, y);
                y -= strip.sprite.bounds.size.y * strip.transform.localScale.y;
            }
        }
    }

    void Scroll(List<SpriteRenderer> layer, float offset, float y)
    {
        float width = layer[0].bounds.size.x;
        float x = -Edge + width / 2 - offset % width;
        for (int i = 0; i < layer.Count; i++)
        {
            layer[i].transform.position = new Vector3(x, y);
            layer[i].flipX = (i + Mathf.FloorToInt(offset / width)) % 2 == 1;
            x += width;
        }
    }

    void OnDestroy()
    {
        foreach (Sprite sprite in sprites) Destroy(sprite);
    }
}
