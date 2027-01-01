using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public class SpriteToAnimation
{
    [MenuItem("Assets/Sprites to Animations")]
    public static void OpenWindow()
    {
        SpriteToAnimationWindow.ShowWindow();
    }

    public static void CreateAnimation(string folderPath, float frameRate, string customName,
        SpriteToAnimationWindow.TargetType targetType)
    {
        Debug.Log($"Generating animation to: {folderPath} at {frameRate} FPS");
        var guids = Selection.assetGUIDs;

        var assets = new List<Texture2D>();
        foreach (var guid in guids) GuidToList(guid, assets);

        if (assets.Count == 0) return;

        foreach (var asset in assets) CreateAnimation(asset, folderPath, frameRate, targetType, customName);
    }

    static void CreateAnimation(Texture2D texture, string animationPath, float frameRate,
        SpriteToAnimationWindow.TargetType targetType, string customName = "")
    {
        var path = AssetDatabase.GetAssetPath(texture);
        var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
        if (sprites.Length == 0) return;

        // Create animation asset.
        var clip = new AnimationClip();
        if (texture.name.Contains("Run", StringComparison.OrdinalIgnoreCase) ||
            texture.name.Contains("Walk", StringComparison.OrdinalIgnoreCase))
        {
            var clipSettings = AnimationUtility.GetAnimationClipSettings(clip);
            clipSettings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, clipSettings);
        }

        // Create binding curve.
        var curveBinding = new EditorCurveBinding
        {
            path = "", // vagy pl. "Base" ha egy childban van az Image
            propertyName = "m_Sprite",
            type = targetType == SpriteToAnimationWindow.TargetType.SpriteRenderer
                ? typeof(SpriteRenderer)
                : typeof(Image)
        };

        var objectReferences = new List<ObjectReferenceKeyframe>();
        for (var i = 0; i <= sprites.Length; i++)
        {
            // Allows adding a hold frame to make sure the last sprite frame doesn't get cut off too soon.
            var index = i;
            if (index >= sprites.Length) index = sprites.Length - 1;

            var sprite = sprites[index];
            var newKeyframe = new ObjectReferenceKeyframe();
            newKeyframe.value = sprite;
            newKeyframe.time = i * (1f / frameRate);

            objectReferences.Add(newKeyframe);
        }

        AnimationUtility.SetObjectReferenceCurve(clip, curveBinding, objectReferences.ToArray());

        // Save.
        var animationName = string.IsNullOrEmpty(customName)
            ? texture.name
            : customName;
        var assetPath = AssetDatabase.GenerateUniqueAssetPath($"{animationPath}/{animationName}.anim");
        AssetDatabase.CreateAsset(clip, assetPath);
    }

    static void GuidToList(string guid, List<Texture2D> assetList)
    {
        var path = AssetDatabase.GUIDToAssetPath(guid);
        var asset = AssetDatabase.LoadAssetAtPath<Object>(path);
        if (asset == null) return;

        if (asset is Texture2D texture) assetList.Add(texture);
    }
}
