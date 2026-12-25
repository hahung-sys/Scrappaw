using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The windows of the portal, the armoured targets, the trophy case and the gun rack.</summary>
    public partial class ScrappawHUD
    {
        // ---------------------------------------------------------------- portal
        /// <summary>All signal relays. The way on leads through the same window as every other raid.</summary>
        private static void DrawGate(Rect body, GameManager gm, InventorySystem inv)
        {
            const float row = 60f, gap = 7f;
            float y = body.y;
            foreach (RaidMapDef map in RaidMaps.All)
            {
                if (map.relays.Length == 0) continue;
                y = SectionTitle(body.x + 4f, y, body.width - 8f, Glyph.Map, $"{map.number}  •  {map.name}");
                foreach (RelayDef relay in map.relays)
                {
                    var r = new Rect(body.x, y, body.width, row);
                    bool on = inv.RelayActive(relay.id);
                    Ui.Card(r);
                    Ui.Glyph(new Rect(r.x + 14f, r.center.y - 15f, 30f, 30f), Glyph.Target, on ? Palette.ArmorBlue : Palette.UiLine);
                    Ui.FitText(new Rect(r.x + 58f, r.y + 8f, r.width - 270f, 24f), relay.name, 16f, on ? Palette.UiTextLight : Palette.UiTextMuted, UiFont.Title);
                    Ui.FitText(new Rect(r.x + 58f, r.y + 32f, r.width - 270f, 19f), on ? "Đang phát sóng" : $"Chưa kích hoạt  •  {relay.where}", 12.5f, on ? Color.Lerp(Palette.ArmorBlue, Palette.UiTextLight, 0.3f) : Palette.UiTextMuted, UiFont.Bold);
                    var act = new Rect(r.xMax - 192f, r.y + 10f, 180f, 40f);
                    if (on)
                    {
                        if (Ui.Button(act, $"Tới đây: {StationCatalog.GateFare}", Glyph.Play, UiButton.Primary, inv.cash >= StationCatalog.GateFare, 14.5f, "ui_cash")) gm.OpenDeploy(relay.id);
                    }
                    else
                    {
                        Ui.Glyph(new Rect(act.xMax - 26f, act.center.y - 9f, 18f, 18f), Glyph.Lock, Palette.UiTextMuted);
                    }
                    y += row + gap;
                }
                y += 4f;
            }
            NoteLine(body.x + 4f, body.yMax - 22f, body.width - 8f, "Vào trận, tới cột rồi giữ [E] 3 giây để kích hoạt vĩnh viễn. Chỉ trừ Xu khi trận bắt đầu.");
        }

        // ---------------------------------------------------------------- shooting range
        private static void DrawRangeInfo(Rect body, StationDef def)
        {
            const float gap = 8f;
            float w = (body.width - gap * 3f) / 4f, h = body.height - 34f;
            for (int tier = 0; tier < 4; tier++)
            {
                var r = new Rect(body.x + tier * (w + gap), body.y, w, h);
                Ui.Card(r);
                Color c = tier == 0 ? Palette.HeroCream : Color.Lerp(Palette.SteelNeutral, Palette.ArmorBlue, tier / 3f);
                Ui.Glyph(new Rect(r.center.x - 32f, r.y + 16f, 64f, 64f), tier == 0 ? Glyph.Target : Glyph.Shield, c);
                Ui.Text(new Rect(r.x, r.y + 84f, r.width, 30f), $"Giáp {tier}", 20f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleCenter);
                Ui.Text(new Rect(r.x + 10f, r.y + 116f, r.width - 20f, r.height - 122f), tier == 0 ? "Mọi loại đạn gây đủ sát thương." : $"Xuyên giáp {tier} trở lên gây đủ sát thương, thấp hơn chỉ còn 60%.", 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperCenter, true);
            }
            NoteLine(body.x + 4f, body.yMax - 24f, body.width - 8f, def.perLevel[0]);
        }

        // ---------------------------------------------------------------- trophy case
        private static void DrawTrophies(Rect body, InventorySystem inv)
        {
            const float gap = 8f;
            int n = TrophyCatalog.All.Length;
            float w = (body.width - gap * (n - 1)) / n, h = body.height - 34f;
            for (int i = 0; i < n; i++)
            {
                TrophyCatalog.Trophy trophy = TrophyCatalog.All[i];
                var r = new Rect(body.x + i * (w + gap), body.y, w, h);
                bool have = inv.HasTrophy(trophy.id);
                Color c = ItemInfo.Of(trophy.id).color;
                Ui.Fill(r, Palette.UiSlot, 8f);
                Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(c, have ? 0.32f : 0.1f), 6f, fromBottom: true);
                Ui.Border(r, Ui.Fade(c, have ? 0.75f : 0.3f), 1.5f, 8f);
                var pic = new Rect(r.x + 16f, r.y + 12f, r.width - 32f, r.height - 82f);
                if (have) Ui.Icon(pic, trophy.id);
                else Ui.Silhouette(pic, trophy.id);
                if (have && Ui.Hover(pic)) Ui.Tip(trophy.id);
                Ui.Text(new Rect(r.x + 8f, r.yMax - 68f, r.width - 16f, 36f), ItemInfo.Of(trophy.id).name, 12.5f, have ? Palette.UiTextLight : Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter, true);
                Ui.FitText(new Rect(r.x + 6f, r.yMax - 30f, r.width - 12f, 20f), have ? "Đã trưng bày" : trophy.foundIn, 12f, have ? Palette.UiGood : Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
            }
            NoteLine(body.x + 4f, body.yMax - 24f, body.width - 8f, $"Đã trưng bày {inv.TrophyCount}/{n}. Nhặt một lần là giữ mãi, bán món đồ đi cúp vẫn còn.");
        }

        // ---------------------------------------------------------------- gun rack
        private void DrawRack(Rect body, GameManager gm, InventorySystem inv)
        {
            const float gap = 8f;
            int n = TrophyCatalog.RackGuns.Length;
            float w = (body.width - gap * (n - 1)) / n;
            for (int i = 0; i < n; i++)
            {
                string id = TrophyCatalog.RackGuns[i];
                GunUnlock unlock = GunUnlockCatalog.For(id);
                var r = new Rect(body.x + i * (w + gap), body.y, w, body.height);
                bool owned = inv.unlockedWeapons.Contains(id), ready = !owned && inv.gunUnlocks.Ready(id);
                Ui.Card(r);
                var pic = new Rect(r.x + 14f, r.y + 14f, r.width - 28f, 104f);
                if (owned) Ui.Icon(pic, id);
                else MysteryGun(pic, id);
                if (owned && Ui.Hover(pic)) Ui.Tip(id);
                Ui.Text(new Rect(r.x + 10f, pic.yMax + 6f, r.width - 20f, 26f), ItemInfo.Of(id).name, 18f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleCenter);
                if (owned)
                {
                    Ui.Text(new Rect(r.x + 10f, pic.yMax + 36f, r.width - 20f, 40f), "Đang treo trên giá", 13.5f, Palette.UiGood, UiFont.Bold, TextAnchor.UpperCenter);
                    continue;
                }
                Ui.Text(new Rect(r.x + 14f, pic.yMax + 34f, r.width - 28f, 38f), ready ? "Đủ điều kiện, tới bàn chế tạo của Tí để ráp!" : NextStep(unlock, inv), 12.5f, ready ? Palette.UiGood : Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperCenter, true);
                Ui.Bar(new Rect(r.x + 14f, r.yMax - 66f, r.width - 28f, 9f), inv.gunUnlocks.Share(unlock), ready ? Palette.UiGood : Palette.UiAccent);
                if (!Ui.Button(new Rect(r.x + 14f, r.yMax - 48f, r.width - 28f, 36f), $"Điều kiện: {inv.gunUnlocks.ShortProgress(unlock)}", Glyph.Checklist, ready ? UiButton.Primary : UiButton.Quiet, true, 13.5f)) continue;
                gm.OpenBunkerTab(GameManager.WorkshopTab);
                _unlockCard = id;
            }
        }
    }
}
