#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The places around the old middle: petrol station, army store, timber yard with the den, boat landing, and the
    // medical store beside the lake house. Everything stands beside the trails that were there first.
    public static partial class RungCamBuilder
    {
        /// <summary>Open ground without trees between the houses of a place.</summary>
        private static readonly Rect[] Yards =
        {
            new Rect(68f, -91.5f, 30f, 17f), new Rect(94f, -100f, 9f, 24f), new Rect(95f, -67f, 14f, 9f), // petrol station and the coach
            new Rect(56f, 99f, 33f, 12f), new Rect(-114f, 90f, 19f, 17f), new Rect(-85f, 74f, 20f, 24f),   // army store, den, timber yard
            new Rect(-117.5f, -92f, 17f, 28f), new Rect(-116f, -104f, 11f, 12f), new Rect(-96f, 4.5f, 8f, 5.5f), new Rect(-73.4f, 61f, 5.2f, 8f), new Rect(-44.4f, 107f, 8.8f, 11.6f),
            new Rect(-107f, -112.6f, 10f, 14f), new Rect(-67.5f, 109f, 10f, 12.5f)  // landing, door of the medical store, gate of the camp, blockhouse, F3 and F4
        };

        private static bool InOutskirts(Vector3 p)
        {
            for (int i = RungCamLayout.CoreZones; i < Map.zones.Length; i++)
                if (Map.zones[i].Contains(p)) return true;
            return RungCamLayout.MedRoomFloor.Contains(new Vector2(p.x, p.z));
        }

        private static void BuildOutskirts()
        {
            int before = Taken.Count;
            System.Random dice = _rng; // what comes after this keeps the dice it always had
            _rng = new System.Random(1231);
            BuildPetrolStation();
            BuildArmyStore();
            BuildTimberYard();
            BuildDen();
            BuildLanding();
            BuildMedicalStore();
            BuildSecrets();
            ExitScenery(F3);
            Prop(F3.x, F3.y + 6.3f, 0f, CulvertMound, new Vector3(6.4f, 2.4f, 2.6f), "Culvert_Mound");
            ExitScenery(F4);
            foreach (var (x, z) in new[] { (81.4f, -79.4f), (96f, -89.6f), (70.4f, -89.6f), (67.4f, 104.8f), (88.8f, 103.4f), (-79.4f, 82f), (-98.4f, 106.4f), (-107.4f, -79f), (-103f, -95f), (-94.8f, 7f), (-97.6f, -104.6f), (-67.4f, 112.6f) })
            {
                float y = Map.Top(x, z);
                Place(Shared("StormLantern", StormLantern), "LampPost", _room, new Vector3(x, y, z), 0f, Vector3.one);
                Block("LampPost", x, y, z, 0f, new Vector3(0.24f, 2.3f, 0.24f));
                Lantern(new Vector3(x, y + 2.35f, z - 0.55f));
            }
            _rng = dice;
            Late.AddRange(Taken.GetRange(before, Taken.Count - before));
            Taken.RemoveRange(before, Taken.Count - before);
        }

        /// <summary>A house without a southern wall and the lamp under its roof.</summary>
        private static void House(string name, Vector2 at, float w, float d, System.Action<PropKit> model, float roofFrom, float roofTo, float height = 3.5f)
        {
            Building(name, at.x, at.y, model, Span(-w * 0.5f, w * 0.5f, 0f, height, roofFrom, roofTo));
            HutWalls(name, at.x, at.y, w, d);
            Lantern(On(at.x, at.y + 0.4f, 2.2f), 10f, 12f);
        }

        // ------------------------------------------------------------------ petrol station

        private static void BuildPetrolStation()
        {
            Vector2 roof = RungCamLayout.GasRoof;
            Prop(roof.x, roof.y, 0f, PumpIsland, new Vector3(9f, 0.16f, 1.3f), "Pump_Island");
            foreach (float s in new[] { -5.4f, 5.4f }) Prop(roof.x + s, roof.y, 0f, CanopyPost, new Vector3(0.5f, 4f, 0.5f), "Canopy_Post");
            var k = new PropKit();
            ForestCanopy(k);
            GameObject canopy = k.Build("ForestCanopy", _room, _meshes);
            canopy.transform.position = new Vector3(roof.x, 4f, roof.y);
            Veil(canopy.transform, new Bounds(new Vector3(roof.x, 2.5f, roof.y), new Vector3(13f, 5f, 7.5f)));
            foreach (float s in new[] { -3f, 3f }) Lantern(new Vector3(roof.x + s, 3.5f, roof.y - 1f), 12f, 14f);
            for (int i = 0; i < 30; i++) // what is left of the forecourt
            {
                float x = roof.x + V(i * 3 + 700, -9f, 9f), z = roof.y + V(i * 5 + 700, -4.6f, 6f);
                if (Mathf.Abs(z - roof.y) < 1.4f && Mathf.Abs(x - roof.x) < 6f) continue;
                Put(x, z).Box(i % 4 == 0 ? _patch : _asphalt, new Vector3(0f, -0.02f, 0f), new Vector3(V(i * 7, 1.8f, 3.4f), 0.1f, V(i * 9, 1.8f, 3.2f)), 0.03f, Quaternion.Euler(V(i * 11, -1.2f, 1.2f), V(i * 13, -30f, 30f), V(i * 15, -1.2f, 1.2f)));
                Taken.Add(new Vector3(x, z, 0.8f));
            }
            GroundDecal(_wetPatch, 84f, -86.4f, 2.6f, 2f, 30f, 0.05f);

            House("GasShop", RungCamLayout.GasShop, 8f, 6f, GasShop, 0.8f, 3.4f);
            House("ForestGarage", RungCamLayout.Garage, 10f, 7f, ForestGarage, 0.9f, 3.9f);
            Prop(79.5f, -77.4f, 0f, PriceTotem, new Vector3(1.9f, 3f, 0.7f), "Price_Totem");
            Prop(99.6f, -85.4f, 164f, TowTruck, new Vector3(2.2f, 1.9f, 5.6f), "Tow_Truck");
            Prop(102f, -62f, 78f, Coach, new Vector3(2.6f, 3f, 10f), "Coach");
            foreach (var (x, z) in new[] { (82.8f, -93.6f), (83.4f, -98.4f), (97f, -90.8f) }) Prop(x, z, x * 31f, TyreStack, new Vector3(1.1f, 0.75f, 1.1f), "Tyres");
            Prop(87f, -101.2f, 15f, OilPuddleTools);
            Prop(81.2f, -90.9f, -8f, CrateHeap, new Vector3(2f, 1.1f, 1.4f), "Crates");
            foreach (var (x, z, mat) in new[] { (69.8f, -91.4f, _red), (69.7f, -92.3f, _rust), (95.9f, -94.6f, _rustPaint), (96f, -95.6f, _teal) })
                Prop(x, z, x * 50f, q => Drum(q, Vector3.zero, mat), new Vector3(0.76f, 1f, 0.76f), "Drum");
            Prop(69.4f, -73.4f, 0f, q => RoadSign(q, 0), new Vector3(0.3f, 1.9f, 0.3f));
            foreach (var (x, z, yaw) in new[] { (68.6f, -96.6f, 90f), (72.4f, -100.6f, 4f), (79.6f, -100.4f, -5f), (107.4f, -90f, 86f) })
                Prop(x, z, yaw, BrokenFence, new Vector3(4f, 1.3f, 0.3f), "Fence_Wire");
            foreach (var (x, z) in new[] { (92.6f, -80.4f), (80.6f, -86.6f), (94.6f, -87f) }) Prop(x, z, x * 17f, LeafyRoots);
            Prop(106.8f, -66.4f, 30f, FallenTree, new Vector3(5f, 0.8f, 0.8f), "FallenTree");
        }

        // ------------------------------------------------------------------ army store and the shut tunnel

        private static void BuildArmyStore()
        {
            House("ArmyHut", RungCamLayout.ArmyHut, 12f, 7f, ArmyHut, 0.9f, 3.8f);
            Vector2 h = RungCamLayout.Hatch;
            Building("HatchPortal", h.x, h.y, HatchPortal, Span(-4f, 4f, 0f, 3.3f, 0.6f, 3.2f));
            Block("Hatch_Hill", h.x, 0f, h.y + 0.4f, 0f, new Vector3(8f, 3.2f, 4.3f));
            foreach (float s in new[] { -3.4f, 3.4f }) Block("Hatch_Wing", h.x + s, 0f, h.y - 2.2f, 0f, new Vector3(1.2f, 2f, 1f));
            Prop(82.5f, 100.8f, 78f, ArmyTruck, new Vector3(2.5f, 2.6f, 7f), "Army_Truck");
            Prop(73.2f, 101f, 14f, SandbagWall, new Vector3(3.6f, 1f, 0.8f), "Sandbags");
            Prop(77.6f, 103.2f, -8f, SandbagWall, new Vector3(3.6f, 1f, 0.8f), "Sandbags");
            var net = new PropKit();
            CamoNet(net);
            GameObject camo = net.Build("CamoNet", _room, _meshes);
            camo.transform.position = On(85.4f, 113.4f, 0f);
            Veil(camo.transform, new Bounds(new Vector3(85.4f, 1.4f, 113.4f), new Vector3(6f, 2.8f, 4f)));
            foreach (float a in new[] { -2.9f, 2.9f })
                foreach (float b in new[] { -1.9f, 1.9f }) Block("Net_Pole", 85.4f + a, 0f, 113.4f + b, 0f, new Vector3(0.2f, 2.4f, 0.2f));
            Prop(86.4f, 114.2f, 8f, SupplyPile, new Vector3(2.2f, 1.2f, 1.6f), "Supplies");
            Prop(67.6f, 109.4f, 0f, MapBoard, new Vector3(1.8f, 1.7f, 0.5f), "Map_Board");
            foreach (var (x, z) in new[] { (57.2f, 109.4f), (82.4f, 109.8f) })
            {
                Prop(x, z, x > 70f ? -20f : 20f, FloodLight, new Vector3(0.7f, 2.5f, 0.7f), "Flood_Light");
                Lantern(new Vector3(x, 2.7f, z - 0.7f), 19f, 19f);
            }
            Prop(77f, 98f, 20f, CrateHeap, new Vector3(2f, 1.1f, 1.4f), "Crates");
            Prop(58.2f, 101.6f, 0f, BrokenFence, new Vector3(4f, 1.3f, 0.3f), "Fence_Wire");
            Prop(88.6f, 99.2f, 82f, BrokenFence, new Vector3(4f, 1.3f, 0.3f), "Fence_Wire");
            Prop(74.8f, 103.8f, 0f, q => RoadSign(q, 1), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(66.4f, 108.6f, 0f, q => WarnSign(q, 1), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(60.4f, 109f, 40f, LeafyRoots);
        }

        // ------------------------------------------------------------------ timber yard

        private static void BuildTimberYard()
        {
            House("LoggerCabin", RungCamLayout.Cabin, 7f, 5.5f, LoggerCabin, 0.7f, 3.2f);
            Prop(-78f, 91.2f, 0f, k => LogStack(k, 7f, 2f, 1.2f), new Vector3(7f, 1.2f, 2f), "Yard_LogsA");
            Prop(-78.6f, 95.4f, 3f, k => LogStack(k, 6f, 2f, 1.2f), new Vector3(6f, 1.2f, 2f), "Yard_LogsB");
            Prop(-67.4f, 93.4f, 90f, k => LogStack(k, 7f, 2f, 1.2f), new Vector3(7f, 1.2f, 2f), "Yard_LogsC");
            Prop(-71.8f, 97.4f, 0f, LogCrane, new Vector3(2.4f, 4f, 2.4f), "Log_Crane");
            Prop(-84.6f, 87.4f, 6f, LogCart, new Vector3(2f, 1.4f, 4.6f), "Log_Cart");
            Prop(-77.4f, 81.8f, 0f, ChopBlock, new Vector3(0.9f, 0.6f, 0.9f), "Chop_Block");
            Prop(-76.4f, 85.6f, 90f, FirewoodRick, new Vector3(2.4f, 1.1f, 0.7f), "Firewood");
            Prop(-72f, 91.6f, 12f, PlankPile, new Vector3(3f, 0.9f, 1.2f), "Planks");
            Prop(-95f, 80.6f, 0f, k => RoadSign(k, 2), new Vector3(0.3f, 1.9f, 0.3f));
            foreach (var (x, z) in new[] { (-83.4f, 82.4f), (-95.8f, 88f), (-98f, 85.4f), (-86.4f, 92.4f), (-65.4f, 87.6f) }) Prop(x, z, x * 13f, Stump, new Vector3(0.7f, 0.42f, 0.7f), "Stump");
        }

        // ------------------------------------------------------------------ den of the wild dogs

        private static void BuildDen()
        {
            Vector2 d = RungCamLayout.Den;
            Building("BeastDen", d.x, d.y, BeastDen, Span(-6.5f, 6.5f, 0f, 3.6f, 1.2f, 4.2f));
            foreach (float s in new[] { -1f, 1f }) Block("Den_Side", d.x + s * 4.6f, 0f, d.y, 0f, new Vector3(3.8f, 2.8f, 8f));
            Block("Den_Back", d.x, 0f, d.y + 2.8f, 0f, new Vector3(5.4f, 3f, 2.4f));
            for (float x = -2f; x <= 2f; x += 1f)
                for (float z = -3.5f; z <= 1f; z += 1.1f) Taken.Add(new Vector3(d.x + x, d.y + z, 0.7f));
            Lantern(On(d.x, d.y - 2.4f, 2f), 6f, 10f);
            Prop(-103.8f, 103.4f, 25f, BoneHeap);
            Prop(-111.6f, 98.6f, -40f, BoneHeap);
            foreach (var (x, z) in new[] { (-100.4f, 101.6f), (-114f, 103.4f), (-97.4f, 90.4f) }) Prop(x, z, x * 7f, ClawPost, new Vector3(0.7f, 1.9f, 0.7f), "Claw_Post");
            Prop(-105.4f, 87.6f, 38f, FallenTree, new Vector3(5f, 0.8f, 0.8f), "FallenTree");
            Prop(-115f, 86.4f, -24f, FallenTree, new Vector3(5f, 0.8f, 0.8f), "FallenTree");
            Prop(-99.6f, 95f, 0f, k => WarnSign(k, 1), new Vector3(0.3f, 1.9f, 0.3f));
        }

        // ------------------------------------------------------------------ landing

        private static void BuildLanding()
        {
            House("BoatShed", RungCamLayout.BoatShed, 8f, 6f, BoatShed, 0.9f, 3.4f);
            Block("Shed_Table", RungCamLayout.BoatShed.x + 2.6f, 0f, RungCamLayout.BoatShed.y + 1.6f, 0f, new Vector3(1.2f, 0.75f, 0.8f));
            Vector2 pier = RungCamLayout.PierWest;
            Pier(Put(pier.x, pier.y, 0f, 0.05f), 9f);
            for (float z = -4f; z <= 4f; z += 1f) Taken.Add(new Vector3(pier.x, pier.y + z, 1.2f));
            RowBoat(Put(pier.x + 2.7f, pier.y + 0.4f, 8f, Map.streamBed + 0.05f), _green);
            Block("Boat", pier.x + 2.7f, Map.streamBed, pier.y + 0.4f, 8f, new Vector3(1.9f, 0.85f, 4.8f));
            Prop(-104f, -67.4f, 0f, Slipway);
            Prop(-108.6f, -67.2f, 74f, k => RowBoat(k, _red), new Vector3(2f, 0.8f, 5f), "Boat"); // pulled ashore
            Prop(-111f, -98f, 25f, SunkenSampan, new Vector3(2.6f, 1.6f, 8.5f), "Sampan");
            Prop(-114.4f, -87f, 0f, NetPoles, new Vector3(5f, 1.8f, 0.4f), "Net_Poles");
            Prop(-104.4f, -91.6f, 28f, NetPoles, new Vector3(5f, 1.8f, 0.4f), "Net_Poles");
            foreach (var (x, z) in new[] { (-107.2f, -65f), (-101.4f, -65.8f), (-107.4f, -94.4f) }) Prop(x, z, x * 23f, RopeBuoys, new Vector3(0.5f, 1f, 0.5f), "Buoys");
            for (int i = 0; i < 3; i++) { int kind = i; Prop(new[] { -108f, -107.2f, -116.6f }[i], new[] { -78.6f, -78f, -80.6f }[i], i * 40f, k => FishBasket(k, kind)); }
            Prop(-111.6f, -80.4f, 0f, FishRack, new Vector3(2.6f, 1.5f, 0.5f), "FishRack");
            Prop(-99.4f, -69.2f, 0f, k => RoadSign(k, 3), new Vector3(0.3f, 1.9f, 0.3f));
            Prop(-101.6f, -78.6f, 18f, CatBox);
        }

        // ------------------------------------------------------------------ medical store

        private static void BuildMedicalStore()
        {
            Vector2 m = RungCamLayout.MedRoom;
            const float w = 6.4f, d = 5.6f, h = 2.7f, thick = 0.4f, door = 2.2f;
            MedRoom(Put(m.x, m.y));
            Building("MedRoof", m.x, m.y, MedRoof, Span(-w * 0.5f, w * 0.5f, 0f, 3.3f, -d * 0.5f, d * 0.5f));
            Block("Med_Back", m.x, 0f, m.y + (d - thick) * 0.5f, 0f, new Vector3(w, h, thick));
            foreach (float s in new[] { -1f, 1f })
            {
                Block("Med_Side", m.x + s * (w - thick) * 0.5f, 0f, m.y, 0f, new Vector3(thick, h, d));
                Block("Med_Front", m.x + s * (w + door) * 0.25f, 0f, m.y - (d - thick) * 0.5f, 0f, new Vector3((w - door) * 0.5f, h, thick));
            }
            for (float x = -2.5f; x <= 2.5f; x += 1.2f)
                for (float z = -2f; z <= 2f; z += 1.2f) Taken.Add(new Vector3(m.x + x, m.y + z, 0.9f));
            Lantern(On(m.x, m.y + 0.6f, 2.2f), 9f, 10f);
            Prop(-88.2f, 5.2f, 0f, k => RoadSign(k, 4), new Vector3(0.3f, 1.9f, 0.3f));
        }

        private static void BuildMedDoor(Transform root)
        {
            Vector2 m = RungCamLayout.MedRoom;
            LockedDoor door = ScrappawSetupEditor.MakeRoomDoor(root, "LockedDoor_MedRoom", On(m.x, m.y - 2.6f, 0f), 0f);
            door.doorName = "Kho Y Tế Nhà Sàn";
            door.requiredKeyId = LockedDoor.MedRoom;
            door.room = RungCamLayout.MedRoomFloor;
        }
    }
}
#endif
