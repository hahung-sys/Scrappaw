#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The old school with its yard.
    public static partial class BenSatBuilder
    {
        private const float SchoolGate = -100.5f;

        private static void GroundSchool()
        {
            Pad(-137f, -110f, -55f, -41.4f, _grass);
            Yard(-110f, -68f, -55f, -41.4f);
            Pad(-137f, -68f, -41.4f, -24f, _paving);
        }

        private static void LootSchool(Transform root)
        {
            Chest(root, "Tủ Đồ Thất Lạc Lớp 1A", -130.6f, -26.5f, "general", 2, Palette.PropCrateWood);
            Chest(root, "Tủ Hồ Sơ Giáo Viên", -98.8f, -26.5f, "motel", 3, Palette.PropContainer);
            Chest(root, "Tủ Thuốc Học Đường", -105.8f, -36.4f, "meds", 2, Palette.HeroCream);
            Chest(root, "Ba Lô Học Trò Bỏ Quên", -112.4f, -43.4f, "food", 2, Palette.PropAwningWarm);
            Find(root, "cloth", -120.4f, -30f, "general");
            Find(root, "energy_drink", -108.8f, -34.4f, "food");
            Find(root, "old_watch", -89.2f, -28.4f, "motel");
            Find(root, "bandage", -76.4f, -52.4f, "meds");
            Find(root, "tape", -74f, -31f, "general");
        }

        private static void BuildSchool()
        {
            Rect r = BenSatLayout.School;
            const float one = -119.5f, two = -107f, three = -97.5f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            _piers = 20f;
            Hall(r, _ochre, _tile, new[] { (-122f, 2.4f), (-109.6f, 2.4f), (-102.2f, 2.4f), (-88f, 3f) }, new[] { (-109.6f, 2.2f), (-80.4f, 2.4f) }, null, new[] { (-33f, 2.6f) });
            Run(false, one, r.yMin + 0.5f, r.yMax - 0.5f, _plaster, (-28.6f, 2.2f));
            Run(false, two, r.yMin + 0.5f, r.yMax - 0.5f, _plaster);
            Run(false, three, r.yMin + 0.5f, r.yMax - 0.5f, _plaster, (-29f, 2.2f));
            _piers = 4.6f;
            Put((three + r.xMax) * 0.5f, r.center.y).Box(_woodFloor, new Vector3(0f, PadTop + 0.018f, 0f), new Vector3(r.xMax - three - 0.75f, 0.03f, r.height - 1f), 0f);

            // Front: tall windows with green shutters, boards over the doors
            foreach (var (x, pane) in new[] { (-129.4f, _winDark), (-125.8f, _winWarm), (-116.8f, _winCat), (-113.2f, _winDark), (-105.2f, _winWarm), (-99.2f, _winDark), (-94.6f, _winWarm), (-91.4f, _winDark), (-84.4f, _winCat), (-80.8f, _winWarm) }) SchoolWindow(x, face, pane);
            HangSign(_teachersBoard, -102.2f, 3.95f, r.yMin + 0.25f, 3f, 3.4f);
            HangSign(_libraryBoard, -88f, 3.95f, r.yMin + 0.25f, 3f, 3.4f);

            // Veranda: columns and a beam, garlands of little flags from the last school feast
            Tiles(_checker, r.xMin, r.xMax, -41.2f, r.yMin, PadTop + 0.012f, 0.05f);
            for (int i = 0; i < 10; i++)
            {
                float x = r.xMin + 0.4f + i * (r.width - 0.8f) / 9f;
                PropKit k = Put(x, -41f, 0f, PadTop);
                k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(0.52f, 0.4f, 0.52f), 0.03f);
                k.Box(_ochre, new Vector3(0f, 1.6f, 0f), new Vector3(0.34f, 2.8f, 0.34f), 0.03f);
                k.Box(_wall, new Vector3(0f, 3.02f, 0f), new Vector3(0.5f, 0.14f, 0.5f), 0.03f);
                k.Box(_woodDark, new Vector3(0f, 3.16f, 1.5f), new Vector3(0.14f, 0.16f, 3.2f), 0.02f);
                Block(x, -41f, 0.4f, 3f, 0.4f);
                if (i > 0) SchoolFlags(new Vector3(x - (r.width - 0.8f) / 9f, 3f, -41.1f), new Vector3(x, 3f, -41.1f), 7);
            }
            Put(r.center.x - 13.5f, -41f).Box(_woodDark, new Vector3(0f, 3.2f, 0f), new Vector3(r.width * 0.5f, 0.14f, 0.16f), 0.02f);
            Put(r.center.x + 13.5f, -41f).Box(_woodDark, new Vector3(0f, 3.2f, 0f), new Vector3(r.width * 0.5f, 0.14f, 0.16f), 0.02f);
            SchoolDrum(-95.4f, -39.6f);
            Bench(-126f, -38.9f, 180f);
            Bench(-115.4f, -38.9f, 180f);
            foreach (float x in new[] { -119.2f, -106f, -79f }) Pot(x, -38.7f);

            // Two classrooms
            SchoolClass(-125.9f, back, 0);
            SchoolClass(-115f, back, 1);
            Window(Put(-131f, back), new Vector3(0f, 2.1f, 0f), 0.9f, 1.4f, _winDark);

            // Teachers' room
            foreach (var (x, z) in new[] { (-104.4f, -31.4f), (-100.6f, -33f) })
            {
                Desk(x, z);
                Block(x, z, 1.6f, 0.9f, 0.8f);
                SchoolChair(x + 0.1f, z + 0.9f, 170f);
            }
            Wardrobe(Put(-105.4f, -26.2f, 0f, PadTop), 1);
            Block(-105.4f, -26.2f, 1.7f, 2f, 0.8f);
            PropKit f = Put(-102f, back);
            f.Picture(_map, new Vector3(0f, 2.1f, -0.03f), 2.2f, 1.6f);
            Put(-103.9f, back).Picture(_timetable, new Vector3(0.1f, 2.2f, -0.05f), 1f, 0.75f);
            Paper(-102.4f, -29f, 0.03f);
            Paper(-103f, -34.4f, 0.03f);

            // Library
            foreach (float x in new[] { -94.6f, -90.4f, -86.2f }) SchoolBooks(x, -25.95f, 0f);
            foreach (float x in new[] { -94f, -85f }) SchoolBooks(x, -30.4f, 0f);
            SchoolBooks(-81.2f, -29.4f, 80f);
            Table(-93.6f, -34.6f);
            Table(-82.6f, -35f);
            for (int i = 0; i < 9; i++) // books on the floor
            {
                PropKit k = Put(Rand(-96f, -80f), Rand(-32.6f, -28f), Rand(0f, 360f), PadTop + 0.034f);
                k.Box(Pick(_red, _sea, _green, _amber), new Vector3(0f, 0.03f, 0f), new Vector3(0.3f, 0.05f, 0.4f), 0.01f);
                if (i % 2 == 0) k.Box(_paper, new Vector3(0.2f, 0.05f, 0f), new Vector3(0.28f, 0.03f, 0.38f), 0.01f, Quaternion.Euler(0f, 0f, 6f));
            }
            _base = 0.02f;
            Rug(-88f, -33.4f, 3.4f, 2.6f, _fabricRust);
            _base = 0f;
            foreach (float x in new[] { -125.6f, -113.2f, -102.6f, -88f }) CableLantern(new Vector3(x, 3.4f, r.yMin + 0.25f), new Vector3(x, 3.4f, r.yMax - 0.25f), new Vector3(x, 3.6f, -32.4f));

            BuildSchoolYard();
        }

        private static void BuildSchoolYard()
        {
            // Wall along Phố Ga, with the gate; towards the lane it stops short
            SchoolFence(-136.6f, SchoolGate - 4f, -54.6f, true);
            SchoolFence(SchoolGate + 4f, -68.4f, -54.6f, true);
            SchoolFence(-54.4f, -46f, -68.4f, false);
            foreach (float s in new[] { -1f, 1f })
            {
                PropKit k = Put(SchoolGate + s * 4f, -54.6f);
                k.Box(_ochre, new Vector3(0f, 1.9f, 0f), new Vector3(0.9f, 3.8f, 0.9f), 0.03f);
                k.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(1.06f, 0.48f, 1.06f), 0.03f);
                k.Box(_wall, new Vector3(0f, 3.86f, 0f), new Vector3(1.1f, 0.14f, 1.1f), 0.03f);
                k.Ball(_bulb, new Vector3(0f, 4.12f, 0f), Vector3.one * 0.36f, 12);
                Block(SchoolGate + s * 4f, -54.6f, 0.9f, 3.8f, 0.9f);
                // a wing of the gate, pushed open
                k = Put(SchoolGate + s * 3.5f, -53f, 90f - s * 6f);
                foreach (float y in new[] { 0.25f, 1.1f, 1.95f }) k.Box(_green, new Vector3(0f, y, 0f), new Vector3(2.8f, 0.09f, 0.07f), 0.01f);
                for (int i = 0; i < 9; i++) k.Cyl(_green, new Vector3(-1.36f + i * 0.34f, 0.15f, 0f), new Vector3(-1.36f + i * 0.34f, 2.2f, 0f), 0.025f, -1f, 6);
                k.Picture(_stencilPaw, new Vector3(0f, 1.5f, -0.06f), 0.6f, 0.6f);
                Block(SchoolGate + s * 3.5f, -53f, 2.8f, 2.1f, 0.14f, 90f - s * 6f);
            }
            Put(SchoolGate, -54.6f).Box(_dark, new Vector3(0f, 3.7f, 0f), new Vector3(7.4f, 0.2f, 0.2f), 0.03f);
            Neon("School", new Vector3(SchoolGate, 4.5f, -54.7f), 5.6f, 1.4f, 1.5f, 3.7f, Palette.RarityUncommon, 6f, 11f);

            // Flag
            PropKit p = Put(SchoolGate, -45.6f, 0f, PadTop);
            for (int i = 0; i < 3; i++) p.Box(i % 2 == 0 ? _wall : _brick, new Vector3(0f, 0.1f + i * 0.18f, 0f), new Vector3(2.6f - i * 0.7f, 0.2f, 2.6f - i * 0.7f), 0.03f);
            p.Cyl(_steel, new Vector3(0f, 0.5f, 0f), new Vector3(0f, 7.4f, 0f), 0.06f, 0.035f, 10);
            p.Ball(_brass, new Vector3(0f, 7.46f, 0f), Vector3.one * 0.18f, 10);
            for (int i = 0; i < 5; i++) p.Box(_fabricRust, new Vector3(0.22f + i * 0.38f, 6.7f - i * 0.05f, Mathf.Sin(i * 1.3f) * 0.12f), new Vector3(0.4f, 1.1f, 0.03f), 0.005f, Quaternion.Euler(0f, Mathf.Cos(i * 1.3f) * -18f, -5f));
            Block(SchoolGate, -45.6f, 2.6f, 0.4f, 2.6f);
            Block(SchoolGate, -45.6f, 0.9f, 3f, 0.9f);

            // Garden in the west: the old tree, a slide, a seesaw, bicycles
            SchoolTree(-123f, -49.8f);
            SchoolSlide(-131.6f, -49f);
            SchoolSeesaw(-115.6f, -50.6f);
            Tree(-134f, -44f, 1f);
            Tree(-113.4f, -47f, 0.85f);
            foreach (float x in new[] { -134f, -128.6f, -118f }) FlowerBed(x, -53f);
            for (int i = 0; i < 46; i++) GrassTuft(Rand(-136f, -111f), Rand(-54f, -42f));
            SchoolBikes(-131.4f, -43f);
            Bench(-117f, -44.2f, 180f);

            // Basketball in the east
            const float cx = -82f, cz = -48f;
            foreach (float s in new[] { -1f, 1f })
            {
                Mark(_zebra, cx, cz + s * 5.6f, 23f, 0.14f, 0f);
                Mark(_zebra, cx + s * 11.4f, cz, 11.2f, 0.14f, 90f);
                Mark(_zebra, cx + s * 8.4f, cz + 1.8f, 5.8f, 0.12f, 0f);
                Mark(_zebra, cx + s * 8.4f, cz - 1.8f, 5.8f, 0.12f, 0f);
                Mark(_zebra, cx + s * 5.6f, cz, 3.6f, 0.12f, 90f);
            }
            Mark(_zebra, cx, cz, 11.2f, 0.14f, 90f);
            Put(cx, cz, 0f, GroundY(cx, cz)).Ring(_cream, Vector3.zero, Vector3.up, 1.8f, 0.012f, 36);
            SchoolHoop(-70.2f, cz, -90f);
            SchoolHoop(-93.8f, cz, 90f);
            Put(-79.4f, -46.4f, 0f, PadTop).Ball(_rustPaint, new Vector3(0f, 0.2f, 0f), Vector3.one * 0.4f, 14);
            Bench(-86f, -42.6f, 180f);
            Bench(-78f, -42.6f, 180f);
            Barrier(-88f, -50.4f, 20f);
            Sack(-76.4f, -46f, 86f);
            // Hopscotch before the veranda
            for (int i = 0; i < 6; i++)
            {
                Mark(_zebra, -106.8f, -51.6f + i * 0.9f, 0.9f, 0.06f, 0f);
                foreach (float s in new[] { -0.45f, 0.45f }) if (i < 5) Mark(_zebra, -106.8f + s, -51.15f + i * 0.9f, 0.9f, 0.06f, 90f);
            }
            CrateAt(Put(-94.4f, -53f, 20f, PadTop), Vector3.zero, 0.9f);
            Block(-94.4f, -53f, 0.9f, 0.9f, 0.9f, 20f);

            // The passage in the east, out to both streets
            TreeBox(-69.6f, -35.4f);
            TreeBox(-69.6f, -27f);
            Bin(-76.4f, -26.6f, 4f, _green);
            Bike(-76.8f, -36f, 84f, _red);
            Bike(-76.6f, -37.6f, 96f, _sea);
            Bench(-69.8f, -31.4f, -90f);
            Barrels(-134.6f, -27f);
            Pallets(-134.8f, -35f, 6f);
            for (int i = 0; i < 8; i++) Mark(i % 2 == 0 ? _leaves : _wetPatch, Rand(-108f, -70f), Rand(-53f, -43f), Rand(1.4f, 2.8f), Rand(1.2f, 2.2f), Rand(0f, 360f), 0.004f + i % 3 * 0.001f);
            for (int i = 0; i < 8; i++) Paper(Rand(-108f, -72f), Rand(-53f, -40f));
            Lamp(-109f, -45f, -107.4f, -45.6f);
            Lamp(-92f, -42.8f, -91f, -44.4f);
            Lamp(-73.4f, -40f, -74.6f, -38.6f);
            Lamp(-127.4f, -43f, -126.4f, -44.6f);
        }

        // ------------------------------------------------------------------ school things

        private static void SchoolWindow(float x, float z, Material pane)
        {
            PropKit k = Put(x, z);
            Window(k, new Vector3(0f, 1.8f, 0f), 1.5f, 1.6f, pane);
            foreach (float s in new[] { -1f, 1f })
            {
                Quaternion q = Quaternion.Euler(0f, s * 24f, 0f);
                var c = new Vector3(s * 1.14f, 1.8f, -0.16f);
                k.Box(_green, c, new Vector3(0.7f, 1.7f, 0.05f), 0.02f, q);
                for (int l = 0; l < 7; l++) k.Box(_green, c + q * new Vector3(0f, -0.66f + l * 0.22f, -0.035f), new Vector3(0.56f, 0.08f, 0.04f), 0.01f, q);
            }
        }

        /// <summary>Blackboard on the back wall, the teacher's desk, two rows of benches; some lie on their side.</summary>
        private static void SchoolClass(float x, float back, int kind)
        {
            PropKit k = Put(x, back);
            k.Box(_woodDark, new Vector3(0f, 2f, -0.03f), new Vector3(4.4f, 1.7f, 0.08f), 0.03f);
            k.Box(_green, new Vector3(0f, 2f, -0.08f), new Vector3(4.2f, 1.5f, 0.02f), 0f);
            k.Box(_woodLight, new Vector3(0f, 1.12f, -0.14f), new Vector3(4.2f, 0.05f, 0.18f), 0.01f);
            for (int i = 0; i < 7; i++) k.Box(_paper, new Vector3(-1.4f + Rand(-0.1f, 0.1f), 2.55f - i * 0.18f, -0.095f), new Vector3(Rand(0.6f, 1.2f), 0.035f, 0.004f), 0f, Quaternion.Euler(0f, 0f, Rand(-1.5f, 1.5f)));
            k.Picture(_stencilPaw, new Vector3(1.2f - kind * 0.3f, 2f, -0.096f), 1.1f - kind * 0.3f, 1.1f - kind * 0.3f, Quaternion.Euler(0f, 0f, kind * -14f));
            k.Picture(_posters[kind + 1], new Vector3(3.1f, 2.1f, -0.03f), 0.9f, 1.26f, Quaternion.Euler(0f, 0f, 2f));
            Desk(x + 1.4f, -28.4f);
            Block(x + 1.4f, -28.4f, 1.6f, 0.9f, 0.8f);
            foreach (float z in new[] { -32.2f, -35.2f })
                foreach (float a in new[] { -3.4f, 0f })
                    SchoolDesk(x + a, z, z < -33f && a == 0f && kind == 1);
            SchoolDesk(x + 3.4f, -32.2f, kind == 0);
            for (int i = 0; i < 7; i++) Paper(x + Rand(-4f, 4f), Rand(-36.6f, -27f), 0.03f);
            Mark(_stain, x - 1f, -30f, 2.4f, 1.8f, 40f, 0.028f);
        }

        /// <summary>Desk and bench in one piece, for two; the pupils look north.</summary>
        private static void SchoolDesk(float x, float z, bool fallen)
        {
            PropKit k = Put(x, z, fallen ? 24f : Rand(-5f, 5f), PadTop + 0.02f);
            if (fallen) k.Shift(new Vector3(0f, 0.42f, 0f), Quaternion.Euler(-88f, 0f, 0f)).Shift(new Vector3(0f, -0.4f, 0f), Quaternion.identity);
            k.Box(_woodLight, new Vector3(0f, 0.74f, 0.24f), new Vector3(1.7f, 0.06f, 0.56f), 0.02f, Quaternion.Euler(-6f, 0f, 0f));
            k.Box(_woodDark, new Vector3(0f, 0.6f, 0.26f), new Vector3(1.6f, 0.04f, 0.46f), 0.01f);
            k.Box(_woodLight, new Vector3(0f, 0.44f, -0.42f), new Vector3(1.7f, 0.06f, 0.32f), 0.02f);
            foreach (float s in new[] { -0.76f, 0.76f })
            {
                k.Box(_dark, new Vector3(s, 0.37f, 0.36f), new Vector3(0.06f, 0.74f, 0.06f), 0.01f);
                k.Box(_dark, new Vector3(s, 0.22f, -0.42f), new Vector3(0.06f, 0.44f, 0.06f), 0.01f);
                k.Box(_dark, new Vector3(s, 0.05f, -0.04f), new Vector3(0.06f, 0.06f, 0.9f), 0.01f);
            }
            if (!fallen && Rand(0f, 1f) < 0.7f)
            {
                k.Box(Pick(_red, _sea, _amber), new Vector3(-0.4f, 0.8f, 0.24f), new Vector3(0.24f, 0.04f, 0.32f), 0.01f, Quaternion.Euler(-6f, 14f, 0f));
                k.Box(_paper, new Vector3(0.36f, 0.785f, 0.24f), new Vector3(0.3f, 0.01f, 0.4f), 0f, Quaternion.Euler(-6f, -9f, 0f));
            }
            Block(x, z, 1.75f, 0.8f, 1.15f, fallen ? 24f : 0f);
        }

        private static void SchoolChair(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop + 0.02f);
            k.Box(_woodLight, new Vector3(0f, 0.44f, 0f), new Vector3(0.46f, 0.05f, 0.44f), 0.02f);
            k.Box(_woodLight, new Vector3(0f, 0.8f, 0.2f), new Vector3(0.44f, 0.24f, 0.04f), 0.02f);
            foreach (float a in new[] { -0.19f, 0.19f })
            {
                k.Box(_woodDark, new Vector3(a, 0.22f, -0.18f), new Vector3(0.05f, 0.44f, 0.05f), 0.01f);
                k.Box(_woodDark, new Vector3(a, 0.45f, 0.2f), new Vector3(0.05f, 0.9f, 0.05f), 0.01f);
            }
        }

        /// <summary>Book shelf, 4 m wide, open to the camera.</summary>
        private static void SchoolBooks(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop + 0.02f);
            k.Box(_woodDark, new Vector3(0f, 1f, 0.26f), new Vector3(4f, 2f, 0.05f), 0.01f);
            foreach (float s in new[] { -2f, -0.67f, 0.67f, 2f }) k.Box(_woodDark, new Vector3(s, 1f, 0f), new Vector3(0.07f, 2f, 0.56f), 0.01f);
            for (int l = 0; l <= 4; l++) k.Box(_woodLight, new Vector3(0f, 0.08f + l * 0.48f, 0f), new Vector3(4f, 0.05f, 0.56f), 0.01f);
            for (int l = 0; l < 4; l++)
                for (float a = -1.88f; a < 1.86f;)
                {
                    float w = Rand(0.07f, 0.14f), h = Rand(0.28f, 0.4f);
                    bool post = Mathf.Abs(Mathf.Abs(a + w * 0.5f) - 0.67f) < 0.12f;
                    if (!post && Rand(0f, 1f) > 0.14f) k.Box(Pick(_red, _sea, _green, _amber, _cream, _rustPaint, _black), new Vector3(a + w * 0.5f, 0.11f + l * 0.48f + h * 0.5f, -0.06f), new Vector3(w - 0.012f, h, 0.32f), 0f, Quaternion.Euler(0f, 0f, Rand(0f, 1f) < 0.1f ? 9f : 0f));
                    a += w;
                }
            Block(x, z, 4.1f, 2f, 0.62f, yaw);
        }

        /// <summary>The drum that opened every school year.</summary>
        private static void SchoolDrum(float x, float z)
        {
            PropKit k = Put(x, z, 90f, PadTop);
            foreach (float s in new[] { -0.42f, 0.42f })
            {
                k.Box(_woodDark, new Vector3(s, 0.4f, -0.4f), new Vector3(0.09f, 0.9f, 0.09f), 0.01f, Quaternion.Euler(-14f, 0f, 0f));
                k.Box(_woodDark, new Vector3(s, 0.4f, 0.4f), new Vector3(0.09f, 0.9f, 0.09f), 0.01f, Quaternion.Euler(14f, 0f, 0f));
                k.Box(_woodDark, new Vector3(s, 0.74f, 0f), new Vector3(0.1f, 0.09f, 1f), 0.01f);
            }
            var c = new Vector3(0f, 1.36f, 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_red, c, c + Vector3.right * s * 0.62f, 0.68f, 0.56f, 26, 0f);
                k.Cyl(_fabricCream, c + Vector3.right * s * 0.61f, c + Vector3.right * s * 0.65f, 0.57f, -1f, 26, 0f);
                k.Ring(_brass, c + Vector3.right * s * 0.56f, Vector3.right, 0.585f, 0.035f, 26);
            }
            k.Ring(_amber, c, Vector3.right, 0.69f, 0.03f, 26);
            Block(x, z, 1.4f, 1.9f, 1.3f);
        }

        private static void SchoolFlags(Vector3 a, Vector3 b, int n)
        {
            Wire(a, b, 0.3f);
            Material[] cloth = { _fabricRust, _fabricCream, _fabricBlue, _fabricSage };
            for (int i = 0; i < n; i++)
            {
                float t = (i + 0.5f) / n;
                Vector3 p = Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * 0.3f;
                K(p).At(p, Quaternion.Euler(12f, Rand(-16f, 16f), 0f)).Prism(cloth[i % 4], new[] { new Vector2(-0.17f, 0f), new Vector2(0f, -0.42f), new Vector2(0.17f, 0f) }, 0f, 0.02f, 0f);
            }
        }

        /// <summary>Low wall with iron bars on it.</summary>
        private static void SchoolFence(float from, float to, float line, bool alongX)
        {
            float w = to - from;
            int n = Mathf.Max(1, Mathf.RoundToInt(w / 3.4f));
            for (int i = 0; i < n; i++)
            {
                float at = from + (i + 0.5f) * w / n, len = w / n;
                PropKit k = alongX ? Put(at, line) : Put(line, at, 90f);
                k.Box(_ochre, new Vector3(0f, 0.38f, 0f), new Vector3(len, 0.76f, 0.3f), 0.01f);
                k.Box(_wall, new Vector3(0f, 0.8f, 0f), new Vector3(len, 0.1f, 0.42f), 0.02f);
                k.Box(_ochre, new Vector3(-len * 0.5f, 0.95f, 0f), new Vector3(0.42f, 1.9f, 0.42f), 0.02f);
                k.Box(_wall, new Vector3(-len * 0.5f, 1.94f, 0f), new Vector3(0.54f, 0.1f, 0.54f), 0.02f);
                foreach (float y in new[] { 1.02f, 1.62f }) k.Box(_green, new Vector3(0f, y, 0f), new Vector3(len, 0.05f, 0.05f), 0f);
                for (float a = -len * 0.5f + 0.36f; a < len * 0.5f - 0.2f; a += 0.26f) k.Cyl(_green, new Vector3(a, 0.84f, 0f), new Vector3(a, 1.76f, 0f), 0.018f, 0.01f, 5, 0f);
            }
            float mid = (from + to) * 0.5f;
            Block(alongX ? mid : line, alongX ? line : mid, w, 1.75f, 0.34f, alongX ? 0f : 90f);
        }

        /// <summary>The tree every class was photographed under. Its crown turns thin above a cat.</summary>
        private static void SchoolTree(float x, float z)
        {
            PropKit k = Put(x, z, 20f, PadTop);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.46f, 0f), 1.9f, -1f, 28, 0.04f);
            k.Cyl(_soil, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.48f, 0f), 1.6f, -1f, 28, 0f);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f;
                k.Cyl(_woodDark, new Vector3(Mathf.Cos(a) * 1.2f, 0.46f, Mathf.Sin(a) * 1.2f), new Vector3(Mathf.Cos(a) * 0.2f, 1.2f, Mathf.Sin(a) * 0.2f), 0.09f, 0.22f, 8); // roots
            }
            k.Cyl(_woodDark, new Vector3(0f, 0.4f, 0f), new Vector3(0.2f, 3f, 0f), 0.5f, 0.32f, 14);
            Block(x, z, 3.4f, 0.5f, 3.4f, 45f);
            Block(x, z, 1.2f, 3f, 1.2f);
            var top = new PropKit().At(x, PadTop, z, 20f);
            foreach (var (a, b) in new[] { (1.7f, 0.5f), (-1.6f, 0.9f), (0.2f, -1.7f), (-0.3f, 1.9f) }) top.Cyl(_woodDark, new Vector3(0.2f, 2.9f, 0f), new Vector3(a, 4.3f, b), 0.2f, 0.09f, 9);
            for (int i = 0; i < 30; i++)
            {
                float a = i * 2.4f, r = 0.52f * Mathf.Sqrt(i), size = Rand(1.5f, 2.1f);
                top.Ball(i % 4 == 1 ? _leafWarm : _leaf, new Vector3(Mathf.Cos(a) * r, 5.4f - r * 0.4f + Rand(-0.2f, 0.25f), Mathf.Sin(a) * r), new Vector3(size, size * 0.72f, size), 9);
            }
            Cover("School_Tree", top, new Vector3(x, 4.7f, z), new Vector3(6.6f, 2.6f, 6.6f));
            foreach (var (a, b) in new[] { (-1.4f, -2.6f), (2.4f, -1f), (0.6f, 2.7f) }) Mark(_leaves, x + a, z + b, 2.8f, 2.4f, a * 60f, 0.006f);
        }

        private static void SchoolSlide(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            foreach (float s in new[] { -0.4f, 0.4f })
            {
                k.Cyl(_teal, new Vector3(s, 0f, 1.9f), new Vector3(s, 1.7f, 1.1f), 0.045f, -1f, 8);
                k.Cyl(_teal, new Vector3(s, 0f, 0.5f), new Vector3(s, 2.3f, 0.5f), 0.05f, -1f, 8);
                k.Cyl(_teal, new Vector3(s, 2.3f, 0.5f), new Vector3(s, 1.7f, 1.2f), 0.04f, -1f, 8);
                k.Box(_red, new Vector3(s, 0.98f, -0.86f), new Vector3(0.07f, 0.22f, 2.9f), 0.02f, Quaternion.Euler(-32f, 0f, 0f));
            }
            for (int i = 0; i < 5; i++) k.Cyl(_steel, new Vector3(-0.4f, 0.3f + i * 0.32f, 1.76f - i * 0.15f), new Vector3(0.4f, 0.3f + i * 0.32f, 1.76f - i * 0.15f), 0.03f, -1f, 7);
            k.Box(_woodDark, new Vector3(0f, 1.68f, 0.8f), new Vector3(0.86f, 0.07f, 0.8f), 0.02f);
            k.Box(_steel, new Vector3(0f, 0.92f, -0.86f), new Vector3(0.78f, 0.05f, 2.9f), 0.01f, Quaternion.Euler(-32f, 0f, 0f));
            k.Box(_steel, new Vector3(0f, 0.16f, -2.3f), new Vector3(0.78f, 0.05f, 0.5f), 0.01f);
            Block(x, z - 0.2f, 1f, 1.6f, 4.4f);
        }

        private static void SchoolSeesaw(float x, float z)
        {
            PropKit k = Put(x, z, 24f, PadTop);
            k.Prism(_teal, new[] { new Vector2(-0.4f, 0f), new Vector2(0f, 0.6f), new Vector2(0.4f, 0f) }, 0f, 0.4f, 0.02f);
            Quaternion q = Quaternion.Euler(0f, 0f, 13f);
            k.Box(_woodLight, new Vector3(0f, 0.62f, 0f), new Vector3(3.6f, 0.08f, 0.34f), 0.02f, q);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_red, new Vector3(0f, 0.62f, 0f) + q * new Vector3(s * 1.56f, 0.07f, 0f), new Vector3(0.44f, 0.06f, 0.38f), 0.02f, q);
                k.Cyl(_dark, new Vector3(0f, 0.62f, 0f) + q * new Vector3(s * 1.2f, 0f, 0f), new Vector3(0f, 0.62f, 0f) + q * new Vector3(s * 1.2f, 0.42f, 0f), 0.025f, -1f, 6);
            }
            Block(x, z, 3.5f, 0.8f, 0.5f, 24f);
        }

        /// <summary>Rail with five bicycles, one has fallen over.</summary>
        private static void SchoolBikes(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Tube(_steel, 0.035f, new Vector3(-3f, 0f, 0.5f), new Vector3(-3f, 0.7f, 0.5f), new Vector3(3f, 0.7f, 0.5f), new Vector3(3f, 0f, 0.5f));
            for (int i = 0; i < 5; i++)
            {
                if (i == 3) continue;
                SchoolBicycle(Put(x - 2.4f + i * 1.1f, z - 0.3f, Rand(-7f, 7f), PadTop), Pick(_red, _sea, _green, _amber));
            }
            SchoolBicycle(Put(x + 3f, z - 2f, 70f, PadTop + 0.1f).Shift(Vector3.zero, Quaternion.Euler(0f, 0f, 84f)), _red);
            Block(x, z - 0.2f, 6.2f, 1f, 1.9f);
        }

        private static void SchoolBicycle(PropKit k, Material paint)
        {
            foreach (float s in new[] { -0.52f, 0.52f })
            {
                k.Ring(_rubber, new Vector3(0f, 0.34f, s), Vector3.right, 0.31f, 0.03f, 20);
                for (int i = 0; i < 4; i++) k.Cyl(_steel, new Vector3(0f, 0.34f, s) + Quaternion.Euler(i * 45f, 0f, 0f) * Vector3.up * 0.3f, new Vector3(0f, 0.34f, s) - Quaternion.Euler(i * 45f, 0f, 0f) * Vector3.up * 0.3f, 0.006f, -1f, 4, 0f);
            }
            k.Tube(paint, 0.025f, new Vector3(0f, 0.34f, -0.52f), new Vector3(0f, 0.36f, -0.06f), new Vector3(0f, 0.8f, 0.36f), new Vector3(0f, 0.78f, -0.2f), new Vector3(0f, 0.34f, -0.52f));
            k.Cyl(paint, new Vector3(0f, 0.36f, -0.06f), new Vector3(0f, 0.86f, -0.24f), 0.022f, -1f, 6);
            k.Cyl(paint, new Vector3(0f, 0.34f, 0.52f), new Vector3(0f, 0.98f, 0.32f), 0.022f, -1f, 6);
            k.Cyl(_dark, new Vector3(-0.26f, 1f, 0.28f), new Vector3(0.26f, 1f, 0.28f), 0.02f, -1f, 6);
            k.Box(_woodDark, new Vector3(0f, 0.9f, -0.26f), new Vector3(0.16f, 0.06f, 0.26f), 0.02f);
            k.Box(_woodLight, new Vector3(0f, 0.84f, 0.6f), new Vector3(0.34f, 0.22f, 0.26f), 0.03f);
        }

        private static void SchoolHoop(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop); // plays towards its +Z
            k.Box(_wall, new Vector3(0f, 0.14f, 0f), new Vector3(0.9f, 0.28f, 0.9f), 0.03f);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 3f, 0f), 0.08f, -1f, 10);
            k.Cyl(_dark, new Vector3(0f, 2.6f, 0f), new Vector3(0f, 2.9f, 0.76f), 0.05f, -1f, 8);
            k.Box(_cream, new Vector3(0f, 3f, 0.8f), new Vector3(1.7f, 1.05f, 0.07f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_red, new Vector3(s * 0.8f, 3f, 0.84f), new Vector3(0.08f, 1.05f, 0.02f), 0f);
            foreach (float y in new[] { 2.52f, 3.48f }) k.Box(_red, new Vector3(0f, y, 0.84f), new Vector3(1.7f, 0.08f, 0.02f), 0f);
            k.Ring(_rustPaint, new Vector3(0f, 2.66f, 1.16f), Vector3.up, 0.28f, 0.025f, 18);
            for (int i = 0; i < 9; i++)
            {
                float a = i * Mathf.PI * 2f / 9f;
                k.Cyl(_fabricCream, new Vector3(Mathf.Cos(a) * 0.28f, 2.66f, 1.16f + Mathf.Sin(a) * 0.28f), new Vector3(Mathf.Cos(a + 0.5f) * 0.17f, 2.26f, 1.16f + Mathf.Sin(a + 0.5f) * 0.17f), 0.01f, -1f, 4, 0f);
            }
            Block(x, z, 0.8f, 3f, 0.8f, yaw);
        }
    }
}
#endif
