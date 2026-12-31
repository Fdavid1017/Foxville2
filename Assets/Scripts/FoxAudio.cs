using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class FoxAudio : MonoBehaviour
{
    public enum Cue
    {
        Tap, Place, Mark, Paint, Jump, Bounce, Spring, Wrong, Switch, Bubble,
        Win, Lose, Draw, Coin, Point, Love, Sleep, Wake, Start, Cure,
        Whoosh, Flap, Cloth, Scrub, Land, Hit, Shatter, Boost, Splash, Slide, Horn, Latch
    }

    static FoxAudio instance;
    readonly Dictionary<Cue, AudioClip> clips = new();
    readonly Dictionary<Cue, float> ready = new();
    static readonly System.Random pitchRandom = new();
    readonly AudioSource[] effects = new AudioSource[10];
    AudioSource music, previous, water;
    float duckUntil, level, fadingLevel;
    public static float Music { get; private set; }
    public static float Effects { get; private set; }

    public static void SetVolume(bool isMusic, float value)
    {
        value = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(isMusic ? "Audio.Music" : "Audio.Effects", value);
        if (isMusic) Music = value;
        else Effects = value;
        instance.ApplyVolume();
    }

    void ApplyVolume()
    {
        music.volume = level * Music;
        previous.volume = fadingLevel * Music;
        water.volume = .35f * Effects;
        foreach (var voice in effects)
            if (voice != null) voice.volume = Effects;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Initialize()
    {
        var host = new GameObject(nameof(FoxAudio));
        DontDestroyOnLoad(host);
        instance = host.AddComponent<FoxAudio>();
    }

    AudioSource Source(bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        return source;
    }

    void Awake()
    {
        music = Source(true);
        previous = Source(true);
        water = Source(true);
        Music = PlayerPrefs.GetFloat("Audio.Music", 1);
        Effects = PlayerPrefs.GetFloat("Audio.Effects", 1);
        ApplyVolume();
        SceneManager.sceneLoaded += OnLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        if (instance == this) instance = null;
    }

    void OnLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        water.Stop();
        duckUntil = 0;
        var track = Resources.Load<AudioClip>("Audio/" + scene.name);
        if (music.clip == track) return;
        (previous, music) = (music, previous);
        music.Stop();
        music.clip = track;
        fadingLevel = level;
        level = 0;
        ApplyVolume();
        if (track != null) music.Play();
    }

    void Update()
    {
        float step = Time.unscaledDeltaTime * .55f;
        level = Mathf.MoveTowards(level, Time.unscaledTime < duckUntil ? .14f : .32f, step);
        fadingLevel = Mathf.MoveTowards(fadingLevel, 0, step);
        music.volume = level * Music;
        previous.volume = fadingLevel * Music;
        if (previous.clip == null || fadingLevel > 0) return;
        previous.Stop();
        previous.clip = null;
    }

    public static void TapWater(bool running)
    {
        if (instance == null) return;
        var source = instance.water;
        if (!running) source.Stop();
        else
        {
            if (source.clip == null) source.clip = Resources.Load<AudioClip>("Audio/Water");
            source.pitch = RandomPitch(.04f);
            if (source.clip != null) source.Play();
        }
    }

    internal static float RandomPitch(float spread = .07f) =>
        1f + ((float)pitchRandom.NextDouble() * 2f - 1f) * spread;

    AudioSource FreeVoice()
    {
        for (int i = 0; i < effects.Length; i++)
        {
            if (effects[i] == null) effects[i] = Source(false);
            if (!effects[i].isPlaying) return effects[i];
        }
        return null;
    }

    public static void Play(Cue cue, float gain = .55f, float interval = .055f)
    {
        if (instance == null) return;
        float now = Time.unscaledTime;
        if (instance.ready.TryGetValue(cue, out float next) && now < next) return;
        instance.ready[cue] = now + interval;
        if (!instance.clips.TryGetValue(cue, out var clip))
        {
            clip = Resources.Load<AudioClip>("Audio/" + cue);
            instance.clips[cue] = clip;
        }
        if (clip == null) return;
        var voice = instance.FreeVoice();
        if (voice == null) return;
        bool result = cue is Cue.Win or Cue.Lose or Cue.Draw;
        if (result) instance.duckUntil = now + clip.length;
        voice.volume = Effects;
        voice.pitch = result ? 1f : RandomPitch();
        voice.PlayOneShot(clip, gain);
    }
}
