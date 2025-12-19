using UnityEditor;
using UnityEngine;

namespace MainGame
{
    [CustomEditor(typeof(ConsumablesInventoryManager))]
    public class ConsumablesInventoryManagerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            // ConsumablesInventoryManager petController = (ConsumablesInventoryManager)target;

            if (GUILayout.Button("Show in explorer"))
            {
                OpenInExpolorer.OpenInFileBrowser(ConsumablesInventoryManager.SavePath());
            }
        }
    }
}