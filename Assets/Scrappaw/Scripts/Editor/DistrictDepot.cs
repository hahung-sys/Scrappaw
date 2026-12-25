#if UNITY_EDITOR
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Gameplay.HemChoCuLayout;

namespace Scrappaw.Editor
{
    // Cutaway below the quay. Low cross-walls keep the room and both ramp mouths visible from the south.
    public static partial class DistrictBuilder
    {
        private const float GrenadeBenchX = 105.9f, GrenadeBenchZ = -28.5f;

        private static void BuildDepot()
        {
            _base = DepotY;
            for (float z = DepotSouth; z < DepotNorth; z += 14f)
            {
                float to = Mathf.Min(z + 14f, DepotNorth);
                float length = to - z, mid = (z + to) * 0.5f;
                DepotWall(DepotWest + 0.25f, mid, length, -90f, 3.3f);
                DepotWall(DepotEast - 0.25f, mid, length, 90f, 3.3f);
            }
            foreach (float z in new[] { DepotSouth, DepotNorth })
            {
                float left = DepotRampX - DepotRampWidth * 0.5f, right = DepotRampX + DepotRampWidth * 0.5f;
                float yaw = z == DepotSouth ? 180f : 0f;
                DepotWall((DepotWest + left) * 0.5f, z, left - DepotWest, yaw);
                DepotWall((right + DepotEast) * 0.5f, z, DepotEast - right, yaw);
            }
            foreach (TerrainPiece p in EastPieces)
                if (!p.deck) BuildDepotRamp(p);

            // Leave clear masonry returns on both sides of the generic breakable panel.
            const float panelHalf = CrackedWall.Width * 0.5f;
            DepotWall((DepotStoreX + DepotStoreGapX - panelHalf) * 0.5f, DepotStoreSouth, DepotStoreGapX - panelHalf - DepotStoreX, 0f);
            DepotWall((DepotStoreGapX + panelHalf + DepotEast) * 0.5f, DepotStoreSouth, DepotEast - DepotStoreGapX - panelHalf, 0f);
            DepotWall((DepotStoreX + DepotEast) * 0.5f, DepotStoreNorth, DepotEast - DepotStoreX, 0f);
            DepotWall(DepotStoreX, (DepotStoreSouth + DepotStoreNorth) * 0.5f, DepotStoreNorth - DepotStoreSouth, -90f);

            DepotRack(105.55f, -10.7f, 90f);
            DepotRack(105.54f, -39.6f, 90f);
            DepotRack(120.7f, -38.7f, 90f);
            DepotRack(120.7f, -19.4f, 90f);
            foreach (float z in new[] { -7.35f, -9.23f })
            {
                ServerRack(Put(120.54f, z, 90f, 1.3f));
                Block(120.54f, z, 1.76f, 2.6f, 1.36f, 90f);
            }

            Generator(Put(105.33f, 0.1f, 90f));
            Block(105.33f, 0.1f, 2.4f, 2.42f, 1.6f, 90f);
            VaultDoor(Put(120.97f, 5.9f, 90f, 1.6f));
            Put(121.36f, 5.9f, 90f).Box(_wall, new Vector3(0f, 0.16f, 0f), new Vector3(3.3f, 0.32f, 0.61f), 0.035f);
            Block(120.97f, 5.9f, 3.1f, 3.2f, 0.85f, 90f);

            SortingBench(Put(105.9f, -24.5f, 90f), true);
            Block(105.9f, -24.5f, 2.7f, 1.04f, 0.85f, 90f);
            SortingBench(Put(GrenadeBenchX, GrenadeBenchZ, 90f), false);
            Block(GrenadeBenchX, GrenadeBenchZ, 2.7f, 1.04f, 0.85f, 90f);

            Drums((120.1f, -30.3f), (121f, -30.8f), (121f, -29.8f));
            Block(120.59f, -30.3f, 1.65f, 1f, 1.65f);
            Pallets(120.05f, 0.55f, 5f);
            Tyres(105f, -15.5f, 2);
            Block(105f, -15.5f, 0.85f, 0.74f, 0.85f);

            // Sorting line in the middle of the hall: something to hide behind, with a way around it on both sides
            foreach (float x in new[] { 111.9f, 114.7f })
            {
                SortingBench(Put(x, -8.4f), x < 113f);
                Block(x, -8.4f, 2.7f, 1.04f, 0.85f);
            }
            Forklift(Put(117.2f, 4.2f, 205f));
            Block(117.2f, 4.2f, 1.5f, 2f, 3.2f, 205f);
            Pallets(105.4f, 8.6f, -4f);
            Drums((118.2f, 10.2f), (119f, 10.6f), (118.9f, 9.7f));
            Block(118.7f, 10.15f, 1.65f, 1f, 1.65f);
            Pallets(112.4f, -29.9f, 9f);
            Tyres(120.9f, 8.6f, 3);
            Block(120.9f, 8.6f, 0.9f, 1.1f, 0.9f);

            DepotServices();
            for (int i = 0; i < 23; i++)
            {
                float x = Rand(104.15f, 120.85f), z = Rand(-34.3f, 2.6f);
                if (Mathf.Abs(z - DepotStoreSouth) < 0.8f || Mathf.Abs(z - DepotStoreNorth) < 0.8f) continue;
                float w = Rand(1f, 2.4f);
                GroundDecal(i % 4 == 0 ? _rustStain : _wetPatch, x, z, w, w * 0.69f, Rand(0f, 180f), DepotY + 0.004f + i % 3 * 0.002f);
            }
            foreach (float z in new[] { -34.5f, -23f, -11.5f, 1.5f })
            {
                PropKit k = Put(109.25f, z);
                k.Box(_void, new Vector3(0f, 0.005f, 0f), new Vector3(0.46f, 0.01f, 1.17f), 0.012f);
                for (int i = 0; i < 7; i++)
                    k.Box(_steel, new Vector3(0f, 0.014f, (i - 3) * 0.16f), new Vector3(0.48f, 0.021f, 0.05f), 0.008f);
            }
            _base = 0f;
        }

