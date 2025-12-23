using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(Snapshot))]
public class SnapshotEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Export", EditorStyles.boldLabel);

        if (GUILayout.Button("Save as PNG"))
        {
            Snapshot snap = (Snapshot)target;

            string path = EditorUtility.SaveFilePanel(
                "Save Snapshot",
                Application.dataPath,
                "ui_snapshot",
                "png"
            );

            if (!string.IsNullOrEmpty(path))
            {
                snap.SavePNG(path);
            }
        }
    }
}