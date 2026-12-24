#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;

namespace Scrappaw.Editor
{
    /// <summary>The signal relay: one shape for all maps, made of whatever is lying around there.</summary>
    internal static class SignalRelays
    {
        internal struct Look
        {
            public Material floor, legs, braces, paint, trim, strap;
        }

        private const float MastZ = 0.22f, Top = 3.1f;

        /// <summary>Model, lamps and the thing one holds [E] at. It is solid; what the NavMesh sees is up to the caller.</summary>
        internal static SignalRelay Build(RelayDef def, Look look, Transform parent)
        {
            var root = new GameObject("Relay_" + def.id);
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(def.pos, Quaternion.Euler(0f, def.yaw, 0f));
            var box = root.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 1f, 0f);
            box.size = Size;
            root.AddComponent<SignalRelay>().relayId = def.id;

            var k = new PropKit();
            Body(k, look);
            k.Build("Body", root.transform, _meshes);

            var lamps = new PropKit();
            lamps.Ring(_bulbCool, new Vector3(0f, 0.2f, 0f), Vector3.up, 1.0f, 0.045f, 40);
            lamps.Ring(_bulbCool, new Vector3(0f, 2.28f, MastZ), Vector3.up, 0.43f, 0.05f, 28);
            lamps.Ball(_bulbCool, new Vector3(0f, 4.32f, MastZ), Vector3.one * 0.2f, 12);
            for (int i = 0; i < 3; i++) lamps.Ball(_bulbCool, Panel(new Vector3(-0.17f + i * 0.17f, 0.12f, -0.055f)), Vector3.one * 0.09f, 10);
            foreach (MeshRenderer r in lamps.Build("Lamps", root.transform, _meshes, false).GetComponentsInChildren<MeshRenderer>()) r.name = "Lamp";

            var dish = new PropKit();
            Dish(dish, look);
            dish.Build("Dish", root.transform, _meshes).transform.localPosition = new Vector3(0f, Top + 0.1f, MastZ);

            var light = new GameObject("RelayLight").AddComponent<Light>();
            light.transform.SetParent(root.transform, false);
            light.transform.localPosition = new Vector3(0f, 2.1f, -0.75f);
            light.type = LightType.Point;
            light.color = Palette.ArmorBlue;
            light.intensity = 6f;
            light.range = 9f;
            light.shadows = LightShadows.None;
            light.enabled = false;
            return root.GetComponent<SignalRelay>();
        }

        internal static readonly Vector3 Size = new Vector3(1.6f, 2f, 1.6f);

        private static Vector3 Panel(Vector3 p) => new Vector3(0f, 1.12f, -0.62f) + Quaternion.Euler(35f, 0f, 0f) * p;

