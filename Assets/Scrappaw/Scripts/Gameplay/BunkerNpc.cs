using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Gameplay
{
    public enum BunkerRole { EngineerTi, GunsmithSoi, ArmorerMit, CookBo, TrainerTa, SleepingKeeper }

    /// <summary>
    /// One of the cats living in the bunker: builds its body and outfit, plays its work loop,
    /// and looks up (with a small wave) when the player comes close.
    /// </summary>
    public class BunkerNpc : MonoBehaviour
    {
        public BunkerRole role;
        [Tooltip("Optional: sparks for the engineer.")]
        public ParticleSystem workParticles;
        [Tooltip("Optional: light that flashes with the sparks.")]
        public Light workLight;

        private const float NoticeRange = 4.2f;
        private const float WaveSeconds = 1.5f;

        private Transform _root, _head, _armL, _armR, _heldBoth;
        private float _seed, _headYaw, _headPitch, _attention, _wave, _flash;
        private bool _playerNear;
        private int _lastStrike = -1;

        private void Start()
        {
            _seed = (int)role * 1.7f;
            if (role == BunkerRole.SleepingKeeper) BuildSleeper();
            else BuildWorker();
        }

        private void Update()
        {
            if (_root == null) return;
            float t = Time.time + _seed;
            if (role == BunkerRole.SleepingKeeper)
            {
                float breath = Mathf.Sin(t * 1.5f);
                _root.localScale = new Vector3(1f + breath * 0.015f, 1f + breath * 0.045f, 1f + breath * 0.015f);
                return;
            }

            LookAround(t);
            Work(t, 1f - _attention);

            _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 7f);
            if (workLight != null) workLight.intensity = _flash * 9f;
        }

        private void LookAround(float t)
        {
            var p = PlayerController.Instance;
            float yaw = Mathf.Sin(t * 0.45f) * 16f, pitch = 10f; // eyes on the work by default
            bool near = false;
            if (p != null)
            {
                Vector3 to = p.transform.position - transform.position;
                to.y = 0f;
                near = to.magnitude < NoticeRange;
                if (near)
                {
                    yaw = Mathf.Clamp(Vector3.SignedAngle(transform.forward, to, Vector3.up), -75f, 75f);
                    pitch = 0f;
                }
            }
            if (near && !_playerNear) _wave = WaveSeconds;
            _playerNear = near;
            _wave = Mathf.Max(0f, _wave - Time.deltaTime);
            // Work stops for the greeting only, then goes on under the player's eyes
            _attention = Mathf.MoveTowards(_attention, _wave > 0f ? 1f : 0f, Time.deltaTime * 4f);
            _headYaw = Mathf.Lerp(_headYaw, yaw, 6f * Time.deltaTime);
            _headPitch = Mathf.Lerp(_headPitch, pitch, 6f * Time.deltaTime);
            _head.localRotation = Quaternion.Euler(4f + _headPitch, _headYaw, 0f);
        }

        /// <param name="busy">1 = working, 0 = greeting the player.</param>
        private void Work(float t, float busy)
        {
            Quaternion left = Quaternion.Euler(-35f, 0f, 0f), right = Quaternion.Euler(-60f, 0f, 0f);
            switch (role)
            {
                case BunkerRole.EngineerTi:
                {
                    // Four hammer blows, then a short look at the result
                    const float blow = 0.62f, cycle = blow * 7f;
                    float c = t % cycle;
                    int strike = Mathf.FloorToInt(c / blow);
                    float k = c / blow - strike;
                    float lift = strike < 4 ? (k < 0.7f ? Mathf.SmoothStep(0f, 1f, k / 0.7f) : 1f - (k - 0.7f) / 0.3f) : 0.25f;
                    right = Quaternion.Euler(-48f - 85f * lift, -12f, 0f);
                    left = Quaternion.Euler(-62f, 20f, 0f);
                    if (strike < 4 && k > 0.94f && strike != _lastStrike && busy > 0.9f)
                    {
                        _lastStrike = strike;
                        _flash = 1f;
                        if (workParticles != null) workParticles.Emit(9);
                        PlayNearby("clang", 0.13f);
                    }
                    if (strike >= 4) _lastStrike = -1;
                    break;
                }
                case BunkerRole.GunsmithSoi: // wipes down a rifle
                    right = Quaternion.Euler(-66f, Mathf.Sin(t * 3.4f) * 24f - 12f, 0f);
                    left = Quaternion.Euler(-62f, 24f, 0f);
                    break;
                case BunkerRole.ArmorerMit: // ticks off a checklist
                    left = Quaternion.Euler(-78f, 26f, 0f);
                    right = Quaternion.Euler(-80f + Mathf.Sin(t * 9f) * 3f * Mathf.Clamp01(Mathf.Sin(t * 0.8f) * 3f), -34f, 0f);
                    break;
                case BunkerRole.CookBo: // stirs the pot
                    right = Quaternion.Euler(-74f + Mathf.Sin(t * 2.6f) * 7f, Mathf.Cos(t * 2.6f) * 13f - 6f, 0f);
                    left = Quaternion.Euler(-30f + Mathf.Sin(t * 1.1f) * 5f, 8f, 0f);
                    break;
                case BunkerRole.TrainerTa: // overhead press
                {
                    float press = Mathf.SmoothStep(0f, 1f, Mathf.Sin(t * 1.9f) * 0.5f + 0.5f);
                    left = right = Quaternion.Euler(Mathf.Lerp(-85f, -168f, press), 0f, 0f);
                    _heldBoth.localPosition = new Vector3(0f, Mathf.Lerp(0.20f, 0.74f, press), Mathf.Lerp(0.56f, 0.14f, press));
                    busy = 1f; // never let go of the bar
                    break;
                }
            }
            Quaternion greet = Quaternion.Euler(-165f, 0f, 14f + Mathf.Sin(Time.time * 11f) * 20f);
            _armL.localRotation = Quaternion.Slerp(greet, left, busy);
            _armR.localRotation = right;
        }

        private void PlayNearby(string clip, float volume)
        {
            var p = PlayerController.Instance;
            var gm = GameManager.Instance;
            if (p == null || gm == null || !gm.InBunker) return;
            float near = Mathf.Clamp01(1.1f - Vector3.Distance(p.transform.position, transform.position) / 14f);
            if (near > 0f) AudioSynth.Play(clip, volume * near, 0.12f);
        }

        // ---------------------------------------------------------------- bodies and outfits

        private void BuildWorker()
        {
            Color fur, belly, vest;
            switch (role)
            {
                case BunkerRole.EngineerTi:  fur = Palette.HeroGinger; belly = Palette.HeroCream;  vest = Palette.WallTrim; break;
                case BunkerRole.GunsmithSoi: fur = Palette.NpcWolfGray; belly = Palette.SmokeGray; vest = Palette.GearSlate; break;
                case BunkerRole.ArmorerMit:  fur = Palette.HeroCream;  belly = Palette.WallCream;  vest = Palette.GearOlive; break;
                case BunkerRole.CookBo:      fur = Palette.NpcButter;  belly = Palette.HeroCream;  vest = Palette.HeroCream; break;
                default:                     fur = Palette.EnemyTabby; belly = Palette.WallCream;  vest = Palette.PropGasRed; break;
            }
            CatRigRefs rig = CatModelBuilder.BuildCat(transform, fur, belly, vest, 1f, withHelmet: false);
            Destroy(rig.gunVisual);
            Destroy(rig.meleeVisual);
            _root = rig.bodyRoot;
            _head = rig.head;

            Material furMat = Palette.MakeToyMaterial(fur, 0.26f, 0.02f);
            Material pawMat = Palette.MakeToyMaterial(belly, 0.25f, 0.02f);
            _armL = MakeArm("ArmL", -0.42f, furMat, pawMat);
            _armR = MakeArm("ArmR", 0.42f, furMat, pawMat);

            switch (role)
            {
                case BunkerRole.EngineerTi:  DressEngineer(); break;
                case BunkerRole.GunsmithSoi: DressGunsmith(); break;
                case BunkerRole.ArmorerMit:  DressArmorer(); break;
                case BunkerRole.CookBo:      DressCook(); break;
                case BunkerRole.TrainerTa:   DressTrainer(); break;
            }
        }

        private Transform MakeArm(string name, float x, Material fur, Material paw)
        {
            var arm = new GameObject(name).transform;
            arm.SetParent(_root, false);
            arm.localPosition = new Vector3(x, 0.20f, 0.06f);
            Part(PrimitiveType.Capsule, "Sleeve", arm, fur, new Vector3(0f, -0.20f, 0f), new Vector3(0.19f, 0.24f, 0.19f));
            Part(PrimitiveType.Sphere, "Paw", arm, paw, new Vector3(0f, -0.42f, 0f), Vector3.one * 0.22f);
            return arm;
        }

        private void DressEngineer()
        {
            Material leather = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.35f, 0f);
            Material steel = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.55f, 0.35f);
            Material glass = Palette.MakeToyMaterial(Palette.ArmorBlue, 0.85f, 0f, Palette.ArmorBlue * 0.35f);
            Part(PrimitiveType.Cube, "Apron", _root, leather, new Vector3(0f, -0.10f, 0.37f), new Vector3(0.50f, 0.62f, 0.06f));
            Part(PrimitiveType.Cylinder, "GoggleStrap", _head, leather, new Vector3(0f, 0.27f, 0f), new Vector3(0.98f, 0.05f, 1.0f));
            Part(PrimitiveType.Sphere, "GoggleL", _head, glass, new Vector3(-0.17f, 0.30f, 0.42f), new Vector3(0.27f, 0.25f, 0.18f));
            Part(PrimitiveType.Sphere, "GoggleR", _head, glass, new Vector3(0.17f, 0.30f, 0.42f), new Vector3(0.27f, 0.25f, 0.18f));
            Part(PrimitiveType.Cylinder, "HammerHandle", _armR, leather, new Vector3(0f, -0.44f, 0.20f), new Vector3(0.06f, 0.24f, 0.06f), new Vector3(90f, 0f, 0f));
            Part(PrimitiveType.Cube, "HammerHead", _armR, steel, new Vector3(0f, -0.48f, 0.44f), new Vector3(0.13f, 0.30f, 0.13f));
        }

        private void DressGunsmith()
        {
            Material red = Palette.MakeToyMaterial(Palette.DangerCoral, 0.2f, 0f);
            Material dark = Palette.MakeToyMaterial(Palette.BossBlack, 0.3f, 0f);
            Part(PrimitiveType.Cylinder, "Bandana", _head, red, new Vector3(0f, 0.26f, 0f), new Vector3(0.99f, 0.09f, 1.01f));
            Part(PrimitiveType.Cube, "BandanaKnot", _head, red, new Vector3(0.08f, 0.18f, -0.56f), new Vector3(0.12f, 0.30f, 0.06f), new Vector3(-18f, 0f, 16f));
            Part(PrimitiveType.Cube, "EyePatch", _head, dark, new Vector3(0.20f, 0.09f, 0.47f), new Vector3(0.21f, 0.19f, 0.07f));
            Part(PrimitiveType.Cube, "Cloth", _armR, Palette.MakeToyMaterial(Palette.WallCream, 0.1f, 0f), new Vector3(0f, -0.52f, 0.02f), new Vector3(0.26f, 0.06f, 0.24f));
        }

        private void DressArmorer()
        {
            Material olive = Palette.MakeToyMaterial(Palette.GearOlive, 0.25f, 0f);
            Material board = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.25f, 0f);
            Material paper = Palette.MakeToyMaterial(Palette.HeroCream, 0.1f, 0f);
            Part(PrimitiveType.Sphere, "Cap", _head, olive, new Vector3(0f, 0.30f, -0.04f), new Vector3(1.0f, 0.52f, 0.98f));
            Part(PrimitiveType.Cube, "CapPeak", _head, olive, new Vector3(0f, 0.27f, 0.52f), new Vector3(0.62f, 0.06f, 0.34f), new Vector3(10f, 0f, 0f));
            Part(PrimitiveType.Cube, "PouchL", _root, olive, new Vector3(-0.20f, -0.04f, 0.40f), new Vector3(0.22f, 0.22f, 0.12f));
            Part(PrimitiveType.Cube, "PouchR", _root, olive, new Vector3(0.20f, -0.04f, 0.40f), new Vector3(0.22f, 0.22f, 0.12f));
            Part(PrimitiveType.Cube, "Clipboard", _armL, board, new Vector3(0.10f, -0.52f, 0.10f), new Vector3(0.36f, 0.46f, 0.035f), new Vector3(60f, 0f, 0f));
            Part(PrimitiveType.Cube, "Sheet", _armL, paper, new Vector3(0.10f, -0.50f, 0.13f), new Vector3(0.30f, 0.38f, 0.03f), new Vector3(60f, 0f, 0f));
            Part(PrimitiveType.Cylinder, "Pencil", _armR, Palette.MakeToyMaterial(Palette.LanternAmber, 0.3f, 0f), new Vector3(0f, -0.54f, 0.04f), new Vector3(0.04f, 0.13f, 0.04f), new Vector3(30f, 0f, 0f));
        }

        private void DressCook()
        {
            Material white = Palette.MakeToyMaterial(Palette.HeroCream, 0.15f, 0f);
            Material wood = Palette.MakeToyMaterial(Palette.PropCrateWood, 0.25f, 0f);
            Part(PrimitiveType.Cylinder, "HatBand", _head, white, new Vector3(0f, 0.48f, 0f), new Vector3(0.62f, 0.15f, 0.62f));
            Part(PrimitiveType.Sphere, "HatTop", _head, white, new Vector3(0f, 0.78f, 0f), new Vector3(0.92f, 0.52f, 0.92f));
            Part(PrimitiveType.Sphere, "Scarf", _root, Palette.MakeToyMaterial(Palette.PropAwningSage, 0.2f, 0f), new Vector3(0f, 0.27f, 0.06f), new Vector3(0.66f, 0.18f, 0.62f));
            Part(PrimitiveType.Cube, "Apron", _root, white, new Vector3(0f, -0.10f, 0.37f), new Vector3(0.52f, 0.62f, 0.05f));
            Part(PrimitiveType.Cylinder, "Ladle", _armR, wood, new Vector3(0f, -0.60f, -0.14f), new Vector3(0.05f, 0.34f, 0.05f), new Vector3(50f, 0f, 0f));
        }

        private void DressTrainer()
        {
            Material red = Palette.MakeToyMaterial(Palette.DangerCoral, 0.2f, 0f);
            Material steel = Palette.MakeToyMaterial(Palette.TurtleMetal, 0.6f, 0.35f);
            Material rubber = Palette.MakeToyMaterial(Palette.BossBlack, 0.25f, 0f);
            Part(PrimitiveType.Cylinder, "Headband", _head, red, new Vector3(0f, 0.24f, 0f), new Vector3(1.0f, 0.06f, 1.02f));
            for (int s = -1; s <= 1; s += 2) // big shoulders
                Part(PrimitiveType.Sphere, "Shoulder", _root, Palette.MakeToyMaterial(Palette.EnemyTabby, 0.26f, 0.02f), new Vector3(s * 0.40f, 0.20f, 0.04f), Vector3.one * 0.34f);

            Part(PrimitiveType.Cube, "ShirtNumber", _root, Palette.MakeToyMaterial(Palette.HeroCream, 0.15f, 0f), new Vector3(0f, 0.0f, 0.37f), new Vector3(0.30f, 0.26f, 0.05f));
            _heldBoth = new GameObject("Barbell").transform;
            _heldBoth.SetParent(_root, false);
            Part(PrimitiveType.Cylinder, "Bar", _heldBoth, steel, Vector3.zero, new Vector3(0.06f, 1.05f, 0.06f), new Vector3(0f, 0f, 90f));
            for (int s = -1; s <= 1; s += 2)
            {
                Part(PrimitiveType.Cylinder, "PlateBig", _heldBoth, rubber, new Vector3(s * 0.80f, 0f, 0f), new Vector3(0.62f, 0.06f, 0.62f), new Vector3(0f, 0f, 90f));
                Part(PrimitiveType.Cylinder, "PlateSmall", _heldBoth, red, new Vector3(s * 0.92f, 0f, 0f), new Vector3(0.44f, 0.05f, 0.44f), new Vector3(0f, 0f, 90f));
            }
        }

        private void BuildSleeper()
        {
            _root = new GameObject("CatVisual").transform;
            _root.SetParent(transform, false);
            Material fur = Palette.MakeToyMaterial(Palette.HeroCream, 0.2f, 0f);
            Material patch = Palette.MakeToyMaterial(Palette.HeroGinger, 0.2f, 0f);
            Material dark = Palette.MakeToyMaterial(Palette.ShadowSlate, 0.3f, 0f);
            Part(PrimitiveType.Sphere, "Body", _root, fur, new Vector3(0f, 0.26f, 0f), new Vector3(0.98f, 0.56f, 0.80f));
            Part(PrimitiveType.Sphere, "Patch", _root, patch, new Vector3(-0.16f, 0.36f, 0.05f), new Vector3(0.52f, 0.40f, 0.56f));
            Transform head = Part(PrimitiveType.Sphere, "Head", _root, fur, new Vector3(0.36f, 0.24f, -0.26f), new Vector3(0.52f, 0.44f, 0.48f), new Vector3(0f, 150f, 8f));
            _head = head;
            for (int s = -1; s <= 1; s += 2)
            {
                Part(PrimitiveType.Cube, "Ear", head, patch, new Vector3(s * 0.28f, 0.44f, 0f), new Vector3(0.26f, 0.38f, 0.14f), new Vector3(0f, 0f, s * -16f));
                Part(PrimitiveType.Cube, "ClosedEye", head, dark, new Vector3(s * 0.20f, 0.06f, 0.46f), new Vector3(0.17f, 0.04f, 0.05f), new Vector3(0f, s * 20f, s * 10f));
            }
            Part(PrimitiveType.Cube, "Nose", head, dark, new Vector3(0f, -0.06f, 0.50f), new Vector3(0.09f, 0.07f, 0.06f));
            for (int i = 0; i < 5; i++) // tail curled around the front
            {
                float a = (200f + i * 24f) * Mathf.Deg2Rad;
                Part(PrimitiveType.Sphere, "Tail", _root, i > 2 ? patch : fur, new Vector3(Mathf.Cos(a) * 0.52f, 0.11f, Mathf.Sin(a) * 0.46f), Vector3.one * (0.22f - i * 0.012f));
            }
        }

        private static Transform Part(PrimitiveType type, string name, Transform parent, Material mat, Vector3 pos, Vector3 scale, Vector3 euler = default)
            => CatModelBuilder.MakePart(type, name, parent, mat, pos, scale, Quaternion.Euler(euler)).transform;
    }
}
