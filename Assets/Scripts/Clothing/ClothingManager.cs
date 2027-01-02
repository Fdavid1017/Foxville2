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
            public DailyOffers Sales = new();
        }

        readonly Dictionary<string, ClothingItem> items = new();
        readonly Dictionary<string, ClothingItem[]> products = new();
        readonly Dictionary<string, string> modelById = new();
        ClothingSave state = new();
        SaveController<ClothingSave> saveController;
        PetStatsBase Stats => PetController.Instance != null ? PetController.Instance.PetStats : null;

        public IEnumerable<ClothingItem> Items => items.Values;
        public IReadOnlyDictionary<string, ClothingItem[]> Products => products;
        public int Balance => Stats?.Money ?? 0;
        public bool InitializationComplete { get; private set; }
        public event Action Changed;

        IEnumerator Start()
        {
            try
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
                state.Sales ??= new DailyOffers();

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
                        var catalog = JsonConvert.DeserializeObject<Dictionary<string, ClothingItem>>(request.downloadHandler.text);
                        foreach (var (key, product) in catalog)
                        {
                            var variants = product.Variants(key).ToArray();
                            foreach (var variant in variants)
                            {
                                items.Add(variant.ID, variant);
                                modelById.Add(variant.ID, key);
                            }
                            products.Add(key, variants);
                        }
                    }
                    catch (Exception exception)
                    {
                        Debug.LogError($"Clothes.json: {exception.Message}");
                        yield break;
                    }
                }

                state.Owned = state.Owned.Where(id => !string.IsNullOrEmpty(id)).Distinct().ToList();
                var categories = new HashSet<ClothingCategory>();
                state.Equipped = state.Equipped.Where(id => id != null && items.ContainsKey(id) && state.Owned.Contains(id) &&
                    categories.Add(items[id].Category)).Distinct().ToList();
                var savedEquipped = state.Equipped;
                state.Equipped = new List<string>();
                foreach (var id in savedEquipped)
                    if (GetBlocker(id) == null) AddEquipped(id);

                gameObject.AddComponent<ClothingRenderer>();
                GetComponent<ClothingUI>().enabled = true;
                GetComponent<WardrobeUI>().enabled = true;
                Changed?.Invoke();
            }
            finally
            {
                InitializationComplete = true;
            }
        }

        public bool Owns(string id) => id != null && state.Owned.Contains(id);
        public bool IsEquipped(string id) => id != null && state.Equipped.Contains(id);

        public ClothingItem GetBlocker(string id)
        {
            if (id == null || !items.TryGetValue(id, out var item)) return null;
            foreach (var other in state.Equipped)
                if (other != id && items.TryGetValue(other, out var equipped) &&
                    equipped.Category != item.Category && equipped.Blocks != null && equipped.Blocks.Contains(item.Category))
                    return equipped;
            return null;
        }

        void AddEquipped(string id)
        {
            var item = items[id];
            state.Equipped.RemoveAll(other => items.TryGetValue(other, out var equipped) &&
                (equipped.Category == item.Category || item.Blocks != null && item.Blocks.Contains(equipped.Category)));
            state.Equipped.Add(id);
        }

        public void Equip(string id)
        {
            if (!Owns(id) || IsEquipped(id) || !items.ContainsKey(id) || GetBlocker(id) != null) return;
            FoxAudio.Play(FoxAudio.Cue.Cloth);
            AddEquipped(id);
            saveController.Save(state);
            Changed?.Invoke();
        }

        public void Toggle(string id)
        {
            if (!Owns(id) || !items.ContainsKey(id)) return;
            if (!IsEquipped(id))
            {
                Equip(id);
                return;
            }
            FoxAudio.Play(FoxAudio.Cue.Cloth);
            state.Equipped.Remove(id);
            saveController.Save(state);
            Changed?.Invoke();
        }

        public void OpenShop()
        {
            var eligible = products.Where(pair => pair.Value.Any(item => !Owns(item.ID)));
            if (state.Sales.Refresh(DateTime.UtcNow, eligible.Select(pair => pair.Key), 2, 1))
                saveController.Save(state);
        }

        public DailyOffers.Offer OfferFor(ClothingItem item) =>
            Owns(item.ID) ? null : state.Sales.Find(modelById[item.ID]);

        public bool Buy(string id)
        {
            if (id == null || Owns(id) || !items.TryGetValue(id, out var item) ||
                item.Price < 0 || Stats == null) return false;

            var offer = OfferFor(item);
            int price = offer?.Price(item.Price) ?? item.Price;
            if (Balance < price) return false;

            state.Owned.Add(id);
            if (offer != null) offer.Remaining--;
            FoxAudio.Play(FoxAudio.Cue.Coin);
            MoneyFeedback.MarkShopTransaction(Stats.Money, Stats.Money - price);
            Stats.Money -= price;
            saveController.Save(state);
            Changed?.Invoke();
            return true;
        }
    }
}
