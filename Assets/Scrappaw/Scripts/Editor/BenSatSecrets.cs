#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // What there is to find out in the town: loose ground, the ranger's papers, the powder store behind a cracked wall,
    // the signal relays. The things with a script are made here for the red house and the main switch as well.
    public static partial class BenSatBuilder
    {
        private static void MakeSecrets(Transform root)
        {
            foreach (PlaceDef note in BenSatLayout.Notes) ScrappawSetupEditor.BuildLoreNote(root, note, Map);
            foreach (PlaceDef dig in BenSatLayout.DigSpots) ScrappawSetupEditor.BuildDigSpot(root, dig, Map);
            ScrappawSetupEditor.BuildCrackedWall(root, BenSatLayout.BlastWall, Map, BenSatLayout.BlastStoreFloor);
            LootSecrets(root);
            LootRedHouse(root);
            MakeVestibule(root);
        }

        // ------------------------------------------------------------------ agent C

        private static void LootSecrets(Transform root)
        {
            Chest(root, "Hòm Kho Mìn", -84.7f, -87.3f, "weapon", 3, Palette.GearOlive, true);
            Chest(root, "Thùng Dụng Cụ Nổ Mìn", -80.9f, -87.5f, "depot", 3, Palette.PropContainer);
            Find(root, "gunpowder", -82.4f, -88.8f, "weapon", 0.24f, 1f);
            ScrappawSetupEditor.BuildGrenadeBox(root, BenSatLayout.At(-80.7f, -96f, 0f)); // left behind the sandbags by those who gave up on the wall
        }

        private static void BuildSecrets()
        {
            var look = new SignalRelays.Look { floor = _wall, legs = _steel, braces = _dark, paint = _teal, trim = _tread, strap = _amber };
            foreach (RelayDef relay in Map.relays)
            {
                SignalRelays.Build(relay, look, _room);
                Block(relay.pos.x, relay.pos.z, SignalRelays.Size.x, SignalRelays.Size.y, SignalRelays.Size.z, relay.yaw);
            }
            // Something to hide behind on arrival. The dustbin of the tube houses and the coal heap do their part
            Barrier(125.7f, 46.8f, 84f);
            RelayCrates(126f, 43f, 12f);
            Sack(127.8f, 50.6f, -5f);
            Barrier(-131.2f, 49.6f, 82f);
            Sack(-134.8f, 51.8f, 4f);
            RelayCrates(-136.1f, 45.2f, -14f);
            Barrier(-49.7f, 130.8f, 8f);
            RelayCrates(-42.6f, 133.2f, 10f);
            BuildBlastStore();
            BuildDigGround();
        }

        /// <summary>Two crates on top of each other, high enough for a cat.</summary>
        private static void RelayCrates(float x, float z, float yaw)
        {
            float y = GroundY(x, z);
            var p = new Vector3(x, y, z);
            Crate(K(p), p, 0.95f, yaw);
            Crate(K(p), p + new Vector3(0.12f, 0.95f, 0.05f), 0.62f, yaw + 14f);
            Block(x, z, 1f, 1.5f, 1f, yaw);
        }

        // ------------------------------------------------------------------ powder store

        /// <summary>Brick on all sides, the concrete roof has come down but for its rim. The doorway in the south is filled by the cracked wall.</summary>
        private static void BuildBlastStore()
        {
            _base = BenSatLayout.Terrace;
            Rect r = BenSatLayout.BlastStore;
            const float thick = 0.4f, half = thick * 0.5f, gap = CrackedWall.Width * 0.5f;
            float door = BenSatLayout.BlastWall.x;
            StoreWall(r.xMin, door - gap, r.yMin + half, true);
            StoreWall(door + gap, r.xMax, r.yMin + half, true);
            StoreWall(r.xMin, r.xMax, r.yMax - half, true);
            StoreWall(r.yMin + thick, r.yMax - thick, r.xMin + half, false);
            StoreWall(r.yMin + thick, r.yMax - thick, r.xMax - half, false);
            Put(r.center.x, r.center.y).Box(_yard, new Vector3(0f, 0.02f, 0f), new Vector3(r.width - 0.4f, 0.06f, r.height - 0.4f), 0f);
            StoreRim(r.xMin + 0.5f, r.xMax - 0.5f, r.yMax - thick, 0f);
            StoreRim(r.yMin + 1.6f, r.yMax - 0.7f, r.xMin + thick, -90f);
            StoreRim(r.yMin + 1.9f, r.yMax - 0.7f, r.xMax - thick, 90f);

            // Front: hazard paint, no entry on the left, the sign of the blasters on the right, bars before two air holes
            float face = r.yMin;
            foreach (float s in new[] { -1f, 1f })
            {
                float x = door + s * (gap + 1.13f);
                PropKit k = Put(x, face);
                k.Box(_hazard, new Vector3(0f, 0.62f, -0.012f), new Vector3(1.6f, 0.28f, 0.03f), 0f);
                k.Box(_void, new Vector3(0f, 2.14f, -0.006f), new Vector3(1.1f, 0.34f, 0.02f), 0f);
                k.Box(_wall, new Vector3(0f, 2.38f, -0.04f), new Vector3(1.4f, 0.14f, 0.2f), 0.02f);
                k.Box(_wall, new Vector3(0f, 1.92f, -0.06f), new Vector3(1.4f, 0.1f, 0.24f), 0.02f);
                for (int i = -2; i <= 2; i++) k.Cyl(_rust, new Vector3(i * 0.22f, 1.94f, -0.07f), new Vector3(i * 0.22f, 2.34f, -0.07f), 0.024f, -1f, 6);
            }
            Quaternion tilt = Quaternion.Euler(24f, 0f, 0f);
            PropKit sign = Put(door - gap - 1.13f, face - 0.2f);
            sign.Box(_woodDark, new Vector3(0f, 1.3f, 0f), new Vector3(1.9f, 0.5f, 0.06f), 0.02f, tilt);
            sign.Picture(_noEntry, new Vector3(0f, 1.3f, 0f) + tilt * new Vector3(0f, 0f, -0.036f), 1.8f, 0.375f, tilt);
            foreach (float s in new[] { -0.7f, 0.7f }) sign.Cyl(_dark, new Vector3(s, 1.3f, 0.02f), new Vector3(s, 1.36f, 0.2f), 0.03f, -1f, 6);
            StoreDanger(Put(door + gap + 1.13f, face - 0.24f), new Vector3(0f, 1.32f, 0f), 0.78f, tilt);

            BuildStoreInside(r);
            BuildStoreFront(door, face);
            PointLight("BlastStore", new Vector3(door, _base + 2.3f, r.center.y + 0.5f), Palette.LanternAmber, 6f, 6.5f);
            _base = 0f;
        }

        /// <summary>Brick wall of the store, as high as the piece that will be blown out of it. Works on any floor, unlike Wall.</summary>
        private static void StoreWall(float from, float to, float line, bool alongX)
        {
            const float h = CrackedWall.Height, thick = 0.4f;
            float len = to - from, mid = (from + to) * 0.5f;
            PropKit k = alongX ? Put(mid, line) : Put(line, mid, 90f);
            k.Box(_brick, new Vector3(0f, h * 0.5f, 0f), new Vector3(len, h, thick), 0.02f);
            k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(len + 0.04f, 0.4f, thick + 0.1f), 0.03f);
            int stones = Mathf.Max(2, Mathf.RoundToInt(len / 1.1f));
            for (int i = 0; i < stones; i++) // coping in pieces, some of them have slipped
            {
                float w = len / stones;
                k.Box(_wall, new Vector3(-len * 0.5f + (i + 0.5f) * w, h + 0.05f, Rand(-0.03f, 0.03f)), new Vector3(w - 0.02f, 0.13f, thick + 0.2f), 0.03f, Quaternion.Euler(0f, Rand(-2.5f, 2.5f), Rand(-1.2f, 1.2f)));
            }
            foreach (float e in new[] { -1f, 1f }) // piers at both ends
            {
                k.Box(_brick, new Vector3(e * (len * 0.5f - 0.2f), h * 0.5f, 0f), new Vector3(0.4f, h, thick + 0.16f), 0.03f);
                k.Box(_wall, new Vector3(e * (len * 0.5f - 0.2f), h + 0.13f, 0f), new Vector3(0.56f, 0.13f, thick + 0.34f), 0.03f);
            }
            for (int i = 0; i < Mathf.RoundToInt(len * 2.6f); i++) // bricks that stand out, and dark ones
                foreach (float f in new[] { -1f, 1f })
                    k.Box(i % 3 == 0 ? _quarryDark : _brick, new Vector3(Rand(-0.5f, 0.5f) * (len - 1f), 0.56f + Mathf.Floor(Rand(0f, 13f)) * 0.145f, f * (thick * 0.5f + 0.008f)), new Vector3(0.26f, 0.12f, 0.03f), 0.012f);
            Vector3 size = alongX ? new Vector3(len, h, thick) : new Vector3(thick, h, len);
            Solid(new Vector3(alongX ? mid : line, _base + h * 0.5f, alongX ? line : mid), size, "Street_Solid"); // chests stand close to these on purpose
        }

        /// <summary>What is left of the roof along one wall: torn concrete with its irons. With yaw 0 it hangs out to the south.</summary>
        private static void StoreRim(float from, float to, float line, float yaw)
        {
            int n = Mathf.RoundToInt((to - from) / 0.62f);
            float w = (to - from) / n;
            for (int i = 0; i < n; i++)
            {
                float at = from + (i + 0.5f) * w, deep = (i == 0 || i == n - 1 ? 0.8f : 0.24f) + Rand(0f, 0.34f);
                PropKit k = yaw == 0f ? Put(at, line) : Put(line, at, yaw);
                k.Box(_wall, new Vector3(0f, CrackedWall.Height - 0.12f, 0.1f - deep * 0.5f), new Vector3(w + 0.03f, 0.2f, deep + 0.2f), 0.04f, Quaternion.Euler(Rand(-3f, 5f), Rand(-8f, 8f), Rand(-2f, 2f)));
                for (int j = 0; j < 2; j++)
                {
                    float x = (j - 0.5f) * w * 0.6f, l = Rand(0.16f, 0.46f), y = CrackedWall.Height - 0.14f;
                    k.Tube(_rust, 0.018f, new Vector3(x, y, -deep), new Vector3(x + Rand(-0.05f, 0.05f), y + 0.02f, -deep - l * 0.6f), new Vector3(x + Rand(-0.1f, 0.1f), y - Rand(0.05f, 0.2f), -deep - l));
                }
            }
        }

        /// <summary>Yellow diamond with a bomb on it, its fuse is burning.</summary>
        private static void StoreDanger(PropKit k, Vector3 c, float size, Quaternion tilt)
        {
            Vector3 On(float x, float y, float z) => c + tilt * (new Vector3(x, y, 0f) * size + new Vector3(0f, 0f, z));
            Quaternion turned = tilt * Quaternion.Euler(0f, 0f, 45f);
            k.Box(_black, c, new Vector3(size, size, 0.05f), 0.02f, turned);
            k.Box(_amber, On(0f, 0f, -0.02f), new Vector3(size - 0.09f, size - 0.09f, 0.05f), 0.02f, turned);
            k.Cyl(_black, On(-0.06f, -0.1f, -0.03f), On(-0.06f, -0.1f, -0.062f), size * 0.25f, -1f, 20, 0f);
            k.Box(_black, On(0.1f, 0.11f, -0.05f), new Vector3(0.17f, 0.12f, 0.03f) * size, 0f, tilt * Quaternion.Euler(0f, 0f, -40f));
            k.Tube(_black, 0.02f, On(0.1f, 0.12f, -0.05f), On(0.16f, 0.24f, -0.05f), On(0.1f, 0.34f, -0.05f), On(0f, 0.35f, -0.05f));
            for (int i = 0; i < 4; i++) k.Box(_red, On(-0.03f, 0.35f, -0.05f), new Vector3(0.24f, 0.045f, 0.02f) * size, 0f, tilt * Quaternion.Euler(0f, 0f, i * 45f));
            k.Ball(_paper, On(-0.14f, -0.02f, -0.062f), new Vector3(0.09f, 0.09f, 0.02f) * size, 8);
            foreach (float s in new[] { -0.2f, 0.2f }) k.Cyl(_dark, On(s, 0.1f, 0.02f), On(s, 0.1f, 0.02f) + new Vector3(0f, 0.02f, 0.2f), 0.03f, -1f, 6);
        }

        private static void BuildStoreInside(Rect r)
        {
            // Kegs of powder in the middle, one has burst
            float back = r.yMax - 0.4f;
            foreach (var (x, y, z) in new[] { (-83.28f, 0f, 0.46f), (-82.52f, 0f, 0.44f), (-82.9f, 0.66f, 0.42f) }) StoreKeg(Put(x, back - z, x * 50f, 0.05f + y), Vector3.zero);
            Solid(new Vector3(-82.9f, _base + 0.65f, back - 0.4f), new Vector3(1.4f, 1.3f, 0.75f), "Street_Solid");
            PropKit k = Put(-83.5f, -89.1f, 24f, 0.05f);
            k.Lump(_rubber, new Vector3(0f, 0f, 0f), new Vector3(1f, 0.16f, 0.7f), 4f, 0.12f, 12); // spilled powder
            for (int i = 0; i < 5; i++) k.Box(_woodDark, new Vector3(Rand(-0.5f, 0.5f), 0.06f, Rand(-0.4f, 0.4f)), new Vector3(0.5f, 0.03f, 0.1f), 0.01f, Quaternion.Euler(Rand(-8f, 8f), Rand(0f, 180f), 0f));

            // Boxes of charges along the western wall, a drum of cable and the blasters' plunger in the east
            foreach (float y in new[] { 0.05f, 0.55f })
            {
                var p = new Vector3(-85.68f, _base + y, -90.55f);
                LongCrate(K(p), p, y < 0.1f ? 90f : 86f);
            }
            Solid(new Vector3(-85.68f, _base + 0.53f, -90.55f), new Vector3(0.78f, 1.05f, 1.86f), "Street_Solid");
            k = Put(-85.66f, -90.55f, 90f, 1.06f);
            for (int i = 0; i < 4; i++) StoreSticks(k, new Vector3(-0.6f + i * 0.34f, 0f, i % 2 * 0.16f - 0.08f), i * 23f);
            k = Put(-80.24f, -90.2f, 0f, 0.05f);
            CrateAt(k, Vector3.zero, 0.62f);
            StorePlunger(k, new Vector3(0f, 0.62f, 0f), 30f);
            Solid(new Vector3(-80.24f, _base + 0.6f, -90.2f), new Vector3(0.62f, 1.2f, 0.62f), "Street_Solid");
            k = Put(-80.4f, -90.9f, 0f, 0.05f);
            foreach (float y in new[] { 0.04f, 0.5f }) k.Cyl(_woodLight, new Vector3(0f, y, 0f), new Vector3(0f, y + 0.06f, 0f), 0.4f, -1f, 18);
            for (int i = 0; i < 5; i++) k.Ring(_fabricRust, new Vector3(0f, 0.15f + i * 0.075f, 0f), Vector3.up, 0.24f, 0.04f, 18);
            Solid(new Vector3(-80.4f, _base + 0.3f, -90.9f), new Vector3(0.8f, 0.6f, 0.8f), "Street_Solid");

            // Pieces of the roof on the floor, low enough to step over
            foreach (var (x, z, yaw, w, d) in new[] { (-84.4f, -90.2f, 18f, 1f, 0.7f), (-81.7f, -90f, -32f, 0.8f, 0.6f), (-82.1f, -91f, 70f, 0.7f, 0.5f) })
            {
                k = Put(x, z, yaw, 0.05f);
                k.Box(_wall, new Vector3(0f, 0.07f, 0f), new Vector3(w, 0.14f, d), 0.04f, Quaternion.Euler(3f, 0f, -4f));
                foreach (float s in new[] { -0.3f, 0.3f }) k.Cyl(_rust, new Vector3(s * w, 0.08f, d * 0.4f), new Vector3(s * w + 0.06f, 0.16f, d * 0.5f + 0.26f), 0.016f, -1f, 5);
            }
            for (int i = 0; i < 16; i++)
            {
                float s = Rand(0.1f, 0.24f);
                Put(Rand(-85.2f, -80.9f), Rand(-91f, -88.6f), Rand(0f, 360f), 0.05f).Box(i % 3 == 0 ? _brick : _wall, new Vector3(0f, s * 0.25f, 0f), new Vector3(s * 1.4f, s * 0.6f, s), 0.02f);
            }
            float floor = _base + 0.053f;
            GroundDecal(_stain, -83f, -89.4f, 3.4f, 2.4f, 20f, floor);
            GroundDecal(_leaves, -84.8f, -88.6f, 1.6f, 1.4f, 70f, floor + 0.002f);
        }

        private static void BuildStoreFront(float door, float face)
        {
            // Rails that ran in through the doorway and end at the bricks now
            const float len = 4.6f;
            PropKit k = Put(door, face - len * 0.5f);
            for (int i = 0; i * 0.8f < len; i++) k.Box(_woodDark, new Vector3(Rand(-0.04f, 0.04f), 0.02f, len * 0.5f - 0.42f - i * 0.8f), new Vector3(1.3f, 0.07f, 0.24f), 0.02f, Quaternion.Euler(0f, Rand(-5f, 5f), 0f));
            k.Box(_rust, new Vector3(-0.36f, 0.08f, 0f), new Vector3(0.07f, 0.07f, len), 0.01f);
            k.Box(_rust, new Vector3(0.36f, 0.08f, 0.5f), new Vector3(0.07f, 0.07f, len - 1f), 0.01f);
            k.Box(_rust, new Vector3(0.44f, 0.08f, -len * 0.5f + 0.46f), new Vector3(0.07f, 0.07f, 1f), 0.01f, Quaternion.Euler(0f, -10f, 0f)); // this one has sprung
            Prop(QuarryTub, -86.1f, -93.5f, 84f, new Vector3(1.9f, 1.2f, 1.2f), 0f);
            Put(-85f, -92.9f).Lump(_quarryStone, new Vector3(0f, 0.06f, 0f), Vector3.one * 0.3f, 3f, 0.16f, 7);

            // Where the blasters took cover: sandbags, the plunger, its cable still leads to the wall
            Sack(-80.5f, -94.7f, 4f);
            k = Put(-82.2f, -95.5f, -12f);
            StorePlunger(k, Vector3.zero, 0f);
            Block(-82.2f, -95.5f, 0.4f, 0.5f, 0.4f);
            K(new Vector3(door, 0f, -94f)).Tube(_black, 0.022f, new Vector3(-82.2f, _base + 0.1f, -95.3f), new Vector3(-82.05f, _base + 0.025f, -94.9f), new Vector3(-82.36f, _base + 0.025f, -94.2f), new Vector3(-82.1f, _base + 0.025f, -93.4f),
                new Vector3(-82.3f, _base + 0.025f, -92.6f), new Vector3(-82.5f, _base + 0.3f, -92.08f));
            for (int i = 0; i < 7; i++) Put(Rand(-85.4f, -80.4f), face - Rand(0.3f, 1f), Rand(0f, 360f)).Box(i % 3 == 0 ? _wall : _brick, new Vector3(0f, 0.05f, 0f), new Vector3(Rand(0.2f, 0.32f), 0.1f, 0.14f), 0.02f);
            foreach (var (x, z) in new[] { (-86.9f, -91.6f), (-79.2f, -92.4f), (-86.9f, -88.4f), (-79.2f, -90.8f) }) GrassTuft(x, z);
            Mark(_stain, door, face - 1f, 3.2f, 1.6f, 6f, 0.004f);
        }

        /// <summary>Small wooden keg with two hoops, standing.</summary>
        private static void StoreKeg(PropKit k, Vector3 p)
        {
            k.Cyl(_woodLight, p, p + new Vector3(0f, 0.33f, 0f), 0.27f, 0.34f, 14, 0.01f);
            k.Cyl(_woodLight, p + new Vector3(0f, 0.32f, 0f), p + new Vector3(0f, 0.65f, 0f), 0.34f, 0.27f, 14, 0.01f);
            foreach (float y in new[] { 0.12f, 0.53f }) k.Ring(_dark, p + new Vector3(0f, y, 0f), Vector3.up, 0.295f, 0.025f, 18);
            k.Cyl(_dark, p + new Vector3(0f, 0.64f, 0f), p + new Vector3(0f, 0.665f, 0f), 0.24f, -1f, 14, 0f);
            k.Box(_red, p + new Vector3(0f, 0.34f, -0.335f), new Vector3(0.22f, 0.2f, 0.03f), 0.01f, Quaternion.Euler(0f, 0f, 45f));
        }

        /// <summary>Three charges tied together.</summary>
        private static void StoreSticks(PropKit k, Vector3 p, float yaw)
        {
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            foreach (var (x, y) in new[] { (-0.05f, 0.05f), (0.05f, 0.05f), (0f, 0.135f) }) k.Cyl(_red, p + q * new Vector3(x, y, -0.17f), p + q * new Vector3(x, y, 0.17f), 0.048f, -1f, 9);
            k.Box(_dark, p + q * new Vector3(0f, 0.08f, 0f), new Vector3(0.2f, 0.18f, 0.06f), 0.02f, q);
            k.Tube(_fabricCream, 0.01f, p + q * new Vector3(0f, 0.135f, 0.17f), p + q * new Vector3(0.05f, 0.2f, 0.25f), p + q * new Vector3(0.12f, 0.1f, 0.3f));
        }

        /// <summary>Box with a T handle that sets off the charges.</summary>
        private static void StorePlunger(PropKit k, Vector3 p, float yaw)
        {
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            k.Box(_red, p + new Vector3(0f, 0.17f, 0f), new Vector3(0.36f, 0.32f, 0.28f), 0.03f, q);
            k.Box(_dark, p + new Vector3(0f, 0.34f, 0f), new Vector3(0.4f, 0.05f, 0.32f), 0.015f, q);
            k.Cyl(_steel, p + new Vector3(0f, 0.34f, 0f), p + new Vector3(0f, 0.68f, 0f), 0.025f, -1f, 7);
            k.Cyl(_woodDark, p + q * new Vector3(-0.2f, 0.7f, 0f), p + q * new Vector3(0.2f, 0.7f, 0f), 0.035f, -1f, 8);
            foreach (float s in new[] { -0.09f, 0.09f }) k.Cyl(_brass, p + q * new Vector3(s, 0.24f, -0.13f), p + q * new Vector3(s, 0.24f, -0.19f), 0.03f, -1f, 7);
        }

        // ------------------------------------------------------------------ loose ground

        /// <summary>A patch of earth around each spot, and something crooked beside it that catches the eye.</summary>
        private static void BuildDigGround()
        {
            PlaceDef Spot(string id) => System.Array.Find(BenSatLayout.DigSpots, d => d.id == id);

            // Quarry, upper corner: bare earth, a crooked post with a miner's lamp
            PlaceDef q = Spot("town_dig_quarry");
            _base = BenSatLayout.Terrace;
            DigEarth(q.x, q.z, 4.4f, 3.6f, 0f, 9);
            DigPost(q.x + 1.6f, q.z + 1f, 12f);
            DigBush(q.x - 1.5f, q.z + 1.1f, 1f);
            _base = 0f;

            // Behind the school: the pupils' vegetable bed, given back to the grass
            q = Spot("town_dig_school");
            const float w = 3.9f, d = 4.2f;
            Tiles(_grass, q.x - w * 0.5f, q.x + w * 0.5f, q.z - d * 0.5f, q.z + d * 0.5f, PadTop + 0.024f, 0.05f);
            for (int i = 0; i < 9; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    if ((i * 2 + (int)s) % 7 == 3) continue; // gone
                    Put(q.x - w * 0.5f + (i + 0.5f) * w / 9f, q.z + s * d * 0.5f, Rand(-7f, 7f), PadTop).Box(_brick, new Vector3(0f, 0.05f, 0f), new Vector3(0.38f, 0.13f, 0.2f), 0.02f, Quaternion.Euler(Rand(-6f, 6f), 0f, Rand(-4f, 4f)));
                    Put(q.x + s * w * 0.5f, q.z - d * 0.5f + (i + 0.5f) * d / 9f, 90f + Rand(-7f, 7f), PadTop).Box(_brick, new Vector3(0f, 0.05f, 0f), new Vector3(0.38f, 0.13f, 0.2f), 0.02f, Quaternion.Euler(Rand(-6f, 6f), 0f, Rand(-4f, 4f)));
                }
            _base = 0.05f;
            DigEarth(q.x, q.z, 2.6f, 2.2f, 0f, 14, false);
            DigBush(q.x - 1.4f, q.z + 1.6f, 0.9f);
            DigSpade(q.x + 1.45f, q.z + 1.5f, 24f);
            _base = 0f;

            // By the spur: ballast and earth, a signal that somebody has run into
            q = Spot("town_dig_spur");
            DigEarth(q.x, q.z, 4.6f, 3.8f, PadTop, 12);
            DigSignal(q.x + 1.7f, q.z + 1.7f);
            DigBush(q.x - 1.8f, q.z + 1.2f, 0.9f);
        }

        private static void DigEarth(float x, float z, float w, float d, float lift, int tufts, bool gravel = true)
        {
            PropKit k = Put(x, z, x * 7f, lift);
            if (gravel) k.Lump(_ballast, Vector3.zero, new Vector3(w, 0.06f, d), x, 0.07f, 30);
            k.Lump(_soil, new Vector3(0.1f, 0.012f, -0.06f), new Vector3(w, 0.07f, d) * (gravel ? 0.62f : 1f), x + 3f, 0.08f, 30);
            for (int i = 0; i < 26; i++)
            {
                float a = i * 2.4f, t = Mathf.Sqrt((i + 6f) / 32f), s = Rand(0.08f, 0.2f);
                k.Lump(i % 4 == 0 ? _wall : i % 4 == 2 && gravel ? _ballast : _soil, new Vector3(Mathf.Cos(a) * t * w * 0.5f, 0.03f, Mathf.Sin(a) * t * d * 0.5f), new Vector3(s * 1.3f, s * 0.6f, s), i, 0.18f, 6);
            }
            for (int i = 0; i < tufts; i++)
            {
                float a = i * 360f / tufts + Rand(-12f, 12f), r = Rand(0.4f, 0.54f);
                Quaternion q = Quaternion.Euler(0f, a, 0f);
                GrassTuft(x + (q * Vector3.right).x * w * r, z + (q * Vector3.right).z * d * r);
            }
        }

        /// <summary>Crooked post with a lamp on a nail.</summary>
        private static void DigPost(float x, float z, float lean)
        {
            PropKit k = Put(x, z, 0f).Shift(Vector3.zero, Quaternion.Euler(6f, 0f, -lean));
            k.Box(_woodDark, new Vector3(0f, 0.95f, 0f), new Vector3(0.16f, 2.1f, 0.16f), 0.03f);
            k.Box(_woodLight, new Vector3(-0.1f, 1.62f, -0.1f), new Vector3(0.9f, 0.2f, 0.05f), 0.02f, Quaternion.Euler(0f, 0f, 9f));
            k.Box(_woodLight, new Vector3(0.05f, 1.28f, -0.1f), new Vector3(0.66f, 0.18f, 0.05f), 0.02f, Quaternion.Euler(0f, 0f, -14f));
            k.Box(_fabricRust, new Vector3(-0.42f, 1.42f, -0.13f), new Vector3(0.22f, 0.36f, 0.03f), 0.01f, Quaternion.Euler(0f, 0f, 6f));
            k = Put(x, z);
            k.Cyl(_dark, new Vector3(0.36f, 1.9f, -0.12f), new Vector3(0.64f, 1.9f, -0.18f), 0.022f, -1f, 6);
            var p = new Vector3(0.6f, 1.55f, -0.18f);
            k.Cyl(_dark, p + Vector3.up * 0.2f, p + Vector3.up * 0.35f, 0.012f, -1f, 5);
            k.Cyl(_red, p + Vector3.up * 0.12f, p + Vector3.up * 0.22f, 0.13f, 0.06f, 10);
            k.Cyl(_bulb, p - Vector3.up * 0.1f, p + Vector3.up * 0.12f, 0.09f, -1f, 10);
            k.Cyl(_red, p - Vector3.up * 0.18f, p - Vector3.up * 0.1f, 0.12f, -1f, 10);
            for (int i = 0; i < 4; i++) k.Cyl(_dark, p + Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0.11f, -0.12f, 0f), p + Quaternion.Euler(0f, i * 90f, 0f) * new Vector3(0.11f, 0.14f, 0f), 0.012f, -1f, 5);
            Block(x, z, 0.3f, 1.8f, 0.3f);
            PointLight("MinersLamp", new Vector3(x + 0.4f, _base + 1.5f, z - 0.8f), Palette.LanternAmber, 3f, 5f);
        }

        /// <summary>Bush that has dried up.</summary>
        private static void DigBush(float x, float z, float size)
        {
            PropKit k = Put(x, z, x * 31f);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 40f + Rand(-10f, 10f);
                Vector3 knee = Quaternion.Euler(0f, a, 0f) * new Vector3(0.16f, 0.42f, 0f) * size, tip = Quaternion.Euler(0f, a + Rand(-20f, 20f), 0f) * new Vector3(Rand(0.36f, 0.56f), Rand(0.72f, 1.1f), 0f) * size;
                k.Cyl(_woodDark, Vector3.zero, knee, 0.045f * size, 0.032f * size, 6);
                k.Cyl(_woodDark, knee, tip, 0.03f * size, 0.01f, 5);
                k.Cyl(_woodDark, Vector3.Lerp(knee, tip, 0.4f), Vector3.Lerp(knee, tip, 0.5f) + Quaternion.Euler(0f, a + 80f, 0f) * new Vector3(0.24f, 0.24f, 0f) * size, 0.02f * size, 0.008f, 5);
                if (i % 3 == 0) k.Ball(_leafWarm, tip, new Vector3(0.14f, 0.09f, 0.12f), 6);
            }
            k.Picture(_leaves, new Vector3(0f, 0.09f, 0f), 1.4f * size, 1.4f * size, Quaternion.Euler(90f, 0f, 0f));
            Block(x, z, 0.5f, 0.8f, 0.5f);
        }

        /// <summary>Spade stuck in the earth, a watering can beside it.</summary>
        private static void DigSpade(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw).Shift(Vector3.zero, Quaternion.Euler(-10f, 0f, 8f));
            k.Box(_steel, new Vector3(0f, 0.12f, 0f), new Vector3(0.32f, 0.4f, 0.04f), 0.02f);
            k.Cyl(_woodLight, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 1.25f, 0f), 0.034f, -1f, 8);
            k.Cyl(_red, new Vector3(-0.15f, 1.27f, 0f), new Vector3(0.15f, 1.27f, 0f), 0.034f, -1f, 8);
            k = Put(x - 0.7f, z + 0.25f, 200f);
            k.Cyl(_green, Vector3.zero, new Vector3(0f, 0.36f, 0f), 0.2f, 0.18f, 14);
            k.Cyl(_green, new Vector3(0.12f, 0.1f, 0f), new Vector3(0.44f, 0.42f, 0f), 0.04f, 0.03f, 8);
            k.Cyl(_green, new Vector3(0.42f, 0.4f, 0f), new Vector3(0.48f, 0.46f, 0f), 0.04f, 0.09f, 10);
            k.Tube(_green, 0.02f, new Vector3(-0.17f, 0.12f, 0f), new Vector3(-0.36f, 0.26f, 0f), new Vector3(-0.17f, 0.36f, 0f));
        }

        /// <summary>Old signal, knocked askew. Its lower lamp still glows a little.</summary>
        private static void DigSignal(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_wall, new Vector3(0f, 0.1f, 0f), new Vector3(0.7f, 0.34f, 0.7f), 0.05f, Quaternion.Euler(4f, 8f, 9f));
            k = Put(x, z, 0f, PadTop + 0.1f).Shift(Vector3.zero, Quaternion.Euler(4f, 0f, 15f));
            k.Cyl(_rust, Vector3.zero, new Vector3(0f, 2.5f, 0f), 0.07f, 0.055f, 10);
            k.Box(_hazard, new Vector3(0f, 0.85f, 0f), new Vector3(0.18f, 0.5f, 0.18f), 0.01f);
            Quaternion tilt = Quaternion.Euler(22f, 0f, 0f);
            var head = new Vector3(0f, 2.3f, -0.12f);
            k.Box(_black, head, new Vector3(0.42f, 1.02f, 0.2f), 0.08f, tilt);
            for (int i = 0; i < 2; i++)
            {
                Vector3 p = head + tilt * new Vector3(0f, 0.24f - i * 0.48f, -0.12f);
                k.Cyl(_dark, p + tilt * Vector3.forward * 0.03f, p + tilt * Vector3.back * 0.14f, 0.17f, -1f, 14);
                k.Ball(i == 0 ? _winDark : _bulb, p + tilt * Vector3.back * 0.1f, Vector3.one * 0.24f, 12);
            }
            for (int i = 0; i < 5; i++) k.Box(_steel, new Vector3(0.16f, 0.4f + i * 0.36f, 0f), new Vector3(0.24f, 0.03f, 0.03f), 0f);
            Block(x, z, 0.7f, 2.4f, 0.7f);
            PointLight("OldSignal", new Vector3(x - 0.7f, 2f, z - 1f), Palette.LanternAmber, 3.4f, 6f);
        }
    }
}
#endif