        private static void DepotWall(float x, float z, float length, float yaw, float height = CrackedWall.Height)
        {
            VaultWall(Put(x, z, yaw, height * 0.5f), new Vector3(length, height, 0.5f));
            Block(x, z, length, height, 0.5f, yaw);
        }

        private static void DepotRack(float x, float z, float yaw)
        {
            StorageRack(Put(x, z, yaw, 1.3f));
            Block(x, z, 6.48f, 2.6f, 1.48f, yaw);
        }

        private static void BuildDepotRamp(TerrainPiece p)
        {
            float pitch = -Mathf.Atan2(p.high - p.low, p.size.y) * Mathf.Rad2Deg;
            Quaternion slope = Quaternion.Euler(pitch, 0f, 0f);
            var foot = new Vector3(p.center.x, (p.low + p.high) * 0.5f, p.center.y);
            float length = Mathf.Sqrt(p.size.y * p.size.y + (p.high - p.low) * (p.high - p.low));
            Vector3 size = new Vector3(p.size.x, 0.33f, length);
            Vector3 center = foot + slope * Vector3.down * (size.y * 0.5f);
            Pavement(K(foot).At(center, slope), size, _yard, false);
            Solid(center, size, p.name).transform.rotation = slope;

            PropKit k = K(foot).At(foot, slope);
            for (int i = 0; i < 6; i++)
                k.Box(_tread, new Vector3(0f, 0.009f, (i - 2.5f) * 1.18f), new Vector3(p.size.x - 0.52f, 0.018f, 0.08f), 0.005f);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = p.center.x + side * (p.size.x * 0.5f + 0.16f);
                float d = p.size.y - 0.18f;
                DepotWall(x, p.center.y, d, side < 0f ? -90f : 90f, 2.9f);
                k = K(foot).At(foot, slope);
                k.Box(_hazard, new Vector3(side * (p.size.x * 0.5f - 0.19f), 0.009f, 0f),
                    new Vector3(0.17f, 0.02f, length - 0.14f), 0.004f);
            }
        }

