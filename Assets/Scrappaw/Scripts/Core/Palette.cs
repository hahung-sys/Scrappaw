using UnityEngine;

namespace Scrappaw.Core
{
    /// <summary>
    /// Single source of truth for SCRAPPAW's Toy-like PBR Dusk Market palette.
    /// Every material, light tint, particle, and UI color reads from here.
    /// </summary>
    public static class Palette
    {
        // Environment
        public static readonly Color FloorAsphalt   = Hex("#4E4A45");
        public static readonly Color FloorTile      = Hex("#7C6F61");
        public static readonly Color FloorBunker    = Hex("#5B5854");
        public static readonly Color WallCream      = Hex("#D9C7AA");
        public static readonly Color WallBrick      = Hex("#B26E52");
        public static readonly Color WallTrim       = Hex("#5A4C3E");
        public static readonly Color RoofCorrugated = Hex("#5D6D7E");
        public static readonly Color FogDusk        = Hex("#3B3F4A");

        // Props
        public static readonly Color PropCrateWood  = Hex("#9A6B40");
        public static readonly Color PropMetalDark  = Hex("#3F4752");
        public static readonly Color PropContainer  = Hex("#4C6B6E");
        public static readonly Color PropContainer2 = Hex("#8C5145");
        public static readonly Color PropAwningWarm = Hex("#C96F4A");
        public static readonly Color PropAwningSage = Hex("#5E7B5A");
        public static readonly Color PropGasRed     = Hex("#D64541");

        // Characters
        public static readonly Color HeroGinger     = Hex("#E08E45");
        public static readonly Color HeroCream      = Hex("#F7EDE2");
        public static readonly Color GearOlive      = Hex("#556648");
        public static readonly Color GearSlate      = Hex("#3B4450");
        public static readonly Color ManholeVoid    = Hex("#060709");
        public static readonly Color TurtleShell    = Hex("#4C6E52");
        public static readonly Color TurtleMetal    = Hex("#7E8C99");

        // Enemies
        public static readonly Color EnemyTabby     = Hex("#8C7B6B");
        public static readonly Color EnemyRusher    = Hex("#B54B4B");
        public static readonly Color EnemyGuard     = Hex("#4A6482");
        public static readonly Color BossBlack      = Hex("#2C2E36");
        public static readonly Color BossGold       = Hex("#E6B422");

        // Lighting & Accents
        public static readonly Color SunWarm        = Hex("#FFE4BC");
        public static readonly Color AmbientSky     = Hex("#6D84A3");
        public static readonly Color AmbientMid     = Hex("#8A7D70");
        public static readonly Color AmbientGround  = Hex("#3E332B");
        public static readonly Color ShadowSlate    = Hex("#303846");
        public static readonly Color LanternAmber   = Hex("#F5B041");
        public static readonly Color FlashlightWarm = Hex("#FFF3D1");

        // Bunker interior
        public static readonly Color BulbWarm       = Hex("#FFD2A0");
        public static readonly Color BulbWork       = Hex("#FFEAD0");
        public static readonly Color ShaftDaylight  = Hex("#9CC4F0");
        public static readonly Color BunkerFill     = Hex("#B4BCCB");
        public static readonly Color BunkerAmbientSky    = Hex("#74747A");
        public static readonly Color BunkerAmbientMid    = Hex("#73675C");
        public static readonly Color BunkerAmbientGround = Hex("#40372F");
        public static readonly Color EarthDark      = Hex("#0D0B0A");
        public static readonly Color TileAged       = Hex("#B9CFC6");
        public static readonly Color SteelNeutral   = Hex("#A3A4A3");
        public static readonly Color LinenBlue      = Hex("#4E6E96");
        public static readonly Color NpcWolfGray    = Hex("#6C7684");
        public static readonly Color NpcButter      = Hex("#EBCB7A");

        // Streets at dusk after the rain
        public static readonly Color DuskSun        = Hex("#FFD3A6");
        public static readonly Color DuskSky        = Hex("#8296CC");
        public static readonly Color DuskHorizon    = Hex("#8B86A2");
        public static readonly Color DuskGround     = Hex("#57555F");
        public static readonly Color DuskFog        = Hex("#544F62");
        public static readonly Color DuskZenith     = Hex("#3C4A74");
        public static readonly Color DuskGlow       = Hex("#F0A070");

        // The same streets late at night, and in a shower
        public static readonly Color MoonLight      = Hex("#B4C2EA");
        public static readonly Color NightSky       = Hex("#525C82");
        public static readonly Color NightHorizon   = Hex("#494A62");
        public static readonly Color NightGround    = Hex("#312F38");
        public static readonly Color NightFog       = Hex("#1F2338");
        public static readonly Color RainLight      = Hex("#D6D3DC");
        public static readonly Color RainSky        = Hex("#A3A6B8");
        public static readonly Color RainHorizon    = Hex("#9C97A6");
        public static readonly Color RainGround     = Hex("#625E66");
        public static readonly Color RainFog        = Hex("#77758A");
        public static readonly Color RainDrop       = Hex("#D5DEEE");

        // Street facades
        public static readonly Color HouseOchre     = Hex("#D6BC8A");
        public static readonly Color HouseMint      = Hex("#9DBBA6");
        public static readonly Color HouseRose      = Hex("#C09A8C");
        public static readonly Color HouseSea       = Hex("#6F93A6");

        // Gameplay Signifiers
        public static readonly Color ExtractGreen   = Hex("#2ECC71");
        public static readonly Color DangerCoral    = Hex("#E74C3C");
        public static readonly Color ArmorBlue      = Hex("#4DA3FF");
        public static readonly Color CatnipPurple   = Hex("#B97CFF");
        public static readonly Color SmokeGray      = Hex("#B8BEC7");

        // Item Rarity
        public static readonly Color RarityCommon   = Hex("#C5C8CE");
        public static readonly Color RarityUncommon = Hex("#58C97E");
        public static readonly Color RarityRare     = Hex("#4DA3FF");
        public static readonly Color RarityEpic     = Hex("#B97CFF");
        public static readonly Color RarityLegend   = Hex("#F5B041");

        // UI Surfaces: warm plum charcoal with stitched amber trim
        public static readonly Color UiPanelDark    = new Color(0.125f, 0.110f, 0.145f, 0.95f);
        public static readonly Color UiPanelCard    = new Color(0.180f, 0.160f, 0.200f, 0.96f);
        public static readonly Color UiSlot         = Hex("#3D3745");
        public static readonly Color UiSlotEmpty    = new Color(0.10f, 0.09f, 0.12f, 0.70f);
        public static readonly Color UiLine         = Hex("#5E5265");
        public static readonly Color UiInk          = Hex("#17131A");
        public static readonly Color UiTextLight    = Hex("#F7F0E4");
        public static readonly Color UiTextMuted    = Hex("#B9B0BE");
        public static readonly Color UiAccent       = Hex("#F5B041");
        public static readonly Color UiPrimary      = Hex("#D9743F");
        public static readonly Color UiGood         = Hex("#5FD68B");
        public static readonly Color UiBad          = Hex("#FF7A66");

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
                return c;
            return Color.magenta;
        }

        public static Material MakeToyMaterial(Color color, float smoothness = 0.28f, float metallic = 0.05f, Color? emission = null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            Material mat = new Material(shader);
            mat.color = color;
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", emission.Value);
            }
            return mat;
        }
    }
}
