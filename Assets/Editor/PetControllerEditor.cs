using UnityEditor;
using UnityEngine;

namespace MainGame
{
    [CustomEditor(typeof(PetController))]
    class PetControllerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            PetController petController = (PetController)target;

            string loadedSaveTime = Application.isPlaying
                ? petController.LoadTime.ToString("yyyy-MM-dd HH:mm:ss")
                : "-";
            string previousSaveTime = Application.isPlaying
                ? petController.SaveTime.ToString("yyyy-MM-dd HH:mm:ss")
                : "-";

            GUILayout.Label($"Loaded save time: {loadedSaveTime}");
            GUILayout.Label($"Previous save time: {previousSaveTime}");

            if (GUILayout.Button("Show stats in explorer"))
            {
                OpenInExpolorer.OpenInFileBrowser(PetStats.GetSaveLocation());
            }
        }
    }
}