        private static void DepotServices()
        {
            foreach (var (x, z, wallX) in new[] { (106.8f, -32.2f, 103.33f), (118.6f, -29.2f, 121.67f), (118.7f, -20.2f, 121.67f),
                (106.6f, -16.5f, 103.33f), (118.65f, -7.6f, 121.67f), (106.8f, 0.3f, 103.33f) })
            {
                var p = new Vector3(x, DepotY + 2.66f, z);
                K(p).Tube(_dark, 0.049f, new Vector3(wallX, p.y - 0.32f, z), new Vector3(wallX, p.y + 0.44f, z),
                    p + Vector3.up * 0.44f, p + Vector3.up * 0.21f);
                HangingLantern(p, below: true);
            }

            for (float z = -41f; z < 10f; z += 4.4f)
            {
                float length = Mathf.Min(4.4f, 10f - z);
                PropKit k = Put(103.64f, z + length * 0.5f);
                foreach (float y in new[] { 0.42f, 0.76f })
                {
                    k.Cyl(y > 0.5f ? _rust : _teal, new Vector3(0f, y, -length * 0.5f), new Vector3(0f, y, length * 0.5f), 0.12f, -1f, 10);
                    k.Ring(_steel, new Vector3(0f, y, 0f), Vector3.forward, 0.13f, 0.025f, 10);
                    k.Box(_dark, new Vector3(-0.12f, y, 0f), new Vector3(0.24f, 0.14f, 0.09f), 0.02f);
                }
            }
        }

        internal static void SortingBench(PropKit k, bool equipment)
        {
            k.Box(_woodDark, new Vector3(0f, 0.96f, 0f), new Vector3(2.7f, 0.16f, 0.85f), 0.035f);
            k.Box(_steel, new Vector3(0f, 0.23f, 0f), new Vector3(2.42f, 0.1f, 0.68f), 0.02f);
            foreach (float x in new[] { -1.2f, 1.2f })
                foreach (float z in new[] { -0.33f, 0.33f })
                    k.Box(_teal, new Vector3(x, 0.47f, z), new Vector3(0.105f, 0.94f, 0.1f), 0.015f);
            CrateAt(k, new Vector3(0.71f, 0.28f, 0f), 0.48f);
            if (!equipment) return;
            k.Box(_dark, new Vector3(0.8f, 1.19f, 0.03f), new Vector3(0.52f, 0.3f, 0.45f), 0.05f);
            k.Picture(_screen, new Vector3(0.8f, 1.2f, -0.2f), 0.36f, 0.19f);
            foreach (float x in new[] { -1.07f, -0.75f, -0.42f })
                k.Ring(_steel, new Vector3(x, 1.054f, 0.15f), Vector3.up, 0.08f, 0.025f, 8);
        }

        private static void BuildEastYards()
        {
            float signZ = 12.36f;
            PropKit k = Put(DepotRampX, signZ);
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * 3.86f;
                k.Box(_brick, new Vector3(x, 1.89f, 0f), new Vector3(0.62f, 3.78f, 0.54f), 0.035f);
                k.Box(_wall, new Vector3(x, 3.81f, 0f), new Vector3(0.72f, 0.13f, 0.65f), 0.025f);
                Block(DepotRampX + x, signZ, 0.62f, 3.78f, 0.54f);
            }
            k.Box(_dark, new Vector3(0f, 3.53f, 0f), new Vector3(7.71f, 0.19f, 0.22f), 0.025f);
            EastSign(k, new Vector3(0f, 3.54f, -0.14f), 3.5f, 160f / 768f, _boardDepot);
            EastSign(Put(DepotRampX, signZ, 180f), new Vector3(0f, 3.54f, -0.14f), 3.5f, 160f / 768f, _boardDepot);
            HangingLantern(new Vector3(DepotRampX - 2.8f, 3.2f, signZ), below: true);
            HangingLantern(new Vector3(DepotRampX + 2.8f, 3.2f, signZ), below: true);

