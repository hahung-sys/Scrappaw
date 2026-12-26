#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The main switch of the power station, the torn cable on the way to it, and what it feeds: the gate behind the lorry (G4).
    public static partial class BenSatBuilder
    {
        private static Light _gateLamp; // over the gate behind the lorry, made with the market

        private static void BuildBreaker()
        {
            Vector2 b = BenSatLayout.Breaker;
            var root = new GameObject("MasterBreaker");
            root.transform.SetParent(_room, false);
            root.transform.position = new Vector3(b.x, PadTop, b.y);
            var reach = root.AddComponent<BoxCollider>();
            reach.isTrigger = true;
            reach.center = new Vector3(0f, 1.1f, -1.2f);
            reach.size = new Vector3(2.6f, 2.2f, 1.8f);
            Light status = PointLight("BreakerStatus", new Vector3(b.x, 2.5f, b.y - 2.4f), Palette.DangerCoral, 4f, 8f);
            status.transform.SetParent(root.transform, true);
            var signals = new List<Renderer>();
            void StatusLamp(PrimitiveType shape, Vector3 at, Vector3 size)
            {
                var lamp = GameObject.CreatePrimitive(shape);
                lamp.name = "Status";
                Object.DestroyImmediate(lamp.GetComponent<Collider>());
                lamp.transform.SetParent(root.transform, false);
                lamp.transform.localPosition = at;
                lamp.transform.localScale = size;
                signals.Add(lamp.GetComponent<Renderer>());
            }
            StatusLamp(PrimitiveType.Sphere, new Vector3(0f, 2.86f, -0.1f), new Vector3(0.36f, 0.34f, 0.36f));
            foreach (float s in new[] { -1f, 1f }) StatusLamp(PrimitiveType.Capsule, new Vector3(s * 0.55f, 1.16f, -0.43f), new Vector3(0.09f, 0.62f, 0.09f)); // on both sides of the lever

            var main = root.AddComponent<MasterBreaker>();
            main.generatorName = "Cầu Dao Tổng";
            main.linkedExtractId = "G4";
            main.spinUpTime = 9f;
            main.questIdOnRun = "";
            main.signals = signals.ToArray();
            main.off = Glow("Bulb_Stop", Palette.DangerCoral, 1.5f);
            main.starting = _bulb;
            main.running = Glow("Bulb_Go", Palette.ExtractGreen, 1.8f);
            foreach (Renderer signal in signals) signal.sharedMaterial = main.off;
            var lever = new GameObject("Lever").transform; // turns around X; the model hangs on it
            lever.SetParent(root.transform, false);
            lever.localPosition = new Vector3(0f, LeverAxis, -0.46f);
            lever.localRotation = Quaternion.Euler(MasterBreaker.Up, 0f, 0f);
            main.lever = lever;
            var arm = new PropKit();
            MainLever(arm);
            arm.Build("Model", lever, _meshes);

            // Dark until the switch is closed: three lamps in the hall and the one over the gate it feeds
            var lamps = new List<Light>();
            foreach (var (x, z) in new[] { (-11.4f, 104.9f), (-21.4f, 97.2f), (-29f, 105.8f) }) lamps.Add(HallLamp(x, z));
            if (_gateLamp != null) lamps.Add(_gateLamp);
            main.lamps = lamps.ToArray();

            Rect r = BenSatLayout.Leak;
            var wet = new GameObject("LiveWire");
            wet.transform.SetParent(_room, false);
            wet.transform.position = new Vector3(r.center.x, PadTop, r.center.y);
            var around = wet.AddComponent<NavMeshObstacle>();
            around.shape = NavMeshObstacleShape.Box;
            around.center = new Vector3(0f, 0.5f, 0f);
            around.size = new Vector3(r.width, 1f, r.height);
            around.carving = true;
            var wire = wet.AddComponent<LiveWire>();
            wire.size = r.size;
            wire.tip = BuildLeak(r) - wet.transform.position;
            Light flash = PointLight("LiveWire", new Vector3(r.center.x, 1.4f, r.center.y), Palette.ArmorBlue, 8f, 8f);
            flash.transform.SetParent(wet.transform, true);
            wire.flash = flash;

            MoveBeacon();
        }

        // ------------------------------------------------------------------ main switch

        private const float LeverAxis = 1.16f, LeverLong = 0.82f;

        /// <summary>Front of the red cabinet in the middle of the switchboard: slate with contacts for the lever, frame of lamps, label.</summary>
        private static void MainSwitchPanel(PropKit k)
        {
            k.Box(_red, new Vector3(0f, 2.5f, -0.02f), new Vector3(1.34f, 0.24f, 0.8f), 0.05f); // taller than its neighbours
            k.Box(_dark, new Vector3(0f, 2.64f, -0.02f), new Vector3(1.42f, 0.08f, 0.88f), 0.03f);
            k.Cyl(_dark, new Vector3(0f, 2.66f, -0.1f), new Vector3(0f, 2.76f, -0.1f), 0.26f, 0.2f, 18);
            for (int i = 0; i < 4; i++) // cage of the lamp on it
            {
                Vector3 side = Quaternion.Euler(0f, 45f + i * 90f, 0f) * Vector3.forward * 0.21f, foot = new Vector3(0f, 2.72f, -0.1f);
                k.Tube(_dark, 0.018f, foot + side, foot + side + Vector3.up * 0.2f, foot + side * 0.4f + Vector3.up * 0.34f, foot + Vector3.up * 0.36f);
            }
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_red, new Vector3(s * 0.62f, 1.2f, -0.3f), new Vector3(0.1f, 2.36f, 0.26f), 0.03f);
                k.Box(_dark, new Vector3(s * 0.55f, 1.16f, -0.38f), new Vector3(0.13f, 1.42f, 0.05f), 0.02f);
                foreach (float y in new[] { 0.5f, 1.82f }) k.Box(_steel, new Vector3(s * 0.55f, y, -0.42f), new Vector3(0.13f, 0.06f, 0.1f), 0.015f);
            }
            k.Box(_cream, new Vector3(0f, 1.16f, -0.37f), new Vector3(0.96f, 1.62f, 0.05f), 0.015f);
            k.Box(_black, new Vector3(0f, 1.16f, -0.395f), new Vector3(0.86f, 1.52f, 0.05f), 0.015f);
            foreach (float x in new[] { -0.4f, 0.4f }) foreach (float y in new[] { 0.44f, 1.88f }) k.Cyl(_brass, new Vector3(x, y, -0.41f), new Vector3(x, y, -0.44f), 0.03f, -1f, 8);
            // The slot the blades swing through, jaws above and below, axle in the middle
            foreach (float s in new[] { -1f, 1f })
            {
                float x = s * 0.22f;
                k.Box(_void, new Vector3(x, LeverAxis, -0.422f), new Vector3(0.13f, 1.3f, 0.01f), 0f);
                foreach (float y in new[] { LeverAxis + 0.52f, LeverAxis - 0.52f })
                {
                    k.Box(_brass, new Vector3(x, y, -0.43f), new Vector3(0.24f, 0.2f, 0.04f), 0.01f);
                    foreach (float a in new[] { -0.065f, 0.065f }) k.Box(_brass, new Vector3(x + a, y, -0.54f), new Vector3(0.03f, 0.16f, 0.22f), 0.01f);
                }
                k.Box(_steel, new Vector3(s * 0.33f, LeverAxis, -0.45f), new Vector3(0.06f, 0.24f, 0.16f), 0.02f);
            }
            // Open above, closed below: a ring and a bar, as on every switch
            k.Ring(_cream, new Vector3(0f, LeverAxis + 0.54f, -0.425f), Vector3.back, 0.065f, 0.018f, 16);
            k.Box(_cream, new Vector3(0f, LeverAxis - 0.54f, -0.425f), new Vector3(0.04f, 0.17f, 0.02f), 0.005f);
            // Label: the sign for danger between two lines of print
            k.Box(_cream, new Vector3(0f, 2.2f, -0.38f), new Vector3(1.06f, 0.4f, 0.05f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                for (int i = 0; i < 3; i++) k.Box(_dark, new Vector3(s * 0.36f, 2.3f - i * 0.1f, -0.408f), new Vector3(i == 2 ? 0.16f : 0.24f, 0.04f, 0.01f), 0f);
                foreach (float y in new[] { 2.05f, 2.35f }) k.Cyl(_steel, new Vector3(s * 0.49f, y, -0.4f), new Vector3(s * 0.49f, y, -0.42f), 0.02f, -1f, 6);
            }
            VoltSign(k, new Vector3(0f, 2.17f, -0.41f), Quaternion.identity, 0.24f);
            k.Box(_hazard, new Vector3(0f, 0.25f, -0.36f), new Vector3(1.1f, 0.18f, 0.03f), 0f);
            // Thick lines out of the top, two bands each
            foreach (float s in new[] { -1f, 1f })
            {
                k.Tube(_black, 0.09f, new Vector3(s * 0.42f, 2.62f, 0.2f), new Vector3(s * 0.42f, 3f, 0.28f), new Vector3(s * 0.42f, 3.38f, 0.42f));
                foreach (float y in new[] { 2.78f, 2.92f }) k.Cyl(_amber, new Vector3(s * 0.42f, y, 0.24f), new Vector3(s * 0.42f, y + 0.06f, 0.25f), 0.105f, -1f, 12);
            }
            // Rubber mat to stand on, arrows that lead to it
            for (int i = 0; i < 12; i++) foreach (float s in new[] { -1f, 1f }) k.Box(i % 2 == 0 ? _amber : _black, new Vector3((i - 5.5f) * 0.19f, 0.032f, -1.32f + s * 0.66f), new Vector3(0.19f, 0.02f, 0.14f), 0f);
            for (int i = 0; i < 6; i++) foreach (float s in new[] { -1f, 1f }) k.Box(i % 2 == 0 ? _black : _amber, new Vector3(s * 1.08f, 0.032f, -1.32f + (i - 2.5f) * 0.197f), new Vector3(0.12f, 0.02f, 0.197f), 0f);
            k.Box(_rubber, new Vector3(0f, 0.044f, -1.32f), new Vector3(2.02f, 0.03f, 1.18f), 0.01f);
            for (int i = 0; i < 9; i++) k.Box(_black, new Vector3(-0.88f + i * 0.22f, 0.062f, -1.32f), new Vector3(0.05f, 0.012f, 1.06f), 0f);
            for (int i = 0; i < 2; i++)
                foreach (float s in new[] { -1f, 1f }) k.Box(_amber, new Vector3(s * 0.26f, 0.03f, -2.5f - i * 0.5f), new Vector3(0.74f, 0.01f, 0.18f), 0f, Quaternion.Euler(0f, s * 45f, 0f));
        }

        /// <summary>Two blades with a wide handle; the axle is the origin, they point to the south.</summary>
        private static void MainLever(PropKit k)
        {
            k.Cyl(_steel, new Vector3(-0.36f, 0f, 0f), new Vector3(0.36f, 0f, 0f), 0.05f, -1f, 12);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_dark, new Vector3(s * 0.22f - 0.05f, 0f, 0f), new Vector3(s * 0.22f + 0.05f, 0f, 0f), 0.09f, -1f, 14);
                k.Box(_steel, new Vector3(s * 0.22f, 0f, -LeverLong * 0.5f), new Vector3(0.05f, 0.11f, LeverLong), 0.012f);
                k.Cyl(_brass, new Vector3(s * 0.22f - 0.045f, 0f, -0.52f), new Vector3(s * 0.22f + 0.045f, 0f, -0.52f), 0.035f, -1f, 8);
            }
            k.Box(_red, new Vector3(0f, 0f, -0.6f), new Vector3(0.5f, 0.08f, 0.12f), 0.02f);
            k.Cyl(_amber, new Vector3(-0.42f, 0f, -LeverLong), new Vector3(0.42f, 0f, -LeverLong), 0.085f, -1f, 14, 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_black, new Vector3(s * 0.42f, 0f, -LeverLong), new Vector3(s * 0.5f, 0f, -LeverLong), 0.1f, 0.08f, 14, 0.02f);
                k.Cyl(_black, new Vector3(s * 0.3f, 0f, -LeverLong), new Vector3(s * 0.34f, 0f, -LeverLong), 0.092f, -1f, 14);
            }
        }

        /// <summary>Yellow triangle with a bolt in it. Everything the main switch has to do with carries one.</summary>
        private static void VoltSign(PropKit k, Vector3 at, Quaternion look, float r)
        {
            Matrix4x4 was = k.Frame;
            k.Shift(at, look * Quaternion.Euler(0f, 0f, 90f)); // a corner up
            k.Cyl(_black, Vector3.zero, Vector3.back * 0.03f, r, -1f, 3, 0.004f);
            k.Cyl(_amber, Vector3.back * 0.03f, Vector3.back * 0.036f, r * 0.8f, -1f, 3, 0f);
            k.Frame = was;
            k.Shift(at, look);
            void Stroke(float x0, float y0, float x1, float y1, float thick) // the bolt, from its top down
            {
                Vector3 d = new Vector3(x1 - x0, y1 - y0, 0f) * r;
                k.Box(_black, new Vector3((x0 + x1) * 0.5f * r, (y0 + y1) * 0.5f * r, -0.04f), new Vector3(thick * r, d.magnitude, 0.008f), 0f, Quaternion.FromToRotation(Vector3.up, d.normalized));
            }
            Stroke(0.1f, 0.44f, -0.12f, 0.06f, 0.14f);
            Stroke(-0.18f, 0.03f, 0.18f, 0.1f, 0.12f);
            Stroke(0.13f, 0.09f, -0.09f, -0.34f, 0.11f);
            k.Frame = was;
        }

        /// <summary>Wide work lamp on a wire across the hall. Its bulb is dead glass, the light on it is switched on by the main switch.</summary>
        private static Light HallLamp(float x, float z)
        {
            Rect r = BenSatLayout.Turbines;
            var p = new Vector3(x, 3.7f, z);
            Vector3 hook = p + Vector3.up * 0.6f;
            foreach (float end in new[] { r.yMin + 0.3f, r.yMax - 0.3f })
            {
                var top = new Vector3(x, hook.y + 0.15f, end);
                K(top).Cyl(_dark, new Vector3(x, 3.4f, end), top, 0.045f, -1f, 7);
                Wire(top, hook, 0.05f);
            }
            PropKit k = K(p).At(p, Quaternion.identity);
            k.Cyl(_cream, new Vector3(0f, -0.02f, 0f), new Vector3(0f, 0.22f, 0f), 0.52f, 0.16f, 22, 0.01f);
            k.Ring(_red, new Vector3(0f, -0.01f, 0f), Vector3.up, 0.52f, 0.03f, 22);
            k.Cyl(_dark, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.42f, 0f), 0.13f, 0.1f, 12);
            k.Cyl(_dark, new Vector3(0f, 0.4f, 0f), new Vector3(0f, 0.6f, 0f), 0.02f, -1f, 6);
            return DeadLamp("HallLamp", k, p, Vector3.down * 0.08f, 0.34f, _bulbCool, Color.Lerp(Palette.HeroCream, Palette.ArmorBlue, 0.3f), 13f, 10f);
        }

        /// <summary>Dead glass in the model, and a light with the glowing bulb over it that waits, switched off, for the main switch.</summary>
        private static Light DeadLamp(string name, PropKit k, Vector3 origin, Vector3 bulb, float size, Material lit, Color color, float intensity, float range)
        {
            k.Ball(_glass, bulb, Vector3.one * size, 12);
            Light l = PointLight(name, origin + bulb + Vector3.down * 0.1f, color, intensity, range);
            var glow = new PropKit();
            glow.Ball(lit, Vector3.up * 0.1f, Vector3.one * size * 1.06f, 12);
            glow.Build("Bulb", l.transform, _meshes, false);
            l.gameObject.SetActive(false);
            return l;
        }

        // ------------------------------------------------------------------ torn cable

        /// <summary>Wet floor inside the rectangle, striped along its rim, and the cable from the crane. Gives back where its bare end is.</summary>
        private static Vector3 BuildLeak(Rect r)
        {
            Material water = Overlay("LeakWater", "Puddle.png", Fade(Color.Lerp(Palette.SmokeGray, Palette.ArmorBlue, 0.42f) * 0.8f, 0.74f), 0.97f); // as the rain puddles, a little bluer
            water.SetFloat("_Metallic", 0.85f);
            Mark(_stain, r.center.x - 1.6f, r.center.y, 4.6f, 3.6f, 20f, 0.031f);
            Mark(water, r.center.x + 0.15f, r.center.y + 0.1f, 11.8f, 4.5f, 0f, 0.034f); // the picture has a wide empty rim: the water itself stays inside
            Mark(water, r.xMax - 0.95f, r.yMax - 0.8f, 1.8f, 1.2f, 160f, 0.036f);
            Mark(water, r.xMax - 1f, r.yMin + 0.75f, 1.5f, 1f, 70f, 0.037f);

            // Stripes: their outer edge is where it begins to hurt
            const float wide = 0.3f, lift = 0.029f;
            PropKit k = Put(r.center.x, r.center.y, 0f, PadTop);
            foreach (float s in new[] { -1f, 1f })
            {
                int n = 6;
                float part = r.width / n;
                for (int i = 0; i < n; i++) k.Box(_hazard, new Vector3((i - (n - 1) * 0.5f) * part, lift, s * (r.height * 0.5f - wide * 0.5f)), new Vector3(part - 0.05f, 0.012f, wide), 0f);
                float side = r.height - wide * 2f - 0.06f;
                for (int i = 0; i < 3; i++) k.Box(_hazard, new Vector3(s * (r.width * 0.5f - wide * 0.5f), lift, (i - 1f) * side / 3f), new Vector3(wide, 0.012f, side / 3f - 0.05f), 0f);
            }
            foreach (var (x, z, a) in new[] { (-15.4f, 99.35f, 10f), (-10.1f, 99.4f, 80f), (-12.9f, 103f, 40f) }) Mark(_stain, x, z, 1.2f, 0.5f, a, 0.04f); // worn by wheels

            // The cable that fed the crane: down from its trolley, over the floor, its end stands up out of the water
            var hang = new[] { new Vector3(-16.2f, 4.42f, 100.4f), new Vector3(-15.5f, 4.36f, 100.45f), new Vector3(-14.95f, 3.7f, 100.55f), new Vector3(-14.6f, 2.5f, 100.7f), new Vector3(-14.4f, 1.2f, 100.85f), new Vector3(-14.15f, 0.4f, 101.05f), new Vector3(-13.7f, 0.13f, 101.4f),
                new Vector3(-13f, 0.12f, 101.75f), new Vector3(-12.3f, 0.12f, 101.7f), new Vector3(-11.8f, 0.16f, 101.3f), new Vector3(-11.75f, 0.34f, 100.95f) };
            Vector3 end = hang[hang.Length - 1], tip = new Vector3(-11.85f, 0.62f, 100.7f), way = (tip - end).normalized;
            k = K(hang[4]);
            k.Tube(_black, 0.085f, hang);
            for (int i = 0; i < 3; i++) k.Cyl(_amber, Vector3.Lerp(hang[2 + i], hang[3 + i], 0.4f), Vector3.Lerp(hang[2 + i], hang[3 + i], 0.52f), 0.1f, -1f, 12);
            k.Box(_dark, hang[0], new Vector3(0.3f, 0.3f, 0.34f), 0.04f);
            k.Cyl(_red, end, end + way * 0.1f, 0.1f, 0.12f, 12);
            for (int i = 0; i < 7; i++) // strands of bare metal
            {
                Vector3 out_ = Quaternion.AngleAxis(i * 51.4f, way) * Vector3.Cross(way, Vector3.right).normalized;
                Vector3 from = end + way * 0.06f + out_ * 0.045f, mid = end + way * 0.22f + out_ * 0.06f;
                k.Tube(_brass, 0.022f, from, mid, i == 0 ? tip : tip - way * (0.03f + i % 3 * 0.04f) + out_ * (0.09f + i % 2 * 0.07f));
            }

            // What was put up as a warning, and knocked over since. All of it lies flat, nobody trips over it
            k = Put(-13f, 98.4f, 12f, PadTop);
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _red : _cream, new Vector3(-1.1f + i * 0.44f, 0.11f, 0f), new Vector3(0.44f, 0.06f, 0.28f), 0.015f, Quaternion.Euler(5f, 0f, 0f));
            foreach (float s in new[] { -0.86f, 0.86f })
            {
                k.Box(_dark, new Vector3(s, 0.06f, -0.2f), new Vector3(0.09f, 0.06f, 1f), 0.015f, Quaternion.Euler(0f, s * 6f, 0f));
                k.Box(_dark, new Vector3(s, 0.06f, -0.68f), new Vector3(0.5f, 0.06f, 0.09f), 0.015f, Quaternion.Euler(0f, s * 6f, 0f));
            }
            k.Cyl(_dark, new Vector3(1.05f, 0.1f, 0.3f), new Vector3(1.13f, 0.12f, 0.36f), 0.08f, -1f, 10);
            k.Ball(_tail, new Vector3(1.2f, 0.13f, 0.42f), new Vector3(0.18f, 0.16f, 0.18f), 9);
            foreach (var (x, z, yaw) in new[] { (-15.9f, 98.35f, -14f), (-10f, 104.05f, 16f) })
            {
                k = Put(x, z, yaw, PadTop);
                foreach (float s in new[] { -0.3f, 0.3f }) k.Cyl(_dark, new Vector3(s, 0.05f, 0.4f), new Vector3(s * 1.3f, 0.05f, -0.5f), 0.025f, -1f, 6);
                VoltSign(k, new Vector3(0f, 0.17f, 0f), Quaternion.Euler(76f, 0f, 5f), 0.6f);
            }
            return tip;
        }

        // ------------------------------------------------------------------ way out G4: into the back of the lorry

        /// <summary>The lorry of the market with its back to the south: cargo space open, doors swung wide, tail lift on the ground.</summary>
        private static void WaitingLorry(float x, float z, float yaw)
        {
            PropKit k = Put(x, z, yaw, PadTop);
            // Cab and frame as on every lorry in town (DistrictBuilder.Truck)
            k.Box(_dark, new Vector3(0f, 0.42f, -0.2f), new Vector3(1.6f, 0.22f, 8.2f), 0.03f);
            k.Box(_teal, new Vector3(0f, 1.15f, 3.15f), new Vector3(2.5f, 1.1f, 2.2f), 0.16f);
            k.Box(_carGlass, new Vector3(0f, 1.85f, 3.15f), new Vector3(2.34f, 0.7f, 1.95f), 0.14f);
            k.Box(_teal, new Vector3(0f, 2.26f, 3.05f), new Vector3(2.36f, 0.16f, 1.8f), 0.07f);
            for (int a = -1; a <= 1; a += 2) foreach (float at in new[] { 2.3f, 3.1f, 3.98f }) k.Box(_teal, new Vector3(a * 1.13f, 1.85f, at), new Vector3(0.1f, 0.8f, 0.12f), 0.02f);
            k.Box(_dark, new Vector3(0f, 0.62f, 4.32f), new Vector3(2.5f, 0.3f, 0.2f), 0.06f);
            for (int a = -1; a <= 1; a += 2) k.Ball(_bulb, new Vector3(a * 0.9f, 0.98f, 4.26f), new Vector3(0.3f, 0.3f, 0.12f), 10);
            for (int s = -1; s <= 1; s += 2) foreach (float at in new[] { 3.1f, -0.4f, -3f }) Wheel(k, new Vector3(s * 1.28f, 0.48f, at), 0.48f, 0.36f);

            // Cargo space: floor, two sides, front and roof
            const float back = -4.25f, front = 1.85f, sill = 0.6f, top = 2.97f, half = 1.38f, thick = 0.08f;
            float mid = (back + front) * 0.5f, deep = front - back, y = (sill + top) * 0.5f;
            k.Box(_dark, new Vector3(0f, sill - 0.07f, mid), new Vector3(half * 2f, 0.1f, deep), 0.02f);
            for (int i = 0; i < 9; i++) k.Box(i % 4 == 1 ? _woodLight : _woodDark, new Vector3(-1.16f + i * 0.29f, sill, mid), new Vector3(0.28f, 0.05f, deep - 0.1f), 0.008f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_cream, new Vector3(s * (half - thick * 0.5f), y, mid), new Vector3(thick, top - sill + 0.2f, deep), 0.02f);
                for (int i = 0; i < 11; i++) k.Box(_cream, new Vector3(s * (half + 0.01f), y, -4f + i * 0.56f), new Vector3(0.08f, top - sill + 0.24f, 0.09f), 0.02f);
                k.Box(_red, new Vector3(s * 1.42f, 1.3f, mid), new Vector3(0.02f, 0.3f, deep - 0.1f), 0f);
                foreach (float rail in new[] { 1.1f, 1.8f }) k.Box(_woodLight, new Vector3(s * (half - thick - 0.03f), rail, mid), new Vector3(0.05f, 0.16f, deep - 0.2f), 0.01f); // slats to tie things to
            }
            k.Box(_cream, new Vector3(0f, y, front - 0.04f), new Vector3(half * 2f, top - sill + 0.2f, thick), 0.02f);
            k.Box(_cream, new Vector3(0f, top, mid), new Vector3(half * 2f, thick, deep), 0.02f);
            for (int i = 0; i < 11; i++) k.Box(_cream, new Vector3(0f, top + 0.03f, -4f + i * 0.56f), new Vector3(half * 2f + 0.08f, 0.06f, 0.09f), 0.02f);
            k.Picture(_rustStain, new Vector3(0.3f, top + 0.066f, -2.4f), 2.2f, 3.2f, Quaternion.Euler(90f, 20f, 0f));

            // Frame of the opening with its lamps
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_dark, new Vector3(s * (half - 0.04f), y, back), new Vector3(0.14f, top - sill + 0.24f, 0.16f), 0.02f);
                k.Box(_dark, new Vector3(s * 1.1f, 0.47f, back - 0.08f), new Vector3(0.62f, 0.26f, 0.1f), 0.03f);
                k.Box(_tail, new Vector3(s * 1.22f, 0.48f, back - 0.15f), new Vector3(0.3f, 0.17f, 0.06f), 0.02f);
                k.Box(_amber, new Vector3(s * 0.94f, 0.48f, back - 0.15f), new Vector3(0.16f, 0.17f, 0.06f), 0.02f);
                k.Ball(_tail, new Vector3(s * 1.2f, top + 0.13f, back), new Vector3(0.16f, 0.12f, 0.14f), 8);
            }
            k.Box(_dark, new Vector3(0f, top + 0.02f, back), new Vector3(half * 2f + 0.08f, 0.16f, 0.18f), 0.03f);
            k.Box(_hazard, new Vector3(0f, sill - 0.05f, back - 0.03f), new Vector3(half * 2f - 0.2f, 0.12f, 0.06f), 0f);

            // Doors, folded back almost flat
            for (int s = -1; s <= 1; s += 2)
            {
                Quaternion q = Quaternion.Euler(0f, -s * 18f, 0f);
                Vector3 hinge = new Vector3(s * (half + 0.03f), y, back + 0.02f), c = hinge + q * new Vector3(s * 0.66f, 0f, 0f);
                Vector3 On(float a, float b, float o) => c + q * new Vector3(a, b, o);
                k.Box(_cream, c, new Vector3(1.28f, top - sill, 0.08f), 0.02f, q);
                k.Box(_red, On(0f, -0.48f, -0.045f), new Vector3(1.26f, 0.3f, 0.01f), 0f, q);
                k.Box(_hazard, On(0f, -1.06f, -0.045f), new Vector3(1.2f, 0.14f, 0.012f), 0f, q);
                foreach (float b in new[] { -1.12f, 1.12f }) k.Box(_dark, On(0f, b, 0f), new Vector3(1.3f, 0.07f, 0.11f), 0.015f, q);
                foreach (float a in new[] { -0.28f, 0.28f })
                {
                    k.Cyl(_steel, On(a, -1.1f, -0.08f), On(a, 1.1f, -0.08f), 0.028f, -1f, 6);
                    k.Box(_steel, On(a + 0.1f, -0.16f, -0.1f), new Vector3(0.26f, 0.05f, 0.04f), 0.01f, q);
                }
                foreach (float b in new[] { -0.8f, 0f, 0.8f }) k.Cyl(_dark, hinge + new Vector3(0f, b - 0.09f, 0f), hinge + new Vector3(0f, b + 0.09f, 0f), 0.05f, -1f, 8);
                Vector3 at = Quaternion.Euler(0f, yaw, 0f) * c;
                Block(x + at.x, z + at.z, 1.28f, 2.8f, 0.14f, yaw - s * 18f);
            }

            // Tail lift, let down on the ground
            const float lift = back - 0.9f;
            k.Box(_dark, new Vector3(0f, 0.045f, lift), new Vector3(2.5f, 0.05f, 1.4f), 0.015f);
            k.Box(_tread, new Vector3(0f, 0.075f, lift), new Vector3(2.4f, 0.03f, 1.3f), 0.01f);
            k.Box(_hazard, new Vector3(0f, 0.082f, lift - 0.62f), new Vector3(2.36f, 0.03f, 0.14f), 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                k.Box(_steel, new Vector3(s * 1.2f, 0.12f, lift + 0.05f), new Vector3(0.07f, 0.1f, 1.2f), 0.02f);
                k.Tube(_steel, 0.045f, new Vector3(s * 0.74f, 0.12f, lift + 0.3f), new Vector3(s * 0.74f, 0.22f, back + 0.02f), new Vector3(s * 0.74f, 0.42f, back + 0.3f));
            }

            // Cargo, with room for one more between it
            const float floor = sill + 0.03f;
            CrateAt(k, new Vector3(-0.8f, floor, back + 1.25f), 0.86f);
            CrateAt(k, new Vector3(-0.86f, floor + 0.86f, back + 1.35f), 0.62f);
            CrateAt(k, new Vector3(0.84f, floor, back + 1.75f), 0.8f);
            for (int i = 0; i < 3; i++) CrateAt(k, new Vector3(-0.84f + i * 0.84f, floor, back + 2.75f), 0.8f);
            for (int i = 0; i < 2; i++) CrateAt(k, new Vector3(-0.42f + i * 0.84f, floor + 0.8f, back + 2.8f), 0.76f);
            k.Box(_olive, new Vector3(0.86f, floor + 0.2f, back + 0.78f), new Vector3(0.62f, 0.4f, 0.86f), 0.03f);
            foreach (float at in new[] { 0.5f, 1.06f }) k.Box(_dark, new Vector3(0.86f, floor + 0.2f, back + at), new Vector3(0.66f, 0.43f, 0.07f), 0.015f);
            AmmoBox(k, new Vector3(0.8f, floor + 0.4f, back + 0.74f), _olive);
            k.Box(_fabricRust, new Vector3(0.02f, floor + 0.05f, back + 1.2f), new Vector3(0.7f, 0.1f, 1.3f), 0.04f); // blanket for the ride
            k.Box(_fabricCream, new Vector3(0.02f, floor + 0.13f, back + 1.62f), new Vector3(0.56f, 0.14f, 0.32f), 0.06f);
            k.Cyl(_dark, new Vector3(0f, top - 0.2f, back + 0.7f), new Vector3(0f, top - 0.05f, back + 0.7f), 0.1f, 0.06f, 10);
            k.Ball(_bulb, new Vector3(0f, top - 0.24f, back + 0.7f), new Vector3(0.2f, 0.18f, 0.2f), 10);
            Vector3 lamp = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, back + 0.6f);
            PointLight("LorryLamp", new Vector3(x + lamp.x, 2.45f, z + lamp.z), Palette.LanternAmber, 7f, 6f);
            Block(x, z, TruckSize.x, TruckSize.y, TruckSize.z, yaw);
        }

        /// <summary>Sliding gate in the northern wall with its motor. The line that feeds it comes along the wall from the power station.</summary>
        private static void LorryGate(float x, float z)
        {
            PropKit k = Put(x, z);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_wall, new Vector3(s * 3f, 1.75f, 0f), new Vector3(0.6f, 3.5f, 0.6f), 0.04f);
                k.Box(_wall, new Vector3(s * 3f, 0.2f, 0f), new Vector3(0.74f, 0.4f, 0.74f), 0.03f);
                k.Box(_hazard, new Vector3(s * 3f, 1.1f, -0.305f), new Vector3(0.5f, 1.2f, 0.02f), 0f);
            }
            // The wing: ribbed sheets in a red frame, red as the main switch
            const float w = 5.4f, h = 2.9f, face = -0.12f;
            k.Box(_teal, new Vector3(0f, 0.12f + h * 0.5f, face), new Vector3(w, h, 0.1f), 0.02f);
            for (int i = 0; i < 18; i++) k.Box(_teal, new Vector3(-w * 0.5f + (i + 0.5f) * w / 18f, 0.12f + h * 0.5f, face - 0.06f), new Vector3(w / 36f, h - 0.3f, 0.06f), 0.01f);
            foreach (float s in new[] { -1f, 0f, 1f }) k.Box(_red, new Vector3(s * (w * 0.5f - 0.09f), 0.12f + h * 0.5f, face - 0.08f), new Vector3(0.18f, h, 0.14f), 0.03f);
            foreach (float y in new[] { 0.22f, 1.5f, 2.93f }) k.Box(_red, new Vector3(0f, y, face - 0.08f), new Vector3(w, 0.18f, 0.14f), 0.03f);
            for (int i = 0; i < 6; i++) k.Box(_hazard, new Vector3((i - 2.5f) * 0.86f, 0.5f, face - 0.105f), new Vector3(0.86f, 0.34f, 0.02f), 0f);
            foreach (float s in new[] { -1f, 1f }) k.Picture(_rustStain, new Vector3(s * 1.35f, 1.9f, face - 0.096f), 1.8f, 1.7f, Quaternion.Euler(0f, 0f, s * 90f));
            VoltSign(k, new Vector3(0f, 2.02f, face - 0.16f), Quaternion.identity, 0.5f);
            // Rail above with rollers, rail in the floor
            k.Box(_dark, new Vector3(0.8f, 3.36f, -0.2f), new Vector3(7.6f, 0.26f, 0.36f), 0.03f);
            k.Box(_steel, new Vector3(0.8f, 3.2f, -0.24f), new Vector3(7.6f, 0.07f, 0.2f), 0.01f);
            foreach (float a in new[] { -2f, 0f, 2f })
            {
                k.Cyl(_steel, new Vector3(a, 3.36f, -0.38f), new Vector3(a, 3.36f, -0.44f), 0.13f, -1f, 14);
                k.Box(_dark, new Vector3(a, 3.12f, -0.36f), new Vector3(0.14f, 0.5f, 0.04f), 0.01f);
            }
            k.Box(_wall, new Vector3(0.8f, 0.03f, -0.3f), new Vector3(7.6f, 0.1f, 0.7f), 0.02f);
            k.Box(_steel, new Vector3(0.8f, 0.09f, -0.2f), new Vector3(7.5f, 0.05f, 0.1f), 0.01f);
            // Motor: gear wheel into the rack at the foot of the wing
            for (int i = 0; i < 26; i++) k.Box(_dark, new Vector3(-2.5f + i * 0.2f, 0.34f, face - 0.19f), new Vector3(0.1f, 0.1f, 0.08f), 0.01f);
            k.Box(_dark, new Vector3(-0.0f, 0.4f, face - 0.17f), new Vector3(w - 0.1f, 0.06f, 0.06f), 0.01f);
            const float m = 3.95f, line = m - 0.3f;
            k.Box(_wall, new Vector3(m, 0.14f, -0.35f), new Vector3(1.3f, 0.28f, 0.96f), 0.03f);
            k.Box(_amber, new Vector3(m, 0.72f, -0.35f), new Vector3(1.08f, 0.9f, 0.74f), 0.06f);
            k.Box(_dark, new Vector3(m, 1.2f, -0.35f), new Vector3(1.16f, 0.08f, 0.82f), 0.02f);
            for (int i = 0; i < 5; i++) k.Box(_dark, new Vector3(m + 0.14f + i * 0.09f, 0.52f, -0.725f), new Vector3(0.045f, 0.34f, 0.02f), 0.005f);
            VoltSign(k, new Vector3(m - 0.24f, 0.72f, -0.73f), Quaternion.identity, 0.26f);
            k.Cyl(_dark, new Vector3(m - 0.54f, 0.46f, -0.42f), new Vector3(m - 0.72f, 0.46f, -0.42f), 0.2f, -1f, 14);
            for (int i = 0; i < 8; i++) k.Box(_steel, new Vector3(m - 0.68f, 0.46f, -0.42f) + Quaternion.Euler(i * 45f, 0f, 0f) * new Vector3(0f, 0.21f, 0f), new Vector3(0.09f, 0.07f, 0.07f), 0.01f, Quaternion.Euler(i * 45f, 0f, 0f));
            k.Ball(_glass, new Vector3(m + 0.34f, 1.29f, -0.35f), new Vector3(0.16f, 0.16f, 0.16f), 9);
            // Thick line out of it, up the wall and away over its top
            k.Tube(_black, 0.075f, new Vector3(line, 1.1f, -0.2f), new Vector3(line, 1.4f, 0.06f), new Vector3(line, 3.5f, 0.06f), new Vector3(line, 3.9f, 0.5f), new Vector3(line, 4.6f, 1f));
            foreach (float y in new[] { 1.7f, 2.3f, 2.9f }) k.Box(_steel, new Vector3(line, y, 0.06f), new Vector3(0.28f, 0.07f, 0.2f), 0.015f);
            Vector3 last = new Vector3(x + line, 4.7f, z + 1f);
            foreach (float to in new[] { x + line, -103f, -85f, -67f })
            {
                var pole = new Vector3(to, 3.7f, z + 1f);
                PropKit p = Put(to, z + 1f);
                p.Cyl(_dark, new Vector3(0f, 3.6f, 0f), new Vector3(0f, 4.9f, 0f), 0.06f, -1f, 8);
                p.Cyl(_rustPaint, new Vector3(0f, 4.62f, 0f), new Vector3(0f, 4.8f, 0f), 0.13f, 0.08f, 12);
                var on = new Vector3(to, 4.72f, z + 1f);
                if (to != last.x) foreach (float a in new[] { -0.05f, 0.05f }) Wire(last + Vector3.up * a, on + Vector3.up * a, 0.5f);
                last = on;
            }
            // Lamp over the gate
            k = Put(x, z);
            k.Tube(_dark, 0.04f, new Vector3(0f, 3.5f, -0.2f), new Vector3(0f, 3.95f, -0.3f), new Vector3(0f, 3.95f, -0.8f));
            k.Cyl(_cream, new Vector3(0f, 3.7f, -0.84f), new Vector3(0f, 3.9f, -0.84f), 0.36f, 0.12f, 18, 0.01f);
            _gateLamp = DeadLamp("GateLamp", k, new Vector3(x, 0f, z), new Vector3(0f, 3.66f, -0.84f), 0.28f, Glow("Bulb_Go", Palette.ExtractGreen, 1.8f), Palette.ExtractGreen, 9f, 8f);
            Block(x, z - 0.1f, 6.6f, 3.3f, 0.6f);
            Block(x + m, z - 0.35f, 1.3f, 1.2f, 0.96f);
        }

        /// <summary>The pole of an exit stands north of it, which is inside the lorry here: it goes beside the open door.</summary>
        private static void MoveBeacon()
        {
            Vector2 e = BenSatLayout.TruckExit, at = e + new Vector2(-3.5f, 2.2f);
            foreach (ExtractZone zone in Object.FindObjectsByType<ExtractZone>(FindObjectsSortMode.None))
            {
                if (zone.extractId != "G4") continue;
                Transform pole = zone.transform.parent.Find(zone.name + "_Beacon");
                pole.position = new Vector3(at.x, pole.position.y, at.y);
            }
            PropKit k = Put(at.x, at.y, 0f, PadTop);
            k.Box(_wall, new Vector3(0f, 0.2f, 0f), new Vector3(0.86f, 0.4f, 0.86f), 0.04f);
            k.Box(_hazard, new Vector3(0f, 0.22f, -0.435f), new Vector3(0.8f, 0.2f, 0.02f), 0f);
            k.Cyl(_dark, new Vector3(0f, 0.38f, 0f), new Vector3(0f, 0.6f, 0f), 0.28f, 0.22f, 14);
            Block(at.x, at.y, 0.86f, 0.5f, 0.86f);
        }

        // Status ring, rim and shaft of an exit lie under these (see ScrappawSetupEditor.MakeExtract); the lid slides 2.7 m to the east

        /// <summary>Loading plate on rollers, its arrows point into the lorry.</summary>
        internal static void TruckLid(PropKit k)
        {
            k.Box(_dark, new Vector3(0f, 0.035f, 0f), new Vector3(2.36f, 0.06f, 2.36f), 0.02f);
            k.Box(_tread, new Vector3(0f, 0.075f, 0f), new Vector3(2.24f, 0.04f, 2.24f), 0.012f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_hazard, new Vector3(s * 1.04f, 0.086f, 0f), new Vector3(0.2f, 0.03f, 2.2f), 0f);
                k.Ring(_steel, new Vector3(s * 0.78f, 0.12f, -0.9f), Vector3.right, 0.08f, 0.02f, 14);
                foreach (float z in new[] { -0.8f, 0.8f }) k.Cyl(_steel, new Vector3(s * 0.9f, 0.1f, z), new Vector3(s * 0.9f, 0.115f, z), 0.05f, -1f, 8);
            }
            for (int i = 0; i < 2; i++)
                foreach (float s in new[] { -1f, 1f }) k.Box(_amber, new Vector3(s * 0.3f, 0.1f, 0.42f - i * 0.62f), new Vector3(0.86f, 0.02f, 0.22f), 0.005f, Quaternion.Euler(0f, s * 45f, 0f));
            k.Picture(_rustStain, new Vector3(0.2f, 0.098f, -0.3f), 1.4f, 1.4f, Quaternion.Euler(90f, 25f, 0f));
        }

        /// <summary>Loading bay: square frame over the round shaft, rails for the plate, kerb and painted lines up to the tail lift.</summary>
        internal static void TruckCollar(PropKit k)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_dark, new Vector3(0f, 0.1f, s * 1.14f), new Vector3(2.56f, 0.13f, 0.28f), 0.02f);
                k.Box(_dark, new Vector3(s * 1.14f, 0.1f, 0f), new Vector3(0.28f, 0.13f, 2.1f), 0.02f);
                foreach (float a in new[] { -1f, 1f }) k.Box(_void, new Vector3(s * 0.9f, 0.13f, a * 0.9f), new Vector3(0.24f, 0.03f, 0.24f), 0f); // the corners of the pit
                k.Box(_steel, new Vector3(2.62f, 0.09f, s * 0.8f), new Vector3(2.7f, 0.07f, 0.12f), 0.015f);
                k.Box(_dark, new Vector3(3.96f, 0.11f, s * 0.8f), new Vector3(0.12f, 0.14f, 0.24f), 0.02f);
                k.Picture(_lane, new Vector3(s * 1.96f, 0.064f, 0.6f), 0.2f, 5.4f, Quaternion.Euler(90f, 0f, 0f));
            }
            for (int i = 0; i < 6; i++) k.Box(i % 2 == 0 ? _hazard : _wall, new Vector3(-1.9f + i * 0.76f, 0.1f, -2.2f), new Vector3(0.74f, 0.12f, 0.26f), 0.025f); // kerb in the south
            foreach (float s in new[] { -1f, 1f }) k.Box(_amber, new Vector3(s * 1.9f, 0.175f, -2.2f), new Vector3(0.14f, 0.03f, 0.1f), 0.008f);
        }

        /// <summary>Cones at the corners of the bay.</summary>
        internal static void TruckScenery(PropKit k)
        {
            foreach (var (x, z, tip) in new[] { (-2.6f, -2.3f, false), (2.9f, -2.2f, false), (-2.7f, 0.5f, true) })
            {
                Matrix4x4 was = k.Frame;
                k.Shift(new Vector3(x, tip ? 0.2f : 0.05f, z), Quaternion.Euler(0f, x * 40f, tip ? 78f : 0f));
                k.Box(_black, new Vector3(0f, 0.03f, 0f), new Vector3(0.46f, 0.06f, 0.46f), 0.02f);
                k.Cyl(_rustPaint, new Vector3(0f, 0.06f, 0f), new Vector3(0f, 0.3f, 0f), 0.18f, 0.115f, 14);
                k.Cyl(_cream, new Vector3(0f, 0.3f, 0f), new Vector3(0f, 0.44f, 0f), 0.115f, 0.075f, 14, 0f);
                k.Cyl(_rustPaint, new Vector3(0f, 0.44f, 0f), new Vector3(0f, 0.62f, 0f), 0.075f, 0.03f, 14);
                k.Frame = was;
            }
        }
    }
}
#endif
