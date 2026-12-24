using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The upgrade tab: the bunker's stations on the left, Tí's workbench on the right. Also the kitchen's recipes.</summary>
    public partial class ScrappawHUD
    {
        private static readonly string[] MedkitFrom = { "cloth", "tape" }, SuppressorFrom = { "screw", "metal_pipe" };
        private static readonly Need[] NoParts = System.Array.Empty<Need>(), OneTape = { new Need("tape", 1) };

        private float _scrollUpgrades;

        private void DrawWorkshop(Rect body, InventorySystem inv)
        {
            var left = new Rect(body.x, body.y, 560f, body.height);
            var right = new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height);
            Ui.Card(left);
            Ui.Card(right);

            float x = left.x + 10f, w = left.width - 20f;
            float y = SectionTitle(x + 2f, left.y + 8f, w - 4f, Glyph.House, "Nâng cấp Căn cứ", "Dùng Xu và phế liệu trong kho, ba lô");
            const float gap = 7f, rowH = 50f;
            var view = new Rect(x, y, w, left.yMax - 10f - y);
            float h = (view.height - gap * 3f) / 4f;
            _scrollUpgrades = Ui.BeginScroll(view, _scrollUpgrades, (h + gap) * 4f + 32f + StationCatalog.Stations.Length * (rowH + gap));
            x = y = 0f;
            w -= 13f; // the scroll bar
            string bench = inv.workbenchLevel == 1 ? "Chế đạn 9 mm, súng trường, hoa cải và băng đạn kép. Nạp đầy đồ ném chỉ còn 40 Xu." : "Chế đạn bắn tỉa, pin xung điện, đạn xuyên giáp và phụ kiện hiếm.";
            string kitchen = inv.kitchenLevel == 1 ? "Món ăn kéo dài thêm 25%. Nấu được Súp Cá Kem Sữa." : "Món ăn kéo dài thêm 50%. Nấu được Lẩu Xuất Kích.";
            if (StationCard(new Rect(x, y, w, h), Glyph.Wrench, "Bàn chế tạo của Tí", inv.workbenchLevel, InventorySystem.MaxWorkbenchLevel, bench, inv.NextWorkbench, inv)) inv.UpgradeWorkbench();
            y += h + gap;
            if (StationCard(new Rect(x, y, w, h), Glyph.Pot, "Bếp của Bơ", inv.kitchenLevel, InventorySystem.MaxKitchenLevel, kitchen, inv.NextKitchen, inv)) inv.UpgradeKitchen();
            y += h + gap;
            if (StationCard(new Rect(x, y, w, h), Glyph.Barbell, "Phòng tập của Tạ", inv.gymLevel, InventorySystem.MaxGymLevel, "+20 máu   •   +22 thể lực   •   +5 kg   •   +1 ô Rùa Mai Két", inv.NextGym, inv)) inv.UpgradeGym();
            y += h + gap;
            if (StationCard(new Rect(x, y, w, h), Glyph.Backpack, "Ba lô may ở tiệm Mít", inv.backpackLevel, InventorySystem.MaxBackpackLevel, $"Ba lô {inv.backpackCapacity} → {inv.backpackCapacity + 7} ô   •   +4 kg", inv.NextBackpack, inv)) inv.UpgradeBackpackSize();
            y = SectionTitle(x + 2f, y + h + gap + 5f, w - 4f, Glyph.Hammer, "Công trình trong hầm", "Tới tận nơi bấm [E] để xây");
            foreach (var def in StationCatalog.Stations)
            {
                WingRow(new Rect(x, y, w, rowH), def, inv);
                y += rowH + gap;
            }
            Ui.EndScroll();

            DrawWorkbench(right, inv);
        }

        /// <summary>One station: level, what the next one brings and costs. True when the upgrade was pressed.</summary>
        private static bool StationCard(Rect r, Glyph glyph, string title, int level, int top, string next, StationUpgrade step, InventorySystem inv, string atTop = "Đã đạt cấp cao nhất")
        {
            Ui.Fill(r, Ui.Fade(Palette.UiInk, 0.45f), 8f);
            var pic = new Rect(r.x + 9f, r.y + 9f, 78f, r.height - 18f);
            Ui.Fill(pic, Palette.UiSlot, 8f);
            Ui.Gradient(Ui.Inset(pic, 2f), Ui.Fade(Palette.UiAccent, step == null ? 0.32f : 0.16f), 6f, fromBottom: true);
            Ui.Border(pic, Ui.Fade(Palette.UiAccent, step == null ? 0.9f : 0.4f), 1.5f, 8f);
            Ui.Glyph(new Rect(pic.center.x - 22f, pic.center.y - 28f, 44f, 44f), glyph, Palette.UiAccent);
            float pip = Mathf.Min(18f, (pic.width - 16f) / top - 3f), px = pic.center.x - (top * (pip + 3f) - 3f) * 0.5f;
            for (int i = 0; i < top; i++) Ui.Fill(new Rect(px + i * (pip + 3f), pic.yMax - 16f, pip, 7f), i < level ? Palette.UiAccent : Palette.UiInk, 3f);

            float x = pic.xMax + 12f, w = r.xMax - x - 10f;
            Ui.Text(new Rect(x, r.y + 8f, w - 80f, 22f), title, 15f, Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(x, r.y + 8f, w, 22f), $"Cấp {level}/{top}", 12.5f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            if (step == null)
            {
                Ui.Glyph(new Rect(x, r.y + 50f, 20f, 20f), Glyph.Check, Palette.UiGood);
                Ui.Text(new Rect(x + 27f, r.y + 48f, w - 27f, 24f), atTop, 14f, Palette.UiGood, UiFont.Bold);
                return false;
            }
            Ui.Text(new Rect(x, r.y + 31f, w, 34f), next, 12.5f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
            float by = r.yMax - 46f;
            for (int i = 0; i < step.parts.Length; i++) Part(new Rect(x + i * 44f, by, 38f, 38f), step.parts[i], inv);
            return Ui.Button(new Rect(r.xMax - 160f, by + 1f, 150f, 36f), $"Nâng: {step.cash}", glyph, UiButton.Primary, inv.CanAfford(step), 14f, "ui_cash");
        }

        /// <summary>Picture of an ingredient with "have/need" on it.</summary>
        private static void Part(Rect r, Need need, InventorySystem inv, float size = 12.5f)
        {
            int have = inv.CountTotal(need.id);
            bool enough = have >= need.count;
            Ui.Badge(r, need.id, enough ? 1f : 0.55f);
            Ui.Outlined(new Rect(r.x, r.yMax - size - 2.5f, r.width - Mathf.Max(2f, size - 11f), size + 3.5f), $"{have}/{need.count}", size, enough ? Palette.UiGood : Palette.UiBad, UiFont.Title, TextAnchor.MiddleRight);
        }

        // ---------------------------------------------------------------- workbench
        private void DrawWorkbench(Rect card, InventorySystem inv)
        {
            float x = card.x + 10f, w = card.width - 20f, cw = (w - 6f) * 0.5f;
            const float h = 53f, step = 58f;
            float y = SectionTitle(x + 2f, card.y + 8f, w - 4f, Glyph.Wrench, "Bàn chế tạo của Tí");
            if (Ui.Button(new Rect(x + w - 208f, card.y + 6f, 101f, 27f), "Chế tạo", Glyph.Hammer, _salvaging ? UiButton.Quiet : UiButton.Primary, true, 12.5f)) _salvaging = false;
            if (Ui.Button(new Rect(x + w - 102f, card.y + 6f, 101f, 27f), "Tháo rã", Glyph.Wrench, _salvaging ? UiButton.Primary : UiButton.Quiet, true, 12.5f)) _salvaging = true;
            if (_salvaging) { DrawSalvage(new Rect(x, y, w, card.yMax - 10f - y), inv); return; }

            LevelStrip(x, ref y, w, 1, inv.workbenchLevel);
            bool cloth = inv.CountTotal("cloth") > 0, tape = inv.CountTotal("tape") > 0;
            if (inv.StationLevel(StationId.Medic) > 0) MovedCell(new Rect(x, y, cw, h), "medkit", "Đã chuyển sang Trạm Y Tế");
            else if (CraftCell(new Rect(x, y, cw, h), inv, MedkitFrom, 1, NoParts, "medkit", 1, 1, cloth || tape, false, inv.workbenchLevel)) inv.CraftMedkitFromScrap();
            bool owned = inv.unlockedAttachments.Contains("muz_supp"), metal = inv.CountTotal("screw") + inv.CountTotal("metal_pipe") >= 2;
            if (CraftCell(new Rect(x + cw + 6f, y, cw, h), inv, SuppressorFrom, 2, OneTape, "muz_supp", 1, 1, metal && tape, owned, inv.workbenchLevel)) inv.CraftSuppressorFromScrap();
            y += step;

            for (int level = 2; level <= InventorySystem.MaxWorkbenchLevel; level++)
            {
                LevelStrip(x, ref y, w, level, inv.workbenchLevel);
                int i = 0;
                foreach (var recipe in WorkshopCatalog.Recipes)
                {
                    if (recipe.level != level) continue;
                    var r = new Rect(x + i % 2 * (cw + 6f), y + i / 2 * step, cw, h);
                    if (CraftCell(r, inv, null, 0, recipe.parts, recipe.id, recipe.amount, level, inv.CanCraft(recipe), inv.AlreadyMade(recipe), inv.workbenchLevel)) inv.Craft(recipe);
                    i++;
                }
                y += (i + 1) / 2 * step;
            }
            y += 2f;
            LegendRow(x, ref y, w, inv);
        }

        /// <summary>A recipe that is made somewhere else by now.</summary>
        private static void MovedCell(Rect r, string id, string text)
        {
            Ui.Fill(r, Ui.Fade(Palette.UiInk, 0.3f), 8f);
            Ui.Badge(new Rect(r.x + 7f, r.y + 5f, 43f, 43f), id, 0.6f);
            Ui.Glyph(new Rect(r.x + 60f, r.center.y - 9f, 18f, 18f), Glyph.FirstAid, Palette.UiAccent);
            Ui.FitText(new Rect(r.x + 84f, r.y, r.width - 92f, r.height), text, 12.5f, Palette.UiTextMuted, UiFont.Bold);
        }

        private static void LevelStrip(float x, ref float y, float w, int level, int reached, string text = null)
        {
            bool open = reached >= level;
            text ??= $"Cấp {level}";
            float textW = text.Length < 8 ? 50f : Ui.TextWidth(text, 12.5f, UiFont.Bold) + 12f;
            Color c = open ? Palette.UiAccent : Palette.UiTextMuted;
            Ui.Glyph(new Rect(x + 2f, y + 2f, 14f, 14f), open ? Glyph.LockOpen : Glyph.Lock, c);
            Ui.Text(new Rect(x + 22f, y, textW, 18f), text, 12.5f, c, UiFont.Bold);
            Ui.Stitches(x + 22f + textW, y + 9f, w - 26f - textW, Ui.Fade(c, 0.35f));
            y += 20f;
        }

        /// <summary>"count × (a or b) + parts → result" in pictures. True when the button was pressed.</summary>
        private static bool CraftCell(Rect r, InventorySystem inv, string[] anyOf, int anyCount, Need[] parts, string result, int amount, int level, bool can, bool owned, int reached)
        {
            const float s = 36f;
            bool open = reached >= level;
            Ui.Fill(r, Ui.Fade(Palette.UiInk, open ? 0.45f : 0.3f), 8f);
            float cx = r.x + 7f, cy = r.y + (r.height - s) * 0.5f;
            if (anyOf != null)
            {
                int have = 0;
                foreach (string id in anyOf) have += inv.CountTotal(id);
                for (int i = 0; i < anyOf.Length; i++)
                {
                    if (i > 0) { Ui.Text(new Rect(cx - 1f, r.y, 10f, r.height), "/", 16f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter); cx += 9f; }
                    int own = inv.CountTotal(anyOf[i]);
                    var at = new Rect(cx, cy, s, s);
                    Ui.Badge(at, anyOf[i], own > 0 ? 1f : 0.55f);
                    Ui.Outlined(new Rect(at.x, at.yMax - 15f, at.width - 2f, 16f), $"{own}/{anyCount}", 12.5f, have >= anyCount ? Palette.UiGood : Palette.UiBad, UiFont.Title, TextAnchor.MiddleRight);
                    cx += s + 1f;
                }
            }
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0 || anyOf != null) { Ui.Text(new Rect(cx - 1f, r.y, 12f, r.height), "+", 15f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter); cx += 11f; }
                Part(new Rect(cx, cy, s, s), parts[i], inv);
                cx += s + 1f;
            }
            Ui.Glyph(new Rect(r.x + 145f, r.center.y - 8f, 16f, 16f), Glyph.ArrowRight, open ? Palette.UiAccent : Palette.UiTextMuted);
            var made = new Rect(r.x + 165f, r.y + 5f, 43f, 43f);
            Ui.Badge(made, result, open ? 1f : 0.6f);
            if (amount > 1) Ui.Outlined(new Rect(made.x, made.yMax - 17f, made.width - 3f, 17f), $"+{amount}", 13.5f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);

            var act = new Rect(r.xMax - 72f, r.y + 10f, 65f, 33f);
            if (open && !owned) return Ui.Button(act, "Chế", Glyph.Hammer, UiButton.Primary, can, 13.5f);
            Ui.Glyph(new Rect(act.x + 2f, act.center.y - 8f, 16f, 16f), owned ? Glyph.Check : Glyph.Lock, owned ? Palette.UiGood : Palette.UiTextMuted);
            Ui.Text(new Rect(act.x + 22f, act.y, act.width - 20f, act.height), owned ? "Đã có" : $"Cấp {level}", 12f, owned ? Palette.UiGood : Palette.UiTextMuted, UiFont.Bold);
            return false;
        }

        // ---------------------------------------------------------------- kitchen
        private static bool MealRow(float x, ref float y, float w, InventorySystem inv, MealBuffDef meal)
        {
            const float h = 58f, s = 44f;
            var r = new Rect(x, y, w, h);
            bool open = inv.kitchenLevel >= meal.kitchenLevel;
            Ui.Fill(r, Ui.Fade(Palette.UiInk, open ? 0.45f : 0.3f), 8f);
            Part(new Rect(x + 8f, y + 7f, s, s), new Need(meal.ingredientId, meal.ingredientCount), inv);
            if (meal.extraId != null)
            {
                Ui.Text(new Rect(x + 53f, y, 12f, h), "+", 17f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
                Part(new Rect(x + 66f, y + 7f, s, s), new Need(meal.extraId, 1), inv);
            }
            Ui.Glyph(new Rect(x + 122f, y + h * 0.5f - 10f, 20f, 20f), Glyph.ArrowRight, open ? Palette.UiAccent : Palette.UiTextMuted);
            Ui.Badge(new Rect(x + 154f, y + 5f, 48f, 48f), meal.id, open ? 1f : 0.6f);
            float a = open ? 1f : 0.65f;
            Ui.Text(new Rect(x + 214f, y + 4f, w - 214f - 112f, 34f), meal.description, 12f, Ui.Fade(Palette.UiTextLight, a), UiFont.Text, TextAnchor.MiddleLeft, true);
            Ui.Glyph(new Rect(x + 214f, y + 39f, 13f, 13f), Glyph.Timer, Ui.Fade(Palette.UiAccent, a));
            Ui.Text(new Rect(x + 232f, y + 37f, 120f, 17f), $"{Clock(inv.MealDuration(meal))} phút", 12f, Ui.Fade(Palette.UiAccent, a), UiFont.Bold);
            var act = new Rect(x + w - 104f, y + 11f, 96f, 36f);
            if (!open)
            {
                Ui.Glyph(new Rect(act.x + 10f, act.center.y - 8f, 16f, 16f), Glyph.Lock, Palette.UiTextMuted);
                Ui.Text(new Rect(act.x + 31f, act.y, 70f, act.height), $"Bếp cấp {meal.kitchenLevel}", 12f, Palette.UiTextMuted, UiFont.Bold);
                y += h + 6f;
                return false;
            }
            bool hit = Ui.Button(act, "Nấu", Glyph.Fire, UiButton.Primary, inv.HasIngredients(meal), 14f);
            y += h + 6f;
            return hit;
        }

        // ---------------------------------------------------------------- shooting range
        private static readonly List<Rect> BoardsDrawn = new();

        /// <summary>What the current burst did, above each target.</summary>
        private static void DrawPracticeTotals(Camera cam)
        {
            BoardsDrawn.Clear();
            foreach (var t in PracticeTarget.All)
            {
                if (!t.BurstOnShow || !ToScreen(cam, t.transform.position + Vector3.up * 2.75f, out Vector2 at)) continue;
                var r = new Rect(at.x - 66f, at.y - 62f, 132f, 64f);
                for (int i = 0; i < BoardsDrawn.Count; i++) // boards that would overlap are stacked, beside the quests
                    if (BoardsDrawn[i].Overlaps(r)) { r.y = BoardsDrawn[i].y - r.height - 4f; i = -1; }
                    else if (_questRect.Overlaps(r)) { r.x = _questRect.x - r.width - 8f; i = -1; }
                if (_questRect.Overlaps(r)) r.x = _questRect.x - r.width - 8f;
                BoardsDrawn.Add(r);
                Ui.Fill(r, Ui.Fade(Palette.UiPanelDark, 0.85f), 8f);
                Ui.Border(r, Ui.Fade(t.IsAlive ? Palette.UiLine : Palette.UiAccent, 0.8f), 1.5f, 8f);
                Ui.Glyph(new Rect(r.x + 8f, r.y + 6f, 15f, 15f), t.IsAlive ? Glyph.Target : Glyph.Skull, Palette.UiAccent);
                Ui.Text(new Rect(r.x + 28f, r.y + 1f, 50f, 25f), Mathf.RoundToInt(t.BurstDamage).ToString(), 18f, Palette.UiAccent, UiFont.Title);
                Ui.Text(new Rect(r.x + 28f, r.y + 1f, r.width - 36f, 25f), $"{t.BurstShots} phát", 12f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleRight);
                Ui.Text(new Rect(r.x, r.y + 25f, r.width, 16f), $"{(t.armorTier > 0 ? $"Sau giáp {t.armorTier}" : "Phát cuối")}: {t.LastShotDamage:0.#}", 12f, t.LastShotBlocked ? Palette.ArmorBlue : Palette.UiGood, UiFont.Bold, TextAnchor.MiddleCenter);
                if (t.BurstShots > 1 && t.BurstSeconds > 0.05f)
                    Ui.Text(new Rect(r.x, r.y + 41f, r.width, 15f), $"{t.BurstDamage * (t.BurstShots - 1) / t.BurstShots / t.BurstSeconds:0} mỗi giây", 11.5f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
                Ui.Fill(new Rect(r.x + 6f, r.yMax - 6f, (r.width - 12f) * (t.IsAlive ? t.Health : 0f), 3f), Palette.DangerCoral, 1.5f);
            }
        }
    }
}
