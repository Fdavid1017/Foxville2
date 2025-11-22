using System;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PixelProgressBarController : MonoBehaviour
{
    const byte PROGRESS_BLOCKS_SIZE = 10;

    [SerializeField]
    TMP_InputField inputField;

    [Min(0)]
    [SerializeField]
    int minValue = 0;

    [Min(1)]
    [SerializeField]
    int maxValue = 100;

    [SerializeField]
    int defaultValue = 0;

    [SerializeField]
    RectTransform[] progressBlocks = new RectTransform[PROGRESS_BLOCKS_SIZE];

    [SerializeField]
    Button leftChevronButton;

    [SerializeField]
    Button rightChevronButton;

    public UnityEvent<int> onValueChanged;

    int _value;
    float _progressBlockHeight = 0;

    public int Value
    {
        get => _value;
        set
        {
            if (minValue >= maxValue) throw new ArgumentException("Invalid min and max value setup!");

            _value = Mathf.Clamp(value, minValue, maxValue);
            inputField.SetTextWithoutNotify(_value.ToString());

            SetProgressBar();
            SetupChevrons();

            onValueChanged?.Invoke(Value);
        }
    }

    void Awake()
    {
        ValidateSetup();

        inputField.onSubmit.AddListener(SetValue);
        inputField.onDeselect.AddListener(SetValue);

        // Because the block is rotated by 90 degree
        _progressBlockHeight = progressBlocks[0].rect.width;

        leftChevronButton.onClick.AddListener(() => Value--);
        rightChevronButton.onClick.AddListener(() => Value++);

        Value = defaultValue;
    }

    void SetValue(string text)
    {
        Value = int.Parse(text);
    }

    void ValidateSetup()
    {
        if (progressBlocks.Length != PROGRESS_BLOCKS_SIZE || progressBlocks.Any(x => x == null))
            throw new ArgumentException(nameof(progressBlocks));
    }

    (int blockIndex, float innerPercent) GetProgressBlockData(int minValue, int maxValue, int value)
    {
        // Skála normalizálása 0–1 közé
        float t = Mathf.InverseLerp(minValue, maxValue, value);

        // Melyik blokk?
        int blockIndex = Mathf.Clamp(Mathf.FloorToInt(t * PROGRESS_BLOCKS_SIZE), 0, PROGRESS_BLOCKS_SIZE - 1);

        // Blokkon belüli relatív pozíció
        float blockSize = 1f / PROGRESS_BLOCKS_SIZE;
        float blockStart = blockIndex * blockSize;
        float innerT = (t - blockStart) / blockSize;

        return (blockIndex, Mathf.Clamp01(innerT));
    }

    void SetProgressBar()
    {
        if (_value == minValue)
        {
            foreach (RectTransform pb in progressBlocks)
            {
                pb.sizeDelta = new Vector2(0, pb.rect.height);
            }

            return;
        }

        if (_value == maxValue)
        {
            foreach (RectTransform pb in progressBlocks)
            {
                pb.sizeDelta = new Vector2(_progressBlockHeight, pb.rect.height);
            }

            return;
        }

        var progressBlockData = GetProgressBlockData(minValue, maxValue, Value);

        for (int i = 0; i < PROGRESS_BLOCKS_SIZE; i++)
        {
            float height = i > progressBlockData.blockIndex ? 0f : _progressBlockHeight;
            progressBlocks[i].sizeDelta = new Vector2(height, progressBlocks[i].rect.height);
        }

        RectTransform currentBlock = progressBlocks[progressBlockData.blockIndex];
        currentBlock.sizeDelta =
            new Vector2(_progressBlockHeight * progressBlockData.innerPercent, currentBlock.rect.height);
    }

    void SetupChevrons()
    {
        leftChevronButton.interactable = Value > minValue;
        rightChevronButton.interactable = Value < maxValue;
    }

    public void OnBlockClick(float percent)
    {
        Value = Mathf.RoundToInt(maxValue * percent);
    }
}