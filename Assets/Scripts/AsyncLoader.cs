using System.Collections;
using System.Collections.Generic;
using MainGame;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AsyncLoader : SingletonBehaviour<AsyncLoader>
{
    const float MinimumVisibleSeconds = 1.0f;
    public GameObject loadingScreen;
    public TextMeshProUGUI randomFactText;
    public List<GameObject> objectsToDisable;

    [SerializeField] TextMeshProUGUI loadingLabel;

    [SerializeField] CanvasGroup[] paws = new CanvasGroup[3];
    [SerializeField] RawImage[] leaves = new RawImage[4];
    static AsyncLoader activeTransition;

    new void Awake()
    {
        if (Instance != null && Instance == activeTransition)
            Instance = this;
        else
            base.Awake();
    }

    public void LoadLevel(string levelName)
    {
        if (activeTransition != null)
            return;

        if (!Application.CanStreamedLevelBeLoaded(levelName))
        {
            Debug.LogError($"Scene is unavailable: {levelName}", this);
            return;
        }

        FoxAudio.Play(FoxAudio.Cue.Start);
        randomFactText.SetText(RandomFoxFacts.GetRandomFact());
        loadingLabel.SetText(LocalizationHelper.GetLocalizedString("Loading", "Loading.Status"));

        activeTransition = this;
        PauseMenu.HideForLoading();
        loadingScreen.SetActive(true);
        foreach (var target in objectsToDisable)
        {
            if (target != null)
                target.SetActive(false);
        }

        StartCoroutine(LoadLevelAsync(levelName));
    }

    IEnumerator LoadLevelAsync(string levelName)
    {
        yield return null;

        var operation = SceneManager.LoadSceneAsync(levelName);
        if (operation != null)
        {
            operation.allowSceneActivation = false;
            yield return new WaitForSecondsRealtime(MinimumVisibleSeconds);
            DontDestroyOnLoad(gameObject);
            operation.allowSceneActivation = true;
            yield return operation;

            if (SceneManager.GetActiveScene().name == SceneNames.MainScene)
            {
                var clothing = FindFirstObjectByType<ClothingManager>();
                while (clothing != null && !clothing.InitializationComplete)
                    yield return null;
            }

            Destroy(gameObject);
        }

        loadingScreen.SetActive(false);
        activeTransition = null;
    }

    void Update()
    {
        if (activeTransition != this)
            return;

        for (int i = 0; i < paws.Length; i++)
        {
            float wave = Mathf.Repeat(Time.unscaledTime * 1.15f - i * 0.18f, 1f);
            float brightness = Mathf.Pow(Mathf.Sin(wave * Mathf.PI), 3f);
            paws[i].alpha = Mathf.Lerp(0.42f, 1f, brightness);
            paws[i].transform.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.08f, brightness);
        }

        for (int i = 0; i < leaves.Length; i++)
        {
            float phase = Mathf.Repeat(Time.unscaledTime * 0.18f + i * 0.24f, 1f);
            float x = (i % 2 == 0 ? 0.13f : 0.76f) + phase * 0.14f;
            var rect = leaves[i].rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(x, 0.88f - phase * 0.58f);
            rect.localRotation = Quaternion.Euler(0f, 0f, 30f + Mathf.Sin(phase * 9f + i) * 55f);
            Color color = leaves[i].color;
            color.a = Mathf.Sin(phase * Mathf.PI) * 0.8f;
            leaves[i].color = color;
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
        if (activeTransition == this)
            activeTransition = null;
    }
}
