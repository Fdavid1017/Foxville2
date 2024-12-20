using UnityEngine;
using UnityEngine.UIElements;
using MainGame;

namespace UI.RoomControllers
{
    public class RoomChangeUIController : MonoBehaviour
    {
        public CameraController cameraController;

        void Start()
        {
            var root = gameObject.GetComponent<UIDocument>().rootVisualElement;

            root.Q<VisualElement>("PreviousRoomContolIcon")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { cameraController.MoveToPreviousRoom(); });
            root.Q<VisualElement>("NextRoomContolIcon")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { cameraController.MoveToNextRoom(); });
        }
    }
}