#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The checkpoint in the north-west and the black market behind it.
    public static partial class BenSatBuilder
    {
        private static void GroundMarket()
        {
            Yard(-134f, -68f, 58f, 88.6f);
            Pad(-134f, -68f, 88.6f, 137f, _paving);
            Tiles(_yard, -112f, -106f, 88.8f, 91.9f, PadTop + 0.012f, 0.05f);
            Tiles(_yard, -133.6f, -113f, 119f, 136.6f, PadTop + 0.012f, 0.05f); // where the lorry stands
            foreach (var (x, z) in new[] { (-101f, 74f), (-84f, 88f), (-108f, 119f) }) DrainGrate(x, z);
        }

        private static void LootMarket(Transform root)
        {
            Chest(root, "Hòm Súng Trạm Gác", -112.6f, 79.4f, "weapon", 3, Palette.GearOlive, true);
            Chest(root, "Thùng Chip Lậu", -95.4f, 101.6f, "tech", 3, Palette.ArmorBlue);
            Chest(root, "Kiện Hàng Không Nhãn", -118.6f, 123.4f, "general", 4, Palette.PropCrateWood);
            Chest(root, "Thuốc Không Nguồn Gốc", -116.2f, 111.6f, "meds", 3, Palette.HeroCream);
            Find(root, "gunpowder", -96.4f, 72.6f, "weapon");
            Find(root, "mre_pack", -122.2f, 75.2f, "food");
            Find(root, "energy_drink", -107.4f, 110.8f, "food");
            Find(root, "old_watch", -112.4f, 98.8f, "motel");
            Find(root, "car_battery", -89.6f, 127.4f, "garage");
        }

        private static void BuildMarket()
        {
            BuildCheckpoint();
            BuildCamp();
            BuildNightMarket();
            BuildMarketYard();
        }

        // ------------------------------------------------------------------ checkpoint at the street

        private static void BuildCheckpoint()
        {
            const float line = 61f;
            TinFence(-133.4f, -121.4f, line, true);
            MarketTower(-118.6f, 62.8f);
            Prop(GuardBooth, -112.4f, 63.4f, 0f, new Vector3(4.2f, 2.8f, 4.2f), 1.4f);
            MarketBoom(-109.4f, line, 5f, 0f);
            Prop(JerseyBarrier, -103.7f, line, 90f, new Vector3(3.4f, 1.05f, 0.74f));
            MarketBoom(-98f, line, -4.8f, 66f);
            Sack(-95.4f, line, 0f);
            Sack(-92.7f, line, 0f);
            TinFence(-89f, -77.4f, line, true);
            Sack(-75.6f, line + 0.2f, 4f);
            Barrier(-70.4f, line + 1f, 12f);

            // The board over the gate
            foreach (float s in new[] { -1f, 1f })
            {
                Put(-92.4f + s * 2f, line + 1.6f).Cyl(_dark, Vector3.zero, new Vector3(0f, 3.3f, 0f), 0.07f, -1f, 8);
                Block(-92.4f + s * 2f, line + 1.6f, 0.2f, 3.2f, 0.2f);
            }
            HangSign(_checkBoard, -92.4f, 3.4f, line + 1.5f, 5f, 2.8f);
            WaySign(-116f, 59f, _noEntry);
            Mark(_stencilSlow, -101f, 64.6f, 3.4f, 1.6f, 0f, 0.012f);
            Mark(_lane, -101f, line - 1.6f, 4.4f, 0.3f, 0f, 0.012f);
            Mark(_lane, -106.8f, line - 1.6f, 4.4f, 0.3f, 0f, 0.012f);

            // Behind it: barriers to slow a car down, nests of sandbags
            Barrier(-100f, 66.4f, 6f);
            Barrier(-108f, 74.4f, -4f);
            Barrier(-93.4f, 76.4f, 82f);
            Sack(-86f, 74.6f, 0f);
            Sack(-84.2f, 75.6f, 62f);
            Sack(-88f, 75.6f, -62f);
            MarketGunRest(-86f, 75.8f);
            MarketWire(-133f, -122f, 62.2f);
            MarketWire(-88.6f, -78f, 62.2f);

            Prop(MarketLorry, -84.6f, 65.6f, 91f, new Vector3(2.7f, 2.9f, 7.6f));
            Parked(-73.6f, 72.6f, 172f, _olive);
            Barrels(-90.8f, 65.2f);
            MarketAmmo(-78.2f, 67.8f, 4f);
            MarketAmmo(-122.6f, 65.4f, -8f);
            TyrePile(-79.2f, 64.4f, 3);
            Lamp(-109.4f, 66.8f, -107.6f, 67.6f);
            Lamp(-77f, 77.6f, -78.6f, 76.8f);
            for (int i = 0; i < 9; i++) Mark(i % 3 == 0 ? _wetPatch : _stain, Rand(-128f, -74f), Rand(64f, 87f), Rand(1.6f, 3f), Rand(1.4f, 2.4f), Rand(0f, 180f), 0.012f + i % 4 * 0.001f);
        }

        /// <summary>Post with a red and cream arm. A negative length lets it point to the west; lift is the angle of an open one.</summary>
        private static void MarketBoom(float x, float z, float length, float lift)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_amber, new Vector3(0f, 0.7f, 0f), new Vector3(0.6f, 1.4f, 0.6f), 0.06f);
            k.Box(_dark, new Vector3(0f, 1.42f, 0f), new Vector3(0.68f, 0.08f, 0.68f), 0.02f);
            k.Ball(_tail, new Vector3(0f, 1.56f, 0f), Vector3.one * 0.22f, 10);
            Block(x, z, 0.6f, 1.5f, 0.6f);
            float dir = Mathf.Sign(length), l = Mathf.Abs(length);
            Quaternion q = Quaternion.Euler(0f, 0f, dir * lift);
            var pivot = new Vector3(0f, 1.1f, -0.38f);
            for (int i = 0; i < 10; i++) k.Box(i % 2 == 0 ? _red : _cream, pivot + q * new Vector3(dir * (0.3f + (i + 0.5f) * l / 10f), 0f, 0f), new Vector3(l / 10f, 0.18f, 0.1f), 0.01f, q);
            k.Box(_dark, pivot + q * new Vector3(-dir * 0.55f, -0.04f, 0f), new Vector3(0.8f, 0.42f, 0.16f), 0.05f, q);
            if (lift != 0f) return;
            foreach (float s in new[] { 0.35f, 0.7f }) k.Cyl(_steel, pivot + new Vector3(dir * l * s, 0f, 0f), pivot + new Vector3(dir * l * s, -0.7f, 0f), 0.02f, -1f, 5);
            Block(x + dir * (l * 0.5f + 0.3f), z - 0.38f, l, 1.2f, 0.16f);
        }

        /// <summary>Rolls of barbed wire on the ground.</summary>
        private static void MarketWire(float x0, float x1, float z)
        {
            for (float x = x0; x < x1; x += 0.36f)
                Put(x, z).Ring(_steel, new Vector3(0f, 0.42f, Rand(-0.04f, 0.04f)), new Vector3(1f, 0f, Rand(-0.3f, 0.3f)).normalized, 0.4f, 0.014f, 12);
            Block((x0 + x1) * 0.5f, z, x1 - x0, 0.9f, 0.7f);
        }

        /// <summary>Machine gun on its legs, looking over the sandbags to the south.</summary>
        private static void MarketGunRest(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            foreach (var (a, b) in new[] { (-0.45f, 0.3f), (0.45f, 0.3f), (0f, -0.5f) }) k.Cyl(_dark, new Vector3(a, 0f, b), new Vector3(0f, 0.95f, 0f), 0.035f, -1f, 6);
            k.Box(_black, new Vector3(0f, 1.05f, 0.1f), new Vector3(0.18f, 0.22f, 0.8f), 0.02f);
            k.Cyl(_steel, new Vector3(0f, 1.08f, -0.3f), new Vector3(0f, 1.08f, -1.25f), 0.035f, -1f, 8);
            k.Box(_olive, new Vector3(0.24f, 1f, 0.05f), new Vector3(0.24f, 0.26f, 0.36f), 0.02f);
            k.Box(_woodDark, new Vector3(0f, 1.02f, 0.6f), new Vector3(0.08f, 0.16f, 0.26f), 0.02f);
            Block(x, z, 0.9f, 1.1f, 1f);
        }

        /// <summary>Army boxes and belts, stacked by the wall of a tent.</summary>
        private static void MarketAmmo(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            var at = new Vector3(x, PadTop, z);
            LongCrate(K(at), at, yaw);
            LongCrate(K(at), at + Vector3.up * 0.5f, yaw + 5f);
            k = Put(x, z, yaw, PadTop);
            AmmoBox(k, new Vector3(-0.3f, 1f, 0f), _olive);
            AmmoBox(k, new Vector3(0.2f, 1f, 0.06f), _olive);
            AmmoBox(k, new Vector3(0.66f, 0f, -0.6f), _olive);
            Block(x, z, 1.9f, 1f, 0.8f, yaw);
        }

        /// <summary>Watch post on wooden legs. Its cabin turns thin when a cat walks behind it.</summary>
        private static void MarketTower(float x, float z)
        {
            const float deck = 2.5f;
            PropKit k = Put(x, z);
            foreach (float a in new[] { -1f, 1f })
            {
                foreach (float b in new[] { -1f, 1f }) k.Box(_woodDark, new Vector3(a * 1.3f, deck * 0.5f, b * 1.2f), new Vector3(0.2f, deck, 0.2f), 0.02f);
                k.Box(_woodLight, new Vector3(0f, 1.2f, a * 1.2f), new Vector3(3f, 0.12f, 0.08f), 0.01f, Quaternion.Euler(0f, 0f, a * 38f));
                k.Box(_woodLight, new Vector3(a * 1.3f, 1.2f, 0f), new Vector3(0.08f, 0.12f, 2.8f), 0.01f, Quaternion.Euler(a * 38f, 0f, 0f));
            }
            for (int i = 0; i < 3; i++) CrateAt(k, new Vector3(-0.6f + i * 0.62f, 0f, 0.2f - i % 2 * 0.3f), 0.6f + i % 2 * 0.14f);
            foreach (float s in new[] { -0.26f, 0.26f }) k.Cyl(_woodLight, new Vector3(1.62f, 0f, s - 0.2f), new Vector3(1.46f, deck + 0.9f, s - 0.2f), 0.04f, -1f, 6);
            for (int i = 0; i < 8; i++) k.Cyl(_woodLight, new Vector3(1.61f - i * 0.018f, 0.3f + i * 0.34f, -0.46f), new Vector3(1.61f - i * 0.018f, 0.3f + i * 0.34f, 0.06f), 0.03f, -1f, 5);
            Block(x, z, 2.9f, 3.4f, 2.7f);

            var up = new PropKit().At(x, 0f, z, 0f);
            for (int i = 0; i < 8; i++) up.Box(i % 3 == 1 ? _woodDark : _woodLight, new Vector3(-1.4f + i * 0.4f, deck + 0.05f, 0f), new Vector3(0.38f, 0.1f, 3f), 0.015f);
            foreach (float a in new[] { -1f, 1f })
            {
                foreach (float b in new[] { -1f, 1f }) up.Box(_woodDark, new Vector3(a * 1.35f, deck + 1.1f, b * 1.25f), new Vector3(0.14f, 2.1f, 0.14f), 0.02f);
                for (int row = 0; row < 3; row++)
                {
                    for (int i = 0; i < 4; i++) up.Box((i + row) % 3 == 0 ? _fabricCream : _sack, new Vector3(-1.05f + i * 0.7f + row % 2 * 0.1f, deck + 0.22f + row * 0.23f, a * 1.3f), new Vector3(0.7f, 0.26f, 0.36f), 0.12f);
                    for (int i = 0; i < 3; i++) if (a < 0f || i > 0) up.Box((i + row) % 3 == 1 ? _fabricCream : _sack, new Vector3(a * 1.4f, deck + 0.22f + row * 0.23f, -0.7f + i * 0.7f), new Vector3(0.36f, 0.26f, 0.7f), 0.12f);
                }
            }
            for (int i = 0; i < 9; i++) up.Box(i % 4 == 2 ? _rust : _olive, new Vector3(-1.72f + i * 0.43f, deck + 2.3f, 0f), new Vector3(0.4f, 0.09f, 3.6f), 0.04f, Quaternion.Euler(6f, 0f, 0f));
            up.Box(_dark, new Vector3(-0.9f, deck + 1f, -1.5f), new Vector3(0.12f, 0.3f, 0.12f), 0.02f);
            up.Cyl(_dark, new Vector3(-0.9f, deck + 1.2f, -1.4f), new Vector3(-0.9f, deck + 1.1f, -1.85f), 0.2f, 0.27f, 14);
            up.Cyl(_bulbCool, new Vector3(-0.9f, deck + 1.1f, -1.85f), new Vector3(-0.9f, deck + 1.095f, -1.87f), 0.23f, -1f, 14, 0f);
            Cover("MarketTower", up, new Vector3(x, deck + 1.2f, z), new Vector3(3.8f, 2.6f, 3.6f));
            PointLight("Searchlight", new Vector3(x + 0.6f, 4.6f, z - 4f), Palette.HeroCream, 7f, 11f);
        }

        // ------------------------------------------------------------------ camp behind the checkpoint

        private static void BuildCamp()
        {
            MarketTent(-127.4f, 81f, 0f);
            MarketTent(-120.2f, 81.4f, 4f);
            Prop(CommandDesk, -106.6f, 81f, 0f, new Vector3(3.6f, 1.16f, 1.6f), 0.58f);
            // A sheet over the desk with the map on its back wall
            foreach (float s in new[] { -1f, 1f })
                foreach (float e in new[] { -0.4f, 1.9f })
                {
                    Put(-106.6f + s * 2.5f, 81f + e).Cyl(_woodDark, Vector3.zero, new Vector3(0f, 2.7f, 0f), 0.05f, -1f, 7);
                    Block(-106.6f + s * 2.5f, 81f + e, 0.14f, 2.6f, 0.14f);
                }
            PropKit k = Put(-106.6f, 82.9f);
            var sheet = new PropKit().At(-106.6f, 0f, 82.9f, 0f);
            sheet.Box(_olive, new Vector3(0f, 2.62f, -0.75f), new Vector3(5.3f, 0.05f, 2.6f), 0.02f, Quaternion.Euler(-7f, 0f, 0f));
            Cover("MarketSheet", sheet, new Vector3(-106.6f, 2.6f, 82.15f), new Vector3(5.3f, 0.6f, 2.7f));
            k.Box(_woodLight, new Vector3(0f, 1.5f, 0f), new Vector3(4.6f, 1.5f, 0.06f), 0.01f);
            k.Picture(_map, new Vector3(-0.8f, 1.5f, -0.05f), 2f, 1.3f);
            k.Picture(_posters[1], new Vector3(1.3f, 1.5f, -0.05f), 0.8f, 1.12f);
            Block(-106.6f, 82.9f, 4.8f, 2.2f, 0.2f);
            PointLight("CampDesk", new Vector3(-106.6f, 2.2f, 79.8f), Palette.LanternAmber, 7f, 9f);
            MarketAmmo(-116.4f, 84.6f, 90f);
            MarketAmmo(-124f, 84.6f, 82f);

            // Fire barrel with benches of crates, field kitchen
            MarketFire(-97.8f, 80.6f);
            Bench(-97.8f, 82.6f, 0f);
            foreach (var (x, z) in new[] { (-99.8f, 80.2f), (-95.8f, 80.3f) })
            {
                CrateAt(Put(x, z, x * 10f, PadTop), Vector3.zero, 0.7f);
                Block(x, z, 0.8f, 0.7f, 0.8f);
            }
            Table(-131f, 74.6f);
            Drums((-132.4f, 66.4f), (-131.5f, 66.2f));
            Block(-132f, 66.3f, 1.8f, 1f, 0.8f);
            Pallets(-131.6f, 86f, 6f);
            WreckStack(-71.6f, 84.6f, 4f, 1, _olive);
            MarketAmmo(-117.4f, 68.4f, 12f);
            Barrels(-120.4f, 67.6f);
            Pallets(-127.6f, 66.8f, 10f);
            Pallets(-101.4f, 85.8f, -7f);
            Barrier(-115.6f, 74.2f, 86f);
            TyrePile(-91f, 81.4f, 4);
            TyrePile(-90f, 82.2f, 2);
            Drums((-79.6f, 82f), (-78.8f, 82.3f));
            Block(-79.2f, 82.2f, 1.7f, 1f, 1.1f);
            MarketAmmo(-82.4f, 81.4f, -12f);
            MarketMast(-112.6f, 85.6f);
            Tree(-132f, 70f, 1f);
            Tree(-90f, 86f, 0.9f);
        }

        /// <summary>Radio mast with its set in a box at the foot, held by three ropes.</summary>
        private static void MarketMast(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Cyl(_steel, Vector3.zero, new Vector3(0f, 5.6f, 0f), 0.05f, 0.025f, 8);
            foreach (float y in new[] { 4.6f, 5f, 5.4f }) k.Cyl(_steel, new Vector3(-0.6f, y, 0f), new Vector3(0.6f, y, 0f), 0.015f, -1f, 5);
            foreach (float a in new[] { 20f, 140f, 260f })
            {
                Vector3 foot = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0.04f, 0.9f);
                k.Cyl(_black, foot, new Vector3(0f, 3.4f, 0f), 0.012f, -1f, 4);
                k.Box(_dark, foot, new Vector3(0.12f, 0.16f, 0.12f), 0.02f);
            }
            k.Box(_olive, new Vector3(0.5f, 0.4f, -0.3f), new Vector3(0.8f, 0.8f, 0.5f), 0.04f);
            k.Box(_screen, new Vector3(0.36f, 0.56f, -0.56f), new Vector3(0.3f, 0.2f, 0.02f), 0.01f);
            foreach (float s in new[] { 0.62f, 0.78f }) k.Cyl(_brass, new Vector3(s, 0.56f, -0.55f), new Vector3(s, 0.56f, -0.6f), 0.05f, -1f, 9);
            Block(x + 0.1f, z - 0.05f, 1.9f, 1f, 1.7f);
        }

        /// <summary>Army tent with its flaps open to the south. 4.8 m wide and 5 m long.</summary>
        private static void MarketTent(float x, float z, float yaw)
        {
            const float half = 2.35f, eave = 0.9f, ridge = 2.7f, deep = 4.8f;
            PropKit k = Put(x, z, yaw, PadTop);
            float run = Mathf.Sqrt(half * half + (ridge - eave) * (ridge - eave)), turn = Mathf.Atan2(ridge - eave, half) * Mathf.Rad2Deg;
            foreach (float s in new[] { -1f, 1f })
            {
                Quaternion q = Quaternion.Euler(0f, 0f, -s * turn);
                var mid = new Vector3(s * half * 0.5f, (eave + ridge) * 0.5f, 0f);
                k.Box(_olive, mid, new Vector3(run + 0.24f, 0.07f, deep), 0.02f, q);
                for (int i = -2; i <= 2; i++) k.Box(_dark, mid + q * new Vector3(0f, 0.04f, i * deep * 0.235f), new Vector3(run + 0.2f, 0.03f, 0.07f), 0.005f, q); // seams
                k.Box(_fabricSage, mid + q * new Vector3(s * 0.3f, 0.045f, s * 1.1f), new Vector3(0.7f, 0.03f, 0.6f), 0.008f, q); // patch
                k.Box(_olive, new Vector3(s * half, eave * 0.5f, 0f), new Vector3(0.07f, eave, deep), 0.015f);
                for (int i = 0; i < 3; i++) // ropes and pegs
                {
                    float at = (i - 1) * deep * 0.44f;
                    k.Cyl(_sack, new Vector3(s * half, eave, at), new Vector3(s * (half + 0.55f), 0.04f, at), 0.015f, -1f, 4);
                }
                // Front: two halves of the gable, folded back from the way in
                const int strips = 7;
                for (int i = 0; i < strips; i++)
                {
                    float y = (i + 0.5f) * ridge / strips, wide = y < eave ? half : half * (ridge - y) / (ridge - eave), open = Mathf.Max(0f, 0.95f - y * 0.34f);
                    if (wide > open) k.Box(_olive, new Vector3(s * (wide + open) * 0.5f, y, -deep * 0.5f + 0.04f), new Vector3(wide - open, ridge / strips + 0.01f, 0.06f), 0f);
                    k.Box(_dark, new Vector3(s * wide * 0.5f, y, deep * 0.5f - 0.04f), new Vector3(wide, ridge / strips + 0.01f, 0.06f), 0f);
                }
                k.Cyl(_fabricSage, new Vector3(s * 1.02f, 0f, -deep * 0.5f - 0.06f), new Vector3(s * 0.4f, 1.9f, -deep * 0.5f - 0.06f), 0.1f, -1f, 8);
            }
            k.Cyl(_dark, new Vector3(0f, 2.74f, -deep * 0.5f - 0.1f), new Vector3(0f, 2.74f, deep * 0.5f + 0.1f), 0.06f, -1f, 7);
            // Inside: groundsheet, camp bed, lamp
            k.Box(_fabricGrey, new Vector3(0f, 0.02f, 0f), new Vector3(half * 2f - 0.1f, 0.03f, deep - 0.1f), 0f);
            k.Box(_fabricBlue, new Vector3(0.1f, 0.3f, -0.9f), new Vector3(1.1f, 0.18f, 2.2f), 0.06f);
            k.Box(_fabricCream, new Vector3(0.1f, 0.42f, -1.7f), new Vector3(0.8f, 0.16f, 0.4f), 0.06f);
            k.Ball(_bulb, new Vector3(0f, 1.9f, -deep * 0.5f - 0.1f), new Vector3(0.16f, 0.2f, 0.16f), 8);
            Block(x, z, half * 2f + 0.3f, 2.5f, deep, yaw);
            PointLight("Tent", new Vector3(x, 1.7f, z - deep * 0.5f - 0.9f), Palette.LanternAmber, 6f, 7f);
        }

        /// <summary>Lorry of the guards: olive cab, canvas over the bed. Its nose points along +Z.</summary>
        private static void MarketLorry(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.72f, -0.1f), new Vector3(1.6f, 0.26f, 7.2f), 0.03f);
            k.Box(_olive, new Vector3(0f, 1.22f, 3f), new Vector3(1.9f, 0.8f, 1.5f), 0.12f);         // bonnet
            k.Box(_olive, new Vector3(0f, 1.4f, 1.6f), new Vector3(2.4f, 1.3f, 1.5f), 0.1f);
            k.Box(_carGlass, new Vector3(0f, 2.2f, 1.62f), new Vector3(2.24f, 0.62f, 1.36f), 0.1f);
            k.Box(_olive, new Vector3(0f, 2.55f, 1.55f), new Vector3(2.36f, 0.14f, 1.5f), 0.06f);
            k.Box(_dark, new Vector3(0f, 0.78f, 3.82f), new Vector3(2.4f, 0.24f, 0.18f), 0.04f);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(-0.55f + i * 0.22f, 1.2f, 3.77f), new Vector3(0.08f, 0.5f, 0.04f), 0.01f);
            k.Box(_olive, new Vector3(0f, 1.16f, -1.5f), new Vector3(2.6f, 0.62f, 4.5f), 0.04f);     // bed
            k.Box(_fabricSage, new Vector3(0f, 2f, -1.5f), new Vector3(2.5f, 1.3f, 4.4f), 0.26f);    // canvas
            for (int i = 0; i < 5; i++) k.Box(_olive, new Vector3(0f, 2.02f, -3.5f + i), new Vector3(2.58f, 1.34f, 0.12f), 0.05f);
            k.Picture(_leaves, new Vector3(0.2f, 2.71f, -1.9f), 1.8f, 1.8f, Quaternion.Euler(90f, 20f, 0f));
            foreach (float s in new[] { -1f, 1f })
            {
                k.Ball(_bulb, new Vector3(s * 0.86f, 1.18f, 3.74f), new Vector3(0.28f, 0.28f, 0.1f), 10);
                k.Box(_olive, new Vector3(s * 1.06f, 1.08f, 2.9f), new Vector3(0.44f, 0.14f, 1.3f), 0.05f);
                k.Box(_tail, new Vector3(s * 1.1f, 1f, -3.78f), new Vector3(0.26f, 0.12f, 0.05f), 0.02f);
                k.Box(_cream, new Vector3(s * 1.21f, 1.5f, 1.6f), new Vector3(0.02f, 0.34f, 0.34f), 0f, Quaternion.Euler(45f, 0f, 0f));
                foreach (float z in new[] { 2.8f, -1f, -2.4f }) Wheel(k, new Vector3(s * 1.1f, 0.5f, z), 0.5f, 0.34f);
            }
        }

        /// <summary>Drum with a fire in it.</summary>
        private static void MarketFire(float x, float z)
        {
            var p = new Vector3(x, PadTop, z);
            Drum(K(p), p, _rust);
            PropKit k = Put(x, z, 0f, PadTop);
            for (int i = 0; i < 4; i++) k.Cyl(_woodDark, new Vector3(Rand(-0.2f, 0.2f), 0.8f, Rand(-0.2f, 0.2f)), new Vector3(Rand(-0.34f, 0.34f), 1.3f, Rand(-0.34f, 0.34f)), 0.05f, -1f, 6);
            for (int i = 0; i < 6; i++) k.Ball(i % 2 == 0 ? _bulb : _tail, new Vector3(Mathf.Cos(i) * 0.16f, 1.06f + i % 3 * 0.1f, Mathf.Sin(i) * 0.16f), new Vector3(0.16f, 0.26f, 0.16f), 7);
            Block(x, z, 0.8f, 1.1f, 0.8f);
            Particles("MarketFire", new Vector3(x, 1.2f, z), new Vector3(0.3f, 0.01f, 0.3f), 12f, 0.9f, 1.1f, new Vector2(0.1f, 0.26f), Palette.LanternAmber, 1f, 0.2f);
            PointLight("MarketFire", new Vector3(x, 1.9f, z - 0.4f), Palette.LanternAmber, 10f, 11f).gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(1f, 4f);
        }

        // ------------------------------------------------------------------ night market in the old depot

        private static void BuildNightMarket()
        {
            Rect r = BenSatLayout.NightMarket;
            _piers = 5.2f;
            Hall(r, _brick, _yard, new[] { (-120.4f, 2.4f), (-109f, 4.4f) }, new[] { (-104.6f, 2.8f) }, null, new[] { (105f, 3.2f) });
            // Back room
            Run(true, 108f, -125.5f, -113.4f, _plaster, (-116.4f, 2.4f));
            Run(false, -113.65f, 108.25f, 115.5f, _plaster);
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            Neon("NightMarket", new Vector3(-109f, 4.5f, r.yMin + 0.5f), 6.4f, 1.6f, 1.6f, 3.4f, Palette.CatnipPurple, 9f, 13f, true);
            Window(Put(-115.4f, face), new Vector3(0f, 1.8f, 0f), 2.2f, 1.3f, _winDark);
            Window(Put(-101.4f, face), new Vector3(0f, 1.8f, 0f), 2.2f, 1.3f, _winCat);
            Put(-124f, face).Picture(_posters[0], new Vector3(0f, 1.6f, -0.03f), 0.8f, 1.12f, Quaternion.Euler(0f, 0f, -3f));
            Put(-97f, face).Picture(_posters[1], new Vector3(0f, 1.6f, -0.03f), 0.8f, 1.12f, Quaternion.Euler(0f, 0f, 4f));
            Mark(_stencilPaw, -109f, 90.4f, 2f, 2f, 0f, 0.022f);
            foreach (float s in new[] { -1f, 1f }) // tubes of purple light beside the gate
            {
                PropKit k = Put(-109f + s * 2.8f, face);
                k.Box(_dark, new Vector3(0f, 1.8f, -0.05f), new Vector3(0.2f, 2.3f, 0.08f), 0.02f);
                k.Cyl(_bulbPink, new Vector3(0f, 0.75f, -0.12f), new Vector3(0f, 2.85f, -0.12f), 0.045f, -1f, 8);
            }

            // Stalls in two rows with a broad way between them
            MarketStall(-119.4f, 98.6f, 0, _fabricRust);
            MarketStall(-101f, 98.6f, 1, _fabricBlue);
            MarketStall(-120.4f, 104.4f, 2, _fabricSage);
            MarketStall(-101.8f, 105f, 3, _fabricGrey);
            foreach (float x in new[] { -114.6f, -106f })
            {
                PropKit k = Put(x, 101.6f); // pillars that once bore the roof
                k.Box(_wall, new Vector3(0f, 1.6f, 0f), new Vector3(0.7f, 3.2f, 0.7f), 0.03f);
                k.Box(_hazard, new Vector3(0f, 0.9f, -0.36f), new Vector3(0.66f, 0.7f, 0.02f), 0f);
                k.Box(_brick, new Vector3(0.05f, 3.24f, 0f), new Vector3(0.5f, 0.14f, 0.5f), 0.03f);
                for (int i = 0; i < 3; i++) k.Cyl(_rust, new Vector3(-0.2f + i * 0.2f, 3.2f, 0.1f), new Vector3(-0.24f + i * 0.24f, 3.62f, 0.16f), 0.02f, -1f, 5);
                Block(x, 101.6f, 0.7f, 3.2f, 0.7f);
            }

            // Money counter against the north wall. East of it a corner stays bare: a hatch will open here.
            MarketMoney(-109.8f, 113.4f);
            Rug(-109.8f, 111.4f, 3.6f, 2f, _fabricRust);
            Mark(_wetPatch, -96.4f, 112.4f, 3f, 2.2f, 30f, 0.03f);

            // Back room: goods without papers
            Rack(-121.4f, 114.7f, 0f);
            MedShelf(-125.1f, 110.8f, -90f);
            CrateAt(Put(-114.8f, 114.8f, 12f, PadTop), Vector3.zero, 0.9f);
            Block(-114.8f, 114.8f, 1f, 0.9f, 1f);
            PointLight("BackRoom", new Vector3(-118.4f, 2.6f, 111.4f), Palette.LanternAmber, 7f, 9f);

            // Tea between two deals, goods still in their boxes
            TubeTable(-111.4f, 105.6f, true);
            foreach (var (x, z) in new[] { (-114.6f, 100.4f), (-106f, 102.7f), (-124.6f, 101.4f), (-124.4f, 100.4f), (-103.2f, 106.9f) }) CrateBox(x, z);
            Barrels(-104.2f, 95f, false);
            GasBottle(Put(-116.4f, 93.4f, 0f, PadTop), Vector3.zero, _teal);
            Block(-116.4f, 93.4f, 0.5f, 1.5f, 0.5f);

            // Boxes by the walls, papers, light
            foreach (var (x, z, yaw) in new[] { (-124.4f, 94.2f, 90f), (-93.7f, 95.4f, 90f) }) MarketAmmo(x, z, yaw);
            foreach (var (x, z, size) in new[] { (-122.4f, 93.6f, 0.8f), (-94.4f, 98f, 0.7f), (-112.6f, 114.4f, 0.8f) })
            {
                var p = new Vector3(x, PadTop, z);
                Cardboard(K(p), p, size, x * 9f);
                Block(x, z, size, 0.5f, size);
            }
            for (int i = 0; i < 9; i++) Paper(Rand(-124f, -94f), Rand(94f, 107f), 0.03f);
            for (int i = 0; i < 6; i++) Mark(_stain, Rand(-123f, -95f), Rand(94f, 107f), Rand(1.4f, 2.6f), Rand(1.2f, 2f), Rand(0f, 180f), 0.03f);
            BulbString(new Vector3(-125.6f, 3.6f, 96f), new Vector3(-109f, 3.6f, 101.6f), 14);
            BulbString(new Vector3(-92.4f, 3.6f, 96f), new Vector3(-109f, 3.6f, 101.6f), 14);
            Wire(new Vector3(-125.6f, 3.6f, 101.6f), new Vector3(-92.4f, 3.6f, 101.6f), 0.3f);
            foreach (float x in new[] { -117f, -101f }) PointLight("NightMarket", new Vector3(x, 3f, 101.4f), Palette.CatnipPurple, 17f, 14f);
            PointLight("NightMarket", new Vector3(-97.6f, 2.8f, 111f), Palette.CatnipPurple, 9f, 10f);
            CableLantern(new Vector3(-113.4f, 3.4f, 110.4f), new Vector3(-92.3f, 3.4f, 110.4f), new Vector3(-108.4f, 3.6f, 110.4f));
        }

        /// <summary>Trestle under a cloth with goods nobody should ask about. 0 guns, 1 radios and watches, 2 medicine, 3 tins and spirits.</summary>
        private static void MarketStall(float x, float z, int kind, Material cloth)
        {
            const float w = 6f;
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_woodDark, new Vector3(0f, 0.46f, 0f), new Vector3(w - 0.2f, 0.9f, 1.3f), 0.03f);
            for (int i = 0; i < 8; i++) k.Box(cloth, new Vector3(-w * 0.5f + (i + 0.5f) * w / 8f, 0.6f, -0.72f), new Vector3(w / 8f - 0.02f, 0.72f - i % 3 * 0.07f, 0.05f), 0.015f, Quaternion.Euler(-3f, 0f, i % 2 * 2f - 1f)); // cloth down the front
            k.Box(_woodLight, new Vector3(0f, 0.95f, 0f), new Vector3(w, 0.08f, 1.5f), 0.02f);
            k.Box(cloth, new Vector3(0f, 1f, -0.05f), new Vector3(w - 0.3f, 0.03f, 1.44f), 0.01f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_dark, new Vector3(s * 2.8f, 0f, -0.6f), new Vector3(s * 2.8f, 2.75f, -0.6f), 0.045f, -1f, 7);
                k.Cyl(_dark, new Vector3(s * 2.8f, 0f, 1.1f), new Vector3(s * 2.8f, 2.45f, 1.1f), 0.045f, -1f, 7);
            }
            Quaternion slope = Quaternion.Euler(9f, 0f, 0f);
            for (int i = 0; i < 9; i++) k.Box(i % 3 == 2 ? _fabricCream : cloth, new Vector3(-2.72f + i * 0.68f, 2.55f, 0.65f), new Vector3(0.69f, 0.05f, 1.5f), 0.015f, slope);
            k.Cyl(_dark, new Vector3(-2.8f, 2.7f, -0.6f), new Vector3(2.8f, 2.7f, -0.6f), 0.035f, -1f, 6);
            for (int i = 0; i < 9; i++) k.Ball(i % 2 == 0 ? _bulbPink : _bulbCool, new Vector3(-2.4f + i * 0.6f, 2.58f - i % 2 * 0.06f, -0.62f), new Vector3(0.11f, 0.14f, 0.11f), 6);

            const float top = 1.02f;
            if (kind == 0)
            {
                Quaternion flat = Quaternion.Euler(72f, 0f, 0f);
                for (int i = 0; i < 3; i++)
                {
                    PropKit g = Put(x, z);
                    Vector3 at = new Vector3(x - 1.9f + i * 1.75f, PadTop + top + 0.09f, z - 0.2f + i % 2 * 0.3f);
                    g.At(at, Quaternion.Euler(0f, i * 9f - 8f, 0f) * flat);
                    Gun(g, Vector3.zero, 1.3f, i);
                }
                k = Put(x, z, 0f, PadTop);
                for (int i = 0; i < 4; i++) AmmoBox(k, new Vector3(-2.4f + i * 0.4f, top + i / 3 * 0.16f, 0.45f), _olive);
                for (int i = 0; i < 6; i++) k.Cyl(_brass, new Vector3(1.9f + i % 3 * 0.14f, top, 0.3f + i / 3 * 0.16f), new Vector3(1.9f + i % 3 * 0.14f, top + 0.16f, 0.3f + i / 3 * 0.16f), 0.04f, 0.02f, 7);
            }
            else if (kind == 1)
            {
                for (int i = 0; i < 4; i++)
                {
                    float at = -2.2f + i * 1.05f;
                    k.Box(i % 2 == 0 ? _dark : _cream, new Vector3(at, top + 0.24f, 0.3f), new Vector3(0.8f, 0.48f, 0.4f), 0.04f);
                    k.Box(i % 2 == 0 ? _screen : _black, new Vector3(at - 0.1f, top + 0.25f, 0.09f), new Vector3(0.44f, 0.32f, 0.02f), 0.01f);
                    k.Cyl(_steel, new Vector3(at + 0.28f, top + 0.46f, 0.36f), new Vector3(at + 0.5f, top + 0.95f, 0.4f), 0.01f, -1f, 4);
                }
                for (int i = 0; i < 9; i++) { k.Cyl(i % 3 == 0 ? _brass : _steel, new Vector3(-2.3f + i * 0.4f, top, -0.4f), new Vector3(-2.3f + i * 0.4f, top + 0.03f, -0.4f), 0.07f, -1f, 10); k.Box(_rubber, new Vector3(-2.3f + i * 0.4f, top + 0.01f, -0.4f), new Vector3(0.06f, 0.015f, 0.34f), 0f); }
                for (int i = 0; i < 6; i++) k.Box(_green, new Vector3(2f + i % 2 * 0.36f, top + 0.03f, -0.4f + i / 2 * 0.36f), new Vector3(0.3f, 0.03f, 0.26f), 0.005f);
            }
            else if (kind == 2)
            {
                for (int i = 0; i < 22; i++)
                {
                    var p = new Vector3(-2.5f + i % 11 * 0.5f, top, 0.34f - i / 11 * 0.5f);
                    Material m = Pick(_cream, _green, _sea, _rustPaint, _red, _paper);
                    if (i % 3 != 0) { k.Cyl(m, p, p + Vector3.up * 0.26f, 0.09f, 0.055f, 9); k.Cyl(_cream, p + Vector3.up * 0.26f, p + Vector3.up * 0.32f, 0.05f, -1f, 8); }
                    else k.Box(m, p + Vector3.up * 0.12f, new Vector3(0.32f, 0.24f, 0.22f), 0.015f, Quaternion.Euler(0f, i * 11f, 0f));
                }
                k.Box(_cream, new Vector3(0.6f, top + 0.18f, -0.5f), new Vector3(0.66f, 0.34f, 0.3f), 0.05f);
                k.Box(_red, new Vector3(0.6f, top + 0.19f, -0.655f), new Vector3(0.2f, 0.07f, 0.01f), 0f);
                k.Box(_red, new Vector3(0.6f, top + 0.19f, -0.655f), new Vector3(0.07f, 0.2f, 0.01f), 0f);
            }
            else
            {
                for (int i = 0; i < 15; i++)
                {
                    var p = new Vector3(-2.5f + i % 5 * 0.26f, top + i / 10 * 0.24f, 0.3f - i / 5 % 2 * 0.27f);
                    k.Cyl(i % 3 == 0 ? _red : i % 3 == 1 ? _steel : _amber, p, p + Vector3.up * 0.23f, 0.11f, -1f, 11);
                }
                for (int i = 0; i < 8; i++)
                {
                    var p = new Vector3(-0.5f + i % 4 * 0.24f, top, 0.35f - i / 4 * 0.3f);
                    k.Cyl(i % 2 == 0 ? _green : _rustPaint, p, p + Vector3.up * 0.3f, 0.08f, -1f, 9);
                    k.Cyl(i % 2 == 0 ? _green : _rustPaint, p + Vector3.up * 0.3f, p + Vector3.up * 0.46f, 0.07f, 0.03f, 8);
                }
                for (int i = 0; i < 8; i++) k.Box(i % 2 == 0 ? _card : _paper, new Vector3(1.3f + i % 3 * 0.46f, top + 0.09f + i / 6 * 0.17f, 0.3f - i / 3 % 2 * 0.4f), new Vector3(0.42f, 0.17f, 0.32f), 0.01f, Quaternion.Euler(0f, i * 5f - 12f, 0f));
            }
            Block(x, z, w, 1.1f, 1.5f);
            foreach (float s in new[] { -1f, 1f }) Block(x + s * 2.8f, z + 1.1f, 0.14f, 2.4f, 0.14f);
            CrateAt(Put(x + 2f, z + 1.5f, 20f, PadTop), Vector3.zero, 0.7f);
            Block(x + 2f, z + 1.5f, 0.8f, 0.7f, 0.8f);
        }

        /// <summary>Desk where the money is counted: piles of notes, scales, a counting machine, the safe beside it.</summary>
        private static void MarketMoney(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_woodDark, new Vector3(0f, 0.5f, 0f), new Vector3(3.8f, 0.98f, 1.1f), 0.03f);
            for (int i = 0; i < 8; i++) k.Box(i % 2 == 0 ? _red : _woodLight, new Vector3(-1.62f + i * 0.463f, 0.54f, -0.57f), new Vector3(0.43f, 0.82f, 0.05f), 0.015f);
            k.Box(_brass, new Vector3(0f, 1f, -0.58f), new Vector3(3.9f, 0.06f, 0.06f), 0.015f);
            k.Box(_woodLight, new Vector3(0f, 1.03f, 0f), new Vector3(4f, 0.08f, 1.28f), 0.025f);
            for (int i = 0; i < 12; i++)
            {
                float tall = 0.08f + i % 4 * 0.07f;
                var p = new Vector3(-1.7f + i % 6 * 0.3f, 1.07f + tall * 0.5f, -0.2f + i / 6 * 0.36f);
                k.Box(i % 5 == 2 ? _rose : i % 3 == 0 ? _sea : _mint, p, new Vector3(0.24f, tall, 0.13f), 0.005f, Quaternion.Euler(0f, i * 7f % 16f - 8f, 0f));
                k.Box(_paper, p, new Vector3(0.06f, tall + 0.006f, 0.136f), 0f, Quaternion.Euler(0f, i * 7f % 16f - 8f, 0f));
            }
            k.Box(_cream, new Vector3(0.5f, 1.2f, 0.05f), new Vector3(0.5f, 0.28f, 0.42f), 0.05f); // counting machine
            k.Box(_screen, new Vector3(0.5f, 1.28f, -0.165f), new Vector3(0.24f, 0.08f, 0.02f), 0.005f);
            k.Box(_mint, new Vector3(0.5f, 1.38f, 0.1f), new Vector3(0.24f, 0.14f, 0.12f), 0.005f, Quaternion.Euler(-20f, 0f, 0f));
            k.Cyl(_brass, new Vector3(1.3f, 1.07f, 0f), new Vector3(1.3f, 1.62f, 0f), 0.03f, -1f, 8); // scales
            k.Cyl(_brass, new Vector3(1.3f, 1.07f, 0f), new Vector3(1.3f, 1.11f, 0f), 0.14f, -1f, 12);
            k.Cyl(_brass, new Vector3(0.98f, 1.6f, 0f), new Vector3(1.62f, 1.54f, 0f), 0.018f, -1f, 6);
            foreach (var (a, y) in new[] { (0.98f, 1.32f), (1.62f, 1.26f) })
            {
                k.Cyl(_brass, new Vector3(a, y, 0f), new Vector3(a, y + 0.04f, 0f), 0.08f, 0.14f, 12);
                foreach (float s in new[] { -0.12f, 0.12f }) k.Cyl(_dark, new Vector3(a + s, y + 0.04f, 0f), new Vector3(a, y + 0.27f, 0f), 0.006f, -1f, 4);
            }
            Block(x, z, 4f, 1.1f, 1.3f);
            k = Put(x + 3f, z + 1.1f, 0f, PadTop); // safe
            k.Box(_dark, new Vector3(0f, 0.72f, 0f), new Vector3(1.2f, 1.4f, 1f), 0.05f);
            k.Box(_steel, new Vector3(0f, 0.74f, -0.51f), new Vector3(0.98f, 1.16f, 0.05f), 0.03f);
            k.Cyl(_brass, new Vector3(0.1f, 0.84f, -0.53f), new Vector3(0.1f, 0.84f, -0.6f), 0.13f, -1f, 16);
            k.Box(_brass, new Vector3(-0.28f, 0.7f, -0.57f), new Vector3(0.08f, 0.36f, 0.07f), 0.02f);
            k.Ball(_brass, new Vector3(0.2f, 1.55f, 0f), new Vector3(0.36f, 0.3f, 0.3f), 10); // golden cat on it
            k.Ball(_brass, new Vector3(0.2f, 1.78f, -0.03f), new Vector3(0.28f, 0.25f, 0.25f), 10);
            foreach (float s in new[] { -0.08f, 0.08f }) k.Box(_brass, new Vector3(0.2f + s, 1.92f, -0.03f), new Vector3(0.08f, 0.08f, 0.05f), 0.015f, Quaternion.Euler(0f, 0f, 45f));
            Block(x + 3f, z + 1.1f, 1.2f, 1.5f, 1f);
        }

        // ------------------------------------------------------------------ around the hall

        private static void BuildMarketYard()
        {
            // Tin fence that hides the market from the guards, open in the middle and at both ends
            TinFence(-130f, -113.6f, 88.4f, true);
            TinFence(-104.4f, -92f, 88.4f, true);
            foreach (float x in new[] { -113.2f, -104.8f })
            {
                PropKit k = Put(x, 88.4f, 0f, PadTop);
                k.Cyl(_dark, Vector3.zero, new Vector3(0f, 3.3f, 0f), 0.08f, -1f, 8);
                PaperLantern(k, new Vector3(0f, 2.7f, -0.34f), 0.28f);
                k.Cyl(_dark, new Vector3(0f, 3.2f, 0f), new Vector3(0f, 3.2f, -0.4f), 0.03f, -1f, 6);
                Block(x, 88.4f, 0.24f, 3f, 0.24f);
            }
            BulbString(new Vector3(-113.2f, 3.3f, 88.4f), new Vector3(-104.8f, 3.3f, 88.4f), 9);

            // Lean-tos on the east wall, open stalls across the lane
            MarketLean(-89.8f, 96.4f, 3.8f, 5.4f);
            MarketAmmo(-90.6f, 97.8f, 90f);
            Barrels(-90.8f, 95f, false);
            MarketLean(-89.8f, 111.4f, 3.8f, 5.4f);
            Prop(k => SortingBench(k, true), -90.8f, 111.6f, 90f, new Vector3(2.7f, 1.04f, 0.85f));
            foreach (var (x, z) in new[] { (-90.8f, 109.4f), (-90.2f, 113.6f) }) CrateBox(x, z);
            Prop(k => Stall(k, 4), -75.4f, 93.4f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            Prop(k => Stall(k, 1), -84f, 107.6f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            PointLight("MarketLane", new Vector3(-81f, 3.2f, 103f), Palette.CatnipPurple, 9f, 13f);
            Wire(new Vector3(-92f, 3.9f, 103f), new Vector3(-73f, 3.9f, 104f), 0.5f);
            HangingLantern(new Vector3(-82.6f, 2.9f, 103.4f));

            Prop(Handcart, -84.6f, 94.2f, 66f, new Vector3(1.4f, 0.9f, 2.4f));
            Prop(Handcart, -76.6f, 109.6f, -20f, new Vector3(1.4f, 0.9f, 2.4f));
            Barrels(-73.6f, 98f);
            foreach (var (x, z) in new[] { (-79.4f, 93.6f), (-88.6f, 105.8f), (-78f, 113.4f), (-78.9f, 113.9f) }) CrateBox(x, z);
            TubeTable(-82.4f, 112.6f, true);
            TubeLanterns(new Vector3(-91.6f, 3.6f, 99.6f), new Vector3(-78.4f, 3.5f, 93.4f));
            Put(-78.4f, 93.4f).Cyl(_dark, Vector3.zero, new Vector3(0f, 3.55f, 0f), 0.06f, -1f, 8);
            Block(-78.4f, 93.4f, 0.2f, 3f, 0.2f);

            // Containers along the east side and in the north
            Box(-71.4f, 104f, 0f, _rustPaint);
            Box(-71.6f, 114.6f, 1f, _teal);
            Box(-72f, 126f, 88f, _olive);
            Box(-83f, 134f, 90f, _rustPaint);
            Box(-95f, 133.8f, 91f, _cream);
            Prop0(OpenContainer, -82f, 122.4f);
            foreach (float s in new[] { -1.62f, 1.62f }) Solid(new Vector3(-82f + s, 1.45f, 122.4f), new Vector3(0.24f, 2.9f, 8.8f), "Street_Solid");
            Pallets(-76.4f, 119.4f, 8f);
            Pallets(-94.4f, 121.4f, -5f);
            Barrels(-88f, 118.6f);
            TyrePile(-89f, 130.6f, 4);
            Bin(-101f, 118.6f, 0f, _teal);

            // North-west: the lorry that will leave one night
            WaitingLorry(-126.6f, 128.6f, -2f);
            LorryGate(-125.45f, 137.8f);
            Pallets(-120.6f, 132.4f, 4f);
            Pallets(-121.4f, 117.8f, -8f);
            MarketAmmo(-133f, 126f, 86f);
            Prop(Forklift, -113.4f, 130f, 235f, new Vector3(1.5f, 2f, 3.2f));
            Barrier(-109f, 135.4f, 0f);
            Drums((-132.2f, 134.4f), (-131.4f, 135f));
            Block(-131.8f, 134.7f, 1.8f, 1f, 1.3f);
            foreach (float x in new[] { -129.6f, -123.6f }) Mark(_lane, x, 130.2f, 0.2f, 12.2f, 0f, 0.03f);
            Mark(_stencilCargo, -117.6f, 128f, 4.4f, 1.4f, 0f, 0.03f);
            Lamp(-104f, 126.6f, -105.8f, 126f);
            Lamp(-131.6f, 116.6f, -130f, 117.6f);
            Tree(-131.6f, 105f, 1f);
            Tree(-130.6f, 96f, 0.86f);
            foreach (var (x, z) in new[] { (-131f, 100.4f), (-130.6f, 110.6f) }) GrassTuft(x, z);
            TyrePile(-128.4f, 93.6f, 3);
            Pallets(-129.4f, 113.4f, 3f);
            ParkedVan(-79f, 87.4f, 84f, _cream);

            for (int i = 0; i < 12; i++) Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _leaves : _stain, Rand(-90f, -72f) - i % 2 * 34f, i % 2 == 0 ? Rand(92f, 130f) : Rand(119f, 134f), Rand(1.6f, 3f), Rand(1.4f, 2.4f), Rand(0f, 180f), 0.022f + i % 4 * 0.001f);
            for (int i = 0; i < 8; i++) Paper(Rand(-88f, -76f), Rand(90f, 130f), 0.01f);
        }

        private static void CrateBox(float x, float z)
        {
            CrateAt(Put(x, z, x * 13f + z, PadTop), Vector3.zero, 0.8f);
            Block(x, z, 0.9f, 0.8f, 0.9f);
        }

        /// <summary>Roof of odd tin sheets against the wall west of it.</summary>
        private static void MarketLean(float x, float z, float w, float d)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            int n = Mathf.RoundToInt(d / 0.6f);
            Quaternion q = Quaternion.Euler(0f, 0f, -9f);
            var tin = new PropKit().At(x, PadTop, z, 0f);
            for (int i = 0; i < n; i++) tin.Box(i % 4 == 1 ? _rust : i % 4 == 3 ? _rustPaint : _teal, new Vector3(0f, 2.75f + i % 2 * 0.03f, -d * 0.5f + (i + 0.5f) * d / n), new Vector3(w, 0.07f, d / n + 0.03f), 0.025f, q);
            tin.Picture(_leaves, new Vector3(0.3f, 2.8f, 0.4f), 1.6f, 1.6f, q * Quaternion.Euler(90f, 0f, 0f));
            Cover("MarketLean", tin, new Vector3(x, 2.75f, z), new Vector3(w, 0.8f, d));
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_woodDark, new Vector3(w * 0.5f - 0.2f, 0f, s * (d * 0.5f - 0.2f)), new Vector3(w * 0.5f - 0.2f, 2.5f, s * (d * 0.5f - 0.2f)), 0.07f, -1f, 7);
                Block(x + w * 0.5f - 0.2f, z + s * (d * 0.5f - 0.2f), 0.2f, 2.4f, 0.2f);
            }
            k.Ball(_bulb, new Vector3(0.6f, 2.35f, -d * 0.5f + 0.1f), new Vector3(0.15f, 0.18f, 0.15f), 8);
        }
    }
}
#endif
