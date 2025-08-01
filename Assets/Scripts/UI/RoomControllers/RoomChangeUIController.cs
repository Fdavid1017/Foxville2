using MainGame;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.RoomControllers
{
    public class RoomChangeUIController : MonoBehaviour
    {
        public CameraController cameraController;

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;

            root.Q<VisualElement>("PreviousRoomContolIcon")
                .RegisterCallback((ClickEvent _) => { cameraController.MoveToPreviousRoom(); });
            root.Q<VisualElement>("NextRoomContolIcon")
                .RegisterCallback((ClickEvent _) => { cameraController.MoveToNextRoom(); });
        }
    }
}