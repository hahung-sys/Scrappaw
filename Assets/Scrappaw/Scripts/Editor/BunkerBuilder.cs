#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    /// <summary>
    /// Builds the home base: an old pumping station under the market that the cats turned into a home.
    /// North wall (facing the camera): gun shop, manhole ladder, blast door, workshop. West: stash. East: kitchen.
    /// South: beds, catnip garden, shooting range, gym. The middle is the living room where the game starts.
    /// </summary>
    public static partial class BunkerBuilder
    {
        private const string MeshPath = "Assets/Scrappaw/Models/Bunker_Meshes.asset";
        private const string VolumePath = "Assets/Scrappaw/Settings/Bunker_Volume.asset";

        private const float North = -64.7f, South = -87f, West = -19.8f, East = 19.8f;

        internal const float WestDoorSouth = -82.9f, WestDoorNorth = -79.1f;
        internal const float EastDoorSouth = -81.05f, EastDoorNorth = -77.95f;
        private const float WingEdge = 32f, SewerDivide = -75.8f;

        public static void Build(Transform mapRoot, Light sun, GameObject doorBlockers)
        {
            LoadMaterials();
            Directory.CreateDirectory("Assets/Scrappaw/Models");
            AssetDatabase.DeleteAsset(MeshPath);
            _meshes = new Mesh { name = "Bunker_Meshes" };
            AssetDatabase.CreateAsset(_meshes, MeshPath);

            _solid = new GameObject("Bunker_Colliders").transform; // stays on during raids
            _solid.SetParent(mapRoot, false);
            var hub = new GameObject("Bunker_Home").transform;
            _room = new GameObject("Interior").transform;          // switched off during raids
            _room.SetParent(hub, false);

            BuildShell();
            BuildGateSide();
            BuildLadderShaft();
            BuildShop();
            BuildWorkshop();
            BuildPumpCorner();
            BuildStash();
            BuildKitchen();
            BuildLivingRoom();
            BuildTrophyCase(new Vector3(3.9f, 0f, -72.3f));
            BuildGym();
            BuildRange();
            BuildBedsAndGarden();
            BuildLampsAndCables();
            BuildAir();
            BuildVolume();

            var amb = hub.gameObject.AddComponent<BunkerAmbience>();
            amb.interior = _room.gameObject;
            amb.roof = BuildRoof(hub);
            amb.sun = sun;
            amb.probe = RoomProbe(_room, new Vector3(0f, 2.2f, -75.8f), new Vector3(41f, 9f, 25f));
            amb.dripSpot = new Vector3(-6.9f, 0f, -66.6f);
            amb.wings = new GameObject("Wings");
            amb.wings.transform.SetParent(hub, false);
            amb.wingColliders = new GameObject("WingColliders");
            amb.wingColliders.transform.SetParent(hub, false);
            amb.doorBlockers = doorBlockers;

            Transform hall = _room, hallSolids = _solid;
            _room = amb.wings.transform;
            _solid = amb.wingColliders.transform;
            amb.wingProbes = new[] { BuildWing(-1), BuildWing(1) };
            foreach (float x in new[] { -26f, 26f }) SouthCutLight(x);
            amb.wingColliders.SetActive(false); // street placement and the raid NavMesh use the sealed layout
            _room = hall;
            _solid = hallSolids;
            amb.earthCutaway = BuildEarth(hub);
            AssetDatabase.SaveAssets();
        }

        private static ReflectionProbe RoomProbe(Transform parent, Vector3 position, Vector3 size)
        {
            var probeGo = new GameObject("ReflectionProbe");
            probeGo.transform.SetParent(parent, false);
            probeGo.transform.position = position;
            var probe = probeGo.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Realtime;
            probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
            probe.resolution = 128;
            probe.size = size;
            probe.boxProjection = true;
            probe.clearFlags = ReflectionProbeClearFlags.SolidColor;
            probe.backgroundColor = Palette.EarthDark;
            probe.farClipPlane = 45f;
            probe.intensity = 0.8f;
            return probe;
        }

        // ------------------------------------------------------------------ rooms

        private static void BuildShell()
        {
            var k = new PropKit();
            k.Box(_concrete, new Vector3(0f, Floor - 0.05f, -75.9f), new Vector3(39.6f, 0.1f, 22.4f), 0f);
            for (int i = -2; i <= 2; i++) // expansion joints
                k.Box(_joint, new Vector3(i * 6.6f, Floor, -75.9f), new Vector3(0.03f, 0.012f, 22.4f), 0f);
            foreach (float z in new[] { -69.9f, -79.6f })
                k.Box(_joint, new Vector3(0f, Floor, z), new Vector3(39.6f, 0.012f, 0.03f), 0f);

            // North wall, left (brick behind the shop) and right of the blast door
            WallRun(k, new Vector3(West, 0f, North), new Vector3(-9.0f, 0f, North), _brick);
            WallRun(k, new Vector3(-9.0f, 0f, North), new Vector3(-4.6f, 0f, North), _wall);
            WallRun(k, new Vector3(4.6f, 0f, North), new Vector3(East, 0f, North), _wall);
            SharedWallFace(k, -1, West, false);
            SharedWallFace(k, 1, East, false);
            SouthKerb(k, 0f, 40f);

            foreach (float x in new[] { -19.4f, -9.0f, 5.0f, -5.0f, 19.4f }) Pillar(k, new Vector3(x, 0f, North - 0.15f));
            Pillar(k, new Vector3(West + 0.15f, 0f, -72.9f));
            Pillar(k, new Vector3(East - 0.15f, 0f, -72.9f));
            Pillar(k, new Vector3(West + 0.15f, 0f, -86.3f)); // past the lockers
            Pillar(k, new Vector3(East - 0.15f, 0f, -84.65f)); // past the dumbbell rack

            // Water pipes under the ceiling line
            k.Tube(_rust, 0.11f, new Vector3(West + 0.3f, 0.1f, North - 0.35f), new Vector3(West + 0.3f, 3.32f, North - 0.35f), new Vector3(-7.9f, 3.32f, North - 0.35f), new Vector3(-7.9f, 3.9f, North - 0.35f));
            k.Tube(_teal, 0.08f, new Vector3(5.6f, 3.9f, North - 0.3f), new Vector3(5.6f, 3.34f, North - 0.3f), new Vector3(East - 0.3f, 3.34f, North - 0.3f), new Vector3(East - 0.3f, 3.34f, -77.35f), new Vector3(East - 0.3f, 0.1f, -77.35f));
            k.Tube(_rust, 0.06f, new Vector3(West + 0.25f, 3.1f, North - 0.6f), new Vector3(West + 0.25f, 3.1f, -78.85f), new Vector3(West - 0.12f, 3.1f, -78.85f));
            k.Tube(_rust, 0.06f, new Vector3(West - 0.12f, 3.1f, -83.2f), new Vector3(West + 0.25f, 3.1f, -83.2f), new Vector3(West + 0.25f, 3.1f, -85.75f), new Vector3(West + 0.25f, 0.1f, -85.75f));
            for (float x = -17.5f; x < 19f; x += 3.1f)
            {
                if (Mathf.Abs(x) < 8.2f) continue;
                k.Box(_dark, new Vector3(x, 3.33f, North - 0.2f), new Vector3(0.09f, 0.34f, 0.42f), 0.01f);
            }
            Valve(k, new Vector3(-9.0f, 3.32f, North - 0.5f), 0.24f);
            Valve(k, new Vector3(9.1f, 3.34f, North - 0.45f), 0.2f);

            // Stains and wear on the floor
            Decal(k, -6.9f, -67.1f, 4.2f, 3.0f, _water);
            Decal(k, 12.6f, -70.8f, 3.2f, 2.0f, _stain);
            Decal(k, 17.0f, -69.4f, 3.4f, 2.6f, _stain);
            Decal(k, -13.8f, -71.6f, 3.6f, 2.2f, _stain);
            Decal(k, 7.6f, -78.6f, 3.0f, 3.8f, _stain);
            Decal(k, -14.5f, -82.4f, 3.8f, 2.6f, _stain);
            // Worn walkway markings from the door past the map table
            for (int s = -1; s <= 1; s += 2)
            {
                k.Picture(_lane, new Vector3(s * 3.2f, Floor + 0.007f, -69.7f), 3.5f, 0.13f, Quaternion.Euler(90f, 90f, 0f));
                k.Picture(_lane, new Vector3(s * 5.6f, Floor + 0.007f, -71.4f), 4.8f, 0.13f, Quaternion.Euler(90f, 0f, 0f));
            }

            // Odds and ends that fill the walkways' edges
            Cardboard(k, new Vector3(-8.6f, 0f, -72.9f), 0.95f, 24f);
            Cardboard(k, new Vector3(-9.6f, 0f, -73.6f), 0.7f, -12f);
            for (int i = 0; i < 4; i++) // sacks of sand
                k.Box(i % 2 == 0 ? _fabricCream : _fabricSage, new Vector3(7.7f + i % 2 * 0.75f, 0.2f + i / 2 * 0.26f, -83.6f + i % 2 * 0.1f), new Vector3(0.95f, 0.27f, 0.58f), 0.12f, Quaternion.Euler(0f, i * 13f - 15f, 0f));
            Drum(k, new Vector3(7.9f, 0f, -85.7f), _red);
            Drum(k, new Vector3(9.0f, 0f, -85.9f), _teal);
            Drum(k, new Vector3(-6.2f, 0f, -85.6f), _olive);
            k.Ball(_red, new Vector3(-7.9f, 0.2f, -80.6f), Vector3.one * 0.3f, 14);
            k.Ring(_cream, new Vector3(-7.9f, 0.2f, -80.6f), new Vector3(0.3f, 1f, 0.2f), 0.145f, 0.015f, 20);
            Solid(new Vector3(-9.0f, 0.45f, -73.2f), new Vector3(1.9f, 0.9f, 1.5f));
            Solid(new Vector3(8.2f, 0.5f, -84.6f), new Vector3(2.2f, 1f, 3.0f));
            Solid(new Vector3(-6.2f, 0.5f, -85.6f), new Vector3(0.9f, 1f, 0.9f));
            k.Build("Shell", _room, _meshes);
        }

        /// <summary>Tiled lower wall, ledge, upper wall and steel cap between two floor points; faces the room.</summary>
        private static void WallRun(PropKit k, Vector3 a, Vector3 b, Material upper, bool shared = false)
        {
            Vector3 mid = (a + b) * 0.5f;
            float len = Vector3.Distance(a, b);
            k.At(mid, Quaternion.LookRotation(Vector3.Cross(b - a, Vector3.up)));
            k.Box(_tile, new Vector3(0f, 0.65f, 0.02f), new Vector3(len, 1.3f, 0.12f), 0.01f);
            k.Box(_teal, new Vector3(0f, 1.33f, 0f), new Vector3(len, 0.09f, 0.2f), 0.02f);
            k.Box(upper, new Vector3(0f, 2.47f, 0.05f), new Vector3(len, 2.26f, 0.12f), 0.01f);
            // Keep the deep cap on outside walls. Shared walls stay flush at the jambs.
            k.Box(_dark, new Vector3(0f, WallTop + (shared ? 0.08f : 0.03f), shared ? -0.02f : 0.55f),
                new Vector3(shared ? len : len + 0.1f, 0.1f, shared ? 0.24f : 1.5f), 0.03f);
            k.Box(_dark, new Vector3(0f, 0.09f, -0.06f), new Vector3(len, 0.14f, 0.06f), 0.01f);
            k.At(0f, 0f, 0f);
        }

        private static void SharedWallFace(PropKit k, int side, float x, bool facesWing)
        {
            float doorSouth = side < 0 ? WestDoorSouth : EastDoorSouth;
            float doorNorth = side < 0 ? WestDoorNorth : EastDoorNorth;
            Vector3 south = new Vector3(x, 0f, South);
            Vector3 north = new Vector3(x, 0f, North);
            Vector3 jambSouth = new Vector3(x, 0f, doorSouth);
            Vector3 jambNorth = new Vector3(x, 0f, doorNorth);
            bool facesWest = (side < 0) == facesWing;
            WallRun(k, facesWest ? jambSouth : south, facesWest ? south : jambSouth, _wall, shared: true);
            WallRun(k, facesWest ? north : jambNorth, facesWest ? jambNorth : north, _wall, shared: true);
        }

        private static void SouthKerb(PropKit k, float x, float width)
        {
            k.Box(_wall, new Vector3(x, 0.3f, South - 0.2f), new Vector3(width, 0.6f, 0.5f), 0.04f);
            k.Box(_teal, new Vector3(x, 0.62f, South - 0.2f), new Vector3(width, 0.06f, 0.6f), 0.02f);
        }

        private static ReflectionProbe BuildWing(int side)
        {
            bool west = side < 0;
            float x = side * 26f, outer = side * WingEdge, inner = side * 21.2f;
            float hallEdge = side * East;
            float middleZ = (South + North) * 0.5f;
            var k = new PropKit();

            SharedWallFace(k, side, inner, true);
            float doorSouth = west ? WestDoorSouth : EastDoorSouth;
            float doorNorth = west ? WestDoorNorth : EastDoorNorth;
            // Line the exposed ends of the structural wall; the posts at the corners stand out a little further.
            float jambX = (inner + hallEdge) * 0.5f;
            WallRun(k, new Vector3(jambX + 0.7f, 0f, doorSouth + 0.03f),
                new Vector3(jambX - 0.7f, 0f, doorSouth + 0.03f), _wall, shared: true);
            WallRun(k, new Vector3(jambX - 0.7f, 0f, doorNorth - 0.03f),
                new Vector3(jambX + 0.7f, 0f, doorNorth - 0.03f), _wall, shared: true);
            // Steel posts where the wall faces meet the jambs, like the frame of the blast door
            foreach (float z in new[] { doorSouth, doorNorth })
                foreach (float edge in new[] { hallEdge, inner })
                    k.Box(_dark, new Vector3(edge, 1.82f, z), new Vector3(0.2f, 3.64f, 0.2f), 0.03f);
            // The structural wall runs on to z = -88, between the two kerbs
            k.Box(_wall, new Vector3(jambX, 1.82f, South - 0.52f), new Vector3(1.46f, 3.64f, 1.04f), 0.03f);
            foreach (var run in new[] { new Vector2(South - 1.08f, doorSouth), new Vector2(doorNorth, North) })
                k.Box(_dark, new Vector3(jambX, WallTop + 0.12f, (run.x + run.y) * 0.5f),
                    new Vector3(1.52f, 0.12f, run.y - run.x), 0.03f);

            float left = Mathf.Min(outer, inner), right = Mathf.Max(outer, inner);
            WallRun(k, new Vector3(left, 0f, North), new Vector3(right, 0f, North), west ? _brick : _wall);
            Vector3 outerSouth = new Vector3(outer, 0f, South), outerNorth = new Vector3(outer, 0f, North);
            WallRun(k, west ? outerSouth : outerNorth, west ? outerNorth : outerSouth, _wall);
            SouthKerb(k, side * 26f, 12f);

            Solid(new Vector3(x, 1.8f, North + 0.15f), new Vector3(12f, 3.6f, 0.3f), "WingNorthWall");
            Solid(new Vector3(outer + side * 0.15f, 1.8f, middleZ), new Vector3(0.3f, 3.6f, North - South), "WingOuterWall");
            Solid(new Vector3(side * 26f, 1f, South - 0.4f), new Vector3(12f, 2f, 0.8f), "WingSouthKerb");

            Solid(new Vector3((hallEdge + outer) * 0.5f, -0.2f, middleZ),
                new Vector3(WingEdge - East, 0.5f, North - South), "WingFloor");
            float cleanNorth = west ? SewerDivide : North;
            WingFloor(k, _concrete, hallEdge, outer, South, cleanNorth, Floor);
            if (west)
            {
                // The sealed corner has a recessed slab. The collider below it stays level.
                const float sewerFloor = Floor - 0.15f;
                WingFloor(k, _black, hallEdge, outer, SewerDivide, North, sewerFloor);
                SewerPuddle(k, new Vector3(x - 1.8f, sewerFloor, -72f), 1.15f, -8f);
                SewerPuddle(k, new Vector3(x + 2.8f, sewerFloor, -68.3f), 0.55f, 32f);
                var drain = new Vector3(x - 1.15f, sewerFloor + 0.025f, -72.5f);
                k.Cyl(_dark, drain + Vector3.down * 0.025f, drain, 0.74f, -1f, 24);
                k.Ring(_rust, drain, Vector3.up, 0.71f, 0.045f, 24);
                for (int i = -3; i <= 3; i++)
                {
                    float dx = i * 0.17f, half = Mathf.Sqrt(0.63f * 0.63f - dx * dx);
                    k.Box(_steel, drain + Vector3.right * dx, new Vector3(0.05f, 0.024f, half * 2f), 0.005f);
                }
                SewerGrille(k, left, right);
            }
            else
            {
                Decal(k, x + 2.1f, -71.5f, 3.6f, 2.5f, _stain);
                Decal(k, x - 2.2f, -84.6f, 3.2f, 2.2f, _stain);
            }
            Decal(k, x + side * 2.8f, -82.1f, 3.5f, 2.6f, _stain);

            foreach (float z in new[] { North - 0.35f, -74.1f, -83.8f })
                Pillar(k, new Vector3(outer - side * 0.29f, 0f, z));
            k.Tube(west ? _rust : _teal, west ? 0.13f : 0.09f,
                new Vector3(outer - side * 0.4f, 0.14f, -84.7f),
                new Vector3(outer - side * 0.4f, 3.24f, -84.7f),
                new Vector3(outer - side * 0.4f, 3.24f, North - 1f),
                new Vector3(outer - side * 0.4f, west ? 0.13f : 2.6f, North - 1f));
            foreach (float z in new[] { -81.7f, -77.6f, -71f, -67.8f })
                k.Box(_dark, new Vector3(outer - side * 0.26f, 3.24f, z), new Vector3(0.5f, 0.34f, 0.09f), 0.01f);

            WingLamp(k, x, outer, -83.5f, Palette.BulbWarm, west ? 15f : 17f);
            WingLamp(k, x, outer, west ? -78.5f : -76.4f, Palette.BulbWork, west ? 18f : 19f);
            WingLamp(k, west ? x - 1.65f : x, outer, -69.9f, west ? Palette.BulbWarm : Palette.BulbWork, west ? 6f : 17f);
            string name = west ? "WestWing" : "EastWing";
            var geometry = k.Build(name, _room, _meshes);
            BuildWingStations(west);
            return RoomProbe(geometry.transform, new Vector3(x, 2.2f, middleZ), new Vector3(12.4f, 9f, North - South));
        }

        private static void WingFloor(PropKit k, Material material, float a, float b, float rear, float front, float y)
        {
            float x = (a + b) * 0.5f, z = (rear + front) * 0.5f;
            float width = Mathf.Abs(b - a), depth = front - rear;
            k.Box(material, new Vector3(x, y - 0.05f, z), new Vector3(width, 0.1f, depth), 0f);
            k.Box(_joint, new Vector3(x, y, z), new Vector3(0.03f, 0.012f, depth), 0f);
            foreach (float cut in new[] { -69.9f, -79.6f }) // the joints of the hall run on through the doorways
                if (cut > rear && cut < front) k.Box(_joint, new Vector3(x, y, cut), new Vector3(width, 0.012f, 0.03f), 0f);
        }

        private static void SewerPuddle(PropKit k, Vector3 p, float scale, float yaw)
        {
            // A smooth standing pool surrounded by the same translucent seepage used by the ladder.
            Quaternion turn = Quaternion.Euler(90f, yaw, 0f);
            k.Picture(_water, p + Vector3.up * 0.024f, 6.1f * scale, 4.7f * scale, turn);
            k.At(p + Vector3.up * 0.012f, turn);
            var edge = new Vector2[32];
            for (int i = 0; i < edge.Length; i++)
            {
                float angle = i * Mathf.PI * 2f / edge.Length;
                float radius = 1f + Mathf.Sin(angle * 3f) * 0.13f + Mathf.Cos(angle * 5f) * 0.11f;
                edge[i] = new Vector2(1.65f * Mathf.Cos(angle), Mathf.Sin(angle)) * (radius * scale);
            }
            k.Prism(_teal, edge, 0f, 0.008f, 0f);
            k.At(0f, 0f, 0f);
        }

        private static void SewerGrille(PropKit k, float left, float right)
        {
            const float curb = 0.85f, top = 2.65f;
            float x = (left + right) * 0.5f, width = right - left;
            k.Box(_tile, new Vector3(x, curb * 0.5f, SewerDivide), new Vector3(width, curb, 0.35f), 0.02f);
            k.Box(_teal, new Vector3(x, curb, SewerDivide), new Vector3(width, 0.09f, 0.42f), 0.02f);
            for (float bar = left + 0.15f; bar < right; bar += 0.26f)
                k.Box(_steel, new Vector3(bar, (top + curb) * 0.5f, SewerDivide),
                    new Vector3(0.045f, top - curb, 0.055f), 0.008f);
            foreach (float y in new[] { curb + 0.09f, 1.7f, top })
                k.Box(_dark, new Vector3(x, y, SewerDivide), new Vector3(width, 0.09f, 0.12f), 0.02f);
            for (int i = 0; i <= 4; i++)
                k.Box(_dark, new Vector3(Mathf.Lerp(left, right, i / 4f), top * 0.5f, SewerDivide),
                    new Vector3(0.15f, top, 0.24f), 0.02f);
            Solid(new Vector3(x, top * 0.5f, SewerDivide), new Vector3(width + 0.3f, top, 0.42f), "SewerGrille");
        }

        private static void WingLamp(PropKit k, float x, float outer, float z, Color color, float strength)
        {
            var p = new Vector3(x, 3.45f, z);
            HangingLamp(k, p, color, strength, false, 0f);
            Cable(k, new Vector3(outer, 3.9f, z), p + Vector3.up * 0.46f);
            k.Cyl(_dark, new Vector3(outer, WallTop, z), new Vector3(outer, 3.95f, z), 0.05f, -1f, 8);
        }

        private static void Pillar(PropKit k, Vector3 pos)
        {
            k.Box(_wall, pos + new Vector3(0f, 1.85f, 0f), new Vector3(0.75f, 3.7f, 0.75f), 0.05f);
            k.Box(_dark, pos + new Vector3(0f, 0.15f, 0f), new Vector3(0.86f, 0.3f, 0.86f), 0.03f);
            k.Box(_dark, pos + new Vector3(0f, 3.72f, 0f), new Vector3(0.9f, 0.16f, 0.9f), 0.03f);
        }

        private static void BuildGateSide()
        {
            var k = new PropKit();
            k.Box(_tread, new Vector3(0f, Floor + 0.02f, -66.5f), new Vector3(6.4f, 0.06f, 3.0f), 0.02f);
            k.Picture(_hazard, new Vector3(0f, Floor + 0.056f, -67.86f), 6.4f, 0.24f, Quaternion.Euler(90f, 0f, 0f));

            // Blast door: panels, ribs, hinges, centre wheel
            float z = North - 0.02f;
            k.Box(_dark, new Vector3(0f, 1.75f, z + 0.2f), new Vector3(8.0f, 3.5f, 0.3f), 0.03f);
            k.Box(_teal, new Vector3(0f, 1.68f, z), new Vector3(5.7f, 3.3f, 0.22f), 0.06f);
            foreach (float y in new[] { 0.35f, 1.2f, 2.16f, 3.0f }) k.Box(_dark, new Vector3(0f, y, z - 0.13f), new Vector3(5.5f, 0.15f, 0.1f), 0.03f);
            foreach (float x in new[] { -2.65f, -1.35f, 1.35f, 2.65f }) k.Box(_teal, new Vector3(x, 1.68f, z - 0.14f), new Vector3(0.2f, 3.1f, 0.12f), 0.03f);
            for (int i = 0; i < 9; i++)
                foreach (float y in new[] { 0.35f, 3.0f }) k.Ball(_steel, new Vector3(-2.4f + i * 0.6f, y, z - 0.19f), Vector3.one * 0.09f, 8);
            k.Cyl(_steel, new Vector3(0f, 1.68f, z), new Vector3(0f, 1.68f, z - 0.3f), 0.42f, 0.36f, 20);
            k.Ring(_red, new Vector3(0f, 1.68f, z - 0.42f), Vector3.forward, 0.66f, 0.055f, 28);
            k.Cyl(_dark, new Vector3(0f, 1.68f, z - 0.2f), new Vector3(0f, 1.68f, z - 0.46f), 0.12f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 45f) * Vector3.right * 0.66f;
                k.Cyl(_red, new Vector3(0f, 1.68f, z - 0.42f) - d, new Vector3(0f, 1.68f, z - 0.42f) + d, 0.035f, -1f, 8);
            }
            foreach (float y in new[] { 0.8f, 2.55f })
                for (int s = -1; s <= 1; s += 2) k.Cyl(_steel, new Vector3(s * 2.95f, y - 0.25f, z - 0.12f), new Vector3(s * 2.95f, y + 0.25f, z - 0.12f), 0.12f);
            for (int s = -1; s <= 1; s += 2) // striped frame
            {
                k.Box(_dark, new Vector3(s * 3.55f, 1.8f, z - 0.05f), new Vector3(0.62f, 3.6f, 0.5f), 0.04f);
                k.Picture(_hazard, new Vector3(s * 3.55f, 1.0f, z - 0.305f), 0.5f, 1.8f);
            }
            k.Box(_dark, new Vector3(0f, 3.75f, z - 0.05f), new Vector3(9.7f, 0.62f, 0.62f), 0.04f);
            k.Box(_dark, new Vector3(0f, 4.02f, -64f), new Vector3(9.6f, 0.08f, 2.0f), 0.02f);
            k.Build("BlastDoor_Inside", _room, _meshes);

            Sign("Exit", new Vector3(0f, 4.5f, North - 0.3f), 2.6f, 0.65f, 2.2f);
            PointLight("GateLight", new Vector3(0f, 3.4f, -66.2f), Palette.ExtractGreen, 3.2f, 5.5f);
        }

        private static void BuildLadderShaft()
        {
            var k = new PropKit();
            const float x = -6.9f;
            float z = North - 0.45f;
            for (int s = -1; s <= 1; s += 2)
            {
                k.Cyl(_amber, new Vector3(x + s * 0.36f, 0.05f, z), new Vector3(x + s * 0.36f, 4.5f, z), 0.045f, -1f, 8);
                foreach (float y in new[] { 0.7f, 2.0f, 3.3f }) k.Cyl(_dark, new Vector3(x + s * 0.36f, y, z), new Vector3(x + s * 0.36f, y, North), 0.03f, -1f, 6);
            }
            for (int i = 0; i < 13; i++) k.Cyl(_amber, new Vector3(x - 0.36f, 0.3f + i * 0.33f, z), new Vector3(x + 0.36f, 0.3f + i * 0.33f, z), 0.032f, -1f, 8);
            // End of the shaft leading up to the street
            k.Ring(_rust, new Vector3(x, 4.5f, z - 0.35f), Vector3.up, 0.98f, 0.1f, 28);
            k.Ring(_wall, new Vector3(x, 4.72f, z - 0.35f), Vector3.up, 1.05f, 0.17f, 28);
            // Drain grate in the floor
            k.Cyl(_dark, new Vector3(x, Floor - 0.02f, -66.4f), new Vector3(x, Floor + 0.03f, -66.4f), 0.85f, -1f, 28);
            for (int i = -4; i <= 4; i++)
            {
                float half = Mathf.Sqrt(0.75f * 0.75f - i * i * 0.0256f);
                k.Box(_steel, new Vector3(x + i * 0.16f, Floor + 0.04f, -66.4f), new Vector3(0.06f, 0.03f, half * 2f), 0.01f);
            }
            // Muddy boots tray and a towel for whoever comes home
            k.Box(_rubber, new Vector3(-8.35f, Floor + 0.03f, -66.2f), new Vector3(0.8f, 0.06f, 1.2f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_red, new Vector3(-8.35f + s * 0.17f, 0.2f, -66.25f), new Vector3(0.2f, 0.32f, 0.22f), 0.07f);
                k.Box(_red, new Vector3(-8.35f + s * 0.17f, 0.13f, -66.42f), new Vector3(0.2f, 0.16f, 0.36f), 0.07f);
            }
            k.Box(_fabricCream, new Vector3(-5.72f, 1.75f, North - 0.62f), new Vector3(0.06f, 0.95f, 0.5f), 0.03f);
            k.Build("LadderShaft", _room, _meshes);

            var beam = new PropKit();
            for (int i = 0; i < 4; i++)
                beam.Picture(_shaft, new Vector3(x, 2.4f, z - 0.75f), 1.9f, 4.7f, Quaternion.Euler(0f, i * 45f, 0f));
            beam.Build("LightShaft", _room, _meshes, false);
            SpotLight("ShaftLight", new Vector3(x, 6.2f, -66.3f), Palette.ShaftDaylight, 70f, 11f, 42f, false);
        }

        private static void BuildShop()
        {
            var k = new PropKit();
            const float x = -13.6f;
            Counter(k, new Vector3(x, 0f, -69f), 0f, 4.8f, _red);
            // Peg wall full of guns
            k.Box(_woodDark, new Vector3(x, 2.2f, North - 0.16f), new Vector3(6.6f, 1.75f, 0.1f), 0.03f);
            k.Box(_dark, new Vector3(x, 3.1f, North - 0.18f), new Vector3(6.8f, 0.09f, 0.16f), 0.02f);
            k.Box(_dark, new Vector3(x, 1.3f, North - 0.22f), new Vector3(6.8f, 0.09f, 0.26f), 0.02f);
            Gun(k, new Vector3(x - 2.1f, 2.75f, North - 0.32f), 1.25f, 0);
            Gun(k, new Vector3(x + 0.05f, 2.75f, North - 0.32f), 1.35f, 1);
            Gun(k, new Vector3(x + 2.15f, 2.75f, North - 0.32f), 1.2f, 2);
            Gun(k, new Vector3(x - 2.1f, 2.15f, North - 0.32f), 1.3f, 1);
            Gun(k, new Vector3(x + 0.05f, 2.15f, North - 0.32f), 1.2f, 2);
            Gun(k, new Vector3(x + 2.15f, 2.15f, North - 0.32f), 1.3f, 0);
            for (int i = 0; i < 5; i++) Pistol(k, new Vector3(x - 2.6f + i * 1.3f, 1.62f, North - 0.3f));

            // Armour stands
            Mannequin(k, new Vector3(-9.9f, 0f, -66.3f), _olive, _olive);
            Mannequin(k, new Vector3(-17.7f, 0f, -66.2f), _fabricBlue, _dark);
            Mannequin(k, new Vector3(-18.6f, 0f, -67.7f), _black, _black);

            // On the counter: rifle being cleaned, ammunition, cash box
            k.At(x - 1.0f, 1.27f, -68.95f, 4f);
            k.Box(_fabricSage, new Vector3(0f, 0.005f, 0f), new Vector3(1.7f, 0.02f, 0.72f), 0.005f);
            k.At(new Vector3(x - 1.0f, 1.36f, -68.95f), Quaternion.Euler(-90f, 6f, 0f));
            Gun(k, Vector3.zero, 1.3f, 1);
            k.At(0f, 0f, 0f);
            for (int i = 0; i < 4; i++) AmmoBox(k, new Vector3(x + 0.55f + i % 2 * 0.36f, 1.27f + i / 2 * 0.17f, -68.8f), i % 2 == 0 ? _olive : _amber);
            k.Box(_teal, new Vector3(x + 1.75f, 1.42f, -68.9f), new Vector3(0.6f, 0.3f, 0.42f), 0.04f);
            k.Box(_dark, new Vector3(x + 1.75f, 1.6f, -68.8f), new Vector3(0.5f, 0.12f, 0.2f), 0.03f, Quaternion.Euler(-25f, 0f, 0f));
            for (int i = 0; i < 6; i++) k.Cyl(_brass, new Vector3(x + 0.35f + i * 0.09f, 1.27f, -69.28f), new Vector3(x + 0.35f + i * 0.09f, 1.41f, -69.28f), 0.028f, 0.015f, 8);

            Step(k, new Vector3(x, 0f, -67.65f), 4.4f, 1.15f);
            // Weapon crates
            LongCrate(k, new Vector3(-17.9f, 0f, -69.6f), 90f);
            LongCrate(k, new Vector3(-17.95f, 0.5f, -69.5f), 84f);
            k.Build("Shop", _room, _meshes);

            Sign("Shop", new Vector3(x, 4.25f, North - 0.1f), 4.4f, 1.1f, 2.4f);
            PointLight("ShopNeon", new Vector3(x, 3.4f, -66.4f), Palette.PropAwningWarm, 7f, 7f);
            Station("Shop_Soi_Mit", "Shop Vũ Khí (Sói) & Giáp (Mít)", 2, new Vector3(x, 0.62f, -69f), new Vector3(4.8f, 1.24f, 1.2f));
            Npc("NPC_Soi", BunkerRole.GunsmithSoi, new Vector3(x - 1.1f, StepTop, -67.75f), 178f);
            Npc("NPC_Mit", BunkerRole.ArmorerMit, new Vector3(x + 1.5f, StepTop, -67.6f), 168f);
            Solid(new Vector3(-9.9f, 1f, -66.2f), new Vector3(1f, 2f, 1f));
            Solid(new Vector3(-18.4f, 1f, -68.2f), new Vector3(2.4f, 2f, 4.6f));
        }

        private static void BuildWorkshop()
        {
            var k = new PropKit();
            const float x = 11.2f;
            // Bench: steel legs, scarred top, drawers
            k.Box(_woodLight, new Vector3(x, 1.17f, -69f), new Vector3(4.8f, 0.14f, 1.25f), 0.035f);
            k.Box(_dark, new Vector3(x, 1.06f, -69f), new Vector3(4.7f, 0.09f, 1.15f), 0.02f);
            for (int s = -1; s <= 1; s += 2)
                foreach (float z in new[] { -69.45f, -68.55f }) k.Box(_dark, new Vector3(x + s * 2.2f, 0.53f, z), new Vector3(0.13f, 1.0f, 0.13f), 0.02f);
            k.Box(_woodDark, new Vector3(x, 0.3f, -69f), new Vector3(4.4f, 0.08f, 1.05f), 0.02f);
            k.Box(_red, new Vector3(x + 1.35f, 0.72f, -69.02f), new Vector3(1.3f, 0.66f, 1.05f), 0.04f);
            for (int i = 0; i < 3; i++)
            {
                k.Box(_red, new Vector3(x + 1.35f, 0.5f + i * 0.21f, -69.56f), new Vector3(1.2f, 0.18f, 0.05f), 0.02f);
                k.Cyl(_steel, new Vector3(x + 1.05f, 0.5f + i * 0.21f, -69.62f), new Vector3(x + 1.65f, 0.5f + i * 0.21f, -69.62f), 0.02f, -1f, 6);
            }
            foreach (float dx in new[] { -1.7f, -1.05f, -0.4f }) k.Box(dx < -1.5f ? _teal : _woodLight, new Vector3(x + dx, 0.52f, -69f), new Vector3(0.52f, 0.36f, 0.7f), 0.03f);

            // On the bench: gun in pieces on a mat, vice, jars, blueprint
            k.Box(_rubber, new Vector3(x - 0.2f, 1.25f, -69.05f), new Vector3(1.7f, 0.025f, 0.85f), 0.01f);
            k.At(new Vector3(x - 0.3f, 1.32f, -69.2f), Quaternion.Euler(-90f, -4f, 0f));
            Gun(k, Vector3.zero, 1.15f, 2, bare: true);
            k.At(0f, 0f, 0f);
            k.Cyl(_dark, new Vector3(x - 0.85f, 1.3f, -68.82f), new Vector3(x - 0.2f, 1.3f, -68.78f), 0.035f, -1f, 10);
            k.Box(_dark, new Vector3(x + 0.1f, 1.29f, -68.82f), new Vector3(0.12f, 0.07f, 0.26f), 0.02f, Quaternion.Euler(0f, 20f, 0f));
            k.Box(_steel, new Vector3(x + 0.4f, 1.3f, -69.2f), new Vector3(0.22f, 0.09f, 0.16f), 0.02f);
            k.Box(_teal, new Vector3(x - 1.9f, 1.36f, -69.1f), new Vector3(0.34f, 0.24f, 0.5f), 0.04f);
            k.Box(_steel, new Vector3(x - 1.98f, 1.55f, -69.1f), new Vector3(0.1f, 0.2f, 0.46f), 0.02f);
            k.Box(_steel, new Vector3(x - 1.76f, 1.55f, -69.1f), new Vector3(0.1f, 0.2f, 0.46f), 0.02f);
            k.Cyl(_steel, new Vector3(x - 1.7f, 1.44f, -69.1f), new Vector3(x - 1.4f, 1.44f, -69.1f), 0.035f, -1f, 8);
            for (int i = 0; i < 4; i++)
            {
                Vector3 j = new Vector3(x + 0.95f + i * 0.24f, 1.24f, -68.62f);
                k.Cyl(_glass, j, j + Vector3.up * 0.2f, 0.09f, -1f, 10);
                k.Cyl(i % 2 == 0 ? _red : _amber, j + Vector3.up * 0.2f, j + Vector3.up * 0.25f, 0.095f, -1f, 10);
            }
            k.Picture(_paper, new Vector3(x + 1.5f, 1.25f, -69.12f), 0.8f, 0.55f, Quaternion.Euler(90f, -12f, 0f));
            // Desk lamp
            k.Cyl(_dark, new Vector3(x - 1.15f, 1.24f, -68.6f), new Vector3(x - 1.15f, 1.29f, -68.6f), 0.15f);
            k.Tube(_dark, 0.028f, new Vector3(x - 1.15f, 1.29f, -68.6f), new Vector3(x - 1.3f, 1.8f, -68.65f), new Vector3(x - 0.8f, 2.08f, -68.85f));
            k.Cyl(_red, new Vector3(x - 0.86f, 2.13f, -68.83f), new Vector3(x - 0.68f, 1.93f, -68.92f), 0.07f, 0.19f, 14);
            k.Ball(_bulb, new Vector3(x - 0.69f, 1.94f, -68.92f), Vector3.one * 0.17f, 8);

            Step(k, new Vector3(x, 0f, -67.7f), 2.6f, 1.15f);
            // Tool wall
            k.Box(_cream, new Vector3(x, 2.25f, North - 0.16f), new Vector3(5.0f, 1.6f, 0.08f), 0.03f);
            k.Box(_dark, new Vector3(x, 3.07f, North - 0.17f), new Vector3(5.1f, 0.08f, 0.14f), 0.02f);
            ToolWall(k, x);

            // Tall tool cabinet, gas bottles, fuse box
            Vector3 cab = new Vector3(15.1f, 0f, -65.6f);
            k.Box(_red, cab + new Vector3(0f, 0.95f, 0f), new Vector3(1.25f, 1.9f, 0.8f), 0.05f);
            for (int i = 0; i < 6; i++)
            {
                k.Box(_red, cab + new Vector3(0f, 0.32f + i * 0.27f, -0.42f), new Vector3(1.12f, 0.24f, 0.05f), 0.02f);
                k.Cyl(_steel, cab + new Vector3(-0.35f, 0.32f + i * 0.27f, -0.48f), cab + new Vector3(0.35f, 0.32f + i * 0.27f, -0.48f), 0.02f, -1f, 6);
            }
            k.Box(_dark, cab + new Vector3(0f, 1.95f, 0f), new Vector3(1.3f, 0.08f, 0.85f), 0.02f);
            k.Box(_amber, cab + new Vector3(-0.2f, 2.12f, 0f), new Vector3(0.6f, 0.26f, 0.32f), 0.05f);
            k.Tube(_dark, 0.02f, cab + new Vector3(-0.4f, 2.25f, 0f), cab + new Vector3(-0.4f, 2.38f, 0f), cab + new Vector3(0f, 2.38f, 0f), cab + new Vector3(0f, 2.25f, 0f));
            GasBottle(k, new Vector3(7.1f, 0f, -65.6f), _teal);
            GasBottle(k, new Vector3(7.65f, 0f, -65.5f), _red);
            k.Box(_dark, new Vector3(7.35f, 1.0f, -65.85f), new Vector3(1.2f, 0.06f, 0.05f), 0.01f);
            k.Box(_dark, new Vector3(6.1f, 2.15f, North - 0.24f), new Vector3(0.95f, 1.2f, 0.28f), 0.04f);
            k.Box(_amber, new Vector3(6.1f, 2.45f, North - 0.39f), new Vector3(0.36f, 0.3f, 0.02f), 0.005f);
            for (int i = 0; i < 3; i++) k.Ball(i == 0 ? _bulbCool : _bulb, new Vector3(5.85f + i * 0.25f, 1.95f, North - 0.39f), Vector3.one * 0.08f, 6);
            k.Build("Workshop", _room, _meshes);

            Sign("Workshop", new Vector3(x, 4.25f, North - 0.1f), 4.4f, 1.1f, 2.0f);
            PointLight("WorkshopNeon", new Vector3(x, 3.4f, -66.4f), Palette.LanternAmber, 5f, 7f);
            Light desk = SpotLight("DeskLamp", new Vector3(x - 0.72f, 2.0f, -68.9f), Palette.BulbWork, 9f, 4f, 110f, false);
            desk.transform.rotation = Quaternion.Euler(75f, 100f, 0f);
            Station("Workbench_Ti", "Bàn Độ Súng 3D — Kỹ sư Tí", 1, new Vector3(x, 0.62f, -69f), new Vector3(4.8f, 1.24f, 1.25f));
            BunkerNpc ti = Npc("NPC_Ti", BunkerRole.EngineerTi, new Vector3(x + 0.05f, StepTop, -67.85f), 176f);
            ti.workParticles = Sparks(new Vector3(x - 0.15f, 1.36f, -68.85f));
            ti.workLight = PointLight("SparkLight", new Vector3(x - 0.15f, 1.8f, -68.8f), Palette.LanternAmber, 0f, 3.5f);
            Solid(new Vector3(15.1f, 1f, -65.6f), new Vector3(1.3f, 2f, 0.9f));
            Solid(new Vector3(7.35f, 0.9f, -65.6f), new Vector3(1.2f, 1.8f, 0.7f));
        }

        private static void BuildPumpCorner()
        {
            // The pump the station was built for
            var k = new PropKit();
            k.At(18.0f, 0f, -67.6f);
            k.Box(_wall, new Vector3(0f, 0.15f, 0f), new Vector3(2.6f, 0.3f, 3.6f), 0.05f);
            k.Cyl(_green, new Vector3(0f, 0.95f, -1.3f), new Vector3(0f, 0.95f, 0.3f), 0.55f, -1f, 24, 0.05f);
            foreach (float z in new[] { -1.32f, -0.5f, 0.32f }) k.Cyl(_dark, new Vector3(0f, 0.95f, z - 0.05f), new Vector3(0f, 0.95f, z + 0.05f), 0.63f, -1f, 24);
            k.Ball(_green, new Vector3(0f, 1.0f, 0.95f), new Vector3(1.3f, 1.4f, 1.0f), 18);
            k.Tube(_rust, 0.2f, new Vector3(0f, 1.5f, 0.95f), new Vector3(0f, 2.55f, 0.95f), new Vector3(0f, 2.55f, 2.8f));
            k.Tube(_rust, 0.17f, new Vector3(-0.6f, 0.8f, 0.95f), new Vector3(-1.15f, 0.8f, 0.95f), new Vector3(-1.15f, 0.05f, 0.95f));
            k.Cyl(_dark, new Vector3(0f, 1.95f, 0.95f), new Vector3(0f, 2.05f, 0.95f), 0.29f, -1f, 18);
            for (int i = 0; i < 6; i++) k.Box(_dark, new Vector3(0f, 0.95f + Mathf.Sin(i * 0.5f - 1.25f) * 0.56f, -0.9f), new Vector3(1.12f * Mathf.Cos(i * 0.5f - 1.25f), 0.03f, 0.5f), 0.01f);
            k.Cyl(_cream, new Vector3(-0.35f, 2.2f, 0.72f), new Vector3(-0.35f, 2.26f, 0.6f), 0.2f, -1f, 18);
            k.Box(_red, new Vector3(-0.32f, 2.29f, 0.58f), new Vector3(0.02f, 0.15f, 0.01f), 0f, Quaternion.Euler(-60f, 0f, 35f));
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, new Vector3(s * 0.45f, 0.42f, -0.5f), new Vector3(0.14f, 0.4f, 1.3f), 0.02f);
            k.Build("OldPump", _room, _meshes);

            var wheel = new PropKit();
            wheel.Ring(_red, Vector3.zero, Vector3.forward, 0.42f, 0.05f, 24);
            wheel.Cyl(_dark, new Vector3(0f, 0f, 0.12f), new Vector3(0f, 0f, -0.1f), 0.09f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.right * 0.42f;
                wheel.Cyl(_red, -d, d, 0.03f, -1f, 6);
            }
            GameObject w = wheel.Build("PumpWheel", _room, _meshes);
            w.transform.position = new Vector3(18.0f, 0.95f, -69.08f);
            w.AddComponent<Spinner>().degreesPerSecond = 70f;
            Solid(new Vector3(18.0f, 1f, -67.6f), new Vector3(2.8f, 2f, 3.6f));
        }

        private static void BuildStash()
        {
            var k = new PropKit();
            var slots = new System.Collections.Generic.List<Transform>();
            var slotRoot = new GameObject("StashShelves").transform;
            slotRoot.SetParent(_room, false);
            float[] units = { -74.5f, -77.6f };
            float[] levels = { 0.25f, 0.98f, 1.71f, 2.44f };
            foreach (float uz in units)
            {
                foreach (float dz in new[] { -1.45f, 1.45f })
                    foreach (float x in new[] { West + 0.25f, West + 1.15f }) k.Box(_teal, new Vector3(x, 1.4f, uz + dz), new Vector3(0.09f, 2.75f, 0.09f), 0.015f);
                foreach (float y in levels) k.Box(_steel, new Vector3(West + 0.7f, y, uz), new Vector3(1.0f, 0.05f, 2.95f), 0.015f);
                k.Cyl(_teal, new Vector3(West + 0.2f, 0.3f, uz - 1.45f), new Vector3(West + 0.2f, 2.4f, uz + 1.45f), 0.02f, -1f, 6);
            }
            for (int level = 3; level >= 0; level--) // fill the shelves the camera sees best first
                foreach (float uz in units)
                    for (int i = 0; i < 4; i++)
                    {
                        var slot = new GameObject("Slot").transform;
                        slot.SetParent(slotRoot, false);
                        slot.position = new Vector3(West + 0.74f, levels[level] + 0.025f, uz - 1.05f + i * 0.7f);
                        slot.rotation = Quaternion.Euler(0f, -90f, 0f);
                        slots.Add(slot);
                    }
            var shelves = slotRoot.gameObject.AddComponent<StashShelves>();
            shelves.slots = slots.ToArray();
            shelves.templates = StashTemplates(slotRoot);

            // Big chest: the station itself. The keeper sleeps on top.
            k.At(-15.9f, 0f, -75.6f);
            k.Box(_woodDark, new Vector3(0f, 0.42f, 0f), new Vector3(1.35f, 0.74f, 2.7f), 0.05f);
            k.Box(_woodLight, new Vector3(0f, 0.9f, 0f), new Vector3(1.45f, 0.24f, 2.8f), 0.07f);
            foreach (float z in new[] { -1.05f, 0f, 1.05f }) k.Box(_dark, new Vector3(0f, 0.55f, z), new Vector3(1.49f, 1.0f, 0.13f), 0.02f);
            k.Box(_brass, new Vector3(0.74f, 0.7f, 0f), new Vector3(0.08f, 0.26f, 0.24f), 0.03f);
            k.Ball(_fabricBlue, new Vector3(0f, 1.08f, -0.5f), new Vector3(1.25f, 0.22f, 1.25f), 16);
            k.Box(_paper, new Vector3(0.1f, 1.05f, 0.85f), new Vector3(0.5f, 0.05f, 0.7f), 0.01f, Quaternion.Euler(0f, 12f, 0f));
            k.At(0f, 0f, 0f);

            // Lockers
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = new Vector3(West + 0.55f, 0f, -83.45f - i * 0.86f);
                k.Box(_teal, p + new Vector3(0f, 1.02f, 0f), new Vector3(0.85f, 1.95f, 0.82f), 0.03f);
                for (int s = 0; s < 3; s++) k.Box(_dark, p + new Vector3(0.43f, 1.6f - s * 0.09f, 0f), new Vector3(0.02f, 0.035f, 0.42f), 0f);
                k.Box(_steel, p + new Vector3(0.45f, 1.05f, 0.26f), new Vector3(0.05f, 0.2f, 0.05f), 0.01f);
            }
            k.Box(_fabricSage, new Vector3(West + 0.55f, 2.12f, -84.3f), new Vector3(0.7f, 0.26f, 1.1f), 0.1f);

            // Turtle's nest: basket, cushion, bowl with leaves
            Vector3 nest = new Vector3(-15.6f, 0f, -79.6f);
            k.Ring(_woodLight, nest + Vector3.up * 0.16f, Vector3.up, 0.78f, 0.15f, 26);
            k.Ring(_woodDark, nest + Vector3.up * 0.30f, Vector3.up, 0.78f, 0.06f, 26);
            k.Ball(_fabricSage, nest + Vector3.up * 0.14f, new Vector3(1.45f, 0.26f, 1.45f), 16);
            k.Cyl(_red, nest + new Vector3(1.3f, 0.05f, 0.2f), nest + new Vector3(1.3f, 0.2f, 0.2f), 0.2f, 0.25f);
            for (int i = 0; i < 6; i++) k.Ball(_leaf, nest + new Vector3(1.3f + Mathf.Cos(i) * 0.11f, 0.22f, 0.2f + Mathf.Sin(i) * 0.11f), new Vector3(0.2f, 0.09f, 0.14f), 6);

            Crate(k, new Vector3(-17.6f, 0f, -71.9f), 0.85f, 8f);
            Crate(k, new Vector3(-18.7f, 0f, -71.8f), 0.95f, -4f);
            Crate(k, new Vector3(-18.4f, 0.95f, -71.8f), 0.65f, 20f);
            k.Build("Stash", _room, _meshes);

            Sign("Stash", new Vector3(-17.3f, 3.35f, -73.15f), 2.7f, 0.9f, 2.0f, posts: 2.9f);
            PointLight("StashNeon", new Vector3(-17.2f, 2.8f, -74.2f), Palette.ArmorBlue, 2.5f, 5f);
            PointLight("ShelfLight", new Vector3(-17.4f, 3.0f, -76.4f), Palette.BulbWarm, 6f, 5.5f);
            Station("Stash_KhoDo", "Kho Chứa Đồ & Rùa Mai Két", 0, new Vector3(-15.9f, 0.55f, -75.6f), new Vector3(1.5f, 1.1f, 2.8f));
            Npc("NPC_KeeperAsleep", BunkerRole.SleepingKeeper, new Vector3(-15.9f, 1.1f, -76.1f), 0f);
            Solid(new Vector3(West + 0.7f, 1.4f, -76.05f), new Vector3(1.3f, 2.8f, 6.2f));
            Solid(new Vector3(West + 0.55f, 1f, -84.3f), new Vector3(1f, 2f, 2.8f));
            Solid(new Vector3(-18.2f, 0.8f, -71.85f), new Vector3(2.2f, 1.6f, 1.1f));
            Solid(new Vector3(-15.6f, 0.2f, -79.6f), new Vector3(1.6f, 0.4f, 1.6f));
        }

        private static void BuildKitchen()
        {
            var k = new PropKit();
            // Tiled floor and splash wall
            k.Box(_tile, new Vector3(17.2f, Floor, -74.2f), new Vector3(5.2f, 0.03f, 7.4f), 0.01f);
            k.Box(_tile, new Vector3(East - 0.03f, 2.2f, -74.6f), new Vector3(0.1f, 1.7f, 5.4f), 0.01f);

            // Counter with built-in stove, facing the room (west)
            Counter(k, new Vector3(15.4f, 0f, -73.6f), 90f, 4.6f, _green);
            k.At(15.4f, 1.24f, -73.2f);
            k.Box(_black, new Vector3(0f, 0.03f, 0f), new Vector3(0.95f, 0.06f, 1.5f), 0.02f);
            foreach (float z in new[] { -0.36f, 0.38f }) k.Ring(_dark, new Vector3(0f, 0.08f, z), Vector3.up, 0.24f, 0.03f, 18);
            for (int i = 0; i < 8; i++) k.Ball(_flame, new Vector3(Mathf.Cos(i * 0.785f) * 0.17f, 0.1f, -0.36f + Mathf.Sin(i * 0.785f) * 0.17f), new Vector3(0.05f, 0.09f, 0.05f), 6);
            // Soup pot
            k.Cyl(_steel, new Vector3(0f, 0.13f, -0.36f), new Vector3(0f, 0.55f, -0.36f), 0.36f, 0.38f, 22);
            k.Ring(_steel, new Vector3(0f, 0.56f, -0.36f), Vector3.up, 0.38f, 0.028f, 24);
            k.Cyl(_food, new Vector3(0f, 0.5f, -0.36f), new Vector3(0f, 0.565f, -0.36f), 0.35f, -1f, 22);
            for (int i = 0; i < 6; i++) k.Ball(i % 2 == 0 ? _leaf : _amber, new Vector3(Mathf.Cos(i * 1.9f) * 0.2f, 0.57f, -0.36f + Mathf.Sin(i * 1.9f) * 0.2f), new Vector3(0.1f, 0.05f, 0.1f), 6);
            // Frying pan with fish
            k.Cyl(_black, new Vector3(0f, 0.11f, 0.38f), new Vector3(0f, 0.17f, 0.38f), 0.27f, 0.31f, 20);
            k.Cyl(_black, new Vector3(-0.28f, 0.16f, 0.45f), new Vector3(-0.72f, 0.2f, 0.62f), 0.03f, -1f, 8);
            k.Ball(_steel, new Vector3(0.02f, 0.19f, 0.38f), new Vector3(0.34f, 0.07f, 0.15f), 10);
            k.Box(_steel, new Vector3(-0.17f, 0.19f, 0.38f), new Vector3(0.1f, 0.03f, 0.17f), 0.01f, Quaternion.Euler(0f, 45f, 0f));
            k.At(0f, 0f, 0f);
            Step(k, new Vector3(16.75f, 0f, -73.4f), 1.1f, 2.4f);
            // Chopping board, bowls
            k.Box(_woodLight, new Vector3(15.35f, 1.27f, -74.75f), new Vector3(0.62f, 0.05f, 0.85f), 0.02f);
            for (int i = 0; i < 4; i++) k.Cyl(_amber, new Vector3(15.25f, 1.32f, -75.0f + i * 0.1f), new Vector3(15.25f, 1.36f, -75.0f + i * 0.1f), 0.07f, -1f, 10);
            k.Ball(_leaf, new Vector3(15.45f, 1.38f, -74.55f), new Vector3(0.26f, 0.2f, 0.26f), 10);
            for (int i = 0; i < 3; i++) k.Cyl(i % 2 == 0 ? _cream : _teal, new Vector3(15.2f, 1.25f + i * 0.07f, -75.5f), new Vector3(15.2f, 1.35f + i * 0.07f, -75.5f), 0.1f, 0.19f, 16);

            // Back row: fridge, sink, cupboards, shelf with jars, hanging pans
            Vector3 fr = new Vector3(19.0f, 0f, -71.5f);
            k.Box(_cream, fr + new Vector3(0f, 1.05f, 0f), new Vector3(1.0f, 2.05f, 1.15f), 0.11f);
            k.Box(_dark, fr + new Vector3(-0.5f, 1.45f, 0f), new Vector3(0.03f, 0.03f, 1.05f), 0f);
            k.Cyl(_steel, fr + new Vector3(-0.57f, 0.85f, 0.4f), fr + new Vector3(-0.57f, 1.3f, 0.4f), 0.03f, -1f, 8);
            k.Cyl(_steel, fr + new Vector3(-0.57f, 1.55f, 0.4f), fr + new Vector3(-0.57f, 1.85f, 0.4f), 0.03f, -1f, 8);
            k.Box(_paper, fr + new Vector3(-0.51f, 1.7f, -0.2f), new Vector3(0.02f, 0.26f, 0.2f), 0f, Quaternion.Euler(6f, 0f, 0f));
            k.Box(_red, fr + new Vector3(-0.51f, 1.2f, -0.15f), new Vector3(0.03f, 0.1f, 0.1f), 0.01f);
            k.Box(_woodLight, fr + new Vector3(0f, 2.24f, 0f), new Vector3(0.6f, 0.3f, 0.7f), 0.04f);
            k.Box(_woodDark, new Vector3(19.1f, 0.5f, -75.0f), new Vector3(0.95f, 0.9f, 4.4f), 0.04f);
            k.Box(_steel, new Vector3(19.08f, 0.99f, -75.0f), new Vector3(1.05f, 0.08f, 4.5f), 0.02f);
            for (int i = 0; i < 5; i++)
            {
                k.Box(_green, new Vector3(18.6f, 0.52f, -73.25f - i * 0.87f), new Vector3(0.05f, 0.74f, 0.8f), 0.03f);
                k.Ball(_brass, new Vector3(18.55f, 0.72f, -73.0f - i * 0.87f), Vector3.one * 0.07f, 6);
            }
            k.Box(_dark, new Vector3(19.05f, 1.02f, -75.6f), new Vector3(0.6f, 0.05f, 0.9f), 0.03f);
            k.Tube(_steel, 0.03f, new Vector3(19.45f, 1.0f, -75.6f), new Vector3(19.45f, 1.45f, -75.6f), new Vector3(19.1f, 1.45f, -75.6f), new Vector3(19.1f, 1.33f, -75.6f));
            k.Box(_woodLight, new Vector3(19.5f, 2.0f, -74.6f), new Vector3(0.42f, 0.06f, 3.6f), 0.02f);
            for (int i = 0; i < 9; i++)
            {
                Vector3 j = new Vector3(19.48f, 2.03f, -73.1f - i * 0.38f);
                Material fill = i % 4 == 0 ? _food : i % 4 == 1 ? _leaf : i % 4 == 2 ? _amber : _cream;
                k.Cyl(fill, j, j + Vector3.up * 0.2f, 0.1f, -1f, 10);
                k.Cyl(_glass, j + Vector3.up * 0.2f, j + Vector3.up * 0.28f, 0.1f, -1f, 10);
                k.Cyl(_dark, j + Vector3.up * 0.28f, j + Vector3.up * 0.33f, 0.1f, -1f, 10);
            }
            k.Cyl(_dark, new Vector3(19.35f, 2.85f, -73.2f), new Vector3(19.35f, 2.85f, -76.4f), 0.025f, -1f, 6);
            for (int i = 0; i < 4; i++)
            {
                float z = -73.6f - i * 0.8f, r = 0.2f + (i % 2) * 0.05f;
                k.Cyl(_dark, new Vector3(19.32f, 2.84f, z), new Vector3(19.32f, 2.6f, z), 0.018f, -1f, 6);
                k.Cyl(i % 2 == 0 ? _brass : _black, new Vector3(19.36f, 2.6f - r, z), new Vector3(19.29f, 2.6f - r, z), r, -1f, 18);
            }

            // Little dining table
            Vector3 t = new Vector3(11.4f, 0f, -75.4f);
            k.Cyl(_woodLight, t + Vector3.up * 0.76f, t + Vector3.up * 0.84f, 0.85f, -1f, 28, 0.025f);
            k.Cyl(_dark, t, t + Vector3.up * 0.76f, 0.08f);
            k.Cyl(_dark, t, t + Vector3.up * 0.07f, 0.42f, 0.3f, 20);
            foreach (float a in new[] { 20f, 150f, 265f })
            {
                Vector3 s = t + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 1.25f;
                k.Cyl(_fabricRust, s + Vector3.up * 0.48f, s + Vector3.up * 0.6f, 0.27f, -1f, 18, 0.05f);
                for (int l = 0; l < 3; l++) k.Cyl(_woodDark, s + Quaternion.Euler(0f, l * 120f, 0f) * Vector3.forward * 0.25f, s + Quaternion.Euler(0f, l * 120f, 0f) * Vector3.forward * 0.13f + Vector3.up * 0.48f, 0.035f, -1f, 6);
                Vector3 b = t + (s - t) * 0.42f;
                k.Cyl(_cream, b + Vector3.up * 0.84f, b + Vector3.up * 0.95f, 0.1f, 0.19f, 16);
                k.Cyl(a < 200f ? _food : _paper, b + Vector3.up * 0.9f, b + Vector3.up * 0.935f, 0.15f, -1f, 14);
            }
            k.Cyl(_glass, t + Vector3.up * 0.84f, t + Vector3.up * 1.05f, 0.07f, -1f, 10);
            for (int i = 0; i < 4; i++) k.Ball(_amber, t + new Vector3(Mathf.Cos(i * 1.6f) * 0.08f, 1.2f + i * 0.03f, Mathf.Sin(i * 1.6f) * 0.08f), Vector3.one * 0.1f, 6);

            // Quest board on an easel
            Quaternion lean = Quaternion.Euler(14f, 0f, 0f);
            k.At(new Vector3(13.4f, 0f, -72.0f), Quaternion.Euler(0f, -16f, 0f));
            k.Box(_woodDark, new Vector3(0f, 1.35f, 0.02f), new Vector3(1.95f, 1.35f, 0.08f), 0.02f, lean);
            k.Picture(_board, lean * new Vector3(0f, 0f, -0.05f) + new Vector3(0f, 1.35f, 0.02f), 1.8f, 1.2f, lean);
            for (int s = -1; s <= 1; s += 2) k.Cyl(_woodDark, new Vector3(s * 0.75f, 0f, -0.35f), new Vector3(s * 0.6f, 2.15f, 0.2f), 0.04f, -1f, 8);
            k.Cyl(_woodDark, new Vector3(0f, 0f, 0.65f), new Vector3(0f, 2.0f, 0.18f), 0.04f, -1f, 8);
            k.At(0f, 0f, 0f);
            k.Build("Kitchen", _room, _meshes);

            Sign("Kitchen", new Vector3(17.4f, 3.45f, -71.0f), 2.9f, 0.97f, 1.8f, posts: 3.0f);
            LightFlicker fire = PointLight("StoveFire", new Vector3(15.1f, 1.75f, -73.6f), Palette.LanternAmber, 2.6f, 3.6f).gameObject.AddComponent<LightFlicker>();
            fire.flame = true;
            Station("Kitchen_Gym_Bo_Ta", "Bếp (Bơ) & Nhiệm vụ", 3, new Vector3(15.4f, 0.62f, -73.6f), new Vector3(1.2f, 1.24f, 4.6f));
            Npc("NPC_Bo", BunkerRole.CookBo, new Vector3(16.6f, StepTop, -73.3f), 252f);
            Particles("Steam", new Vector3(15.4f, 1.85f, -73.56f), new Vector3(0.25f, 0.01f, 0.25f), 7f, 2.4f, 0.45f, new Vector2(0.25f, 0.5f), Fade(Palette.HeroCream, 0.13f), 3f);
            Solid(new Vector3(19.1f, 1f, -74.4f), new Vector3(1.2f, 2f, 7f));
            Solid(new Vector3(11.4f, 0.5f, -75.4f), new Vector3(1.7f, 1f, 1.7f));
            Solid(new Vector3(13.4f, 0.9f, -71.9f), new Vector3(1.9f, 1.8f, 0.8f));
        }

        private static void BuildLivingRoom()
        {
            var k = new PropKit();
            k.Box(_woodFloor, new Vector3(0f, Floor + 0.01f, -75.6f), new Vector3(13.4f, 0.05f, 7.6f), 0.02f);
            foreach (float z in new[] { -71.76f, -79.44f }) k.Box(_woodDark, new Vector3(0f, Floor + 0.02f, z), new Vector3(13.7f, 0.08f, 0.16f), 0.02f);
            foreach (float x in new[] { -6.78f, 6.78f }) k.Box(_woodDark, new Vector3(x, Floor + 0.02f, -75.6f), new Vector3(0.16f, 0.08f, 7.6f), 0.02f);
            k.Picture(_rug, new Vector3(0f, Floor + 0.045f, -75.2f), 6.6f, 4.4f, Quaternion.Euler(90f, 0f, 0f));

            // Map table
            k.At(0f, 0f, -70f);
            k.Box(_woodDark, new Vector3(0f, 1.02f, 0f), new Vector3(2.9f, 0.13f, 1.75f), 0.035f);
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sz = -1; sz <= 1; sz += 2) k.Box(_woodDark, new Vector3(sx * 1.25f, 0.5f, sz * 0.68f), new Vector3(0.17f, 1.0f, 0.17f), 0.03f);
            k.Box(_woodDark, new Vector3(0f, 0.35f, 0f), new Vector3(2.5f, 0.07f, 1.3f), 0.02f);
            k.Picture(_map, new Vector3(-0.2f, 1.092f, 0f), 1.62f, 1.62f, Quaternion.Euler(90f, 0f, 0f));
            foreach (var pin in new[] { new Vector2(-0.68f, 0.38f), new Vector2(-0.2f, 0.42f), new Vector2(0.3f, -0.12f), new Vector2(-0.2f, -0.64f) })
            {
                k.Cyl(_steel, new Vector3(pin.x, 1.09f, pin.y), new Vector3(pin.x, 1.2f, pin.y), 0.01f, -1f, 6);
                k.Ball(_red, new Vector3(pin.x, 1.21f, pin.y), Vector3.one * 0.075f, 8);
            }
            k.Cyl(_teal, new Vector3(1.05f, 1.09f, 0.45f), new Vector3(1.05f, 1.27f, 0.45f), 0.1f, -1f, 14);
            k.Ring(_teal, new Vector3(1.18f, 1.18f, 0.45f), Vector3.forward, 0.06f, 0.018f, 12);
            k.Cyl(_food, new Vector3(1.05f, 1.2f, 0.45f), new Vector3(1.05f, 1.275f, 0.45f), 0.08f, -1f, 12);
            k.Cyl(_brass, new Vector3(1.05f, 1.09f, -0.1f), new Vector3(1.05f, 1.13f, -0.1f), 0.13f, -1f, 18);
            k.Cyl(_paper, new Vector3(1.05f, 1.13f, -0.1f), new Vector3(1.05f, 1.137f, -0.1f), 0.1f, -1f, 18);
            k.Cyl(_paper, new Vector3(0.85f, 1.13f, -0.6f), new Vector3(1.35f, 1.13f, -0.45f), 0.045f, -1f, 10);
            k.At(0f, 0f, 0f);

            Sofa(k, new Vector3(-5.3f, 0f, -75.3f), 90f, 3.0f, _fabricSage, _fabricRust);
            Sofa(k, new Vector3(5.2f, 0f, -75.2f), -90f, 1.5f, _fabricRust, _fabricCream);
            // Coffee table: a cable drum
            k.Cyl(_woodLight, new Vector3(-3.35f, 0.42f, -76.9f), new Vector3(-3.35f, 0.5f, -76.9f), 0.62f, -1f, 24);
            k.Cyl(_woodLight, new Vector3(-3.35f, 0.06f, -76.9f), new Vector3(-3.35f, 0.14f, -76.9f), 0.62f, -1f, 24);
            k.Cyl(_woodDark, new Vector3(-3.35f, 0.14f, -76.9f), new Vector3(-3.35f, 0.42f, -76.9f), 0.3f, -1f, 16);
            k.Cyl(_cream, new Vector3(-3.5f, 0.5f, -76.8f), new Vector3(-3.5f, 0.64f, -76.8f), 0.07f, -1f, 12);
            k.Box(_red, new Vector3(-3.15f, 0.53f, -77.0f), new Vector3(0.3f, 0.05f, 0.4f), 0.01f, Quaternion.Euler(0f, 25f, 0f));
            k.Box(_teal, new Vector3(-3.17f, 0.575f, -77.0f), new Vector3(0.28f, 0.04f, 0.36f), 0.01f, Quaternion.Euler(0f, 8f, 0f));

            // Floor lamp
            k.Cyl(_dark, new Vector3(-5.9f, 0.08f, -72.8f), new Vector3(-5.9f, 0.14f, -72.8f), 0.26f);
            k.Cyl(_brass, new Vector3(-5.9f, 0.14f, -72.8f), new Vector3(-5.9f, 1.75f, -72.8f), 0.03f, -1f, 8);
            k.Cyl(_fabricCream, new Vector3(-5.9f, 1.6f, -72.8f), new Vector3(-5.9f, 2.05f, -72.8f), 0.36f, 0.22f, 20);
            k.Ball(_bulb, new Vector3(-5.9f, 2.05f, -72.8f), new Vector3(0.36f, 0.05f, 0.36f), 10);

            // Cat tree with rope posts and a yarn ball
            Vector3 c = new Vector3(5.5f, 0.06f, -78.2f);
            k.Box(_fabricCream, c + new Vector3(0f, 0.06f, 0f), new Vector3(1.4f, 0.12f, 1.1f), 0.04f);
            foreach (var post in new[] { new Vector3(-0.42f, 1.15f, 0.2f), new Vector3(0.4f, 1.75f, -0.1f) })
            {
                k.Cyl(_woodLight, c + new Vector3(post.x, 0.1f, post.z), c + post, 0.1f);
                for (float y = 0.2f; y < post.y - 0.1f; y += 0.075f) k.Ring(_fabricCream, c + new Vector3(post.x, y, post.z), Vector3.up, 0.1f, 0.028f, 12);
                k.Cyl(_fabricCream, c + post, c + post + Vector3.up * 0.1f, 0.42f, -1f, 20, 0.04f);
            }
            k.Cyl(_dark, c + new Vector3(0.7f, 1.8f, -0.1f), c + new Vector3(0.7f, 1.3f, -0.1f), 0.008f, -1f, 5);
            k.Ball(_red, c + new Vector3(0.7f, 1.22f, -0.1f), Vector3.one * 0.18f, 10);
            k.Ball(_fabricBlue, new Vector3(3.9f, 0.22f, -77.9f), Vector3.one * 0.3f, 12);
            k.Build("LivingRoom", _room, _meshes);

            Solid(new Vector3(0f, 0.55f, -70f), new Vector3(2.9f, 1.1f, 1.75f));
            Solid(new Vector3(-5.35f, 0.5f, -75.3f), new Vector3(1.3f, 1f, 3.2f));
            Solid(new Vector3(5.25f, 0.5f, -75.2f), new Vector3(1.3f, 1f, 1.7f));
            Solid(new Vector3(-3.35f, 0.25f, -76.9f), new Vector3(1.1f, 0.5f, 1.1f));
            Solid(new Vector3(-5.9f, 1f, -72.8f), new Vector3(0.5f, 2f, 0.5f));
            Solid(new Vector3(5.5f, 0.9f, -78.2f), new Vector3(1.4f, 1.8f, 1.1f));

            // Radio on a crate
            var r = new PropKit();
            Crate(r, Vector3.zero, 0.7f, 0f);
            r.Box(_woodDark, new Vector3(0f, 0.92f, 0f), new Vector3(0.72f, 0.42f, 0.3f), 0.05f);
            r.Cyl(_fabricCream, new Vector3(-0.16f, 0.92f, -0.14f), new Vector3(-0.16f, 0.92f, -0.17f), 0.14f, -1f, 16);
            r.Box(_bulb, new Vector3(0.18f, 0.99f, -0.155f), new Vector3(0.24f, 0.08f, 0.02f), 0f);
            for (int i = 0; i < 2; i++) r.Cyl(_brass, new Vector3(0.11f + i * 0.14f, 0.84f, -0.14f), new Vector3(0.11f + i * 0.14f, 0.84f, -0.18f), 0.04f, -1f, 10);
            r.Cyl(_steel, new Vector3(0.28f, 1.12f, 0.05f), new Vector3(0.5f, 1.75f, 0.1f), 0.01f, -1f, 5);
            GameObject radio = r.Build("Radio", _room, _meshes);
            radio.transform.SetPositionAndRotation(new Vector3(-5.6f, 0.06f, -78.4f), Quaternion.Euler(0f, -18f, 0f));
            var box = radio.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.6f, 0f);
            box.size = new Vector3(0.8f, 1.2f, 0.8f);
            radio.AddComponent<BunkerRadio>();
        }

        private static void BuildGym()
        {
            var k = new PropKit();
            for (int x = 0; x < 4; x++)
                for (int z = 0; z < 2; z++)
                    k.Box((x + z) % 2 == 0 ? _rubber : _fabricGrey, new Vector3(10.4f + x * 2.0f, Floor + 0.02f, -82.9f + z * 2.0f), new Vector3(1.97f, 0.05f, 1.97f), 0.02f);

            // Dumbbell rack along the wall
            for (int row = 0; row < 2; row++)
            {
                float y = 0.5f + row * 0.48f, x = 19.0f + row * 0.2f;
                k.Box(_dark, new Vector3(x, y, -82.6f), new Vector3(0.42f, 0.06f, 3.0f), 0.02f, Quaternion.Euler(0f, 0f, 14f));
                for (int i = 0; i < 6; i++)
                {
                    Vector3 d = new Vector3(x - 0.02f, y + 0.15f, -83.8f + i * 0.48f);
                    float s = 0.09f + i * 0.012f;
                    k.Cyl(_steel, d + new Vector3(-0.2f, 0f, 0f), d + new Vector3(0.2f, 0f, 0f), 0.03f, -1f, 8);
                    for (int e = -1; e <= 1; e += 2) k.Cyl(i % 3 == 0 ? _red : _black, d + new Vector3(e * 0.13f, 0f, 0f), d + new Vector3(e * 0.26f, 0f, 0f), s, -1f, 6);
                }
            }
            foreach (float z in new[] { -84.05f, -81.15f }) k.Box(_dark, new Vector3(19.15f, 0.6f, z), new Vector3(0.55f, 1.2f, 0.09f), 0.02f);

            // Bench
            k.Box(_red, new Vector3(16.6f, 0.52f, -83.2f), new Vector3(0.52f, 0.14f, 1.7f), 0.06f);
            foreach (float z in new[] { -83.8f, -82.6f }) k.Box(_dark, new Vector3(16.6f, 0.25f, z), new Vector3(0.6f, 0.42f, 0.09f), 0.02f);

            // Frame for the punching bag, tyre, kettlebells
            foreach (float x in new[] { 14.9f, 17.3f })
            {
                k.Box(_amber, new Vector3(x, 1.45f, -79.7f), new Vector3(0.13f, 2.9f, 0.13f), 0.02f);
                k.Box(_dark, new Vector3(x, 0.06f, -79.7f), new Vector3(0.2f, 0.1f, 1.3f), 0.02f);
            }
            k.Box(_amber, new Vector3(16.1f, 2.85f, -79.7f), new Vector3(2.6f, 0.13f, 0.13f), 0.02f);
            k.Ring(_rubber, new Vector3(9.3f, 0.2f, -80.0f), Vector3.up, 0.52f, 0.2f, 24);
            for (int i = 0; i < 3; i++)
            {
                Vector3 b = new Vector3(10.2f + i * 0.5f, 0.2f, -84.4f);
                k.Ball(i == 1 ? _red : _black, b, Vector3.one * (0.32f + i * 0.03f), 12);
                k.Ring(_steel, b + Vector3.up * 0.2f, Vector3.right, 0.1f, 0.025f, 14);
            }
            k.Build("Gym", _room, _meshes);

            var bag = new PropKit();
            bag.Cyl(_dark, Vector3.zero, new Vector3(0f, -0.45f, 0f), 0.02f, -1f, 6);
            bag.Cyl(_red, new Vector3(0f, -0.45f, 0f), new Vector3(0f, -1.8f, 0f), 0.3f, -1f, 20, 0.08f);
            foreach (float y in new[] { -0.72f, -1.5f }) bag.Cyl(_black, new Vector3(0f, y, 0f), new Vector3(0f, y - 0.1f, 0f), 0.308f, -1f, 20);
            GameObject hung = bag.Build("PunchingBag", _room, _meshes);
            hung.transform.position = new Vector3(16.1f, 2.8f, -79.7f);
            var swing = hung.AddComponent<Spinner>();
            swing.axis = new Vector3(0.4f, 0f, 1f).normalized;
            swing.swingAngle = 5f;

            Sign("Gym", new Vector3(12.6f, 2.75f, -79.5f), 2.4f, 0.8f, 1.6f, posts: 2.4f);
            Npc("NPC_Ta", BunkerRole.TrainerTa, new Vector3(13.2f, 0.09f, -81.9f), 196f);
            Solid(new Vector3(13.2f, 0.8f, -81.9f), new Vector3(0.9f, 1.6f, 0.9f));
            Solid(new Vector3(19.1f, 0.7f, -82.6f), new Vector3(0.9f, 1.4f, 3.2f));
            Solid(new Vector3(16.6f, 0.3f, -83.2f), new Vector3(0.6f, 0.6f, 1.7f));
            Solid(new Vector3(16.1f, 1.2f, -79.7f), new Vector3(2.7f, 2.4f, 0.7f));
            Solid(new Vector3(9.3f, 0.2f, -80.0f), new Vector3(1.3f, 0.4f, 1.3f));
        }

        /// <summary>Shooting range between the living room and the garden: fire line on the left, three cats on springs, sandbags.</summary>
        private static void BuildRange()
        {
            var k = new PropKit();
            k.Box(_rubber, new Vector3(-2.3f, Floor + 0.015f, -81.8f), new Vector3(1.5f, 0.04f, 2.9f), 0.015f);
            k.Picture(_lane, new Vector3(-1.4f, Floor + 0.007f, -81.8f), 3.2f, 0.16f, Quaternion.Euler(90f, 90f, 0f)); // toe line
            foreach (float z in new[] { -83.4f, -80.2f })
                for (int i = 0; i < 2; i++)
                    k.Picture(_lane, new Vector3(0.75f + i * 4.3f, Floor + 0.007f, z), 4.3f, 0.11f, Quaternion.Euler(90f, 0f, 0f));

            // Sandbags that stop what goes past
            for (int row = 0; row < 5; row++)
                for (int i = 0; i < (row == 4 ? 3 : 4 - row % 2); i++)
                {
                    float z = -83.0f + i * 0.93f + (row % 2 == 1 ? 0.465f : 0f) + (row == 4 ? 0.4f : 0f), lean = (row * 5 + i * 3) % 4 * 1.6f - 2.4f;
                    Vector3 p = new Vector3(8.0f + (row + i) % 2 * 0.05f, 0.19f + row * 0.25f, z);
                    k.Box((row + i) % 3 == 0 ? _fabricCream : _fabricSage, p, new Vector3(0.62f, 0.28f, 0.98f), 0.12f, Quaternion.Euler(0f, lean, lean * 0.6f));
                    if (row < 2) k.Box((row + i) % 3 == 1 ? _fabricCream : _fabricSage, p + new Vector3(0.52f, 0f, 0.1f), new Vector3(0.6f, 0.27f, 0.95f), 0.12f, Quaternion.Euler(0f, -lean, 0f));
                }
            Solid(new Vector3(8.15f, 0.7f, -81.55f), new Vector3(0.95f, 1.4f, 3.9f));

            // Rounds and a rag at the fire line
            Crate(k, new Vector3(-2.4f, 0f, -83.95f), 0.72f, 8f);
            AmmoBox(k, new Vector3(-2.5f, 0.72f, -83.88f), _olive);
            AmmoBox(k, new Vector3(-2.25f, 0.72f, -84.1f), _red);
            Solid(new Vector3(-2.4f, 0.4f, -83.95f), new Vector3(0.8f, 0.8f, 0.8f));

            HangingLamp(k, new Vector3(3.2f, 3.6f, -82.4f), Palette.BulbWork, 24f, false, 0f);
            Cable(k, new Vector3(13.6f, 4.35f, -82.6f), new Vector3(3.2f, 4.05f, -82.4f));

            k.Build("Range", _room, _meshes);
            BuildStationSlot(StationId.Range, "Range", "Trường Bắn", new Vector3(-4.75f, 0f, -83.3f), 2f, 1f);
        }

        /// <summary>Foot with a spring in the shared mesh, and the cat above it, which can swing. Turned halfway to the camera.</summary>
        private static void Target(PropKit foot, int number, Vector3 pos, float toughness, int armorTier)
        {
            const float hinge = 0.34f;
            Quaternion turn = Quaternion.Euler(0f, 52f, 0f);
            foot.At(pos, turn);
            foot.Box(_dark, new Vector3(0f, 0.1f, 0.05f), new Vector3(0.95f, 0.1f, 0.62f), 0.025f);
            for (int s = -1; s <= 1; s += 2)
            {
                foot.Box(_amber, new Vector3(s * 0.2f, 0.25f, 0.02f), new Vector3(0.07f, 0.28f, 0.22f), 0.02f);
                foot.Cyl(_steel, new Vector3(s * 0.38f, 0.14f, -0.14f), new Vector3(s * 0.38f, 0.18f, -0.14f), 0.035f, -1f, 6);
            }
            foot.Cyl(_steel, new Vector3(-0.27f, hinge, 0.02f), new Vector3(0.27f, hinge, 0.02f), 0.035f, -1f, 10);
            for (int i = 0; i < 5; i++) foot.Ring(_steel, new Vector3(0f, 0.17f + i * 0.035f, 0.2f), Vector3.up, 0.07f, 0.014f, 12);
            foot.At(0f, 0f, 0f);

            var k = new PropKit();
            k.Box(_dark, new Vector3(0f, 0.22f, 0.07f), new Vector3(0.12f, 0.5f, 0.06f), 0.02f);
            k.Prism(_woodDark, CatOutline(1f), 0.01f, 0.08f, 0.025f);
            k.Prism(_cream, CatOutline(0.88f), -0.04f, 0.04f, 0.015f);
            float face = -0.062f;
            if (armorTier > 0)
            {
                k.Box(_steel, new Vector3(0f, 0.55f, -0.075f), new Vector3(0.86f, 0.56f, 0.05f), 0.025f);
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sy = -1; sy <= 1; sy += 2) k.Cyl(_dark, new Vector3(sx * 0.36f, 0.55f + sy * 0.21f, -0.09f), new Vector3(sx * 0.36f, 0.55f + sy * 0.21f, -0.115f), 0.03f, -1f, 6);
                face = -0.1f;
            }
            Material[] rings = { _red, _cream, _red, _amber };
            for (int i = 0; i < rings.Length; i++)
                k.Cyl(rings[i], new Vector3(0f, 0.56f, face + 0.02f), new Vector3(0f, 0.56f, face - 0.01f * (i + 1)), 0.25f - i * 0.065f, -1f, 26, 0.004f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Ball(_black, new Vector3(s * 0.12f, 1.14f, -0.062f), new Vector3(0.075f, 0.1f, 0.03f), 10);
                for (int w = 0; w < 2; w++) k.Box(_black, new Vector3(s * 0.19f, 1.03f - w * 0.045f, -0.063f), new Vector3(0.13f, 0.012f, 0.01f), 0f, Quaternion.Euler(0f, 0f, s * (8f - w * 16f)));
            }
            k.Ball(_red, new Vector3(0f, 1.05f, -0.065f), new Vector3(0.06f, 0.045f, 0.03f), 8);

            GameObject body = k.Build("PracticeTarget_" + number, _room, _meshes);
            body.transform.SetPositionAndRotation(pos + Vector3.up * hinge, turn);
            var box = body.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 0.75f, 0f);
            box.size = new Vector3(0.95f, 1.4f, 0.2f);
            var target = body.AddComponent<PracticeTarget>();
            target.toughness = toughness;
            target.armorTier = armorTier;
        }

        /// <summary>Head with ears, neck and shoulders of a sitting cat, scaled about the chest.</summary>
        private static List<Vector2> CatOutline(float scale)
        {
            var half = new[] { new Vector2(0.3f, 0.12f), new Vector2(0.45f, 0.2f), new Vector2(0.5f, 0.42f), new Vector2(0.47f, 0.68f), new Vector2(0.36f, 0.82f), new Vector2(0.23f, 0.88f), new Vector2(0.31f, 0.98f), new Vector2(0.35f, 1.12f), new Vector2(0.36f, 1.46f), new Vector2(0.15f, 1.31f) };
            var middle = new Vector2(0f, 0.75f);
            var points = new List<Vector2>();
            foreach (Vector2 p in half) points.Add(middle + (p - middle) * scale);
            for (int i = half.Length - 1; i >= 0; i--) points.Add(middle + (new Vector2(-half[i].x, half[i].y) - middle) * scale);
            return points;
        }

        private static void BuildBedsAndGarden()
        {
            var k = new PropKit();
            Bed(k, new Vector3(-14.6f, 0f, -84.4f), _fabricBlue);
            Bed(k, new Vector3(-10.9f, 0f, -84.4f), _fabricRust);
            Crate(k, new Vector3(-12.75f, 0f, -85.4f), 0.6f, 6f);
            k.Cyl(_brass, new Vector3(-12.75f, 0.6f, -85.4f), new Vector3(-12.75f, 0.66f, -85.4f), 0.12f);
            k.Ball(_bulb, new Vector3(-12.75f, 0.78f, -85.4f), new Vector3(0.2f, 0.26f, 0.2f), 10);
            k.Box(_fabricCream, new Vector3(-12.75f, Floor + 0.01f, -83.2f), new Vector3(1.7f, 0.03f, 1.2f), 0.01f);
            k.Box(_woodDark, new Vector3(-8.6f, 0.4f, -85.6f), new Vector3(1.3f, 0.7f, 0.7f), 0.05f); // trunk
            k.Box(_brass, new Vector3(-8.6f, 0.5f, -85.24f), new Vector3(0.16f, 0.16f, 0.04f), 0.02f);

            // Catnip garden in old crates under a grow lamp
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = new Vector3(-2.6f + i * 2.2f, 0f, -85.2f);
                k.Box(_woodLight, p + new Vector3(0f, 0.3f, 0f), new Vector3(1.9f, 0.5f, 1.1f), 0.03f);
                k.Box(_soil, p + new Vector3(0f, 0.53f, 0f), new Vector3(1.75f, 0.1f, 0.95f), 0.03f);
                for (int s = 0; s < 8; s++)
                {
                    Vector3 q = p + new Vector3(-0.66f + s % 4 * 0.44f, 0.58f, -0.22f + s / 4 * 0.44f);
                    float h = 0.26f + (s * 7 + i * 3) % 5 * 0.05f;
                    k.Cyl(_leaf, q, q + Vector3.up * h, 0.02f, -1f, 5);
                    for (int l = 0; l < 5; l++)
                    {
                        float a = l * 1.256f + s;
                        k.Ball(_leaf, q + new Vector3(Mathf.Cos(a) * 0.12f, h * (0.45f + l * 0.12f), Mathf.Sin(a) * 0.12f), new Vector3(0.21f, 0.05f, 0.15f), 6);
                    }
                    if (i == 1) k.Ball(_red, q + new Vector3(0.09f, h * 0.8f, -0.08f), Vector3.one * 0.12f, 8); // tomatoes
                    else k.Ball(_bulbPink, q + Vector3.up * (h + 0.05f), new Vector3(0.07f, 0.14f, 0.07f), 6);
                }
            }
            for (int s = -1; s <= 1; s += 2) k.Cyl(_dark, new Vector3(-0.4f + s * 3.5f, 0f, -85.2f), new Vector3(-0.4f + s * 3.5f, 1.75f, -85.2f), 0.035f, -1f, 8);
            k.Box(_dark, new Vector3(-0.4f, 1.78f, -85.2f), new Vector3(7.1f, 0.08f, 0.24f), 0.02f);
            k.Box(_bulbPink, new Vector3(-0.4f, 1.73f, -85.2f), new Vector3(6.6f, 0.04f, 0.14f), 0.01f);
            k.Cyl(_teal, new Vector3(4.4f, 0.05f, -85.3f), new Vector3(4.4f, 1.15f, -85.3f), 0.5f, -1f, 20, 0.04f); // rain barrel
            k.Ring(_dark, new Vector3(4.4f, 0.4f, -85.3f), Vector3.up, 0.5f, 0.03f, 22);
            k.Ring(_dark, new Vector3(4.4f, 0.85f, -85.3f), Vector3.up, 0.5f, 0.03f, 22);
            k.Cyl(_amber, new Vector3(5.5f, 0.05f, -85.0f), new Vector3(5.5f, 0.38f, -85.0f), 0.17f, -1f, 14); // watering can
            k.Cyl(_amber, new Vector3(5.62f, 0.15f, -85.0f), new Vector3(5.95f, 0.45f, -85.05f), 0.035f, -1f, 8);
            k.Build("BedsAndGarden", _room, _meshes);

            PointLight("GrowLight", new Vector3(-0.4f, 1.6f, -84.8f), Palette.CatnipPurple, 6f, 5.5f);
            Solid(new Vector3(-14.6f, 0.4f, -84.4f), new Vector3(1.9f, 0.8f, 3f));
            Solid(new Vector3(-10.9f, 0.4f, -84.4f), new Vector3(1.9f, 0.8f, 3f));
            Solid(new Vector3(-0.4f, 0.4f, -85.2f), new Vector3(6.6f, 0.8f, 1.2f));
            Solid(new Vector3(4.6f, 0.6f, -85.3f), new Vector3(1.3f, 1.2f, 1.1f));
            Solid(new Vector3(-8.6f, 0.4f, -85.6f), new Vector3(1.3f, 0.8f, 0.8f));
            Solid(new Vector3(0f, 1f, South - 0.4f), new Vector3(41f, 2f, 0.8f));
        }

        private static void BuildLampsAndCables()
        {
            var k = new PropKit();
            // Hanging lamps: position, light strength, casts shadows
            HangingLamp(k, new Vector3(0f, 3.9f, -73.4f), Palette.BulbWarm, 40f, true, 0f);
            HangingLamp(k, new Vector3(-15.2f, 3.7f, -76.2f), Palette.BulbWarm, 20f, false, 9f);
            HangingLamp(k, new Vector3(14.4f, 3.7f, -74.6f), Palette.BulbWarm, 27f, true, 0f);
            HangingLamp(k, new Vector3(13.6f, 3.9f, -82.6f), Palette.BulbWork, 30f, false, 0f);
            HangingLamp(k, new Vector3(-12.8f, 3.4f, -83.8f), Palette.BulbWarm, 15f, false, 0f);
            HangingLamp(k, new Vector3(-13.6f, 3.3f, -70.1f), Palette.BulbWarm, 26f, true, 0f);
            HangingLamp(k, new Vector3(11.2f, 3.3f, -70.1f), Palette.BulbWork, 24f, false, 0f);
            Cable(k, new Vector3(West, 4.2f, -76.2f), new Vector3(-15.2f, 4.15f, -76.2f), new Vector3(0f, 4.35f, -73.4f), new Vector3(14.4f, 4.15f, -74.6f), new Vector3(East, 4.2f, -74.6f));
            Cable(k, new Vector3(West, 4.0f, -83.8f), new Vector3(-12.8f, 3.85f, -83.8f));
            Cable(k, new Vector3(13.6f, 4.35f, -82.6f), new Vector3(East, 4.2f, -82.6f));
            Cable(k, new Vector3(-13.6f, 3.62f, North), new Vector3(-13.6f, 3.75f, -70.1f));
            Cable(k, new Vector3(11.2f, 3.62f, North), new Vector3(11.2f, 3.75f, -70.1f));
            foreach (var a in new[] { new Vector3(West, 0f, -76.2f), new Vector3(East, 0f, -74.6f), new Vector3(West, 0f, -83.8f), new Vector3(East, 0f, -82.6f) })
                k.Cyl(_dark, new Vector3(a.x, WallTop, a.z), new Vector3(a.x, 4.25f, a.z), 0.05f, -1f, 8);

            // Fairy lights sagging over the living room
            Vector3 f0 = new Vector3(-7.4f, 3.75f, -71.6f), f1 = new Vector3(7.4f, 3.75f, -71.6f);
            Vector3 prev = f0;
            for (int i = 1; i <= 24; i++)
            {
                float t = i / 24f;
                Vector3 p = Vector3.Lerp(f0, f1, t) + Vector3.down * (Mathf.Sin(t * Mathf.PI * 2f) * Mathf.Sin(t * Mathf.PI * 2f) * 0.55f);
                k.Cyl(_dark, prev, p, 0.012f, -1f, 5);
                if (i % 2 == 0 && i < 24) k.Ball(i % 6 == 0 ? _bulbPink : i % 4 == 0 ? _bulbCool : _bulb, p + Vector3.down * 0.07f, Vector3.one * 0.12f, 8);
                prev = p;
            }
            foreach (Vector3 f in new[] { f0, f1 }) k.Cyl(_woodDark, new Vector3(f.x, 0.05f, f.z), f + Vector3.up * 0.05f, 0.05f, -1f, 8);
            k.Cyl(_woodDark, new Vector3(0f, 3.75f, -71.6f), new Vector3(0f, 4.36f, -73.4f), 0.012f, -1f, 5);
            k.Build("LampsAndCables", _room, _meshes);
            PointLight("FloorLamp", new Vector3(-5.6f, 2.3f, -73.0f), Palette.BulbWarm, 5f, 6f);
            foreach (Vector3 f in new[] { f0, f1 }) Solid(new Vector3(f.x, 1.5f, f.z), new Vector3(0.2f, 3f, 0.2f));

            // Extractor fan above the workshop end of the wall
            var frame = new PropKit();
            frame.At(17.6f, 2.45f, North - 0.2f);
            frame.Box(_black, new Vector3(0f, 0f, 0.06f), new Vector3(1.5f, 1.5f, 0.1f), 0.02f);
            frame.Ring(_dark, new Vector3(0f, 0f, -0.02f), Vector3.forward, 0.7f, 0.09f, 28);
            frame.Build("FanFrame", _room, _meshes);
            var blades = new PropKit();
            blades.Cyl(_steel, new Vector3(0f, 0f, 0.05f), new Vector3(0f, 0f, -0.1f), 0.12f);
            for (int i = 0; i < 5; i++)
            {
                Quaternion q = Quaternion.Euler(0f, 0f, i * 72f);
                blades.Box(_steel, q * new Vector3(0f, 0.36f, 0f), new Vector3(0.24f, 0.52f, 0.02f), 0.01f, q * Quaternion.Euler(0f, 28f, 0f));
            }
            GameObject fan = blades.Build("FanBlades", _room, _meshes);
            fan.transform.position = new Vector3(17.6f, 2.45f, North - 0.24f);
            fan.AddComponent<Spinner>().degreesPerSecond = 210f;
        }

        private static void BuildAir()
        {
            Particles("DustMotes", new Vector3(0f, 1.9f, -75f), new Vector3(34f, 3f, 18f), 11f, 8f, 0.05f, new Vector2(0.03f, 0.075f), Fade(Palette.BulbWarm, 0.42f), 1f, drift: 0.16f);
            Particles("ShaftMotes", new Vector3(-6.9f, 2.4f, -66.1f), new Vector3(1.1f, 4f, 1.1f), 7f, 5f, 0.04f, new Vector2(0.03f, 0.06f), Fade(Palette.ShaftDaylight, 0.7f), 1f, drift: 0.12f);
            ParticleSystem drip = Particles("Drips", new Vector3(-7.4f, 4.3f, -66.2f), new Vector3(0.5f, 0.01f, 0.4f), 1.3f, 0.95f, 0f, new Vector2(0.035f, 0.05f), Fade(Palette.ShaftDaylight, 0.8f), 1f);
            var main = drip.main;
            main.gravityModifier = 0.95f;
            var r = drip.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.05f;
            r.lengthScale = 1.5f;
        }

        // ------------------------------------------------------------------ furniture

        private static void Mannequin(PropKit k, Vector3 p, Material vest, Material helmet)
        {
            k.Cyl(_dark, p + Vector3.up * 0.05f, p + Vector3.up * 0.1f, 0.34f, -1f, 18);
            k.Cyl(_woodDark, p + Vector3.up * 0.1f, p + Vector3.up * 1.8f, 0.045f, -1f, 8);
            k.Ball(_fabricCream, p + Vector3.up * 1.12f, new Vector3(0.58f, 0.82f, 0.44f), 14);
            k.Box(vest, p + new Vector3(0f, 1.14f, 0f), new Vector3(0.66f, 0.6f, 0.52f), 0.09f);
            foreach (float x in new[] { -0.2f, 0f, 0.2f }) k.Box(vest, p + new Vector3(x, 0.98f, -0.29f), new Vector3(0.17f, 0.22f, 0.1f), 0.03f);
            for (int s = -1; s <= 1; s += 2) k.Box(_dark, p + new Vector3(s * 0.19f, 1.42f, 0f), new Vector3(0.11f, 0.12f, 0.5f), 0.03f);
            k.Ball(_fabricCream, p + Vector3.up * 1.78f, new Vector3(0.36f, 0.4f, 0.38f), 12);
            k.Ball(helmet, p + Vector3.up * 1.9f, new Vector3(0.52f, 0.36f, 0.54f), 14);
            for (int s = -1; s <= 1; s += 2) k.Box(helmet, p + new Vector3(s * 0.15f, 2.08f, 0f), new Vector3(0.13f, 0.16f, 0.07f), 0.02f, Quaternion.Euler(0f, 0f, s * -14f)); // room for ears
        }

        private static void ToolWall(PropKit k, float x)
        {
            float z = North - 0.25f;
            for (int i = 0; i < 5; i++) // spanners, small to large
            {
                float h = 0.32f + i * 0.07f;
                Vector3 p = new Vector3(x - 2.2f + i * 0.24f, 2.8f, z);
                k.Box(_steel, p + Vector3.down * h * 0.5f, new Vector3(0.05f, h, 0.025f), 0.01f);
                k.Ring(_steel, p, Vector3.forward, 0.055f, 0.02f, 10);
                k.Ring(_steel, p + Vector3.down * h, Vector3.forward, 0.05f, 0.02f, 10);
            }
            for (int i = 0; i < 2; i++) // hammers
            {
                Vector3 p = new Vector3(x - 0.75f + i * 0.42f, 2.78f, z);
                k.Box(i == 0 ? _dark : _red, p, new Vector3(0.3f, 0.12f, 0.1f), 0.02f);
                k.Cyl(_woodLight, p, p + Vector3.down * 0.62f, 0.03f, -1f, 8);
            }
            k.Box(_steel, new Vector3(x + 0.55f, 2.66f, z), new Vector3(0.8f, 0.24f, 0.02f), 0.005f, Quaternion.Euler(0f, 0f, -9f)); // saw
            k.Box(_woodLight, new Vector3(x + 1.03f, 2.6f, z), new Vector3(0.2f, 0.26f, 0.06f), 0.03f);
            for (int i = 0; i < 6; i++) // screwdrivers
            {
                Vector3 p = new Vector3(x - 0.75f + i * 0.2f, 2.02f, z);
                k.Cyl(i % 2 == 0 ? _red : _amber, p, p + Vector3.down * 0.17f, 0.036f, -1f, 8);
                k.Cyl(_steel, p + Vector3.down * 0.17f, p + Vector3.down * 0.4f, 0.013f, -1f, 6);
            }
            k.Ring(_amber, new Vector3(x + 1.75f, 2.6f, z), Vector3.forward, 0.25f, 0.055f, 22); // hose
            k.Ring(_amber, new Vector3(x + 1.75f, 2.6f, z - 0.05f), Vector3.forward, 0.2f, 0.055f, 22);
            k.Box(_dark, new Vector3(x + 1.6f, 1.78f, z - 0.06f), new Vector3(1.3f, 0.06f, 0.24f), 0.01f);
            for (int i = 0; i < 5; i++) k.Cyl(i % 3 == 0 ? _red : i % 3 == 1 ? _teal : _amber, new Vector3(x + 1.12f + i * 0.24f, 1.81f, z - 0.06f), new Vector3(x + 1.12f + i * 0.24f, 2.07f, z - 0.06f), 0.075f, -1f, 12); // spray cans
            k.Picture(_paper, new Vector3(x - 1.75f, 1.9f, z + 0.03f), 0.75f, 0.55f, Quaternion.Euler(0f, 0f, 3f));
        }

        // ------------------------------------------------------------------ lights, signs, effects

        // ------------------------------------------------------------------ gameplay hooks

        private static void Station(string name, string label, int tab, Vector3 center, Vector3 size)
        {
            BoxCollider box = Solid(center, size, name);
            var st = box.gameObject.AddComponent<BunkerStation>();
            st.stationLabel = label;
            st.targetTabIndex = tab;
        }

        private static BunkerNpc Npc(string name, BunkerRole role, Vector3 pos, float yaw)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_room, false);
            go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, yaw, 0f));
            var npc = go.AddComponent<BunkerNpc>();
            npc.role = role;
            return npc;
        }

        /// <summary>Dark earth around the room, so the bunker reads as a cutaway below ground.</summary>
        private static GameObject BuildEarth(Transform hub)
        {
            var k = new PropKit();
            k.Box(_earth, new Vector3(0f, 1.75f, -57.5f), new Vector3(140f, 3.5f, 11.6f), 0f);
            k.Box(_earth, new Vector3(0f, 4f, -45f), new Vector3(140f, 8f, 20f), 0f);
            for (int s = -1; s <= 1; s += 2) k.Box(_earth, new Vector3(s * (WingEdge + 24.6f), 1.75f, -83f), new Vector3(48.8f, 3.5f, 60f), 0f);
            for (int s = -1; s <= 1; s += 2)
                k.Box(_earth, new Vector3(s * 26.7f, 1.75f, North + 0.8f), new Vector3(12.4f, 3.5f, 1.4f), 0f);
            BuildSouthCut(k);
            GameObject earth = k.Build("EarthCutaway", hub, _meshes, false);
            earth.SetActive(false);
            return earth;
        }

        /// <summary>The side cut open towards the camera: slab edge, old footing, and the ground under it with what got buried there.</summary>
        private static void BuildSouthCut(PropKit k)
        {
            const float face = South - 0.95f;
            k.Box(_concrete, new Vector3(0f, -0.42f, South - 0.7f), new Vector3(64.4f, 0.95f, 0.7f), 0.05f);
            k.Box(_hazard, new Vector3(0f, 0.065f, South - 0.72f), new Vector3(64.4f, 0.02f, 0.3f), 0f);
            k.Box(_soil, new Vector3(0f, -6.8f, face + 0.4f), new Vector3(140f, 12f, 1f), 0f);
            for (int i = -4; i < 18; i++)
                k.Box(_brick, new Vector3(-19.6f + i * 3.02f, -1.2f, face - 0.12f), new Vector3(1.5f, 0.66f, 0.5f), 0.04f);

            // Main water pipe with flanges, and a thin one that dips under it
            k.Tube(_rust, 0.2f, new Vector3(-30f, -2.0f, face - 0.3f), new Vector3(30f, -2.0f, face - 0.3f));
            for (int i = 0; i < 9; i++)
                k.Cyl(_dark, new Vector3(-20f + i * 5f, -2.0f, face - 0.3f), new Vector3(-19.82f + i * 5f, -2.0f, face - 0.3f), 0.29f, -1f, 12);
            k.Tube(_teal, 0.08f, new Vector3(-30f, -2.55f, face - 0.2f), new Vector3(-7f, -2.55f, face - 0.2f), new Vector3(-7f, -3.1f, face - 0.2f), new Vector3(30f, -3.1f, face - 0.2f));

            var rng = new System.Random(77);
            float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
            for (int i = 0; i < 70; i++)
            {
                float size = R(0.18f, 0.62f);
                k.Ball(i % 3 == 0 ? _wall : _concrete, new Vector3(R(-23f, 23f), R(-4.6f, -1.55f), face), new Vector3(size * 1.4f, size, size * 0.8f), 7);
            }

            // A fish from long before the city: every cat's favourite dig site
            var fish = new Vector3(6.6f, -2.65f, face - 0.16f);
            k.Ball(_cream, fish + Vector3.left * 0.62f, new Vector3(0.42f, 0.36f, 0.12f), 10);
            k.Ball(_dark, fish + new Vector3(-0.68f, 0.05f, -0.06f), new Vector3(0.09f, 0.09f, 0.05f), 8);
            k.Box(_cream, fish, new Vector3(1.2f, 0.06f, 0.08f), 0.01f);
            for (int i = 0; i < 6; i++) k.Box(_cream, fish + Vector3.right * (-0.32f + i * 0.15f), new Vector3(0.05f, 0.46f - i * 0.05f, 0.07f), 0.01f, Quaternion.Euler(0f, 0f, 14f));
            for (int s = -1; s <= 1; s += 2) k.Box(_cream, fish + new Vector3(0.7f, s * 0.12f, 0f), new Vector3(0.36f, 0.07f, 0.07f), 0.01f, Quaternion.Euler(0f, 0f, s * 38f));

            foreach (float x in new[] { -13f, 0f, 13f }) SouthCutLight(x);
        }

        private static void SouthCutLight(float x)
        {
            Light l = SpotLight("CutLight", new Vector3(x, 0.6f, South - 5.15f), Palette.BulbWarm, 26f, 11f, 120f, false);
            l.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -2.6f, 4.2f));
        }

        /// <summary>What the bunker looks like from the street: a flat concrete roof with vents.</summary>
        private static GameObject BuildRoof(Transform hub)
        {
            var k = new PropKit();
            k.Box(_concrete, new Vector3(0f, 3.75f, -75.6f), new Vector3(42.6f, 0.3f, 24.4f), 0.05f);
            k.Box(_wall, new Vector3(0f, 3.93f, -63.7f), new Vector3(42.8f, 0.22f, 0.5f), 0.03f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_wall, new Vector3(s * 21.2f, 3.93f, -75.6f), new Vector3(0.5f, 0.22f, 24.4f), 0.03f);
                k.Box(_cream, new Vector3(s * 9f, 4.4f, -67.5f), new Vector3(2.0f, 1.0f, 1.5f), 0.06f);
                for (int i = 0; i < 5; i++) k.Box(_dark, new Vector3(s * 9f, 4.1f + i * 0.16f, -66.73f), new Vector3(1.7f, 0.06f, 0.04f), 0.01f);
                k.Cyl(_rust, new Vector3(s * 14f, 3.9f, -69f), new Vector3(s * 14f, 5.0f, -69f), 0.22f);
                k.Cyl(_rust, new Vector3(s * 14f, 5.05f, -69f), new Vector3(s * 14f, 5.3f, -69f), 0.42f, 0.08f);
            }
            k.Box(_hazard, new Vector3(0f, 4.06f, -63.7f), new Vector3(9.6f, 0.06f, 0.7f), 0f);
            GameObject roof = k.Build("Roof", hub, _meshes);
            roof.SetActive(false);
            return roof;
        }

        private static void BuildVolume()
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom = profile.Add<Bloom>();
            bloom.intensity.Override(0.55f);
            bloom.threshold.Override(1.0f);
            bloom.scatter.Override(0.62f);
            var vig = profile.Add<Vignette>();
            vig.intensity.Override(0.27f);
            vig.smoothness.Override(0.45f);
            var grade = profile.Add<ColorAdjustments>();
            grade.postExposure.Override(0.55f);
            grade.contrast.Override(10f);
            grade.saturation.Override(8f);
            AssetDatabase.DeleteAsset(VolumePath);
            AssetDatabase.CreateAsset(profile, VolumePath);
            foreach (var c in profile.components) AssetDatabase.AddObjectToAsset(c, profile);

            var go = new GameObject("Volume_Bunker");
            go.transform.SetParent(_room, false);
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true; // only on while the interior is
            vol.priority = 10f;
            vol.sharedProfile = profile;
        }

    }
}
#endif
