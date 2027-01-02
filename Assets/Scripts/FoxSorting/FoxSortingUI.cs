using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public partial class FoxSortingGame
{
    [SerializeField] Font sortingUiFont;
    [SerializeField] RectTransform sortingLayout;
    [SerializeField, Min(0)] float traySlotGap = 8;
    [SerializeField, Min(0)] float powerGap = 9;

    readonly Dictionary<string, RectTransform> regions = new();

    void BindLayout()
    {
        foreach (RectTransform group in sortingLayout)
        foreach (RectTransform region in group)
            regions.Add(region.name, region);
    }

    Rect Bounds(string name)
    {
        var region = regions[name];
        var corner = sortingLayout.InverseTransformPoint(region.TransformPoint(region.rect.min));
        var opposite = sortingLayout.InverseTransformPoint(region.TransformPoint(region.rect.max));
        return new Rect(corner.x - sortingLayout.rect.xMin, sortingLayout.rect.yMax - opposite.y,
            opposite.x - corner.x, opposite.y - corner.y);
    }

    enum SortingPanel { None, Menu, Help, Shop, Reset, Complete }
    enum PlateTone { Cream, Wood, Leaf, Rose, Disabled }

    static readonly Color Ink = new Color32(68, 34, 30, 255);
    static readonly Color Biscuit = new Color32(255, 215, 149, 255);
    static readonly Color Paper = new Color32(255, 236, 195, 255);
    static readonly Color Honey = new Color32(255, 188, 87, 255);
    static readonly Color Moss = new Color32(113, 155, 74, 255);
    static readonly Color Grape = new Color32(125, 83, 132, 255);
    static readonly Color[] PowerColors = { Honey, Moss, new Color32(81, 135, 166, 255), Grape };
    static readonly string[] PowerKeys = { "Highlight", "Collect", "Find", "Auto" };
    static readonly string[] KeyLabels = { "1", "2", "3", "4" };

    readonly Dictionary<string, string> uiTranslations = new();
    readonly Dictionary<(int size, TextAnchor anchor, bool wrap), GUIStyle> uiTextStyles = new();
    readonly Dictionary<Rect, float> plateFeedback = new();
    Locale uiLocale;
    SortingPanel activePanel, helpReturnPanel, shopReturnPanel;
    string noticeText;
    float noticeEnd;

    bool ModalOpen => activePanel != SortingPanel.None;

    void ShowWin()
    {
        FoxAudio.Play(FoxAudio.Cue.Win);
        activePanel = SortingPanel.Complete;
    }

    public void OpenOptions() => activePanel = SortingPanel.Menu;

    void ToggleMenu()
    {
        activePanel = activePanel switch
        {
            SortingPanel.None => SortingPanel.Menu,
            SortingPanel.Help => helpReturnPanel,
            SortingPanel.Shop => shopReturnPanel,
            SortingPanel.Reset => SortingPanel.Menu,
            _ => SortingPanel.None
        };
    }

    void Notify(string message)
    {
        noticeText = message;
        noticeEnd = Time.time + 2.8f;
    }

    string Local(string key, params object[] args)
    {
        if (args.Length != 0)
            return LocalizationHelper.GetLocalizedString("FoxSorting", "FoxSorting." + key, args);

        var locale = LocalizationSettings.SelectedLocale;
        if (locale != uiLocale)
        {
            uiLocale = locale;
            uiTranslations.Clear();
        }

        if (!uiTranslations.TryGetValue(key, out string value))
        {
            value = LocalizationHelper.GetLocalizedString("FoxSorting", "FoxSorting." + key);
            uiTranslations[key] = value;
        }

        return value;
    }

    string TypeLabel(int type) => Local("Type" + type);
    string CategoryLabel(int cabinet) => Local("Category" + cabinet);

    Rect TrayRect
    {
        get
        {
            var plate = Bounds("Tray plate");
            float extra = (Capacity - 3) * (Bounds("Tray first slot").width + traySlotGap);
            return new Rect(plate.x - extra * .5f, plate.y, plate.width + extra, plate.height);
        }
    }

    Rect PowerPanelRect
    {
        get
        {
            int count = 0;
            for (int index = 0; index < PowerKeys.Length; index++)
                if (Purchased(index)) count++;

            var strip = Bounds("Power strip");
            float step = Bounds("Power first button").width + powerGap;
            strip.width = count == 0 ? 0 : strip.width + (count - 1) * step;
            return strip;
        }
    }

    Rect TraySlot(int slot)
    {
        var rect = Bounds("Tray first slot");
        rect.x += TrayRect.x - Bounds("Tray plate").x + slot * (rect.width + traySlotGap);
        return rect;
    }

    int HoverSlot(Vector2 point)
    {
        for (int slot = 0; slot < Capacity; slot++)
        {
            if (TraySlot(slot).Contains(point))
                return slot;
        }

        return -1;
    }

    bool HoverHud(Vector2 point)
    {
        return Bounds("Progress").Contains(point) || Bounds("Shop button").Contains(point) ||
            Bounds("Help button").Contains(point) || Bounds("Pause button").Contains(point) ||
            PowerPanelRect.Contains(point) || TrayRect.Contains(point);
    }

    void DrawHud()
    {
        if (!ModalOpen)
            HandlePowerKeys();

        bool modalWasOpen = ModalOpen;
        bool previousEnabled = GUI.enabled;
        GUI.enabled = previousEnabled && !modalWasOpen;
        DrawProgress();
        DrawTopButtons();
        DrawPowers();
        DrawTray();
        GUI.enabled = previousEnabled;

        if (modalWasOpen && ModalOpen)
            DrawSortingModal(activePanel);

        if (!ModalOpen && noticeEnd > Time.time && !string.IsNullOrEmpty(noticeText))
        {
            var box = Bounds("Notice");
            DrawPlate(box, PlateTone.Wood);
            InkText(box, noticeText, 29, color: Paper);
        }

        Event input = Event.current;
        bool modalBlocksPointer = modalWasOpen || ModalOpen;
        bool hudBlocksPointer = HoverHud(input.mousePosition) &&
            !(input.type == EventType.MouseDrag && (pressed != null || panning));
        if ((modalBlocksPointer || hudBlocksPointer) &&
            (input.type == EventType.MouseDown || input.type == EventType.MouseUp ||
             input.type == EventType.MouseDrag || input.type == EventType.ScrollWheel))
            input.Use();
    }

    void HandlePowerKeys()
    {
        Event input = Event.current;
        if (input.type != EventType.KeyDown)
            return;

        int power = (int)input.keyCode - (int)KeyCode.Alpha1;
        if (power < 0 || power >= PowerKeys.Length)
            power = (int)input.keyCode - (int)KeyCode.Keypad1;
        if (power < 0 || power >= PowerKeys.Length || !Purchased(power))
            return;

        if (CanUse(power))
            UsePower(power);
        input.Use();
    }

    void DrawProgress()
    {
        DrawPlate(Bounds("Progress"), PlateTone.Cream);
        DrawPixels(PawPixels, Bounds("Progress paw"), new Color32(171, 83, 44, 255));
        InkText(Bounds("Progress label"), Local("Progress", CorrectCount, Total), 39);

        var progress = Bounds("Progress meter");
        CutRect(progress, 5, Ink);
        var track = Inset(progress, 4);
        CutRect(track, 2, new Color32(180, 122, 91, 255));
        float width = Mathf.Round(track.width * Mathf.Clamp01((float)CorrectCount / Total));
        if (width > 0)
        {
            CutRect(new Rect(track.x, track.y, width, track.height), 1, Moss);
            Paint(new Rect(track.x, track.y, width, 3), new Color32(176, 217, 105, 255));
        }
    }

    void DrawTopButtons()
    {
        if (ActionPlate(Bounds("Pause button"), string.Empty, PlateTone.Cream))
            PauseMenu.Open();
        CutRect(Bounds("Pause bar left"), 2, Ink);
        CutRect(Bounds("Pause bar right"), 2, Ink);

        bool shopPressed = ActionPlate(Bounds("Shop button"), string.Empty, PlateTone.Cream);
        InkText(Bounds("Shop label"), Local("Shop"), 32);
        Paint(Bounds("Shop divider"), new Color32(182, 124, 81, 255));
        DrawPixels(CoinPixels, Bounds("Shop coin"), new Color32(166, 92, 32, 255));
        InkText(Bounds("Balance label"), Coins.ToString(), 33, TextAnchor.MiddleLeft);

        bool helpPressed = ActionPlate(Bounds("Help button"), string.Empty, PlateTone.Cream);
        DrawPixels(HelpPixels, Bounds("Help icon"), Ink);

        if (shopPressed)
            OpenShop(SortingPanel.None);
        if (helpPressed)
            OpenHelp(SortingPanel.None);
    }

    void OpenHelp(SortingPanel from)
    {
        helpReturnPanel = from;
        activePanel = SortingPanel.Help;
    }

    void OpenShop(SortingPanel from)
    {
        shopReturnPanel = from;
        activePanel = SortingPanel.Shop;
    }

    void DrawTray()
    {
        DrawPlate(TrayRect, PlateTone.Wood);
        int hoveredSlot = ModalOpen ? -1 : HoverSlot(Event.current.mousePosition);
        for (int slot = 0; slot < Capacity; slot++)
        {
            Rect rect = TraySlot(slot);
            int type = SlotType(slot);
            bool selected = slot == SelectedSlot;
            bool hovered = slot == hoveredSlot;
            bool dropTarget = held != null && hovered && type < 0;
            bool pickedUp = pressed != null && pressed.place == FirstSlot + slot;
            DrawPlate(rect, selected || dropTarget ? PlateTone.Leaf : PlateTone.Cream, pickedUp ? -1f : hovered ? 1f : 0f);

            if (type >= 0 && (held == null || held != places[FirstSlot + slot]))
                DrawFoxThumbnail(type, Inset(rect, 5));
            else
                DrawPixels(PawPixels, Inset(rect, 20), new Color32(186, 128, 83, 110));

            Event input = Event.current;
            if (!ModalOpen && hovered && type >= 0 && input.type == EventType.MouseDown && input.button == 0)
            {
                BeginSlotDrag(slot);
                input.Use();
            }
        }

        if (ModalOpen)
            return;

        int labelType = hoveredSlot >= 0 ? SlotType(hoveredSlot) : TargetType;
        string title = labelType >= 0 ? TypeLabel(labelType) : Local("Tray");
        var tag = Bounds("Tray label");
        DrawPlate(tag, PlateTone.Wood);
        InkText(tag, title, 26, color: Paper);
    }

    void DrawPowers()
    {
        Rect panel = PowerPanelRect;
        if (panel.width == 0)
            return;

        DrawPlate(panel, PlateTone.Wood);
        var box = Bounds("Power first button");
        int hoveredPower = -1;
        for (int index = 0; index < PowerKeys.Length; index++)
        {
            if (!Purchased(index))
                continue;


            bool ready = CanUse(index);
            bool pressed = ActionPlate(box, string.Empty, ready ? PlateTone.Cream : PlateTone.Disabled, ready);
            var key = new Rect(box.x + 9, box.y + 9, 24, 23);
            CutRect(key, 2, Ink);
            InkText(key, KeyLabels[index], 19, color: Paper);
            DrawPixels(PowerPixels[index], new Rect(box.center.x - 16, box.y + 9, 32, 29), PowerColors[index]);
            float left = Remaining(index);
            if (left > 0)
            {
                InkText(new Rect(box.xMax - 47, box.y + 5, 43, 31), Local("Seconds", Mathf.CeilToInt(left)), 21);
                var bar = new Rect(box.x + 10, box.yMax - 10, box.width - 20, 4);
                Paint(bar, Ink);
                bar.width *= 1 - left / cooldownSeconds[index];
                Paint(bar, Honey);
            }
            InkText(new Rect(box.x + 3, box.y + 39, box.width - 6, 38), Local(PowerKeys[index]), 18, wrap: true);

            if (!ModalOpen && box.Contains(Event.current.mousePosition))
                hoveredPower = index;
            if (pressed)
                UsePower(index);
            box.x += box.width + powerGap;
        }

        if (hoveredPower >= 0)
        {
            var tip = Bounds("Power tooltip");
            DrawPlate(tip, PlateTone.Wood);
            InkText(Inset(tip, 12), Local(PowerKeys[hoveredPower] + "Desc"), 26, color: Paper, wrap: true);
        }
    }

    void DrawSortingModal(SortingPanel panel)
    {
        Paint(Bounds("Shade"), new Color32(32, 18, 19, 170));
        switch (panel)
        {
            case SortingPanel.Menu:
                DrawMenu();
                break;
            case SortingPanel.Help:
                DrawHelp();
                break;
            case SortingPanel.Shop:
                DrawShop();
                break;
            case SortingPanel.Reset:
                DrawReset();
                break;
            case SortingPanel.Complete:
                DrawComplete();
                break;
        }
    }

    void DrawMenu()
    {
        DrawDialog("Menu", Local("Title"));
        InkText(Bounds("Menu subtitle"), Local("Menu"), 33);
        if (ActionPlate(Bounds("Menu continue"), Local(HasWon ? "ViewRoom" : "Continue"), PlateTone.Leaf))
            activePanel = SortingPanel.None;
        if (ActionPlate(Bounds("Menu shop"), Local("Shop"), PlateTone.Cream))
            OpenShop(SortingPanel.Menu);
        if (ActionPlate(Bounds("Menu help"), Local("Help"), PlateTone.Cream))
            OpenHelp(SortingPanel.Menu);
        if (ActionPlate(Bounds("Menu exit"), Local("Exit"), PlateTone.Cream))
            Leave();
        if (ActionPlate(Bounds("Menu reset"), Local("Reset"), PlateTone.Rose))
            activePanel = SortingPanel.Reset;
    }

    void DrawHelp()
    {
        DrawDialog("Help", Local("Help"));
        HelpSection("HelpSort", PawPixels, Honey);
        HelpSection("HelpCamera", FindPixels, Moss);
        HelpSection("HelpPower", CoinPixels, Grape);

        if (ActionPlate(Bounds("Help back"), Local("Back"), PlateTone.Cream))
            activePanel = helpReturnPanel;
    }

    void HelpSection(string key, string[] pixels, Color accent)
    {
        DrawPixels(pixels, Bounds(key + " icon"), accent);
        InkText(Bounds(key + " title"), Local(key + "Title"), 34, TextAnchor.MiddleLeft);
        InkText(Bounds(key + " body"), Local(key + "Body"), 27, TextAnchor.UpperLeft, wrap: true);
    }

    void DrawShop()
    {
        DrawDialog("Shop", Local("Shop"));
        DrawPixels(CoinPixels, Bounds("Shop heading coin"), Honey);
        InkText(Bounds("Shop heading balance"), Coins.ToString(), 35, TextAnchor.MiddleLeft, Paper);

        for (int index = 0; index < PowerKeys.Length; index++)
        {
            string key = PowerKeys[index];
            DrawShopRow(key, Local(key + "Desc"), PowerPixels[index], PowerColors[index]);
            InkText(Bounds(key + " cooldown"), Local("Cooldown", cooldownSeconds[index]), 22);
            if (Purchased(index))
            {
                float left = Remaining(index);
                string state = left > 0 ? Local("Seconds", Mathf.CeilToInt(left)) : Local("Owned");
                InkText(Bounds(key + " price"), state, 29);
            }
            else DrawPrice(key, index);
        }

        bool canExpand = Capacity < 7;
        string description = canExpand
            ? Local("TrayUpgradeDesc", Capacity, Capacity + 2)
            : Local("TrayFullUpgrade", Capacity);
        DrawShopRow("TrayUpgrade", description, TrayPixels, new Color32(172, 102, 52, 255));
        if (canExpand)
            DrawPrice("TrayUpgrade", 4);
        else
            InkText(Bounds("Tray upgrade max"), Local("Max"), 30);

        if (ActionPlate(Bounds("Shop back"), Local("Back"), PlateTone.Cream))
            activePanel = shopReturnPanel;
    }

    void DrawShopRow(string key, string description, string[] pixels, Color accent)
    {
        var line = Bounds(key + " row");
        CutRect(line, 7, new Color32(245, 204, 139, 255));
        DrawPixels(pixels, Bounds(key + " icon"), accent);
        InkText(Bounds(key + " title"), Local(key), 34, TextAnchor.MiddleLeft);
        InkText(Bounds(key + " body"), description, 23, TextAnchor.MiddleLeft, wrap: true);
    }

    void DrawPrice(string key, int index)
    {
        int price = Price(index);
        bool affordable = Coins >= price;
        var rect = Bounds(key + " price");
        bool pressed = ActionPlate(rect, string.Empty, affordable ? PlateTone.Leaf : PlateTone.Disabled, affordable);
        InkText(new Rect(rect.x + 9, rect.y, 68, 70), Local("Buy"), 30);
        DrawPixels(CoinPixels, new Rect(rect.x + 84, rect.y + 24, 22, 22), Ink);
        InkText(new Rect(rect.x + 111, rect.y, 59, 70), price.ToString(), 27, TextAnchor.MiddleLeft);
        if (pressed)
            Buy(index);
    }

    void DrawReset()
    {
        DrawDialog("Reset", Local("Reset"));
        InkText(Bounds("Reset message"), Local("ResetBody"), 36, wrap: true);
        if (ActionPlate(Bounds("Reset cancel"), Local("Cancel"), PlateTone.Cream))
            activePanel = SortingPanel.Menu;
        if (ActionPlate(Bounds("Reset confirm"), Local("ResetConfirm"), PlateTone.Rose))
        {
            activePanel = SortingPanel.None;
            ResetGame();
        }
    }

    void DrawComplete()
    {
        DrawDialog("Complete", Local("Done"));
        DrawPixels(StarPixels, Bounds("Complete star left"), Honey);
        DrawPixels(StarPixels, Bounds("Complete star center"), Honey);
        DrawPixels(StarPixels, Bounds("Complete star right"), Honey);
        InkText(Bounds("Complete message"), Local("DoneBody", Total, Types / Rows), 37, wrap: true);
        var reward = Bounds("Complete reward");
        DrawPlate(reward, PlateTone.Leaf);
        InkText(reward, Local("Reward", RewardAmount), 34);
        if (ActionPlate(Bounds("Complete view"), Local("ViewRoom"), PlateTone.Cream))
            activePanel = SortingPanel.None;
        if (ActionPlate(Bounds("Complete exit"), Local("Exit"), PlateTone.Cream))
            Leave();
    }

    void DrawDialog(string page, string title)
    {
        DrawPlate(Bounds(page + " panel"), PlateTone.Cream);
        var heading = Bounds(page + " heading");
        DrawPlate(heading, PlateTone.Wood);
        InkText(heading, title, 48, color: Paper);
    }

    void InkText(Rect rect, string value, int fontSize, TextAnchor anchor = TextAnchor.MiddleCenter,
        Color? color = null, bool wrap = false)
    {
        var key = (fontSize, anchor, wrap);
        if (!uiTextStyles.TryGetValue(key, out var style))
        {
            style = new GUIStyle(GUI.skin.label)
            {
                font = sortingUiFont != null ? sortingUiFont : GUI.skin.font,
                fontSize = fontSize,
                alignment = anchor,
                wordWrap = wrap,
                clipping = TextClipping.Clip,
                richText = false
            };
            uiTextStyles.Add(key, style);
        }

        style.hover.textColor = style.normal.textColor = color ?? Ink;
        GUI.Label(rect, value, style);
    }

    bool ActionPlate(Rect rect, string caption, PlateTone tone, bool active = true)
    {
        bool previousEnabled = GUI.enabled;
        GUI.enabled = active && previousEnabled;
        bool hovered = GUI.enabled && rect.Contains(Event.current.mousePosition);
        bool heldDown = hovered && pressedPlate == rect && GUIUtility.hotControl != 0;
        float target = heldDown ? -1f : hovered ? 1f : 0f;
        if (Event.current.type == EventType.Repaint)
        {
            plateFeedback.TryGetValue(rect, out float feedback);
            float blend = 1f - Mathf.Exp(-4f * Time.unscaledDeltaTime / UI.FeedbackButton.Duration);
            feedback = Mathf.Lerp(feedback, target, blend);
            plateFeedback[rect] = feedback;
            DrawPlate(rect, active ? tone : PlateTone.Disabled, GUI.enabled ? feedback : 0f);
        }
        if (!string.IsNullOrEmpty(caption))
            InkText(Inset(rect, 7), caption, 33, wrap: true);
        bool pointerDown = Event.current.type == EventType.MouseDown && Event.current.button == 0;
        bool pressed = GUI.Button(rect, GUIContent.none, GUIStyle.none);
        if (pointerDown && hovered && GUIUtility.hotControl != 0)
            pressedPlate = rect;
        if (pressed) FoxAudio.Play(FoxAudio.Cue.Tap, .27f);
        GUI.enabled = previousEnabled;
        return pressed;
    }

    void DrawFoxThumbnail(int type, Rect rect)
    {
        if (Foxes == null || type >= Foxes.Length || Foxes[type] == null)
            return;

        GUI.DrawTexture(rect, Foxes[type], ScaleMode.ScaleToFit, true);
    }

    Rect pressedPlate;

    static void DrawPlate(Rect rect, PlateTone tone, float feedback = 0f)
    {
        Color fill = tone switch
        {
            PlateTone.Wood => new Color32(118, 62, 42, 255),
            PlateTone.Leaf => new Color32(195, 221, 130, 255),
            PlateTone.Rose => new Color32(231, 160, 125, 255),
            PlateTone.Disabled => new Color32(212, 175, 130, 255),
            _ => Biscuit
        };
        Color highlight = Color.Lerp(fill, Paper, .45f + Mathf.Max(0f, feedback) * .27f);
        Color edge = Color.Lerp(fill, Ink, .36f);
        CutRect(new Rect(rect.x + 2, rect.y + 6, rect.width, rect.height), 8, new Color32(52, 26, 23, 140));
        CutRect(rect, 8, Ink);
        CutRect(Inset(rect, 3), 6, highlight);
        CutRect(Inset(rect, 6), 5, edge);
        CutRect(new Rect(rect.x + 8, rect.y + 7, rect.width - 16, rect.height - 17), 3,
            feedback < 0f ? Color.Lerp(fill, Ink, -.22f * feedback) : Color.Lerp(fill, Paper, .24f * feedback));

        if (rect.height >= 48)
        {
            Paint(new Rect(rect.x + 11, rect.y + 11, 3, 3), edge);
            Paint(new Rect(rect.xMax - 14, rect.y + 11, 3, 3), edge);
            Paint(new Rect(rect.x + 11, rect.yMax - 16, 3, 3), highlight);
            Paint(new Rect(rect.xMax - 14, rect.yMax - 16, 3, 3), highlight);
        }
    }

    static Rect Inset(Rect rect, float margin)
    {
        return new Rect(rect.x + margin, rect.y + margin, rect.width - margin * 2, rect.height - margin * 2);
    }

    static void CutRect(Rect rect, float corner, Color color)
    {
        Paint(new Rect(rect.x + corner, rect.y, rect.width - 2 * corner, rect.height), color);
        Paint(new Rect(rect.x, rect.y + corner, corner, rect.height - 2 * corner), color);
        Paint(new Rect(rect.xMax - corner, rect.y + corner, corner, rect.height - 2 * corner), color);
    }

    static void Paint(Rect rect, Color color)
    {
        if (Event.current.type != EventType.Repaint || rect.width <= 0 || rect.height <= 0)
            return;

        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    static void DrawPixels(string[] pixels, Rect container, Color color)
    {
        if (Event.current.type != EventType.Repaint)
            return;

        float size = Mathf.Floor(Mathf.Min(container.width / pixels[0].Length, container.height / pixels.Length));
        float left = Mathf.Round(container.center.x - size * pixels[0].Length * .5f);
        float top = Mathf.Round(container.center.y - size * pixels.Length * .5f);
        for (int y = 0; y < pixels.Length; y++)
        {
            string row = pixels[y];
            for (int x = 0; x < row.Length; x++)
            {
                if (row[x] == '#')
                    Paint(new Rect(left + x * size, top + y * size, size, size), color);
            }
        }
    }

    static readonly string[] PawPixels =
    {
        "..##.##..", "..##.##..", "#.......#", "##.###.##", "...###...",
        "..#####..", ".#######.", ".#######.", "..#####.."
    };

    static readonly string[] CoinPixels =
    {
        "..#####..", ".#.....#.", "#...#...#", "#..##...#", "#...#...#",
        "#...#...#", "#..###..#", ".#.....#.", "..#####.."
    };

    static readonly string[] HelpPixels =
    {
        "..#####..", ".##...##.", "......##.", ".....##..", "...###...",
        "...##....", ".........", "...##....", "...##...."
    };

    static readonly string[] StarPixels =
    {
        "....#....", "....#....", "...###...", "#########", ".#######.",
        "..#####..", "..#####..", ".###.###.", ".#.....#."
    };

    static readonly string[] FindPixels =
    {
        "..####...", ".#....#..", "#......#.", "#......#.", "#......#.",
        ".#....#..", "..####.#.", ".......##", "........#"
    };

    static readonly string[] TrayPixels =
    {
        "....#....", "....#....", "..#.#.#..", "...###...", "....#....",
        "#.......#", "#.......#", "#########", ".#######."
    };

    static readonly string[][] PowerPixels =
    {
        StarPixels,
        TrayPixels,
        FindPixels,
        new[]
        {
            "...##....", "...###...", "..#####..", "..######.", "#########",
            ".#######.", "..#####..", "...####..", "....##..."
        }
    };
}
