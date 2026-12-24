#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    public static partial class BunkerBuilder
    {
        private static void BuildWingStations(bool west)
        {
            if (west)
            {
                BuildStationSlot(StationId.Medic, "Medic", "Trạm Y Tế", new Vector3(-28f, 0f, -77.2f), 3.2f, 1.35f);
                BuildAltar(new Vector3(-23.4f, 0f, -73.4f));
                BuildStationSlot(StationId.Skills, "Skills", "Trạm Cường Hóa", new Vector3(-29.4f, 0f, -83.6f), 2.6f, 1.2f);
            }
            else
            {
                BuildStationSlot(StationId.Miner, "Miner", "Máy Đào Bitcoin", new Vector3(29.55f, 0f, -78.6f), 2.6f, 1.1f);
                BuildLegendRack(26.1f);
                BuildStationSlot(StationId.Gate, "Gate", "Cổng Dịch Chuyển", new Vector3(28.2f, 0f, -69.4f), 3.3f, 1.3f);
                BuildStationSlot(StationId.Market, "BlackMarket", "Chợ Đen", new Vector3(24f, 0f, -73.6f), 2.85f, 1.35f);
            }
        }

        private static void BuildStationSlot(StationId id, string sign, string label, Vector3 p, float width, float depth)
        {
            Transform wing = _room;
            _room = StationRoot(id + "Station", wing).transform;
            var slot = _room.gameObject.AddComponent<StationSlot>();
            slot.id = id;
            var built = StationRoot("Built", _room);
            var blueprint = StationRoot("Blueprint", _room);
            slot.blueprint = blueprint;
            slot.levels = new[] { built };
            float signDepth = depth * 0.43f;
            float signHeight = id == StationId.Skills ? 2.18f : id == StationId.Gate ? 2.45f : id == StationId.Range ? 1.95f : 2.33f;
            float signSide = id == StationId.Gate ? 2f : 0f; // beside the portal, which would hide it, and clear of the gun rack
            float signWidth = id == StationId.Miner || id == StationId.Market || id == StationId.Gate ? 2.1f : 1.8f;
            Sign(sign, p + new Vector3(signSide, signHeight, signDepth), signWidth, 0.6f, 1.9f, posts: 1f);
            slot.sign = _room.Find("Sign_" + sign + "/Sign_" + sign).GetComponent<MeshRenderer>();

            BuildBlueprint(p, width, depth, blueprint.transform);
            Transform site = _room;
            _room = built.transform;
            switch (id)
            {
                case StationId.Medic:
                    BuildMedic(p);
                    var upgrade = StationRoot("Level2", site);
                    _room = upgrade.transform;
                    BuildMedicUpgrade(p);
                    upgrade.SetActive(false);
                    slot.levels = new[] { built, upgrade };
                    break;
                case StationId.Skills:
                    BuildSkills(p);
                    break;
                case StationId.Miner:
                    slot.cards = BuildMiner(p);
                    break;
                case StationId.Market:
                    BuildMarket(p);
                    break;
                case StationId.Gate:
                    BuildGate(p);
                    break;
                case StationId.Range:
                    BuildArmorStand(p);
                    _room = blueprint.transform;
                    BuildPlainTargets();
                    break;
            }
            built.SetActive(false);
            _room = wing;

            var solid = Solid(p + new Vector3(0f, 0.92f, 0f), new Vector3(width, 1.84f, depth), sign + "_Solid");
            var station = solid.gameObject.AddComponent<BunkerStation>();
            station.station = id;
            station.stationLabel = label;
        }

        private static GameObject StationRoot(string name, Transform parent)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            return root;
        }

        private static void BuildBlueprint(Vector3 p, float width, float depth, Transform parent)
        {
            var k = new PropKit();
            Quaternion flat = Quaternion.Euler(90f, 0f, 0f);
            float edge = depth * 0.5f;
            foreach (int s in new[] { -1, 1 })
            {
                k.Picture(_hazard, p + new Vector3(0f, Floor + 0.017f, s * edge), width, 0.12f, flat);
                k.Picture(_hazard, p + new Vector3(s * width * 0.5f, Floor + 0.017f, 0f), depth, 0.12f, Quaternion.Euler(90f, 90f, 0f));
                foreach (int end in new[] { -1, 1 })
                    k.Picture(_lane, p + new Vector3(s * (width * 0.5f - 0.24f), Floor + 0.02f, end * (edge + 0.14f)), 0.46f, 0.09f, flat);
            }

            Vector3 easel = p + new Vector3(-width * 0.22f, 0f, -0.06f);
            foreach (int side in new[] { -1, 1 })
            {
                k.Box(_woodLight, easel + new Vector3(side * 0.34f, 0.77f, -0.17f), new Vector3(0.085f, 1.56f, 0.09f), 0.015f, Quaternion.Euler(7f, 0f, side * 8f));
                k.Box(_dark, easel + new Vector3(side * 0.37f, 0.12f, -0.24f), new Vector3(0.12f, 0.1f, 0.13f), 0.018f);
            }
            k.Box(_woodDark, easel + new Vector3(0f, 0.72f, 0.19f), new Vector3(0.085f, 1.43f, 0.09f), 0.015f, Quaternion.Euler(-19f, 0f, 0f));
            k.At(easel + new Vector3(0f, 1.05f, -0.25f), Quaternion.Euler(19f, 0f, 0f));
            k.Box(_woodDark, Vector3.zero, new Vector3(0.92f, 0.63f, 0.07f), 0.025f);
            k.Box(_paper, new Vector3(0f, 0f, -0.046f), new Vector3(0.84f, 0.55f, 0.018f), 0.008f);
            foreach (float y in new[] { -0.16f, -0.08f, 0.10f, 0.18f })
                k.Box(_teal, new Vector3(0f, y, -0.058f), new Vector3(y > 0.15f ? 0.56f : 0.42f, 0.014f, 0.01f), 0f);
            foreach (float x in new[] { -0.21f, -0.07f, 0.10f, 0.21f })
                k.Box(_teal, new Vector3(x, 0.01f, -0.058f), new Vector3(0.014f, 0.31f, 0.01f), 0f);
            k.Box(_brass, new Vector3(0f, 0.26f, -0.075f), new Vector3(0.17f, 0.06f, 0.045f), 0.009f);
            k.At(0f, 0f, 0f);

            Crate(k, p + new Vector3(width * 0.26f, Floor, 0.06f), 0.62f, 9f);
            Crate(k, p + new Vector3(width * 0.26f, 0.64f, 0.05f), 0.43f, -8f);
            Cardboard(k, p + new Vector3(width * 0.06f, Floor, 0.23f), 0.47f, 12f);
            for (int i = 0; i < 3; i++)
                k.Ring(_rubber, p + new Vector3(width * 0.30f, 0.07f + i * 0.021f, -0.34f), Vector3.up, 0.16f - i * 0.014f, 0.02f, 18);
            k.Build("BuildSlot", parent, _meshes);
        }

        private static void BuildMedic(Vector3 p)
        {
            var k = new PropKit();
            Counter(k, p + new Vector3(-0.83f, 0f, 0f), 0f, 1.35f, _cream);
            k.Box(_tile, p + new Vector3(-0.83f, 1.25f, 0f), new Vector3(1.45f, 0.075f, 1.25f), 0.025f);
            k.Box(_cream, p + new Vector3(-0.83f, 0.64f, -0.51f), new Vector3(1f, 0.53f, 0.085f), 0.035f);
            k.Box(_red, p + new Vector3(-0.83f, 0.64f, -0.56f), new Vector3(0.36f, 0.095f, 0.02f), 0.008f);
            k.Box(_red, p + new Vector3(-0.83f, 0.64f, -0.56f), new Vector3(0.095f, 0.36f, 0.02f), 0.008f);
            k.Box(_steel, p + new Vector3(-0.83f, 1.30f, -0.30f), new Vector3(0.81f, 0.055f, 0.38f), 0.018f);
            k.Box(_fabricCream, p + new Vector3(-1.04f, 1.36f, -0.30f), new Vector3(0.28f, 0.09f, 0.25f), 0.035f);
            for (int i = 0; i < 3; i++)
                MedicineBottle(k, p + new Vector3(-1.26f + i * 0.22f, 1.28f, 0.06f), 0.19f + i % 2 * 0.06f);
            var dial = p + new Vector3(-1.29f, 1.39f, 0.35f);
            var dialTilt = Quaternion.Euler(33f, 0f, 0f);
            k.At(dial, dialTilt);
            k.Cyl(_dark, Vector3.forward * 0.04f, Vector3.back * 0.025f, 0.13f, -1f, 16, 0.012f);
            k.Cyl(_cream, Vector3.back * 0.025f, Vector3.back * 0.031f, 0.106f, -1f, 16);
            k.At(0f, 0f, 0f);
            k.Tube(_rubber, 0.015f, dial + Vector3.right * 0.12f, p + new Vector3(-1.11f, 1.32f, 0.41f),
                p + new Vector3(-0.94f, 1.31f, 0.39f));
            k.Build("MedicineCounter", _room, _meshes);
            var needle = new PropKit();
            needle.Box(_red, new Vector3(0.028f, 0.028f, -0.035f), new Vector3(0.095f, 0.019f, 0.009f),
                0.003f, Quaternion.Euler(0f, 0f, 45f));
            MovingStationPart(needle, "PressureNeedle", dial, dialTilt, 0f).swingAngle = 18f;

            var bed = new PropKit();
            Bed(bed, Vector3.zero, _fabricSage);
            Transform cot = bed.Build("Cot", _room, _meshes).transform;
            cot.SetPositionAndRotation(p + new Vector3(0.78f, 0.03f, -0.04f), Quaternion.Euler(0f, 90f, 0f));
            cot.localScale = new Vector3(0.57f, 0.79f, 0.52f);

            // Same red-cross box as the medical crate in the stash.
            GameObject[] templates = StashTemplates(_room);
            for (int i = 0; i < templates.Length; i++)
            {
                if (i == 1) continue;
                foreach (var part in templates[i].GetComponentsInChildren<MeshFilter>(true))
                    Object.DestroyImmediate(part.sharedMesh, true);
                Object.DestroyImmediate(templates[i]);
            }
            templates[1].transform.position = p + new Vector3(-0.43f, 1.28f, -0.07f);
            templates[1].transform.localScale = Vector3.one * 0.66f;
            templates[1].SetActive(true);

            var lamp = new PropKit();
            HangingLamp(lamp, p + new Vector3(-1.47f, 3.45f, 0.10f), Palette.BulbWork, 7f, false, 0f);
            lamp.Build("ExamLamp", _room, _meshes);
        }

        private static void MedicineBottle(PropKit k, Vector3 p, float height)
        {
            k.Cyl(_glass, p, p + Vector3.up * height, 0.083f, 0.064f, 12, 0.02f);
            k.Cyl(_cream, p + Vector3.up * (height - 0.018f), p + Vector3.up * (height + 0.036f), 0.058f, -1f, 10);
            k.Cyl(_paper, p + Vector3.up * 0.06f, p + Vector3.up * 0.11f, 0.082f, 0.078f, 12);
        }

        private static void BuildMedicUpgrade(Vector3 p)
        {
            var k = new PropKit();
            Vector3 cabinet = p + new Vector3(-0.88f, 1.72f, 0.43f);
            k.Box(_cream, cabinet + new Vector3(0f, 0f, 0.17f), new Vector3(1.26f, 0.79f, 0.06f), 0.02f);
            foreach (int side in new[] { -1, 1 })
            {
                k.Box(_steel, cabinet + new Vector3(side * 0.62f, 0f, 0f), new Vector3(0.07f, 0.86f, 0.36f), 0.02f);
                k.Box(_steel, cabinet + new Vector3(0f, side * 0.41f, 0f), new Vector3(1.3f, 0.065f, 0.39f), 0.019f);
                k.Box(_glass, cabinet + new Vector3(side * 0.29f, 0.23f, -0.19f), new Vector3(0.54f, 0.30f, 0.035f), 0.014f);
                k.Box(_steel, cabinet + new Vector3(side * 0.1f, 0.17f, -0.225f), new Vector3(0.04f, 0.12f, 0.04f), 0.008f);
            }
            k.Box(_steel, cabinet + new Vector3(0f, 0.06f, 0f), new Vector3(1.22f, 0.045f, 0.35f), 0.01f);
            for (int i = 0; i < 4; i++) MedicineBottle(k, cabinet + new Vector3(-0.43f + i * 0.26f, -0.38f, 0f), 0.18f + i % 2 * 0.08f);

            Vector3 drip = p + new Vector3(1.35f, 0f, 0.48f);
            k.Cyl(_steel, drip + Vector3.up * 0.04f, drip + Vector3.up * 2.05f, 0.034f, -1f, 10);
            k.Cyl(_dark, drip + Vector3.up * 0.05f, drip + Vector3.up * 0.11f, 0.15f, -1f, 12);
            k.Tube(_steel, 0.027f, drip + Vector3.up * 2.05f, drip + new Vector3(-0.28f, 2.05f, 0f), drip + new Vector3(-0.28f, 1.91f, 0f));
            k.Box(_glass, drip + new Vector3(-0.28f, 1.75f, 0f), new Vector3(0.23f, 0.32f, 0.12f), 0.045f);
            k.Tube(_rubber, 0.015f, drip + new Vector3(-0.28f, 1.60f, 0f), drip + new Vector3(-0.28f, 1.13f, -0.07f), drip + new Vector3(-0.55f, 1.03f, -0.27f));
            k.Build("MedicalUpgrade", _room, _meshes);
            ParticleSystem drops = Particles("IV_Drops", drip + new Vector3(-0.28f, 1.71f, -0.07f),
                Vector3.one * 0.018f, 3f, 0.22f, 0.18f, new Vector2(0.025f, 0.04f), Palette.BulbWork, 1f);
            drops.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        private static void BuildSkills(Vector3 p)
        {
            var k = new PropKit();
            Vector3 chair = p + new Vector3(-0.43f, 0f, 0.03f);
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(_dark, chair + new Vector3(s * 0.47f, 0.17f, -0.02f), new Vector3(0.17f, 0.27f, 0.9f), 0.035f);
                k.Tube(_steel, 0.054f, chair + new Vector3(s * 0.46f, 0.2f, -0.4f), chair + new Vector3(s * 0.46f, 0.83f, -0.4f),
                    chair + new Vector3(s * 0.46f, 0.83f, 0.34f), chair + new Vector3(s * 0.46f, 0.29f, 0.34f));
                k.Box(_teal, chair + new Vector3(s * 0.46f, 0.86f, -0.12f), new Vector3(0.17f, 0.075f, 0.51f), 0.025f);
            }
            k.Box(_fabricBlue, chair + new Vector3(0f, 0.59f, -0.07f), new Vector3(0.83f, 0.2f, 0.73f), 0.075f);
            k.Box(_fabricBlue, chair + new Vector3(0f, 0.99f, 0.33f), new Vector3(0.83f, 0.68f, 0.2f), 0.075f, Quaternion.Euler(12f, 0f, 0f));
            k.Box(_fabricCream, chair + new Vector3(0f, 1.33f, 0.38f), new Vector3(0.45f, 0.19f, 0.19f), 0.065f);
            foreach (float x in new[] { -0.27f, 0.27f })
                k.Box(_fabricGrey, chair + new Vector3(x, 0.696f, -0.115f), new Vector3(0.025f, 0.018f, 0.5f), 0.008f);
            k.Tube(_dark, 0.055f, chair + new Vector3(-0.49f, 1.04f, 0.40f), chair + new Vector3(-0.49f, 1.83f, 0.40f),
                chair + new Vector3(0f, 1.83f, -0.05f));
            Cable(k, chair + new Vector3(0.02f, 1.74f, 0.02f), chair + new Vector3(0.52f, 1.48f, 0.27f), p + new Vector3(0.83f, 0.96f, 0.3f));

            Vector3 tray = p + new Vector3(0.86f, 0.89f, 0.04f);
            k.Box(_steel, tray, new Vector3(0.67f, 0.075f, 0.69f), 0.025f);
            k.Cyl(_dark, tray + Vector3.down * 0.8f, tray, 0.095f, -1f, 12);
            k.Box(_teal, tray + Vector3.down * 0.77f, new Vector3(0.51f, 0.13f, 0.58f), 0.025f);
            k.Box(_dark, tray + new Vector3(0f, 0.12f, 0f), new Vector3(0.5f, 0.19f, 0.36f), 0.04f);
            k.Ring(_steel, tray + new Vector3(0f, 0.23f, 0f), Vector3.up, 0.145f, 0.036f, 18);
            k.Ball(_bulbCool, tray + new Vector3(0f, 0.24f, 0f), Vector3.one * 0.16f, 12);
            foreach (float z in new[] { -0.12f, 0.12f })
                k.Cyl(_brass, tray + new Vector3(-0.19f, 0.20f, z), tray + new Vector3(0.24f, 0.20f, z), 0.027f, -1f, 8);
            var board = p + new Vector3(0.84f, 1.43f, 0.44f);
            k.At(board, Quaternion.Euler(24f, 0f, 0f));
            k.Box(_woodDark, Vector3.zero, new Vector3(0.64f, 0.47f, 0.065f), 0.025f);
            k.Picture(_board, new Vector3(0f, 0f, -0.038f), 0.57f, 0.40f);
            k.Ball(_cream, new Vector3(0f, -0.07f, -0.043f), new Vector3(0.16f, 0.12f, 0.02f), 10);
            for (int i = 0; i < 4; i++)
                k.Ball(_cream, new Vector3((i - 1.5f) * 0.075f, 0.075f - Mathf.Abs(i - 1.5f) * 0.026f, -0.043f), new Vector3(0.06f, 0.07f, 0.02f), 9);
            k.At(0f, 0f, 0f);
            k.Build("TrainingChair", _room, _meshes);

            var ring = new PropKit();
            ring.Ring(_steel, Vector3.zero, Vector3.forward, 0.35f, 0.055f, 24);
            for (int i = 0; i < 3; i++)
            {
                Vector3 point = Quaternion.Euler(0f, 0f, i * 120f) * Vector3.up * 0.34f;
                ring.Ball(_bulbCool, point, Vector3.one * 0.085f, 10);
            }
            MovingStationPart(ring, "HelmetRing", chair + new Vector3(0f, 1.68f, -0.08f), Quaternion.Euler(48f, 0f, 0f), 24f);
            PointLight("TrainerWorkLight", p + new Vector3(0f, 2.5f, -0.56f), Palette.BulbWork, 1.7f, 2.2f);
        }

        private static GameObject[] BuildMiner(Vector3 p)
        {
            var k = new PropKit();
            foreach (float x in new[] { -1.22f, 0.23f })
                foreach (float z in new[] { -0.47f, 0.44f })
                {
                    k.Box(_dark, p + new Vector3(x, 1.06f, z), new Vector3(0.105f, 2.1f, 0.10f), 0.018f);
                    k.Box(_rubber, p + new Vector3(x, 0.10f, z), new Vector3(0.17f, 0.09f, 0.16f), 0.019f);
                    for (int hole = 0; hole < 6; hole++)
                        k.Box(_black, p + new Vector3(x, 0.45f + hole * 0.26f, z - 0.052f), new Vector3(0.035f, 0.04f, 0.008f), 0.004f);
                }
            k.Box(_steel, p + new Vector3(-0.50f, 0.24f, 0f), new Vector3(1.50f, 0.075f, 1.02f), 0.025f);
            k.Box(_steel, p + new Vector3(-0.50f, 2.08f, 0.44f), new Vector3(1.50f, 0.075f, 0.11f), 0.02f);
            foreach (float x in new[] { -1.22f, 0.23f })
                k.Box(_dark, p + new Vector3(x, 2.08f, 0f), new Vector3(0.11f, 0.075f, 0.98f), 0.02f);
            var cards = new GameObject[4];
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeldModelBaker.GpuPrefabPath);
            if (prefab == null)
                throw new System.InvalidOperationException("Run SCRAPPAW/Bake Bunker Station Models before building Map 1.");
            var angle = Quaternion.Euler(35f, 0f, 0f);
            for (int i = 0; i < cards.Length; i++)
            {
                var slot = p + new Vector3(-0.61f, 0.62f + i * 0.38f, 0.05f + i * 0.07f);
                k.Box(_steel, slot + new Vector3(0f, -0.045f, 0.13f), new Vector3(1.14f, 0.32f, 0.065f), 0.023f, angle);
                k.Box(_dark, slot + new Vector3(0f, -0.18f, -0.08f), new Vector3(1.18f, 0.046f, 0.08f), 0.01f);
                k.Box(_brass, slot + new Vector3(0.46f, -0.08f, -0.03f), new Vector3(0.16f, 0.047f, 0.04f), 0.008f);
                cards[i] = (GameObject)PrefabUtility.InstantiatePrefab(prefab, _room);
                cards[i].name = "GPU_" + (i + 1);
                cards[i].transform.SetPositionAndRotation(slot, angle);
                cards[i].SetActive(false);
            }

            Vector3 safe = p + new Vector3(0.79f, 0.47f, 0.03f);
            k.Box(_teal, safe, new Vector3(0.88f, 0.81f, 0.91f), 0.062f);
            k.Box(_dark, safe + new Vector3(0f, 0f, -0.46f), new Vector3(0.72f, 0.67f, 0.055f), 0.031f);
            k.Box(_teal, safe + new Vector3(0f, 0f, -0.50f), new Vector3(0.65f, 0.61f, 0.058f), 0.019f);
            Valve(k, safe + new Vector3(-0.08f, -0.02f, -0.55f), 0.15f);
            k.Ball(_bulb, safe + new Vector3(0.24f, 0.20f, -0.55f), Vector3.one * 0.085f, 10);
            foreach (float y in new[] { -0.22f, 0.21f })
                k.Box(_brass, safe + new Vector3(0.3f, y, -0.54f), new Vector3(0.12f, 0.085f, 0.07f), 0.012f);

            Vector3 battery = p + new Vector3(0.79f, 0.99f, 0.05f);
            k.Box(_black, battery + Vector3.up * 0.13f, new Vector3(0.79f, 0.25f, 0.51f), 0.043f);
            k.Box(_rubber, battery + Vector3.up * 0.27f, new Vector3(0.82f, 0.077f, 0.54f), 0.024f);
            k.Box(_hazard, battery + new Vector3(0f, 0.14f, -0.264f), new Vector3(0.37f, 0.12f, 0.013f), 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 terminal = battery + new Vector3(s * 0.27f, 0.31f, 0f);
                k.Cyl(s > 0 ? _red : _brass, terminal, terminal + Vector3.up * 0.071f, 0.061f, -1f, 10);
                k.Tube(s > 0 ? _red : _rubber, 0.025f, terminal + Vector3.up * 0.066f,
                    terminal + new Vector3(-0.07f, 0.22f, 0.15f), p + new Vector3(0.26f, 1.37f + s * 0.08f, 0.45f));
            }
            Cable(k, p + new Vector3(0.11f, 2.09f, 0.39f), p + new Vector3(1.22f, 2.13f, 0.48f),
                p + new Vector3(2.29f, 2.6f, 0.6f));
            k.Build("MiningRack", _room, _meshes);

            for (int i = 0; i < 2; i++)
            {
                var fan = new PropKit();
                Vector3 centre = p + new Vector3(0.79f, 1.51f + i * 0.41f, -0.15f);
                fan.Ring(_dark, Vector3.zero, Vector3.forward, 0.19f, 0.034f, 20);
                fan.Cyl(_steel, Vector3.forward * 0.03f, Vector3.back * 0.053f, 0.064f, -1f, 12);
                for (int blade = 0; blade < 5; blade++)
                {
                    var q = Quaternion.Euler(0f, 0f, blade * 72f);
                    fan.Box(_steel, q * new Vector3(0f, 0.113f, -0.023f), new Vector3(0.086f, 0.134f, 0.025f), 0.012f, q);
                }
                MovingStationPart(fan, "ExhaustFan", centre, Quaternion.identity, i == 0 ? 230f : -185f);
            }
            PointLight("MinerWorkLight", p + new Vector3(-0.65f, 2.65f, -0.48f), Palette.BulbWork, 2.2f, 2.2f);
            return cards;
        }

        private static void BuildMarket(Vector3 p)
        {
            var k = new PropKit();
            Counter(k, p + new Vector3(-0.28f, 0f, -0.015f), 0f, 2.16f, _olive);
            k.Box(_olive, p + new Vector3(-0.24f, 0.63f, -0.61f), new Vector3(0.67f, 0.60f, 0.09f), 0.024f);
            foreach (float y in new[] { 0.49f, 0.74f })
                k.Cyl(_brass, p + new Vector3(-0.39f, y, -0.668f), p + new Vector3(-0.10f, y, -0.668f), 0.025f, -1f, 8);
            k.Picture(_map, p + new Vector3(-0.60f, 1.249f, -0.04f), 0.96f, 0.64f, Quaternion.Euler(90f, 11f, 0f));
            AmmoBox(k, p + new Vector3(-0.90f, 1.24f, 0.28f), _olive);
            var radio = p + new Vector3(0.28f, 1.52f, 0.21f);
            k.Box(_olive, radio, new Vector3(0.98f, 0.53f, 0.57f), 0.055f);
            k.Box(_dark, radio + new Vector3(0f, 0f, -0.295f), new Vector3(0.85f, 0.40f, 0.075f), 0.026f);
            k.Box(_cream, radio + new Vector3(-0.25f, 0.11f, -0.34f), new Vector3(0.28f, 0.07f, 0.025f), 0.009f);
            for (int i = 0; i < 6; i++)
                k.Box(_steel, radio + new Vector3(0.20f, -0.077f + i * 0.037f, -0.34f), new Vector3(0.26f, 0.016f, 0.026f), 0.004f);
            foreach (float x in new[] { -0.34f, -0.18f, -0.02f })
                k.Cyl(_brass, radio + new Vector3(x, -0.10f, -0.33f), radio + new Vector3(x, -0.10f, -0.39f), 0.047f, -1f, 12);
            k.Ball(_bulb, radio + new Vector3(-0.05f, 0.11f, -0.35f), Vector3.one * 0.058f, 10);
            k.Tube(_steel, 0.022f, radio + new Vector3(0.40f, 0.25f, 0.23f), radio + new Vector3(0.40f, 0.46f, 0.23f),
                radio + new Vector3(-0.25f, 0.62f, 0.23f));
            k.Ring(_rubber, p + new Vector3(-0.05f, 1.34f, -0.31f), Vector3.up, 0.18f, 0.032f, 20);
            foreach (float x in new[] { -0.22f, 0.13f })
                k.Box(_dark, p + new Vector3(x, 1.30f, -0.31f), new Vector3(0.13f, 0.1f, 0.17f), 0.032f);
            Cable(k, p + new Vector3(0.13f, 1.31f, -0.36f), p + new Vector3(0.35f, 1.29f, -0.30f), radio + new Vector3(0.03f, -0.13f, -0.32f));

            var cargo = new PropKit();
            LongCrate(cargo, Vector3.zero, 0f);
            var cargoRoot = cargo.Build("RadioCargo", _room, _meshes).transform;
            cargoRoot.SetPositionAndRotation(p + new Vector3(1.09f, 0.06f, -0.03f), Quaternion.Euler(0f, 90f, 0f));
            cargoRoot.localScale = new Vector3(0.65f, 0.86f, 0.60f);

            k.Box(_fabricRust, p + new Vector3(-0.72f, 1.94f, 0.46f), new Vector3(1.13f, 0.065f, 0.48f), 0.023f,
                Quaternion.Euler(-14f, 0f, 0f));
            foreach (float x in new[] { -1.27f, -0.17f })
                k.Cyl(_dark, p + new Vector3(x, 1.23f, 0.49f), p + new Vector3(x, 1.95f, 0.49f), 0.025f, -1f, 9);
            HangingLamp(k, p + new Vector3(1.46f, 3.45f, 0.04f), Palette.BulbWarm, 7f, false, 0f);
            k.Build("RadioCounter", _room, _meshes);

            foreach (float x in new[] { -0.25f, 0.02f })
            {
                var reel = new PropKit();
                reel.Cyl(_dark, Vector3.zero, Vector3.back * 0.045f, 0.109f, -1f, 16);
                reel.Ring(_steel, Vector3.back * 0.05f, Vector3.forward, 0.081f, 0.022f, 18);
                for (int i = 0; i < 3; i++)
                {
                    Vector3 arm = Quaternion.Euler(0f, 0f, i * 120f) * Vector3.up * 0.075f;
                    reel.Cyl(_brass, Vector3.back * 0.055f, arm + Vector3.back * 0.055f, 0.019f, -1f, 7);
                }
                MovingStationPart(reel, "TapeReel", radio + new Vector3(x, 0.28f, 0f), Quaternion.Euler(58f, 0f, 0f), x < 0f ? 42f : 62f);
            }
            Light needle = PointLight("RadioDial", radio + new Vector3(-0.07f, 0.11f, -0.38f), Palette.BulbWarm, 1.3f, 0.55f);
            needle.gameObject.AddComponent<LightFlicker>();
        }

        private static Spinner MovingStationPart(PropKit kit, string name, Vector3 position, Quaternion rotation, float speed)
        {
            var part = kit.Build(name, _room, _meshes);
            part.transform.SetPositionAndRotation(position, rotation);
            var spinner = part.AddComponent<Spinner>();
            spinner.degreesPerSecond = speed;
            return spinner;
        }
    }
}
#endif
