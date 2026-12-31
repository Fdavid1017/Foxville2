using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public sealed class PawCursor : MonoBehaviour
{
    public const string InteractableUssClassName = "interactable";
    static readonly Vector2 pawHotspot = new(4, 3);
    static readonly Vector2 interactionHotspot = new(6, 3);
    static PawCursor instance;

    readonly List<RaycastResult> raycasts = new();
    UIDocument[] documents = Array.Empty<UIDocument>();
    EventSystem eventSystem;
    PointerEventData pointer;
    Texture2D idle, hover, pressed, pencil, displayed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        var host = new GameObject(nameof(PawCursor));
        DontDestroyOnLoad(host);
        instance = host.AddComponent<PawCursor>();
    }

    void Awake()
    {
        idle = Resources.Load<Texture2D>("PawCursor/Idle");
        hover = Resources.Load<Texture2D>("PawCursor/Hover");
        pressed = Resources.Load<Texture2D>("PawCursor/Pressed");
        Show(idle, pawHotspot);
        SceneManager.sceneLoaded += RefreshDocuments;
        SceneManager.sceneUnloaded += RefreshDocuments;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= RefreshDocuments;
        SceneManager.sceneUnloaded -= RefreshDocuments;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (pencil != null) Destroy(pencil);
        instance = null;
    }

    void OnApplicationFocus(bool focused)
    {
        if (focused) displayed = null;
    }

    void RefreshDocuments(Scene scene, LoadSceneMode mode) => RefreshDocuments(scene);

    void RefreshDocuments(Scene scene)
    {
        documents = FindObjectsByType<UIDocument>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Array.Sort(documents, (left, right) =>
        {
            float leftOrder = left.panelSettings != null ? left.panelSettings.sortingOrder : 0;
            float rightOrder = right.panelSettings != null ? right.panelSettings.sortingOrder : 0;
            return rightOrder.CompareTo(leftOrder);
        });
    }

    void LateUpdate()
    {
        if (Input.GetMouseButtonDown(0) && IsOverInteraction(Input.mousePosition))
            FoxAudio.Play(FoxAudio.Cue.Tap, .27f);

        if (pencil != null)
        {
            Show(pencil, new Vector2(1, pencil.height - 2));
            return;
        }

        UpdatePaw();
    }

    void UpdatePaw()
    {
        Texture2D texture = idle;
        if (Input.GetMouseButton(0)) texture = pressed;
        else if (IsOverInteraction(Input.mousePosition)) texture = hover;
        Show(texture, texture == idle ? pawHotspot : interactionHotspot);
    }

    bool IsOverInteraction(Vector2 position)
    {
        Vector2 panelPosition = new(position.x, Screen.height - position.y);
        if (EventSystem.current != null)
        {
            if (eventSystem != EventSystem.current || pointer == null)
            {
                eventSystem = EventSystem.current;
                pointer = new PointerEventData(eventSystem) { pointerId = -1 };
            }

            pointer.position = position;
            eventSystem.RaycastAll(pointer, raycasts);
            if (raycasts.Count > 0)
            {
                RaycastResult hit = raycasts[0];
                raycasts.Clear();
                if (hit.module is PanelRaycaster panelRaycaster)
                    return IsInteractive(Pick(panelRaycaster.panel, panelPosition));

                GameObject target = hit.gameObject;
                var selectable = target.GetComponentInParent<Selectable>();
                if (selectable != null) return selectable.isActiveAndEnabled && selectable.IsInteractable();

                var marker = target.GetComponentInParent<PawCursorTarget>();
                return (marker != null && marker.isActiveAndEnabled)
                    || ExecuteEvents.GetEventHandler<IPointerClickHandler>(target) != null
                    || ExecuteEvents.GetEventHandler<IDragHandler>(target) != null;
            }
        }

        foreach (var document in documents)
        {
            if (document == null || !document.isActiveAndEnabled) continue;
            var panel = document.rootVisualElement?.panel;
            var element = Pick(panel, panelPosition);
            if (element != null && element != panel.visualTree) return IsInteractive(element);
        }

        return false;
    }

    static VisualElement Pick(IPanel panel, Vector2 position)
    {
        return panel?.Pick(RuntimePanelUtils.ScreenToPanel(panel, position));
    }

    static bool IsInteractive(VisualElement element)
    {
        if (element == null || !element.enabledInHierarchy) return false;
        for (; element != null; element = element.parent)
        {
            if (element is UnityEngine.UIElements.Button || element.ClassListContains(InteractableUssClassName))
                return true;
        }

        return false;
    }

    void Show(Texture2D texture, Vector2 hotspot)
    {
        if (displayed == texture) return;
        Cursor.SetCursor(texture, hotspot, CursorMode.Auto);
        displayed = texture;
    }

    public static void SetPencil(Color32 color)
    {
        if (instance == null) return;
        Texture2D source = Resources.Load<Texture2D>("Workshop/Pencil");
        if (source == null || !source.isReadable) return;

        if (instance.pencil == null)
            instance.pencil = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);

        Color32[] pixels = source.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 pixel = pixels[i];
            pixel.r = (byte)(pixel.r * color.r / 255);
            pixel.g = (byte)(pixel.g * color.g / 255);
            pixel.b = (byte)(pixel.b * color.b / 255);
            pixels[i] = pixel;
        }

        instance.pencil.SetPixels32(pixels);
        instance.pencil.Apply();
        instance.displayed = null;
        instance.Show(instance.pencil, new Vector2(1, source.height - 2));
    }

    public static void ResetPencil()
    {
        if (instance == null || instance.pencil == null) return;
        var texture = instance.pencil;
        instance.pencil = null;
        instance.UpdatePaw();
        Destroy(texture);
    }
}