        private static void Body(PropKit k, Look look)
        {
            k.Cyl(look.floor, new Vector3(0f, -0.1f, 0f), new Vector3(0f, 0.16f, 0f), 1.2f, 1.14f, 8, 0.03f);
            k.Ring(_dark, new Vector3(0f, 0.17f, 0f), Vector3.up, 1.0f, 0.065f, 40);
            k.Cyl(look.trim, new Vector3(0f, 0.15f, 0f), new Vector3(0f, 0.18f, 0f), 0.86f, -1f, 8, 0.005f);

            // Four legs that lean together, tied at three heights
            Vector3 Leg(int i, float y)
            {
                float t = Mathf.InverseLerp(0.16f, Top, y), half = Mathf.Lerp(0.55f, 0.15f, t);
                return new Vector3((i == 0 || i == 3 ? -1f : 1f) * half, y, MastZ + (i < 2 ? -1f : 1f) * half * 0.85f);
            }
            float[] ties = { 0.75f, 1.5f, 2.3f, Top };
            for (int i = 0; i < 4; i++)
            {
                k.Cyl(look.legs, Leg(i, 0.1f), Leg(i, Top), 0.06f, 0.045f, 9);
                k.Box(_dark, Leg(i, 0.2f), new Vector3(0.22f, 0.08f, 0.22f), 0.02f);
                int next = (i + 1) % 4;
                for (int t = 0; t < ties.Length; t++)
                {
                    k.Cyl(look.braces, Leg(i, ties[t]), Leg(next, ties[t]), 0.03f, -1f, 7);
                    k.Cyl(look.strap, Leg(i, ties[t] - 0.05f), Leg(i, ties[t] + 0.05f), 0.078f, -1f, 9);
                    if (t > 0) k.Cyl(look.braces, Leg(t % 2 == 0 ? i : next, ties[t - 1]), Leg(t % 2 == 0 ? next : i, ties[t]), 0.022f, -1f, 6);
                }
            }
            k.Cyl(_dark, new Vector3(0f, Top - 0.04f, MastZ), new Vector3(0f, Top + 0.08f, MastZ), 0.24f, 0.2f, 16);
            k.Cyl(_steel, new Vector3(0f, Top, MastZ), new Vector3(0f, 4.25f, MastZ), 0.035f, 0.02f, 8);
            for (int i = 0; i < 3; i++) k.Cyl(_steel, new Vector3(-0.3f + i * 0.06f, 3.85f + i * 0.13f, MastZ), new Vector3(0.3f - i * 0.06f, 3.85f + i * 0.13f, MastZ), 0.014f, -1f, 6);
            k.Ring(_dark, new Vector3(0f, 2.22f, MastZ), Vector3.up, 0.43f, 0.06f, 28);

            // Console, facing whoever comes to switch it on
            k.Box(look.paint, new Vector3(0f, 0.6f, -0.52f), new Vector3(0.74f, 0.88f, 0.44f), 0.05f);
            k.Box(_dark, new Vector3(0f, 0.22f, -0.52f), new Vector3(0.8f, 0.14f, 0.5f), 0.025f);
            Quaternion tilt = Quaternion.Euler(35f, 0f, 0f);
            k.Box(_dark, Panel(Vector3.zero), new Vector3(0.78f, 0.5f, 0.09f), 0.03f, tilt);
            k.Box(_cream, Panel(new Vector3(-0.17f, -0.1f, -0.048f)), new Vector3(0.24f, 0.15f, 0.02f), 0.008f, tilt);
            k.Box(_red, Panel(new Vector3(-0.15f, -0.09f, -0.062f)), new Vector3(0.012f, 0.1f, 0.01f), 0f, tilt * Quaternion.Euler(0f, 0f, 30f));
            k.Cyl(_steel, Panel(new Vector3(0.17f, -0.12f, -0.04f)), Panel(new Vector3(0.17f, -0.02f, -0.2f)), 0.022f, -1f, 8);
            k.Ball(_red, Panel(new Vector3(0.17f, -0.01f, -0.21f)), Vector3.one * 0.09f, 10);
            for (int i = 0; i < 3; i++) k.Box(_dark, new Vector3(0f, 0.5f + i * 0.09f, -0.745f), new Vector3(0.42f, 0.035f, 0.02f), 0.006f);

            // Battery beside it and the cables up the mast
            k.Box(_black, new Vector3(0.62f, 0.33f, -0.38f), new Vector3(0.34f, 0.3f, 0.46f), 0.035f);
            foreach (int s in new[] { -1, 1 }) k.Cyl(s > 0 ? _red : _brass, new Vector3(0.62f, 0.47f, -0.38f + s * 0.13f), new Vector3(0.62f, 0.54f, -0.38f + s * 0.13f), 0.035f, -1f, 9);
            k.Tube(_red, 0.022f, new Vector3(0.62f, 0.53f, -0.25f), new Vector3(0.52f, 0.72f, -0.3f), new Vector3(0.36f, 0.7f, -0.4f));
            k.Tube(_rubber, 0.035f, new Vector3(0f, 0.95f, -0.3f), new Vector3(0f, 1.2f, 0.05f), new Vector3(0f, 2.2f, MastZ), new Vector3(0f, Top, MastZ));
        }

        private static void Dish(PropKit k, Look look)
        {
            Quaternion up = Quaternion.Euler(-24f, 0f, 0f);
            Vector3 At(float x, float y, float z) => new Vector3(0f, 0.3f, -0.12f) + up * new Vector3(x, y, z);
            k.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.3f, 0f), 0.07f, -1f, 10);
            k.Cyl(look.paint, At(0f, 0f, 0.06f), At(0f, 0f, -0.16f), 0.14f, 0.56f, 26, 0.01f);
            k.Cyl(_steel, At(0f, 0f, -0.165f), At(0f, 0f, -0.17f), 0.5f, -1f, 26, 0f);
            k.Ring(_dark, At(0f, 0f, -0.16f), up * Vector3.forward, 0.55f, 0.03f, 30);
            k.Ball(_brass, At(0f, 0f, -0.48f), Vector3.one * 0.11f, 10);
            for (int i = 0; i < 3; i++)
            {
                Vector3 d = Quaternion.Euler(0f, 0f, i * 120f) * Vector3.up * 0.45f;
                k.Cyl(_dark, At(d.x, d.y, -0.16f), At(0f, 0f, -0.48f), 0.014f, -1f, 6);
            }
        }
    }
}
#endif
