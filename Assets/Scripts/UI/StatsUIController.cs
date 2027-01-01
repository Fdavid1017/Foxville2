using System.Collections.Generic;
using MainGame;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace UI
{
    public class StatsUIController : MonoBehaviour
    {
        const float MoneyDuration = 1.5f;
        const float CoinDuration = .85f;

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
        VisualElement root;
        Label money;
        Label moneyGain;
        VisualElement moneyIcon;
        readonly List<VisualElement> coins = new();
        int targetMoney;
        int displayedMoney;
        int animationStart;
        float animationTime;
        bool animating;
        bool started;
        bool checkReward;
        bool deferred;
        int deferredFrom;
        float gainUntil;
        readonly Queue<string> recentChanges = new();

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
            root = GetComponent<UIDocument>().rootVisualElement;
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
            animating = deferred = false;
            checkReward = SceneManager.GetActiveScene().name == SceneNames.MainScene;
            ClearGain();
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
            RemoveCoins();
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

        bool PanelReady()
        {
            if (moneyIcon == null || moneyIcon.panel == null ||
                moneyIcon.worldBound.width <= 0 || moneyIcon.worldBound.height <= 0 ||
                moneyIcon.resolvedStyle.visibility != Visibility.Visible) return false;

            for (var element = moneyIcon; element != null; element = element.parent)
                if (element.resolvedStyle.display == DisplayStyle.None) return false;
            return true;
        }

        void Update()
        {
            if (stats == null) return;
            if (stats.IsSleeping) SetStat(energy, energyFill, stats.Fatigue);

            if ((checkReward || deferred) && PanelReady())
            {
                if (checkReward)
                {
                    checkReward = false;
                    if (MoneyFeedback.TryConsumeReward(stats.Money, out int before) && !deferred)
                    {
                        displayedMoney = before;
                        money.text = before.ToPrintFormat();
                        BeginMoney(before, stats.Money);
                    }
                }
                if (deferred)
                {
                    deferred = false;
                    BeginMoney(deferredFrom, targetMoney);
                }
            }

            if (animating)
            {
                float progress = Mathf.Clamp01((Time.unscaledTime - animationTime) / MoneyDuration);
                displayedMoney = MoneyFeedback.BalanceAt(animationStart, targetMoney, progress);
                money.text = displayedMoney.ToPrintFormat();
                if (progress >= 1) animating = false;
            }
            if (gainUntil > 0 && Time.unscaledTime >= gainUntil) ClearGain();
            UpdateCoins();
        }

        void Refresh(PetStatsBase values)
        {
            sickness.style.display = values.IsSick ? DisplayStyle.Flex : DisplayStyle.None;
            if (!values.IsSick) HideHelp();
            SetStat(mood, moodFill, values.Mood);
            SetStat(hunger, hungerFill, values.Hunger);
            SetStat(energy, energyFill, values.Fatigue);

            if (targetMoney == values.Money) return;
            int previous = targetMoney;
            targetMoney = values.Money;
            if (MoneyFeedback.IsShopTransaction(previous, targetMoney))
            {
                animating = deferred = false;
                displayedMoney = targetMoney;
                money.text = displayedMoney.ToPrintFormat();
                ClearGain();
                RemoveCoins();
                return;
            }
            if (!PanelReady())
            {
                if (!deferred) deferredFrom = previous;
                deferred = true;
                animating = false;
                return;
            }
            BeginMoney(previous, targetMoney);
        }

        void BeginMoney(int before, int after)
        {
            long delta = (long)after - before;
            if (delta == 0) return;
            animationStart = displayedMoney;
            animationTime = Time.unscaledTime;
            animating = true;
            if (recentChanges.Count == 3) recentChanges.Dequeue();
            recentChanges.Enqueue((delta > 0 ? "+" : "−") + System.Math.Abs(delta).ToString("N0",
                System.Globalization.CultureInfo.GetCultureInfo("hu-HU")));
            moneyGain.text = string.Join("   ", recentChanges);
            moneyGain.EnableInClassList("expense", delta < 0);
            moneyGain.AddToClassList("pop");
            moneyIcon.AddToClassList("pop");
            gainUntil = Time.unscaledTime + MoneyDuration + .35f;
            FoxAudio.Play(FoxAudio.Cue.Coin, .55f, .08f);
            RemoveCoins();
            if (delta > 0) SpawnCoins();
        }

        void SpawnCoins()
        {
            var mouse = (Vector2)Input.mousePosition;
            Vector2 start = Input.mousePresent && mouse.x >= 0 && mouse.y >= 0 &&
                mouse.x < Screen.width && mouse.y < Screen.height
                ? RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(mouse.x, Screen.height - mouse.y))
                : root.worldBound.center;
            for (int i = 0; i < 4; i++)
            {
                var coin = new VisualElement { pickingMode = PickingMode.Ignore, userData = start };
                coin.AddToClassList("flying-coin");
                root.Add(coin);
                coins.Add(coin);
            }
            UpdateCoins();
        }

        void UpdateCoins()
        {
            if (coins.Count == 0) return;
            Vector2 end = root.WorldToLocal(moneyIcon.worldBound.center);
            for (int i = 0; i < coins.Count; i++)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - animationTime - i * .12f) / CoinDuration);
                var coin = coins[i];
                Vector2 start = root.WorldToLocal((Vector2)coin.userData);
                Vector2 pos = Vector2.Lerp(start, end, t * t * (3 - 2 * t));
                pos.y -= Mathf.Sin(t * Mathf.PI) * (65 + i * 13);
                coin.style.left = pos.x - 16;
                coin.style.top = pos.y - 16;
                coin.style.opacity = t >= 1 ? 0 : 1;
                coin.style.scale = new Scale(new Vector3(1 + .12f * Mathf.Sin(t * 12), 1, 1));
            }
            if (Time.unscaledTime - animationTime > CoinDuration + .4f) RemoveCoins();
        }

        void RemoveCoins()
        {
            foreach (var coin in coins) coin.RemoveFromHierarchy();
            coins.Clear();
        }

        void ClearGain()
        {
            recentChanges.Clear();
            gainUntil = 0;
            moneyGain?.RemoveFromClassList("pop");
            moneyIcon?.RemoveFromClassList("pop");
        }

        static void SetStat(Button button, VisualElement fill, float value)
        {
            if (fill != null) fill.style.width = Length.Percent(Mathf.Clamp(value, 0, 100));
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