            Bench(115.7f, 25.5f, 180f);
            Block(115.7f, 25.5f, 2.6f, 1.05f, 0.83f);
            Dumpster(Put(121.5f, 23.1f, 90f), _teal);
            Block(121.5f, 23.1f, 2.35f, 1.44f, 1.5f, 90f);
            Handcart(Put(119.3f, 17.68f, 24f));
            Block(119.3f, 17.68f, 2f, 1.27f, 1.2f, 24f);
            Planter(121.65f, 13.7f);
            Pallets(118.72f, -58.25f, 6f);
            Drums((121.05f, -54.1f), (121.8f, -54.6f));
            Block(121.4f, -54.35f, 1.65f, 1f, 1.55f);
            Dumpster(Put(105.5f, -61.4f), _rustPaint);
            Block(105.5f, -61.4f, 2.4f, 1.44f, 1.6f);
            Tyres(119.9f, -63f, 3);
            Block(119.9f, -63f, 0.9f, 1.1f, 0.9f);
            foreach (var (x, z) in new[] { (119.7f, 25.5f), (121.2f, -46.6f), (104.4f, -52.2f) })
                LampPost(new Vector3(x, 0f, z), new Vector3(x - 0.87f, 3.7f, z + 0.85f));

            for (int i = 0; i < 13; i++)
            {
                float x = Rand(104.5f, 120.7f), z = i % 2 == 0 ? Rand(14f, 25f) : Rand(-62.3f, -47.5f);
                GroundDecal(i % 3 == 0 ? _leaves : _wetPatch, x, z, Rand(1.25f, 2.9f), Rand(0.82f, 1.65f), Rand(0f, 180f), 0.004f + i % 3 * 0.002f);
            }
            foreach (float z in new[] { 15.4f, -47.15f }) GroundDecal(_stencilSlow, DepotRampX, z, 4.4f, 1.8f, 0f, 0.009f);

