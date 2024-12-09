using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PetController))]
class PetControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PetController petController = (PetController)target;

        // string loadedSaveTime = Application.isPlaying
        //     ? petController.PetStats.LoadedSaveTime.ToString("yyyy-MM-dd HH:mm:ss")
        //     : "-";
        // string previousSaveTime = Application.isPlaying
        //     ? petController.PetStats.PreviousSaveTime.ToString("yyyy-MM-dd HH:mm:ss")
        //     : "-";

        // GUILayout.Label($"Loaded save time: {loadedSaveTime}");
        // GUILayout.Label($"Previous save time: {previousSaveTime}");

        if (GUILayout.Button("Show stats in explorer"))
        {
            // OpenInExpolorer.OpenInFileBrowser(petController.PetStats.GetSaveLocation());
        }

        if (GUILayout.Button("Save stats"))
        {
            // petController.PetStats.Save();
        }
    }
}