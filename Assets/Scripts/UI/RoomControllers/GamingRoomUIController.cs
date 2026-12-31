using MainGame;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class GamingRoomUIController : MonoBehaviour
{
    const int PageSize = 5;
    const string LastGame = "GamingRoom.LastGame";

    public UIDocument uiDocument;
    public MiniGame[] miniGames;
    public GamingRoomController roomController;

    MiniGame[] games;
    VisualElement desk;
    VisualElement shelf;
    Button previous;
    Button next;
    Button play;
    Label title;
    Image cover;
    int selected;
    int page;
    bool launching;
    Coroutine insertion;
    VisualElement moving;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;
        desk = root.Q("Desk");
        shelf = desk.Q("Shelf");
        previous = desk.Q<Button>("Previous");
        next = desk.Q<Button>("Next");
        play = desk.Q<Button>("Play");
        play.text = LocalizationHelper.GetLocalizedString("Main", "Play");
        title = desk.Q<Label>("Title");
        cover = desk.Q<Image>("Cover");
        cover.scaleMode = ScaleMode.ScaleToFit;
        root.Q("Backdrop").RegisterCallback<GeometryChangedEvent>(Resize);
        desk.Q<Button>("Close").clicked += Close;
        previous.clicked += PreviousPage;
        next.clicked += NextPage;
        play.clicked += Launch;
        launching = false;

        var last = PlayerPrefs.GetString(LastGame);
        games = miniGames.Where(game => game && !string.IsNullOrEmpty(game.scene?.SceneName))
            .OrderByDescending(game => game.scene.SceneName == last).ToArray();
        selected = 0;
        page = 0;
        play.SetEnabled(games.Length > 0);
        if (games.Length > 0) Preview();
        FillShelf();
    }

    void OnDisable()
    {
        CancelInsertion();
        if (desk == null) return;
        desk.Q<Button>("Close").clicked -= Close;
        previous.clicked -= PreviousPage;
        next.clicked -= NextPage;
        play.clicked -= Launch;
        shelf.Clear();
    }

    void Resize(GeometryChangedEvent evt)
    {
        var size = evt.newRect.size;
        float scale = Mathf.Min(size.x / 1672f, size.y / 941f);
        if (!(scale > 0) || float.IsInfinity(scale)) return;
        CloseButtonLayout.Apply(desk.Q<Button>("Close"), CloseButtonLayout.ReferenceScale(size) / scale);
        desk.style.scale = new Scale(new Vector3(scale, scale, 1));
    }

    void Update()
    {
        if (PauseMenu.Blocked) return;
        if (Input.GetKeyDown(KeyCode.Escape)) Close();
        else if (Input.GetKeyDown(KeyCode.LeftArrow)) PreviousPage();
        else if (Input.GetKeyDown(KeyCode.RightArrow)) NextPage();
    }

    void PreviousPage()
    {
        if (page == 0) return;
        page--;
        FillShelf();
    }

    void NextPage()
    {
        if ((page + 1) * PageSize >= games.Length) return;
        page++;
        FillShelf();
    }

    void FillShelf()
    {
        shelf.Clear();
        previous.style.display = next.style.display = games.Length > PageSize
            ? DisplayStyle.Flex : DisplayStyle.None;
        previous.SetEnabled(page > 0);
        next.SetEnabled((page + 1) * PageSize < games.Length);
        int start = page * PageSize;
        for (int i = start; i < Mathf.Min(start + PageSize, games.Length); i++)
        {
            int index = i;
            var cartridge = Cartridge(games[i]);
            cartridge.AddToClassList("interactable");
            cartridge.EnableInClassList("selected", index == selected);
            cartridge.clicked += () => Select(index, cartridge);
            shelf.Add(cartridge);
        }
    }

    static Button Cartridge(MiniGame game)
    {
        var cartridge = new Button();
        cartridge.AddToClassList("cartridge");
        var icon = game.cartridgeIcon ? game.cartridgeIcon : game.cover;
        var sticker = new Image { sprite = icon, scaleMode = ScaleMode.ScaleToFit };
        sticker.AddToClassList("sticker");
        cartridge.Add(sticker);
        var grip = new VisualElement();
        grip.AddToClassList("grip");
        cartridge.Add(grip);
        return cartridge;
    }

    void Select(int index, Button cartridge)
    {
        if (launching) return;
        CancelInsertion();
        FoxAudio.Play(FoxAudio.Cue.Latch);
        selected = index;
        foreach (var item in shelf.Children())
            item.EnableInClassList("selected", item == cartridge);
        Preview();
        insertion = StartCoroutine(Insert(desk.WorldToLocal(cartridge.worldBound.center)));
    }

    void Preview()
    {
        var game = games[selected];
        cover.sprite = game.cover;
        title.text = LocalizationHelper.GetLocalizedString("Main", "Minigames." + game.scene.SceneName);
    }

    IEnumerator Insert(Vector2 start)
    {
        moving = Cartridge(games[selected]);
        moving.pickingMode = PickingMode.Ignore;
        moving.style.position = Position.Absolute;
        desk.Add(moving);
        float begin = Time.unscaledTime;
        while (true)
        {
            float t = Mathf.SmoothStep(0, 1, (Time.unscaledTime - begin) / 0.34f);
            var center = Vector2.Lerp(start, new Vector2(836, 694), t);
            moving.style.left = center.x - 126;
            moving.style.top = center.y - 74;
            moving.style.scale = new Scale(new Vector3(1, 1 - t, 1));
            cover.style.opacity = 0.35f + 0.65f * t;
            if (t >= 1) break;
            yield return null;
        }
        moving.RemoveFromHierarchy();
        moving = null;
        insertion = null;
    }

    void CancelInsertion()
    {
        if (insertion != null) StopCoroutine(insertion);
        moving?.RemoveFromHierarchy();
        moving = null;
        insertion = null;
        if (cover != null) cover.style.opacity = 1;
    }

    void Close()
    {
        if (!launching) roomController.HideMinigameUI();
    }

    void Launch()
    {
        if (launching || games.Length == 0) return;
        string scene = games[selected].scene.SceneName;
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"Missing minigame scene: {scene}", this);
            return;
        }
        launching = true;
        PlayerPrefs.SetString(LastGame, scene);
        AsyncLoader.Instance.LoadLevel(scene);
    }
}
