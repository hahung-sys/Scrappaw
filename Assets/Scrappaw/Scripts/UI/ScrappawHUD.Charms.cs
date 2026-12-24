using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>Charms: the altar's window, what is worn and owned in the bag, and taking them apart on Tí's workbench.</summary>
    public partial class ScrappawHUD
    {
        private bool _charmsShown;   // in the bag, in place of the stash
        private string _charmPicked;

        // ---------------------------------------------------------------- altar
        private static void DrawAltar(Rect body, InventorySystem inv)
        {
            var left = new Rect(body.x, body.y, 306f, body.height);
            var right = new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height);
            Ui.Card(left);
            Ui.Card(right);

            const string feather = CharmCatalog.FeatherId;
            float x = left.x + 12f, w = left.width - 24f;
            float y = SectionTitle(x, left.y + 9f, w, Glyph.Ghost, "Dâng Lông Vũ");
            var pic = new Rect(x, y + 4f, 92f, 92f);
            Ui.Glow(Ui.Inset(pic, -18f), Ui.Fade(Palette.CatnipPurple, 0.35f));
            Ui.Badge(pic, feather);
            Ui.Text(new Rect(pic.xMax + 14f, pic.y + 8f, 160f, 40f), inv.Feathers.ToString(), 34f, Palette.UiAccent, UiFont.Title);
            Ui.Text(new Rect(pic.xMax + 14f, pic.y + 50f, 170f, 34f), "Lông Vũ Mờ Ảo trong kho và ba lô", 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperLeft, true);

            y = pic.yMax + 14f;
            for (int i = 0; i < CharmCatalog.Tiers; i++)
            {
                Ui.Fill(new Rect(x + 2f, y + 5f, 11f, 11f), CharmCatalog.TierColors[i], 5.5f);
                Ui.Text(new Rect(x + 22f, y, 160f, 21f), CharmCatalog.TierNames[i], 13.5f, Palette.UiTextLight, UiFont.Bold);
                Ui.Text(new Rect(x, y, w, 21f), $"{CharmCatalog.TierChance[i] * 100f:0}%", 13.5f, CharmCatalog.TierColors[i], UiFont.Title, TextAnchor.MiddleRight);
                y += 23f;
            }
            const int one = CharmCatalog.OfferCost, many = CharmCatalog.BigOffer;
            if (Ui.Button(new Rect(x, left.yMax - 104f, w, 42f), $"Dâng {one}: nhận 1 bùa", Glyph.Hand, UiButton.Normal, inv.Feathers >= one, 15f, feather)) inv.Offer(1);
            if (Ui.Button(new Rect(x, left.yMax - 54f, w, 42f), $"Dâng {one * many}: nhận {many} bùa", Glyph.Sparkle, UiButton.Primary, inv.Feathers >= one * many, 15f, feather)) inv.Offer(many);

            x = right.x + 12f; w = right.width - 24f;
            y = SectionTitle(x, right.y + 9f, w, Glyph.Sparkle, "Bùa vừa nhận", "Rê chuột vào hình để xem");
            float cw = (w - 4f * 8f) / 5f;
            const float ch = 92f;
            for (int i = 0; i < many; i++)
            {
                var r = new Rect(x + i % 5 * (cw + 8f), y + 2f + i / 5 * (ch + 8f), cw, ch);
                if (i < inv.LastOffering.Count) Ui.Slot(r, inv.LastOffering[i].Key, 1, false, i);
                else Ui.EmptySlot(r);
            }
            y += 2f * (ch + 8f) + 12f;
            y = SectionTitle(x, y, w, Glyph.Star, "Tám loại bùa", "Ngang tỉ lệ trong cùng một bậc");
            float s = (w - 7f * 8f) / 8f;
            for (int i = 0; i < CharmCatalog.All.Length; i++) Ui.Badge(new Rect(x + i * (s + 8f), y + 2f, s, s), new Charm(CharmCatalog.All[i], BestTier(inv, CharmCatalog.All[i])).Key, 0.95f);
            NoteLine(x, right.yMax - 28f, w, $"Đeo tối đa {CharmCatalog.MostWorn} bùa ở tab Ba lô. Bùa thừa tháo lấy lại lông ở bàn của Tí.");
        }

        private static int BestTier(InventorySystem inv, CharmDef def)
        {
            for (int tier = CharmCatalog.Tiers; tier > 1; tier--)
                if (inv.CharmCount(new Charm(def, tier)) > 0) return tier;
            return 1;
        }

        // ---------------------------------------------------------------- in the bag
        /// <summary>The two worn charms beside the saved keys. A click shows all of them.</summary>
        private void WornCharms(Rect r, InventorySystem inv)
        {
            const float s = 46f;
            for (int i = 0; i < CharmCatalog.MostWorn; i++)
            {
                var c = new Rect(r.xMax - (CharmCatalog.MostWorn - i) * (s + 5f) + 5f, r.y, s, s);
                bool worn = i < inv.WornCharms.Count;
                if (worn) Ui.Slot(c, inv.WornCharms[i].Key, 1, _charmsShown, c);
                else
                {
                    Ui.EmptySlot(c);
                    Ui.Glyph(Ui.Inset(c, 13f), Glyph.Plus, Palette.UiLine);
                    if (Ui.Hover(c)) Ui.TipText("Bấm để chọn bùa hộ mệnh");
                }
                if (worn ? Ui.Hover(c) && Event.current.type == EventType.MouseDown : Ui.Click(c) != UiClick.None) _charmsShown = !_charmsShown;
            }
        }

        /// <summary>All charms in place of the stash: a column for each kind, a row for each tier.</summary>
        private void DrawCharms(Rect r, GameManager gm, InventorySystem inv)
        {
            float y = SectionTitle(r.x, r.y - 1f, r.width, Glyph.Ghost, "Bùa Hộ Mệnh");
            if (Ui.Button(new Rect(r.xMax - 118f, r.y - 3f, 118f, 26f), gm.InBunker ? "Về kho đồ" : "Về đồ nhặt", Glyph.ArrowLeft, UiButton.Quiet, true, 12f)) { _charmsShown = false; return; }

            float half = (r.width - 8f) * 0.5f;
            for (int i = 0; i < CharmCatalog.MostWorn; i++)
            {
                var c = new Rect(r.x + i * (half + 8f), y + 2f, half, 62f);
                Ui.Fill(c, Ui.Fade(Palette.UiInk, 0.45f), 8f);
                if (i >= inv.WornCharms.Count)
                {
                    Ui.EmptySlot(new Rect(c.x + 7f, c.y + 7f, 48f, 48f));
                    Ui.Text(new Rect(c.x + 66f, c.y, c.width - 72f, c.height), "Ô bùa trống", 13f, Palette.UiTextMuted, UiFont.Bold);
                    continue;
                }
                Charm worn = inv.WornCharms[i];
                if (Ui.Slot(new Rect(c.x + 7f, c.y + 7f, 48f, 48f), worn.Key, 1, _charmPicked == worn.Key, "worn" + i) != UiClick.None) _charmPicked = worn.Key;
                Ui.FitText(new Rect(c.x + 64f, c.y + 6f, c.width - 70f, 20f), worn.def.name, 14.5f, Color.Lerp(worn.Color, Palette.UiTextLight, 0.35f), UiFont.Title);
                Ui.Text(new Rect(c.x + 64f, c.y + 26f, c.width - 70f, 32f), worn.def.EffectText(worn.tier), 11.5f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
            }

            y += 74f;
            float step = (r.width - 26f) / CharmCatalog.All.Length, cell = step - 5f;
            for (int row = 0; row < CharmCatalog.Tiers; row++)
            {
                int tier = CharmCatalog.Tiers - row;
                Ui.Fill(new Rect(r.x + 4f, y + row * 56f + 20f, 11f, 11f), CharmCatalog.TierColors[tier - 1], 5.5f);
                if (Ui.Hover(new Rect(r.x, y + row * 56f, 22f, 51f))) Ui.TipText(CharmCatalog.TierNames[tier - 1]);
                for (int i = 0; i < CharmCatalog.All.Length; i++)
                {
                    var charm = new Charm(CharmCatalog.All[i], tier);
                    var c = new Rect(r.x + 26f + i * step, y + row * 56f, cell, 51f);
                    int own = inv.CharmCount(charm);
                    if (own == 0) { Ui.EmptySlot(c); continue; }
                    UiClick click = Ui.Slot(c, charm.Key, own, _charmPicked == charm.Key);
                    if (inv.IsWorn(charm)) Ui.Glyph(new Rect(c.x + 3f, c.y + 3f, 15f, 15f), Glyph.Check, Palette.UiGood);
                    if (Ui.Hover(c)) Ui.Tip(charm.Key, inv.IsWorn(charm) ? "Đang đeo" : "Nhấp đúp: đeo bùa");
                    if (click == UiClick.None) continue;
                    _charmPicked = charm.Key;
                    if (click == UiClick.Double && !inv.WearCharm(charm)) inv.TakeOffCharm(charm);
                }
            }

            y += CharmCatalog.Tiers * 56f + 4f;
            var card = new Rect(r.x, y, r.width, r.yMax - y);
            Ui.Fill(card, Ui.Fade(Palette.UiInk, 0.45f), 8f);
            if (!CharmCatalog.TryParse(_charmPicked, out Charm picked) || inv.CharmCount(picked) == 0)
            {
                Ui.Text(Ui.Inset(card, 14f), inv.OwnedCharms().Count == 0 ? "Chưa có bùa nào. Nhặt Lông Vũ Mờ Ảo trong trận rồi dâng ở Bàn Thờ, Cánh Tây." : "Chọn một bùa để xem. Đeo được 2 bùa khác loại.", 13f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleCenter, true);
                return;
            }
            float s = Mathf.Min(84f, card.height - 20f);
            Ui.Badge(new Rect(card.x + 10f, card.center.y - s * 0.5f, s, s), picked.Key);
            float x = card.x + s + 24f, w = card.xMax - x - 12f;
            Ui.FitText(new Rect(x, card.y + 8f, w - 90f, 22f), picked.def.name, 16.5f, Color.Lerp(picked.Color, Palette.UiTextLight, 0.35f), UiFont.Title);
            Ui.Text(new Rect(x, card.y + 8f, w, 22f), picked.TierName, 12.5f, picked.Color, UiFont.Bold, TextAnchor.MiddleRight);
            Ui.Text(new Rect(x, card.y + 32f, w, 36f), CharmText(picked), 12.5f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
            bool on = inv.IsWorn(picked);
            var act = new Rect(card.xMax - 12f - 150f, card.yMax - 44f, 150f, 36f);
            if (!gm.InBunker) Ui.Text(new Rect(x, act.y, w, act.height), on ? "Đang đeo" : "Đổi bùa ở Căn cứ", 12.5f, on ? Palette.UiGood : Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            else if (on) { if (Ui.Button(act, "Tháo ra", Glyph.Minus, UiButton.Normal, true, 14f)) inv.TakeOffCharm(picked); }
            else if (Ui.Button(act, "Đeo bùa", Glyph.Check, UiButton.Primary, true, 14f)) inv.WearCharm(picked);
        }

        private static string CharmText(Charm charm)
            => charm.def.EffectText(charm.tier) + (charm.def.more != null ? ". " + string.Format(charm.def.more, CharmCatalog.WolfSight[charm.tier - 1]) : "") + ".";

        // ---------------------------------------------------------------- taking them apart
        /// <summary>Charms that are not worn, below the things Tí takes apart. Returns where they end.</summary>
        private float SalvageCharms(Rect r, float y, InventorySystem inv)
        {
            const int columns = 12;
            const float gap = 5f, h = 40f;
            LevelStrip(r.x, ref y, r.width, 1, 1, "Bùa không đeo: lấy lại Lông Vũ");
            float cell = (r.width - (columns - 1) * gap) / columns;
            int i = 0;
            foreach (Charm charm in inv.OwnedCharms())
            {
                int loose = inv.LooseCharms(charm);
                if (loose == 0) continue;
                var c = new Rect(r.x + i % columns * (cell + gap), y + i / columns * (h + gap), cell, h);
                i++;
                if (Ui.Slot(c, charm.Key, loose, _salvageId == charm.Key) == UiClick.None) continue;
                _salvageId = charm.Key;
                _salvageCount = 1;
            }
            if (i > 0) return y + ((i - 1) / columns + 1) * (h + gap);
            Ui.Text(new Rect(r.x + 4f, y, r.width, 24f), "Chưa có bùa thừa", 12.5f, Palette.UiTextMuted);
            return y + 26f;
        }
    }
}
