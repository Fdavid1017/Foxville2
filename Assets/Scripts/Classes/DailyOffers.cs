using System;
using System.Collections.Generic;
using System.Linq;

namespace MainGame
{
    public sealed class DailyOffers
    {
        public sealed class Offer
        {
            public int Percent;
            public int Remaining;

            public int Price(int original) =>
                Math.Max(0, original - Math.Max(1, original * Percent / 100));
        }

        public DateTime Day;
        public Dictionary<string, Offer> Offers = new();

        public bool Refresh(DateTime utcNow, IEnumerable<string> eligible, int count, int limit)
        {
            if (Day >= utcNow.Date && Offers != null) return false;

            var pool = eligible.ToList();
            var random = new Random();
            Day = utcNow.Date;
            Offers = new Dictionary<string, Offer>();
            while (Offers.Count < count && pool.Count > 0)
            {
                int index = random.Next(pool.Count);
                int roll = random.Next(100);
                Offers.Add(pool[index], new Offer
                {
                    Percent = roll < 60 ? 10 : roll < 90 ? 15 : 20,
                    Remaining = limit
                });
                pool.RemoveAt(index);
            }
            return true;
        }

        public Offer Find(string id) =>
            Offers.TryGetValue(id, out var offer) && offer is { Remaining: > 0 } ? offer : null;
    }
}
