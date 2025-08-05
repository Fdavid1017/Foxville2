using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class AsyncLoader : SingletonBehaviour<AsyncLoader>
{
    public GameObject loadingScreen;
    public TextMeshProUGUI randomFactText;
    public float randomFactChangeInterval = 10f;
    public List<GameObject> objectsToDisable;

    private void Start()
    {
        loadingScreen.SetActive(false);
    }

    public void LoadLevel(string name)
    {
        ChangeRandomFact();
        loadingScreen.SetActive(true);

        StartCoroutine(LoadLevelAsync(name));

        InvokeRepeating("ChangeRandomFact", randomFactChangeInterval, randomFactChangeInterval);
    }

    private void ChangeRandomFact()
    {
        randomFactText.SetText(RandomFoxFacts.GetRandomFact());
    }

    private IEnumerator LoadLevelAsync(string name)
    {
        objectsToDisable.ForEach(obj => { obj.SetActive(false); });

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(name);

        while (loadOperation is { isDone: false })
        {
            yield return null;
        }
    }
}