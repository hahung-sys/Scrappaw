#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The streets west and north of the old town: Phố Ga and Phố Mèo Vàng run on to the west, Phố Bắc and two lanes lead up.
    public static partial class BenSatBuilder
    {
        private static void BuildFarStreets()
        {
            const float far = BenSatLayout.StreetFar, west = BenSatLayout.WestLane, pass = BenSatLayout.Passage;
            for (float x = -132f; x < -68f; x += 6f)
                foreach (float z in new[] { South, North }) Mark(_lane, x, z, 3f, 0.2f, 0f);
            for (float x = -132f; x < 130f; x += 6f)
                if (Mathf.Abs(x - west) > 7f && Mathf.Abs(x - pass) > 6f && Mathf.Abs(x - BenSatLayout.Spur) > 3f) Mark(_lane, x, far, 3f, 0.2f, 0f);
            for (float z = 12f; z < 134f; z += 6f)
            {
                if (Mathf.Abs(z - far) < 8f) continue;
                Mark(_lane, west, z, 3f, 0.2f, 90f);
                Mark(_lane, pass, z, 3f, 0.2f, 90f);
            }
            foreach (var (x, z) in new[] { (west, 41.6f), (west, 59.4f), (pass, 41.6f), (pass, 59.4f) })
                for (int i = 0; i < 6; i++) Mark(_zebra, x - 4f + i * 1.6f, z, 2.6f, 0.8f, 90f);
            for (int i = 0; i < 5; i++) // hazard paint where the spur crosses
                foreach (float s in new[] { -2.4f, 2.4f }) Mark(_zebra, BenSatLayout.Spur + s, far - 4.4f + i * 2.2f, 1.3f, 0.3f, 90f);
            Mark(_stencilSlow, -52f, 47f, 3.4f, 2f, 0f);
            Mark(_stencilSlow, 46f, 63f, 3f, 2f, 0f);

            // Wrecks and road blocks
            Parked(-120f, -57.4f, 91f, _sea, true);
            Parked(-84f, -66.6f, -88f, _cream);
            ParkedVan(-74f, -57.2f, 88f, _rustPaint);
            Parked(-112f, -10.6f, 90f, _olive);
            Parked(-82.6f, -21.4f, 86f, _rose, true);
            ParkedTruck(-126f, -20f, 92f);
            Parked(-116f, 54.8f, 92f, _black);
            ParkedVan(-76f, 45.2f, 89f, _teal);
            Parked(-38f, 55f, 86f, _amber, true);
            Parked(-11.6f, 45.8f, -91f, _green);
            ParkedTruck(18f, 54.8f, 88f);
            Parked(62.4f, 46f, 94f, _red);
            Parked(74f, 54.6f, 71f, _cream, true);
            ParkedVan(102f, 45.8f, 90f, _olive);
            Parked(125.6f, 54.6f, 88f, _sea);
            Parked(-64.4f, 22f, 1f, _amber);
            ParkedVan(-55.6f, 72f, 183f, _cream);
            Parked(-64.2f, 90f, -3f, _rustPaint, true);
            Parked(-56f, 114f, 176f, _teal);
            Parked(39.4f, 72f, 2f, _olive);
            Parked(46.8f, 92f, 178f, _black, true);
            ParkedVan(39.6f, 120f, 4f, _sea);
            foreach (var (x, z, yaw) in new[] { (-102.4f, -58.6f, 82f), (-90f, -13f, 96f), (-97f, 47f, 84f), (-64.6f, 54f, 6f), (-4f, 50f, 78f), (34f, 46.6f, 100f), (64f, 51f, 88f), (96f, 53f, 70f), (-61f, 104f, 8f), (43f, 82f, -5f), (41f, 110f, 14f) }) Barrier(x, z, yaw);
            foreach (var (x, z, yaw) in new[] { (-100.4f, -65f, 88f), (-56f, 56f, 4f), (-55.6f, 100f, 5f), (47f, 104f, 86f), (14f, 45f, 6f) }) Sack(x, z, yaw);
            Pallets(-132f, -58f, 4f);
            Pallets(-34f, 46f, 12f);
            Pallets(88.4f, 56f, -7f);
            Barrels(-108f, 45.6f);
            Barrels(-70f, -12f);
            Barrels(46f, 34f);
            TyrePile(4f, 55.8f, 3);
            TyrePile(-65.6f, 116f, 4);
            Bin(-131.6f, 45f, 90f, _olive);
            Bin(33.4f, 56.8f, 0f, _green);
            Bin(-65.4f, 40f, 90f, _rustPaint);
            Handcarts((-90f, -66f, 60f), (-20f, 56f, 95f), (110f, 46.6f, 40f), (47f, 124f, 14f));
            ScrapHeap(-61f, 132f, 2.2f);
            Block(-61f, 132f, 3.1f, 0.9f, 3f);
            Parked(43f, 133f, 86f, _rose, true);

            // Poles and wires, lamps on every other one
            Poles(false, -68.6f, 1f, -132f, -108.6f, -92f, -74f);
            Poles(false, -22.8f, 1f, -132f, -106f, -84f, -69f);
            Poles(false, 57f, -1f, -130f, -106f, -84f, -69f, -50f, -26f, -2f, 22f, 37f, 52f, 84f, 98f, 111f);
            Poles(true, -54.2f, 1f, 12f, 36f, 62f, 86f, 108f, 130f);
            Poles(true, 47.1f, 1f, 12f, 40f, 62f, 86f, 112f, 132f);
            Lamp(-64f, 8.8f, -62.4f, 8.8f);
            Lamp(37f, 44f, 38.4f, 45f);
            Lamp(-96f, 43.8f, -96f, 45.6f);
            Lamp(70f, 43.8f, 70f, 45.6f);
            foreach (var (x, z) in new[] { (-118f, -23.8f), (-94f, -23.8f), (-118f, -7.4f), (-94f, -7.4f), (-18f, 43.6f), (8f, 43.6f), (30f, 57.6f), (-46f, 57.6f), (56f, 43.8f), (90f, 43.8f) }) TreeBox(x, z);

            WaySign(-53.4f, 44.6f, _toPower);
            WaySign(-70f, -54.6f, _toQuarry);
            WaySign(37.6f, 40f, _toWorks);
            for (int i = 0; i < 60; i++)
            {
                bool side = i % 5 > 2;
                float x = side ? (i % 2 == 0 ? west : pass) + Rand(-4f, 4f) : Rand(-134f, 128f), z = side ? Rand(10f, 134f) : i % 5 == 0 && x < -68f ? South + Rand(-4f, 4f) : far + Rand(-5f, 5f), size = Rand(1.6f, 3.6f);
                Mark(i % 3 == 0 ? _wetPatch : i % 3 == 1 ? _stain : _leaves, x, z, size, size * Rand(0.6f, 1f), Rand(0f, 180f), 0.003f + i % 5 * 0.001f);
            }
            foreach (var (x, z) in new[] { (-110f, -61f), (-90f, -17f), (-80f, 53f), (-30f, 47f), (20f, 49f), (66f, 47f), (-58f, 80f), (45f, 96f) }) DrainGrate(x, z);
            foreach (var (x, z, a, b) in new[] { (-104f, -62f, 5f, 3f), (-60f, 66f, 3f, 5f), (30f, 52f, 6f, 3f), (43f, 116f, 3f, 6f), (-122f, 50f, 5f, 3f) }) Mark(_patch, x, z, a, b, 0f, -0.002f);
        }

        /// <summary>Power line along a street, every other pole with a lamp over the road. Side 1: the road lies north of it, or west of a line that runs north.</summary>
        private static void Poles(bool north, float line, float side, params float[] spots)
        {
            float yaw = north ? 0f : 90f;
            Vector3 At(float a) => north ? new Vector3(line, 0f, a) : new Vector3(a, 0f, line);
            Vector3 over = (north ? Vector3.left : Vector3.forward) * side * 2.6f;
            for (int i = 0; i < spots.Length; i++)
            {
                Vector3 p = At(spots[i]);
                PowerPole(p.x, p.z, side, yaw);
                if (i > 0) PowerWires(At(spots[i - 1]), yaw, p, yaw);
                if (i % 2 == 0) ArmLantern(p, p + over + Vector3.up * 4.3f);
            }
        }
    }
}
#endif
