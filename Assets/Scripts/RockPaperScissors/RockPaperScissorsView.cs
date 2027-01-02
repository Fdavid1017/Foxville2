using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed partial class RockPaperScissorsGame
{
    static readonly Color32 Ink = new(43, 16, 55, 255);
    static readonly Color32 Gold = new(255, 215, 83, 255);
    static readonly Color32 Coral = new(255, 83, 91, 255);
    static readonly Color32 Mint = new(73, 244, 202, 255);
    static readonly Color32 Cream = new(255, 248, 215, 255);

    [SerializeField] GameObject selection, arena, versus, parcel, sparks, result;
    [SerializeField] RectTransform stage, vs;
    [SerializeField] Image portrait;
    [SerializeField] Text caption, headline, payout;
    [SerializeField] Image[] cards, actors, closeups, bits;
    [SerializeField] RectTransform[] hp;
    [SerializeField] Text[] labels;

    [SerializeField] Text chooseFighter, playerLabel, cpuLabel, arenaVersus, introVersusShadow, introVersus;
    [SerializeField] Text rematchLabel, exitLabel;
    [SerializeField] Button rematchButton, exitButton;

    void Awake() => selection.transform.parent.gameObject.SetActive(false);

    void BindUI()
    {
        chooseFighter.text = Local("ChooseFighter");
        playerLabel.text = Local("Player");
        cpuLabel.text = Local("CPU");
        arenaVersus.text = introVersusShadow.text = introVersus.text = Local("VS");
        rematchLabel.text = Local("Rematch");
        exitLabel.text = Local("Exit");
        rematchButton.onClick.AddListener(Select);
        exitButton.onClick.AddListener(Exit);

        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            cards[i].GetComponent<Button>().onClick.AddListener(() => Choose(index));
            var trigger = cards[i].GetComponent<EventTrigger>();
            var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            enter.callback.AddListener(_ => Preview(index));
            trigger.triggers.Add(enter);
            var select = new EventTrigger.Entry { eventID = EventTriggerType.Select };
            select.callback.AddListener(_ => Preview(index));
            trigger.triggers.Add(select);
        }

        selection.transform.parent.gameObject.SetActive(true);
    }

    void Burst(float x, float t, bool confetti)
    {
        for (int i = 0; i < bits.Length; i++)
        {
            float angle = i * 2.4f;
            float radius = Mathf.Sqrt(t) * (150 + i % 5 * 40);
            float fall = confetti ? t * t * 490 - t * 240 : 0;
            var bit = bits[i];
            bit.color = confetti ? (i % 3 == 0 ? Mint : Cream) : (i % 2 == 0 ? Gold : Cream);
            float scale = confetti ? 1 - t * t : Mathf.Max(0, 1 - t * 2);
            Pose(bit, x + Mathf.Cos(angle) * radius, -60 + Mathf.Sin(angle) * radius - fall,
                angle * Mathf.Rad2Deg + (confetti ? t * 540 : 0), scale * (confetti ? 2 : 5), scale);
        }
    }
}
