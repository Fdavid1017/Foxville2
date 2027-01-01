using System;
using MainGame;
using SaintsField;
using UnityEngine;
using UnityEngine.Events;

public class PetStatsBase
{
    [ReadOnly]
    [SerializeField]
    [Range(0, 100)]
    protected float _cleanliness = 100;

    [ReadOnly]
    [SerializeField]
    [Range(0, 100)]
    protected float _fatigue = 100;

    [ReadOnly]
    [SerializeField]
    [HideInInspector]
    protected string _formatedMoney = "1000";

    [ReadOnly]
    [SerializeField]
    [Range(0, 100)]
    protected float _hunger = 100;

    [ReadOnly]
    [SerializeField]
    protected bool _isSick;

    [ReadOnly]
    [SerializeField]
    protected bool _isSleeping;

    [SerializeField]
    protected long _immuneUntilUtcTicks;

    [ReadOnly]
    [SerializeField]
    protected int _money = 1000;

    [ReadOnly]
    [SerializeField]
    [Range(0, 100)]
    protected float _mood = 100;

    public UnityEvent<PetStatsBase> onStatChanged = new();

    public float Hunger
    {
        get => _hunger;
        set
        {
            _hunger = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke(this);
        }
    }

    public float Mood
    {
        get => _mood;
        set
        {
            _mood = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke(this);
        }
    }

    public float Fatigue
    {
        get => _fatigue;
        set
        {
            _fatigue = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke(this);
        }
    }

    public float Cleanliness
    {
        get => _cleanliness;
        set
        {
            _cleanliness = Mathf.Clamp(value, 0, 100);
            onStatChanged?.Invoke(this);
        }
    }

    public int Money
    {
        get => _money;
        set
        {
            _money = value;
            SetFormatedMoney();
            onStatChanged?.Invoke(this);
        }
    }

    public bool IsSick
    {
        get => _isSick;
        set => _isSick = value;
    }

    public bool IsSleeping
    {
        get => _isSleeping;
        set => _isSleeping = value;
    }

    protected void SetFormatedMoney()
    {
        _formatedMoney = Money.ToPrintFormat();
    }

    public void UpdateByConsumable(ConsumableItem consumable)
    {
        _mood = Mathf.Clamp(_mood + consumable.MoodModifier, 0f, 100f);
        _hunger = Mathf.Clamp(_hunger + consumable.HungerModifier, 0f, 100f);
        _fatigue = Mathf.Clamp(_fatigue + consumable.FatigueModifier, 0f, 100f);
        _cleanliness = Mathf.Clamp(_cleanliness + ConsumableItem.CleanlinessIncrease, 0f, 100f);
        onStatChanged?.Invoke(this);
    }

    public static explicit operator PetStatsSaveWrapper(PetStatsBase petStatsBase)
    {
        return new PetStatsSaveWrapper
        {
            _mood = petStatsBase.Mood,
            _hunger = petStatsBase.Hunger,
            _fatigue = petStatsBase.Fatigue,
            _cleanliness = petStatsBase.Cleanliness,
            _money = petStatsBase.Money,
            _isSick = petStatsBase.IsSick,
            _isSleeping = petStatsBase.IsSleeping,
            _immuneUntilUtcTicks = petStatsBase._immuneUntilUtcTicks
        };
    }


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
        public long _immuneUntilUtcTicks;

        public static explicit operator PetStatsBase(PetStatsSaveWrapper wrapper)
        {
            return new PetStatsBase
            {
                _mood = wrapper._mood,
                _hunger = wrapper._hunger,
                _fatigue = wrapper._fatigue,
                _cleanliness = wrapper._cleanliness,
                _money = wrapper._money,
                _isSick = wrapper._isSick,
                _isSleeping = wrapper._isSleeping,
                _immuneUntilUtcTicks = wrapper._immuneUntilUtcTicks
            };
        }
    }
}
