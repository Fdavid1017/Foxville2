
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PetController))]
class PetControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        if (GUILayout.Button("Show stats in explorer"))
        {
            OpenInExpolorer.OpenInFileBrowser($"{Application.persistentDataPath}/{PetStats.SAVE_NAME}");
        }
    }
}
