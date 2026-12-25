using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;

namespace Scrappaw.UI
{
    /// <summary>The paper that the cat is reading. It covers only the left part of the view: the raid goes on.</summary>
    public partial class ScrappawHUD
    {
        private static readonly Color PaperColor = Color.Lerp(Palette.HeroCream, Palette.HouseOchre, 0.28f), PaperEdge = Color.Lerp(Palette.HouseOchre, Palette.WallTrim, 0.4f);

        private static void DrawNote()
        {
            LoreNote note = LoreNote.Reading;
            if (note == null) return;
            LoreText t = note.Text;
            const float w = 372f, pad = 24f;
            float body = Ui.TextHeight(t.body, w - pad * 2f, 15f), h = body + 128f;
            var r = new Rect(28f, Mathf.Max(138f, Ui.H * 0.5f - h * 0.5f), w, h);
            Ui.Fill(new Rect(r.x + 5f, r.y + 7f, w, h), Ui.Fade(Palette.UiInk, 0.5f), 6f);
            Ui.Fill(r, PaperColor, 5f);
            Ui.Border(r, PaperEdge, 1.5f, 5f);
            Ui.Border(Ui.Inset(r, 7f), Ui.Fade(PaperEdge, 0.4f), 1f, 3f);
            Ui.Text(new Rect(r.x + pad, r.y + 16f, w - pad * 2f, 26f), t.title, 18f, Palette.EnemyRusher, UiFont.Title);
            Ui.Fill(new Rect(r.x + pad, r.y + 47f, w - pad * 2f, 1.5f), Ui.Fade(PaperEdge, 0.8f));
            Ui.Text(new Rect(r.x + pad, r.y + 58f, w - pad * 2f, body + 6f), t.body, 15f, Palette.UiInk, UiFont.Text, TextAnchor.UpperLeft, true);
            Ui.Text(new Rect(r.x + pad, r.yMax - 50f, w - pad * 2f, 22f), t.signed, 14f, Palette.WallTrim, UiFont.Bold, TextAnchor.MiddleRight);
        }
    }
}
