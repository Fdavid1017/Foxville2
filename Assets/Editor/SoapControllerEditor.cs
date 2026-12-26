using MainGame;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SoapController))]
public class SoapControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var bath = (SoapController)target;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Bath preview (Play Mode)", EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!Application.isPlaying || bath.bathroomController == null ||
                                            !bath.bathroomController.InBathtub))
        {
            EditorGUILayout.LabelField("Phase", bath.Phase.ToString());
            EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(), bath.Progress, $"Progress: {bath.Progress:P0}");
            if (GUILayout.Button("Preview foam and bubbles")) bath.PreviewScrub();
            if (GUILayout.Button("Pop a bubble")) bath.PreviewPop();
            if (GUILayout.Button("Preview rinse")) bath.PreviewRinse();
            if (GUILayout.Button("Preview shake and sparkles")) bath.PreviewFinish();
        }
        if (Application.isPlaying) Repaint();
    }
}
