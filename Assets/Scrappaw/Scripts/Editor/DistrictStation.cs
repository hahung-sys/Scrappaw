#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    // Petrol station and bus yard west of the old wall. Made of the same paint, stone and models as the rest of the quarter.
    public static partial class DistrictBuilder
    {
        private const float RoadEnd = -121.92f, NorthFace = 24.92f, OldWallFace = -89.08f; // sides of the walls that look at the station

        /// <summary>Runs last and with dice of its own, so the old streets keep the look they had before the wall was opened.</summary>
        private static void BuildStation()
        {
            _rng = new System.Random(1975);
            BuildStationStreets();
            BuildOpenings();
            BuildForecourt();
            BuildCashierHouse();
            BuildBusYard();
            BuildSouthYard();
            BuildStationWalls();
            BuildStationPower();
            BuildStationNeighbours();
        }

        // ------------------------------------------------------------------ streets and the way in

        private static void BuildStationStreets()
        {
            // Pavement in front of the closed shops and along the old wall
            Slab(-105.5f, 23.95f, 32.6f, 2f);
            Slab(-90.05f, -5.8f, 1.9f, 35f);

            foreach (var (x, z, w, d) in new[] { (-98f, 17.4f, 9f, 1.4f), (-113f, 20.6f, 4f, 3f), (-89f, 16.8f, 4.4f, 2.2f), (-89.4f, -32.6f, 5f, 1.6f), (-104f, -29.2f, 11f, 1.3f), (-116f, -33f, 3.4f, 4f) })
                Put(x, z).Box(_patch, new Vector3(0f, -0.045f, 0f), new Vector3(w, 0.1f, d), 0f);
            for (int i = 0; i < 18; i++)
            {
                float s = Rand(1.6f, 4.2f), x = Rand(-120f, -84f), z = (i % 2 == 0 ? HemChoCuLayout.StreetSouth : 18.4f) + Rand(-3.4f, 3.4f);
                if (i % 6 == 5) z = Rand(-24f, 5f);
                Mark(_wetPatch, x, z, s, s * Rand(0.5f, 0.9f), Rand(0f, 360f), 0.002f);
            }
            for (int i = 0; i < 9; i++) Mark(_stain, Rand(-119f, -94f), Rand(-24f, 5f), Rand(1.3f, 3f), Rand(1.3f, 3f), Rand(0f, 360f), 0.004f);
            for (int i = 0; i < 18; i++) Mark(_leaves, Rand(-121f, -90f), Rand(-43f, 22f), Rand(1.6f, 2.6f), Rand(1.6f, 2.6f), Rand(0f, 360f), 0.006f);
            foreach (float z in new[] { HemChoCuLayout.StreetSouth, HemChoCuLayout.StreetNorth }) Mark(_stencilSlow, -94.6f, z - 2.9f, 4.4f, 1.8f, 0f, 0.008f);
            foreach (var (z, from) in new[] { (22.7f, -120f), (14.4f, -119f), (-25.9f, -119f), (-35.7f, -120f) })
                for (float x = from; x < -90f; x += 8f) Mark(_zebra, x + 3f, z, 6.4f, 0.14f, 0f, 0.007f);
            foreach (var (x, z) in new[] { (-112f, 22.5f), (-94f, 22.5f), (-117f, -26f), (-96f, -35.6f) })
            {
                PropKit k = Put(x, z, 90f, GroundY(x, z));
                k.Box(_void, new Vector3(0f, 0.003f, 0f), new Vector3(0.5f, 0.012f, 0.9f), 0f);
                for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0f, 0.012f, -0.38f + i * 0.152f), new Vector3(0.5f, 0.018f, 0.06f), 0f);
                foreach (float e in new[] { -0.27f, 0.27f }) k.Box(_dark, new Vector3(e, 0.012f, 0f), new Vector3(0.05f, 0.02f, 0.96f), 0f);
            }

            // Both streets once ran on; now steel gates and concrete close them
            foreach (float z in new[] { HemChoCuLayout.StreetSouth, HemChoCuLayout.StreetNorth - 0.8f })
            {
                StreetGate(Put(RoadEnd, z, -90f));
                foreach (float off in new[] { -2.1f, 2.1f })
                {
                    float yaw = 90f + off * 3f;
                    JerseyBarrier(Put(-119.6f, z + off, yaw));
                    Block(-119.6f, z + off, 3.4f, 1.05f, 0.74f, yaw);
                }
            }
        }

        /// <summary>Paved strip with kerb stones that can be walked on.</summary>
        internal static void Slab(float x, float z, float w, float d)
        {
            var size = new Vector3(w, 0.05f, d);
            Pavement(Put(x, z, 0f, 0.015f), size, _paving, true);
            Solid(new Vector3(x, 0.015f, z), size, "Street_Pavement");
        }

        private static void StreetGate(PropKit k)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_brick, new Vector3(s * 3.9f, 1.9f, -0.1f), new Vector3(0.8f, 3.8f, 0.7f), 0.03f);
                k.Box(_wall, new Vector3(s * 3.9f, 3.86f, -0.1f), new Vector3(1f, 0.14f, 0.9f), 0.03f);
                k.Ball(_bulb, new Vector3(s * 3.9f, 4.06f, -0.1f), Vector3.one * 0.26f, 10);
            }
            for (int i = 0; i < 14; i++)
            {
                Material m = i % 5 == 2 ? _rust : i % 7 == 4 ? _rustPaint : _teal;
                k.Box(m, new Vector3(-3.25f + i * 0.5f, 1.6f, -0.06f), new Vector3(0.49f, 3f, 0.05f), 0.01f);
                k.Box(m, new Vector3(-3.25f + i * 0.5f, 1.6f, -0.1f), new Vector3(0.16f, 3f, 0.08f), 0.02f);
            }
            foreach (float y in new[] { 0.3f, 2.9f }) k.Box(_dark, new Vector3(0f, y, -0.13f), new Vector3(7f, 0.16f, 0.12f), 0.02f);
            k.Box(_hazard, new Vector3(0f, 1.5f, -0.17f), new Vector3(3f, 0.5f, 0.03f), 0f);
            k.Tube(_steel, 0.035f, new Vector3(-0.5f, 1.05f, -0.2f), new Vector3(-0.1f, 0.85f, -0.24f), new Vector3(0.2f, 0.9f, -0.24f), new Vector3(0.5f, 1.1f, -0.2f)); // chain
        }

        /// <summary>Brick piers where the old wall was broken through, with bulbs strung over the street.</summary>
        private static void BuildOpenings()
        {
            float x = HemChoCuLayout.OldWestWall;
            foreach (float mid in new[] { HemChoCuLayout.StreetSouth, HemChoCuLayout.StreetNorth })
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    float z = mid + s * 6.5f;
                    PropKit k = Put(x, z);
                    k.Box(_brick, new Vector3(0f, 2.45f, 0f), new Vector3(2.4f, 4.9f, 1.1f), 0.04f);
                    k.Box(_wall, new Vector3(0f, 0.24f, 0f), new Vector3(2.56f, 0.48f, 1.26f), 0.04f);
                    k.Box(_wall, new Vector3(0f, 4.96f, 0f), new Vector3(2.64f, 0.16f, 1.34f), 0.04f);
                    k.Box(_hazard, new Vector3(0f, 0.95f, -s * 0.56f), new Vector3(2.2f, 0.5f, 0.02f), 0f);
                    foreach (float e in new[] { -1f, 1f }) PaperLantern(k, new Vector3(e * 1.5f, 3.4f, 0f), 0.28f);
                    k.Box(_dark, new Vector3(0f, 4.02f, 0f), new Vector3(3.2f, 0.08f, 0.08f), 0.02f);
                    k.Picture(_posters[s < 0f ? 0 : 2], new Vector3(0f, 2f, -0.57f), 1f, 1.4f, Quaternion.Euler(0f, 0f, s * 2f));
                    Block(x, z, 2.4f, 4.9f, 1.1f);
                }
                BulbString(new Vector3(x - 0.9f, 4.95f, mid - 6f), new Vector3(x - 0.9f, 4.95f, mid + 6f), 13);
                BulbString(new Vector3(x + 0.9f, 4.95f, mid - 6f), new Vector3(x + 0.9f, 4.95f, mid + 6f), 13);
            }
        }

        // ------------------------------------------------------------------ pumps under their roof

        private static void BuildForecourt()
        {
            Rect roof = HemChoCuLayout.StationCanopy;
            var mid = new Vector3(roof.center.x, 0f, roof.center.y);
            foreach (float z in new[] { HemChoCuLayout.FuelPumps[0].z, HemChoCuLayout.FuelPumps[2].z })
            {
                PropKit k = Put(mid.x, z);
                k.Box(_wall, new Vector3(0f, 0.08f, 0f), new Vector3(11.4f, 0.16f, 1.3f), 0.04f);
                k.Box(_hazard, new Vector3(0f, 0.09f, -0.655f), new Vector3(11.2f, 0.12f, 0.02f), 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    k.Box(_hazard, new Vector3(s * 5.45f, 0.162f, 0f), new Vector3(0.4f, 0.01f, 1.2f), 0f);
                    k.Box(_red, new Vector3(s * 4.6f, 2.2f, 0f), new Vector3(0.32f, 4.1f, 0.32f), 0.03f);
                    k.Box(_dark, new Vector3(s * 4.6f, 0.26f, 0f), new Vector3(0.56f, 0.2f, 0.56f), 0.03f);
                    k.Box(_cream, new Vector3(s * 4.6f, 1.5f, 0f), new Vector3(0.34f, 0.5f, 0.34f), 0.03f);
                    k.Tube(_amber, 0.06f, new Vector3(s * 5.95f, 0f, -0.45f), new Vector3(s * 5.95f, 0.75f, -0.45f), new Vector3(s * 5.95f, 0.75f, 0.45f), new Vector3(s * 5.95f, 0f, 0.45f));
                    Block(mid.x + s * 4.6f, z, 0.34f, 4f, 0.34f);
                    Block(mid.x + s * 5.95f, z, 0.16f, 0.8f, 1.04f);
                }
                Block(mid.x, z, 11.4f, 0.16f, 1.3f);
                // Bucket of sand and a bin for wipes between the pumps
                k.Cyl(_red, new Vector3(0.2f, 0.16f, 0.2f), new Vector3(0.2f, 0.5f, 0.2f), 0.16f, 0.22f, 14);
                k.Cyl(_soil, new Vector3(0.2f, 0.44f, 0.2f), new Vector3(0.2f, 0.47f, 0.2f), 0.2f, -1f, 14, 0f);
                k.Box(_olive, new Vector3(-0.3f, 0.46f, 0.1f), new Vector3(0.36f, 0.6f, 0.36f), 0.04f);
                Mark(_stain, mid.x - 2.4f, z - 1.8f, 2.6f, 1.7f, z * 40f, 0.005f);
                Mark(_stain, mid.x + 3.1f, z + 1.7f, 2.2f, 1.5f, z * 25f, 0.005f);
            }
            foreach (Vector3 p in HemChoCuLayout.FuelPumps) // what stays when a pump has blown up
            {
                PropKit k = K(p).At(p, Quaternion.identity);
                k.Box(_dark, new Vector3(0f, 0.05f, 0f), new Vector3(0.7f, 0.1f, 0.5f), 0.02f);
                k.Cyl(_rust, new Vector3(-0.15f, 0.08f, 0.05f), new Vector3(-0.13f, 0.42f, 0.04f), 0.05f, -1f, 8);
                k.Cyl(_steel, new Vector3(0.14f, 0.08f, -0.05f), new Vector3(0.2f, 0.3f, -0.08f), 0.035f, -1f, 8);
            }
            foreach (var (x, z) in new[] { (-114.2f, -5f), (-113.1f, -5.2f) }) // caps of the tanks below
            {
                PropKit k = Put(x, z, 0f, 0.04f);
                k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.03f, 0f), 0.42f, -1f, 20, 0.01f);
                k.Cyl(_tread, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.045f, 0f), 0.33f, -1f, 20, 0f);
            }
            for (int i = 0; i < 2; i++) Mark(_zebra, mid.x, -11.3f + i * 12.8f, 15f, 0.16f, 0f, 0.008f);

            // The roof is an object of its own: it turns thin when somebody stands below it
            var top = new PropKit().At(mid.x, 4.3f, mid.z);
            CanopyRoof(top, roof.width, roof.height);
            GameObject canopy = top.Build("StationCanopy", _room, _meshes);
            var see = new GameObject("SeeThrough").AddComponent<SeeThrough>();
            see.covers = new[] { canopy.transform };
            see.volumes = new[] { new Bounds(new Vector3(mid.x, 4.6f, mid.z), new Vector3(roof.width, 1f, roof.height)) };
            RungCamBuilder.MakeVeils(see, MatDir);
            foreach (float x in new[] { -4.6f, 4.6f }) HangingLantern(new Vector3(mid.x + x, 3.55f, mid.z), below: true);

            // Prices by the street, a car that never got its petrol
            PropKit t = Put(-93.6f, -13.6f);
            for (int s = -1; s <= 1; s += 2) t.Box(_dark, new Vector3(s * 0.6f, 1.6f, 0.06f), new Vector3(0.14f, 3.2f, 0.14f), 0.02f);
            t.Box(_wall, new Vector3(0f, 0.12f, 0.06f), new Vector3(1.9f, 0.24f, 0.7f), 0.04f);
            t.Box(_red, new Vector3(0f, 2.75f, 0.06f), new Vector3(1.66f, 2.2f, 0.16f), 0.04f, Quaternion.Euler(14f, 0f, 0f));
            t.Picture(_fuelPrices, new Vector3(0f, 2.75f, 0.06f) + Quaternion.Euler(14f, 0f, 0f) * new Vector3(0f, 0f, -0.085f), 1.5f, 2f, Quaternion.Euler(14f, 0f, 0f));
            Block(-93.6f, -13.54f, 1.9f, 3f, 0.7f);
            Car(Put(-99.1f, -5.1f, 188f), _amber, true);
            Block(-99.1f, -5.1f, 2.4f, 1.5f, 4.8f, 188f);

            StorageTank(Put(-120.6f, 10f));
            Block(-120.6f, 10f, 2.1f, 2.4f, 5.4f);
            Drums((-120.9f, 5.9f), (-120.1f, 5.4f));
            Block(-120.5f, 5.65f, 1.6f, 1f, 1.3f);
            Pallets(-120.3f, -8.6f, 4f);
            Tyres(-93.4f, 1.2f, 4);
            Tyres(-94.4f, 0.5f, 2);
            Block(-93.9f, 0.85f, 2f, 1.4f, 1.6f);
        }

        /// <summary>Tin roof over the pumps. Some sheets are gone. Origin in the middle of the frame.</summary>
        private static void CanopyRoof(PropKit k, float w, float d)
        {
            int sheets = Mathf.RoundToInt(w / 1.75f);
            float sw = w / sheets;
            for (int i = 0; i < sheets; i++)
                for (int half = 0; half < 2; half++)
                {
                    if ((i == 3 && half == 0) || (i == 8 && half == 1)) continue;
                    float x = -w * 0.5f + (i + 0.5f) * sw, z = (half - 0.5f) * d * 0.5f, lift = i % 2 * 0.012f + half * 0.03f;
                    Material m = (i + half * 3) % 7 == 3 ? _rust : (i + half) % 5 == 1 ? _rustPaint : _teal;
                    k.Box(m, new Vector3(x, 0.24f + lift, z), new Vector3(sw, 0.03f, d * 0.5f + 0.1f), 0f);
                    for (int r = 0; r < 5; r++) k.Box(m, new Vector3(x - sw * 0.5f + (r + 0.5f) * sw / 5f, 0.275f + lift, z), new Vector3(0.12f, 0.06f, d * 0.5f + 0.1f), 0.02f);
                }
            for (int i = 0; i <= 6; i++) k.Box(i % 3 == 1 ? _rust : _dark, new Vector3(-w * 0.5f + 0.2f + i * (w - 0.4f) / 6f, 0.12f, 0f), new Vector3(0.14f, 0.16f, d), 0.02f);
            foreach (float z in new[] { -d * 0.5f + 0.2f, -3f, 0f, 3.1f, d * 0.5f - 0.2f }) k.Box(_dark, new Vector3(0f, 0f, z), new Vector3(w, 0.14f, 0.14f), 0.02f);
            for (int s = -1; s <= 1; s += 2) // painted board around the edge
            {
                k.Box(_red, new Vector3(0f, 0.2f, s * d * 0.5f), new Vector3(w + 0.2f, 0.62f, 0.12f), 0.03f);
                k.Box(_cream, new Vector3(0f, 0.12f, s * (d * 0.5f + 0.065f)), new Vector3(w + 0.1f, 0.14f, 0.02f), 0f);
                k.Box(_red, new Vector3(s * w * 0.5f, 0.2f, 0f), new Vector3(0.12f, 0.62f, d), 0.03f);
                k.Box(_cream, new Vector3(s * (w * 0.5f + 0.065f), 0.12f, 0f), new Vector3(0.02f, 0.14f, d - 0.1f), 0f);
            }
            Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
            var at = new Vector3(0f, 0.86f, -d * 0.5f + 0.12f);
            k.Box(_woodDark, at + tilt * new Vector3(0f, 0f, 0.05f), new Vector3(7.7f, 1.3f, 0.08f), 0.03f, tilt);
            k.Picture(_boardFuel, at, 7.5f, 1.17f, tilt);
            k.Ring(_rubber, new Vector3(5.2f, 0.46f, 2.2f), Vector3.up, 0.34f, 0.13f, 16);
            k.Ring(_rubber, new Vector3(-6.6f, 0.43f, -1.2f), Vector3.up, 0.34f, 0.13f, 16);
            k.Picture(_leaves, new Vector3(-2.2f, 0.345f, 3f), 2.6f, 2.6f, Quaternion.Euler(90f, 20f, 0f));
            k.Picture(_leaves, new Vector3(6.8f, 0.345f, -3.1f), 2.2f, 2.2f, Quaternion.Euler(90f, 80f, 0f));
        }

        /// <summary>Petrol pump on the origin. It hangs under the box that blows up.</summary>
        private static void FuelPump(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.08f, 0f), new Vector3(0.92f, 0.16f, 0.72f), 0.03f);
            k.Box(_gas, new Vector3(0f, 0.72f, 0f), new Vector3(0.86f, 1.16f, 0.62f), 0.05f);
            k.Box(_cream, new Vector3(0f, 1.44f, 0f), new Vector3(0.82f, 0.36f, 0.58f), 0.04f);
            k.Box(_gas, new Vector3(0f, 1.73f, 0f), new Vector3(0.92f, 0.24f, 0.7f), 0.06f);
            k.Ball(_bulb, new Vector3(0f, 1.9f, 0f), new Vector3(0.3f, 0.24f, 0.3f), 12);
            foreach (float f in new[] { -1f, 1f })
            {
                Quaternion q = Quaternion.Euler(0f, f < 0f ? 0f : 180f, 0f);
                k.Box(_steel, new Vector3(0f, 1.02f, f * 0.31f), new Vector3(0.66f, 0.66f, 0.03f), 0.01f);
                k.Picture(_pumpDial, new Vector3(0f, 1.02f, f * 0.33f), 0.58f, 0.58f, q);
                k.Box(_hazard, new Vector3(0f, 0.3f, f * 0.315f), new Vector3(0.84f, 0.16f, 0.02f), 0f);
                // Hose and nozzle on each side
                k.Box(_dark, new Vector3(f * 0.46f, 0.98f, 0.02f), new Vector3(0.1f, 0.34f, 0.22f), 0.03f);
                k.Tube(_black, 0.028f, new Vector3(f * 0.42f, 1.5f, 0.14f), new Vector3(f * 0.6f, 1.4f, 0.14f), new Vector3(f * 0.66f, 0.7f, 0.12f), new Vector3(f * 0.6f, 0.34f, 0.02f), new Vector3(f * 0.54f, 0.5f, -0.06f), new Vector3(f * 0.53f, 0.86f, -0.04f));
                k.Box(_steel, new Vector3(f * 0.54f, 1.02f, 0f), new Vector3(0.07f, 0.24f, 0.1f), 0.02f, Quaternion.Euler(18f, 0f, 0f));
                k.Cyl(_brass, new Vector3(f * 0.54f, 1.12f, 0.04f), new Vector3(f * 0.54f, 1.26f, 0.12f), 0.022f, -1f, 7);
            }
        }

        internal static void StorageTank(PropKit k)
        {
            foreach (float z in new[] { -1.7f, 1.7f }) k.Box(_wall, new Vector3(0f, 0.3f, z), new Vector3(1.7f, 0.6f, 0.5f), 0.04f);
            k.Cyl(_cream, new Vector3(0f, 1.36f, -2.55f), new Vector3(0f, 1.36f, 2.55f), 0.95f, -1f, 28, 0.14f);
            foreach (float z in new[] { -1.7f, 0f, 1.7f }) k.Ring(_dark, new Vector3(0f, 1.36f, z), Vector3.forward, 0.95f, 0.03f, 28);
            k.Cyl(_red, new Vector3(0f, 1.36f, -0.95f), new Vector3(0f, 1.36f, -0.5f), 0.958f, -1f, 28, 0f);
            k.Cyl(_hazard, new Vector3(0f, 1.36f, 0.6f), new Vector3(0f, 1.36f, 0.95f), 0.958f, -1f, 28, 0f);
            k.Cyl(_dark, new Vector3(0f, 2.24f, 0f), new Vector3(0f, 2.42f, 0f), 0.24f, -1f, 16);
            k.Tube(_steel, 0.05f, new Vector3(0.3f, 0.7f, -2.4f), new Vector3(0.3f, 0.7f, -2.8f), new Vector3(0.3f, 0.06f, -2.8f), new Vector3(1.6f, 0.06f, -2.8f));
            k.Ring(_red, new Vector3(0.3f, 0.86f, -2.78f), Vector3.up, 0.13f, 0.02f, 14);
            foreach (float z in new[] { 1.05f, 1.45f }) k.Cyl(_steel, new Vector3(1.05f, 0f, z), new Vector3(0.86f, 2.1f, z), 0.025f, -1f, 6);
            for (int i = 0; i < 6; i++) k.Cyl(_steel, new Vector3(1.02f - i * 0.03f, 0.3f + i * 0.33f, 1.05f), new Vector3(1.02f - i * 0.03f, 0.3f + i * 0.33f, 1.45f), 0.018f, -1f, 5);
            k.Picture(_rustStain, new Vector3(0f, 2.325f, 1.9f), 1.1f, 1.2f, Quaternion.Euler(90f, 30f, 0f));
        }

        // ------------------------------------------------------------------ cashier's house and the locked store

        private static void BuildCashierHouse()
        {
            Rect r = HemChoCuLayout.StationHouse;
            const float h = 3.4f, th = 0.7f;
            void Side(float x0, float x1, float z0, float z1)
            {
                var c = new Vector3((x0 + x1) * 0.5f, h * 0.5f, (z0 + z1) * 0.5f);
                var s = new Vector3(x1 - x0, h, z1 - z0);
                Wall(c, s, _sea, _wall);
                Solid(c, s, "Street_Solid"); // loot stands close to these walls on purpose
            }
            Put(r.center.x, r.center.y).Box(_checker, new Vector3(0f, 0.03f, 0f), new Vector3(r.width - 1f, 0.044f, r.height - 1f), 0f);
            Side(r.xMin, r.xMax, r.yMax - th, r.yMax);
            Side(r.xMin, r.xMin + th, r.yMin + th, r.yMax - th);
            Side(r.xMax - th, r.xMax, r.yMin + th, r.yMax - th);
            Side(-105.25f, -104.75f, r.yMin + th, r.yMax - th);
            foreach (var (x0, x1) in new[] { (r.xMin, -112.4f), (-109.8f, -103f), (-100.8f, r.xMax) }) Side(x0, x1, r.yMin, r.yMin + th);

            // Street side: shutter, window to pay at, red line of paint
            float face = r.yMin - 0.02f;
            FrontWall(-106.4f, face, 6.6f, 2);
            PropKit k = Put(0f, 0f);
            foreach (var (x0, x1) in new[] { (r.xMin, -112.4f), (-109.8f, -103f), (-100.8f, r.xMax) }) K(new Vector3(x0, 0f, face)).Box(_red, new Vector3((x0 + x1) * 0.5f, 3.05f, face - 0.03f), new Vector3(x1 - x0, 0.22f, 0.14f), 0.02f);
            k = Put(-114.2f, face);
            k.Picture(_posters[1], new Vector3(0f, 1.7f, -0.1f), 0.95f, 1.33f, Quaternion.Euler(0f, 0f, -3f));
            k = Put(-99.4f, face);
            k.Picture(_posters[0], new Vector3(0f, 1.8f, -0.1f), 0.95f, 1.33f, Quaternion.Euler(0f, 0f, 2f));
            k = Put(-111.1f, r.yMin + th * 0.5f); // way in: the glass door stands open
            k.Box(_dark, new Vector3(0f, 2.95f, 0f), new Vector3(2.7f, 0.3f, 0.5f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_dark, new Vector3(s * 1.24f, 1.4f, 0f), new Vector3(0.12f, 2.8f, 0.5f), 0.02f);
            k = Put(-101.9f, r.yMin + th * 0.5f); // frame of the store's steel door
            k.Box(_dark, new Vector3(0f, 3.08f, 0f), new Vector3(2.4f, 0.5f, 0.84f), 0.04f);
            k.Box(_hazard, new Vector3(0f, 3.08f, -0.43f), new Vector3(2.2f, 0.28f, 0.02f), 0f);
            k.Ball(_tail, new Vector3(0f, 3.42f, -0.1f), new Vector3(0.28f, 0.2f, 0.28f), 10);

            // Shop: desk, shelves, freezer glow
            CheckoutDesk(Put(-107.5f, 9.8f, 0f, 0.58f));
            Solid(new Vector3(-107.5f, 0.58f, 9.8f), new Vector3(3.2f, 1.16f, 1.4f), "Street_Solid");
            StoreShelf(Put(-110f, r.yMax - 1.28f, 0f, 1f));
            Solid(new Vector3(-110f, 1f, r.yMax - 1.28f), new Vector3(7f, 2f, 1.1f), "Street_Solid");
            k = Put(-107f, r.yMax - 0.72f);
            Window(k, new Vector3(-7.3f, 2.3f, 0f), 1f, 1.1f, _winWarm);
            k.Picture(_posters[2], new Vector3(1.2f, 1.9f, -0.03f), 0.8f, 1.12f);

            // Store: oil on the shelf, tyres, tools on the wall
            k = Put(-98.96f, 9.9f, 90f);
            for (int l = 0; l < 3; l++)
            {
                float y = 0.75f + l * 0.62f;
                k.Box(_woodDark, new Vector3(0f, y, -0.2f), new Vector3(3.6f, 0.06f, 0.42f), 0.01f);
                for (int i = 0; i < 9; i++)
                    if ((i + l) % 4 != 3) k.Cyl(Pick(_red, _amber, _teal, _cream), new Vector3(-1.6f + i * 0.4f, y + 0.03f, -0.2f), new Vector3(-1.6f + i * 0.4f, y + 0.34f, -0.2f), 0.12f, i % 3 == 0 ? 0.07f : -1f, 10);
            }
            foreach (float x in new[] { -1.7f, 0f, 1.7f }) k.Box(_dark, new Vector3(x, 1.1f, -0.2f), new Vector3(0.06f, 2.2f, 0.4f), 0.01f);
            k = Put(-102.6f, r.yMax - 0.72f);
            k.Box(_woodLight, new Vector3(0f, 2.2f, -0.03f), new Vector3(2.8f, 1.1f, 0.05f), 0.01f);
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _steel : _red, new Vector3(-1.1f + i * 0.44f, 2.2f + i % 3 * 0.05f, -0.08f), new Vector3(0.07f, 0.6f - i % 3 * 0.12f, 0.05f), 0.015f, Quaternion.Euler(0f, 0f, i * 7f - 16f));
            Tyres(-104.1f, 9.6f, 3);
            Block(-104.1f, 9.6f, 1.1f, 1f, 1.1f);

            // Lamps on a cable from wall to wall, as in the diner
            Vector3 a = new Vector3(r.xMin + 0.35f, 4.35f, 10f), b = new Vector3(r.xMax - 0.35f, 4.35f, 10f), l1 = new Vector3(-110.4f, 3.75f, 10f), l2 = new Vector3(-101.7f, 3.75f, 10f);
            foreach (Vector3 end in new[] { a, b }) K(end).Cyl(_dark, new Vector3(end.x, h, end.z), end, 0.045f, -1f, 7);
            Wire(a, l1 + Vector3.up * 0.55f, 0.05f);
            Wire(l1 + Vector3.up * 0.55f, l2 + Vector3.up * 0.55f, 0.1f);
            Wire(l2 + Vector3.up * 0.55f, b, 0.05f);
            HangingLantern(l1);
            HangingLantern(l2);
            Neon("Station", new Vector3(-106.6f, 4.3f, r.yMin + 0.6f), 5.6f, 1.4f, 1.5f, h, Palette.LanternAmber, 7f, 11f);

            // East side: cold drinks, motorbikes, rubbish
            VendingMachine(Put(-96.9f, 10f, 0f, 1.2f), _sea);
            Block(-96.9f, 10f, 1.6f, 2.4f, 1.4f);
            PointLight("Glow_Vending", new Vector3(-96.9f, 1.4f, 8.2f), Palette.CatnipPurple, 5f, 7f);
            Dumpster(Put(-94.2f, 11.6f, 6f), _olive);
            Block(-94.2f, 11.6f, 2.4f, 1.3f, 1.5f, 6f);
            foreach (var (x, z, yaw, paint) in new[] { (-93.2f, 7.4f, 72f, _green), (-93.4f, 8.8f, 84f, _red) })
            {
                Motorbike(new Vector3(x, 0.04f, z), yaw, paint);
                Block(x, z, 0.7f, 1.1f, 1.9f, yaw);
            }
            foreach (float x in new[] { -117.2f, -113.6f }) Pot(x, r.yMin - 0.7f);
        }

        /// <summary>Steel door of the store, 2.2 m wide, origin in its middle.</summary>
        private static void StoreDoor(PropKit k)
        {
            k.Box(_dark, Vector3.zero, new Vector3(2.2f, 2.8f, 0.2f), 0.03f);
            foreach (float f in new[] { -1f, 1f })
            {
                for (int i = 0; i < 7; i++) k.Box(_gas, new Vector3(-0.9f + i * 0.3f, 0.1f, f * 0.11f), new Vector3(0.27f, 2.3f, 0.05f), 0.02f);
                foreach (float y in new[] { -0.55f, 0.85f }) k.Box(_steel, new Vector3(0f, y, f * 0.14f), new Vector3(2.1f, 0.12f, 0.05f), 0.02f);
                k.Box(_hazard, new Vector3(0f, -1.22f, f * 0.115f), new Vector3(2.1f, 0.24f, 0.03f), 0f);
                k.Box(_brass, new Vector3(-0.72f, 0.12f, f * 0.17f), new Vector3(0.26f, 0.3f, 0.1f), 0.03f); // padlock
                k.Ring(_steel, new Vector3(-0.72f, 0.3f, f * 0.17f), Vector3.forward, 0.09f, 0.022f, 14);
                k.Box(_void, new Vector3(-0.72f, 0.1f, f * 0.222f), new Vector3(0.04f, 0.09f, 0.01f), 0f);
            }
        }

        // ------------------------------------------------------------------ bus yard

        private static void BuildBusYard()
        {
            Coach(Put(-117.3f, -19.9f, 180f));
            Block(-117.3f, -19.9f, 2.6f, 3f, 10f);
            Truck(Put(-110.2f, -20.2f, 184f));
            Block(-110.2f, -20.2f, 2.86f, 3f, 9f, 184f);
            BusStop(Put(-104.2f, -20f));
            Solid(new Vector3(-105.3f, 1.35f, -20f), new Vector3(0.24f, 2.7f, 5.2f), "Street_Solid");
            Solid(new Vector3(-104.72f, 0.33f, -20f), new Vector3(0.6f, 0.66f, 3.6f), "Street_Solid"); // the key lies on the bench
            for (int i = 0; i < 4; i++) Mark(_zebra, new[] { -119.6f, -115.1f, -112.5f, -107.8f }[i], -20f, 9f, 0.16f, 90f, 0.008f);
            Mark(_stencilP, -113.8f, -23.2f, 1.3f, 1.7f, 0f, 0.009f);
            Mark(_stencilP, -100.6f, -23.2f, 1.3f, 1.7f, 0f, 0.009f);

            // Sign on two posts: people walk in below it
            Neon("BusYard", new Vector3(-113.6f, 4.5f, -13.7f), 5.2f, 1.3f, 1.4f, 0f, Palette.ArmorBlue, 7f, 11f, true);
            foreach (float s in new[] { -1f, 1f }) Block(-113.6f + s * 1.872f, -13.58f, 0.24f, 3f, 0.24f);

            Bench(-101.4f, -24.2f, 180f);
            Handcart(Put(-92.6f, -23.4f, 64f));
            Block(-92.6f, -23.4f, 1.4f, 0.9f, 2.4f, 64f);
            Pot(-102.6f, -16.6f);
            Luggage(-102.7f, -22.6f);
        }

        /// <summary>Old long-distance coach with its front towards +Z and a load on the roof.</summary>
        internal static void Coach(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.5f, 0f), new Vector3(2.36f, 0.3f, 9.7f), 0.04f);
            k.Box(_teal, new Vector3(0f, 1.02f, 0f), new Vector3(2.5f, 0.9f, 10f), 0.16f);
            k.Box(_cream, new Vector3(0f, 1.5f, 0f), new Vector3(2.54f, 0.16f, 9.96f), 0.05f);
            k.Box(_carGlass, new Vector3(0f, 1.98f, -0.05f), new Vector3(2.36f, 0.84f, 9.6f), 0.14f);
            k.Box(_cream, new Vector3(0f, 2.54f, -0.1f), new Vector3(2.48f, 0.32f, 9.7f), 0.14f);
            for (int s = -1; s <= 1; s += 2)
            {
                for (int i = 0; i < 7; i++) k.Box(_cream, new Vector3(s * 1.17f, 1.98f, -4.5f + i * 1.42f), new Vector3(0.12f, 0.86f, 0.16f), 0.02f);
                k.Box(_red, new Vector3(s * 1.255f, 0.98f, 0f), new Vector3(0.02f, 0.18f, 9.6f), 0f);
                for (int i = 0; i < 3; i++) k.Box(_dark, new Vector3(s * 1.255f, 0.72f, -0.9f + i * 1.3f), new Vector3(0.02f, 0.34f, 1.1f), 0f); // luggage flaps
                k.Cyl(_bulb, new Vector3(s * 0.92f, 0.95f, 4.97f), new Vector3(s * 0.92f, 0.95f, 5.04f), 0.17f, -1f, 14);
                k.Ring(_steel, new Vector3(s * 0.92f, 0.95f, 5.03f), Vector3.forward, 0.18f, 0.025f, 16);
                k.Box(_tail, new Vector3(s * 1.0f, 1.1f, -5.0f), new Vector3(0.24f, 0.34f, 0.05f), 0.02f);
                k.Box(_dark, new Vector3(s * 1.38f, 2.0f, 4.75f), new Vector3(0.18f, 0.34f, 0.08f), 0.03f);
                k.Cyl(_dark, new Vector3(s * 1.15f, 2.3f, 4.7f), new Vector3(s * 1.38f, 2.16f, 4.75f), 0.02f, -1f, 6);
                foreach (float z in new[] { 3.2f, -2.9f }) Wheel(k, new Vector3(s * 1.12f, s > 0 && z > 0f ? 0.42f : 0.5f, z), 0.5f, 0.34f); // one tyre is flat
                k.Cyl(_steel, new Vector3(s * 0.95f, 2.86f, -4.2f), new Vector3(s * 0.95f, 2.86f, 2.6f), 0.025f, -1f, 6);
            }
            k.Box(_dark, new Vector3(0f, 1.98f, 4.76f), new Vector3(0.07f, 0.8f, 0.06f), 0.01f);
            k.Box(_dark, new Vector3(0f, 1.0f, 5.01f), new Vector3(1.3f, 0.36f, 0.04f), 0.02f);
            for (int i = 0; i < 4; i++) k.Box(_steel, new Vector3(0f, 0.88f + i * 0.08f, 5.035f), new Vector3(1.2f, 0.025f, 0.02f), 0f);
            for (int e = -1; e <= 1; e += 2) k.Box(_steel, new Vector3(0f, 0.55f, e * 5.05f), new Vector3(2.44f, 0.2f, 0.16f), 0.05f);
            k.Box(_paper, new Vector3(0f, 0.6f, 5.14f), new Vector3(0.5f, 0.14f, 0.02f), 0f);
            Quaternion tilt = Quaternion.Euler(32f, 180f, 0f); // over the windscreen, tipped up to the camera
            var sign = new Vector3(0f, 2.86f, 4.62f);
            k.Box(_dark, sign + tilt * new Vector3(0f, 0f, 0.05f), new Vector3(2.36f, 0.56f, 0.08f), 0.02f, tilt);
            k.Picture(_boardCoach, sign, 2.24f, 0.467f, tilt);

            foreach (float z in new[] { -4.1f, -2.4f, -0.7f, 1f, 2.5f }) k.Cyl(_steel, new Vector3(-0.98f, 2.84f, z), new Vector3(0.98f, 2.84f, z), 0.022f, -1f, 6);
            k.Box(_fabricRust, new Vector3(-0.35f, 3.03f, -3.2f), new Vector3(1.0f, 0.36f, 1.3f), 0.13f, Quaternion.Euler(0f, 7f, 0f));
            k.Box(_woodDark, new Vector3(0.52f, 3.02f, -2.9f), new Vector3(0.62f, 0.34f, 0.9f), 0.04f, Quaternion.Euler(0f, -6f, 0f));
            k.Box(_fabricSage, new Vector3(0.2f, 3.02f, -1.3f), new Vector3(1.3f, 0.34f, 0.8f), 0.13f, Quaternion.Euler(0f, -10f, 0f));
            CrateAt(k, new Vector3(-0.4f, 2.86f, 0.2f), 0.66f);
            k.Ring(_rubber, new Vector3(0.35f, 2.98f, 1.5f), Vector3.up, 0.38f, 0.15f, 18);
            k.Picture(_rustStain, new Vector3(0.3f, 2.706f, 3.4f), 1.4f, 1.6f, Quaternion.Euler(90f, 30f, 0f));
            k.Picture(_leaves, new Vector3(-0.4f, 2.708f, 3.3f), 1.5f, 1.5f, Quaternion.Euler(90f, 110f, 0f));
        }

        internal static void Luggage(float x, float z, float yaw = 14f)
        {
            PropKit k = Put(x, z, yaw, 0.04f);
            k.Box(_fabricRust, new Vector3(0f, 0.24f, 0f), new Vector3(0.7f, 0.46f, 0.34f), 0.06f);
            k.Box(_woodDark, new Vector3(0.05f, 0.58f, 0f), new Vector3(0.56f, 0.2f, 0.32f), 0.04f, Quaternion.Euler(0f, 9f, 0f));
            k.Box(_fabricBlue, new Vector3(0.62f, 0.2f, 0.12f), new Vector3(0.42f, 0.4f, 0.4f), 0.12f, Quaternion.Euler(0f, 24f, 0f));
            foreach (float s in new[] { -0.2f, 0.2f }) k.Box(_brass, new Vector3(s, 0.26f, -0.175f), new Vector3(0.07f, 0.1f, 0.02f), 0.01f);
        }

        // ------------------------------------------------------------------ south yard with the ticket office

        private static void BuildSouthYard()
        {
            Truck(Put(-115.4f, -41.7f, 90f));
            Block(-115.4f, -41.7f, 2.86f, 3f, 9f, 90f);
            GuardBooth(Put(-95.2f, -40.1f, 0f, 1.4f));
            Block(-95.2f, -40.1f, 4.2f, 2.8f, 4.2f);
            Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
            PropKit k = Put(-95.2f, -42.5f);
            k.Box(_woodDark, new Vector3(0f, 3.5f, 0f), new Vector3(3.36f, 0.74f, 0.08f), 0.02f, tilt);
            k.Picture(_boardTickets, new Vector3(0f, 3.5f, 0f) + tilt * new Vector3(0f, 0f, -0.045f), 3.2f, 0.667f, tilt);
            foreach (float s in new[] { -1.3f, 1.3f }) k.Cyl(_dark, new Vector3(s, 2.9f, 0.2f), new Vector3(s, 3.5f, 0.06f), 0.04f, -1f, 7);
            Car(Put(-104.8f, -41.6f, 82f), _rose, true);
            Block(-104.8f, -41.6f, 2.4f, 1.5f, 4.8f, 82f);
            Tyres(-109.6f, -43f, 4);
            Tyres(-108.7f, -42.8f, 2);
            Block(-109.2f, -42.9f, 1.9f, 1.4f, 1.1f);
            Drums((-91.4f, -41.7f), (-90.6f, -41.1f), (-91.5f, -40.7f));
            Block(-91.1f, -41.2f, 1.8f, 1f, 1.9f);
            Dumpster(Put(-120.3f, -38.6f, 90f), _rustPaint);
            Block(-120.3f, -38.6f, 2.4f, 1.3f, 1.5f, 90f);
            Bench(-101.4f, -37.4f, 180f);
            Planter(-91.2f, -38.6f);
            Tree(-91.2f, -38.6f, 0.86f, 0.5f);
            for (int i = 0; i < 4; i++) Mark(_zebra, new[] { -120.6f, -110.2f, -107.6f, -102f }[i], -40f, 7f, 0.16f, 90f, 0.008f);
        }

        // ------------------------------------------------------------------ walls, lamps, wires

        private static void BuildStationWalls()
        {
            // Closed shops along the north street
            FrontWall(-115.2f, NorthFace, 10.4f, 1);
            FrontWall(-98.2f, NorthFace, 10.4f, 0);
            AirConditioner(Put(-119.9f, NorthFace), new Vector3(0f, 3.5f, -0.35f));
            Window(Put(-106.8f, NorthFace), new Vector3(0f, 2.5f, 0f), 1.5f, 1.5f, _winCat);
            Window(Put(-104.4f, NorthFace), new Vector3(0f, 2.5f, 0f), 1.5f, 1.5f, _winWarm);
            AirConditioner(Put(-109.1f, NorthFace), new Vector3(0f, 3.3f, -0.35f));
            Planter(-108.6f, 23.9f);
            Tree(-108.6f, 23.9f, 0.86f, 0.5f);
            Planter(-92.4f, 23.9f);
            foreach (float z in new[] { -13.4f, 5f })
            {
                Planter(-90.1f, z);
                Tree(-90.1f, z, 0.86f, 0.5f);
            }
            // The two long sides, as on the other walls of the quarter
            for (int i = 0; i < 7; i++)
            {
                float z = -40f + i * 9.6f;
                if (!OnStreet(z, HemChoCuLayout.StreetSouth) && !OnStreet(z, HemChoCuLayout.StreetNorth)) WallLife(Put(RoadEnd, z, -90f), i);
                z += 4f;
                if (z > -23f && z < 11f) WallLife(Put(OldWallFace, z, 90f), i + 1);
            }
        }

        internal static void WallLife(PropKit k, int i)
        {
            if (i % 3 == 0) k.Picture(_posters[i / 3 % 3], new Vector3(0f, 2f, -0.12f), 1.1f, 1.55f, Quaternion.Euler(0f, 0f, 2f));
            else if (i % 3 == 1) AirConditioner(k, new Vector3(0f, 2.9f, -0.35f));
            else Window(k, new Vector3(0f, 2.5f, 0f), 1.5f, 1.5f, i % 2 == 0 ? _winWarm : _winCat);
        }

        private static void BuildStationPower()
        {
            var a = new Vector3(-90.6f, 0f, 22.6f);
            var b = new Vector3(-105.6f, 0f, 23.6f);
            var c = new Vector3(-121f, 0f, 22.4f);
            var d = new Vector3(-121f, 0f, -1.4f);
            var e = new Vector3(-121f, 0f, -26.4f);
            foreach (var (p, yaw) in new[] { (a, 90f), (b, 90f), (c, 45f), (d, 0f), (e, 0f) }) PowerPole(p.x, p.z, -1f, yaw);
            PowerWires(a, 90f, b, 90f);
            PowerWires(b, 90f, c, 45f);
            PowerWires(c, 45f, d, 0f);
            PowerWires(d, 0f, e, 0f);
            Wire(a + Vector3.up * 6.6f, new Vector3(-72.5f, 4f, 45.6f), 1f);  // on to the garage and the diner
            Wire(a + Vector3.up * 6.6f, new Vector3(-69f, 3.6f, 2f), 0.9f);
            Wire(b + Vector3.up * 6.6f, new Vector3(-104f, 3.6f, 13.2f), 0.5f);

            ArmLantern(b, new Vector3(-105.6f, 4.3f, 20.9f));
            ArmLantern(d, new Vector3(-118.6f, 4.3f, -1.4f));
            ArmLantern(e, new Vector3(-118.7f, 4.3f, -27.4f));
            foreach (var (foot, lamp) in new[] { (new Vector3(-94.2f, 0f, -24.6f), new Vector3(-95.6f, 4.3f, -26.2f)), (new Vector3(-101f, 0f, -41.4f), new Vector3(-100.4f, 4.2f, -39.4f)) })
            {
                LampPost(foot, lamp);
            }
        }

        /// <summary>Street lamp on a post of its own. Both points are in the world; the foot stands on the floor of <see cref="_base"/>.</summary>
        internal static void LampPost(Vector3 foot, Vector3 lamp)
        {
            PropKit k = K(foot).At(foot, Quaternion.identity);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, lamp.y + 0.55f - foot.y, 0f), 0.095f, 0.065f, 12);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.36f, 0f), 0.24f, 0.13f, 14);
            k.Cyl(_wall, Vector3.zero, new Vector3(0f, 0.1f, 0f), 0.36f, -1f, 16);
            Block(foot.x, foot.z, 0.2f, 4f, 0.2f);
            ArmLantern(foot, lamp);
        }

        internal static void ArmLantern(Vector3 pole, Vector3 lamp)
        {
            K(pole).Cyl(_dark, new Vector3(pole.x, lamp.y + 0.55f, pole.z), lamp + Vector3.up * 0.55f, 0.045f, -1f, 7);
            HangingLantern(lamp);
            var main = Particles("Moths", lamp + Vector3.down * 0.1f, Vector3.one * 0.9f, 2.4f, 3.2f, 0.12f, new Vector2(0.05f, 0.09f), Palette.HeroCream, 1f, 1.1f).main;
            main.maxParticles = 12;
        }

        /// <summary>The street lamp of the quarter. Night and rain look for its name to make it stronger.</summary>
        /// <param name="below">Shines downwards only, or it would show through the tin above it.</param>
        internal static void HangingLantern(Vector3 p, bool below = false)
        {
            LampShade(K(p).At(p, Quaternion.identity), false);
            if (below) SpotLight("Lantern", p, Palette.LanternAmber, 17f, 18.5f, 158f, false);
            else PointLight("Lantern", p, Palette.LanternAmber, 17f, 18.5f);
        }

        // ------------------------------------------------------------------ houses around the station

        private static void BuildStationNeighbours()
        {
            HouseRow(-124f, -89.6f, 33f, 11f, 6f, 10f);
            HouseRow(-124f, -113.6f, 45f, 11f, 7f, 12f);
            HouseRow(-124f, -89.6f, -51.8f, 11f, 4.5f, 6f);
        }

        /// <summary>Houses wall to wall between two points, all at one depth.</summary>
        internal static void HouseRow(float from, float to, float z, float depth, float low, float high)
        {
            for (float x = from; x < to - 3f;)
            {
                float w = Mathf.Min(Rand(5f, 7.6f), to - x);
                if (to - x - w < 3f) w = to - x;
                House(x + w * 0.5f, z, w - 0.25f, depth, Rand(low, high));
                x += w;
            }
        }

        // ------------------------------------------------------------------ small things

        internal static void Drums(params (float x, float z)[] spots)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                var p = new Vector3(spots[i].x, _base + 0.03f, spots[i].z);
                Drum(K(p), p, i % 2 == 0 ? _teal : _rust);
            }
        }

        internal static void Tyres(float x, float z, int high)
        {
            PropKit k = Put(x, z, 0f, 0.03f);
            for (int i = 0; i < high; i++) k.Ring(_rubber, new Vector3(Rand(-0.06f, 0.06f), 0.18f + i * 0.34f, Rand(-0.06f, 0.06f)), Vector3.up, 0.4f, 0.18f, 18);
        }

        internal static void Pallets(float x, float z, float yaw)
        {
            Pallet(Put(x, z, yaw, 0.03f), 0f, 2f, 1);
            PropKit k = Put(x, z, yaw, 0.23f);
            CrateAt(k, new Vector3(-0.45f, 0f, 0.3f), 0.95f);
            CrateAt(k, new Vector3(0.5f, 0f, -0.2f), 0.8f);
            CrateAt(k, new Vector3(-0.35f, 0.95f, 0.25f), 0.7f);
            Block(x, z, 2.1f, 1.6f, 2.1f, yaw);
        }

        /// <summary>Clay pot with a bush.</summary>
        internal static void Pot(float x, float z)
        {
            PropKit k = Put(x, z, x * 40f, 0.04f);
            k.Cyl(_rustPaint, Vector3.zero, new Vector3(0f, 0.5f, 0f), 0.28f, 0.38f, 16);
            k.Ring(_rustPaint, new Vector3(0f, 0.5f, 0f), Vector3.up, 0.37f, 0.04f, 18);
            for (int i = 0; i < 6; i++) k.Ball(i % 3 == 2 ? _leafWarm : _leaf, new Vector3(Mathf.Cos(i * 1.1f) * 0.22f, 0.72f + i % 2 * 0.2f, Mathf.Sin(i * 1.1f) * 0.22f), new Vector3(0.5f, 0.46f, 0.5f), 8);
            Block(x, z, 0.7f, 0.9f, 0.7f);
        }
    }
}
#endif
