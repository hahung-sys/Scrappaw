using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The hidden merchant's wares, the pouches packed for him, and what bad air looks like.</summary>
    public partial class ScrappawHUD
    {
        private static void DrawTrade(GameManager gm, InventorySystem inv)
        {
            RaidMerchant m = gm.Trading;
            const float row = 66f, w = 660f;
            float h = 68f + 62f + m.stock.Count * (row + 6f) + 44f;
            var win = new Rect((Ui.W - w) * 0.5f, Mathf.Max(56f, (Ui.H - h) * 0.5f), w, h);
            WindowFrame(win, Glyph.Storefront, m.Name.ToUpper());
            if (CloseButton(win, "Esc")) { gm.CloseTrade(); return; }
            int own = inv.CountInRaidBags(ItemCatalog.CoinPouch);
            var purse = new Rect(win.xMax - 262f, win.y + 15f, 116f, 34f);
            Ui.Fill(purse, Palette.UiInk, 9f);
            Ui.Icon(new Rect(purse.x + 6f, purse.y + 3f, 28f, 28f), ItemCatalog.CoinPouch);
            Ui.Text(new Rect(purse.x + 42f, purse.y, 70f, 34f), own.ToString(), 18f, Palette.UiAccent, UiFont.Title);

            float x = win.x + 14f, y = win.y + 68f, inner = w - 28f;
            var say = new Rect(x, y, inner, 50f);
            Ui.Card(say);
            Ui.Glyph(new Rect(say.x + 12f, say.y + 12f, 26f, 26f), Glyph.Paw, Palette.CatnipPurple);
            Ui.Text(new Rect(say.x + 50f, say.y, inner - 62f, say.height), m.Line, 14f, Palette.UiTextLight, UiFont.Text, TextAnchor.MiddleLeft, true);
            y = say.yMax + 12f;
            for (int i = 0; i < m.stock.Count; i++, y += row + 6f)
            {
                RaidMerchant.Offer o = m.stock[i];
                var r = new Rect(x, y, inner, row);
                Ui.Card(r);
                bool gone = o.left <= 0;
                Ui.Icon(new Rect(r.x + 10f, r.y + 6f, 54f, 54f), o.item.id, gone ? 0.35f : 1f);
                Ui.Text(new Rect(r.x + 78f, r.y + 10f, 290f, 24f), o.item.displayName, 16f, gone ? Palette.UiTextMuted : o.item.RarityColor(), UiFont.Title);
                Ui.Text(new Rect(r.x + 78f, r.y + 35f, 290f, 20f), gone ? "Hết hàng" : $"Còn {o.left}", 12.5f, Palette.UiTextMuted, UiFont.Bold);
                if (Ui.Button(new Rect(r.xMax - 190f, r.y + 11f, 180f, 44f), $"Mua: {o.price}", Glyph.Cart, UiButton.Primary, !gone && own >= o.price, 16f, ItemCatalog.CoinPouch)) { m.Buy(i); break; }
            }
            Ui.Text(new Rect(x, y + 2f, inner, 28f), "Chỉ nhận Túi Xu trong ba lô. Lấy Túi Xu ở bảng Xuất Kích, hoặc nhặt khi đi raid.", 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleCenter);
        }

        /// <summary>Pouches for the merchant in the cellar of a map, exchanged one for one at the way out.</summary>
        private static void PouchRow(Rect r, InventorySystem inv, string where)
        {
            int own = inv.CountInRaidBags(ItemCatalog.CoinPouch), worth = ItemCatalog.Get(ItemCatalog.CoinPouch).value;
            Ui.Card(r, 10f);
            Ui.Icon(new Rect(r.x + 8f, r.y + 4f, 38f, 38f), ItemCatalog.CoinPouch);
            Ui.Text(new Rect(r.x + 52f, r.y + 4f, r.width - 140f, 21f), $"Túi Xu: {own}", 14.5f, Palette.UiTextLight, UiFont.Title);
            Ui.FitText(new Rect(r.x + 52f, r.y + 24f, r.width - 140f, 17f), $"{worth} Xu một túi, trả cho thương nhân ở {where}", 11.5f, Palette.UiTextMuted);
            if (Ui.Button(new Rect(r.xMax - 82f, r.y + 6f, 36f, 34f), "", Glyph.Minus, UiButton.Quiet, own > 0)) inv.UnpackPouch();
            if (Ui.Button(new Rect(r.xMax - 42f, r.y + 6f, 36f, 34f), "", Glyph.Plus, UiButton.Normal, inv.cash >= worth)) inv.PackPouch();
        }

        /// <summary>Green edges in the gas, dark ones behind the goggles of the mask.</summary>
        private static void DrawAir(PlayerController p)
        {
            if (p.MaskOn) Ui.Vignette(Ui.Fade(Palette.UiInk, 0.62f));
            if (p.InGas) Ui.Vignette(Ui.Fade(Palette.ExtractGreen, p.MaskOn ? 0.16f : 0.42f + 0.16f * Mathf.Sin(Time.unscaledTime * 5f)));
        }

        /// <summary>The mask as a chip below the bars, while it is worn or would help.</summary>
        private static void DrawMask(PlayerController p)
        {
            if (!p.MaskOn && !(p.CarriesMask && ToxicZone.Near(p.transform.position))) return;
            var r = new Rect(p.activeMeal != null ? 124f : 14f, 130f, 134f, 34f);
            Ui.Panel(r, 10f);
            Ui.Keycap(new Rect(r.x + 7f, r.y + 7f, 20f, 20f), "X");
            Ui.Icon(new Rect(r.x + 32f, r.y + 3f, 28f, 28f), ItemCatalog.GasMask, p.MaskOn ? 1f : 0.5f);
            Ui.Text(new Rect(r.x + 65f, r.y, 66f, r.height), p.MaskOn ? "Đang đeo" : "Đeo vào", 12.5f, p.MaskOn ? Palette.UiGood : Palette.UiAccent, UiFont.Bold);
        }
    }
}
