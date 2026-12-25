#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The town between the station and the supermarket: square and garden, Phố Ga with its shops, the parking lot.
    public static partial class BenSatBuilder
    {
        private const float South = BenSatLayout.StreetSouth, North = BenSatLayout.StreetNorth;

        // ------------------------------------------------------------------ streets

        private static void BuildStreets()
        {
            // Paint: middle lines, crossings, bays along the kerb
            for (float x = -60f; x < 128f; x += 6f)
            {
                if (Mathf.Abs(x) > 9f && Mathf.Abs(x - 61f) > 6f && Mathf.Abs(x - 117f) > 3f && x != -12f) Mark(_lane, x, South, 3f, 0.2f, 0f);
                if (Mathf.Abs(x) > 9f && Mathf.Abs(x - 61f) > 6f) Mark(_lane, x, North, 3f, 0.2f, 0f);
            }
            for (float z = -50f; z < -26f; z += 6f)
            {
                Mark(_lane, 0f, z, 3f, 0.2f, 90f);
                Mark(_lane, 61f, z, 3f, 0.2f, 90f);
                Mark(_lane, -60f, z, 3f, 0.2f, 90f);
            }
            foreach (var (x, z) in new[] { (0f, -56.6f), (0f, -21.4f) })
                for (int i = 0; i < 8; i++) Mark(_zebra, x - 5.6f + i * 1.6f, z, 2.6f, 0.8f, 90f);
            for (int i = 0; i < 7; i++) Mark(_zebra, -10.6f, South - 5f + i * 1.65f, 2.6f, 0.8f, 0f);
            Mark(_stencilSlow, -26.6f, -59.4f, 3.4f, 2f, 0f);
            Mark(_stencilSlow, 3.4f, -36.6f, 3f, 2f, 0f);

            // Cars nobody came back for
            Parked(-50.2f, -56.7f, 92f, _rose);
            Parked(-15.4f, -56.8f, 88f, _teal, true);
            ParkedVan(39.4f, -57f, 91f, _cream);
            Parked(-28f, -67.4f, -91f, _amber);
            Parked(13.6f, -67.4f, -88f, _olive);
            Parked(4.9f, -45.6f, 4f, _red, true);
            Parked(-5f, -31.4f, 182f, _sea);
            ParkedTruck(97f, -66.8f, 91f);
            Parked(114f, -61.4f, 24f, _rose, true); // stopped on the rails of the spur
            ParkedVan(64f, -46.8f, 178f, _olive);
            Parked(124.6f, -66.6f, 92f, _olive);
            Parked(58.2f, -33.4f, 3f, _cream);
            Parked(-62.2f, -44f, 1f, _green);
            ParkedVan(-57.5f, -30.6f, 184f, _rustPaint);
            Parked(-46.6f, -21.4f, 92f, _black);
            Parked(24f, -21.4f, 89f, _amber, true);
            ParkedTruck(94f, -12f, 86f);

            // Deliveries that stopped halfway, along Phố Ga
            Pallets(-20.6f, -56.6f, 9f);
            Barrels(24.2f, -67.2f);
            Prop(Handcart, 21.6f, -57.2f, 74f, new Vector3(1.4f, 0.9f, 2.4f));
            TyrePile(47.6f, -67f, 3);
            Barrier(-3.4f, -66.4f, 8f);
            Sack(30f, -62.6f, 78f);
            Pallets(68.4f, -57f, -6f);
            Barrels(-38.4f, -67.6f);

            // A barricade across Phố Ga, left open on one side
            foreach (var (x, z, yaw) in new[] { (55f, -57f, 86f), (55.4f, -61.6f, 95f), (-53f, -66f, 84f), (103f, -20f, 80f), (103.4f, -14.6f, 98f), (-36f, -20.6f, 12f) }) Barrier(x, z, yaw);
            foreach (var (x, z, yaw) in new[] { (57.6f, -64.6f, 20f), (-51f, -62f, 80f) }) Sack(x, z, yaw);

            // Poles and wires along both streets, lamps on some of them
            Line(-68.4f, new[] { -57.4f, -34f, -9.2f, 9.2f, 33.4f, 56f, 71.4f, 104.6f }, 1f); // on this side: no wire in front of the shop signs
            Line(-22.6f, new[] { -57.4f, -34.4f, -9.2f, 9.2f, 33.4f, 57f, 80f, 104.6f }, -1f);
            void Line(float z, float[] xs, float side)
            {
                for (int i = 0; i < xs.Length; i++)
                {
                    PowerPole(xs[i], z, side, 90f);
                    if (i > 0) PowerWires(new Vector3(xs[i - 1], 0f, z), 90f, new Vector3(xs[i], 0f, z), 90f);
                    if (i % 2 == (z < -40f ? 0 : 1) || (z > -40f && (i == 0 || i == 6))) ArmLantern(new Vector3(xs[i], 0f, z), new Vector3(xs[i], 4.3f, z + 2.6f));
                }
            }
            Wire(new Vector3(-9.2f, 6.6f, -68.4f), new Vector3(-4f, 3.6f, -92.2f), 1.2f);
            Wire(new Vector3(-34f, 6.6f, -68.4f), new Vector3(-30f, 3.6f, -42.6f), 0.5f);
            Wire(new Vector3(33.4f, 6.6f, -68.4f), new Vector3(30.6f, 3.6f, -41.6f), 0.5f);
            Wire(new Vector3(71.4f, 6.6f, -68.4f), new Vector3(70f, 3.6f, -52.8f), 0.3f);
            Lamp(-7.4f, -39f, -5.2f, -39f);
            Lamp(65.6f, -38f, 63.4f, -38f);

            // Trees and pots at the kerb
            foreach (var (x, z) in new[] { (-54.6f, -23.9f), (-10f, -53.4f), (10f, -53.6f), (54.4f, -23.9f), (10f, -23.9f), (-10.2f, -23.9f), (-41f, -70.4f), (-9f, -70.4f), (9f, -70.4f), (41.6f, -72f) }) TreeBox(x, z);
            foreach (float x in new[] { -35.6f, -12.2f, 32.2f }) Pot(x, -55.1f + (x > 0f ? 0.6f : 0f));
            Bin(-35.9f, -47.6f, 90f, _olive);
            Bin(32.3f, -51.4f, 92f, _rustPaint);
            Bin(-54.6f, -37.6f, 88f, _teal);
            WaySign(7.6f, -12.2f, _toStation);
            WaySign(4.6f, -69.8f, _toMart);
        }

        private static void Sack(float x, float z, float yaw)
        {
            foreach (float a in new[] { -0.68f, 0.68f })
            {
                Vector3 o = Quaternion.Euler(0f, yaw, 0f) * new Vector3(a, 0f, 0f);
                Sandbags(Put(x + o.x, z + o.z, yaw, 0.5f));
            }
            Block(x, z, 2.7f, 1f, 0.8f, yaw);
        }

        private static void WaySign(float x, float z, Material face)
        {
            PropKit k = Put(x, z);
            foreach (float s in new[] { -1.1f, 1.1f }) k.Cyl(_dark, new Vector3(s, 0f, 0.12f), new Vector3(s, 2.6f, 0.12f), 0.05f, -1f, 8);
            HangSign(face, x, 2.7f, z, 2.9f, 2.2f);
            Block(x, z + 0.12f, 2.4f, 2.4f, 0.2f);
        }

        // ------------------------------------------------------------------ square in front of the station, garden beside it

        private static void BuildSquare()
        {
            // The stationmaster's cat, in stone, in a ring of flowers
            PropKit k = Put(0f, -80f, 0f, PadTop);
            k.Cyl(_checker, new Vector3(0f, -0.03f, 0f), new Vector3(0f, 0.015f, 0f), 6.4f, -1f, 48, 0f);
            k.Ring(_wall, new Vector3(0f, 0.02f, 0f), Vector3.up, 6.4f, 0.1f, 48);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.32f, 0f), 2.3f, -1f, 32, 0.04f);
            k.Cyl(_wall, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 0.6f, 0f), 1.8f, -1f, 32, 0.04f);
            k.Box(_brick, new Vector3(0f, 1.1f, 0f), new Vector3(1.7f, 1.1f, 1.7f), 0.04f);
            k.Box(_wall, new Vector3(0f, 1.68f, 0f), new Vector3(2f, 0.14f, 2f), 0.04f);
            k.Box(_brass, new Vector3(0f, 1.12f, -0.87f), new Vector3(1.1f, 0.5f, 0.04f), 0.02f);
            StoneCat(k, new Vector3(0f, 1.75f, 0f));
            k.Cyl(_black, new Vector3(0f, 3.5f, -0.08f), new Vector3(0f, 3.62f, -0.08f), 0.52f, -1f, 20); // his cap
            k.Cyl(_red, new Vector3(0f, 3.6f, -0.08f), new Vector3(0f, 3.84f, -0.08f), 0.4f, 0.44f, 20);
            k.Ball(_brass, new Vector3(0f, 3.72f, -0.5f), Vector3.one * 0.14f, 8);
            Block(0f, -80f, 4f, 3.4f, 4f);
            PointLight("Statue", new Vector3(0f, 2.6f, -83f), Palette.LanternAmber, 7f, 8f);
            foreach (float a in new[] { 45f, 135f, 225f, 315f })
            {
                Vector3 o = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                FlowerBed(o.x * 4.2f, -80f + o.z * 4.2f);
                Bench(o.x * 7.4f, -80f + o.z * 7.4f, a + 180f);
            }

            // Bus stop, last bus
            BusStop(Put(37.6f, -79.4f, 0f, PadTop));
            Solid(new Vector3(36.5f, 1.35f, -79.4f), new Vector3(0.24f, 2.7f, 5.2f), "Street_Solid");
            Solid(new Vector3(37.08f, 0.33f, -79.4f), new Vector3(0.6f, 0.66f, 3.6f), "Street_Solid");
            Prop(Coach, 47f, -81f, 2f, new Vector3(2.6f, 3f, 10f));
            Luggage(39.6f, -76.4f, 72f);
            Prop(Handcart, 14.8f, -89.6f, 70f, new Vector3(1.4f, 0.9f, 2.4f));
            Prop(p => Stall(p, 3), 19f, -71.4f, 0f, new Vector3(5.6f, 1.16f, 2.2f)); // bread for the travellers
            Prop(p => Stall(p, 1), -17.6f, -88.4f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            Parked(28.4f, -84.6f, 68f, _amber);
            // What the crowd left behind
            CrateAt(Put(-12.4f, -83.6f, 24f, PadTop), Vector3.zero, 0.8f);
            Block(-12.4f, -83.6f, 0.8f, 0.8f, 0.8f, 24f);
            Prop(Handcart, -20.6f, -76.4f, -36f, new Vector3(1.4f, 0.9f, 2.4f));
            Luggage(-13.6f, -76.6f, -40f);
            Luggage(11.4f, -78.4f, 160f);
            Prop(p => Stall(p, 4), -38.4f, -75.4f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            TreeBox(-33.4f, -80.6f);
            Barrels(24.6f, -75.2f);
            Pallets(-27.4f, -80.6f, 18f);
            Barrier(-24.6f, -71.4f, 14f);
            Barrier(27.6f, -70.8f, -8f);
            foreach (var (x, z) in new[] { (-20.4f, -83f), (20.6f, -80.4f) }) TreeBox(x, z);
            foreach (float x in new[] { -6.6f, 6.6f }) Pot(x, -90.4f);
            foreach (var (x, z, r) in new[] { (-15f, -80.4f, 1.5f), (16.4f, -76.6f, 1.2f), (-25.4f, -86.6f, 1.3f), (24f, -88.6f, 1.4f), (33.4f, -75.4f, 1.1f) })
                Put(x, z, x * 31f, PadTop).Picture(_leaves, new Vector3(0f, 0.014f, 0f), r * 2f, r * 1.5f, Quaternion.Euler(90f, 0f, 0f));

            Lamp(-13f, -72.4f, -11f, -73.6f);
            Lamp(13f, -87.6f, 11f, -86.4f);
            Lamp(43.2f, -73f, 41.2f, -74.6f);
            Lamp(-32.6f, -90f, -31.4f, -88f);
            BulbString(new Vector3(-13f, 4.8f, -72.4f), new Vector3(13f, 4.8f, -87.6f), 22);

            // West: motorbikes under a tin roof, then the garden
            for (int i = 0; i < 7; i++) Mark(_zebra, -42.4f + i * 1.7f, -87f, 2.4f, 0.12f, 90f);
            for (int i = 0; i < 5; i++) Bike(-41.6f + i * 1.7f + (i > 2 ? 1.7f : 0f), -87f + i % 2 * 0.2f, 4f - i * 3f, Pick(_red, _green, _sea, _black, _amber));
            foreach (var (x, z, s) in new[] { (-60.4f, -73.4f, 1.1f), (-51f, -73f, 0.95f), (-61f, -86f, 1f), (-60f, -98f, 1.15f), (-50f, -101f, 1f), (-60.6f, -109.6f, 1.05f), (-49.4f, -91.4f, 1.05f) }) Tree(x, z, s);
            foreach (var (x, z) in new[] { (-55.4f, -78f), (-54.6f, -91.6f), (-55f, -105.6f) }) FlowerBed(x, z);
            for (int i = 0; i < 80; i++) GrassTuft(Rand(-63f, -47f), Rand(-113f, -70f));
            Tiles(_paving, -56.6f, -53.4f, -113.8f, -69.2f, PadTop + 0.012f, 0.05f);
            Bench(-58f, -82f, 90f);
            Bench(-51.6f, -96f, -90f);
            Lamp(-57.8f, -90f, -55.6f, -90f);
            Lamp(-52.4f, -108f, -54.6f, -108f);
            // Ball of wool as tall as a cat
            k = Put(-49.4f, -84.4f);
            k.Ball(_fabricRust, new Vector3(0f, 0.85f, 0f), Vector3.one * 1.7f, 20);
            for (int i = 0; i < 6; i++) k.Ring(_fabricRust, new Vector3(0f, 0.85f, 0f), Quaternion.Euler(i * 29f, i * 57f, 0f) * Vector3.up, 0.84f, 0.04f, 26);
            k.Tube(_fabricRust, 0.04f, new Vector3(-0.6f, 0.12f, -0.5f), new Vector3(-1.6f, 0.1f, -0.9f), new Vector3(-2.2f, 0.1f, -0.3f));
            Block(-49.4f, -84.4f, 1.5f, 1.6f, 1.5f);
        }

        // ------------------------------------------------------------------ shops of Phố Ga

        private static void BuildShops()
        {
            _lowHouse = 0;
            BuildPharmacy();
            BuildGrocery();
            BuildHardware();
            BuildEatery();
            // Low houses behind the shops, with a yard's width of alley between
            LowRow(-55.6f, -37.4f, -30f, 9f);
            LowRow(-31.6f, -9f, -30f, 9f);
            LowRow(9f, 30.8f, -30f, 9f);
            LowRow(36.4f, 55.6f, -30f, 9f);
            Pallets(-46.6f, -36.4f, 3f);
            Barrels(-26.6f, -35.9f);
            TyrePile(27f, -36f, 4);
            Prop(Handcart, 41.4f, -36.6f, 95f, new Vector3(1.4f, 0.9f, 2.4f));
            BulbString(new Vector3(-37f, 3.5f, -43f), new Vector3(-31f, 3.5f, -43f), 6);
            BulbString(new Vector3(-37f, 3.5f, -50f), new Vector3(-31f, 3.5f, -50f), 6);
            HangingLantern(new Vector3(-34f, 3.2f, -36.4f));
            HangingLantern(new Vector3(33.6f, 3.2f, -36.4f));
            foreach (float x in new[] { -34f, 33.6f }) Wire(new Vector3(x - 3.2f, 3.9f, -34.4f), new Vector3(x + 3.2f, 3.9f, -34.4f), 0.1f);
        }

        private static int _lowHouse;

        /// <summary>One-storey houses wall to wall. Low, because the street behind them must stay in view.</summary>
        private static void LowRow(float from, float to, float z, float depth)
        {
            int n = Mathf.CeilToInt((to - from) / 6.45f); // two windows each, room for one thing between them
            float w = (to - from) / n;
            for (int i = 0; i < n; i++)
            {
                float x = from + i * w;
                float h = Rand(3.15f, 3.7f);
                House(x + w * 0.5f, z, w - 0.1f, depth, h, false, false);
                PropKit k = Put(x + w * 0.5f, z - depth * 0.5f); // back doors and what stands beside them
                int kind = _lowHouse++ % 3;
                if (kind == 0) k.Box(_woodDark, new Vector3(0f, 1.1f, -0.03f), new Vector3(1.1f, 2.2f, 0.1f), 0.03f);
                else if (kind == 1) AirConditioner(k, new Vector3(0f, 1.9f, -0.3f));
                else k.Picture(_posters[_lowHouse % 2], new Vector3(0f, 1.6f, -0.05f), 0.8f, 1.12f, Quaternion.Euler(0f, 0f, 3f));
                Block(x + w * 0.5f, z, w, h, depth);
            }
        }

        private static void BuildPharmacy()
        {
            Rect r = BenSatLayout.Pharmacy;
            Hall(r, _mint, _tile, new[] { (-44.5f, 3f) }, new[] { (-44.5f, 2.2f) });
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            Window(Put(-49f, face), new Vector3(0f, 1.75f, 0f), 3.2f, 1.5f, _winWarm);
            Window(Put(-40f, face), new Vector3(0f, 1.75f, 0f), 2.4f, 1.5f, _winCat);
            Awning(-49f, face, 3.8f, _green);
            Awning(-40f, face, 3f, _green);
            Neon("Pharmacy", new Vector3(-48.4f, 4.3f, r.yMin + 0.5f), 5.2f, 1.3f, 1.5f, 3.4f, Palette.RarityUncommon, 7f, 11f);
            // The green cross
            PropKit k = Put(-38.2f, r.yMin + 0.3f);
            Quaternion tilt = Quaternion.Euler(24f, 0f, 0f);
            k.Cyl(_dark, new Vector3(0f, 3.4f, 0.1f), new Vector3(0f, 4.2f, 0.1f), 0.05f, -1f, 8);
            k.Box(_green, new Vector3(0f, 4.2f, 0f), new Vector3(1.2f, 0.42f, 0.16f), 0.03f, tilt);
            k.Box(_green, new Vector3(0f, 4.2f, 0f), new Vector3(0.42f, 1.2f, 0.16f), 0.03f, tilt);

            Shelf(-47.9f, -46.9f, 0f);
            Checkout(-41f, -50.4f, 0f);
            MedShelf(-50.95f, -50.6f, -90f);
            MedShelf(-38.05f, -46.8f, 90f);
            Window(Put(-49f, back), new Vector3(0f, 2.1f, 0f), 1.4f, 1.4f, _winWarm);
            Put(-41f, back).Picture(_posters[2], new Vector3(0f, 2f, -0.03f), 0.9f, 1.26f);
            for (int i = 0; i < 6; i++) Paper(Rand(-50f, -39f), Rand(-52f, -45f), 0.03f);
            Cardboard(K(new Vector3(-46.8f, 0f, -52f)), new Vector3(-47.4f, PadTop, -52.4f), 0.7f, 20f);
            CableLantern(new Vector3(r.xMin + 0.3f, 3.4f, -48f), new Vector3(r.xMax - 0.3f, 3.4f, -48f), new Vector3(-44.5f, 3.6f, -48f));
        }

        /// <summary>White cabinet along a wall behind it, full of bottles. 3 m wide.</summary>
        private static void MedShelf(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            k.Box(_cream, new Vector3(0f, 1f, 0.24f), new Vector3(3f, 2f, 0.06f), 0.02f);
            foreach (float s in new[] { -1.5f, -0.5f, 0.5f, 1.5f }) k.Box(_cream, new Vector3(s, 1f, 0f), new Vector3(0.05f, 2f, 0.5f), 0.01f);
            for (int l = 0; l < 4; l++)
            {
                k.Box(_cream, new Vector3(0f, 0.1f + l * 0.6f, 0f), new Vector3(3f, 0.05f, 0.5f), 0.01f);
                if (l == 3) break;
                for (int i = 0; i < 12; i++)
                {
                    if (Rand(0f, 1f) < 0.3f) continue;
                    var p = new Vector3(-1.36f + i * 0.246f, 0.13f + l * 0.6f, -0.06f);
                    Material m = Pick(_cream, _green, _sea, _rustPaint, _red, _paper);
                    if (i % 2 == 0) k.Cyl(m, p, p + Vector3.up * 0.26f, 0.08f, 0.05f, 9);
                    else k.Box(m, p + Vector3.up * 0.12f, new Vector3(0.18f, 0.24f, 0.2f), 0.01f);
                }
            }
            Block(x, z, 3.05f, 2f, 0.55f, yaw);
        }

        /// <summary>Striped cloth over a shop window, on a wall that faces the camera.</summary>
        private static void Awning(float x, float z, float w, Material cloth)
        {
            PropKit k = Put(x, z);
            int n = Mathf.RoundToInt(w / 0.5f);
            Quaternion q = Quaternion.Euler(-24f, 0f, 0f);
            for (int i = 0; i < n; i++) k.Box(i % 2 == 0 ? cloth : _fabricCream, new Vector3(-w * 0.5f + (i + 0.5f) * w / n, 2.78f, -0.42f), new Vector3(w / n, 0.04f, 0.95f), 0.01f, q);
            foreach (float s in new[] { -1f, 1f }) k.Cyl(_dark, new Vector3(s * (w * 0.5f - 0.05f), 2.3f, 0f), new Vector3(s * (w * 0.5f - 0.05f), 2.6f, -0.8f), 0.02f, -1f, 6);
        }

        private static void BuildGrocery()
        {
            Rect r = BenSatLayout.Grocery;
            _piers = 20f;
            Hall(r, _rose, _checker, new[] { (-25f, 3.2f) }, new[] { (-22.2f, 2.2f) });
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            FrontWall(-18.2f, face, 9.6f, 1);
            Window(Put(-28.9f, face), new Vector3(0f, 1.75f, 0f), 2.2f, 1.4f, _winWarm);
            Awning(-28.9f, face, 3f, _fabricRust);
            Neon("Grocery", new Vector3(-17.6f, 4.3f, r.yMin + 0.5f), 3.9f, 1.3f, 1.5f, 3.4f, Palette.PropAwningWarm, 7f, 11f, true);
            Shelf(-26.9f, -46.6f, 0f);
            Shelf(-17.4f, -46.6f, 0f);
            Checkout(-18.6f, -51f, 0f);
            Window(Put(-26f, back), new Vector3(0f, 2.1f, 0f), 1.4f, 1.4f, _winCat);
            Window(Put(-18.4f, back), new Vector3(0f, 2.1f, 0f), 1.4f, 1.4f, _winWarm);
            foreach (var (x, z) in new[] { (-15f, -52.4f), (-14.4f, -51.2f) }) CrateAt(Put(x, z, x * 30f, PadTop), Vector3.zero, 0.78f);
            Block(-14.7f, -51.8f, 1.6f, 0.8f, 1.9f);
            CableLantern(new Vector3(r.xMin + 0.3f, 3.4f, -48.8f), new Vector3(r.xMax - 0.3f, 3.4f, -48.8f), new Vector3(-22f, 3.6f, -48.8f));
        }

        private static void BuildHardware()
        {
            Rect r = BenSatLayout.Hardware;
            _piers = 20f;
            Hall(r, _brick, _yard, new[] { (17f, 4f) }, null, null, new[] { (-47f, 2.6f) });
            _piers = 4.6f;
            float face = r.yMin - 0.02f, back = r.yMax - 0.52f;
            FrontWall(25f, face, 10.4f, 0);
            Neon("Hardware", new Vector3(24.6f, 4.3f, r.yMin + 0.5f), 5.2f, 1.3f, 1.5f, 3.4f, Palette.LanternAmber, 7f, 11f);
            Prop(k => GarageBench(k, 0), 21.6f, -42.5f, 0f, new Vector3(7f, 1.2f, 1.6f), 0.6f);
            PropKit w = Put(21.6f, back);
            w.Box(_woodLight, new Vector3(0f, 2.25f, -0.03f), new Vector3(6f, 1.3f, 0.05f), 0.01f); // tools on the wall
            for (int i = 0; i < 13; i++) w.Box(i % 3 == 0 ? _red : _steel, new Vector3(-2.7f + i * 0.45f, 2.25f + i % 3 * 0.06f, -0.08f), new Vector3(0.07f + i % 4 * 0.03f, 0.7f - i % 3 * 0.14f, 0.05f), 0.015f, Quaternion.Euler(0f, 0f, i * 5f - 26f));
            Rack(13.3f, -48.4f, 90f);
            foreach (float s in new[] { -1f, 1f })
            {
                LiftPost(Put(24.8f + s * 1.9f, -48.4f, 0f, 1.5f), -s);
                Block(24.8f + s * 1.9f, -48.4f, 0.5f, 3f, 0.5f);
            }
            Car(Put(24.8f, -48.4f, 180f), _sea, true, 0.7f);
            Block(24.8f, -48.4f, 2.4f, 2.2f, 4.8f);
            TyrePile(29.8f, -52.6f, 4);
            TyrePile(28.6f, -52.8f, 2);
            Barrels(15f, -52.6f, false);
            for (int i = 0; i < 6; i++) Mark(_stain, Rand(15f, 29f), Rand(-52f, -44f), Rand(1.4f, 2.6f), Rand(1.2f, 2.2f), Rand(0f, 360f), 0.03f);
            CableLantern(new Vector3(r.xMin + 0.3f, 3.4f, -46f), new Vector3(r.xMax - 0.3f, 3.4f, -46f), new Vector3(20f, 3.6f, -46f));
        }

        /// <summary>Tables under strings of bulbs, two stalls that cooked for them.</summary>
        private static void BuildEatery()
        {
            Tiles(_checker, 35.4f, 55f, -54f, -42.4f, PadTop + 0.012f, 0.05f);
            Prop(k => Stall(k, 0), 39.4f, -45f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            Prop(k => Stall(k, 2), 47.8f, -45f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            foreach (var (x, z) in new[] { (38.6f, -50.4f), (44.4f, -51f), (50.4f, -50.2f) }) Table(x, z);
            Neon("Diner", new Vector3(43.6f, 5f, -43f), 5.6f, 1.4f, 1.6f, 0f, Palette.PropAwningWarm, 8f, 12f);
            foreach (float s in new[] { -1f, 1f }) Block(43.6f + s * 2.016f, -42.88f, 0.24f, 3.4f, 0.24f);
            foreach (float x in new[] { 35.6f, 54.8f })
                foreach (float z in new[] { -53.6f, -42.8f })
                {
                    PropKit k = Put(x, z);
                    k.Cyl(_dark, Vector3.zero, new Vector3(0f, 3.6f, 0f), 0.06f, -1f, 8);
                    PaperLantern(k, new Vector3(0f, 3.1f, -0.3f), 0.26f);
                    Block(x, z, 0.24f, 3f, 0.24f);
                }
            BulbString(new Vector3(35.6f, 3.6f, -53.6f), new Vector3(54.8f, 3.6f, -53.6f), 16);
            BulbString(new Vector3(35.6f, 3.6f, -42.8f), new Vector3(54.8f, 3.6f, -53.6f), 18);
            BulbString(new Vector3(35.6f, 3.6f, -53.6f), new Vector3(54.8f, 3.6f, -42.8f), 18);
            PointLight("Eatery", new Vector3(45f, 3f, -49f), Palette.PropAwningWarm, 9f, 13f);
        }

        private static void Table(float x, float z)
        {
            TableTop(Put(x, z, 0f, 0.9f));
            TableLeg(Put(x, z, 0f, 0.48f));
            foreach (float s in new[] { -1.4f, 1.4f })
            {
                TableBench(Put(x, z + s, 0f, 0.45f));
                Block(x, z + s, 2.8f, 0.7f, 0.6f);
            }
            Block(x, z, 3.2f, 0.98f, 1.8f);
        }

        // ------------------------------------------------------------------ supermarket and its parking lot

        private static void BuildMart()
        {
            const float face = 8f, high = 5.2f, half = 37.4f;
            Solid(new Vector3(0f, high * 0.5f, face + 0.6f), new Vector3(half * 2f, high, 1.2f), "Perimeter");
            const int bays = 10;
            float bay = half * 2f / bays;
            for (int i = 0; i < bays; i++)
            {
                float x = -half + (i + 0.5f) * bay;
                PropKit k = Put(x, face);
                k.Box(_cream, new Vector3(0f, high * 0.5f, 0.6f), new Vector3(bay, high, 1.1f), 0.01f);
                k.Box(_wall, new Vector3(0f, 0.3f, 0.02f), new Vector3(bay, 0.6f, 0.12f), 0.02f);
                k.Box(_red, new Vector3(0f, high - 0.7f, -0.12f), new Vector3(bay, 1.2f, 0.34f), 0.03f); // painted board over the whole front
                k.Box(_amber, new Vector3(0f, high - 1.24f, -0.3f), new Vector3(bay, 0.12f, 0.04f), 0f);
                k.Box(_wall, new Vector3(0f, high + 0.05f, 0.4f), new Vector3(bay + 0.04f, 0.16f, 1.6f), 0.03f);
                foreach (float s in new[] { -1f, 1f }) k.Box(_ochre, new Vector3(s * (bay * 0.5f - 0.14f), 2f, -0.06f), new Vector3(0.44f, 4f, 0.4f), 0.03f);
                if (i % 3 == 1 || i == 5) // roller shutter, down and chained
                {
                    float w = bay - 1.6f;
                    for (int l = 0; l < 14; l++) k.Box(l % 6 == 4 ? _rustPaint : _steel, new Vector3(0f, 0.16f + l * 0.24f, -0.04f), new Vector3(w, 0.22f, 0.07f), 0.03f);
                    k.Box(_dark, new Vector3(0f, 3.6f, -0.12f), new Vector3(w + 0.4f, 0.36f, 0.3f), 0.05f);
                    foreach (float s in new[] { -1f, 1f }) k.Box(_dark, new Vector3(s * (w * 0.5f + 0.08f), 1.8f, -0.06f), new Vector3(0.16f, 3.5f, 0.16f), 0.02f);
                    k.Box(_hazard, new Vector3(0f, 1.5f, -0.1f), new Vector3(w * 0.8f, 0.34f, 0.04f), 0f);
                    k.Box(_brass, new Vector3(0f, 0.36f, -0.14f), new Vector3(0.3f, 0.34f, 0.12f), 0.03f);
                    k.Picture(_stencilPaw, new Vector3(0f, 2.6f, -0.085f), 1.1f, 1.1f);
                }
                else // shop window, boarded up here and there
                {
                    float w = bay - 1.8f;
                    k.Box(_dark, new Vector3(0f, 2.1f, 0f), new Vector3(w + 0.2f, 2.9f, 0.12f), 0.03f);
                    k.Picture(i % 2 == 0 ? _winDark : _winCat, new Vector3(0f, 2.1f, -0.066f), w, 2.7f);
                    k.Box(_dark, new Vector3(0f, 2.1f, -0.08f), new Vector3(0.1f, 2.7f, 0.06f), 0.01f);
                    k.Picture(_posters[i % 3], new Vector3(-w * 0.27f, 2.2f, -0.09f), 1.1f, 1.54f, Quaternion.Euler(0f, 0f, i * 3f - 9f));
                    if (i % 4 == 2)
                        for (int b = 0; b < 3; b++) k.Box(_woodLight, new Vector3(w * 0.2f, 1.2f + b * 0.8f, -0.12f), new Vector3(w * 0.7f, 0.34f, 0.06f), 0.02f, Quaternion.Euler(0f, 0f, b * 7f - 8f));
                }
            }
            Neon("MeoVang", new Vector3(0f, high + 0.45f, face - 0.7f), 14f, 2.625f, 1.6f, high - 0.8f, Palette.LanternAmber, 14f, 18f);
            foreach (float x in new[] { -26f, 26f })
            {
                PropKit k = Put(x, face);
                foreach (float s in new[] { -2f, 0f, 2f }) PaperLantern(k, new Vector3(s, 3.2f, -0.9f), 0.34f);
                k.Cyl(_dark, new Vector3(-2.6f, 3.8f, -0.9f), new Vector3(2.6f, 3.8f, -0.9f), 0.03f, -1f, 6);
                foreach (float s in new[] { -2.4f, 2.4f }) k.Cyl(_dark, new Vector3(s, 3.8f, 0f), new Vector3(s, 3.8f, -0.9f), 0.03f, -1f, 6);
            }

            // Its roof, for the camera: gravel, sky lights, air plant, tanks
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 2; j++)
                {
                    float x = -half + (i + 0.5f) * half * 0.5f, z = face + 1.2f + (j + 0.5f) * 17f;
                    PropKit k = Put(x, z, 0f, high);
                    k.Box(_yard, new Vector3(0f, -0.3f, 0f), new Vector3(half * 0.5f, 0.6f, 17f), 0f);
                    foreach (float s in new[] { -5f, 0f, 5f })
                    {
                        if ((i + j) % 2 == 0)
                        {
                            k.Box(_dark, new Vector3(s, 0.2f, 1f), new Vector3(3f, 0.4f, 4.6f), 0.04f);
                            for (int g = 0; g < 3; g++) k.Box(_carGlass, new Vector3(s, 0.44f, -0.5f + g * 1.5f), new Vector3(2.7f, 0.08f, 1.36f), 0.01f, Quaternion.Euler(-6f, 0f, 0f));
                        }
                        else
                        {
                            k.Box(_cream, new Vector3(s, 0.7f, 0.6f), new Vector3(3.2f, 1.3f, 2.4f), 0.06f);
                            k.Cyl(_dark, new Vector3(s, 1.34f, 0.6f), new Vector3(s, 1.44f, 0.6f), 0.9f, -1f, 24);
                            for (int b = 0; b < 4; b++) k.Box(_steel, new Vector3(s, 1.46f, 0.6f), new Vector3(1.7f, 0.02f, 0.08f), 0f, Quaternion.Euler(0f, b * 45f, 0f));
                        }
                    }
                    k.Tube(_steel, 0.22f, new Vector3(-8f, 0.4f, -4.6f), new Vector3(8f, 0.4f, -4.6f));
                }

            LuckyCat(0f, 5f);

            // Bays, cars and what blew over the lot
            for (float x = -33f; x <= 33.1f; x += 3.3f)
            {
                if (Mathf.Abs(x) < 9f) continue; // the way in from the avenue stays free
                Mark(_zebra, x, -5.6f, 5f, 0.13f, 90f);
            }
            foreach (float s in new[] { -1f, 1f }) Mark(_zebra, s * 21.5f, -3.1f, 23f, 0.13f, 0f);
            Mark(_stencilP, -12.4f, -9.6f, 1.6f, 2f, 0f);
            Mark(_stencilP, 12.4f, -9.6f, 1.6f, 2f, 0f);
            Parked(-31.4f, -5.4f, 3f, _red);
            Parked(-24.7f, -5.6f, 178f, _cream, true);
            Parked(-14.9f, -5.3f, -4f, _sea);
            Parked(18.2f, -5.6f, 2f, _olive);
            ParkedVan(24.7f, -5.4f, 181f, _teal);
            Parked(-11.4f, -13f, 64f, _black, true);
            ParkedTruck(43.6f, 3.4f, 92f);
            Parked(-44.6f, 3.6f, 90f, _amber);
            Parked(71.6f, -20.6f, 88f, _sea);
            // The corner in the west: somebody still sells here
            Prop(p => Stall(p, 3), -57.4f, 2.6f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            Table(-60.2f, -2.4f);
            foreach (var (x, z, yaw) in new[] { (-20.4f, 0.4f, 20f), (-19f, 1f, 74f), (9f, 0.2f, -40f), (15f, 3.4f, 12f), (-8.4f, -8.4f, 130f), (29.6f, -1.6f, 200f) }) CartOf(x, z, yaw);
            CartBay(-37.6f, -4.4f);
            CartBay(35.4f, -5.4f);
            Drinks(-9.8f, 6.9f, _red);
            Drinks(-11.7f, 6.9f, _sea);
            Bench(11f, 6.4f, 180f);
            foreach (float x in new[] { -36f, -18f, 16.4f, 35.8f }) TreeBox(x, 4f);
            foreach (var (x, z, to) in new[] { (-28f, -0.6f, 1f), (-7.6f, -2.6f, -1f), (12.6f, -1.4f, 1f), (33f, -12.4f, -1f) }) LotLamp(x, z);
            Lamp(70f, 6.4f, 68.4f, 4.6f);
            Lamp(-53f, 6.4f, -51.4f, 4.6f);
            Lamp(98.6f, 6.4f, 97.4f, 4.6f);
            for (int i = 0; i < 16; i++) Paper(Rand(-36f, 36f), Rand(-14f, 6f));

            // East of the lot: what is left of a morning market, then a truck park
            foreach (var (x, kind) in new[] { (52.4f, 4), (62f, 1), (71.6f, 0) }) Prop(p => Stall(p, kind), x, -5.4f + kind * 0.3f, 0f, new Vector3(5.6f, 1.16f, 2.2f));
            BulbString(new Vector3(49.6f, 3.2f, -5f), new Vector3(59.2f, 3.2f, -5.8f), 9);
            BulbString(new Vector3(59.2f, 3.2f, -5.8f), new Vector3(74.4f, 3.2f, -6.2f), 13);
            foreach (var (x, z) in new[] { (57.2f, -2.4f), (66.8f, -8.2f), (75.6f, -3f) }) CrateAt(Put(x, z, x * 20f), Vector3.zero, 0.8f);
            foreach (var (x, z) in new[] { (57.2f, -2.4f), (66.8f, -8.2f), (75.6f, -3f) }) Block(x, z, 0.8f, 0.8f, 0.8f, x * 20f);
            for (int i = 0; i < 5; i++) Mark(_zebra, 86f + i * 4.6f, 0.4f, 9f, 0.15f, 90f);
            ParkedTruck(92.9f, 1.2f, 181f);
            ParkedVan(102f, 2.6f, 3f, _cream);
            Prop(Forklift, 88.2f, -5.6f, 150f, new Vector3(1.5f, 2f, 3.2f));
            Pallets(101.4f, -6.2f, 8f);
            Bin(56f, 6.4f, 4f, _green);
            Bin(59.4f, 6.2f, -8f, _olive);
            Pallets(80.4f, 5.4f, 6f);
            Barrels(84f, 5.6f);
            TyrePile(66f, 5.6f, 3);
            Parked(83.4f, -7.4f, 40f, _rose, true);
            Prop(Handcart, 58f, -9.4f, 30f, new Vector3(1.4f, 0.9f, 2.4f));
            TreeBox(-55f, -4f);
            TreeBox(-47f, -8.6f);
            Bench(-58.6f, -11f, 90f);
        }

        /// <summary>Lamp in a concrete foot, high enough for cars.</summary>
        private static void LotLamp(float x, float z)
        {
            PropKit k = Put(x, z);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.8f, 0f), 0.34f, 0.3f, 16);
            k.Cyl(_hazard, new Vector3(0f, 0.36f, 0f), new Vector3(0f, 0.62f, 0f), 0.335f, 0.32f, 16);
            LampPost(new Vector3(x, 0f, z), new Vector3(x + 1.7f, 4.3f, z));
        }

        /// <summary>The golden cat of the supermarket on its box, one paw up.</summary>
        private static void LuckyCat(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop);
            k.Box(_red, new Vector3(0f, 0.5f, 0f), new Vector3(2.7f, 1f, 2.3f), 0.05f);
            k.Box(_brass, new Vector3(0f, 1.03f, 0f), new Vector3(2.9f, 0.12f, 2.5f), 0.03f);
            k.Picture(_stencilPaw, new Vector3(0f, 0.5f, -1.16f), 0.8f, 0.8f);
            var o = new Vector3(0f, 1.08f, 0f);
            Material gold = _brass;
            k.Ball(gold, o + new Vector3(0f, 0.85f, 0.1f), new Vector3(1.9f, 1.95f, 1.7f), 22);
            k.Ball(_cream, o + new Vector3(0f, 0.8f, -0.22f), new Vector3(1.3f, 1.5f, 1.2f), 20);
            k.Ball(gold, o + new Vector3(0f, 2.2f, -0.05f), new Vector3(1.62f, 1.36f, 1.4f), 22);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(gold, o + new Vector3(s * 0.5f, 2.64f, -0.05f), o + new Vector3(s * 0.62f, 3.2f, -0.05f), 0.32f, 0.03f, 14);
                k.Cyl(_red, o + new Vector3(s * 0.5f, 2.66f, -0.2f), o + new Vector3(s * 0.59f, 3.04f, -0.18f), 0.18f, 0.02f, 10);
                k.Ball(_black, o + new Vector3(s * 0.32f, 2.32f, -0.68f), new Vector3(0.2f, 0.26f, 0.12f), 10);
                k.Ball(gold, o + new Vector3(s * 0.5f, 0.16f, -0.72f), new Vector3(0.62f, 0.42f, 0.8f), 12);
                for (int w = -1; w <= 1; w++) k.Cyl(_black, o + new Vector3(s * 0.34f, 2.04f, -0.7f), o + new Vector3(s * 0.86f, 2.04f + w * 0.12f, -0.6f), 0.012f, -1f, 4);
            }
            k.Ball(_red, o + new Vector3(0f, 2.1f, -0.75f), new Vector3(0.16f, 0.12f, 0.1f), 8);
            k.Ring(_red, o + new Vector3(0f, 1.62f, -0.05f), Vector3.up, 0.7f, 0.1f, 24);
            k.Ball(_bulb, o + new Vector3(0f, 1.46f, -0.76f), Vector3.one * 0.3f, 12);
            k.Cyl(gold, o + new Vector3(0.78f, 1.2f, -0.1f), o + new Vector3(1.1f, 2.7f, -0.3f), 0.28f, 0.24f, 14); // the waving paw
            k.Ball(gold, o + new Vector3(1.12f, 2.86f, -0.34f), Vector3.one * 0.62f, 12);
            k.Cyl(_amber, o + new Vector3(-0.72f, 0.9f, -0.72f), o + new Vector3(-0.72f, 0.9f, -0.82f), 0.44f, -1f, 20); // coin
            k.Ring(gold, o + new Vector3(-0.72f, 0.9f, -0.82f), Vector3.back, 0.4f, 0.04f, 20);
            Block(x, z, 2.9f, 3.6f, 2.5f);
            PointLight("LuckyCat", new Vector3(x, 3f, z - 2.8f), Palette.LanternAmber, 8f, 9f);
        }

        private static void ShoppingCart(PropKit k)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -0.4f, 0.4f }) k.Cyl(_rubber, new Vector3(s * 0.24f - 0.03f, 0.08f, z), new Vector3(s * 0.24f + 0.03f, 0.08f, z), 0.08f, -1f, 10);
                k.Tube(_steel, 0.02f, new Vector3(s * 0.26f, 0.12f, 0.42f), new Vector3(s * 0.27f, 0.26f, -0.42f), new Vector3(s * 0.29f, 0.95f, -0.52f));
                for (int i = 0; i < 4; i++) k.Cyl(_steel, new Vector3(s * (0.26f + i * 0.012f), 0.46f + i * 0.13f, -0.44f), new Vector3(s * (0.2f + i * 0.012f), 0.52f + i * 0.11f, 0.5f), 0.012f, -1f, 5);
                for (int i = 0; i < 6; i++) k.Cyl(_steel, new Vector3(s * 0.25f, 0.46f, -0.4f + i * 0.17f), new Vector3(s * 0.28f, 0.86f, -0.4f + i * 0.17f), 0.01f, -1f, 5);
            }
            for (int i = 0; i < 6; i++) k.Cyl(_steel, new Vector3(-0.24f, 0.47f, -0.4f + i * 0.17f), new Vector3(0.24f, 0.47f, -0.4f + i * 0.17f), 0.01f, -1f, 5);
            for (int i = 0; i < 4; i++) k.Cyl(_steel, new Vector3(-0.22f, 0.5f + i * 0.11f, 0.5f), new Vector3(0.22f, 0.5f + i * 0.11f, 0.5f), 0.012f, -1f, 5);
            k.Cyl(_red, new Vector3(-0.3f, 0.96f, -0.53f), new Vector3(0.3f, 0.96f, -0.53f), 0.03f, -1f, 8);
        }

        private static void CartOf(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, GroundY(x, z));
            ShoppingCart(k);
            k.Box(Pick(_card, _fabricBlue, _green), new Vector3(0f, 0.6f, 0.05f), new Vector3(0.36f, 0.24f, 0.4f), 0.04f, Quaternion.Euler(0f, 14f, 0f));
            Block(x, z, 0.6f, 0.95f, 1.1f, yaw);
        }

        private static void CartBay(float x, float z)
        {
            PropKit k = Put(x, z);
            foreach (float s in new[] { -0.75f, 0.75f })
            {
                k.Tube(_teal, 0.04f, new Vector3(s, 0f, -2.4f), new Vector3(s, 1f, -2.4f), new Vector3(s, 1f, 2.4f), new Vector3(s, 0f, 2.4f));
                k.Cyl(_teal, new Vector3(s, 0.5f, -2.4f), new Vector3(s, 0.5f, 2.4f), 0.03f, -1f, 7);
            }
            for (int i = 0; i < 5; i++) ShoppingCart(k.At(x, 0f, z - 1.4f + i * 0.62f));
            Block(x, z, 1.7f, 1.05f, 5f);
        }
    }
}
#endif
