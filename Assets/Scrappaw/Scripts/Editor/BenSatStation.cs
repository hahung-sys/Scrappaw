#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The southern station: two tracks in a cutting, the platform with its roof, the station house and what was left standing on the rails.
    public static partial class BenSatBuilder
    {
        private const float Bed = BenSatLayout.TrackBed, RailTop = Bed + 0.34f, Near = BenSatLayout.NearTrack, Far = BenSatLayout.FarTrack, Edge = BenSatLayout.PlatformEdge;

        // ------------------------------------------------------------------ tracks

        private static void BuildTracks()
        {
            const float w = BenSatLayout.TrackWest + 0.4f, e = BenSatLayout.EastWall - 0.4f;
            foreach (float z in new[] { Near, Far })
                for (float x = w; x < e - 0.1f; x += 8.4f) TrackPiece(x, Mathf.Min(x + 8.4f, e), z);
            // Between them: puddles, tufts of grass, old sleepers, a signal
            for (int i = 0; i < 16; i++) Mark(i % 2 == 0 ? _wetPatch : _stain, Rand(-60f, 128f), Rand(-125.4f, -122f), Rand(1.4f, 3f), Rand(0.8f, 1.6f), Rand(0f, 180f), 0.004f);
            _base = Bed;
            for (int i = 0; i < 90; i++) GrassTuft(Rand(-62f, 129f), i % 3 == 0 ? Rand(-131.6f, -129.2f) : Rand(-125.4f, -121.9f));
            foreach (var (x, z, yaw) in new[] { (-55f, -130.6f, 4f), (24f, -130.4f, -3f), (87f, -130.7f, 2f) })
            {
                PropKit k = Put(x, z, yaw);
                for (int i = 0; i < 5; i++) k.Box(_woodDark, new Vector3(i % 2 * 0.1f, 0.1f + i / 3 * 0.17f, (i % 3 - 1) * 0.36f), new Vector3(2.5f, 0.16f, 0.26f), 0.02f, Quaternion.Euler(0f, i * 3f - 5f, 0f));
                Block(x, z, 2.6f, 0.4f, 1.1f, yaw);
            }
            Signal(-46.6f, -122.2f, true);
            Signal(51.6f, -122.2f, false);
            Signal(99.4f, -122.4f, true);
            _base = 0f;
            foreach (var (x, z) in new[] { (-57f, -123.6f), (32f, -124f), (77f, -123.6f), (118f, -123.6f) }) TrackLamp(x, z);
        }

        /// <summary>Metre gauge on wooden sleepers.</summary>
        private static void TrackPiece(float x0, float x1, float z)
        {
            float mid = (x0 + x1) * 0.5f, len = x1 - x0;
            PropKit k = Put(mid, z, 0f, Bed);
            k.Box(_ballast, new Vector3(0f, 0.03f, 0f), new Vector3(len, 0.14f, 3.1f), 0f, null, new Vector3(-mid, 0f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_ballast, new Vector3(0f, 0.02f, s * 1.62f), new Vector3(len, 0.12f, 0.5f), 0f, Quaternion.Euler(s * 16f, 0f, 0f));
                k.Box(_rust, new Vector3(0f, 0.25f, s * 0.53f), new Vector3(len, 0.12f, 0.05f), 0f);
                k.Box(_rust, new Vector3(0f, 0.195f, s * 0.53f), new Vector3(len, 0.03f, 0.15f), 0f);
                k.Box(_steel, new Vector3(0f, 0.32f, s * 0.53f), new Vector3(len, 0.045f, 0.085f), 0.01f);
            }
            int n = Mathf.RoundToInt(len / 0.7f);
            for (int i = 0; i < n; i++)
            {
                float x = -len * 0.5f + (i + 0.5f) * len / n;
                k.Box(_woodDark, new Vector3(x, 0.12f, Rand(-0.05f, 0.05f)), new Vector3(0.24f, 0.14f, 2.1f), 0.02f, Quaternion.Euler(0f, Rand(-2f, 2f), 0f));
                for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(x, 0.215f, s * 0.53f), new Vector3(0.12f, 0.03f, 0.26f), 0f);
            }
            for (int i = 0; i < Mathf.RoundToInt(len * 2.6f); i++) // loose stones
                k.Ball(i % 3 == 0 ? _steel : i % 3 == 1 ? _wall : _ballast, new Vector3(Rand(-len, len) * 0.5f, i % 5 == 0 ? 0.03f : 0.09f, (i % 5 == 0 ? Rand(1.9f, 3f) : Rand(1.15f, 1.8f)) * (i % 2 * 2 - 1)), new Vector3(Rand(0.1f, 0.26f), Rand(0.08f, 0.15f), Rand(0.1f, 0.24f)), 5);
        }

        private static void Signal(float x, float z, bool red)
        {
            PropKit k = Put(x, z);
            k.Box(_wall, new Vector3(0f, 0.12f, 0f), new Vector3(0.7f, 0.3f, 0.7f), 0.04f);
            k.Cyl(_dark, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 3.5f, 0f), 0.07f, 0.055f, 10);
            Quaternion tilt = Quaternion.Euler(22f, 0f, 0f);
            k.Box(_black, new Vector3(0f, 3.35f, -0.12f), new Vector3(0.42f, 1.02f, 0.2f), 0.08f, tilt);
            for (int i = 0; i < 2; i++)
            {
                Vector3 p = new Vector3(0f, 3.35f, -0.12f) + tilt * new Vector3(0f, 0.24f - i * 0.48f, -0.12f);
                k.Cyl(_dark, p + tilt * Vector3.forward * 0.03f, p + tilt * Vector3.back * 0.14f, 0.17f, -1f, 14);
                k.Ball((i == 0) == red ? red ? _tail : _bulb : _winDark, p + tilt * Vector3.back * 0.1f, Vector3.one * 0.24f, 12);
            }
            for (int i = 0; i < 7; i++) k.Box(_steel, new Vector3(0.16f, 0.5f + i * 0.4f, 0f), new Vector3(0.24f, 0.03f, 0.03f), 0f);
            k.Box(_teal, new Vector3(0.42f, 0.5f, 0.1f), new Vector3(0.44f, 0.8f, 0.36f), 0.04f);
            k.Box(_hazard, new Vector3(0f, 0.95f, 0f), new Vector3(0.18f, 0.5f, 0.18f), 0.01f);
            Block(x, z, 0.7f, 3f, 0.7f);
            PointLight("Signal", new Vector3(x, _base + 3.4f, z - 0.7f), red ? Palette.DangerCoral : Palette.LanternAmber, 4f, 6f);
        }

        /// <summary>A lamp that stands in the track bed.</summary>
        private static void TrackLamp(float x, float z)
        {
            _base = Bed;
            LampPost(new Vector3(x, Bed, z), new Vector3(x + 1.5f, 3.4f, z));
            _base = 0f;
        }

        // ------------------------------------------------------------------ platform and station house

        private static void BuildStation()
        {
            BuildPlatform();
            BuildStationHouse();
        }

        private static void BuildPlatform()
        {
            Rect roof = BenSatLayout.Canopy;
            const float high = 3.75f;
            for (float x = roof.xMin + 2.5f; x < roof.xMax; x += 11f)
                foreach (float z in new[] { roof.yMin + 0.9f, roof.yMax - 0.9f })
                {
                    PropKit k = Put(x, z, 0f, PadTop);
                    k.Cyl(_teal, Vector3.zero, new Vector3(0f, high - 0.1f, 0f), 0.13f, 0.1f, 14);
                    k.Cyl(_teal, Vector3.zero, new Vector3(0f, 0.7f, 0f), 0.22f, 0.15f, 14);
                    k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.12f, 0f), 0.34f, -1f, 14);
                    k.Ring(_brass, new Vector3(0f, 0.74f, 0f), Vector3.up, 0.15f, 0.03f, 14);
                    for (int s = -1; s <= 1; s += 2) // iron brackets
                    {
                        k.Tube(_teal, 0.045f, new Vector3(0f, high - 1.2f, 0f), new Vector3(s * 0.45f, high - 0.7f, 0f), new Vector3(s * 1.15f, high - 0.12f, 0f));
                        k.Ring(_teal, new Vector3(s * 0.34f, high - 0.36f, 0f), Vector3.forward, 0.18f, 0.03f, 14);
                    }
                    Block(x, z, 0.36f, 3f, 0.36f);
                }
            for (int i = 0; i < 3; i++) // three pieces: only the one in the way turns thin
            {
                float x = roof.xMin + (i + 0.5f) * roof.width / 3f;
                var top = new PropKit().At(x, high, roof.center.y);
                PlatformRoof(top, roof.width / 3f, roof.height, i);
                Cover("Platform_Roof_" + i, top, new Vector3(x, high + 0.3f, roof.center.y), new Vector3(roof.width / 3f, 1f, roof.height));
            }
            foreach (float x in new[] { -20f, 0f, 20f }) HangingLantern(new Vector3(x, 3.1f, roof.center.y), below: true);
            foreach (float x in new[] { -41f, 40f }) Lamp(x, -106.4f, x + (x < 0f ? 1.6f : -1.6f), -108.6f);

            // Name of the station at both ends of the platform
            foreach (float x in new[] { -37.2f, 34f })
            {
                HangSign(_townBoard, x, 2.35f, -104.9f, 3.6f, 0f);
                Block(x, -104.8f, 3f, 2.4f, 0.4f);
            }
            HangSign(_platformBoard, -9f, 3.85f, -114.9f, 2.4f, 2.7f);
            HangSign(_platformBoard, 13f, 3.85f, -114.9f, 2.4f, 2.7f);

            foreach (var (x, z, yaw) in new[] { (-26f, -110f, 180f), (-15f, -110f, 0f), (-4f, -110f, 180f), (7f, -110f, 0f), (18.4f, -108.2f, 180f) }) Bench(x, z, yaw);
            Drinks(-28f, -105.2f, _red);
            Drinks(28.2f, -105.2f, _sea);
            Prop(Trolley, -31.4f, -114f, 82f, new Vector3(1.3f, 1f, 2.6f));
            Prop(Trolley, 11.6f, -112.6f, 14f, new Vector3(1.3f, 1f, 2.6f));
            foreach (var (x, z) in new[] { (-34f, -108.6f), (-21f, -112.4f), (1.6f, -113f), (24.6f, -108.4f), (33.4f, -112f) }) Luggage(x, z, x * 41f);
            foreach (var (x, z) in new[] { (-43.4f, -108f), (-43.4f, -114f), (42.6f, -112.4f), (41.6f, -92f), (41.6f, -100f) }) TreeBox(x, z);
            // Beside the house
            Bench(41.4f, -96f, -90f);
            Bench(-43.6f, -98f, 90f);
            Prop(Handcart, 35.2f, -91.2f, 30f, new Vector3(1.4f, 0.9f, 2.4f));
            Prop(Trolley, -36.4f, -96.6f, 20f, new Vector3(1.3f, 1f, 2.6f));
            Pallets(41.6f, -116.4f, 6f);
            Barrier(-44.4f, -115.8f, 90f);
            for (int i = 0; i < 12; i++) Paper(Rand(-40f, 40f), Rand(-117f, -106f));
        }

        private static void Paper(float x, float z, float floor = 0f) => Put(x, z, Rand(0f, 360f), GroundY(x, z) + floor).Box(_paper, new Vector3(0f, 0.004f, 0f), new Vector3(0.24f, 0.006f, 0.34f), 0f);

        /// <summary>Tin roof on iron columns, with a skylight along its ridge. Origin in the middle of the frame.</summary>
        private static void PlatformRoof(PropKit k, float w, float d, int part)
        {
            const float lean = 5f;
            int n = Mathf.RoundToInt(w / 1.7f);
            float sw = w / n, half = d * 0.5f, rise = Mathf.Tan(lean * Mathf.Deg2Rad) * half;
            for (int i = 0; i < n; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    if ((i + part * 5) % 11 == 4 && s < 0) continue; // blown off
                    float x = -w * 0.5f + (i + 0.5f) * sw;
                    Quaternion q = Quaternion.Euler(s * lean, 0f, 0f);
                    var c = new Vector3(x, 0.24f + rise * 0.5f, s * half * 0.5f);
                    Material m = (i * 3 + s + part) % 9 == 4 ? _rust : (i + part) % 6 == 2 ? _rustPaint : _teal;
                    k.Box(m, c, new Vector3(sw, 0.035f, half + 0.12f), 0f, q);
                    for (int r = 0; r < 5; r++) k.Box(m, c + q * new Vector3(-sw * 0.5f + (r + 0.5f) * sw / 5f, 0.035f, 0f), new Vector3(0.12f, 0.06f, half + 0.12f), 0.02f, q);
                }
            k.Box(_cream, new Vector3(0f, 0.34f + rise, 0f), new Vector3(w, 0.1f, 0.7f), 0.03f);
            for (int i = 0; i < 4; i++) k.Box(_steel, new Vector3(-w * 0.5f + (i + 0.5f) * w / 4f, 0.44f + rise, 0f), new Vector3(1.6f, 0.16f, 0.5f), 0.05f);
            for (int i = 0; i <= 4; i++) k.Box(_dark, new Vector3(-w * 0.5f + 0.1f + i * (w - 0.2f) / 4f, 0.1f, 0f), new Vector3(0.14f, 0.18f, d - 0.1f), 0.02f);
            foreach (float z in new[] { -half + 0.9f, 0f, half - 0.9f }) k.Box(_dark, new Vector3(0f, 0f, z), new Vector3(w, 0.14f, 0.14f), 0.02f);
            for (int s = -1; s <= 1; s += 2) // cut boards along both eaves
            {
                k.Box(_red, new Vector3(0f, 0.16f, s * half), new Vector3(w, 0.4f, 0.1f), 0.02f);
                k.Box(_cream, new Vector3(0f, 0.3f, s * (half + 0.055f)), new Vector3(w, 0.09f, 0.02f), 0f);
                for (float x = -w * 0.5f + 0.25f; x < w * 0.5f; x += 0.5f) k.Cyl(_red, new Vector3(x, -0.04f, s * half - 0.045f), new Vector3(x, -0.04f, s * half + 0.045f), 0.2f, -1f, 10, 0f);
            }
            if (part != 1) k.Box(_red, new Vector3((part - 1) * w * 0.5f, 0.2f, 0f), new Vector3(0.1f, 0.46f, d), 0.02f);
            k.Picture(_leaves, new Vector3(-w * 0.2f, 0.36f + rise * 0.6f, half * 0.45f), 2.4f, 2.4f, Quaternion.Euler(90f + lean, 30f * part, 0f));
            k.Picture(_rustStain, new Vector3(w * 0.24f, 0.37f + rise * 0.6f, -half * 0.45f), 2.6f, 2.2f, Quaternion.Euler(90f - lean, 0f, 0f));
        }

        /// <summary>Flat luggage cart with bags. Front towards +Z.</summary>
        private static void Trolley(PropKit k)
        {
            k.Box(_woodLight, new Vector3(0f, 0.46f, 0f), new Vector3(1.2f, 0.08f, 2.1f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_green, new Vector3(s * 0.58f, 0.42f, 0f), new Vector3(0.08f, 0.14f, 2.14f), 0.02f);
                foreach (float z in new[] { -0.7f, 0.7f })
                {
                    k.Ring(_rubber, new Vector3(s * 0.5f, 0.22f, z), Vector3.right, 0.17f, 0.05f, 14);
                    k.Cyl(_steel, new Vector3(s * 0.46f, 0.22f, z), new Vector3(s * 0.54f, 0.22f, z), 0.1f, -1f, 10);
                }
                k.Cyl(_green, new Vector3(s * 0.5f, 0.44f, -1f), new Vector3(s * 0.5f, 1.12f, -1.2f), 0.035f, -1f, 8);
            }
            k.Cyl(_green, new Vector3(-0.5f, 1.12f, -1.2f), new Vector3(0.5f, 1.12f, -1.2f), 0.035f, -1f, 8);
            k.Box(_fabricRust, new Vector3(-0.22f, 0.7f, 0.5f), new Vector3(0.62f, 0.4f, 0.8f), 0.07f, Quaternion.Euler(0f, 8f, 0f));
            k.Box(_woodDark, new Vector3(0.26f, 0.68f, -0.3f), new Vector3(0.5f, 0.36f, 0.86f), 0.04f, Quaternion.Euler(0f, -5f, 0f));
            k.Box(_fabricBlue, new Vector3(-0.26f, 0.72f, -0.4f), new Vector3(0.46f, 0.44f, 0.6f), 0.14f);
            k.Box(_fabricSage, new Vector3(-0.1f, 1.02f, 0.42f), new Vector3(0.7f, 0.26f, 0.44f), 0.1f, Quaternion.Euler(0f, 24f, 0f));
            foreach (float z in new[] { -0.62f, 0.02f }) k.Box(_brass, new Vector3(0.52f, 0.7f, z), new Vector3(0.02f, 0.1f, 0.08f), 0.01f);
        }

        private static void BuildStationHouse()
        {
            Rect r = BenSatLayout.StationHouse;
            const float bag = -18f, hall = 10f, office = 20f, south = -103.75f, north = -92.25f;
            Hall(r, _ochre, _checker, new[] { (-24f, 3f), (-13f, 3f), (3f, 3f) }, new[] { (-4f, 4f) }, null, new[] { (-98f, 2.4f) });
            Run(false, bag, -103.5f, -92.5f, _plaster, (-98f, 2.6f));
            Run(false, hall, -103.5f, -92.5f, _plaster, (-95.6f, 2.2f));
            Run(false, office, -103.5f, -92.5f, _plaster, (-95.6f, 2.2f));
            void Floor(Material m, float x0, float x1) => Put((x0 + x1) * 0.5f, -98f).Box(m, new Vector3(0f, PadTop + 0.018f, 0f), new Vector3(x1 - x0, 0.03f, 11f), 0f);
            Floor(_yard, -29.5f, bag - 0.25f);
            Floor(_woodFloor, office + 0.25f, 29.5f);

            // Front towards the tracks: name in light, clock, boards over the doors, ticket window
            Neon("BenSat", new Vector3(-5f, 4.75f, south + 0.1f), 7.2f, 1.8f, 1.5f, 3.4f, Palette.LanternAmber, 9f, 13f);
            HangSign(_luggageBoard, -24f, 3.95f, south, 2.6f, 3.4f);
            HangSign(_waitingBoard, -13f, 3.95f, south, 2.6f, 3.4f);
            HangSign(_boardTickets, 15f, 3.95f, south, 2.9f, 3.4f);
            ClockGable(3f, south);
            float face = r.yMin - 0.02f;
            foreach (var (x, pane) in new[] { (-28.2f, _winDark), (-20.2f, _winDark), (-16.4f, _winWarm), (-9.4f, _winCat), (-0.4f, _winWarm), (6.6f, _winWarm), (23f, _winDark), (27f, _winCat) }) Window(Put(x, face), new Vector3(0f, 1.9f, 0f), 1.5f, 1.4f, pane);
            PropKit k = Put(15f, face);
            Window(k, new Vector3(0f, 1.75f, 0f), 3.4f, 1.1f, _winWarm);
            for (int i = -3; i <= 3; i++) k.Cyl(_dark, new Vector3(i * 0.5f, 1.2f, -0.12f), new Vector3(i * 0.5f, 2.3f, -0.12f), 0.025f, -1f, 6);
            k.Box(_woodLight, new Vector3(0f, 1.12f, -0.24f), new Vector3(3.7f, 0.08f, 0.5f), 0.02f);
            Put(11.4f, face).Picture(_posters[0], new Vector3(0f, 1.8f, -0.1f), 0.9f, 1.26f, Quaternion.Euler(0f, 0f, 2f));
            Put(18.8f, face).Picture(_posters[2], new Vector3(0f, 1.8f, -0.1f), 0.9f, 1.26f, Quaternion.Euler(0f, 0f, -3f));

            // Waiting room
            float back = north - 0.27f;
            k = Put(-10.6f, back);
            k.Box(_woodDark, new Vector3(0f, 2.1f, -0.03f), new Vector3(3f, 2.3f, 0.1f), 0.03f);
            k.Picture(_timetable, new Vector3(0f, 2.1f, -0.09f), 2.8f, 2.1f);
            Window(Put(-13.9f, back), new Vector3(0f, 2.1f, 0f), 1.6f, 1.5f, _winCat);
            Window(Put(1.4f, back), new Vector3(0f, 2.1f, 0f), 1.6f, 1.5f, _winWarm);
            Put(4.4f, back).Picture(_map, new Vector3(0f, 2.1f, -0.03f), 2f, 1.4f);
            Put(7.6f, back).Picture(_posters[1], new Vector3(0f, 2f, -0.03f), 0.9f, 1.26f);
            foreach (var (x, z, yaw) in new[] { (-14.6f, -100.4f, 0f), (-14.6f, -97.2f, 180f), (-9f, -100.4f, 0f), (5.4f, -99.6f, 0f), (5.4f, -96.4f, 180f) }) Bench(x, z, yaw);
            Drinks(8.6f, -93.5f, _red);
            TreeBox(-16.6f, -93.9f);
            TreeBox(-0.6f, -102.2f);
            Luggage(-11.4f, -98.4f, 118f);
            Cardboard(K(new Vector3(-2.4f, 0f, -99.6f)), new Vector3(-2.4f, PadTop, -99.6f), 0.8f, 34f);
            for (int i = 0; i < 8; i++) Paper(Rand(-16f, 8f), Rand(-102f, -94f), 0.03f);

            // Tickets: the desk behind the window, a safe, files
            Prop(CheckoutDesk, 14.6f, -101.6f, 180f, new Vector3(3.2f, 1.16f, 1.4f), 0.58f);
            k = Put(13f, back);
            k.Box(_woodDark, new Vector3(0f, 1.5f, -0.2f), new Vector3(3.6f, 2.4f, 0.4f), 0.03f);
            for (int i = 0; i < 24; i++) k.Box(Pick(_red, _sea, _amber, _green, _paper), new Vector3(-1.6f + i % 8 * 0.45f, 0.72f + i / 8 * 0.76f, -0.38f), new Vector3(0.34f, 0.52f, 0.1f), 0.015f);
            Solid(new Vector3(13f, 1.3f, back - 0.2f), new Vector3(3.6f, 2.6f, 0.5f), "Street_Solid");
            Cardboard(K(new Vector3(17f, 0f, -98f)), new Vector3(17.6f, PadTop, -99f), 0.8f, 12f);

            // The stationmaster
            Desk(25f, -99.4f);
            Block(25f, -99.4f, 1.6f, 0.9f, 0.8f);
            _base = 0.02f; // on the boards, which lie on the tiles
            Rug(25f, -97.4f, 4.4f, 3f, _fabricRust);
            _base = 0f;
            Sofa(K(new Vector3(24.4f, 0f, -101.8f)), new Vector3(24.4f, PadTop, -102.4f), 0f, 2.6f, _fabricSage, _fabricCream);
            Block(24.4f, -102.4f, 2.6f, 0.9f, 1.2f);
            k = Put(22.6f, -93.1f, 0f, PadTop);
            Wardrobe(k, 1);
            Block(22.6f, -93.1f, 1.7f, 2f, 0.8f);
            Window(Put(27.6f, back), new Vector3(0f, 2.1f, 0f), 1.5f, 1.4f, _winWarm);

            // Left luggage
            Rack(-22.6f, -93.5f, 0f);
            Rack(-28.6f, -99.4f, 90f);
            Prop(Trolley, -20.6f, -100.6f, -12f, new Vector3(1.3f, 1f, 2.6f));
            foreach (var (x, z) in new[] { (-25f, -97.4f), (-22f, -96f), (-26.4f, -101.6f) }) Luggage(x, z, x * 53f);

            foreach (float x in new[] { -21.6f, -7f, 12.6f, 25f }) CableLantern(new Vector3(x, 3.4f, south), new Vector3(x, 3.4f, north), new Vector3(x, 3.5f, -98f));
        }

        /// <summary>A gable on the wall with the station clock.</summary>
        private static void ClockGable(float x, float z)
        {
            PropKit k = Put(x, z);
            k.Box(_ochre, new Vector3(0f, 4.1f, 0f), new Vector3(2.9f, 1.5f, 0.5f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_wall, new Vector3(s * 1.45f, 4.1f, 0f), new Vector3(0.3f, 1.6f, 0.62f), 0.03f);
            k.Prism(_ochre, new[] { new Vector2(-1.6f, 4.84f), new Vector2(0f, 5.7f), new Vector2(1.6f, 4.84f) }, 0f, 0.5f);
            for (int s = -1; s <= 1; s += 2) k.Box(_red, new Vector3(s * 0.86f, 5.36f, 0f), new Vector3(2.05f, 0.14f, 0.8f), 0.03f, Quaternion.Euler(0f, 0f, s * -28f));
            Quaternion tilt = Quaternion.Euler(16f, 0f, 0f);
            var c = new Vector3(0f, 4.55f, -0.5f);
            k.Cyl(_dark, c + tilt * Vector3.forward * 0.42f, c, 0.78f, -1f, 28);
            k.Ring(_brass, c, tilt * Vector3.back, 0.74f, 0.05f, 28);
            k.Cyl(_ice, c, c + tilt * Vector3.back * 0.02f, 0.72f, -1f, 28, 0f);
            for (int i = 0; i < 12; i++)
            {
                Quaternion q = tilt * Quaternion.Euler(0f, 0f, i * 30f);
                k.Box(_black, c + q * new Vector3(0f, 0.6f, -0.03f), new Vector3(i % 3 == 0 ? 0.07f : 0.035f, 0.13f, 0.01f), 0f, q);
            }
            foreach (var (turn, len, wide) in new[] { (-62f, 0.36f, 0.07f), (118f, 0.54f, 0.045f) })
            {
                Quaternion q = tilt * Quaternion.Euler(0f, 0f, turn);
                k.Box(_black, c + q * new Vector3(0f, len * 0.45f, -0.045f), new Vector3(wide, len, 0.012f), 0f, q);
            }
            PointLight("Clock", new Vector3(x, 4.4f, z - 1.6f), Palette.HeroCream, 3f, 5f);
        }

        // ------------------------------------------------------------------ trains

        private static void BuildTrains()
        {
            _rails = RailTop;
            _turn = 0f;
            OpenCoach(BenSatLayout.Coach);
            float next = BenSatLayout.Coach.xMax + 0.9f;
            CoachShell(next, next + 19f, Near, 1);
            // Far track, from west to east
            Tanker(-52f, Far);
            BoxWagon(-37.4f, Far, _rustPaint, true);
            FlatWagon(-23f, Far, _teal);
            BoxWagon(-8.6f, Far, _olive, false);
            FlatWagon(9f, Far, null);
            BoxWagon(40f, Far, _rustPaint, false);
            Locomotive(62f, Far);
            Hopper(84f, Far);
            Hopper(96f, Far);
            // Near track, by the goods yard
            BoxWagon(66f, Near, _teal, true);
            FlatWagon(80.4f, Near, _rustPaint);
            BoxWagon(119f, Near, _olive, true);
        }

        private const float WagonHalf = 1.36f;

        /// <summary>Two bogies, frame and couplings below a vehicle along X. The frame of the kit stands on the rails.</summary>
        private static void Chassis(PropKit k, float len)
        {
            k.Box(_dark, new Vector3(0f, 0.66f, 0f), new Vector3(len - 0.3f, 0.26f, 2.3f), 0.03f);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * (len * 0.5f - 2.1f);
                k.Box(_dark, new Vector3(x, 0.44f, 0f), new Vector3(2.5f, 0.2f, 1.7f), 0.03f);
                foreach (float a in new[] { -0.75f, 0.75f })
                    foreach (float z in new[] { -0.53f, 0.53f })
                    {
                        k.Cyl(_rust, new Vector3(x + a, 0.4f, z - 0.06f), new Vector3(x + a, 0.4f, z + 0.06f), 0.4f, -1f, 18);
                        k.Cyl(_steel, new Vector3(x + a, 0.4f, z + Mathf.Sign(z) * 0.07f), new Vector3(x + a, 0.4f, z + Mathf.Sign(z) * 0.1f), 0.3f, -1f, 16);
                    }
                foreach (float z in new[] { -0.8f, 0.8f })
                {
                    k.Box(_dark, new Vector3(x, 0.46f, z), new Vector3(2.3f, 0.2f, 0.12f), 0.03f);
                    foreach (float a in new[] { -0.75f, 0.75f }) k.Box(_steel, new Vector3(x + a, 0.42f, z + Mathf.Sign(z) * 0.07f), new Vector3(0.26f, 0.26f, 0.08f), 0.03f);
                    for (int i = 0; i < 4; i++) k.Ring(_steel, new Vector3(x, 0.36f + i * 0.07f, z), Vector3.up, 0.11f, 0.025f, 10);
                }
                k.Box(_steel, new Vector3(s * (len * 0.5f + 0.05f), 0.62f, 0f), new Vector3(0.7f, 0.2f, 0.26f), 0.05f); // coupling
                foreach (float z in new[] { -0.8f, 0.8f }) // buffers
                {
                    k.Cyl(_dark, new Vector3(s * len * 0.5f - s * 0.2f, 0.74f, z), new Vector3(s * (len * 0.5f + 0.16f), 0.74f, z), 0.09f, -1f, 10);
                    k.Cyl(_steel, new Vector3(s * (len * 0.5f + 0.14f), 0.74f, z), new Vector3(s * (len * 0.5f + 0.2f), 0.74f, z), 0.2f, -1f, 14);
                }
            }
        }

        /// <summary>The frame of a vehicle in the kit of its map cell, its solid body, and a kit of its own for what may turn thin.</summary>
        private static PropKit OnRails(float x, float z, float len, float high, out PropKit upper)
        {
            high += _rails - RailTop;
            Solid(new Vector3(x, (Bed + high) * 0.5f, z), new Vector3(len, high - Bed, WagonHalf * 2f), "Train").transform.rotation = Quaternion.Euler(0f, _turn, 0f);
            PropKit k = Put(x, z, _turn, _rails);
            Chassis(k, len);
            upper = new PropKit().At(x, _rails, z, _turn);
            return Put(x, z, _turn, _rails);
        }

        /// <summary>Top of the rails and direction of the vehicles: along X in the track bed, along Z on the spur in the street.</summary>
        private static float _rails, _turn;

        private static void Topped(string name, PropKit upper, float x, float z, float len, float high)
        {
            high += _rails - RailTop;
            Cover(name, upper, new Vector3(x, high * 0.5f + 0.4f, z), _turn == 0f ? new Vector3(len, high - 0.8f, WagonHalf * 2f) : new Vector3(WagonHalf * 2f, high - 0.8f, len));
        }

        private static void BoxWagon(float x, float z, Material paint, bool open)
        {
            const float len = 11.6f, high = 3.1f; // over the pavement
            OnRails(x, z, len, high, out PropKit k);
            const float floor = 0.8f, wall = 2.5f;
            float mid = floor + wall * 0.5f;
            k.Box(paint, new Vector3(0f, mid, 0f), new Vector3(len - 0.2f, wall, 2.6f), 0.03f);
            for (int i = 0; i <= 12; i++)
                foreach (float s in new[] { -1f, 1f })
                    if (Mathf.Abs(i - 6) > 1) k.Box(paint, new Vector3((i - 6) * (len - 0.4f) / 12f, mid, s * 1.31f), new Vector3(0.12f, wall - 0.06f, 0.1f), 0.015f);
            foreach (float s in new[] { -1f, 1f })
            {
                float slide = open ? 1.5f : 0f; // the door on its rail
                if (open) k.Box(_void, new Vector3(0f, mid, s * 1.305f), new Vector3(2.1f, 2.1f, 0.02f), 0f);
                k.Box(paint, new Vector3(slide, mid, s * 1.38f), new Vector3(2.2f, 2.25f, 0.1f), 0.02f);
                foreach (float a in new[] { -1f, 1f }) k.Box(_dark, new Vector3(slide, mid, s * 1.44f), new Vector3(2.75f, 0.09f, 0.03f), 0f, Quaternion.Euler(0f, 0f, a * 44f));
                foreach (float y in new[] { floor + 0.08f, floor + wall - 0.1f }) k.Box(_dark, new Vector3(0.6f, y, s * 1.42f), new Vector3(5f, 0.08f, 0.14f), 0.02f);
                k.Picture(_stencilCargo, new Vector3(-3.6f, mid + 0.2f, s * 1.375f), 2.8f, 0.88f, s < 0f ? Quaternion.identity : Quaternion.Euler(0f, 180f, 0f));
                for (int i = 0; i < 6; i++) k.Box(_steel, new Vector3(len * 0.5f - 0.35f, 0.7f + i * 0.42f, s * 1.38f), new Vector3(0.4f, 0.03f, 0.05f), 0f);
            }
            k.Box(_dark, new Vector3(0f, floor + wall + 0.03f, 0f), new Vector3(len, 0.1f, 2.8f), 0.03f); // roof
            for (int i = 0; i < 11; i++) k.Box(i == 3 || i == 8 ? _rust : _steel, new Vector3(-len * 0.5f + (i + 0.5f) * len / 11f, floor + wall + 0.13f, 0f), new Vector3(len / 11f - 0.03f, 0.1f, 2.7f), 0.04f);
            k.Box(_woodDark, new Vector3(0f, floor + wall + 0.22f, 0f), new Vector3(len - 0.4f, 0.06f, 0.5f), 0.01f); // walkway
            k.Picture(_rustStain, new Vector3(2.2f, floor + wall + 0.187f, 0.7f), 2f, 1.2f, Quaternion.Euler(90f, 0f, 0f));
            k.Picture(_leaves, new Vector3(-3f, floor + wall + 0.188f, -0.7f), 1.6f, 1.2f, Quaternion.Euler(90f, 0f, 0f));
            Topped("BoxWagon", k, x, z, len, high);
        }

        /// <summary>Flat wagon; with paint it carries a container, without it sawn timber.</summary>
        private static void FlatWagon(float x, float z, Material paint)
        {
            const float len = 11.6f;
            float high = paint == null ? 1.7f : 3.4f;
            PropKit k = OnRails(x, z, len, high, out PropKit top);
            k.Box(_woodDark, new Vector3(0f, 0.86f, 0f), new Vector3(len, 0.12f, 2.7f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_rustPaint, new Vector3(0f, 0.74f, s * 1.36f), new Vector3(len, 0.24f, 0.08f), 0.02f);
                for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(-len * 0.5f + 1f + i * (len - 2f) / 5f, paint == null ? 1.45f : 0.9f, s * 1.38f), new Vector3(0.12f, paint == null ? 1.2f : 0.3f, 0.1f), 0.02f);
            }
            if (paint == null)
            {
                for (int layer = 0; layer < 5; layer++)
                    for (int i = 0; i < 6; i++)
                        k.Box((layer + i) % 4 == 1 ? _woodDark : _woodLight, new Vector3(Rand(-0.25f, 0.25f), 1.02f + layer * 0.22f, (i - 2.5f) * 0.42f), new Vector3(len - 1.2f, 0.2f, 0.38f), 0.02f);
                foreach (float a in new[] { -3f, 0f, 3f }) k.Box(_steel, new Vector3(a, 1.56f, 0f), new Vector3(0.08f, 1.24f, 2.66f), 0.01f);
                return;
            }
            Container(top.At(new Vector3(x, _rails + 0.92f, z), Quaternion.Euler(0f, _turn - 90f, 0f)), paint);
            Topped("FlatWagon", top, x, z, len, high + 0.3f);
        }

        private static void Tanker(float x, float z)
        {
            const float len = 11f, high = 3.2f;
            OnRails(x, z, len, high, out PropKit k);
            k.Box(_dark, new Vector3(0f, 0.86f, 0f), new Vector3(len, 0.12f, 2.5f), 0.02f);
            k.Cyl(_cream, new Vector3(-4.7f, 2.15f, 0f), new Vector3(4.7f, 2.15f, 0f), 1.24f, -1f, 30, 0.2f);
            foreach (float s in new[] { -1f, 1f }) k.Ball(_cream, new Vector3(s * 4.66f, 2.15f, 0f), new Vector3(0.7f, 2.36f, 2.36f), 22);
            foreach (float a in new[] { -4f, -1.4f, 1.4f, 4f })
            {
                k.Ring(_dark, new Vector3(a, 2.15f, 0f), Vector3.right, 1.25f, 0.045f, 30);
                k.Box(_dark, new Vector3(a, 1.12f, 0f), new Vector3(0.24f, 0.5f, 2.2f), 0.03f);
            }
            k.Ring(_red, new Vector3(0f, 2.15f, 0f), Vector3.right, 1.235f, 0.03f, 30);
            k.Cyl(_dark, new Vector3(0f, 3.3f, 0f), new Vector3(0f, 3.62f, 0f), 0.42f, -1f, 20);
            k.Cyl(_steel, new Vector3(0f, 3.62f, 0f), new Vector3(0f, 3.7f, 0f), 0.48f, -1f, 20);
            k.Box(_tread, new Vector3(0f, 3.42f, 0.7f), new Vector3(3.4f, 0.05f, 0.5f), 0.01f);
            k.Box(_tread, new Vector3(0f, 3.42f, -0.7f), new Vector3(3.4f, 0.05f, 0.5f), 0.01f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, new Vector3(s * 1.7f, 0.9f, -1.3f), new Vector3(s * 1.7f, 3.9f, -0.95f), 0.03f, -1f, 6);
                k.Box(_black, new Vector3(s * 2.8f, 2.35f, -1.25f), new Vector3(1.7f, 0.8f, 0.015f), 0f, Quaternion.Euler(8f, 0f, 0f));
                k.Picture(_stencilSlow, new Vector3(s * 2.8f, 2.35f, -1.262f), 1.6f, 0.9f, Quaternion.Euler(8f, 0f, 0f));
            }
            for (int i = 0; i < 7; i++) k.Cyl(_steel, new Vector3(-0.25f, 1f + i * 0.36f, -1.32f + i * 0.05f), new Vector3(0.25f, 1f + i * 0.36f, -1.32f + i * 0.05f), 0.025f, -1f, 6);
            k.Picture(_rustStain, new Vector3(-2.6f, 3.4f, 0f), 1.9f, 1.4f, Quaternion.Euler(90f, 0f, 0f));
            Topped("Tanker", k, x, z, len, high);
        }

        /// <summary>Open wagon half full of scrap.</summary>
        private static void Hopper(float x, float z)
        {
            const float len = 10.4f;
            PropKit k = OnRails(x, z, len, 1.9f, out _);
            k.Box(_dark, new Vector3(0f, 0.86f, 0f), new Vector3(len, 0.12f, 2.6f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_rustPaint, new Vector3(0f, 1.6f, s * 1.3f), new Vector3(len, 1.4f, 0.1f), 0.02f);
                k.Box(_dark, new Vector3(0f, 2.32f, s * 1.3f), new Vector3(len + 0.1f, 0.1f, 0.2f), 0.02f);
                k.Box(_rustPaint, new Vector3(s * len * 0.5f, 1.6f, 0f), new Vector3(0.1f, 1.4f, 2.6f), 0.02f);
                k.Box(_dark, new Vector3(s * len * 0.5f, 2.32f, 0f), new Vector3(0.2f, 0.1f, 2.7f), 0.02f);
                for (int i = 0; i < 8; i++) k.Box(_rust, new Vector3(-len * 0.5f + 0.7f + i * (len - 1.4f) / 7f, 1.58f, s * 1.38f), new Vector3(0.14f, 1.36f, 0.1f), 0.015f);
            }
            k.Box(_soil, new Vector3(0f, 1.5f, 0f), new Vector3(len - 0.2f, 0.8f, 2.4f), 0f);
            for (int i = 0; i < 34; i++)
            {
                var p = new Vector3(Rand(-4.7f, 4.7f), 1.98f + Rand(0f, 0.28f), Rand(-0.95f, 0.95f));
                Quaternion q = Quaternion.Euler(Rand(-30f, 30f), Rand(0f, 360f), Rand(-30f, 30f));
                Material m = Pick(_rust, _rust, _steel, _dark, _teal, _rustPaint);
                if (i % 4 == 0) k.Cyl(m, p, p + q * Vector3.right * 1.1f, 0.08f, -1f, 8);
                else if (i % 4 == 1) k.Ring(_steel, p, q * Vector3.up, 0.32f, 0.07f, 14);
                else k.Box(m, p, new Vector3(Rand(0.4f, 1f), Rand(0.05f, 0.35f), Rand(0.3f, 0.7f)), 0.02f, q);
            }
        }

        /// <summary>Shunting engine with a cab at its western end, the landmark of the tracks.</summary>
        private static void Locomotive(float x, float z)
        {
            const float len = 14.4f, high = 3.5f;
            OnRails(x, z, len, high, out PropKit k);
            k.Box(_dark, new Vector3(0f, 0.9f, 0f), new Vector3(len, 0.24f, 2.7f), 0.03f);
            k.Box(_tread, new Vector3(0f, 1.03f, 0f), new Vector3(len - 0.1f, 0.03f, 2.66f), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_red, new Vector3(s * (len * 0.5f + 0.02f), 0.74f, 0f), new Vector3(0.14f, 0.6f, 2.7f), 0.03f); // buffer beam
                k.Box(_hazard, new Vector3(s * (len * 0.5f + 0.1f), 0.74f, 0f), new Vector3(0.02f, 0.34f, 2.5f), 0f);
                k.Box(_dark, new Vector3(s * (len * 0.5f + 0.06f), 0.34f, 0f), new Vector3(0.12f, 0.34f, 2.3f), 0.03f, Quaternion.Euler(0f, 0f, s * 16f));
                foreach (float a in new[] { -1f, 1f }) // hand rails along the walkway
                {
                    for (int i = 0; i < 5; i++) k.Cyl(_amber, new Vector3(-1.6f + i * 2.1f, 1.02f, a * 1.3f), new Vector3(-1.6f + i * 2.1f, 1.92f, a * 1.3f), 0.025f, -1f, 6);
                    k.Cyl(_amber, new Vector3(-1.6f, 1.92f, a * 1.3f), new Vector3(6.8f, 1.92f, a * 1.3f), 0.028f, -1f, 6);
                }
            }
            k.Box(_dark, new Vector3(0.4f, 0.42f, 0f), new Vector3(3.4f, 0.66f, 2.2f), 0.12f); // fuel tank

            // Long hood
            k.Box(_teal, new Vector3(2.7f, 1.98f, 0f), new Vector3(8.6f, 1.9f, 1.9f), 0.14f);
            k.Box(_cream, new Vector3(2.7f, 1.62f, 0f), new Vector3(8.64f, 0.34f, 1.94f), 0.04f);
            k.Box(_red, new Vector3(2.7f, 1.39f, 0f), new Vector3(8.63f, 0.1f, 1.95f), 0.02f);
            for (int i = 0; i < 6; i++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float a = -0.7f + i * 1.32f;
                    k.Box(_teal, new Vector3(a, 2.24f, s * 0.965f), new Vector3(1.16f, 0.92f, 0.05f), 0.02f);
                    for (int l = 0; l < 5; l++) k.Box(_dark, new Vector3(a, 1.94f + l * 0.15f, s * 1f), new Vector3(0.94f, 0.05f, 0.03f), 0f);
                    k.Box(_steel, new Vector3(a + 0.42f, 1.76f, s * 1.0f), new Vector3(0.06f, 0.14f, 0.05f), 0.01f);
                }
            foreach (float a in new[] { 4.1f, 5.9f }) // radiator fans
            {
                k.Cyl(_dark, new Vector3(a, 2.9f, 0f), new Vector3(a, 3.04f, 0f), 0.74f, -1f, 26);
                k.Ring(_steel, new Vector3(a, 3.05f, 0f), Vector3.up, 0.7f, 0.04f, 26);
                for (int i = 0; i < 6; i++) k.Box(_steel, new Vector3(a, 3.05f, 0f), new Vector3(1.36f, 0.02f, 0.05f), 0f, Quaternion.Euler(0f, i * 30f, 0f));
                k.Cyl(_steel, new Vector3(a, 3.04f, 0f), new Vector3(a, 3.1f, 0f), 0.16f, -1f, 12);
            }
            k.Cyl(_dark, new Vector3(1.6f, 2.9f, 0f), new Vector3(1.6f, 3.3f, 0f), 0.24f, 0.2f, 14); // exhaust
            k.Box(_dark, new Vector3(0.1f, 2.98f, 0f), new Vector3(1.5f, 0.12f, 1f), 0.03f);
            k.Box(_dark, new Vector3(2.8f, 2.98f, 0f), new Vector3(0.7f, 0.12f, 0.9f), 0.03f);
            // Nose
            k.Ball(_bulb, new Vector3(7.04f, 2.6f, -0.24f), new Vector3(0.12f, 0.28f, 0.28f), 12);
            k.Ball(_bulb, new Vector3(7.04f, 2.6f, 0.24f), new Vector3(0.12f, 0.28f, 0.28f), 12);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(7.01f, 1.5f + i * 0.14f, 0f), new Vector3(0.05f, 0.05f, 1.3f), 0f);

            // Cab
            k.Box(_teal, new Vector3(-3.3f, 1.7f, 0f), new Vector3(3f, 1.3f, 2.66f), 0.08f);
            k.Box(_cream, new Vector3(-3.3f, 1.62f, 0f), new Vector3(3.04f, 0.34f, 2.7f), 0.03f);
            k.Box(_red, new Vector3(-3.3f, 1.39f, 0f), new Vector3(3.03f, 0.1f, 2.71f), 0.02f);
            k.Box(_carGlass, new Vector3(-3.3f, 2.72f, 0f), new Vector3(2.86f, 0.84f, 2.54f), 0.04f);
            foreach (float a in new[] { -1f, 0f, 1f })
                foreach (float s in new[] { -1f, 1f }) k.Box(_teal, new Vector3(-3.3f + a * 1.42f, 2.7f, s * 1.24f), new Vector3(0.18f, 0.9f, 0.14f), 0.02f);
            k.Picture(_winWarm, new Vector3(-2.6f, 2.72f, -1.285f), 1.1f, 0.7f);
            k.Box(_dark, new Vector3(-3.3f, 3.2f, 0f), new Vector3(3.3f, 0.14f, 2.9f), 0.05f);
            k.Box(_teal, new Vector3(-3.3f, 3.32f, 0f), new Vector3(3.1f, 0.14f, 2.5f), 0.06f);
            foreach (float s in new[] { -0.6f, 0.6f }) // brass horns, and the two ears every engine here has
            {
                k.Cyl(_brass, new Vector3(-2.4f, 3.46f, s * 0.4f), new Vector3(-1.7f, 3.5f, s * 0.4f), 0.05f, 0.14f, 12);
                k.Cyl(_teal, new Vector3(-4.3f, 3.36f, s * 1.3f), new Vector3(-4.3f, 3.92f, s * 1.44f), 0.3f, 0.03f, 12);
                k.Cyl(_red, new Vector3(-4.4f, 3.4f, s * 1.3f), new Vector3(-4.4f, 3.74f, s * 1.4f), 0.17f, 0.02f, 10);
            }
            k.Box(_teal, new Vector3(-5.9f, 1.66f, 0f), new Vector3(2.2f, 1.24f, 1.9f), 0.14f); // short hood
            k.Box(_cream, new Vector3(-5.9f, 1.62f, 0f), new Vector3(2.24f, 0.34f, 1.94f), 0.04f);
            foreach (float s in new[] { -0.5f, 0.5f }) k.Ball(_bulb, new Vector3(-7.02f, 1.9f, s), new Vector3(0.12f, 0.32f, 0.32f), 12);
            k.Picture(_stencilPaw, new Vector3(-5.9f, 2.286f, 0f), 1.3f, 1.3f, Quaternion.Euler(90f, 0f, 0f));
            k.Picture(_stencilPaw, new Vector3(-4f, 2.0f, -1.357f), 0.5f, 0.5f);
            k.Picture(_rustStain, new Vector3(3f, 2.936f, 0.3f), 1.8f, 1.2f, Quaternion.Euler(90f, 0f, 0f));
            Topped("Locomotive", k, x, z, len, high);
            PointLight("Cab", new Vector3(x - 3f, 3f, z - 2.1f), Palette.LanternAmber, 4f, 6f);
        }

        // ---- coaches

        private const float Sill = 1.0f, CoachWall = 2.35f;

        /// <summary>Side of a coach over its length, in the frame of its middle: green below, cream around the windows.</summary>
        private static void CoachSide(PropKit low, PropKit up, float len, float z, params float[] doors)
        {
            float face = Mathf.Sign(z);
            float a = -len * 0.5f;
            foreach (float door in doors)
            {
                Part(a, door - 0.95f);
                foreach (float s in new[] { -1f, 1f }) low.Box(_dark, new Vector3(door + s * 0.95f, CoachWall * 0.5f, z), new Vector3(0.1f, CoachWall, 0.16f), 0.02f);
                up.Box(_cream, new Vector3(door, CoachWall - 0.12f, z), new Vector3(1.9f, 0.24f, 0.12f), 0.02f);
                a = door + 0.95f;
            }
            Part(a, len * 0.5f);
            void Part(float p, float q)
            {
                float w = q - p, mid = (p + q) * 0.5f;
                if (w < 0.1f) return;
                low.Box(_green, new Vector3(mid, Sill * 0.5f - 0.1f, z), new Vector3(w, Sill + 0.2f, 0.12f), 0.02f);
                low.Box(_red, new Vector3(mid, Sill - 0.16f, z + face * 0.065f), new Vector3(w, 0.1f, 0.02f), 0f);
                up.Box(_cream, new Vector3(mid, CoachWall - 0.17f, z), new Vector3(w, 0.34f, 0.12f), 0.02f);
                int n = Mathf.Max(1, Mathf.RoundToInt(w / 1.45f));
                for (int i = 0; i <= n; i++) up.Box(_cream, new Vector3(p + i * w / n, (Sill + CoachWall) * 0.5f, z), new Vector3(0.26f, CoachWall - Sill, 0.12f), 0.02f);
                for (int i = 0; i < n; i++)
                {
                    float x = p + (i + 0.5f) * w / n;
                    if (i % 4 != 2) up.Box(_carGlass, new Vector3(x, 1.52f, z), new Vector3(w / n - 0.24f, 1.02f, 0.04f), 0f); // some are broken
                    up.Box(_steel, new Vector3(x, 1.98f, z + face * 0.01f), new Vector3(w / n - 0.24f, 0.04f, 0.08f), 0f);
                }
            }
        }

        private static void CoachRoof(PropKit k, float len)
        {
            for (int i = -2; i <= 2; i++) // a flat arch of five strips
            {
                float a = i * 13f;
                k.Box(i == 0 ? _steel : _dark, new Vector3(0f, CoachWall + 0.3f - i * i * 0.075f, i * 0.58f), new Vector3(len + 0.16f, 0.1f, 0.66f), 0.02f, Quaternion.Euler(a, 0f, 0f));
            }
            for (float x = -len * 0.5f + 1f; x < len * 0.5f; x += 2f) k.Box(_dark, new Vector3(x, CoachWall + 0.37f, 0f), new Vector3(0.08f, 0.05f, 1.7f), 0.01f);
            for (int i = 0; i < 5; i++)
            {
                float x = -len * 0.5f + (i + 0.5f) * len / 5f;
                k.Cyl(_steel, new Vector3(x, CoachWall + 0.36f, 0f), new Vector3(x, CoachWall + 0.52f, 0f), 0.2f, -1f, 14);
                k.Cyl(_dark, new Vector3(x, CoachWall + 0.52f, 0f), new Vector3(x, CoachWall + 0.6f, 0f), 0.3f, 0.12f, 14);
            }
            k.Picture(_rustStain, new Vector3(-len * 0.3f, CoachWall + 0.4f, 0.2f), 2.6f, 1.4f, Quaternion.Euler(90f, 0f, 0f));
            k.Picture(_leaves, new Vector3(len * 0.24f, CoachWall + 0.41f, -0.1f), 2f, 1.4f, Quaternion.Euler(90f, 0f, 0f));
        }

        /// <summary>One can walk through this one: doors to the platform, benches along the far side of the aisle.</summary>
        private static void OpenCoach(Rect r)
        {
            const float back = 0.18f; // gap to the platform, bridged by the floor
            float len = r.width, z0 = r.yMin + 0.08f, z1 = r.yMax - back, mid = (z0 + z1) * 0.5f, x = r.center.x;
            float[] doors = { -7.4f, 6.6f };
            PropKit k = Put(x, mid);
            CoachBogies(x, len);
            Solid(new Vector3(x, -0.4f, r.center.y), new Vector3(len, 0.8f + PadTop * 2f, r.height), "CoachFloor");
            k = Put(x, mid);
            k.Box(_woodFloor, new Vector3(0f, PadTop - 0.05f, 0f), new Vector3(len - 0.1f, 0.12f, z1 - z0), 0f);
            foreach (float d in doors) k.Box(_tread, new Vector3(d, PadTop - 0.005f, (z1 - z0) * 0.5f + 0.06f), new Vector3(1.8f, 0.05f, 0.34f), 0.01f);
            var upper = new PropKit().At(x, 0f, mid);
            float half = (z1 - z0) * 0.5f;
            CoachSide(k, k, len, half, doors);
            CoachSide(k, upper, len, -half);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_green, new Vector3(s * (len * 0.5f - 0.06f), Sill * 0.5f - 0.1f, 0f), new Vector3(0.12f, Sill + 0.2f, half * 2f), 0.02f);
                upper.Box(_cream, new Vector3(s * (len * 0.5f - 0.06f), (Sill + CoachWall) * 0.5f, 0f), new Vector3(0.12f, CoachWall - Sill, half * 2f), 0.02f);
                Solid(new Vector3(x + s * (len * 0.5f - 0.06f), CoachWall * 0.5f, mid), new Vector3(0.12f, CoachWall, half * 2f), "Train");
            }
            CoachRoof(upper, len);
            Cover("Coach_Roof", upper, new Vector3(x, 1.9f, mid), new Vector3(len, 1.9f, half * 2f + 0.2f));
            Solid(new Vector3(x, CoachWall * 0.5f, z0), new Vector3(len, CoachWall, 0.14f), "Train");
            float a = -len * 0.5f;
            foreach (float d in doors)
            {
                Side(a, d - 0.95f);
                a = d + 0.95f;
            }
            Side(a, len * 0.5f);
            void Side(float p, float q) => Solid(new Vector3(x + (p + q) * 0.5f, CoachWall * 0.5f, z1), new Vector3(q - p, CoachWall, 0.14f), "Train");

            // Benches along the southern windows, a table, what people left
            for (int i = 0; i < 4; i++)
            {
                float at = -4.6f + i * 3.5f;
                k = Put(x + at, z0 + 0.42f, 0f, PadTop);
                k.Box(_woodDark, new Vector3(0f, 0.22f, 0f), new Vector3(2.3f, 0.36f, 0.5f), 0.03f);
                k.Box(i % 2 == 0 ? _fabricRust : _fabricSage, new Vector3(0f, 0.46f, 0.02f), new Vector3(2.4f, 0.16f, 0.62f), 0.06f);
                Solid(new Vector3(x + at, 0.3f, z0 + 0.42f), new Vector3(2.4f, 0.6f, 0.62f), "Street_Solid");
                if (i % 2 == 0) k.Box(_fabricBlue, new Vector3(0.6f, 0.68f, 0.02f), new Vector3(0.5f, 0.34f, 0.4f), 0.12f);
            }
            foreach (float p in new[] { -9.1f, -1f, 4.4f, 9.2f }) k.At(x, 0f, mid).Cyl(_steel, new Vector3(p, 0f, half - 0.24f), new Vector3(p, CoachWall, half - 0.24f), 0.03f, -1f, 8);
            Luggage(x + 8.6f, z1 - 0.7f, -12f);
            Paper(x + 2f, mid + 0.4f);
            Paper(x - 3f, mid + 0.6f);
            foreach (float p in new[] { -5f, 5f }) SpotLight("CoachLamp", new Vector3(x + p, CoachWall, mid), Palette.LanternAmber, 7f, 9f, 150f, false);
        }

        private static void CoachBogies(float x, float len)
        {
            PropKit k = Put(x, Near, 0f, RailTop);
            foreach (float s in new[] { -1f, 1f })
                foreach (float a in new[] { -0.7f, 0.7f })
                    foreach (float z in new[] { -0.53f, 0.53f }) k.Cyl(_rust, new Vector3(s * (len * 0.5f - 2.4f) + a, 0.34f, z - 0.06f), new Vector3(s * (len * 0.5f - 2.4f) + a, 0.34f, z + 0.06f), 0.34f, -1f, 16);
            k.Box(_dark, new Vector3(0f, 0.36f, -1.2f), new Vector3(len - 0.4f, 0.24f, 0.2f), 0.02f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_steel, new Vector3(s * (len * 0.5f + 0.3f), 0.3f, 0f), new Vector3(0.7f, 0.2f, 0.26f), 0.05f);
        }

        /// <summary>The next coach of the train, shut.</summary>
        private static void CoachShell(float x0, float x1, float z, int kind)
        {
            float len = x1 - x0, x = (x0 + x1) * 0.5f, half = 1.36f;
            CoachBogies(x, len);
            PropKit k = Put(x, z);
            var upper = new PropKit().At(x, 0f, z);
            k.Box(_dark, new Vector3(0f, 0f, 0f), new Vector3(len, 0.16f, half * 2f), 0.02f);
            CoachSide(k, upper, len, half);
            CoachSide(k, upper, len, -half);
            upper.Box(_void, new Vector3(0f, 1.2f, 0f), new Vector3(len - 0.4f, 2f, half * 2f - 0.3f), 0f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_green, new Vector3(s * (len * 0.5f - 0.06f), Sill * 0.5f - 0.1f, 0f), new Vector3(0.12f, Sill + 0.2f, half * 2f), 0.02f);
                upper.Box(_cream, new Vector3(s * (len * 0.5f - 0.06f), (Sill + CoachWall) * 0.5f, 0f), new Vector3(0.12f, CoachWall - Sill, half * 2f), 0.02f);
            }
            for (int i = 0; i < 3; i++) upper.Picture(i == kind ? _winCat : _winWarm, new Vector3(-len * 0.32f + i * len * 0.3f, 1.52f, -half + 0.03f), 1.1f, 0.94f);
            CoachRoof(upper, len);
            Cover("Coach_Shut", upper, new Vector3(x, 1.9f, z), new Vector3(len, 1.9f, half * 2f));
            Solid(new Vector3(x, (Bed + 2.8f) * 0.5f, z), new Vector3(len, 2.8f - Bed, half * 2f), "Train");
        }
    }
}
#endif
