using System;
using UnityEngine;

public class GamingRoomController : MonoBehaviour
{
    public GameObject minigameUI;
    public GameObject sharedUI;

    void Start()
    {
        HideMinigameUI();
    }

    public void ShowMinigameUI()
    {
        minigameUI.SetActive(true);
        sharedUI.SetActive(false);
    }

    public void HideMinigameUI()
    {
        minigameUI.SetActive(false);
        sharedUI.SetActive(true);
    }
}