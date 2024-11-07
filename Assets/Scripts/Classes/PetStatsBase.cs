using System;
using UnityEngine;
using UnityEngine.Events;

public class PetStatsBase
{
    public UnityEvent onStatChanged;


    [SerializeField]
    [Range(0, 100)]
    protected float _hunger = 100;

    public float Hunger
    {
        get => this._hunger;
        set
        {
            this._hunger = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    protected float _mood = 100;

    public float Mood
    {
        get => this._mood;
        set
        {
            this._mood = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    protected float _fatigue = 100;

    public float Fatigue
    {
        get => this._fatigue;
        set
        {
            this._fatigue = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    [Range(0, 100)]
    protected float _cleanliness = 100;

    public float Cleanliness
    {
        get => this._cleanliness;
        set
        {
            this._cleanliness = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke();
        }
    }

    [SerializeField]
    protected int _money = 1000;

    [SerializeField]
    [HideInInspector]
    protected string _formatedMoney = "1000";

    public int Money
    {
        get => this._money;
        set
        {
            this._money = value;
            this.SetFormatedMoney();
            onStatChanged?.Invoke();
        }
    }

    protected void SetFormatedMoney()
    {
        _formatedMoney = this.Money.ToString("N0", new System.Globalization.CultureInfo("hu-HU"));
    }

    [SerializeField]
    protected bool _isSick = false;

    public bool IsSick
    {
        get => this._isSick;
        set { this._isSick = value; }
    }

    [SerializeField]
    protected bool _isSleeping = false;

    public bool IsSleeping
    {
        get => this._isSleeping;
        set { this._isSleeping = value; }
    }

    public static explicit operator PetStatsSaveWrapper(PetStatsBase petStatsBase)
    {
        var petStatsSaveWrapper = new PetStatsSaveWrapper();
        petStatsSaveWrapper._mood = petStatsBase.Mood;
        petStatsSaveWrapper._hunger = petStatsBase.Hunger;
        petStatsSaveWrapper._fatigue = petStatsBase.Fatigue;
        petStatsSaveWrapper._cleanliness = petStatsBase.Cleanliness;
        petStatsSaveWrapper._money = petStatsBase.Money;
        petStatsSaveWrapper._isSick = petStatsBase.IsSick;
        petStatsSaveWrapper._isSleeping = petStatsBase.IsSleeping;

        return petStatsSaveWrapper;
    }


    [Serializable]
    public class PetStatsSaveWrapper
    {
        public float _mood;
        public float _hunger;
        public float _fatigue;
        public float _cleanliness;
        public int _money;
        public bool _isSick;
        public bool _isSleeping;

        public static explicit operator PetStatsBase(PetStatsSaveWrapper petStatsSaveWrapper)
        {
            var petStatsBase = new PetStatsBase();

            petStatsBase._mood = petStatsSaveWrapper._mood;
            petStatsBase._hunger = petStatsSaveWrapper._hunger;
            petStatsBase._fatigue = petStatsSaveWrapper._fatigue;
            petStatsBase._cleanliness = petStatsSaveWrapper._cleanliness;
            petStatsBase._money = petStatsSaveWrapper._money;
            petStatsBase._isSick = petStatsSaveWrapper._isSick;
            petStatsBase._isSleeping = petStatsSaveWrapper._isSleeping;

            return petStatsBase;
        }
    }
}