            BuildE5Headwall();
        }

        private static void BuildE5Headwall()
        {
            const float z = E5Z - 4.15f;
            PropKit k = Put(E5X, z);
            k.Box(_wall, new Vector3(0f, 0.14f, 0f), new Vector3(5.8f, 0.28f, 1.24f), 0.055f);
            k.Box(_void, new Vector3(0f, 1.29f, 0f), new Vector3(3.41f, 2.25f, 0.29f), 0.07f);
            foreach (float x in new[] { -2.18f, 2.18f })
            {
                k.Box(_brick, new Vector3(x, 1.4f, 0f), new Vector3(1.05f, 2.8f, 1.14f), 0.05f);
                k.Box(_wall, new Vector3(x, 1.4f, 0f), new Vector3(0.2f, 2.23f, 1.28f), 0.036f);
            }
            foreach (float face in new[] { -1f, 1f })
            {
                for (int i = -5; i <= 5; i++)
                    k.Cyl(i % 3 == 0 ? _rust : _steel, new Vector3(i * 0.307f, 0.28f, face * 0.27f),
                        new Vector3(i * 0.307f, 2.53f, face * 0.27f), 0.052f, -1f, 9);
                foreach (float y in new[] { 0.47f, 1.3f, 2.35f })
                    k.Box(_steel, new Vector3(0f, y, face * 0.33f), new Vector3(3.47f, 0.12f, 0.13f), 0.02f);
            }
            k.Box(_wall, new Vector3(0f, 2.63f, 0f), new Vector3(5.56f, 0.55f, 1.22f), 0.065f);
            k.Box(_wall, new Vector3(0f, 2.95f, 0f), new Vector3(5.8f, 0.135f, 1.34f), 0.033f);
            EastSign(k, new Vector3(0f, 2.64f, -0.65f), 2.6f, 160f / 768f, _boardDrainE5);
            EastSign(Put(E5X, z, 180f), new Vector3(0f, 2.64f, -0.65f), 2.6f, 160f / 768f, _boardDrainE5);
            Block(E5X, z, 5.5f, 3f, 1.25f);
            foreach (float x in new[] { E5X - 4.52f, E5X + 4.52f })
            {
                var p = new Vector3(x, 0.74f, z);
                var size = new Vector3(3.74f, 1.48f, 0.76f);
                Wall(p, size, _brick, _wall);
                Solid(p, size, "E5_Headwall");
            }
            k = Put(E5X, z);
            k.Cyl(_steel, new Vector3(-2.55f, 2.88f, -0.59f), new Vector3(-1.64f, 3.26f, -1.37f), 0.048f, -1f, 8);
            HangingLantern(new Vector3(E5X - 1.64f, 2.9f, z - 1.37f), below: true);
        }

        internal static void BuildEastLoot(Transform root)
        {
            var east = new GameObject("East_Loot").transform;
            east.SetParent(root, false);
            Crate("Thùng Dụng Cụ Bờ Kè", 105f, 24f, 0f, "garage", 2, false, Palette.PropContainer);
            Crate("Thùng Bảo Trì Sân Cống", 119.5f, -50f, 0f, "garage", 2, false, Palette.PropGasRed);
            Crate("Thùng Bo Mạch Nhập Kho", 105.3f, -5.4f, DepotY, "depot", 3, false, Palette.PropContainer);
            Crate("Hộp Linh Kiện Chờ Kiểm", 119.6f, -2.3f, DepotY, "depot", 2, false, Palette.PropContainer2);
            Crate("Thùng Hàng Phân Loại", 105.45f, -33.7f, DepotY, "depot", 3, false, Palette.PropCrateWood);
            Crate("Thùng Niêm Phong Kho Phụ", 115.9f, -21.6f, DepotY, "depot", 3, false, Palette.PropContainer);
            Crate("Hòm Máy Chủ Hầm Kho (Khóa)", 119.6f, -11.9f, DepotY, "depot_vip", 2, true, Palette.BossGold);
            Crate("Két Ký Gửi Kho Phụ (Khóa)", 118.8f, -24f, DepotY, "depot_vip", 3, true, Palette.BossGold);

            Pickup("wood", 88.1f, 16.2f);
            Pickup("wood", 88.8f, 21.9f);
            Pickup("wood", 86.9f, -34.7f);
            Pickup("wood", 85.6f, -34.8f);
            Pickup("metal_pipe", 88.15f, -27.7f);
            Pickup("metal_pipe", 86.6f, -27.45f);
            Pickup("pcb", 105.75f, -19.1f, DepotY);
            Pickup("ssd_drive", 120f, -33.45f, DepotY);

            ScrappawSetupEditor.MakeExtract(east, "E5", "E5: Cửa Cống Thoát Nước", new Vector3(E5X, 0.05f, E5Z), 10f,
                needsCrowbar: false, needsPower: false, alwaysOpen: true);
            MakeDepotGrenadeBox(east);
            foreach (TerrainPiece piece in EastPieces)
                if (piece.deck) MakeEastBridge(east, piece);

            void Crate(string name, float x, float z, float y, string pool, int count, bool locked, Color tint)
                => ScrappawSetupEditor.MakeStyledCrate(east, name, new Vector3(x, y, z), pool, count, locked, tint, false);
            void Pickup(string item, float x, float z, float y = 0f)
                => ScrappawSetupEditor.MakeLoosePickup(east, new Vector3(x, y + 0.08f, z), item, spawnChance: 1f, rerollChance: 0f);
        }

        private static void MakeDepotGrenadeBox(Transform parent)
        {
            var box = new GameObject("Depot_GrenadeBox");
            box.transform.SetParent(parent, false);
            box.transform.position = new Vector3(GrenadeBenchX, DepotY + 1.04f, GrenadeBenchZ);
            var reach = box.AddComponent<SphereCollider>();
            reach.radius = 0.48f;
            reach.isTrigger = true;
            var content = new GameObject("Content");
            content.transform.SetParent(box.transform, false);
            box.AddComponent<GrenadeBox>().content = content;
        }

        private static void MakeEastBridge(Transform parent, TerrainPiece p)
        {
            bool steel = p.name == SteelBridgePiece;
            var root = new GameObject(p.name);
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(p.center.x, 0f, p.center.y);
            var reach = root.AddComponent<BoxCollider>();
            reach.size = new Vector3(p.gap * 2f + 1.6f, 1.65f, p.size.x);
            reach.center = new Vector3(0f, 0.74f, 0f);
            reach.isTrigger = true;

            float gap = p.gap * 2f, end = (p.size.y - gap) * 0.5f;
            foreach (float s in new[] { -1f, 1f })
                BridgeDeckCollider(root.transform, s * (p.gap + end * 0.5f), end, p.size.x);
            foreach (float s in new[] { -1f, 1f })
            {
                var side = new GameObject("SideRail") { layer = 2 };
                side.transform.SetParent(root.transform, false);
                side.transform.localPosition = new Vector3(0f, 0.28f, s * (p.size.x * 0.5f - 0.045f));
                side.AddComponent<BoxCollider>().size = new Vector3(p.size.y, 1.25f, 0.11f);
                var modifier = side.AddComponent<NavMeshModifier>();
                modifier.overrideArea = true;
                modifier.area = NavMesh.GetAreaFromName("Not Walkable");
            }

            var mended = new GameObject("Mended");
            mended.transform.SetParent(root.transform, false);
            BridgeDeckCollider(mended.transform, 0f, gap, p.size.x);

            var blocker = new GameObject("GapBlocker") { layer = 2 };
            blocker.transform.SetParent(root.transform, false);
            blocker.transform.localPosition = new Vector3(0f, 0.31f, 0f);
            blocker.AddComponent<BoxCollider>().size = new Vector3(gap, 1.7f, p.size.x);
            blocker.SetActive(false); // Bake across the closed span, then carve the gap in play.
            var hole = root.AddComponent<NavMeshObstacle>();
            hole.shape = NavMeshObstacleShape.Box;
            hole.center = new Vector3(0f, 0.38f, 0f);
            hole.size = new Vector3(gap, 1.4f, p.size.x + 0.16f);
            hole.carving = true;
            hole.enabled = false;

            var bridge = root.AddComponent<BrokenBridge>();
            bridge.map = RaidMapId.HemChoCu;
            bridge.piece = p.name;
            var wood = new BrokenBridge.Cost { itemId = "wood", count = 2 };
            bridge.needs = steel ? new[] { new BrokenBridge.Cost { itemId = "metal_pipe", count = 2 }, wood } : new[] { wood };
            bridge.questId = "q19_canal";
            bridge.bridgeName = steel ? SteelBridgeName : ServiceBridgeName;
            bridge.hint = steel ? "Ống thép và gỗ ở đầu cầu phía tây" : "Gỗ ở đầu cầu phía tây";
            bridge.alongX = true;
            bridge.halfGap = p.gap;
            bridge.mended = mended;
            bridge.blocker = blocker;
        }

        private static void BridgeDeckCollider(Transform parent, float x, float length, float width)
        {
            var deck = new GameObject("Deck");
            deck.transform.SetParent(parent, false);
            deck.transform.localPosition = new Vector3(x, -0.13f, 0f);
            deck.AddComponent<BoxCollider>().size = new Vector3(length, 0.26f, width);
        }

        private static void DressEastBridges()
        {
            foreach (BrokenBridge bridge in Object.FindObjectsByType<BrokenBridge>(FindObjectsSortMode.None))
            {
                if (bridge.map != RaidMapId.HemChoCu) continue;
                TerrainPiece p = System.Array.Find(EastPieces, t => t.name == bridge.piece);
                if (!p.deck) continue;
                bridge.transform.SetParent(_solid, true); // The repaired deck is part of the baked district NavMesh.
                bool steel = p.name == SteelBridgePiece;
                float width = p.size.x, half = p.size.y * 0.5f, end = half - p.gap;
                foreach (float side in new[] { -1f, 1f })
                {
                    float mid = p.center.x + side * (p.gap + end * 0.5f);
                    PropKit k = Put(mid, p.center.y);
                    BridgeSection(k, end, width, steel, false);
                    k.Box(_wall, new Vector3(side * (end * 0.5f - 0.16f), -0.9f, 0f), new Vector3(0.58f, 1.8f, width - 0.4f), 0.038f);
                    foreach (float edge in new[] { -1f, 1f })
                    {
                        float z = edge * (width * 0.5f - 0.09f);
                        k.Box(_hazard, new Vector3(-side * (end * 0.5f - 0.16f), 0.017f, z - edge * 0.24f),
                            new Vector3(0.24f, 0.024f, 0.48f), 0.003f);
                        k.Cyl(_rust, new Vector3(-side * end * 0.5f, -0.12f, z),
                            new Vector3(-side * (end * 0.5f + 0.35f), -0.24f, z), 0.047f, -1f, 8);
                    }
                }
                var repair = new PropKit();
                BridgeSection(repair, p.gap * 2f, width, steel, true);
                repair.Build("Deck_Repair", bridge.mended.transform, _meshes);
            }
        }

        private static void BridgeSection(PropKit k, float length, float width, bool steel, bool repair)
        {
            Material frame = steel ? _rust : _wall;
            int boards = Mathf.CeilToInt(length / (steel && !repair ? 0.72f : 0.29f));
            float pitch = length / boards;
            for (int i = 0; i < boards; i++)
            {
                float x = (i + 0.5f) * pitch - length * 0.5f;
                Material top = steel && !repair ? (i % 3 == 1 ? _steel : _tread) : (i % 3 == 1 ? _woodDark : _woodFloor);
                k.Box(top, new Vector3(x, -0.06f, 0f), new Vector3(pitch - 0.012f, 0.12f, width - 0.08f), 0.012f);
                foreach (float z in new[] { -width * 0.5f + 0.36f, width * 0.5f - 0.36f })
                    k.Ball(_dark, new Vector3(x, 0.005f, z), Vector3.one * 0.058f, 7);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                float z = side * (width * 0.5f - 0.13f);
                k.Box(frame, new Vector3(0f, -0.2f, z), new Vector3(length - 0.014f, 0.28f, 0.24f), 0.025f);
                k.Box(_steel, new Vector3(0f, -0.29f, z), new Vector3(length - 0.022f, 0.07f, 0.30f), 0.013f);
                k.Cyl(repair ? _steel : _rust, new Vector3(-length * 0.5f, 0.8f, z), new Vector3(length * 0.5f, 0.8f, z), 0.056f, -1f, 9);
                foreach (float x in new[] { 0.17f - length * 0.5f, length * 0.5f - 0.17f })
                {
                    k.Cyl(_dark, new Vector3(x, -0.2f, z), new Vector3(x, 0.85f, z), 0.069f, -1f, 9);
                    k.Box(_amber, new Vector3(x, 0.22f, z), new Vector3(0.09f, 0.22f, 0.16f), 0.019f);
                }
            }
        }
    }
}
#endif
