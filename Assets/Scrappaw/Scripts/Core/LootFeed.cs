using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Data;

namespace Scrappaw.Core
{
    /// <summary>The last things that went into the bags. The HUD shows them as a short list of pictures.</summary>
    public static class LootFeed
    {
        public class Entry
        {
            public ItemDef def;
            public int count;
            public float bornAt;
            public float touchedAt;
        }

        public const float Lifetime = 3.6f;
        private const int MaxEntries = 6;

        public static readonly List<Entry> Entries = new List<Entry>();

        public static void Add(ItemDef def, int count)
        {
            Prune();
            Entry e = Entries.Find(x => x.def.id == def.id);
            if (e == null)
            {
                if (Entries.Count >= MaxEntries) Entries.RemoveAt(0);
                Entries.Add(e = new Entry { def = def, bornAt = Time.unscaledTime });
            }
            e.count += count;
            e.touchedAt = Time.unscaledTime;
        }

        public static void Prune() => Entries.RemoveAll(e => Time.unscaledTime - e.touchedAt > Lifetime);

        public static void Clear() => Entries.Clear();
    }
}
