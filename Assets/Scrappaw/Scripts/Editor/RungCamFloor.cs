#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // What can be used, sprung or hidden in: broken bridges, the strong room, traps, thickets and dry branches.
    public static partial class RungCamBuilder
    {
        // ------------------------------------------------------------------ bridges

        /// <summary>Two solid ends, and a middle that is there while the NavMesh is made and falls in when the raid starts.</summary>
        private static void BuildBridges()
        {
            for (int i = 0; i < RungCamLayout.Bridges.Length; i++)
            {
                string piece = "Bridge_" + (i + 1);
                TerrainPiece p = System.Array.Find(Map.pieces, t => t.name == piece);
                float end = p.size.y * 0.5f - BrokenBridge.HalfGap;
                void Deck(Transform parent, float z, float length)
                {
                    var go = new GameObject(piece);
                    go.transform.SetParent(parent, false);
                    go.transform.localPosition = new Vector3(0f, -0.11f, z);
                    go.AddComponent<BoxCollider>().size = new Vector3(p.size.x, 0.22f, length);
                }
                var root = new GameObject("BrokenBridge_" + (i + 1));
                root.transform.SetParent(_map, false);
                root.transform.position = new Vector3(p.center.x, p.high, p.center.y);
                foreach (float side in new[] { -1f, 1f }) Deck(root.transform, side * (BrokenBridge.HalfGap + end * 0.5f), end);
                var mended = new GameObject("Mended").transform;
                mended.SetParent(root.transform, false);
                Deck(mended, 0f, BrokenBridge.HalfGap * 2f);

                var reach = root.AddComponent<BoxCollider>();
                reach.isTrigger = true;
                reach.center = new Vector3(0f, 0.8f, 0f);
                reach.size = new Vector3(p.size.x, 1.6f, 4f);
                var hole = root.AddComponent<NavMeshObstacle>();
                hole.shape = NavMeshObstacleShape.Box;
                hole.size = new Vector3(p.size.x + 0.4f, 1f, BrokenBridge.HalfGap * 2f);
                hole.carving = true;
                var bridge = root.AddComponent<BrokenBridge>();
                bridge.piece = piece;
                bridge.mended = mended.gameObject;
            }
        }

        private static void DressBridges()
        {
            foreach (BrokenBridge b in Object.FindObjectsByType<BrokenBridge>(FindObjectsSortMode.None))
            {
                Vector3 at = b.transform.position;
                BridgeEnds(Put(at.x, at.z, 0f, at.y), at.x);
                Model planks = Shared("BridgeMend", k => BridgeMend(k, 3f));
                Place(planks, "Planks", b.mended.transform, at, 0f, Vector3.one);
            }
        }

        // ------------------------------------------------------------------ strong room: the western bay of the sawmill

        private const float VaultX = -21.8f, VaultZ = 74f;

        private static void BuildVault(Transform root)
        {
            LockedDoor door = ScrappawSetupEditor.BuildVipVaultDoor(root, On(VaultX, VaultZ, 0f));
            door.name = "LockedDoor_Sawmill";
            door.doorName = "Phòng Két Quân Nhu";
            door.requiredKeyId = "sawmill_vault";
            door.allowAxeBreach = false;
            door.slideDistance = 3.1f;
            door.questIdOnOpen = "q15_sawvault";
            door.room = RungCamLayout.VaultFloor;
        }

        /// <summary>The panel's origin is in its middle, that of the model at its foot.</summary>
        internal static void StrongRoomDoor(PropKit k)
        {
            k.At(new Vector3(0f, -1.6f, 0f), Quaternion.identity);
            StrongDoor(k);
        }

        private static void DressVault()
        {
            float y = RungCamLayout.SawmillFloor;
            // Front wall with a doorway of 3.2 m, seen through when the cat is inside
            foreach (var (x0, x1) in new[] { (-27.2f, VaultX - 1.6f), (VaultX + 1.6f, -16.4f) })
            {
                float w = x1 - x0, x = (x0 + x1) * 0.5f;
                Building("VaultFront", x, VaultZ, k => BrickWall(k, Vector3.zero, 0f, w, false), Span(-w * 0.5f, w * 0.5f, 0f, 3.1f, -0.4f, 0.4f));
                Block("Mill_VaultFront", x, y, VaultZ, 0f, new Vector3(w, 3f, 0.8f));
            }
            PropKit sign = Put(VaultX, VaultZ - 0.44f, 0f, y);
            sign.Picture(_stencilCargo, new Vector3(-3.6f, 1.7f, 0f), 1.1f, 1.1f);
            sign.Picture(_stencilPaw, new Vector3(3.6f, 1.7f, 0f), 1f, 1f);
            sign.Box(_dark, new Vector3(0f, 2.72f, 0.44f), new Vector3(3.5f, 0.5f, 0.5f), 0.03f);
            sign.Box(_hazard, new Vector3(0f, 2.72f, 0.18f), new Vector3(3.3f, 0.2f, 0.02f), 0f);
            // Army supplies
            Prop(-25.2f, 85.2f, 0f, MillShelf, new Vector3(2.4f, 1.9f, 0.6f), "Shelf");
            Prop(-26.6f, 79f, 90f, MillShelf, new Vector3(2.4f, 1.9f, 0.6f), "Shelf");
            Prop(-25.6f, 75.4f, 0f, k =>
            {
                for (int i = 0; i < 9; i++) AmmoTin(k, new Vector3(-0.7f + i % 3 * 0.66f, i / 3 * 0.22f, (i % 2) * 0.06f), i * 37 % 14 - 7f, i % 4 == 1 ? _rustPaint : _steel);
            }, new Vector3(2f, 0.7f, 0.6f), "Tins");
        }

        // ------------------------------------------------------------------ forest floor

        private static void BuildForestFloor()
        {
            var root = new GameObject("ForestFloor").transform;
            root.SetParent(_room, false);
            Material glow = Additive("TrapGlint", "SoftDot.png", Palette.UiTextLight * 0.16f);

            for (int i = 0; i < RungCamLayout.Thickets.Length; i++)
            {
                Vector3 t = RungCamLayout.Thickets[i];
                int kind = i % 3;
                Spot("Thicket", t, 1.9f);
                Place(Shared("Thicket" + kind, k => Thicket(k, kind)), "Thicket", root, On(t.x, t.y, 0f), t.z, Vector3.one).AddComponent<StealthBush>();
            }
            for (int i = 0; i < RungCamLayout.Twigs.Length; i++)
            {
                Vector3 t = RungCamLayout.Twigs[i];
                int kind = i % 2;
                Spot("Twigs", t, 1.4f);
                Place(Shared("Twigs" + kind, k => TwigPatch(k, kind)), "Twigs", root, On(t.x, t.y, 0f), t.z, Vector3.one).AddComponent<TwigPatch>();
            }
            foreach (Vector3 t in RungCamLayout.Traps)
            {
                Spot("Trap", t, 0.9f);
                var go = new GameObject("ForestTrap");
                go.transform.SetParent(root, false);
                go.transform.SetPositionAndRotation(On(t.x, t.y, 0f), Quaternion.Euler(0f, t.z, 0f));
                var reach = go.AddComponent<SphereCollider>();
                reach.isTrigger = true;
                reach.radius = 0.6f;
                var trap = go.AddComponent<ForestTrap>();
                trap.open = Place(Shared("TrapOpen", TrapOpen), "Open", go.transform, go.transform.position, t.z, Vector3.one);
                trap.shut = Place(Shared("TrapShut", TrapShut), "Shut", go.transform, go.transform.position, t.z, Vector3.one);
                trap.shut.SetActive(false);
                var g = GameObject.CreatePrimitive(PrimitiveType.Quad); // a glint, so that it can be seen at night
                Object.DestroyImmediate(g.GetComponent<Collider>());
                g.name = "Glint";
                g.transform.SetParent(go.transform, false);
                g.transform.localPosition = new Vector3(0f, 0.2f, 0f);
                g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                g.transform.localScale = Vector3.one * 1.9f;
                var r = g.GetComponent<MeshRenderer>();
                r.sharedMaterial = glow;
                r.shadowCastingMode = ShadowCastingMode.Off;
                trap.glint = g;
            }
            new GameObject("ForestAmbience").AddComponent<ForestAmbience>();
        }

        /// <summary>Keeps plants away, and speaks up when something else is there already.</summary>
        private static void Spot(string what, Vector3 at, float radius)
        {
            if (!Calm(at.x, at.y, radius * 0.6f) || Map.InStream(at.x, at.y) != (Map.Top(at.x, at.y) < 0f)) Debug.LogWarning($"[SCRAPPAW] No room for {what} at {at.x}, {at.y}");
            Taken.Add(new Vector3(at.x, at.y, radius));
        }
    }
}
#endif
