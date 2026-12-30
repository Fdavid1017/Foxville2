using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.RoomControllers
{
    public class RoomChangeUIController : MonoBehaviour
    {
        public CameraController cameraController;

        Button previous;
        Button next;
        Label roomName;
        GameState gameState;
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
            previous = root.Q<Button>("PreviousRoomContolIcon");
            next = root.Q<Button>("NextRoomContolIcon");
            roomName = root.Q<Label>("CurrentRoom");
            previous.clicked += cameraController.MoveToPreviousRoom;
            next.clicked += cameraController.MoveToNextRoom;

            gameState = GameState.Instance;
            gameState.onStateChanged.AddListener(Refresh);
            Refresh();
        }

        void OnDisable()
        {
            if (gameState == null) return;

            gameState.onStateChanged.RemoveListener(Refresh);
            previous.clicked -= cameraController.MoveToPreviousRoom;
            next.clicked -= cameraController.MoveToNextRoom;
        }

        void Refresh()
        {
            roomName.text = gameState.CurrentRoom switch
            {
                Room.GamingRoom => "Gaming Room",
                Room.Kitchen => "Kitchen",
                Room.Bathroom => "Bathroom",
                Room.Bedroom => "Bedroom",
                _ => gameState.CurrentRoom.ToString()
            };
        }
    }
}
