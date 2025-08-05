using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Random = System.Random;

public class AsyncLoader : SingletonBehaviour<AsyncLoader>
{
    static readonly int[] AnimationClips = new[]
    {
        Animator.StringToHash("LookAround"),
        Animator.StringToHash("Idle"),
        Animator.StringToHash("Sleep"),
        Animator.StringToHash("Walk")
    };

    public GameObject loadingScreen;
    public Animator animator;
    public TextMeshProUGUI randomFactText;
    public float randomFactChangeInterval = 10f;
    public List<GameObject> objectsToDisable;

    public void LoadLevel(string levelName)
    {
        ChangeRandomFact();
        loadingScreen.SetActive(true);
        animator.SetTrigger(AnimationClips[new Random().Next(0, AnimationClips.Length)]);

        InvokeRepeating(nameof(ChangeRandomFact), randomFactChangeInterval, randomFactChangeInterval);
        StartCoroutine(LoadLevelAsync(levelName));
    }

    void ChangeRandomFact()
    {
        randomFactText.SetText(RandomFoxFacts.GetRandomFact());
    }

    IEnumerator LoadLevelAsync(string levelName)
    {
        objectsToDisable.ForEach(obj => { obj.SetActive(false); });

        var loadOperation = SceneManager.LoadSceneAsync(levelName);

        while (loadOperation is { isDone: false }) yield return null;
    }
}