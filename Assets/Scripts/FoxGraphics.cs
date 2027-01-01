using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class FoxGraphics
{
    const string Prefix = "Graphics.";
    public static bool Effects { get; private set; }
    public static bool Shake { get; private set; }
    public static bool Counter { get; private set; }
    public static bool Sync => QualitySettings.vSyncCount > 0;
    public static int Limit => Application.targetFrameRate;
    public static Vector2Int Size { get; private set; }
    public static FullScreenMode Mode { get; private set; }
    public static event Action EffectsChanged;
    static UniversalAdditionalCameraData effectsCamera;

    public static Vector2Int[] Sizes => Screen.resolutions
        .Select(r => new Vector2Int(r.width, r.height))
        .Where(r => r.x >= 960 && r.y >= 540)
        .Append(new Vector2Int(1280, 720)).Append(Size).Distinct()
        .OrderBy(r => r.x).ThenBy(r => r.y).ToArray();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Load()
    {
        EffectsChanged = null;
        effectsCamera = null;
        Effects = PlayerPrefs.GetInt(Prefix + "Effects", 1) != 0;
        SceneManager.sceneLoaded -= BindEffectsCamera;
        SceneManager.sceneLoaded += BindEffectsCamera;
        Shake = PlayerPrefs.GetInt(Prefix + "Shake", 1) != 0;
        Counter = PlayerPrefs.GetInt(Prefix + "Counter") != 0;
        Size = new Vector2Int(Screen.width, Screen.height);
        Mode = Screen.fullScreenMode;
        if (PlayerPrefs.HasKey(Prefix + "Width"))
        {
            var size = new Vector2Int(PlayerPrefs.GetInt(Prefix + "Width"), PlayerPrefs.GetInt(Prefix + "Height"));
            if (Sizes.Contains(size)) Display(size, (FullScreenMode)PlayerPrefs.GetInt(Prefix + "Mode"));
        }
        if (PlayerPrefs.HasKey(Prefix + "Limit"))
            FrameRate(PlayerPrefs.GetInt(Prefix + "Limit"), PlayerPrefs.GetInt(Prefix + "Sync") != 0);
    }

    static void BindEffectsCamera(Scene scene, LoadSceneMode mode)
    {
        var camera = Camera.main;
        effectsCamera = null;
        if (camera != null && camera.TryGetComponent(out UniversalAdditionalCameraData data) &&
            data.renderPostProcessing)
            effectsCamera = data;
        ApplyCameraEffects();
    }

    static void ApplyCameraEffects()
    {
        if (effectsCamera != null)
            effectsCamera.renderPostProcessing = Effects;
    }

    public static void Display(Vector2Int size, FullScreenMode mode)
    {
        Size = size;
        Mode = mode;
        Screen.SetResolution(size.x, size.y, mode);
        PlayerPrefs.SetInt(Prefix + "Width", size.x);
        PlayerPrefs.SetInt(Prefix + "Height", size.y);
        PlayerPrefs.SetInt(Prefix + "Mode", (int)mode);
    }

    public static void FrameRate(int limit, bool sync)
    {
        QualitySettings.vSyncCount = sync ? 1 : 0;
        Application.targetFrameRate = sync ? -1 : limit;
        PlayerPrefs.SetInt(Prefix + "Limit", Limit);
        PlayerPrefs.SetInt(Prefix + "Sync", sync ? 1 : 0);
    }

    public static void ToggleEffects()
    {
        Effects = !Effects;
        PlayerPrefs.SetInt(Prefix + "Effects", Effects ? 1 : 0);
        PlayerPrefs.Save();
        ApplyCameraEffects();
        EffectsChanged?.Invoke();
    }

    public static void ToggleShake()
    {
        Shake = !Shake;
        PlayerPrefs.SetInt(Prefix + "Shake", Shake ? 1 : 0);
    }

    public static void ToggleCounter()
    {
        Counter = !Counter;
        PlayerPrefs.SetInt(Prefix + "Counter", Counter ? 1 : 0);
    }
}
