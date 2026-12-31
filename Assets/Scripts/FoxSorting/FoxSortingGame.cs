using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public partial class FoxSortingGame : MonoBehaviour
{
    const int Types = 24, Columns = 5, Rows = 4, Total = Types * Columns;
    const int Floor = -1, FirstSlot = Total;
    const string SaveKey = "FoxSorting.v1";
    static readonly Vector2 Center = new(960, 540);
    static readonly Vector2 WorldSize = new(3360, 1890);

    [Serializable]
    class Toy
    {
        public int type, place = Floor;
        public Vector2 pos;
        public float angle;
        [NonSerialized] public Vector2 velocity;
        [NonSerialized] public float height, rise, spin;
    }

    [Serializable]
    class Round
    {
        public List<Toy> toys = new();
        public int capacity = 3, coins, paidRows, paidCabinets, reward;
        public int[] charges = new int[4];
        public int purchasedMask, shopVersion;
        public Vector2 camera = new(1680, 1055);
        public float zoom = .575f;
        public bool won;
    }

    Round round;
    readonly Texture2D[] Foxes = new Texture2D[Types];
    readonly Toy[] places = new Toy[Total + 7];
    int CorrectCount, SelectedSlot = -1;
    [SerializeField, Min(0)] int minigameCoins;
    int Coins => minigameCoins;
    bool Purchased(int index) => (round.purchasedMask & (1 << index)) != 0;
    int Capacity => round.capacity;
    int[] Charges => round.charges;
    bool HasWon => round.won;
    int RewardAmount => round.reward;
    int SlotType(int slot) => slot >= 0 && slot < Capacity ? places[FirstSlot + slot]?.type ?? -1 : -1;
    int HeldType => held?.type ?? -1;
    int TargetType => held?.type ?? SlotType(SelectedSlot);
    Toy held, pressed;
    Vector2 pointer, origin, previous;
    bool panning, dirty;
    float tilt, tiltVelocity, saveAt, markedUntil, foundUntil, flashUntil, pressedAt;
    int marked = -1, found = -1, flash = -1;
    readonly int[] prices = { 4, 10, 5, 15 };
    int Price(int index) => index == 4 ? (Capacity == 3 ? 35 : 60) : prices[index];

    void Awake()
    {
        int editorBalance = minigameCoins;
        categoryIcons = Resources.Load<Texture2D>("FoxSorting/CategoryIcons");
        for (int i = 0; i < Types; i++) Foxes[i] = Resources.Load<Texture2D>($"FoxSorting/Fox{i:00}");
        PrepareWorld();
        for (int i = 0; i < cabinets.Length; i++)
            if (plaques[Category(i)] == null) plaques[Category(i)] = CreatePlaque(trims[i]);
        if (PlayerPrefs.HasKey(SaveKey))
        {
            try { round = JsonUtility.FromJson<Round>(PlayerPrefs.GetString(SaveKey)); }
            catch (ArgumentException e) { Debug.LogWarning(e.Message); }
        }
        if (round == null || round.toys.Count != Total) ResetGame();
        else
        {
            minigameCoins = round.coins;
            if (round.shopVersion == 0)
            {
                int[] starterCharges = { 3, 2, 2, 1 };
                for (int i = 0; i < starterCharges.Length; i++)
                {
                    Charges[i] = Mathf.Max(0, Charges[i] - starterCharges[i]);
                    if (Charges[i] > 0) round.purchasedMask |= 1 << i;
                }
                round.shopVersion = 1;
                Changed();
            }
            Recount(false);
        }
#if UNITY_EDITOR
        if (editorBalance > 0) minigameCoins = editorBalance;
#endif
    }

    void ResetGame()
    {
        round = new Round { shopVersion = 1 };
        minigameCoins = 0;
        held = pressed = null;
        panning = false;
        SelectedSlot = marked = found = flash = -1;
        var piles = new[] { new Vector2(1020, 822), new Vector2(2240, 830),
            new Vector2(1020, 1490), new Vector2(2240, 1500), new Vector2(1630, 1080), new Vector2(2950, 1080) };
        var bag = new List<int>();
        for (int i = 0; i < Total; i++) bag.Add(i / Columns);
        for (int i = 0; i < Total; i++)
        {
            int pick = Random.Range(0, bag.Count);
            int pile = i % piles.Length;
            var spread = pile < 4 ? new Vector2(181, 115) : new Vector2(236, 35);
            var point = piles[pile] + Vector2.Scale(Random.insideUnitCircle, spread);
            round.toys.Add(new Toy { type = bag[pick], pos = SafeFloor(point), angle = Random.Range(-55f, 55f) });
            bag.RemoveAt(pick);
        }
        Recount(false);
        Save();
    }

    void Save()
    {
        if (round == null) return;
        round.coins = minigameCoins;
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(round));
        PlayerPrefs.Save();
        dirty = false;
    }

    void Changed()
    {
        if (!dirty) saveAt = Time.unscaledTime + .45f;
        dirty = true;
    }

    void OnApplicationPause(bool paused) { if (paused) Save(); }
    void OnApplicationQuit() => Save();
    void OnDisable() { if (dirty) Save(); }
    void Leave() { Save(); FoxSortingBridge.Exit(); }

    bool Complete(int cabinet) => (completeRows & (15 << (cabinet * Rows))) == (15 << (cabinet * Rows));
    int completeRows, mixedRows;
    static int Category(int cabinet) => cabinet switch { 0 or 1 => 0, 2 => 1, 3 or 4 => 2, _ => 3 };
    static bool Fits(int type, int row) => Category(type / Rows) == Category(row / Rows);

    int BestCell(int type)
    {
        int best = -1, most = -1;
        for (int row = 0; row < Types; row++)
        {
            if (!Fits(type, row)) continue;
            int free = -1, matching = 0;
            for (int col = 0; col < Columns; col++)
            {
                int index = row * Columns + col;
                var toy = places[index];
                if (toy == null)
                {
                    if (free < 0) free = index;
                }
                else if (toy.type == type) matching++;
                else { free = -1; break; }
            }
            if (free < 0 || matching <= most) continue;
            best = free;
            most = matching;
        }
        return best;
    }

    void Recount(bool pay = true)
    {
        Array.Clear(places, 0, places.Length);
        foreach (var t in round.toys) if (t.place >= 0) places[t.place] = t;
        CorrectCount = completeRows = mixedRows = 0;
        for (int row = 0; row < Types; row++)
        {
            int count = 0, type = -1;
            for (int col = 0; col < Columns; col++)
            {
                var toy = places[row * Columns + col];
                if (toy == null) continue;
                if (type >= 0 && toy.type != type) mixedRows |= 1 << row;
                type = toy.type;
                count++;
            }
            if (count == 0 || !Fits(type,row) || (mixedRows & (1 << row)) != 0) continue;
            CorrectCount += count;
            if (count != Columns) continue;
            completeRows |= 1 << row;
            if (!pay || (round.paidRows & (1 << row)) != 0) continue;
            round.paidRows |= 1 << row;
            minigameCoins += 10;
        }
        if (!pay) return;
        for (int i = 0; i < Types / Rows; i++)
        {
            if (!Complete(i) || (round.paidCabinets & (1 << i)) != 0) continue;
            round.paidCabinets |= 1 << i;
            minigameCoins += 20;
        }
        if (CorrectCount == Total && !round.won)
        {
            round.won = true;
            round.reward = FoxSortingBridge.Reward(Total);
            Save();
            ShowWin();
        }
        Changed();
    }

    int Empty(int start, int count)
    {
        for (int i = start; i < start + count; i++) if (places[i] == null) return i;
        return -1;
    }

    void Put(Toy t, int dest)
    {
        if (t.place >= 0) places[t.place] = null;
        t.place = dest;
        t.angle = t.height = t.rise = t.spin = 0;
        t.velocity = Vector2.zero;
        if (dest >= 0) places[dest] = t;
        if (dest >= FirstSlot) SelectedSlot = dest - FirstSlot;
        else if (dest >= 0 && Fits(t.type, dest / Columns))
        {
            flash = dest;
            flashUntil = Time.unscaledTime + .55f;
        }
    }

    void Buy(int index)
    {
        if (Coins < Price(index) || (index == 4 && Capacity >= 7)) return;
        minigameCoins -= Price(index);
        if (index == 4) round.capacity += 2;
        else
        {
            Charges[index]++;
            round.purchasedMask |= 1 << index;
        }
        Save();
    }

    bool CanUse(int index)
    {
        if (!Purchased(index) || Charges[index] <= 0) return false;
        if (index == 3)
        {
            for (int i = 0; i < Capacity; i++)
            {
                var t = places[FirstSlot + i];
                if (t != null && t != held && t != pressed && BestCell(t.type) >= 0) return true;
            }
            return false;
        }
        int type = TargetType;
        if (type < 0) return false;
        if (index == 0) return BestCell(type) >= 0;
        if (index == 1 && Empty(FirstSlot, Capacity) < 0) return false;
        foreach (var t in round.toys)
            if (t != held && t != pressed && t.place == Floor && t.type == type) return true;
        return false;
    }

    void UsePower(int index)
    {
        if (!CanUse(index)) return;
        int type = TargetType;
        Charges[index]--;
        switch (index)
        {
            case 0:
                marked = BestCell(type) / Columns;
                markedUntil = Time.unscaledTime + 12;
                break;
            case 1:
                foreach (var t in round.toys)
                {
                    if (t == held || t == pressed || t.place != Floor || t.type != type) continue;
                    int slot = Empty(FirstSlot, Capacity);
                    if (slot < 0) break;
                    Put(t, slot);
                }
                break;
            case 2:
                found = type;
                foundUntil = Time.unscaledTime + 10;
                break;
            case 3:
                for (int i = 0; i < Capacity; i++)
                {
                    var t = places[FirstSlot + i];
                    if (t == null || t == held || t == pressed) continue;
                    int dest = BestCell(t.type);
                    if (dest >= 0) Put(t, dest);
                }
                break;
        }
        Recount();
        Save();
    }
}
