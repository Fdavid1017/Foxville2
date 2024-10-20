using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PetStats
{
    [SerializeField]
    private float _hunger = 100;
    public float Hunger
    {
        get => this._hunger;
        set { this._hunger = value; }
    }

    [SerializeField]
    private float _mood = 100;
    public float Mood
    {
        get => this._mood;
        set { this._mood = value; }
    }

    [SerializeField]
    private float _fatigue = 100;
    public float Fatigue
    {
        get => this._fatigue;
        set { this._fatigue = value; }
    }

    [SerializeField]
    private float _cleanliness = 100;
    public float Cleanliness
    {
        get => this._cleanliness;
        set { this._cleanliness = value; }
    }
}
