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

        private const string GunStore = Dir + "HeldGuns_Meshes.asset";

        [MenuItem("SCRAPPAW/Bake Held Gun Models")]
        public static void BakeGuns()
        {
            Directory.CreateDirectory(Dir);
            AssetDatabase.Refresh();
            AssetDatabase.DeleteAsset(GunStore);
            var store = new Mesh { name = "Store" };
            AssetDatabase.CreateAsset(store, GunStore);
            var mats = new Dictionary<Material, Material>();
            foreach (GunDef gun in ArsenalCatalog.Guns) SaveGun(gun, store, mats);
            Save("rounds_40", 0.26f, false, store, mats); // in flight
            IconModels.ReleaseMaterials();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Baked gun models into " + Dir);
        }

        internal const string StationPropsDir = "Assets/Scrappaw/Models/StationProps/";
        internal const string GpuPrefabPath = StationPropsDir + "gpu_card.prefab";
        private const string StationPropsStore = StationPropsDir + "StationProps_Meshes.asset";

        [MenuItem("SCRAPPAW/Bake Bunker Station Models")]
        public static void BakeStationModels()
        {
            Directory.CreateDirectory(StationPropsDir);
            AssetDatabase.Refresh();
            AssetDatabase.DeleteAsset(StationPropsStore);
            var store = new Mesh { name = "Store" };
            AssetDatabase.CreateAsset(store, StationPropsStore);
            var mats = new Dictionary<Material, Material>();
            Save("gpu_card", 0.31f, false, store, mats, StationPropsDir);
            foreach (TrophyCatalog.Trophy t in TrophyCatalog.All) Save(t.id, BunkerBuilder.TrophyHeight(t.id), false, store, mats, StationPropsDir);
            IconModels.ReleaseMaterials();
            AssetDatabase.SaveAssets();
            Debug.Log("[SCRAPPAW] Baked station models into " + StationPropsDir);
        }

        /// <summary>
        /// Guns lie along X in their pictures; in the hand they point along +Z with the bore at a fixed height.
        /// Empty children mark where a suppressor, a sight and a drum magazine sit on this gun.
        /// </summary>
        private static void SaveGun(GunDef gun, Object store, Dictionary<Material, Material> mats)
        {
            var kit = new PropKit();
            IconModels.Build(gun.id, kit);
            var root = new GameObject(gun.id);
            Transform model = kit.Build("Model", root.transform, store).transform;
            var points = new List<Vector3>();
            foreach (var part in model.GetComponentsInChildren<MeshFilter>()) points.AddRange(part.sharedMesh.vertices);
            KeepMaterials(model, store, mats);

            float back = float.MaxValue, tip = float.MinValue;
            foreach (Vector3 v in points) { back = Mathf.Min(back, v.x); tip = Mathf.Max(tip, v.x); }
            bool pistol = gun.category == WeaponCategory.Pistol || gun.id == "gun_emp";
            float boreLow = float.MaxValue, boreHigh = float.MinValue, top = float.MinValue, bottom = float.MaxValue;
            foreach (Vector3 v in points)
            {
                if (v.x > tip - 0.05f) { boreLow = Mathf.Min(boreLow, v.y); boreHigh = Mathf.Max(boreHigh, v.y); }
                if (v.x > -0.3f && v.x < 0.25f) top = Mathf.Max(top, v.y);
                if (pistol) bottom = Mathf.Min(bottom, v.y);
            }
            float bore = (boreLow + boreHigh) * 0.5f, k = gun.HeldLength / (tip - back), thick = k * 1.25f; // seen from high above, so a little stout
            float front = Mathf.Clamp(0.2f + gun.HeldLength * 0.62f, 0.55f, 1.15f);
            model.localScale = new Vector3(k, k, thick);
            model.localRotation = Quaternion.Euler(0f, -90f, 0f); // right becomes forward
            model.localPosition = new Vector3(0f, 0.04f - bore * k, front - tip * k);

            Vector3 On(float x, float y) => new Vector3(0f, model.localPosition.y + y * k, model.localPosition.z + x * k);
            Mark(root, "Muzzle", On(tip, bore));
            Mark(root, "Rail", On(-0.02f, top));
            Mark(root, "Mag", pistol ? On(-0.72f, bottom) : On(0.22f, -0.3f));
            PrefabUtility.SaveAsPrefabAsset(root, Dir + gun.id + ".prefab");
            Object.DestroyImmediate(root);
        }

        private static void Mark(GameObject root, string name, Vector3 at)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = at;
        }

        private static void KeepMaterials(Transform model, Object store, Dictionary<Material, Material> mats)
        {
            foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
            {
                Material source = r.sharedMaterial;
                if (!mats.TryGetValue(source, out Material copy))
                {
                    mats[source] = copy = new Material(source) { name = source.name, hideFlags = HideFlags.None };
                    AssetDatabase.AddObjectToAsset(copy, store);
                }
                r.sharedMaterial = copy;
            }
        }

        private static void Save(string id, float size, bool weapon, Object store, Dictionary<Material, Material> mats, string folder = Dir)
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
            }
            KeepMaterials(model, store, mats);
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
            PrefabUtility.SaveAsPrefabAsset(root, folder + id + ".prefab");
            Object.DestroyImmediate(root);
        }
    }
}
#endif
