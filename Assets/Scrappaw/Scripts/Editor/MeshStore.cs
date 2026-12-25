#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Opens a mesh asset in place so that rebuilding reuses existing sub-assets and keeps their local file IDs.
    /// Stores that were not opened fall back to adding sub-assets directly.
    /// </summary>
    internal static class MeshStore
    {
        private class Entry
        {
            public string path;
            public Dictionary<(Type, string), Queue<Object>> pool;
        }

        private static readonly Dictionary<Object, Entry> OpenStores = new Dictionary<Object, Entry>();
        private static readonly Dictionary<string, Object> Paths = new Dictionary<string, Object>();

        /// <summary>Loads or creates the main mesh at <paramref name="path"/> and indexes its sub-assets for reuse.</summary>
        internal static Mesh Open(string path)
        {
            if (Paths.TryGetValue(path, out Object previous))
            {
                OpenStores.Remove(previous);
                Paths.Remove(path);
            }

            var main = AssetDatabase.LoadMainAssetAtPath(path) as Mesh;
            var pool = new Dictionary<(Type, string), Queue<Object>>();
            if (main == null)
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                main = new Mesh { name = Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(main, path);
            }
            else
            {
                var buckets = new Dictionary<(Type, string), List<(long id, Object asset)>>();
                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (asset == null || asset == main) continue;
                    var key = (asset.GetType(), asset.name);
                    if (!buckets.TryGetValue(key, out List<(long id, Object asset)> list))
                        buckets[key] = list = new List<(long id, Object asset)>();
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(asset, out _, out long id);
                    list.Add((id, asset));
                }
                foreach (var pair in buckets)
                {
                    pair.Value.Sort((a, b) => a.id.CompareTo(b.id));
                    var queue = new Queue<Object>(pair.Value.Count);
                    foreach (var item in pair.Value) queue.Enqueue(item.asset);
                    pool[pair.Key] = queue;
                }
            }

            if (OpenStores.TryGetValue(main, out Entry existing)) Paths.Remove(existing.path);
            OpenStores[main] = new Entry { path = path, pool = pool };
            Paths[path] = main;
            return main;
        }

        /// <summary>
        /// Stores <paramref name="made"/> in <paramref name="store"/>, reusing an unused sub-asset of the same type
        /// and name when the store is open.
        /// </summary>
        internal static T Put<T>(T made, Object store) where T : Object
        {
            if (ReferenceEquals(store, null) || !OpenStores.TryGetValue(store, out Entry entry))
            {
                AssetDatabase.AddObjectToAsset(made, store);
                return made;
            }
            var key = (made.GetType(), made.name);
            if (entry.pool.TryGetValue(key, out Queue<Object> queue))
            {
                while (queue.Count > 0)
                {
                    Object next = queue.Dequeue();
                    if (next == null) continue;
                    var old = (T)next;
                    string name = old.name;
                    EditorUtility.CopySerialized(made, old);
                    if (old.name != name) old.name = name;
                    EditorUtility.SetDirty(old);
                    Object.DestroyImmediate(made);
                    return old;
                }
            }
            AssetDatabase.AddObjectToAsset(made, store);
            return made;
        }

        /// <summary>Destroys every old sub-asset that was not reused, marks the store dirty and forgets it.</summary>
        internal static void Close(Object store)
        {
            if (ReferenceEquals(store, null) || !OpenStores.TryGetValue(store, out Entry entry)) return;
            foreach (Queue<Object> queue in entry.pool.Values)
            {
                while (queue.Count > 0)
                {
                    Object o = queue.Dequeue();
                    if (o != null) Object.DestroyImmediate(o, true);
                }
            }
            if (store != null) EditorUtility.SetDirty(store);
            OpenStores.Remove(store);
            Paths.Remove(entry.path);
        }
    }
}
#endif
