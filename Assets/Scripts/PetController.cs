using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PetController : MonoBehaviour
{
    public PetStats PetStats = new PetStats();

    private void Awake()
    {
        PetStats.Load();
        PetStats.onStatChanged.AddListener(PetStats.Save);
    }

    void OnDisable()
    {
        PetStats.Save();
    }
}