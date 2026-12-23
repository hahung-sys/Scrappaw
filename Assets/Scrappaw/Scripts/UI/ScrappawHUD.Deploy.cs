using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;

namespace Scrappaw.UI
{
    public partial class ScrappawHUD
    {
        private static Texture2D[] _moodPictures;

        /// <summary>Choice of dusk, night or rain before going up. A second row for the map fits above the cards.</summary>
        private static void DrawDeploy(GameManager gm)
        {
            if (_moodPictures == null || _moodPictures[0] == null)
                _moodPictures = System.Array.ConvertAll(RaidMoodCatalog.All, m => Resources.Load<Texture2D>("RaidMoods/" + m.picture));

            const float cardW = 316f, cardH = 312f, gap = 14f;
            float w = cardW * 3f + gap * 2f + 48f;
            var r = new Rect((Ui.W - w) * 0.5f, Ui.H * 0.5f - 230f, w, 460f);
            Ui.Panel(r, 16f);
            Ui.Glyph(new Rect(r.x + 24f, r.y + 17f, 28f, 28f), Glyph.Door, Palette.UiAccent);
            Ui.Text(new Rect(r.x + 62f, r.y + 14f, 300f, 34f), "XUẤT KÍCH", 24f, Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(r.xMax - 324f, r.y + 14f, 300f, 34f), "Khu 1  •  Hẻm Chợ Cũ", 14f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            Ui.Stitches(r.x + 24f, r.y + 58f, r.width - 48f, Ui.Fade(Palette.UiAccent, 0.6f));

            for (int i = 0; i < RaidMoodCatalog.All.Length; i++)
                MoodCard(new Rect(r.x + 24f + i * (cardW + gap), r.y + 72f, cardW, cardH), i, gm);

            float y = r.yMax - 62f;
            if (Ui.Button(new Rect(r.x + 24f, y, 150f, 46f), "Ở lại", Glyph.ArrowLeft, UiButton.Quiet, true, 14f)) gm.CloseDeploy();
            var go = new Rect(r.xMax - 24f - 300f, y, 300f, 46f);
            Ui.Keycap(new Rect(go.x - 38f, go.center.y - 13f, 26f, 26f), "E");
            if (Ui.Button(go, "XUẤT KÍCH", Glyph.Play, UiButton.Primary, true, 18f)) gm.Deploy();
        }

        private static void MoodCard(Rect r, int i, GameManager gm)
        {
            RaidMoodDef m = RaidMoodCatalog.All[i];
            bool on = gm.raidMood == m.id;
            Ui.Card(r, 11f);
            var pic = new Rect(r.x + 8f, r.y + 8f, r.width - 16f, 150f);
            Ui.Picture(pic, _moodPictures[i], 7f, on || Ui.Hover(r) ? 1f : 0.7f);
            Ui.Keycap(new Rect(pic.x + 8f, pic.y + 8f, 24f, 24f), (i + 1).ToString());
            Ui.Text(new Rect(r.x + 14f, pic.yMax + 6f, r.width - 28f, 30f), m.name, 19f, on ? Palette.UiAccent : Palette.UiTextLight, UiFont.Title);
            if (on) Ui.Glyph(new Rect(r.xMax - 36f, pic.yMax + 10f, 22f, 22f), Glyph.Check, Palette.UiAccent);
            MoodLine(new Rect(r.x + 14f, pic.yMax + 40f, r.width - 28f, 50f), Glyph.Plus, Palette.UiGood, m.gain);
            MoodLine(new Rect(r.x + 14f, pic.yMax + 94f, r.width - 28f, 50f), Glyph.Minus, Palette.UiBad, m.cost);
            Ui.Border(r, on ? Palette.UiAccent : Ui.Fade(Palette.UiLine, Ui.Hover(r) ? 1f : 0f), 2f, 11f);

            UiClick click = Ui.Click(r, m);
            if (click == UiClick.None) return;
            gm.raidMood = m.id;
            if (click == UiClick.Double) gm.Deploy();
        }

        private static void MoodLine(Rect r, Glyph glyph, Color c, string text)
        {
            Ui.Glyph(new Rect(r.x, r.y + 2f, 16f, 16f), glyph, c);
            Ui.Text(new Rect(r.x + 23f, r.y, r.width - 23f, r.height), text, 13f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
        }
    }
}
