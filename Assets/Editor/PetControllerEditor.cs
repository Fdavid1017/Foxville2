using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PetController))]
class PetControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PetController petController = (PetController)target;

        if (GUILayout.Button("Show stats in explorer"))
        {
            OpenInExpolorer.OpenInFileBrowser(petController.PetStats.GetSaveLocation());
        }
        
        if (GUILayout.Button("Save stats"))
        {
           petController.PetStats.Save();
        }
    }
}