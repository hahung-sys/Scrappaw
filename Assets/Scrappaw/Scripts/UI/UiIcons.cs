using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.UI
{
    /// <summary>
    /// Small 16x16 icons drawn from text bitmaps. The built-in UI font has no emoji, so characters such as
    /// a padlock show up as empty boxes: use these instead. '#' = main colour, 'o' = detail colour.
    /// </summary>
    public static class UiIcons
    {
        private static readonly Dictionary<string, Texture2D> Cache = new Dictionary<string, Texture2D>();

        public static Texture2D Lock => Get("lock", LockArt, Palette.HeroCream, Palette.ShadowSlate);
        public static Texture2D Unlock => Get("unlock", UnlockArt, Palette.SmokeGray * new Color(1f, 1f, 1f, 0.55f), Palette.ShadowSlate);
        public static Texture2D Turtle => Get("turtle", TurtleArt, Palette.RarityUncommon, Palette.TurtleShell);
        public static Texture2D Pot => Get("pot", PotArt, Palette.LanternAmber, Palette.HeroCream);
        public static Texture2D Wrench => Get("wrench", WrenchArt, Palette.SmokeGray, Palette.PropMetalDark);
        public static Texture2D Dumbbell => Get("dumbbell", DumbbellArt, Palette.ArmorBlue, Palette.HeroCream);

        private static Texture2D Get(string key, string[] art, Color main, Color detail)
        {
            if (Cache.TryGetValue(key, out Texture2D cached) && cached != null) return cached;

            int height = art.Length;
            int width = art[0].Length;
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "UiIcon_" + key,
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    char c = art[height - 1 - y][x]; // textures start at the bottom row
                    tex.SetPixel(x, y, c == '#' ? main : (c == 'o' ? detail : Color.clear));
                }
            tex.Apply();
            Cache[key] = tex;
            return tex;
        }

        private static readonly string[] LockArt =
        {
            "................",
            ".....######.....",
            "....########....",
            "...###....###...",
            "...##......##...",
            "...##......##...",
            "...##......##...",
            "..############..",
            "..############..",
            "..#####oo#####..",
            "..#####oo#####..",
            "..#####oo#####..",
            "..############..",
            "..############..",
            "..############..",
            "................",
        };

        private static readonly string[] UnlockArt =
        {
            ".........#####..",
            "........##...##.",
            "........##...##.",
            "........##...##.",
            "........##......",
            "........##......",
            ".###########....",
            ".#.........#....",
            ".#.........#....",
            ".#.........#....",
            ".#.........#....",
            ".#.........#....",
            ".#.........#....",
            ".###########....",
            "................",
            "................",
        };

        private static readonly string[] TurtleArt =
        {
            "................",
            "................",
            ".....oooooo.....",
            "...oooo##oooo...",
            "..ooo##oo##ooo..",
            "..oo#oooooo#oo..",
            ".ooo#oooooo#ooo.",
            ".oooo##oo##oooo.",
            ".oooooo##oooo###",
            "############.###",
            ".###########.###",
            "..############..",
            "..###....###....",
            "..###....###....",
            "................",
            "................",
        };

        private static readonly string[] PotArt =
        {
            "................",
            "....o...o...o...",
            "...o...o...o....",
            "....o...o...o...",
            "...o...o...o....",
            "................",
            ".##############.",
            "..############..",
            "################",
            "################",
            "..############..",
            "..############..",
            "..############..",
            "...##########...",
            "................",
            "................",
        };

        private static readonly string[] WrenchArt =
        {
            "................",
            "...........##...",
            "..........##....",
            ".........###...#",
            ".........###..##",
            ".........#######",
            "........#######.",
            ".......######...",
            "......####......",
            ".....####.......",
            "....####........",
            "...####.........",
            "..####..........",
            "..###...........",
            "................",
            "................",
        };

        private static readonly string[] DumbbellArt =
        {
            "................",
            "................",
            "................",
            "...##......##...",
            "...##......##...",
            ".####......####.",
            ".####......####.",
            ".####oooooo####.",
            ".####oooooo####.",
            ".####......####.",
            ".####......####.",
            "...##......##...",
            "...##......##...",
            "................",
            "................",
            "................",
        };
    }
}
