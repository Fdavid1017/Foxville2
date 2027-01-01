using UnityEditor;
using System;
using System.IO;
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
            var folderPath = selectedFolder ? AssetDatabase.GetAssetPath(selectedFolder) : string.Empty;
            if (!AssetDatabase.IsValidFolder(folderPath) ||
                (folderPath != "Assets" && !folderPath.StartsWith("Assets/", StringComparison.Ordinal)))
            {
                EditorUtility.DisplayDialog("Invalid Folder", "Please select a folder under Assets.", "OK");
                return;
            }
            if (frameRate <= 0f || float.IsNaN(frameRate) || float.IsInfinity(frameRate))
            {
                EditorUtility.DisplayDialog("Invalid Frame Rate", "Enter a finite, positive frame rate.", "OK");
                return;
            }
            if (customName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
                customName.Contains('/') || customName.Contains('\\'))
            {
                EditorUtility.DisplayDialog("Invalid Name", "Enter a valid animation file name.",
                    "OK");
                return;
            }

            SpriteToAnimation.CreateAnimation(folderPath, frameRate, customName, targetType);
            Close();
        }
    }
}
