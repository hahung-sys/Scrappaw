#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The cellar under the army store: a room with the ladder and the merchant's corner, the store, a corridor full of gas
    // and behind it a clean room with the way into the sewer. It stands beside the map, see CellarDef.
    public static partial class RungCamBuilder
    {
        private const float CellarHeight = 2.8f, CellarSill = 1f; // walls towards the camera are only a sill
        private static readonly Rect LadderRoom = Rect.MinMaxRect(-22f, -4f, -12f, 10f), StoreRoom = Rect.MinMaxRect(-12f, -6f, 4f, 8f),
            GasRoom = Rect.MinMaxRect(4f, -3f, 15f, 3f), CleanRoom = Rect.MinMaxRect(15f, -5f, 26f, 7f);

        /// <summary>Things with a script.</summary>
        private static void MakeCellar(Transform root)
        {
            CellarPortal Portal(string name, Vector3 at, bool down)
            {
                var go = new GameObject(name);
                go.transform.SetParent(root, false);
                go.transform.position = at;
                var reach = go.AddComponent<SphereCollider>();
                reach.isTrigger = true;
                reach.radius = 1f;
                var portal = go.AddComponent<CellarPortal>();
                portal.down = down;
                return portal;
            }
            Vector2 h = RungCamLayout.Hatch, l = RungCamLayout.CellarLadder, m = RungCamLayout.CellarMerchant;
            Portal("Cellar_Hatch", On(h.x, h.y - 3.4f, 0.3f), true);
            Portal("Cellar_Ladder", RungCamLayout.Under(l.x, l.y, 0.3f), false);

            var trader = new GameObject("RaidMerchant");
            trader.transform.SetParent(root, false);
            trader.transform.SetPositionAndRotation(RungCamLayout.Under(m.x, m.y, 0f), Quaternion.Euler(0f, 180f, 0f));
            var body = trader.AddComponent<CapsuleCollider>();
            body.height = 1.7f;
            body.radius = 0.45f;
            body.center = new Vector3(0f, 0.85f, 0f);
            trader.AddComponent<RaidMerchant>();

            Rect g = RungCamLayout.CellarGas;
            var gas = new GameObject("ToxicZone");
            gas.transform.SetParent(root, false);
            gas.transform.position = RungCamLayout.Under(g.center.x, g.center.y, 0f);
            gas.AddComponent<ToxicZone>().size = g.size;

            Vector3 crate = RungCamLayout.Under(24.2f, 5f, 0f);
            ScrappawSetupEditor.MakeStyledCrate(root, "Hòm Kho Kín Dưới Hầm", crate, "depot", 4, false, Palette.PropContainer, false);
            void Find(string id, string pool, float x, float z, float chance, float other) => ScrappawSetupEditor.MakeLoosePickup(root, RungCamLayout.Under(x, z, 0.2f), id, pool, chance, other);
            Find("gunpowder", "weapon", -7.8f, 5.4f, 0.9f, 0.7f);
            Find("pcb", "tech", 2.4f, 6.6f, 0.8f, 0.6f);
            Find("coin_pouch", "general", -10.6f, -4.8f, 0.7f, 0f);
            Find("medkit", "meds", 17.2f, -3.6f, 0.7f, 0.5f);
            // above ground: the mask was taken up here, and what bandits hide
            ScrappawSetupEditor.MakeLoosePickup(root, On(79.4f, 115f, 0.2f), "gas_mask", "weapon", 0.65f, 0f);
            foreach (var (x, z) in new[] { (-66.4f, 43.6f), (79.6f, -93.4f), (17.6f, 72f) })
                ScrappawSetupEditor.MakeLoosePickup(root, On(x, z, 0.2f), "coin_pouch", "general", 0.45f, 0f);
        }

        private static void BuildCellar()
        {
            Vector2 c = RungCamLayout.Cellar;
            Vector3 middle = RungCamLayout.Under(2f, 2f, 0f);
            GameObject earth = Box("Cellar_Earth", middle + Vector3.down * 0.56f, new Vector3(150f, 1f, 130f), _earth); // black all around it
            Object.DestroyImmediate(earth.GetComponent<Collider>());
            Solid(middle + Vector3.down * 0.5f, new Vector3(52f, 1f, 20f), "Cellar_Ground");

            foreach (Rect r in new[] { LadderRoom, StoreRoom, GasRoom, CleanRoom }) CellarFloor(Put(c.x + r.center.x, c.y + r.center.y), r.width, r.height);

            void Wall(float x0, float z0, float x1, float z1, bool sill = false)
            {
                bool along = Mathf.Abs(x1 - x0) > Mathf.Abs(z1 - z0);
                float length = (along ? Mathf.Abs(x1 - x0) : Mathf.Abs(z1 - z0)) + (along ? 0.6f : 0f), x = c.x + (x0 + x1) * 0.5f, z = c.y + (z0 + z1) * 0.5f;
                CellarWall(Put(x, z, along ? 0f : 90f), length, sill ? CellarSill : CellarHeight);
                Solid(new Vector3(x, CellarHeight * 0.5f, z), along ? new Vector3(length, CellarHeight, 0.6f) : new Vector3(0.6f, CellarHeight, length), "Cellar_Wall");
            }
            const float door = 1.6f, lockGap = 1.35f;
            Rect a = LadderRoom, b = StoreRoom, g = GasRoom, d = CleanRoom;
            Wall(a.xMin, a.yMax, a.xMax, a.yMax);
            Wall(b.xMin, b.yMax, b.xMax, b.yMax);
            Wall(g.xMin, g.yMax, g.xMax, g.yMax);
            Wall(d.xMin, d.yMax, d.xMax, d.yMax);
            Wall(a.xMin, a.yMin, a.xMax, a.yMin, true);
            Wall(b.xMin, b.yMin, b.xMax, b.yMin, true);
            Wall(g.xMin, g.yMin, g.xMax, g.yMin, true);
            Wall(d.xMin, d.yMin, d.xMax, d.yMin, true);
            Wall(a.xMin, a.yMin, a.xMin, a.yMax);
            Wall(d.xMax, d.yMin, d.xMax, d.yMax);
            Wall(a.xMax, b.yMin, a.xMax, -door);
            Wall(a.xMax, door, a.xMax, a.yMax);
            Wall(b.xMax, b.yMin, b.xMax, -door);
            Wall(b.xMax, door, b.xMax, b.yMax);
            Wall(d.xMin, d.yMin, d.xMin, -lockGap);
            Wall(d.xMin, lockGap, d.xMin, d.yMax);

            void Thing(float x, float z, float yaw, System.Action<PropKit> model, Vector3 solid = default, string name = "Cellar_Prop")
            {
                model(Put(c.x + x, c.y + z, yaw));
                if (solid != default) Block(name, c.x + x, 0f, c.y + z, yaw, solid);
            }
            // The ladder and the merchant's corner
            Vector2 l = RungCamLayout.CellarLadder, m = RungCamLayout.CellarMerchant;
            Thing(l.x, 9.4f, 0f, CellarLadder, new Vector3(1.2f, 2.6f, 0.6f));
            Thing(m.x - 2.8f, m.y + 0.1f, 0f, TraderStall, new Vector3(3.6f, 1f, 1.2f), "Trader_Stall");
            Thing(-13.1f, 3.9f, 90f, TraderNook, new Vector3(3f, 0.6f, 1.2f));
            Thing(-21.4f, 0.4f, -90f, PipeCluster, new Vector3(2.6f, 2.2f, 0.6f));
            Thing(-19.6f, -3.3f, 180f, k => CellarShelf(k, 0), new Vector3(2.4f, 1.9f, 0.6f));
            // The store: shelves to hide behind
            foreach (var (x, z, yaw, kind) in new[] { (-9.6f, 7.3f, 0f, 0), (-6.8f, 7.3f, 0f, 1), (0.4f, 7.3f, 0f, 0), (-6.2f, 2f, 0f, 1), (-1.6f, 1.8f, 4f, 0), (-6f, -2.2f, -3f, 0), (-1.2f, -2.1f, 0f, 2) })
                Thing(x, z, yaw, k => CellarShelf(k, kind), new Vector3(2.4f, 1.9f, 0.6f), "Cellar_Shelf");
            Thing(3f, 2.5f, -30f, GasSign, new Vector3(0.6f, 1.6f, 0.3f));
            // The corridor
            Thing(11.4f, 2.1f, 0f, GasLeak, new Vector3(1.5f, 0.9f, 0.9f), "Gas_Drums");
            Thing(6.6f, -2.2f, 174f, GasLeak, new Vector3(1.5f, 0.9f, 0.8f), "Gas_Drums");
            Thing(7.8f, 2.45f, 0f, PipeCluster, new Vector3(2.6f, 2.2f, 0.6f));
            Thing(15f, 0f, 90f, AirLock);
            // The clean room and the sewer
            Vector2 e = RungCamLayout.CellarExit;
            Block("ExitScenery", c.x + e.x, 0f, c.y + e.y + 4.4f, 0f, new Vector3(6.2f, 2.2f, 1f));
            Thing(16.4f, 6.2f, 0f, FanUnit, new Vector3(1.6f, 1.5f, 0.9f));
            Thing(25.3f, -1.6f, 90f, k => CellarShelf(k, 0), new Vector3(2.4f, 1.9f, 0.6f), "Cellar_Shelf");
            Thing(19.6f, -4.3f, 180f, k => CellarShelf(k, 1), new Vector3(2.4f, 1.9f, 0.6f), "Cellar_Shelf");
            Thing(16.2f, -2.6f, 30f, GasSign, new Vector3(0.6f, 1.6f, 0.3f));

            void Bulb(float x, float z, Color tint, float power, float range)
            {
                Vector3 p = RungCamLayout.Under(x, z, 2.5f);
                PropKit k = K(p);
                k.Cyl(_dark, p + Vector3.up * 0.1f, p + Vector3.up * 0.4f, 0.02f, -1f, 6);
                k.Cyl(_teal, p + Vector3.down * 0.06f, p + Vector3.up * 0.14f, 0.36f, 0.1f, 18, 0.01f);
                k.Ball(_bulb, p + Vector3.down * 0.08f, new Vector3(0.2f, 0.17f, 0.2f), 10);
                PointLight("Cellar_Lamp", p + Vector3.down * 0.25f, tint, power * 1.3f, range + 2f);
            }
            Bulb(-17.6f, 0.4f, Palette.LanternAmber, 11f, 12f);
            Bulb(-14.6f, 4.6f, Palette.PropAwningWarm, 13f, 11f);
            Bulb(-8f, 4.4f, Palette.LanternAmber, 9f, 12f);
            Bulb(0f, -3.8f, Palette.LanternAmber, 9f, 12f);
            Bulb(20.5f, 3.6f, Palette.HeroCream, 11f, 13f);
            PointLight("Gas_Glow", RungCamLayout.Under(9.6f, 0f, 1.5f), Palette.ExtractGreen, 7f, 8f);
            Rect bad = RungCamLayout.CellarGas;
            Particles("Gas", RungCamLayout.Under(bad.center.x, bad.center.y, 0.3f), new Vector3(bad.width - 0.8f, bad.height - 0.8f, 0.1f), 11f, 4.5f, 0.16f, new Vector2(1.6f, 3f), Fade(Palette.ExtractGreen, 0.11f), 1.5f, 0.35f);
            Particles("GasJet", RungCamLayout.Under(11.4f, 1.6f, 0.7f), new Vector3(0.2f, 0.2f, 0.1f), 9f, 1.8f, 0.9f, new Vector2(0.4f, 0.9f), Fade(Palette.ExtractGreen, 0.2f), 2.4f, 0.3f);
        }
    }
}
#endif
