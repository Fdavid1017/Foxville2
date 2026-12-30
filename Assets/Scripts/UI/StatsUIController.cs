using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public class StatsUIController : MonoBehaviour
    {
        public CameraController cameraController;

        PetStatsBase stats;
        Button mood;
        Button hunger;
        Button energy;
        Button sickness;
        Label sicknessHelp;
        IVisualElementScheduledItem hideHelp;
        VisualElement moodFill;
        VisualElement hungerFill;
        VisualElement energyFill;
        Label money;
        Label moneyGain;
        VisualElement moneyIcon;
        IVisualElementScheduledItem moneyAnimation;
        IVisualElementScheduledItem hideGain;
        int targetMoney;
        int displayedMoney;
        bool started;

        void Start()
        {
            started = true;
            Bind();
        }

        void OnEnable()
        {
            if (started) Bind();
        }

        void Bind()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            mood = root.Q<Button>("Mood");
            hunger = root.Q<Button>("Hunger");
            energy = root.Q<Button>("Energy");
            sickness = root.Q<Button>("Sickness");
            sickness.style.backgroundImage = new StyleBackground(Resources.Load<Sprite>("Medicine/Health"));
            sicknessHelp = root.Q<Label>("SicknessHelp");
            sickness.clicked += ToggleHelp;
            moodFill = mood.Q("Fill");
            hungerFill = hunger.Q("Fill");
            energyFill = energy.Q("Fill");
            money = root.Q<Label>("Money");
            moneyGain = root.Q<Label>("MoneyGain");
            moneyIcon = root.Q("MoneyIcon");

            mood.clicked += GoToGamingRoom;
            hunger.clicked += GoToKitchen;
            energy.clicked += GoToBedroom;

            stats = PetController.Instance.PetStats;
            targetMoney = displayedMoney = stats.Money;
            money.text = displayedMoney.ToPrintFormat();
            Refresh(stats);
            stats.onStatChanged.AddListener(Refresh);
        }

        void OnDisable()
        {
            if (stats == null) return;

            stats.onStatChanged.RemoveListener(Refresh);
            stats = null;
            mood.clicked -= GoToGamingRoom;
            hunger.clicked -= GoToKitchen;
            energy.clicked -= GoToBedroom;
            sickness.clicked -= ToggleHelp;
            HideHelp();
            moneyAnimation?.Pause();
            hideGain?.Pause();
            ClearGain();
        }

        void GoToGamingRoom() => cameraController.MoveToRoom(Room.GamingRoom);
        void GoToKitchen() => cameraController.MoveToRoom(Room.Kitchen);
        void GoToBedroom() => cameraController.MoveToRoom(Room.Bedroom);

        void ToggleHelp()
        {
            if (hideHelp != null)
            {
                HideHelp();
                return;
            }

            sicknessHelp.text = LocalizationHelper.GetLocalizedString("Main", "Sickness.Help");
            sicknessHelp.style.display = DisplayStyle.Flex;
            hideHelp = sicknessHelp.schedule.Execute(HideHelp).StartingIn(6500);
        }

        void HideHelp()
        {
            hideHelp?.Pause();
            hideHelp = null;
            sicknessHelp.style.display = DisplayStyle.None;
        }

        void Update()
        {
            if (stats != null && stats.IsSleeping) SetStat(energy, energyFill, stats.Fatigue);
        }

        void Refresh(PetStatsBase values)
        {
            sickness.style.display = values.IsSick ? DisplayStyle.Flex : DisplayStyle.None;
            if (!values.IsSick) HideHelp();
            SetStat(mood, moodFill, values.Mood);
            SetStat(hunger, hungerFill, values.Hunger);
            SetStat(energy, energyFill, values.Fatigue);

            if (targetMoney == values.Money) return;

            var gain = (long)values.Money - targetMoney;
            targetMoney = values.Money;
            var startingMoney = displayedMoney;
            var startedAt = Time.unscaledTime;
            moneyAnimation?.Pause();
            moneyAnimation = money.schedule.Execute(() =>
            {
                var progress = Mathf.Clamp01((Time.unscaledTime - startedAt) / 0.25f);
                displayedMoney = progress >= 1f
                    ? targetMoney
                    : (int)(startingMoney + ((double)targetMoney - startingMoney) * progress);
                money.text = displayedMoney.ToPrintFormat();
                if (progress >= 1f) moneyAnimation.Pause();
            }).Every(16);

            hideGain?.Pause();
            if (gain > 0)
            {
                moneyGain.text = $"+{gain:N0}";
                moneyGain.AddToClassList("pop");
                moneyIcon.AddToClassList("pop");
                hideGain = moneyGain.schedule.Execute(ClearGain).StartingIn(800);
            }
            else
            {
                ClearGain();
            }
        }

        void ClearGain()
        {
            moneyGain.RemoveFromClassList("pop");
            moneyIcon.RemoveFromClassList("pop");
        }

        static void SetStat(Button button, VisualElement fill, float value)
        {
            fill.style.width = Length.Percent(Mathf.Clamp(value, 0, 100));
            SetStatIconState(button, value);
        }

        internal static void SetStatIconState(VisualElement element, float value)
        {
            element.EnableInClassList("low", value < 33);
            element.EnableInClassList("middle", value >= 33 && value < 66);
            element.EnableInClassList("high", value >= 66);
        }
    }
}
