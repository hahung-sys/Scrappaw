#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Editor
{
    /// <summary>Models for forest-specific items.</summary>
    public static partial class IconModels
    {
        private static void AddForestItems()
        {
            _makers["key_sawmill"] = k =>
            {
                // Heavy iron bow shaped like a circular saw blade with hooked teeth.
                const float bowY = 0.82f;
                const int teeth = 14;
                float step = 360f / teeth;
                var blade = new System.Collections.Generic.List<Vector2>(teeth * 3);
                for (int i = 0; i < teeth; i++)
                {
                    float a0 = i * step * Mathf.Deg2Rad;
                    float aTip = (i * step + step * 0.24f) * Mathf.Deg2Rad;
                    float aBack = (i * step + step * 0.72f) * Mathf.Deg2Rad;
                    blade.Add(new Vector2(Mathf.Cos(a0) * 0.44f, bowY + Mathf.Sin(a0) * 0.44f));
                    blade.Add(new Vector2(Mathf.Cos(aTip) * 0.62f, bowY + Mathf.Sin(aTip) * 0.62f));
                    blade.Add(new Vector2(Mathf.Cos(aBack) * 0.48f, bowY + Mathf.Sin(aBack) * 0.48f));
                }
                P(Iron, 0f, 0.12f, blade, 0.015f);

                // Central saw hub, wear ring and stamped paw cutout on both faces.
                C(Gunmetal, 0f, bowY, 0.075f, 0f, bowY, -0.075f, 0.34f, -1f, 32);
                R(Bronze, 0f, bowY, -0.072f, Vector3.forward, 0.33f, 0.025f);
                R(Steel, 0f, bowY, -0.062f, Vector3.forward, 0.43f, 0.018f);
                Paw(Void, 0f, bowY - 0.02f, -0.07f, 0.44f);
                Paw(Void, 0f, bowY - 0.02f, 0.07f, 0.44f);

                // Heavy rusty steel shaft with forged collar, rust bands and hollow tip.
                C(Steel, 0f, -1.12f, 0f, 0f, 0.36f, 0f, 0.135f);
                C(Iron, 0f, 0.22f, 0f, 0f, 0.42f, 0f, 0.21f, 0.18f);
                R(Bronze, 0f, 0.24f, 0f, Vector3.up, 0.19f, 0.035f);
                C(Bronze, 0f, -0.18f, 0f, 0f, 0.04f, 0f, 0.143f);
                C(Copper, 0f, -0.46f, 0f, 0f, -0.34f, 0f, 0.142f);
                R(Iron, 0f, -0.22f, 0f, Vector3.up, 0.155f, 0.03f);
                C(Iron, 0f, -1.16f, 0f, 0f, -1.04f, 0f, 0.15f, 0.135f);
                C(Void, 0f, -1.13f, 0f, 0f, -1.165f, 0f, 0.07f);

                // Heavy iron double bit (warded teeth on both sides of the shaft).
                P(Iron, 0f, 0.14f,
                    0.08f, -1.02f, 0.56f, -1.02f, 0.56f, -0.84f, 0.36f, -0.84f,
                    0.36f, -0.74f, 0.52f, -0.74f, 0.52f, -0.62f, 0.32f, -0.62f,
                    0.32f, -0.54f, 0.56f, -0.54f, 0.56f, -0.44f, 0.08f, -0.44f);
                P(Iron, 0f, 0.14f,
                    -0.08f, -0.48f, -0.52f, -0.48f, -0.52f, -0.66f, -0.32f, -0.66f,
                    -0.32f, -0.78f, -0.52f, -0.78f, -0.52f, -0.98f, -0.08f, -0.98f);
                B(Bronze, 0.24f, -0.73f, -0.072f, 0.14f, 0.10f, 0.02f, 0.005f);
                B(Copper, -0.22f, -0.62f, -0.072f, 0.12f, 0.12f, 0.02f, 0.005f);

                // Split keyring and small red cloth tag hanging from the upper-left saw rim.
                R(Steel, -0.56f, 1.18f, -0.01f, new Vector3(0.25f, 0.2f, 1f).normalized, 0.17f, 0.036f);
                k.At(new Vector3(-0.78f, 0.90f, -0.04f), Quaternion.Euler(0f, 14f, -22f));
                P(Red, 0f, 0.055f, RoundRect(0f, 0f, 0.34f, 0.60f, 0.05f), 0.015f);
                H(Brass, 0f, 0.21f, -0.032f, 0f, 0.21f, 0.032f, 0.065f, 0.035f);
                C(Void, 0f, 0.21f, -0.03f, 0f, 0.21f, 0.03f, 0.032f);
                B(Tan, 0f, -0.04f, -0.032f, 0.22f, 0.04f, 0.015f, 0.004f);
                B(Tan, 0f, -0.14f, -0.032f, 0.16f, 0.035f, 0.015f, 0.004f);
                k.At(0f, 0f, 0f);

                return new View { yaw = -18f, pitch = 14f, roll = 32f };
            };
        }
    }
}
#endif
