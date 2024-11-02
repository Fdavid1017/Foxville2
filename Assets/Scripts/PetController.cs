using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class PetController : MonoBehaviour
{
    public PetStats PetStats = new PetStats();

    private Animator animator;

    private void Awake()
    {
        PetStats.Load();
        PetStats.onStatChanged.AddListener(PetStats.Save);
    }

    private void Start()
    {
        this.animator = this.GetComponent<Animator>();

        StartCoroutine(PlayRandomHiAnimation());
    }

    private void Update()
    {
//        throw new NotImplementedException();
    }

    private void OnDisable()
    {
        PetStats.Save();
    }

    private IEnumerator PlayRandomHiAnimation()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0f, 180f));

            animator.SetTrigger("HiAnimation");
        }
    }
}