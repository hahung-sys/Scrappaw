#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Scrappaw.Data;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Turns the icon models of melee weapons and grenades into prefabs for the hand, so that what the cat swings or
    /// throws is what the bag shows. Run it again after changing one of those models in <see cref="IconModels"/>.
    /// </summary>
    public static class HeldModelBaker
    {
        private const string Dir = "Assets/Scrappaw/Resources/HeldModels/";
        private const string Store = Dir + "HeldModels_Meshes.asset";

        [MenuItem("SCRAPPAW/Bake Held Weapon Models")]
        public static void Bake()
        {
            Directory.CreateDirectory(Dir);
            AssetDatabase.Refresh();
            AssetDatabase.DeleteAsset(Store);
            var store = new Mesh { name = "Store" };
            AssetDatabase.CreateAsset(store, Store);
            var mats = new Dictionary<Material, Material>();
            foreach (MeleeDef m in ArsenalCatalog.Melees) Save(m.id, m.heldLength, true, store, mats);
            foreach (ThrowableDef t in ArsenalCatalog.Throwables) Save(t.id, 0.56f, false, store, mats);
            IconModels.ReleaseMaterials();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Baked held models into " + Dir);
        }

        private static void Save(string id, float size, bool weapon, Object store, Dictionary<Material, Material> mats)
        {
            var kit = new PropKit();
            IconModels.Build(id, kit);
            var root = new GameObject(id);
            Transform model = kit.Build("Model", root.transform, store).transform;
            float top = float.MinValue, bottom = float.MaxValue;
            foreach (var part in model.GetComponentsInChildren<MeshFilter>())
            {
                top = Mathf.Max(top, part.sharedMesh.bounds.max.y);
                bottom = Mathf.Min(bottom, part.sharedMesh.bounds.min.y);
                var r = part.GetComponent<MeshRenderer>();
                Material source = r.sharedMaterial;
                if (!mats.TryGetValue(source, out Material copy))
                {
                    mats[source] = copy = new Material(source) { name = source.name, hideFlags = HideFlags.None };
                    AssetDatabase.AddObjectToAsset(copy, store);
                }
                r.sharedMaterial = copy;
            }
            if (weapon)
            {
                const float grip = -0.58f;
                float k = size / (top - grip), thick = id == "melee_pan" ? k : k * 1.3f; // seen from high above, so a little stout
                model.localScale = new Vector3(thick, k, thick);
                model.localRotation = Quaternion.LookRotation(Vector3.left, Vector3.forward); // up becomes forward, the edge turns down
                model.localPosition = new Vector3(0f, 0f, -grip * k);
            }
            else
            {
                float k = size / (top - bottom);
                model.localScale = Vector3.one * k;
                model.localPosition = new Vector3(0f, -(top + bottom) * 0.5f * k, 0f);
            }
            PrefabUtility.SaveAsPrefabAsset(root, Dir + id + ".prefab");
            Object.DestroyImmediate(root);
        }
    }
}
#endif
