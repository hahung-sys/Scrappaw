using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The special guns in the menu: black shapes until earned, and the card that tells what is still missing.</summary>
    public partial class ScrappawHUD
    {
        private string _unlockCard; // gun whose conditions are on show

        private static void DrawStars(float right, float y, int stars, float size = 15f)
        {
            for (int i = 0; i < stars; i++) Ui.Glyph(new Rect(right - (i + 1) * (size + 1f), y, size, size), Glyph.Star, Palette.UiAccent);
        }

        /// <summary>Picture of a gun that is not earned yet: only its shape against a glow.</summary>
        private static void MysteryGun(Rect r, string gunId, float glow = 0.55f)
        {
            Ui.Glow(new Rect(r.x - r.width * 0.05f, r.y - r.height * 0.3f, r.width * 1.1f, r.height * 1.6f), Ui.Fade(ItemInfo.Of(gunId).color, glow));
            Ui.Silhouette(r, gunId);
        }

        /// <summary>One line in the quest board per special gun.</summary>
        private void GunChallengeCard(Rect r, GunUnlock unlock, InventorySystem inv)
        {
            bool owned = inv.unlockedWeapons.Contains(unlock.gunId), ready = inv.gunUnlocks.Ready(unlock.gunId), hover = Ui.Hover(r);
            float a = owned ? 0.55f : 1f;
            Ui.Fill(r, Ui.Fade(hover ? Palette.UiSlot : Palette.UiInk, 0.45f), 8f);
            Ui.Fill(new Rect(r.x, r.y + 9f, 4f, r.height - 18f), owned ? Palette.UiGood : ItemInfo.Of(unlock.gunId).color, 2f);
            var pic = new Rect(r.xMax - 108f, r.y + 8f, 98f, 42f);
            if (owned) Ui.Icon(pic, unlock.gunId, a);
            else MysteryGun(pic, unlock.gunId, 0.4f);
            float textW = r.width - 130f;
            Ui.FitText(new Rect(r.x + 14f, r.y + 6f, textW, 22f), $"{new string('★', unlock.stars)} {ItemInfo.Of(unlock.gunId).name}", 15f, Ui.Fade(Palette.UiTextLight, a), UiFont.Title);
            Ui.FitText(new Rect(r.x + 14f, r.y + 28f, textW, 18f), owned ? "Đã có trong kho súng" : ready ? (unlock.stars > 1 ? "Đủ điều kiện, tới bàn chế tạo của Tí" : "Đủ điều kiện, mua ở Cửa hàng") : NextStep(unlock, inv), 12f, Ui.Fade(ready ? Palette.UiGood : Palette.UiTextLight, a * 0.9f));
            if (!owned)
            {
                Ui.Bar(new Rect(r.x + 14f, r.y + 57f, r.width - 88f, 9f), inv.gunUnlocks.Share(unlock), ready ? Palette.UiGood : Palette.UiAccent);
                Ui.Text(new Rect(r.xMax - 66f, r.y + 51f, 56f, 20f), inv.gunUnlocks.ShortProgress(unlock), 12.5f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleRight);
            }
            if (hover) Ui.TipText("Bấm để xem điều kiện mở khóa");
            if (Ui.Click(r) == UiClick.Left) _unlockCard = unlock.gunId;
        }

        private static string NextStep(GunUnlock unlock, InventorySystem inv)
        {
            foreach (var goal in unlock.goals) if (!inv.gunUnlocks.Done(goal)) return $"{goal.text} ({inv.gunUnlocks.Progress(goal)}/{goal.target})";
            foreach (var part in unlock.partIds) if (!inv.gunUnlocks.parts.Contains(part)) return "Tìm: " + ItemCatalog.Get(part).foundIn;
            return "";
        }

        /// <summary>The three legendary guns on Tí's workbench.</summary>
        private void LegendRow(float x, ref float y, float w, InventorySystem inv)
        {
            const float h = 50f;
            float cell = (w - 12f) / 3f;
            int col = 0;
            foreach (var unlock in GunUnlockCatalog.All)
            {
                if (unlock.stars < 2) continue;
                var r = new Rect(x + col++ * (cell + 6f), y, cell, h);
                bool owned = inv.unlockedWeapons.Contains(unlock.gunId), ready = !owned && inv.gunUnlocks.Ready(unlock.gunId);
                Ui.Fill(r, Ui.Hover(r) ? Color.Lerp(Palette.UiSlot, Palette.UiTextLight, 0.12f) : Palette.UiSlot, 8f);
                Ui.Border(r, ready ? Palette.UiAccent : Ui.Fade(Palette.RarityLegend, 0.55f), ready ? 2.5f : 1.5f, 8f);
                var pic = new Rect(r.x + 6f, r.y + 5f, 88f, h - 10f);
                if (owned) Ui.Icon(pic, unlock.gunId);
                else MysteryGun(pic, unlock.gunId, 0.45f);
                Ui.Text(new Rect(r.x + 98f, r.y, r.width - 104f, h), owned ? "Đã có" : ready ? "Ráp!" : inv.gunUnlocks.ShortProgress(unlock), 15f, owned ? Palette.UiGood : ready ? Palette.UiAccent : Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleCenter);
                if (Ui.Hover(r)) Ui.TipText(owned ? ItemInfo.Of(unlock.gunId).name : $"{ItemInfo.Of(unlock.gunId).name}: bấm để xem cách ráp");
                if (Ui.Click(r) == UiClick.Left && !owned) _unlockCard = unlock.gunId;
            }
            y += h + 5f;
        }

        /// <summary>Everything about one special gun. Drawn over the menu, which does not react meanwhile.</summary>
        private void DrawUnlockCard(Rect win, GameManager gm, PlayerController p, InventorySystem inv)
        {
            GunUnlock unlock = GunUnlockCatalog.For(_unlockCard);
            GunDef gun = ArsenalCatalog.GetGun(_unlockCard);
            if (unlock == null || inv.unlockedWeapons.Contains(gun.id)) { _unlockCard = null; return; }

            Ui.Fill(win, Ui.Fade(Palette.UiInk, 0.72f), 16f);
            const float goalH = 52f, partsH = 128f;
            float height = 222f + unlock.goals.Length * goalH + (unlock.partIds.Length > 0 ? partsH : 0f);
            var r = new Rect(win.center.x - 290f, win.center.y - height * 0.5f, 580f, height);
            ItemInfo info = ItemInfo.Of(gun.id);
            Ui.Panel(r, 14f);
            Ui.Stripes(new Rect(r.x + 14f, r.y + 2f, r.width - 28f, 4f), Ui.Fade(info.color, 0.7f));

            bool ready = inv.gunUnlocks.Ready(gun.id);
            var pic = new Rect(r.x + 20f, r.y + 18f, 236f, 112f);
            Ui.Fill(pic, Palette.UiInk, 10f);
            if (ready) { Ui.Glow(pic, Ui.Fade(info.color, 0.45f)); Ui.Icon(Ui.Inset(pic, 10f), gun.id); }
            else MysteryGun(Ui.Inset(pic, 12f), gun.id, 0.8f);
            float x = pic.xMax + 18f, w = r.xMax - x - 20f;
            Ui.FitText(new Rect(x, r.y + 18f, w - 40f, 28f), info.name, 21f, Color.Lerp(info.color, Palette.UiTextLight, 0.3f), UiFont.Title);
            DrawStars(r.xMax - 18f, r.y + 23f, unlock.stars, 17f);
            Ui.Text(new Rect(x, r.y + 46f, w, 18f), unlock.stars > 1 ? "Súng huyền thoại, ráp từ phụ tùng" : "Súng hiếm, xong thử thách là mua được", 12f, Palette.UiTextMuted);
            for (int i = 0; i < info.lines.Count && i < 4; i++)
            {
                Ui.Glyph(new Rect(x, r.y + 68f + i * 17f, 13f, 13f), info.lines[i].glyph, Palette.UiAccent);
                Ui.FitText(new Rect(x + 19f, r.y + 66f + i * 17f, w - 19f, 17f), info.lines[i].text, 12f, Palette.UiTextLight);
            }

            float y = r.y + 144f;
            foreach (var goal in unlock.goals)
            {
                int now = inv.gunUnlocks.Progress(goal);
                bool done = inv.gunUnlocks.Done(goal);
                var row = new Rect(r.x + 20f, y, r.width - 40f, goalH - 6f);
                Ui.Fill(row, Ui.Fade(Palette.UiInk, 0.5f), 8f);
                Ui.Glyph(new Rect(row.x + 10f, row.y + 11f, 24f, 24f), done ? Glyph.Check : Glyph.Target, done ? Palette.UiGood : Palette.UiAccent);
                Ui.FitText(new Rect(row.x + 44f, row.y + 4f, row.width - 118f, 20f), goal.text, 13.5f, Palette.UiTextLight, UiFont.Bold);
                Ui.Bar(new Rect(row.x + 44f, row.y + 28f, row.width - 118f, 9f), now / (float)goal.target, done ? Palette.UiGood : Palette.UiAccent);
                Ui.Text(new Rect(row.xMax - 70f, row.y, 60f, row.height), $"{now}/{goal.target}", 17f, done ? Palette.UiGood : Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
                y += goalH;
            }
            if (unlock.partIds.Length > 0)
            {
                Ui.Text(new Rect(r.x + 22f, y, 420f, 18f), "Mang về Căn cứ là được tính, chết trên đường thì mất", 12f, Palette.UiTextMuted);
                float cell = (r.width - 40f - 16f) / 3f;
                for (int i = 0; i < unlock.partIds.Length; i++)
                {
                    ItemDef part = ItemCatalog.Get(unlock.partIds[i]);
                    bool have = inv.gunUnlocks.parts.Contains(part.id), carried = !have && inv.CountTotal(part.id) > 0;
                    var c = new Rect(r.x + 20f + i * (cell + 8f), y + 22f, cell, partsH - 32f);
                    Ui.Fill(c, Ui.Fade(Palette.UiInk, 0.5f), 8f);
                    Ui.Border(c, have ? Palette.UiGood : carried ? Palette.UiAccent : Ui.Fade(Palette.UiLine, 0.7f), have || carried ? 2f : 1f, 8f);
                    var icon = new Rect(c.x + 8f, c.y + 7f, 50f, 50f);
                    if (have || carried) Ui.Icon(icon, part.id);
                    else MysteryGun(icon, part.id);
                    Ui.Text(new Rect(c.x + 64f, c.y + 5f, c.width - 70f, 54f), part.displayName, 12.5f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleLeft, true);
                    Ui.FitText(new Rect(c.x + 8f, c.yMax - 32f, c.width - 16f, 26f), have ? "Đã cất ở Căn cứ" : carried ? "Đang mang, đem về!" : part.foundIn, 11.5f, have ? Palette.UiGood : carried ? Palette.UiAccent : Palette.UiTextMuted, UiFont.Bold);
                }
                y += partsH;
            }

            var foot = new Rect(r.x + 20f, r.yMax - 56f, r.width - 40f, 40f);
            if (Ui.Button(new Rect(foot.xMax - 130f, foot.y, 130f, 40f), "Đóng", Glyph.Close, UiButton.Quiet, true, 14f)) { _unlockCard = null; return; }
            var act = new Rect(foot.x, foot.y, foot.width - 140f, 40f);
            if (!gm.InBunker) Ui.Text(act, unlock.stars > 1 ? $"Ráp ở bàn chế tạo của Tí, giá {gun.price} Xu" : $"Mua ở Cửa hàng trong Căn cứ, giá {gun.price} Xu", 13f, Palette.UiTextMuted);
            else if (unlock.stars > 1 && gm.ActiveMenuTab != GameManager.WorkshopTab)
            {
                if (Ui.Button(act, "Tới bàn chế tạo của Tí", Glyph.Wrench, UiButton.Normal, true, 15f)) gm.ActiveMenuTab = GameManager.WorkshopTab;
            }
            else if (Ui.Button(act, $"{(unlock.stars > 1 ? "Ráp súng" : "Mua")}: {gun.price}", ready ? (unlock.stars > 1 ? Glyph.Hammer : Glyph.Cart) : Glyph.Lock, UiButton.Primary, ready && inv.cash >= gun.price, 16f, "ui_cash"))
            {
                inv.BuyOrEquipGun(gun, true);
                gm.PushToast(unlock.stars > 1 ? "★ Đã ráp xong! Súng đang ở ô 1:" : "★ Súng mới đang ở ô 1:", gun.id);
                _unlockCard = null;
            }
        }
    }
}
