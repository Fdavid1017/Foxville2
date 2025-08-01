using System.Linq;
using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI
{
    public class StatsUIController : MonoBehaviour
    {
        public CameraController cameraController;

        public Sprite selectedIconSprite;
        public Sprite unSelectedIconSprite;
        VisualElement bedroomIconBg;

        VisualElement gamingRoomIconBg;
        VisualElement kitchenIconBg;

        void Awake()
        {
            GameState.Instance.onStateChanged.AddListener(OnCurrentRoomChanged);
        }

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;
            root.Q<ProgressBar>("MoodPB").dataSource = PetController.Instance.PetStats;
            root.Q<ProgressBar>("HungerPB").dataSource = PetController.Instance.PetStats;
            root.Q<ProgressBar>("FatiguePB").dataSource = PetController.Instance.PetStats;
            root.Q<Label>("Text").dataSource = PetController.Instance.PetStats;

            root.Q<VisualElement>("MoodIcon")
                .RegisterCallback((ClickEvent _) => { cameraController.MoveToRoom(Room.GamingRoom); });
            root.Q<VisualElement>("HungerIcon")
                .RegisterCallback((ClickEvent _) => { cameraController.MoveToRoom(Room.Kitchen); });
            root.Q<VisualElement>("FatigueIcon")
                .RegisterCallback((ClickEvent _) => { cameraController.MoveToRoom(Room.Bedroom); });


            gamingRoomIconBg = root.Q<VisualElement>("MoodIcon");
            kitchenIconBg = root.Q<VisualElement>("HungerIcon");
            bedroomIconBg = root.Q<VisualElement>("FatigueIcon");

            OnCurrentRoomChanged();
        }

        void OnCurrentRoomChanged()
        {
            var roomIcons = new[] { gamingRoomIconBg, kitchenIconBg, bedroomIconBg };

            if (roomIcons.Any(x => x == null)) return;

            foreach (var icon in roomIcons) icon.style.backgroundImage = new StyleBackground(unSelectedIconSprite);

            switch (GameState.Instance.CurrentRoom)
            {
                case Room.GamingRoom:
                    gamingRoomIconBg.style.backgroundImage = new StyleBackground(selectedIconSprite);
                    break;
                case Room.Kitchen:
                    kitchenIconBg.style.backgroundImage = new StyleBackground(selectedIconSprite);
                    break;
                case Room.Bedroom:
                    bedroomIconBg.style.backgroundImage = new StyleBackground(selectedIconSprite);
                    break;
            }
        }
    }
}