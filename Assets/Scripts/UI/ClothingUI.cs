using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace MainGame
{
    public class ClothingUI : MonoBehaviour
    {
        ClothingManager manager;
        bool open;
        readonly Dictionary<string, string> labels = new();
        readonly List<(LocalizedString reference, LocalizedString.ChangeHandler callback)> references = new();
        static readonly string[] Keys = {
            "Clothing.Title", "Clothing.Close", "Clothing.Buy", "Clothing.Equip",
            "Clothing.Remove", "Clothing.Wallet", "Clothing.red_cap", "Clothing.glasses",
            "Clothing.scarf", "Clothing.boots", "Clothing.vest"
        };

        void OnEnable()
        {
            manager = GetComponent<ClothingManager>();
            foreach (var key in Keys)
            {
                var reference = new LocalizedString("LocaleTable", key);
                LocalizedString.ChangeHandler callback = value => labels[key] = value;
                reference.StringChanged += callback;
                references.Add((reference, callback));
            }
        }

        void OnDisable()
        {
            foreach (var (reference, callback) in references)
                reference.StringChanged -= callback;
            references.Clear();
        }

        string Text(string key) => labels.TryGetValue("Clothing." + key, out var value) ? value : "";

        void OnGUI()
        {
            if (manager == null) return;
            var scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            if (scale <= 0) return;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
            var width = Screen.width / scale;
            if (!open)
            {
                if (GUI.Button(new Rect(width - 150, 12, 138, 36), Text("Title"))) open = true;
            }
            else
            {
                GUILayout.BeginArea(new Rect(width - 280, 55, 266, 360), GUI.skin.window);
                GUILayout.Label(Text("Title"));
                GUILayout.Label(string.Format(Text("Wallet"), manager.Balance));
                foreach (var item in manager.Items)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.Label(Text(item.ID), GUILayout.Width(130));
                    var owned = manager.Owns(item.ID);
                    GUI.enabled = owned || manager.Balance >= item.Price;
                    if (GUILayout.Button(owned ? Text(manager.IsEquipped(item.ID) ? "Remove" : "Equip") : Text("Buy") + " " + item.Price))
                    {
                        if (owned) manager.Toggle(item.ID);
                        else manager.Buy(item.ID);
                    }
                    GUI.enabled = true;
                    GUILayout.EndHorizontal();
                }
                if (GUILayout.Button(Text("Close"))) open = false;
                GUILayout.EndArea();
            }
            GUI.matrix = Matrix4x4.identity;
        }
    }
}
