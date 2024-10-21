using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetController : MonoBehaviour
{
    public PetStats PetStats = new PetStats();

    // Start is called before the first frame update
    void Start()
    {
        PetStats.Load();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PetStats.Save();
        }
    }
}
