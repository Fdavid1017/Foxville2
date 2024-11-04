using UnityEngine;
using UnityEngine.UIElements;

public class StatsUIController : MonoBehaviour
{
    public PetController petController;

    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;
        root.Q<ProgressBar>("MoodPB").dataSource = petController.PetStats;
        root.Q<ProgressBar>("HungerPB").dataSource = petController.PetStats;
        root.Q<ProgressBar>("FatiguePB").dataSource = petController.PetStats;
        root.Q<Label>("Text").dataSource = petController.PetStats;
    }
}