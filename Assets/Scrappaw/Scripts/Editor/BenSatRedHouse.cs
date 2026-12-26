#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The house with the red cross on its door: a home from outside, a place where people were counted inside.
    public static partial class BenSatBuilder
    {
        private const string RedCase = "K-09"; // stamped on everything they brought
        private const float RedTiles = 36f;    // from here on to the north the boards of the home are tiled over
        private static readonly Vector2 RedChest = new Vector2(-79.2f, 40.85f), RedKeySpot = new Vector2(-78.87f, 67.84f);

        private static void LootRedHouse(Transform root)
        {
            Rect r = BenSatLayout.RedHouse;
            LockedDoor door = ScrappawSetupEditor.MakeRoomDoor(root, "LockedDoor_RedHouse", BenSatLayout.At(r.center.x, r.yMin + 0.25f, 0f), 0f);
            door.doorName = "Nhà Dấu X Đỏ";
            door.requiredKeyId = LockedDoor.RedCross;
            door.room = BenSatLayout.RedHouseFloor;
            door.allowAxeBreach = false;
            door.questIdOnOpen = "q22_redx";

            Chest(root, "Hòm Niêm Phong K-09", RedChest.x, RedChest.y, "redx", 3, Palette.BossGold);
            Chest(root, "Tủ Thuốc Lấy Máu", -80.95f, 40.85f, "meds", 3, Palette.HeroCream);
            Chest(root, "Hòm Súng Sau Dấu X", -79.5f, 36.9f, "weapon", 3, Palette.GearOlive, true);
            // The guard of the northern checkpoint laid it on his ammunition boxes
            ScrappawSetupEditor.MakeLoosePickup(root, BenSatLayout.At(RedKeySpot.x, RedKeySpot.y, 1.1f), "key_redx", "tech", 0.6f, 0f);
        }

        private static void BuildRedHouse()
        {
            Rect r = BenSatLayout.RedHouse;
            float was = _piers;
            _piers = 20f;
            Hall(r, _plaster, _woodFloor, new[] { (r.center.x, 2.2f) }, null);
            _piers = was;
            RedStreet(r.center.x, r.yMin);
            RedHome();
            RedClinic();
            RedClipboard(RedKeySpot.x, RedKeySpot.y);
        }

        // ------------------------------------------------------------------ the door and the street

        /// <summary>2.2 x 2.8 m, the origin in its middle, seen from both sides.</summary>
        internal static void CrossDoor(PropKit k)
        {
            k.Box(_dark, Vector3.zero, new Vector3(2.2f, 2.8f, 0.12f), 0.02f);
            foreach (float f in new[] { -1f, 1f })
            {
                // Old planks, none as long as the next
                for (int i = 0; i < 6; i++)
                    k.Box(i % 3 == 1 ? _woodLight : _woodDark, new Vector3(-0.89f + i * 0.356f, i % 2 * 0.03f - 0.02f, f * 0.075f), new Vector3(0.335f, 2.62f - i % 3 * 0.05f, 0.05f), 0.015f, Quaternion.Euler(0f, 0f, i % 2 == 0 ? 0.5f : -0.6f));
                foreach (float y in new[] { -1.02f, 1.02f })
                {
                    k.Box(_steel, new Vector3(0f, y, f * 0.105f), new Vector3(2.16f, 0.13f, 0.025f), 0.01f);
                    for (int i = 0; i < 6; i++) k.Ball(_dark, new Vector3(-0.89f + i * 0.356f, y, f * 0.12f), new Vector3(0.06f, 0.06f, 0.03f), 6);
                    k.Cyl(_dark, new Vector3(1.05f, y - 0.15f, f * 0.09f), new Vector3(1.05f, y + 0.15f, f * 0.09f), 0.05f, -1f, 9);
                }
                // The cross: two strokes of a wide brush, each gone over once more, and what ran down
                float z = f * 0.122f;
                foreach (float s in new[] { -1f, 1f })
                {
                    float over = s > 0f ? f * 0.01f : 0f;
                    k.Box(_red, new Vector3(0f, 0.02f, z + over), new Vector3(2.9f, 0.3f, 0.02f), 0.008f, Quaternion.Euler(0f, 0f, s * 50f));
                    k.Box(_red, new Vector3(0.05f * s, 0.06f, z + over), new Vector3(2.6f, 0.2f, 0.024f), 0.008f, Quaternion.Euler(0f, 0f, s * 47f));
                }
                foreach (var (x, y, l) in new[] { (-0.86f, -0.98f, 0.3f), (-0.66f, -0.82f, 0.4f), (0.7f, -0.86f, 0.44f), (0.92f, -1f, 0.24f), (0.08f, -0.1f, 0.62f), (-0.12f, -0.12f, 0.36f), (-0.8f, 0.8f, 0.36f), (0.62f, 0.66f, 0.3f) })
                    RedDrip(k, new Vector3(x, y, z), l);

                k.Box(_brass, new Vector3(-0.9f, 0.02f, f * 0.12f), new Vector3(0.24f, 0.42f, 0.05f), 0.02f);
                k.Box(_void, new Vector3(-0.9f, -0.08f, f * 0.147f), new Vector3(0.05f, 0.1f, 0.004f), 0f);
                k.Tube(_brass, 0.025f, new Vector3(-0.9f, 0.12f, f * 0.14f), new Vector3(-0.9f, 0.12f, f * 0.19f), new Vector3(-0.72f, 0.12f, f * 0.19f));
                Quaternion q = Quaternion.Euler(0f, f < 0f ? 0f : 180f, 4f);
                var note = new Vector3(0.66f, 0.02f, f * 0.108f);
                k.Box(_paper, note, new Vector3(0.44f, 0.34f, 0.012f), 0f, q); // the notice of those who closed it
                Stamp(k, RedCase, note + new Vector3(0f, 0.03f, f * 0.008f), q, 0.12f, _black);
                k.Box(_black, note + new Vector3(0f, -0.1f, f * 0.008f), new Vector3(0.3f, 0.02f, 0.006f), 0f, q);
            }
        }

        /// <summary>Wet paint that ran down from here.</summary>
        private static void RedDrip(PropKit k, Vector3 top, float length)
        {
            k.Box(_red, top + Vector3.down * length * 0.5f, new Vector3(0.05f, length, 0.018f), 0.008f);
            k.Ball(_red, top + Vector3.down * length, new Vector3(0.08f, 0.11f, 0.03f), 7);
        }

        // Which of the seven bars a digit has: top, upper left, upper right, middle, lower left, lower right, bottom
        private static readonly string[] Bars = { "1110111", "0010010", "1011101", "1011011", "0111010", "1101011", "1101111", "1010010", "1111111", "1111011" };
        private static readonly Quaternion FaceUp = Quaternion.Euler(90f, 0f, 0f);

        /// <summary>Digits, K and dashes of paint; read from -Z like a picture.</summary>
        private static void Stamp(PropKit k, string text, Vector3 p, Quaternion q, float high, Material paint)
        {
            float w = high * 0.52f, t = high * 0.17f, step = w + high * 0.28f, x = (1 - text.Length) * step * 0.5f, edge = (high - t) * 0.5f;
            foreach (char c in text)
            {
                void Bar(float a, float b, float sx, float sy, float turn = 0f) => k.Box(paint, p + q * new Vector3(x + a, b, 0f), new Vector3(sx, sy, 0.01f), 0f, q * Quaternion.Euler(0f, 0f, turn));
                if (c == '-') Bar(0f, 0f, w * 0.7f, t);
                else if (c == 'K')
                {
                    Bar(-w * 0.5f, 0f, t, high);
                    foreach (float s in new[] { -1f, 1f }) Bar(0.02f * high, s * high * 0.25f, high * 0.72f, t, s * 43f);
                }
                else
                {
                    string on = Bars[c - '0'];
                    if (on[0] == '1') Bar(0f, edge, w + t, t);
                    if (on[1] == '1') Bar(-w * 0.5f, high * 0.25f, t, high * 0.5f);
                    if (on[2] == '1') Bar(w * 0.5f, high * 0.25f, t, high * 0.5f);
                    if (on[3] == '1') Bar(0f, 0f, w, t);
                    if (on[4] == '1') Bar(-w * 0.5f, -high * 0.25f, t, high * 0.5f);
                    if (on[5] == '1') Bar(w * 0.5f, -high * 0.25f, t, high * 0.5f);
                    if (on[6] == '1') Bar(0f, -edge, w + t, t);
                }
                x += step;
            }
        }

        /// <summary>Barrier tape through these points, all in a plane that faces the camera.</summary>
        private static void RedTape(PropKit k, params Vector3[] points)
        {
            for (int i = 0; i + 1 < points.Length; i++)
            {
                Vector3 d = points[i + 1] - points[i];
                k.Box(_hazard, (points[i] + points[i + 1]) * 0.5f, new Vector3(d.magnitude + 0.03f, 0.12f, 0.016f), 0f, Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            }
        }

        /// <summary>What the neighbours see. Three metres in front of the door stay free.</summary>
        private static void RedStreet(float x, float z0)
        {
            PropKit f = Put(x, z0 - 0.02f);
            f.Box(_wall, new Vector3(0f, 0.05f, -0.35f), new Vector3(4.9f, 0.08f, 0.8f), 0.025f);
            foreach (float s in new[] { -1f, 1f }) // windows behind planks
            {
                Window(f, new Vector3(s * 2.72f, 1.8f, 0f), 1.4f, 1.4f, _winDark);
                foreach (var (y, turn) in new[] { (1.4f, 6f), (1.85f, -9f), (2.25f, 4f) })
                {
                    Quaternion q = Quaternion.Euler(0f, 0f, turn * s);
                    f.Box(_woodLight, new Vector3(s * 2.72f, y, -0.16f), new Vector3(1.9f, 0.22f, 0.05f), 0.015f, q);
                    foreach (float e in new[] { -0.82f, 0.82f }) f.Ball(_dark, new Vector3(s * 2.72f, y, -0.19f) + q * new Vector3(e, 0f, 0f), new Vector3(0.05f, 0.05f, 0.03f), 6);
                }
                // The plaster has come off by the ground
                for (int i = 0; i < 5; i++) f.Box(_brick, new Vector3(s * (3.3f + i % 2 * 0.24f), 0.47f + i / 2 * 0.13f, -0.015f), new Vector3(0.24f, 0.11f, 0.03f), 0.01f);
                f.Picture(_stain, new Vector3(s * 3.1f, 1.1f, -0.03f), 1.5f, 1.2f);
            }
            foreach (var (a, y, l) in new[] { (-0.8f, 3.02f, 0.3f), (0.34f, 3.02f, 0.2f), (0.76f, 3.02f, 0.42f) }) RedDrip(f, new Vector3(a, y, -0.1f), l); // the brush went over the lintel

            // The tape is torn: one post still stands, the other one leans
            foreach (float s in new[] { -1f, 1f })
            {
                PropKit post = Put(x + s * 2.4f, z0 - 1.05f, 0f, PadTop);
                Quaternion lean = Quaternion.Euler(0f, 0f, s > 0f ? -14f : 0f);
                post.Cyl(_dark, Vector3.zero, lean * new Vector3(0f, 1.12f, 0f), 0.05f, -1f, 8);
                post.Ball(_dark, lean * new Vector3(0f, 1.14f, 0f), Vector3.one * 0.13f, 8);
                post.Cyl(_rubber, Vector3.zero, new Vector3(0f, 0.1f, 0f), 0.24f, 0.18f, 12);
                Vector3 top = lean * new Vector3(0f, 1f, -0.06f), low = lean * new Vector3(0f, 0.6f, -0.06f);
                RedTape(post, top, top + new Vector3(-s * 0.16f, -0.32f, 0f), top + new Vector3(-s * 0.14f, -0.7f, 0f), new Vector3(-s * 0.3f, 0.06f, -0.06f));
                RedTape(post, low, low + new Vector3(s * 0.1f, -0.3f, 0f), new Vector3(s * 0.2f, 0.06f, -0.06f));
                post.Box(_hazard, new Vector3(-s * 0.42f, 0.02f, -0.02f), new Vector3(0.5f, 0.012f, 0.12f), 0f, Quaternion.Euler(0f, s * 24f, 0f));
                Block(x + s * 2.4f, z0 - 1.05f, 0.3f, 1.1f, 0.3f);
                RedTape(Put(x, z0 - 0.02f), new Vector3(s * 1.26f, 1.5f, -0.12f), new Vector3(s * 1.33f, 1.1f, -0.12f), new Vector3(s * 1.28f, 0.7f, -0.12f)); // what is left on the wall
            }

            // Red lamp beside the door, candles on the step
            f = Put(x, z0 - 0.02f); // the kit of this cell stood at the posts
            f.Cyl(_dark, new Vector3(1.6f, 3.1f, 0f), new Vector3(1.6f, 3.1f, -0.4f), 0.035f, -1f, 6);
            f.Ball(_tail, new Vector3(1.6f, 2.92f, -0.4f), new Vector3(0.26f, 0.3f, 0.26f), 10);
            f.Cyl(_dark, new Vector3(1.6f, 3.02f, -0.4f), new Vector3(1.6f, 3.12f, -0.4f), 0.22f, 0.06f, 12);
            for (int i = 0; i < 6; i++)
            {
                var p = new Vector3(-2.1f + i * 0.16f, 0.09f, -0.38f - i % 2 * 0.16f);
                float tall = 0.1f + i % 3 * 0.06f;
                f.Cyl(_cream, p, p + Vector3.up * tall, 0.05f, -1f, 8);
                f.Cyl(_cream, p, p + Vector3.up * 0.015f, 0.09f, -1f, 9, 0f);
                if (i % 2 == 0) f.Ball(_bulb, p + Vector3.up * (tall + 0.05f), new Vector3(0.05f, 0.09f, 0.05f), 6);
            }
            Light red = PointLight("RedHouse", new Vector3(x, 2.5f, z0 - 1.5f), Palette.DangerCoral, 9f, 9f);
            red.gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(2f, 7f);

            // The painter stood here: his can, and the paws he walked away on
            PropKit can = Put(x + 1.75f, z0 - 0.42f, 20f, PadTop + 0.05f);
            can.Cyl(_steel, Vector3.zero, new Vector3(0f, 0.24f, 0f), 0.13f, -1f, 14);
            can.Cyl(_red, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.25f, 0f), 0.11f, -1f, 12, 0f);
            can.Ring(_red, new Vector3(0f, 0.24f, 0f), Vector3.up, 0.13f, 0.014f, 14);
            can.Box(_woodLight, new Vector3(0.05f, 0.3f, 0f), new Vector3(0.34f, 0.03f, 0.05f), 0.01f, Quaternion.Euler(0f, 30f, 8f));
            RedDrip(can, new Vector3(-0.02f, 0.22f, -0.14f), 0.16f);
            for (int i = 0; i < 6; i++) RedPaw(Put(x + 2f + i * 0.42f, z0 - 1.62f - i * 0.12f + i % 2 * 0.24f, 105f, PadTop + 0.014f), 1.2f - i * 0.12f);
            foreach (float a in new[] { -2.2f, -0.7f, 1.1f }) Paper(x + a, z0 - Rand(1.6f, 3f), 0.02f);
            Mark(_stain, x + 0.4f, z0 - 1.9f, 3f, 2f, 12f, 0.02f);

            // A dead aerial on the corner of the wall
            PropKit up = Put(x - 3.9f, z0 + 10.7f);
            up.Cyl(_steel, new Vector3(0f, 3.4f, 0f), new Vector3(0.2f, 5f, 0f), 0.03f, -1f, 6);
            foreach (float y in new[] { 4.4f, 4.65f, 4.9f }) up.Cyl(_steel, new Vector3(-0.4f, y, 0f), new Vector3(0.7f, y + 0.1f, 0f), 0.015f, -1f, 5);
        }

        private static void RedPaw(PropKit k, float size)
        {
            k.Cyl(_red, Vector3.zero, new Vector3(0f, 0.004f, 0f), 0.075f * size, -1f, 9, 0f);
            for (int i = -1; i <= 1; i++)
            {
                var toe = new Vector3(i * 0.075f, 0f, 0.1f - Mathf.Abs(i) * 0.02f) * size;
                k.Cyl(_red, toe, toe + Vector3.up * 0.004f, 0.032f * size, -1f, 6, 0f);
            }
        }

        // ------------------------------------------------------------------ what is left of the home

        private static void RedHome()
        {
            Rect r = BenSatLayout.RedHouseFloor;
            // The altar was shoved out of the way, a sheet thrown over half of it. One candle still burns
            const float ax = -79.68f, az = 34.35f, turn = -13f;
            PropKit k = Put(ax, az, turn, PadTop + 0.02f);
            k.Box(_woodDark, new Vector3(0f, 0.52f, 0f), new Vector3(1.8f, 1.02f, 0.56f), 0.03f);
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _red : _woodLight, new Vector3(-0.63f + i * 0.42f, 0.54f, -0.29f), new Vector3(0.38f, 0.8f, 0.04f), 0.015f);
            k.Box(_brass, new Vector3(0f, 1.06f, 0f), new Vector3(1.9f, 0.07f, 0.64f), 0.02f);
            k.Box(_red, new Vector3(-0.2f, 1.105f, 0f), new Vector3(1f, 0.02f, 0.6f), 0.005f);
            Quaternion lean = Quaternion.Euler(16f, 0f, 9f);
            var p = new Vector3(-0.3f, 1.5f, 0.12f);
            k.Box(_brass, p, new Vector3(0.62f, 0.76f, 0.06f), 0.02f, lean); // the cat of the house, crooked
            k.Box(_cream, p + lean * new Vector3(0f, 0f, -0.035f), new Vector3(0.5f, 0.64f, 0.02f), 0.005f, lean);
            RedCat(k, p + lean * new Vector3(0f, -0.04f, -0.045f), lean, 1f);
            foreach (float s in new[] { -0.78f, 0.12f })
            {
                k.Cyl(_brass, new Vector3(s, 1.1f, -0.08f), new Vector3(s, 1.18f, -0.08f), 0.09f, 0.05f, 10);
                k.Cyl(_red, new Vector3(s, 1.18f, -0.08f), new Vector3(s, s < 0f ? 1.36f : 1.28f, -0.08f), 0.045f, -1f, 8);
                if (s < 0f) k.Ball(_bulb, new Vector3(s, 1.42f, -0.08f), new Vector3(0.07f, 0.12f, 0.07f), 7);
            }
            k.Box(_fabricCream, new Vector3(0.62f, 1.13f, 0f), new Vector3(0.74f, 0.05f, 0.72f), 0.02f, Quaternion.Euler(0f, 5f, 0f));
            k.Box(_fabricCream, new Vector3(0.6f, 0.76f, -0.36f), new Vector3(0.72f, 0.72f, 0.05f), 0.02f, Quaternion.Euler(4f, 0f, 3f));
            k.Box(_fabricCream, new Vector3(0.98f, 0.8f, -0.02f), new Vector3(0.05f, 0.66f, 0.66f), 0.02f, Quaternion.Euler(0f, 0f, -4f));
            for (int i = 0; i < 3; i++) TubeStool(Put(ax + 0.62f, az - 0.1f, 20f + i * 9f, PadTop + 1.38f + i * 0.09f), Quaternion.identity, i == 1 ? _sea : _red); // the family's stools, piled up
            Block(ax, az, 1.95f, 1.1f, 0.66f, turn);

            // Their rug, rolled up in the corner behind it; a child's ball of wool
            PropKit roll = Put(-78.86f, 35.24f, 0f, PadTop + 0.02f);
            Vector3 foot = new Vector3(-0.16f, 0f, 0f), end = new Vector3(0.1f, 1.75f, 0f);
            roll.Cyl(_fabricRust, foot, end, 0.15f, -1f, 16);
            foreach (float t in new[] { 0.12f, 0.5f, 0.88f }) roll.Cyl(_fabricCream, Vector3.Lerp(foot, end, t), Vector3.Lerp(foot, end, t + 0.05f), 0.158f, -1f, 16);
            PropKit wool = Put(-81.05f, 34.9f, 0f, PadTop + 0.02f);
            wool.Ball(_fabricRust, new Vector3(0f, 0.13f, 0f), Vector3.one * 0.26f, 12);
            foreach (float a in new[] { 0f, 50f, 110f }) wool.Ring(_red, new Vector3(0f, 0.13f, 0f), Quaternion.Euler(a, a * 2f, 0f) * Vector3.up, 0.128f, 0.012f, 16);
            wool.Tube(_red, 0.012f, new Vector3(0.1f, 0.02f, -0.06f), new Vector3(0.24f, 0.015f, 0.12f), new Vector3(0.46f, 0.015f, 0f), new Vector3(0.6f, 0.015f, 0.2f));

            // Chairs in a row, a number over each, a bundle under each
            for (int i = 0; i < 3; i++)
            {
                float z = 34.15f + i * 0.66f;
                SchoolChair(-85.6f, z, -90f + (i == 1 ? 7f : 0f));
                PropKit b = Put(-85.5f, z, i * 25f, PadTop + 0.02f);
                b.Box(i == 1 ? _fabricCream : _fabricBlue, new Vector3(0f, 0.14f, 0f), new Vector3(0.34f, 0.26f, 0.3f), 0.09f);
                PropKit wall = Put(r.xMin, z, -90f);
                var plate = new Vector3(0f, 1.75f, -0.03f);
                wall.Box(_cream, plate, new Vector3(0.36f, 0.42f, 0.04f), 0.01f);
                Stamp(wall, (i + 7).ToString(), plate + Vector3.back * 0.026f, Quaternion.identity, 0.28f, _black);
            }
            Block(-85.58f, 34.8f, 0.6f, 0.95f, 1.86f);
            Put(r.xMin, 34.8f, -90f).Box(_red, new Vector3(0f, 1.36f, -0.02f), new Vector3(1.9f, 0.06f, 0.02f), 0f);

            // Where things were dragged over the boards
            Mark(_stain, -82.4f, 34.4f, 2f, 4.4f, 4f, 0.026f);
            foreach (float s in new[] { -0.2f, 0.2f }) Put(-81.6f + s, 33.9f, 24f, PadTop + 0.028f).Box(_joint, Vector3.zero, new Vector3(0.05f, 0.006f, 2.2f), 0f);
        }

        /// <summary>Dark head and shoulders of a cat on a photograph.</summary>
        private static void RedCat(PropKit k, Vector3 p, Quaternion q, float size)
        {
            k.Ball(_dark, p, new Vector3(0.34f, 0.3f, 0.05f) * size, 10);
            k.Ball(_dark, p + q * new Vector3(0f, -0.22f, 0f) * size, new Vector3(0.42f, 0.2f, 0.05f) * size, 9);
            foreach (float s in new[] { -1f, 1f }) k.Box(_dark, p + q * new Vector3(s * 0.11f, 0.15f, 0f) * size, new Vector3(0.11f, 0.11f, 0.03f) * size, 0f, q * Quaternion.Euler(0f, 0f, 45f));
        }

        // ------------------------------------------------------------------ what they made of it

        private static void RedClinic()
        {
            Rect r = BenSatLayout.RedHouseFloor;
            float depth = r.yMax - RedTiles, mid = (r.yMax + RedTiles) * 0.5f;
            Put(r.center.x, mid).Box(_tile, new Vector3(0f, PadTop + 0.014f, 0f), new Vector3(r.width + 0.1f, 0.03f, depth), 0f);
            Put(r.center.x, RedTiles).Box(_dark, new Vector3(0f, PadTop + 0.022f, 0f), new Vector3(r.width, 0.03f, 0.12f), 0.008f);
            // Wall paint of a hospital up to the shoulder of a cat
            foreach (var (x, z, yaw, w) in new[] { (r.center.x, r.yMax, 0f, r.width), (r.xMin, mid, -90f, depth), (r.xMax, mid, 90f, depth) })
            {
                PropKit side = Put(x, z, yaw);
                side.Box(_mint, new Vector3(0f, 0.78f, -0.03f), new Vector3(w, 0.94f, 0.07f), 0.005f);
                side.Box(_woodDark, new Vector3(0f, 1.28f, -0.035f), new Vector3(w, 0.07f, 0.1f), 0.015f);
            }
            PropKit drain = Put(-82.35f, 37.75f, 0f, PadTop + 0.03f);
            drain.Box(_dark, new Vector3(0f, 0.004f, 0f), new Vector3(0.56f, 0.014f, 0.56f), 0.004f);
            for (int i = 0; i < 5; i++) drain.Box(_void, new Vector3(-0.18f + i * 0.09f, 0.013f, 0f), new Vector3(0.045f, 0.004f, 0.44f), 0f);
            Mark(_wetPatch, -82.2f, 37.9f, 2.2f, 1.7f, 30f, 0.032f);

            // Two stretchers with straps, a drip for each, a lamp between them
            RedCot(-84.92f, 37.25f, true);
            RedCot(-84.92f, 38.72f, false);
            RedDripStand(-85.66f, 38f);
            PropKit lamp = Put(-83.72f, 37.98f, 0f, PadTop + 0.03f);
            lamp.Cyl(_dark, Vector3.zero, new Vector3(0f, 0.05f, 0f), 0.2f, 0.16f, 14);
            lamp.Cyl(_steel, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 1.72f, 0f), 0.025f, -1f, 8);
            lamp.Tube(_steel, 0.02f, new Vector3(0f, 1.7f, 0f), new Vector3(-0.24f, 1.94f, 0f), new Vector3(-0.66f, 1.9f, 0f));
            lamp.Cyl(_cream, new Vector3(-0.7f, 1.76f, 0f), new Vector3(-0.68f, 1.94f, 0f), 0.27f, 0.1f, 18);
            lamp.Ball(_bulbCool, new Vector3(-0.7f, 1.76f, 0f), new Vector3(0.36f, 0.1f, 0.36f), 12);
            Block(-83.72f, 37.98f, 0.3f, 1.8f, 0.3f);
            PointLight("RedHouseLamp", new Vector3(-84.3f, 1.8f, 37.8f), Palette.ArmorBlue, 4.6f, 7f).gameObject.AddComponent<LightFlicker>().calmSeconds = new Vector2(4f, 11f);

            // The boxes cats were carried in, one of them open
            RedCarrier(-85.55f, 36.32f, 0f, -90f, false);
            RedCarrier(-85.57f, 36.32f, 0.56f, -84f, true);
            Block(-85.55f, 36.32f, 0.72f, 1.1f, 0.54f);
            RedCool(-82.98f, 41.1f, 0f);
            RedCool(-82.96f, 41.1f, 0.42f);
            Block(-82.98f, 41.1f, 0.6f, 0.85f, 0.5f);

            RedDesk(-84.55f, 40.92f);
            RedMapBoard(-84.55f, r.yMax);
            RedTally(-80.25f, r.yMax);
            PropKit clock = Put(-82.6f, r.yMax);
            clock.Box(_woodDark, new Vector3(0f, 2.62f, -0.05f), new Vector3(0.62f, 0.62f, 0.09f), 0.03f);
            clock.Picture(_clock, new Vector3(0f, 2.62f, -0.1f), 0.52f, 0.52f);
            RedSeals(Put(RedChest.x, RedChest.y, 0f, PadTop), new Vector3(1.15f, 0.7176f, 1.15f));
            foreach (var (x, z) in new[] { (-82.6f, 39.9f), (-83.1f, 39.4f), (-81.9f, 36.6f), (-81.6f, 38.8f), (-82.9f, 35.4f), (-81.2f, 37.9f) }) Paper(x, z, 0.03f);
        }

        /// <summary>Folding stretcher, 2 m along X, its head by the western wall. Strapped shut, or thrown open in a hurry.</summary>
        private static void RedCot(float x, float z, bool shut)
        {
            PropKit k = Put(x, z, 0f, PadTop + 0.03f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Cyl(_steel, new Vector3(-1f, 0.5f, s * 0.36f), new Vector3(1f, 0.5f, s * 0.36f), 0.032f, -1f, 9);
                foreach (float e in new[] { -1f, 1f }) k.Cyl(_rubber, new Vector3(e * 1f, 0.5f, s * 0.36f), new Vector3(e * 1.08f, 0.5f, s * 0.36f), 0.042f, -1f, 9);
                foreach (float a in new[] { -0.66f, 0.66f }) k.Cyl(_dark, new Vector3(a, 0f, s * 0.36f), new Vector3(a, 0.5f, -s * 0.36f), 0.025f, -1f, 7);
            }
            k.Box(_fabricSage, new Vector3(0f, 0.515f, 0f), new Vector3(1.86f, 0.05f, 0.72f), 0.02f);
            k.Box(_fabricCream, new Vector3(0f, 0.57f, 0f), new Vector3(1.78f, 0.09f, 0.64f), 0.035f);
            k.Box(_fabricCream, new Vector3(-0.68f, 0.65f, 0f), new Vector3(0.34f, 0.13f, 0.5f), 0.05f, Quaternion.Euler(0f, shut ? 0f : 13f, 0f));
            if (shut) k.Box(_fabricSage, new Vector3(0.24f, 0.62f, 0f), new Vector3(1.24f, 0.09f, 0.74f), 0.035f);
            else
            {
                k.Box(_fabricSage, new Vector3(0.6f, 0.65f, -0.06f), new Vector3(0.5f, 0.12f, 0.74f), 0.05f, Quaternion.Euler(0f, 16f, 4f));
                k.Box(_fabricSage, new Vector3(0.62f, 0.4f, -0.42f), new Vector3(0.46f, 0.5f, 0.05f), 0.02f, Quaternion.Euler(-7f, 0f, 5f));
            }
            foreach (float a in new[] { -0.36f, 0.12f, 0.6f }) // straps
            {
                if (shut)
                {
                    k.Box(_woodDark, new Vector3(a, 0.675f, 0f), new Vector3(0.1f, 0.025f, 0.8f), 0.008f);
                    k.Box(_brass, new Vector3(a, 0.69f, -0.12f), new Vector3(0.15f, 0.03f, 0.12f), 0.01f);
                }
                foreach (float s in new[] { -1f, 1f }) k.Box(_woodDark, new Vector3(a, shut ? 0.56f : 0.4f, s * 0.41f), new Vector3(0.1f, shut ? 0.24f : 0.42f, 0.025f), 0.008f, Quaternion.Euler(shut ? 0f : s * -8f, 0f, 0f));
                if (!shut) k.Box(_brass, new Vector3(a, 0.2f, -0.44f), new Vector3(0.15f, 0.12f, 0.03f), 0.01f);
            }
            Block(x, z, 2.06f, 0.65f, 0.84f);
        }

        private static void RedDripStand(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop + 0.03f);
            for (int i = 0; i < 4; i++) k.Cyl(_steel, new Vector3(0f, 0.08f, 0f), Quaternion.Euler(0f, 45f + i * 90f, 0f) * new Vector3(0f, 0.02f, 0.2f), 0.018f, -1f, 6);
            k.Cyl(_steel, new Vector3(0f, 0.05f, 0f), new Vector3(0f, 1.95f, 0f), 0.02f, -1f, 7);
            k.Cyl(_steel, new Vector3(0f, 1.92f, -0.24f), new Vector3(0f, 1.92f, 0.24f), 0.016f, -1f, 6);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_glass, new Vector3(0f, 1.7f, s * 0.22f), new Vector3(0.18f, 0.32f, 0.09f), 0.035f);
                k.Box(s < 0f ? _red : _amber, new Vector3(0.012f, 1.65f, s * 0.22f), new Vector3(0.19f, 0.17f, 0.095f), 0.03f);
                k.Tube(_paper, 0.013f, new Vector3(0f, 1.54f, s * 0.22f), new Vector3(0.12f, 1.1f, s * 0.26f), new Vector3(0.3f, 0.76f, s * 0.42f), new Vector3(0.5f, 0.7f, s * 0.5f));
            }
        }

        /// <summary>Plastic box with a barred door, in which a cat is carried.</summary>
        private static void RedCarrier(float x, float z, float lift, float yaw, bool open)
        {
            PropKit k = Put(x, z, yaw, PadTop + 0.03f + lift);
            k.Box(_teal, new Vector3(0f, 0.15f, 0f), new Vector3(0.52f, 0.28f, 0.7f), 0.05f);
            k.Box(_cream, new Vector3(0f, 0.38f, 0f), new Vector3(0.5f, 0.28f, 0.68f), 0.08f);
            k.Box(_dark, new Vector3(0f, 0.27f, 0f), new Vector3(0.56f, 0.035f, 0.74f), 0.01f);
            k.Box(_void, new Vector3(0f, 0.28f, -0.352f), new Vector3(0.36f, 0.36f, 0.02f), 0.01f);
            foreach (float s in new[] { -1f, 1f }) foreach (float e in new[] { -1f, 1f }) k.Box(_steel, new Vector3(s * 0.275f, 0.27f, e * 0.22f), new Vector3(0.02f, 0.12f, 0.07f), 0.005f);
            Quaternion q = Quaternion.Euler(0f, open ? 70f : 0f, 0f);
            var hinge = new Vector3(-0.18f, 0.28f, -0.375f);
            for (int i = 0; i < 5; i++) k.Cyl(_steel, hinge + q * new Vector3(0.03f + i * 0.075f, -0.17f, 0f), hinge + q * new Vector3(0.03f + i * 0.075f, 0.17f, 0f), 0.011f, -1f, 5);
            foreach (float y in new[] { -0.17f, 0f, 0.17f }) k.Cyl(_steel, hinge + q * new Vector3(0f, y, 0f), hinge + q * new Vector3(0.36f, y, 0f), 0.013f, -1f, 5);
            if (!open) return; // the upper one shows its handle and its number
            k.Tube(_dark, 0.022f, new Vector3(0f, 0.5f, 0.16f), new Vector3(0f, 0.58f, 0.13f), new Vector3(0f, 0.58f, -0.13f), new Vector3(0f, 0.5f, -0.16f));
            Stamp(Put(x, z - 0.13f, 0f, PadTop + 0.03f + lift), RedCase, new Vector3(0f, 0.526f, 0f), FaceUp, 0.13f, _black);
        }

        /// <summary>Cool box for what was taken.</summary>
        private static void RedCool(float x, float z, float lift)
        {
            PropKit k = Put(x, z, lift > 0f ? 5f : -3f, PadTop + 0.03f + lift);
            k.Box(_cream, new Vector3(0f, 0.16f, 0f), new Vector3(0.56f, 0.3f, 0.42f), 0.035f);
            k.Box(_sea, new Vector3(0f, 0.35f, 0f), new Vector3(0.6f, 0.11f, 0.46f), 0.03f);
            foreach (float s in new[] { -1f, 1f }) k.Box(_steel, new Vector3(s * 0.19f, 0.27f, -0.22f), new Vector3(0.07f, 0.13f, 0.02f), 0.005f);
            k.Ball(_red, new Vector3(0f, 0.13f, -0.215f), new Vector3(0.13f, 0.13f, 0.03f), 10); // a drop
            k.Box(_red, new Vector3(0f, 0.18f, -0.215f), new Vector3(0.08f, 0.08f, 0.02f), 0f, Quaternion.Euler(0f, 0f, 45f));
            if (lift > 0f) Stamp(k, RedCase, new Vector3(0f, 0.41f, 0f), FaceUp, 0.14f, _black);
        }

        private static void RedDesk(float x, float z)
        {
            PropKit k = Put(x, z, 0f, PadTop + 0.03f);
            k.Box(_woodDark, new Vector3(0f, 0.76f, 0f), new Vector3(2.2f, 0.08f, 0.88f), 0.02f);
            foreach (float s in new[] { -1f, 1f })
            {
                k.Box(_woodDark, new Vector3(s * 0.76f, 0.37f, 0.03f), new Vector3(0.58f, 0.72f, 0.74f), 0.02f);
                for (int i = 0; i < 3; i++)
                {
                    bool pulled = s > 0f && i == 2; // somebody emptied it
                    var c = new Vector3(s * 0.76f, 0.16f + i * 0.22f, pulled ? -0.46f : -0.35f);
                    k.Box(_woodLight, c, new Vector3(0.5f, 0.19f, pulled ? 0.26f : 0.04f), 0.012f);
                    k.Ball(_brass, c + new Vector3(0f, 0f, pulled ? -0.145f : -0.035f), Vector3.one * 0.06f, 7);
                }
            }
            const float top = 0.8f;
            // The book with the numbers, its stamp and its ink
            foreach (float s in new[] { -1f, 1f })
            {
                Quaternion page = Quaternion.Euler(0f, 0f, s * -4f);
                k.Box(_paper, new Vector3(-0.16f + s * 0.16f, top + 0.025f, -0.12f), new Vector3(0.31f, 0.04f, 0.44f), 0.008f, page);
                for (int i = 0; i < 5; i++) k.Box(i == 4 && s > 0f ? _red : _black, new Vector3(-0.16f + s * 0.16f, top + 0.047f, 0.02f - i * 0.07f), new Vector3(0.22f, 0.004f, 0.018f), 0f, page);
            }
            k.Box(_red, new Vector3(-0.16f, top + 0.004f, -0.12f), new Vector3(0.7f, 0.02f, 0.5f), 0.006f);
            k.Box(_dark, new Vector3(0.3f, top + 0.02f, -0.22f), new Vector3(0.2f, 0.035f, 0.15f), 0.01f);
            k.Box(_red, new Vector3(0.3f, top + 0.04f, -0.22f), new Vector3(0.16f, 0.01f, 0.11f), 0f);
            k.Box(_woodLight, new Vector3(0.5f, top + 0.03f, -0.2f), new Vector3(0.13f, 0.06f, 0.09f), 0.01f);
            k.Cyl(_woodDark, new Vector3(0.5f, top + 0.06f, -0.2f), new Vector3(0.5f, top + 0.17f, -0.2f), 0.022f, 0.035f, 8);
            // Little tubes in a rack
            foreach (float y in new[] { 0.012f, 0.07f }) k.Box(_steel, new Vector3(0.62f, top + y, 0.2f), new Vector3(0.56f, 0.02f, 0.2f), 0.006f);
            for (int i = 0; i < 10; i++)
            {
                if (i == 3 || i == 8) continue; // two are missing
                var p = new Vector3(0.42f + i % 5 * 0.1f, top + 0.02f, 0.15f + i / 5 * 0.1f);
                k.Cyl(i % 4 == 2 ? _glass : _red, p, p + Vector3.up * 0.13f, 0.03f, -1f, 8);
                k.Cyl(_cream, p + Vector3.up * 0.13f, p + Vector3.up * 0.18f, 0.034f, -1f, 8);
            }
            // Files, tied up; the lamp
            for (int i = 0; i < 4; i++) k.Box(i % 2 == 0 ? _card : _fabricCream, new Vector3(-0.82f, top + 0.04f + i * 0.065f, 0.12f), new Vector3(0.4f, 0.06f, 0.46f), 0.01f, Quaternion.Euler(0f, i * 7f - 9f, 0f));
            Stamp(k, RedCase, new Vector3(-0.82f, top + 0.27f, 0.1f), Quaternion.Euler(90f, 12f, 0f), 0.12f, _red);
            k.Cyl(_dark, new Vector3(-0.42f, top, 0.26f), new Vector3(-0.42f, top + 0.05f, 0.26f), 0.13f, 0.1f, 14);
            k.Tube(_brass, 0.02f, new Vector3(-0.42f, top + 0.04f, 0.26f), new Vector3(-0.48f, top + 0.4f, 0.28f), new Vector3(-0.3f, top + 0.56f, 0.14f));
            Quaternion tip = Quaternion.Euler(-28f, 0f, 0f);
            var head = new Vector3(-0.28f, top + 0.52f, 0.08f);
            k.Cyl(_teal, head + tip * new Vector3(0f, -0.09f, 0f), head + tip * new Vector3(0f, 0.09f, 0f), 0.2f, 0.07f, 16);
            k.Ball(_bulb, head + tip * new Vector3(0f, -0.09f, 0f), new Vector3(0.24f, 0.1f, 0.24f), 9);
            Block(x, z, 2.2f, 0.95f, 0.9f);
            PointLight("RedHouseDesk", new Vector3(x + 0.1f, 1.7f, z - 0.75f), Palette.LanternAmber, 5.5f, 6.5f);
            SchoolChair(x + 0.35f, z - 0.98f, 206f); // pushed back in a hurry
        }

        /// <summary>Town map and photographs, joined by a red thread. Some of the cats have been crossed out.</summary>
        private static void RedMapBoard(float x, float wall)
        {
            PropKit k = Put(x, wall);
            const float y = 2.22f;
            k.Box(_woodDark, new Vector3(0f, y, -0.04f), new Vector3(2.76f, 1.6f, 0.08f), 0.02f);
            k.Box(_card, new Vector3(0f, y, -0.075f), new Vector3(2.6f, 1.44f, 0.03f), 0f);
            k.Picture(_map, new Vector3(-0.58f, y + 0.02f, -0.095f), 1.26f, 1.02f, Quaternion.Euler(0f, 0f, 1.5f));
            (float x, float y, float turn, bool gone)[] photos = { (0.32f, 0.42f, 4f, true), (0.76f, 0.4f, -5f, true), (1.12f, 0.14f, 3f, false), (0.38f, -0.32f, -4f, false), (0.86f, -0.4f, 5f, true) };
            Vector3[] pins = { new Vector3(-0.92f, y + 0.26f, -0.12f), new Vector3(-0.5f, y + 0.34f, -0.12f), new Vector3(-0.2f, y - 0.02f, -0.12f), new Vector3(-0.72f, y - 0.24f, -0.12f), new Vector3(-0.3f, y - 0.36f, -0.12f) };
            for (int i = 0; i < photos.Length; i++)
            {
                var (a, b, turn, gone) = photos[i];
                Quaternion q = Quaternion.Euler(0f, 0f, turn);
                var c = new Vector3(a, y + b, -0.1f);
                k.Box(_paper, c, new Vector3(0.34f, 0.42f, 0.012f), 0f, q);
                k.Box(_fabricCream, c + q * new Vector3(0f, 0.03f, -0.006f), new Vector3(0.28f, 0.3f, 0.008f), 0f, q);
                RedCat(k, c + q * new Vector3(0f, 0.06f, -0.014f), q, 0.6f);
                if (gone) foreach (float s in new[] { -1f, 1f }) k.Box(_red, c + new Vector3(0f, 0f, -0.034f), new Vector3(0.46f, 0.045f, 0.008f), 0f, q * Quaternion.Euler(0f, 0f, s * 48f));
                Vector3 pin = c + q * new Vector3(0f, 0.19f, -0.02f);
                k.Ball(_brass, pin, Vector3.one * 0.05f, 6);
                k.Ball(_red, pins[i], Vector3.one * 0.065f, 7);
                k.Cyl(_red, pins[i], pin, 0.012f, -1f, 5);
                if (i > 0) k.Cyl(_red, pins[i - 1], pins[i], 0.012f, -1f, 5);
            }
            k.Box(_paper, new Vector3(-0.98f, y - 0.62f, -0.1f), new Vector3(0.44f, 0.17f, 0.012f), 0f, Quaternion.Euler(0f, 0f, 3f));
            Stamp(k, RedCase, new Vector3(-0.98f, y - 0.62f, -0.108f), Quaternion.Euler(0f, 0f, 3f), 0.11f, _red);
        }

        /// <summary>Somebody counted on the plaster. The last days are red.</summary>
        private static void RedTally(float x, float wall)
        {
            PropKit k = Put(x, wall);
            Stamp(k, RedCase, new Vector3(0f, 3f, -0.012f), Quaternion.identity, 0.42f, _red);
            foreach (var (a, l) in new[] { (-0.62f, 0.2f), (0.2f, 0.3f), (0.66f, 0.16f) }) RedDrip(k, new Vector3(a, 2.8f, -0.012f), l);
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 5; i++)
                {
                    if (row == 2 && i == 4) continue;
                    Material paint = row == 2 && i > 1 ? _red : _dark;
                    var c = new Vector3(-1.16f + i * 0.58f + row % 2 * 0.06f, 2.34f - row * 0.38f, -0.012f);
                    for (int s = 0; s < 4; s++) k.Box(paint, c + new Vector3(-0.15f + s * 0.1f, 0f, 0f), new Vector3(0.032f, Rand(0.24f, 0.3f), 0.012f), 0f, Quaternion.Euler(0f, 0f, Rand(-6f, 6f)));
                    if (row < 2 || i < 3) k.Box(paint, c + Vector3.back * 0.008f, new Vector3(0.5f, 0.034f, 0.012f), 0f, Quaternion.Euler(0f, 0f, 24f));
                }
        }

        /// <summary>Irons, seals and the number on the body of the chest that matters. Its lid stays free to open.</summary>
        private static void RedSeals(PropKit k, Vector3 s)
        {
            float w = s.x * 0.5f, d = s.z * 0.5f;
            foreach (float a in new[] { -1f, 1f })
            {
                foreach (float b in new[] { -1f, 1f }) k.Box(_dark, new Vector3(a * (w - 0.04f), s.y * 0.5f, b * (d - 0.04f)), new Vector3(0.16f, s.y - 0.02f, 0.16f), 0.02f);
                foreach (float y in new[] { 0.07f, s.y - 0.1f })
                {
                    k.Box(_dark, new Vector3(0f, y, a * (d + 0.005f)), new Vector3(s.x, 0.1f, 0.04f), 0.01f);
                    k.Box(_dark, new Vector3(a * (w + 0.005f), y, 0f), new Vector3(0.04f, 0.1f, s.z), 0.01f);
                }
                k.Tube(_steel, 0.024f, new Vector3(a * (w + 0.01f), 0.38f, -0.2f), new Vector3(a * (w + 0.09f), 0.46f, -0.2f), new Vector3(a * (w + 0.09f), 0.46f, 0.2f), new Vector3(a * (w + 0.01f), 0.38f, 0.2f));
                k.Box(_paper, new Vector3(a * 0.4f, 0.36f, -d - 0.032f), new Vector3(0.11f, 0.6f, 0.012f), 0f, Quaternion.Euler(0f, 0f, a * 3f)); // seals of paper and wax
                k.Cyl(_red, new Vector3(a * 0.4f, 0.4f, -d - 0.03f), new Vector3(a * 0.4f, 0.4f, -d - 0.06f), 0.075f, -1f, 12, 0.008f);
            }
            k.Box(_cream, new Vector3(0f, 0.36f, -d - 0.012f), new Vector3(0.56f, 0.3f, 0.03f), 0.01f);
            Stamp(k, RedCase, new Vector3(0f, 0.36f, -d - 0.031f), Quaternion.identity, 0.19f, _red);
        }

        /// <summary>On the ammunition boxes of the checkpoint: the list the key belongs to.</summary>
        private static void RedClipboard(float x, float z)
        {
            PropKit k = Put(x, z, 14f, PadTop + 1.005f);
            k.Box(_woodDark, new Vector3(0f, 0.012f, 0f), new Vector3(0.4f, 0.024f, 0.52f), 0.006f);
            k.Box(_paper, new Vector3(0f, 0.028f, -0.02f), new Vector3(0.34f, 0.01f, 0.44f), 0f);
            k.Box(_steel, new Vector3(0f, 0.04f, 0.22f), new Vector3(0.16f, 0.03f, 0.06f), 0.01f);
            Stamp(k, RedCase, new Vector3(0f, 0.034f, 0.11f), FaceUp, 0.09f, _red);
            for (int i = 0; i < 4; i++) k.Box(_black, new Vector3(-0.02f, 0.034f, 0.01f - i * 0.06f), new Vector3(0.24f - i % 2 * 0.05f, 0.004f, 0.014f), 0f);
        }
    }
}
#endif
