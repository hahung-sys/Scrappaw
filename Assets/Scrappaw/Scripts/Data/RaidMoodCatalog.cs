using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.Data
{
    /// <summary>When and in what weather the player goes up. Saved as a number: only add at the end.</summary>
    public enum RaidMood { Dusk, Night, Rain, Storm }

    /// <summary>Light of the streets in a mood that differs from the scene as it was built.</summary>
    public class MoodLight
    {
        public Color sun, sky, equator, ground, fog;
        public float sunIntensity, fogStart, fogEnd;
        public float shadow;          // how dark shadows are
        public float lamps = 1f;      // street lamps, times their own brightness
        public float torch = 1f;      // the same for the torch in the player's hand
        public float bloom, saturation, contrast;
        public Color skyLow, skyHigh, skyCloud; // mirrored in puddles, glass and paint
        public float skyGlow;         // moon or sun behind the clouds
    }

    public class RaidMoodDef
    {
        public RaidMood id;
        public string name, picture, gain, cost;
        public MoodLight light;       // null: exactly as built
        public bool rain;
        public bool storm;            // and wind and lightning on top of it

        // How far enemies that have not noticed the player yet can see, with the torch off and on
        public float sightDark = 1f, sightTorch = NormalTorch;
        public float softNoise = 1f;  // radius of steps, prying crates and doors
        public float enemySound = 1f; // how far off enemies are heard
        public float secondRoll;      // chance per item in a crate to roll twice and keep the rarer one

        public const float NormalTorch = 1.15f;
    }

    /// <summary>The ways to go up. Dusk is the plain game; the others each give something and take something.</summary>
    public static class RaidMoodCatalog
    {
        public static readonly RaidMoodDef[] All =
        {
            new RaidMoodDef
            {
                id = RaidMood.Dusk, name = "Chiều Tạnh Mưa", picture = "dusk",
                gain = "Còn nắng chiều, dễ quan sát.",
                cost = "Không có lợi thế riêng."
            },
            new RaidMoodDef
            {
                id = RaidMood.Night, name = "Đêm Khuya", picture = "night",
                gain = "Tắt đèn pin [L] thì địch khó thấy bạn. Hòm dễ có đồ hiếm hơn.",
                cost = "Bật đèn pin thì lộ từ xa hơn. Xa đèn đường khó thấy địch.",
                sightDark = 0.75f, sightTorch = 1.25f, secondRoll = 0.2f,
                light = new MoodLight
                {
                    sun = Palette.MoonLight, sunIntensity = 0.75f, shadow = 0.8f,
                    sky = Palette.NightSky, equator = Palette.NightHorizon, ground = Palette.NightGround,
                    fog = Palette.NightFog, fogStart = 34f, fogEnd = 120f,
                    lamps = 2.4f, torch = 3f, bloom = 0.5f, saturation = 6f, contrast = 6f,
                    skyLow = Palette.NightHorizon, skyHigh = Palette.NightFog, skyCloud = Palette.NightSky, skyGlow = 1.1f
                }
            },
            new RaidMoodDef
            {
                id = RaidMood.Rain, name = "Mưa Rào", picture = "rain", rain = true,
                gain = "Mưa che bớt tiếng bước chân, cạy hòm và cạy cửa.",
                cost = "Khó nghe tiếng địch hơn. Nhìn ra xa bị mờ.",
                softNoise = 0.75f, enemySound = 0.75f,
                light = new MoodLight
                {
                    sun = Palette.RainLight, sunIntensity = 1.05f, shadow = 0.45f,
                    sky = Palette.RainSky, equator = Palette.RainHorizon, ground = Palette.RainGround,
                    fog = Palette.RainFog, fogStart = 20f, fogEnd = 70f,
                    lamps = 1.4f, torch = 1.3f, bloom = 0.4f, saturation = 0f, contrast = 4f,
                    skyLow = Palette.RainHorizon, skyHigh = Palette.RainFog, skyCloud = Palette.RainSky, skyGlow = 0f
                }
            },
            new RaidMoodDef
            {
                id = RaidMood.Storm, name = "Bão Rừng", picture = "storm", rain = true, storm = true,
                gain = "Gió mưa át gần hết tiếng động. Địch chỉ thấy bạn khi rất gần.",
                cost = "Bạn cũng nhìn rất gần, khó nghe địch. Sét lóe thì ai cũng thấy rõ.",
                sightDark = 0.62f, sightTorch = 0.95f, softNoise = 0.6f, enemySound = 0.6f, secondRoll = 0.1f,
                light = new MoodLight
                {
                    sun = Color.Lerp(Palette.RainLight, Palette.MoonLight, 0.45f), sunIntensity = 0.95f, shadow = 0.35f,
                    sky = Color.Lerp(Palette.RainSky, Palette.NightSky, 0.45f), equator = Color.Lerp(Palette.RainHorizon, Palette.NightHorizon, 0.45f), ground = Color.Lerp(Palette.RainGround, Palette.NightGround, 0.45f),
                    fog = Color.Lerp(Palette.RainFog, Palette.NightFog, 0.4f), fogStart = 15f, fogEnd = 44f,
                    lamps = 2f, torch = 2f, bloom = 0.45f, saturation = -4f, contrast = 6f,
                    skyLow = Palette.RainHorizon, skyHigh = Palette.NightFog, skyCloud = Palette.RainSky, skyGlow = 0f
                }
            }
        };

        public static RaidMoodDef Get(RaidMood id) => All[(int)id];
    }
}
