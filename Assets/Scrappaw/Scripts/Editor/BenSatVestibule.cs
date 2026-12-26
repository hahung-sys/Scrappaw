#if UNITY_EDITOR
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Gameplay;
using static Scrappaw.Editor.PropLibrary;
using static Scrappaw.Editor.DistrictBuilder;

namespace Scrappaw.Editor
{
    // The vestibule of K-09 under the black market. It stands beside the map, see CellarDef. Here: whatever has a script.
    // Its looks: BenSatVestibuleRooms (landing, watch room, hall) and BenSatVestibuleEnds (strong room above, broker, gas, store, drain).
    public static partial class BenSatBuilder
    {
        private static GameObject VestibuleThing(Transform root, string name, Vector3 at, float yaw = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            return go;
        }

        private static void MakeVestibule(Transform root)
        {
            Vector3 Under(Vector2 p, float above) => BenSatLayout.Under(p.x, p.y, above);

            // above: the strong room and the hatch in it
            LockedDoor door = ScrappawSetupEditor.MakeRoomDoor(root, "LockedDoor_Vestibule", BenSatLayout.At(BenSatLayout.ShaftDoor, BenSatLayout.Shaft.yMin + 0.25f, 0f), 0f);
            door.doorName = "Phòng Thép K-09";
            door.requiredKeyId = LockedDoor.Vestibule;
            door.room = BenSatLayout.ShaftFloor;
            door.allowAxeBreach = false;
            void Portal(string name, Vector3 at, bool down, string prompt)
            {
                GameObject go = VestibuleThing(root, name, at);
                var touch = go.AddComponent<SphereCollider>();
                touch.isTrigger = true;
                touch.radius = 1f;
                var portal = go.AddComponent<CellarPortal>();
                portal.down = down;
                portal.prompt = prompt;
            }
            Portal("Vestibule_Hatch", BenSatLayout.At(BenSatLayout.Hatch.x, BenSatLayout.Hatch.y - 0.6f, 0.3f), true, "[Giữ E] Mở nắp xuống Tiền Sảnh K-09");
            Portal("Vestibule_Ladder", Under(BenSatLayout.Ladder, 0.3f), false, "[Giữ E] Leo thang lên Chợ Ngầm");

            // the broker
            GameObject broker = VestibuleThing(root, "RaidMerchant", Under(BenSatLayout.Broker, 0f), 180f);
            var body = broker.AddComponent<CapsuleCollider>();
            body.height = 1.7f;
            body.radius = 0.45f;
            body.center = new Vector3(0f, 0.85f, 0f);
            broker.AddComponent<RaidMerchant>().broker = true;

            // what watches and what chokes
            GameObject eye = VestibuleThing(root, "SecurityCamera", Under(BenSatLayout.WatchCamera, 2.5f), 180f);
            var glass = eye.AddComponent<SphereCollider>();
            glass.radius = 0.45f;
            var watch = eye.AddComponent<SecurityCamera>();
            watch.head = VestibuleThing(eye.transform, "Head", eye.transform.position, 180f).transform;
            watch.head.localPosition = Vector3.zero;
            watch.head.localRotation = Quaternion.identity;
            GameObject gas = VestibuleThing(root, "ToxicZone", Under(BenSatLayout.Gas.center, 0f));
            gas.AddComponent<ToxicZone>().size = BenSatLayout.Gas.size;

            // the way to the institute, shut
            GameObject great = VestibuleThing(root, "PressureDoor", Under(BenSatLayout.PressureDoor, 0f));
            var near = great.AddComponent<BoxCollider>();
            near.isTrigger = true;
            near.center = new Vector3(0f, 1.2f, -1f);
            near.size = new Vector3(4.6f, 2.4f, 2.4f);
            great.AddComponent<PressureDoor>();

            // goods
            void Box(string name, float x, float z, string pool, int count, Color color, bool weapon = false) => ScrappawSetupEditor.MakeStyledCrate(root, name, BenSatLayout.Under(x, z, 0f), pool, count, false, color, weapon);
            void Loose(string id, float x, float z, string pool, float chance) => ScrappawSetupEditor.MakeLoosePickup(root, BenSatLayout.Under(x, z, 0.2f), id, pool, chance);
            Box("Hòm Súng Phòng Camera", 0.4f, 5.6f, "weapon", 2, Palette.GearOlive, true);
            Box("Tủ Hồ Sơ Tiền Sảnh", 18.6f, 7.6f, "tech", 2, Palette.ArmorBlue);
            Box("Kho Mẫu K-09", 36.4f, 4.4f, "k09", 4, Palette.BossGold); // behind the gas
            Box("Tủ Thuốc K-09", 32.6f, 4.8f, "meds", 3, Palette.HeroCream);
            Loose("aa_battery", -12.6f, -6.4f, "tech", 0.8f);
            Loose("pcb", 3.6f, -6.6f, "tech", 0.8f);
            Loose("gunpowder", 18.4f, -6.6f, "weapon", 0.8f);
            Loose("medkit", 6.4f, -16.4f, "meds", 0.7f);
            Loose("ssd_drive", 36.8f, -3.6f, "tech", 0.8f);
            ScrappawSetupEditor.MakeExtract(root, VestibuleExit, "G5: Cống Tiền Sảnh K-09", Under(BenSatLayout.DrainExit, 0.05f), 8f, false, false, true);
            // pouches for the broker, hidden about the town
            foreach (var (x, z) in new[] { (-26.6f, -99.2f), (-116.2f, 28.7f), (84f, 88.6f) }) ScrappawSetupEditor.MakeLoosePickup(root, BenSatLayout.At(x, z, 0.2f), "coin_pouch", "general", 0.45f, 0f);
            new GameObject("CellarAmbience").AddComponent<ForestAmbience>().cellarOnly = true;
        }
        private const string VestibuleExit = "G5";
    }
}
#endif
