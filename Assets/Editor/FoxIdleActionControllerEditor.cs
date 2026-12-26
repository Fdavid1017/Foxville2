using UnityEditor;
using UnityEngine;

namespace MainGame
{
    [CustomEditor(typeof(FoxIdleActionController))]
    public class FoxIdleActionControllerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var controller = (FoxIdleActionController)target;
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Test Idle Actions", EditorStyles.boldLabel);

            var playing = Application.isPlaying && !EditorUtility.IsPersistent(controller);
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlayCurious))
            {
                if (GUILayout.Button("Play FoxCurious")) controller.TryPlayCurious();
            }
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlayYawn))
            {
                if (GUILayout.Button("Play FoxYawn")) controller.TryPlayYawn();
            }
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlaySniff))
            {
                if (GUILayout.Button("Play FoxSniff")) controller.TryPlaySniff();
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Dirtiness Reactions", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlayDirtySniff))
                if (GUILayout.Button("Play FoxDirtySniff")) controller.TryPlayDirtySniff();
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlayGrimace))
                if (GUILayout.Button("Play FoxGrimace")) controller.TryPlayGrimace();
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlaySwat))
                if (GUILayout.Button("Play FoxSwatFly")) controller.TryPlaySwat();
            using (new EditorGUI.DisabledScope(!playing || !controller.CanPlaySneeze))
                if (GUILayout.Button("Play FoxSneeze")) controller.TryPlaySneeze();

            if (!playing)
                EditorGUILayout.HelpBox("Enter Play Mode and select the Fox scene instance to test the actions.", MessageType.Info);
            else if (!controller.CanPlayCurious && !controller.CanPlaySniff)
                EditorGUILayout.HelpBox("Actions are available when the fox is idle and not interacting.", MessageType.Info);
            else if (!controller.CanPlayYawn)
                EditorGUILayout.HelpBox("Yawn requires Fatigue below the configured threshold.", MessageType.Info);
        }

        public override bool RequiresConstantRepaint() => Application.isPlaying;
    }
}
