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

        // UI Surfaces
        public static readonly Color UiPanelDark    = new Color(0.11f, 0.12f, 0.15f, 0.90f);
        public static readonly Color UiPanelCard    = new Color(0.17f, 0.18f, 0.22f, 0.95f);
        public static readonly Color UiTextLight    = Hex("#F4EFE6");
        public static readonly Color UiTextMuted    = Hex("#AEB4C0");
        public static readonly Color UiAccent       = Hex("#F5B041");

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
