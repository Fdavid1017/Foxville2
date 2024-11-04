using UnityEngine;
using UnityEngine.UIElements;

public class StatsUIController : MonoBehaviour
{
    public PetController petController;
    public CameraController cameraController;

    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;
        root.Q<ProgressBar>("MoodPB").dataSource = petController.PetStats;
        root.Q<ProgressBar>("HungerPB").dataSource = petController.PetStats;
        root.Q<ProgressBar>("FatiguePB").dataSource = petController.PetStats;
        root.Q<Label>("Text").dataSource = petController.PetStats;

        root.Q<VisualElement>("MoodIcon")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { cameraController.MoveToRoom(Room.GamingRoom); });
        root.Q<VisualElement>("HungerIcon")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { cameraController.MoveToRoom(Room.Kitchen); });
        root.Q<VisualElement>("FatigueIcon")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { cameraController.MoveToRoom(Room.Bedroom); });
    }
}