using UnityEditor;
using UnityEngine;

namespace PixelColoring
{
    [CustomEditor(typeof(PixelColoringSaveManager))]
    public class PixelColoringSaveManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            if (GUILayout.Button("Show in explorer"))
            {
                OpenInExpolorer.OpenInFileBrowser(MapData.MapsBaseLocation);
            }
        }
    }
}