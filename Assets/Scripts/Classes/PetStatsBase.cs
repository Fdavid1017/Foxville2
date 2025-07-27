using System;
using MainGame;
using UnityEngine;
using UnityEngine.Events;

public class PetStatsBase
{
    public UnityEvent<PetStatsBase> onStatChanged = new UnityEvent<PetStatsBase>();

    [SerializeField]
    [Range(0, 100)]
    protected float _hunger = 100;

    public float Hunger
    {
        get => this._hunger;
        set
        {
            this._hunger = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke(this);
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
            onStatChanged?.Invoke(this);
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
            onStatChanged?.Invoke(this);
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
            onStatChanged?.Invoke(this);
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
            onStatChanged?.Invoke(this);
        }
    }

    protected void SetFormatedMoney()
    {
        _formatedMoney = this.Money.ToPrintFormat();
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

    public void UpdateByConsumable(ConsumableItem consumable)
    {
        _mood += consumable.MoodModifier;
        _hunger += consumable.HungerModifier;
        _fatigue += consumable.FatigueModifier;
        _cleanliness += ConsumableItem.CLEANLINESS_INCREASE;
        onStatChanged?.Invoke(this);
    }

    public static explicit operator PetStatsSaveWrapper(PetStatsBase petStatsBase) => new PetStatsSaveWrapper()
    {
        _mood = petStatsBase.Mood,
        _hunger = petStatsBase.Hunger,
        _fatigue = petStatsBase.Fatigue,
        _cleanliness = petStatsBase.Cleanliness,
        _money = petStatsBase.Money,
        _isSick = petStatsBase.IsSick,
        _isSleeping = petStatsBase.IsSleeping
    };


    [Serializable]
    public class PetStatsSaveWrapper : SaveableItem
    {
        public float _mood;
        public float _hunger;
        public float _fatigue;
        public float _cleanliness;
        public int _money;
        public bool _isSick;
        public bool _isSleeping;
        
        public static explicit operator PetStatsBase(PetStatsSaveWrapper wrapper) => new PetStatsBase()
        {
            _mood = wrapper._mood,
            _hunger = wrapper._hunger,
            _fatigue = wrapper._fatigue,
            _cleanliness = wrapper._cleanliness,
            _money = wrapper._money,
            _isSick = wrapper._isSick,
            _isSleeping = wrapper._isSleeping
        };
    }
}