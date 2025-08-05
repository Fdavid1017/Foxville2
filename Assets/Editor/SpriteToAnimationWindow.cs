using UnityEditor;
using UnityEngine;

public class SpriteToAnimationWindow : EditorWindow
{
    public enum TargetType
    {
        SpriteRenderer,
        UIImage
    }

    DefaultAsset selectedFolder;
    float frameRate = 12f;
    string customName = "";
    TargetType targetType = TargetType.SpriteRenderer;

    public static void ShowWindow()
    {
        GetWindow<SpriteToAnimationWindow>("Sprite To Animation");
    }

    void OnGUI()
    {
        GUILayout.Label("Animation Generator", EditorStyles.boldLabel);

        customName = EditorGUILayout.TextField("Name", customName);
        selectedFolder =
            (DefaultAsset)EditorGUILayout.ObjectField("Animation Folder", selectedFolder, typeof(DefaultAsset), false);
        frameRate = EditorGUILayout.FloatField("Frame Rate", frameRate);
        targetType = (TargetType)EditorGUILayout.EnumPopup("Target Component", targetType);

        if (GUILayout.Button("Generate Animation"))
        {
            if (selectedFolder == null)
            {
                EditorUtility.DisplayDialog("Missing Folder", "Please select a folder for the generated animation.",
                    "OK");
                return;
            }

            var folderPath = AssetDatabase.GetAssetPath(selectedFolder);
            SpriteToAnimation.CreateAnimation(folderPath, frameRate, customName, targetType);
            Close();
        }
    }
}