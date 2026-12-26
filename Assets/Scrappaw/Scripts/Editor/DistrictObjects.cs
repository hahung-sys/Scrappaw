#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Models for things that move, open, explode or get picked up. They hang under the original object as "Model".
    public static partial class DistrictBuilder
    {
        internal static void DressGameplayObjects()
        {
            var store = new GameObject("District_Templates").transform; // only lives while building
            var templates = new Dictionary<string, GameObject>();
            GameObject Template(string key, System.Action<PropKit> body, System.Action<PropKit> lid = null, Vector3 hinge = default)
            {
                if (templates.TryGetValue(key, out GameObject t)) return t;
                var k = new PropKit();
                body(k);
                t = k.Build("Model", store, _meshes);
                if (lid != null)
                {
                    var l = new PropKit();
                    lid(l);
                    GameObject lidGo = l.Build("Lid", t.transform, _meshes);
                    lidGo.transform.localPosition = hinge;
                }
                return templates[key] = t;
            }

            foreach (var crate in Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.InstanceID))
            {
                Vector3 s = crate.transform.localScale;
                bool isLong = s.x > 1.5f;
                string kind = isLong ? (crate.lootPool == "vip" ? "smuggler" : "weapon")
                    : crate.crateName.StartsWith("Ba Lô") ? "backpack"
                    : crate.isLocked || crate.lootPool == "motel_safe" ? "safe" : crate.lootPool;
                var hinge = new Vector3(0f, s.y * 0.78f, s.z * 0.47f);
                GameObject model = Template("Crate_" + kind, k => CrateBody(k, kind, s), kind == "backpack" ? (System.Action<PropKit>)null : k => CrateLid(k, kind, s), hinge);
                Strip(crate.transform);
                Attach(model, crate.transform, new Vector3(0f, -s.y * 0.5f, 0f));
            }

            foreach (var barrel in Object.FindObjectsByType<GasBarrel>(FindObjectsSortMode.InstanceID))
            {
                Strip(barrel.transform);
                if (barrel.name == "FuelPump")
                {
                    Attach(Template("FuelPump", FuelPump), barrel.transform, new Vector3(0f, -0.95f, 0f));
                    continue;
                }
                Attach(Template("GasDrum", GasDrum), barrel.transform, new Vector3(0f, -0.65f, 0f)).transform.localRotation = Quaternion.Euler(0f, barrel.transform.position.x * 40f, 0f);
            }

            var pickups = Object.FindObjectsByType<GroundPickup>(FindObjectsSortMode.InstanceID);
            if (pickups.Length > 0)
            {
                Transform shelf = new GameObject("Pickup_Templates").transform;
                shelf.SetParent(pickups[0].transform.parent, false);
                GameObject[] kinds = StashTemplates(shelf);
                Material glow = Additive("PickupGlow", "SoftDot.png", Color.white);
                foreach (GroundPickup p in pickups)
                {
                    Transform visual = p.transform.GetChild(0);
                    Strip(visual);
                    visual.name = "Visual";
                    visual.localScale = Vector3.one * 0.72f;
                    var g = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    g.name = "Glow";
                    Object.DestroyImmediate(g.GetComponent<Collider>());
                    g.transform.SetParent(p.transform, false);
                    g.transform.localPosition = new Vector3(0f, -0.03f, 0f);
                    g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    g.transform.localScale = Vector3.one * 1.5f;
                    var r = g.GetComponent<MeshRenderer>();
                    r.sharedMaterial = glow;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    p.models = kinds;
                    p.glow = r;
                }
            }

            foreach (var door in Object.FindObjectsByType<LockedDoor>(FindObjectsSortMode.None))
            {
                Transform panel = door.transform.Find("Panel");
                Strip(panel);
                GameObject look = door.requiredKeyId switch
                {
                    "sawmill_vault" => Template("StrongDoor", RungCamBuilder.StrongRoomDoor),
                    LockedDoor.StationStore => Template("StoreDoor", StoreDoor),
                    LockedDoor.Motel204 => Template("RoomDoor", RoomDoor),
                    LockedDoor.MedRoom => Template("MedDoor", RungCamBuilder.MedDoor),
                    LockedDoor.RedCross => Template("CrossDoor", BenSatBuilder.CrossDoor),
                    LockedDoor.Vestibule => Template("SteelRoomDoor", BenSatBuilder.SteelRoomDoor),
                    _ => Template("VaultDoor", VaultDoor)
                };
                Attach(look, panel, Vector3.zero);
            }

            DressFinds((key, body) => Template(key, body));

            foreach (var gen in Object.FindObjectsByType<PowerGenerator>(FindObjectsSortMode.None))
            {
                if (gen is MasterBreaker) continue; // BenSatBuilder made its looks
                Transform rotor = gen.transform.Find("Rotor");
                Strip(rotor);
                Strip(gen.transform.Find("Housing"));
                Strip(gen.transform.Find("ExhaustPipe"));
                Attach(Template("Generator", Generator), gen.transform, Vector3.zero);
                Attach(Template("Generator_Fan", GeneratorFan), rotor, Vector3.zero);
            }

            foreach (var exit in Object.FindObjectsByType<ExtractZone>(FindObjectsSortMode.None))
            {
                Transform lid = exit.transform.Find("Lid");
                Strip(lid);
                var (key, plate, collar, scenery, above) = RungCamBuilder.ExitLook(exit.extractId); // the forest has its own; streets have manholes
                Attach(Template(key + "Lid", plate ?? ManholeLid), lid, Vector3.zero);
                var ground = new Vector3(0f, -above, 0f);
                Attach(Template(key + "Collar", collar ?? ManholeCollar), exit.transform, ground);
                if (scenery != null) Attach(Template(key + "Scenery", scenery), exit.transform, ground);
                foreach (Transform t in exit.transform)
                {
                    if (t.name == "Rim") t.GetComponent<MeshRenderer>().sharedMaterial = _dark;
                    if (t.name == "Rung") t.GetComponent<MeshRenderer>().sharedMaterial = _steel;
                }
            }
            Object.DestroyImmediate(store.gameObject);
        }

        /// <summary>Copy of a template at real size under a parent that may be stretched.</summary>
        private static GameObject Attach(GameObject template, Transform parent, Vector3 offset)
        {
            GameObject go = Object.Instantiate(template);
            go.name = "Model";
            go.transform.SetParent(parent, false);
            Vector3 s = parent.lossyScale;
            go.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            go.transform.localPosition = new Vector3(offset.x / s.x, offset.y / s.y, offset.z / s.z);
            return go;
        }

        // ------------------------------------------------------------------ loot containers

        private static Material CrateMaterial(string kind)
        {
            switch (kind)
            {
                case "meds": return _cream;
                case "food": return _sea;
                case "garage": return _red;
                case "tech": case "depot": return _teal;
                case "weapon": return _olive;
                case "smuggler": return _rustPaint;
                case "safe": return _dark;
                case "motel": case "redx": return _woodDark;
                case "scrap": return _rust;
                default: return _woodLight;
            }
        }

        private static void CrateBody(PropKit k, string kind, Vector3 s)
        {
            float w = s.x, h = s.y * 0.78f, d = s.z;
            Material m = CrateMaterial(kind);
            if (kind == "backpack")
            {
                k.Box(_fabricRust, new Vector3(0f, 0.42f, 0f), new Vector3(0.86f, 0.84f, 0.6f), 0.2f);
                k.Box(_fabricRust, new Vector3(0f, 0.3f, -0.34f), new Vector3(0.6f, 0.42f, 0.24f), 0.09f);
                k.Box(_fabricCream, new Vector3(0f, 0.86f, 0.02f), new Vector3(0.9f, 0.18f, 0.66f), 0.08f, Quaternion.Euler(8f, 0f, 0f));
                k.Cyl(_fabricSage, new Vector3(-0.44f, 1.02f, 0.05f), new Vector3(0.44f, 1.02f, 0.05f), 0.14f, -1f, 14, 0.03f);
                for (int e = -1; e <= 1; e += 2)
                {
                    k.Box(_dark, new Vector3(e * 0.24f, 0.7f, -0.33f), new Vector3(0.07f, 0.5f, 0.03f), 0.01f);
                    k.Box(_brass, new Vector3(e * 0.24f, 0.55f, -0.36f), new Vector3(0.11f, 0.08f, 0.03f), 0.01f);
                }
                return;
            }

            // Open box with walls, so the dark inside shows when the lid is up
            float t = 0.08f;
            k.Box(_void, new Vector3(0f, h * 0.55f, 0f), new Vector3(w - t * 1.6f, 0.02f, d - t * 1.6f), 0f);
            for (int e = -1; e <= 1; e += 2)
            {
                k.Box(m, new Vector3(0f, h * 0.5f, e * (d - t) * 0.5f), new Vector3(w, h, t), 0.02f);
                k.Box(m, new Vector3(e * (w - t) * 0.5f, h * 0.5f, 0f), new Vector3(t, h, d - t * 1.5f), 0.02f);
            }
            float f = -d * 0.5f; // front
            switch (kind)
            {
                case "general":
                    for (int a = -1; a <= 1; a += 2)
                        for (int b = -1; b <= 1; b += 2) k.Box(_woodDark, new Vector3(a * (w * 0.5f - 0.05f), h * 0.5f, b * (d * 0.5f - 0.05f)), new Vector3(0.14f, h + 0.02f, 0.14f), 0.02f);
                    k.Box(_woodDark, new Vector3(0f, 0.09f, f - 0.02f), new Vector3(w, 0.12f, 0.05f), 0.015f);
                    k.Box(_woodDark, new Vector3(0f, h * 0.5f, f - 0.02f), new Vector3(w * 1.05f, 0.11f, 0.05f), 0.015f, Quaternion.Euler(0f, 0f, 27f));
                    break;
                case "weapon":
                case "smuggler":
                    for (int e = -1; e <= 1; e += 2)
                    {
                        k.Box(_dark, new Vector3(e * w * 0.32f, h * 0.5f, 0f), new Vector3(0.09f, h + 0.02f, d + 0.04f), 0.015f);
                        k.Tube(_steel, 0.022f, new Vector3(e * (w * 0.5f + 0.02f), h * 0.45f, -0.16f), new Vector3(e * (w * 0.5f + 0.09f), h * 0.6f, -0.16f), new Vector3(e * (w * 0.5f + 0.09f), h * 0.6f, 0.16f), new Vector3(e * (w * 0.5f + 0.02f), h * 0.45f, 0.16f));
                    }
                    k.Box(kind == "weapon" ? _amber : _paper, new Vector3(0f, h * 0.5f, f - 0.012f), new Vector3(w * 0.42f, 0.16f, 0.02f), 0f);
                    break;
                case "meds":
                    k.Box(_red, new Vector3(0f, h * 0.5f, f - 0.015f), new Vector3(0.44f, 0.15f, 0.03f), 0f);
                    k.Box(_red, new Vector3(0f, h * 0.5f, f - 0.015f), new Vector3(0.15f, 0.44f, 0.03f), 0f);
                    break;
                case "food":
                    k.Box(_cream, new Vector3(0f, h * 0.88f, 0f), new Vector3(w + 0.04f, 0.12f, d + 0.04f), 0.02f);
                    k.Box(_void, new Vector3(0f, h * 0.9f, 0f), new Vector3(w - t * 2f, 0.12f, d - t * 2f), 0f);
                    k.Box(_paper, new Vector3(0f, h * 0.45f, f - 0.012f), new Vector3(0.62f, 0.3f, 0.02f), 0f);
                    k.Ball(_rose, new Vector3(-0.03f, h * 0.45f, f - 0.02f), new Vector3(0.36f, 0.17f, 0.04f), 10); // painted fish
                    k.Box(_rose, new Vector3(0.18f, h * 0.45f, f - 0.02f), new Vector3(0.11f, 0.11f, 0.02f), 0f, Quaternion.Euler(0f, 0f, 45f));
                    break;
                case "garage":
                    for (int i = 0; i < 3; i++)
                    {
                        k.Box(_red, new Vector3(0f, h * (0.2f + i * 0.29f), f - 0.02f), new Vector3(w - 0.12f, h * 0.25f, 0.05f), 0.015f);
                        k.Box(_steel, new Vector3(0f, h * (0.24f + i * 0.29f), f - 0.06f), new Vector3(0.5f, 0.035f, 0.04f), 0.01f);
                    }
                    break;
                case "motel": // chest of drawers
                    for (int i = 0; i < 2; i++)
                        for (int e = -1; e <= 1; e += 2)
                        {
                            var c = new Vector3(e * w * 0.24f, h * (0.27f + i * 0.45f), f - 0.02f);
                            k.Box(_woodLight, c, new Vector3(w * 0.44f, h * 0.38f, 0.05f), 0.015f);
                            k.Ball(_brass, c + new Vector3(0f, 0f, -0.045f), Vector3.one * 0.08f, 8);
                        }
                    k.Box(_woodDark, new Vector3(0f, 0.05f, 0f), new Vector3(w + 0.06f, 0.1f, d + 0.06f), 0.02f);
                    break;
                case "scrap": // welded together from odd sheets
                    k.Box(_teal, new Vector3(-w * 0.2f, h * 0.52f, f - 0.015f), new Vector3(w * 0.42f, h * 0.7f, 0.04f), 0.01f, Quaternion.Euler(0f, 0f, 3f));
                    k.Box(_rustPaint, new Vector3(w * 0.24f, h * 0.4f, f - 0.02f), new Vector3(w * 0.38f, h * 0.56f, 0.04f), 0.01f, Quaternion.Euler(0f, 0f, -4f));
                    for (int a = -1; a <= 1; a += 2)
                    {
                        for (int b = -1; b <= 1; b += 2) k.Box(_dark, new Vector3(a * (w * 0.5f - 0.03f), h * 0.5f, b * (d * 0.5f - 0.03f)), new Vector3(0.12f, h + 0.02f, 0.12f), 0.01f);
                        k.Tube(_steel, 0.024f, new Vector3(a * (w * 0.5f + 0.01f), h * 0.6f, -0.18f), new Vector3(a * (w * 0.5f + 0.09f), h * 0.68f, -0.18f), new Vector3(a * (w * 0.5f + 0.09f), h * 0.68f, 0.18f), new Vector3(a * (w * 0.5f + 0.01f), h * 0.6f, 0.18f));
                    }
                    break;
                case "tech":
                    for (int i = 0; i < 4; i++) k.Box(_dark, new Vector3(-0.2f, h * (0.3f + i * 0.13f), f - 0.012f), new Vector3(0.5f, 0.045f, 0.02f), 0f);
                    k.Box(_bulbCool, new Vector3(0.34f, h * 0.66f, f - 0.015f), new Vector3(0.12f, 0.06f, 0.03f), 0f);
                    k.Box(_bulb, new Vector3(0.34f, h * 0.48f, f - 0.015f), new Vector3(0.12f, 0.06f, 0.03f), 0f);
                    break;
                case "safe":
                    k.Box(_steel, new Vector3(0f, h * 0.5f, f - 0.02f), new Vector3(w * 0.8f, h * 0.8f, 0.06f), 0.03f);
                    k.Cyl(_brass, new Vector3(-0.14f, h * 0.52f, f - 0.04f), new Vector3(-0.14f, h * 0.52f, f - 0.12f), 0.14f, -1f, 18);
                    for (int i = 0; i < 3; i++) k.Box(_brass, new Vector3(0.24f, h * 0.52f, f - 0.08f), new Vector3(0.3f, 0.035f, 0.035f), 0.01f, Quaternion.Euler(0f, 0f, i * 60f));
                    for (int e = -1; e <= 1; e += 2) k.Box(_brass, new Vector3(e * (w * 0.5f - 0.04f), h * 0.5f, f - 0.005f), new Vector3(0.1f, h, 0.06f), 0.02f);
                    break;
            }
        }

        /// <summary>Lid with its origin on the hinge at the back edge.</summary>
        private static void CrateLid(PropKit k, string kind, Vector3 s)
        {
            float w = s.x, d = s.z, h = s.y * 0.22f + 0.06f;
            var c = new Vector3(0f, h * 0.5f, -d * 0.47f);
            Material m = CrateMaterial(kind);
            k.Box(m, c, new Vector3(w + 0.05f, h, d + 0.05f), kind == "food" ? 0.08f : 0.035f);
            Vector3 top = c + Vector3.up * (h * 0.5f + 0.006f);
            float f = -d * 0.97f - 0.03f;
            switch (kind)
            {
                case "general":
                    for (int i = 0; i < 5; i++) k.Box(_woodDark, top + new Vector3(0f, -0.004f, -d * 0.4f + i * d * 0.2f), new Vector3(w, 0.008f, 0.02f), 0f);
                    for (int e = -1; e <= 1; e += 2) k.Box(_woodDark, top + new Vector3(e * w * 0.36f, 0.01f, 0f), new Vector3(0.13f, 0.04f, d + 0.04f), 0.012f);
                    k.Box(_steel, new Vector3(0f, 0.04f, f - 0.02f), new Vector3(0.16f, 0.2f, 0.03f), 0.01f);
                    break;
                case "weapon":
                case "smuggler":
                    for (int e = -1; e <= 1; e += 2)
                    {
                        k.Box(_dark, c + new Vector3(e * w * 0.32f, 0f, 0f), new Vector3(0.09f, h + 0.03f, d + 0.09f), 0.015f);
                        k.Box(_steel, new Vector3(e * w * 0.32f, 0.02f, f - 0.04f), new Vector3(0.12f, 0.17f, 0.04f), 0.01f);
                    }
                    k.Picture(_stencilCargo, top + new Vector3(0f, 0.004f, 0f), 1.02f, 0.32f, Quaternion.Euler(90f, 0f, 0f));
                    break;
                case "meds":
                    k.Box(_red, top, new Vector3(0.62f, 0.02f, 0.2f), 0f);
                    k.Box(_red, top, new Vector3(0.2f, 0.021f, 0.62f), 0f);
                    k.Box(_steel, new Vector3(0f, 0.03f, f - 0.02f), new Vector3(0.2f, 0.14f, 0.04f), 0.01f);
                    break;
                case "food":
                    k.Box(_cream, top + Vector3.down * 0.02f, new Vector3(w * 0.72f, 0.05f, d * 0.72f), 0.02f);
                    k.Tube(_steel, 0.025f, new Vector3(-0.24f, 0.03f, f), new Vector3(-0.24f, 0.03f, f - 0.09f), new Vector3(0.24f, 0.03f, f - 0.09f), new Vector3(0.24f, 0.03f, f));
                    break;
                case "garage":
                    k.Tube(_steel, 0.026f, top + new Vector3(-0.3f, 0f, 0f), top + new Vector3(-0.3f, 0.12f, 0f), top + new Vector3(0.3f, 0.12f, 0f), top + new Vector3(0.3f, 0f, 0f));
                    k.Box(_steel, new Vector3(0f, 0.02f, f - 0.02f), new Vector3(0.14f, 0.16f, 0.04f), 0.01f);
                    break;
                case "redx": // nailed up with two irons and marked like the door of the house
                    for (int e = -1; e <= 1; e += 2) k.Box(_dark, c + new Vector3(e * w * 0.36f, 0f, 0f), new Vector3(0.13f, h + 0.03f, d + 0.09f), 0.015f);
                    for (int e = -1; e <= 1; e += 2) k.Box(_red, top + new Vector3(0f, 0.002f + (e + 1) * 0.003f, 0f), new Vector3(0.74f, 0.012f, 0.13f), 0f, Quaternion.Euler(0f, e * 42f, 0f));
                    break;
                case "motel": // folded clothes on a runner
                    k.Box(_fabricCream, top + Vector3.up * 0.004f, new Vector3(w * 0.5f, 0.02f, d + 0.02f), 0.005f);
                    k.Box(_fabricBlue, top + new Vector3(-0.14f, 0.07f, 0.1f), new Vector3(0.4f, 0.12f, 0.34f), 0.05f, Quaternion.Euler(0f, 8f, 0f));
                    k.Box(_fabricRust, top + new Vector3(-0.12f, 0.16f, 0.1f), new Vector3(0.36f, 0.08f, 0.3f), 0.035f, Quaternion.Euler(0f, -6f, 0f));
                    k.Cyl(_brass, top + new Vector3(0.32f, 0f, 0.12f), top + new Vector3(0.32f, 0.22f, 0.12f), 0.07f, 0.04f, 10);
                    break;
                case "scrap":
                    k.Box(_steel, top + new Vector3(-w * 0.16f, 0.004f, 0.06f), new Vector3(w * 0.52f, 0.03f, d * 0.6f), 0.008f, Quaternion.Euler(0f, 5f, 0f));
                    k.Ring(_rubber, top + new Vector3(0.28f, 0.07f, -0.16f), Vector3.up, 0.17f, 0.06f, 14);
                    k.Cyl(_rustPaint, top + new Vector3(-0.42f, 0.06f, 0.28f), top + new Vector3(0.2f, 0.06f, 0.36f), 0.05f, -1f, 9);
                    k.Box(_dark, new Vector3(0f, 0.03f, f - 0.02f), new Vector3(0.2f, 0.18f, 0.04f), 0.01f);
                    break;
                case "tech":
                    for (int e = -1; e <= 1; e += 2) k.Box(_dark, c + new Vector3(e * (w * 0.5f - 0.05f), 0f, 0f), new Vector3(0.16f, h + 0.03f, d + 0.08f), 0.03f);
                    k.Box(_amber, top, new Vector3(0.44f, 0.014f, 0.26f), 0f);
                    k.Box(_black, top + new Vector3(0f, 0.004f, 0f), new Vector3(0.34f, 0.014f, 0.16f), 0f);
                    break;
                case "safe":
                    for (int a = -1; a <= 1; a += 2)
                    {
                        k.Box(_brass, top + new Vector3(a * (w * 0.5f - 0.04f), 0f, 0f), new Vector3(0.12f, 0.03f, d + 0.06f), 0.01f);
                        k.Box(_brass, top + new Vector3(0f, 0f, a * (d * 0.5f - 0.04f)), new Vector3(w + 0.05f, 0.03f, 0.12f), 0.01f);
                    }
                    k.Ball(_tail, top + new Vector3(0f, 0.03f, 0f), new Vector3(0.2f, 0.12f, 0.2f), 10); // red lamp: locked
                    break;
            }
        }

        // ------------------------------------------------------------------ hazards and machines

        internal static void GasDrum(PropKit k)
        {
            k.Cyl(_gas, new Vector3(0f, 0.08f, 0f), new Vector3(0f, 1.0f, 0f), 0.42f, -1f, 22, 0.08f);
            k.Ball(_gas, new Vector3(0f, 0.98f, 0f), new Vector3(0.8f, 0.34f, 0.8f), 18);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.12f, 0f), 0.36f, -1f, 20);
            foreach (float y in new[] { 0.36f, 0.72f }) k.Ring(_gas, new Vector3(0f, y, 0f), Vector3.up, 0.42f, 0.025f, 22);
            k.Cyl(_hazard, new Vector3(0f, 0.46f, 0f), new Vector3(0f, 0.62f, 0f), 0.428f, -1f, 22, 0f);
            k.Ring(_steel, new Vector3(0f, 1.27f, 0f), Vector3.up, 0.21f, 0.028f, 16);
            for (int i = 0; i < 3; i++)
            {
                Vector3 r = Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 0.21f;
                k.Cyl(_steel, r + Vector3.up * 1.05f, r + Vector3.up * 1.27f, 0.025f, -1f, 6);
            }
            k.Cyl(_brass, new Vector3(0f, 1.1f, 0f), new Vector3(0f, 1.26f, 0f), 0.05f, -1f, 10);
        }

        internal static void VaultDoor(PropKit k)
        {
            k.Box(_steel, Vector3.zero, new Vector3(3.1f, 3.2f, 0.46f), 0.05f);
            foreach (float f in new[] { -1f, 1f })
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Box(_brass, new Vector3(s * 1.44f, 0f, f * 0.24f), new Vector3(0.2f, 3.2f, 0.08f), 0.03f);
                    k.Box(_brass, new Vector3(0f, s * 1.5f, f * 0.24f), new Vector3(3.08f, 0.2f, 0.08f), 0.03f);
                    for (int i = 0; i < 4; i++) k.Ball(_dark, new Vector3(s * 1.44f, -1.05f + i * 0.7f, f * 0.29f), Vector3.one * 0.13f, 8);
                }
                k.Cyl(_dark, new Vector3(0f, 0.1f, f * 0.22f), new Vector3(0f, 0.1f, f * 0.34f), 0.78f, -1f, 28);
                k.Ring(_brass, new Vector3(0f, 0.1f, f * 0.42f), Vector3.forward, 0.52f, 0.05f, 24);
                for (int i = 0; i < 3; i++) k.Box(_brass, new Vector3(0f, 0.1f, f * 0.42f), new Vector3(1.02f, 0.07f, 0.06f), 0.02f, Quaternion.Euler(0f, 0f, i * 60f));
                k.Box(_hazard, new Vector3(0f, -1.18f, f * 0.235f), new Vector3(2.6f, 0.3f, 0.02f), 0f);
            }
            k.Box(_brass, new Vector3(0f, 1.6f, 0f), new Vector3(3.1f, 0.06f, 0.5f), 0.02f);
            k.Ball(_tail, new Vector3(0f, 1.66f, -0.1f), new Vector3(0.3f, 0.18f, 0.3f), 10);
        }

        private static void Generator(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.12f, 0f), new Vector3(2.4f, 0.2f, 1.6f), 0.03f);
            k.Box(_amber, new Vector3(-0.1f, 0.9f, 0f), new Vector3(2.05f, 1.4f, 1.36f), 0.09f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(-0.55f, 0.55f + i * 0.13f, -0.69f), new Vector3(0.8f, 0.06f, 0.03f), 0.01f);
            k.Box(_black, new Vector3(0.45f, 1.0f, -0.7f), new Vector3(0.7f, 0.56f, 0.06f), 0.03f);
            k.Picture(_screen, new Vector3(0.36f, 1.1f, -0.735f), 0.36f, 0.22f);
            for (int i = 0; i < 3; i++) k.Cyl(i == 0 ? _red : _green, new Vector3(0.25f + i * 0.18f, 0.84f, -0.72f), new Vector3(0.25f + i * 0.18f, 0.84f, -0.76f), 0.05f, -1f, 10);
            k.Box(_hazard, new Vector3(0f, 0.3f, -0.7f), new Vector3(2.0f, 0.16f, 0.02f), 0f);
            k.Cyl(_dark, new Vector3(0.55f, 1.58f, 0f), new Vector3(0.55f, 1.68f, 0f), 0.52f, -1f, 24);
            k.Ring(_steel, new Vector3(0.55f, 1.72f, 0f), Vector3.up, 0.5f, 0.045f, 24);
            k.Cyl(_rust, new Vector3(-0.85f, 1.5f, -0.45f), new Vector3(-0.85f, 2.4f, -0.45f), 0.11f, -1f, 14);
            k.Cyl(_dark, new Vector3(-0.85f, 2.4f, -0.45f), new Vector3(-0.85f, 2.52f, -0.45f), 0.17f, -1f, 14);
            k.Cyl(_steel, new Vector3(0f, 1.55f, 0.55f), new Vector3(0f, 1.8f, 0.55f), 0.1f, -1f, 10);
            for (int i = 0; i < 3; i++) k.Tube(_black, 0.045f, new Vector3(-1.1f, 0.5f + i * 0.14f, 0.3f - i * 0.2f), new Vector3(-1.7f, 0.12f, 0.2f - i * 0.2f), new Vector3(-2.6f, 0.06f, -0.6f - i * 0.12f));
        }

        private static void GeneratorFan(PropKit k)
        {
            k.Cyl(_steel, new Vector3(0f, -0.06f, 0f), new Vector3(0f, 0.08f, 0f), 0.12f, -1f, 14);
            for (int i = 0; i < 5; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 72f, 0f);
                k.Box(_steel, q * new Vector3(0.26f, 0f, 0f), new Vector3(0.36f, 0.03f, 0.2f), 0.01f, q * Quaternion.Euler(24f, 0f, 0f));
            }
        }

        // ------------------------------------------------------------------ manholes

        internal static void ManholeCollar(PropKit k)
        {
            k.Ring(_wall, new Vector3(0f, -0.02f, 0f), Vector3.up, 2.05f, 0.13f, 36);
            for (int i = 0; i < 12; i++)
            {
                Quaternion q = Quaternion.Euler(0f, i * 30f, 0f);
                k.Box(i % 2 == 0 ? _hazard : _wall, q * new Vector3(0f, 0.04f, 2.35f), new Vector3(0.95f, 0.07f, 0.4f), 0.02f, q);
            }
        }

        internal static void ManholeLid(PropKit k)
        {
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.12f, 0f), 1.325f, -1f, 40, 0.03f);
            k.Cyl(_tread, new Vector3(0f, 0.1f, 0f), new Vector3(0f, 0.135f, 0f), 1.14f, -1f, 40, 0.01f);
            k.Ring(_steel, new Vector3(0f, 0.125f, 0f), Vector3.up, 1.22f, 0.035f, 40);
            k.Ring(_steel, new Vector3(0f, 0.135f, 0f), Vector3.up, 0.62f, 0.028f, 30);
            k.Picture(_stencilPaw, new Vector3(0f, 0.142f, 0f), 0.95f, 0.95f, Quaternion.Euler(90f, 0f, 0f));
            for (int i = 0; i < 8; i++)
            {
                Vector3 r = Quaternion.Euler(0f, i * 45f + 22f, 0f) * Vector3.forward * 0.9f;
                k.Cyl(_void, r + Vector3.up * 0.13f, r + Vector3.up * 0.142f, 0.065f, -1f, 10, 0f);
            }
        }
    }
}
#endif
