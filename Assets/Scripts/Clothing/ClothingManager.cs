using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace MainGame
{
    public class ClothingManager : MonoBehaviour
    {
        [Serializable]
        class ClothingSave
        {
            public List<string> Owned = new();
            public List<string> Equipped = new();
        }

        Dictionary<string, ClothingItem> items = new();
        ClothingSave state = new();
        SaveController<ClothingSave> saveController;
        PetStatsBase Stats => PetController.Instance != null ? PetController.Instance.PetStats : null;

        public IEnumerable<ClothingItem> Items => items.Values;
        public int Balance => Stats?.Money ?? 0;
        public event Action Changed;

        IEnumerator Start()
        {
            saveController = new SaveController<ClothingSave>(Path.Combine(Application.persistentDataPath, "Clothing.json"));
            try
            {
                if (File.Exists(Path.Combine(Application.persistentDataPath, "Clothing.json")) &&
                    saveController.Load(out var loaded) && loaded != null)
                    state = loaded;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Clothing save: {exception.Message}");
            }
            state.Owned ??= new List<string>();
            state.Equipped ??= new List<string>();

            var path = Path.Combine(Application.streamingAssetsPath, "Clothes.json");
            var url = path.Contains("://") ? path : new Uri(path).AbsoluteUri;
            using (var request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError($"Clothes.json: {request.error}");
                    yield break;
                }
                try
                {
                    items = JsonConvert.DeserializeObject<Dictionary<string, ClothingItem>>(request.downloadHandler.text)
                            ?? new Dictionary<string, ClothingItem>();
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Clothes.json: {exception.Message}");
                    yield break;
                }
            }

            foreach (var pair in items)
                if (pair.Value != null && string.IsNullOrEmpty(pair.Value.ID)) pair.Value.ID = pair.Key;

            state.Owned = state.Owned.Where(id => id != null && items.ContainsKey(id)).Distinct().ToList();
            var categories = new HashSet<ClothingCategory>();
            state.Equipped = state.Equipped.Where(id => id != null && state.Owned.Contains(id) &&
                categories.Add(items[id].Category)).Distinct().ToList();

            gameObject.AddComponent<ClothingRenderer>();
            gameObject.AddComponent<ClothingUI>();
            Changed?.Invoke();
        }

        public bool Owns(string id) => id != null && state.Owned.Contains(id);
        public bool IsEquipped(string id) => id != null && state.Equipped.Contains(id);

        public void Equip(string id)
        {
            if (!Owns(id) || IsEquipped(id) || !items.TryGetValue(id, out var item)) return;
            state.Equipped.RemoveAll(other => items.TryGetValue(other, out var equipped) &&
                equipped.Category == item.Category);
            state.Equipped.Add(id);
            saveController.Save(state);
            Changed?.Invoke();
        }

        public void Toggle(string id)
        {
            if (!Owns(id) || !items.TryGetValue(id, out var item)) return;
            if (!IsEquipped(id))
            {
                Equip(id);
                return;
            }
            state.Equipped.Remove(id);
            saveController.Save(state);
            Changed?.Invoke();
        }

        public bool Buy(string id)
        {
            if (id == null || Owns(id) || !items.TryGetValue(id, out var item) ||
                item.Price < 0 || Stats == null || Balance < item.Price) return false;

            state.Owned.Add(id);
            Stats.Money -= item.Price;
            saveController.Save(state);
            Changed?.Invoke();
            return true;
        }
    }
}
