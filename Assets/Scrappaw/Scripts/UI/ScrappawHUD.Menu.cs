using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The window behind [B] / [Tab]: bags, gunsmith, shop and the bunker's kitchen, workbench and quests.</summary>
    public partial class ScrappawHUD
    {
        private const float WinW = 1200f, WinH = 620f;

        private ItemStack _selected;       // stack picked in any of the grids
        private bool _editingSecondaryGun;
        private bool _settingsOpen;        // keys and volumes, on top of the window
        private float _scrollStash, _scrollQuests, _scrollOwnedGuns, _scrollShop;
        private int _shopFilter;

        // ---------------------------------------------------------------- frame shared with the map
        private static Rect WindowRect(float width) => new Rect((Ui.W - width) * 0.5f, Ui.H * 0.5f - 298f, width, WinH);

        private static void WindowFrame(Rect win, Glyph glyph, string title)
        {
            Ui.Panel(win, 16f);
            Ui.Stripes(new Rect(win.x + 16f, win.y + 2f, win.width - 32f, 5f), Ui.Fade(Palette.UiAccent, 0.55f));
            Ui.Glyph(new Rect(win.x + 16f, win.y + 17f, 28f, 28f), glyph, Palette.UiAccent);
            Ui.Text(new Rect(win.x + 52f, win.y + 13f, 420f, 36f), title, 22f, Palette.UiTextLight, UiFont.Title);
            Ui.Stitches(win.x + 16f, win.y + 57f, win.width - 32f, Ui.Fade(Palette.UiAccent, 0.45f));
        }

        private static bool CloseButton(Rect win, string key)
        {
            var r = new Rect(win.xMax - 92f, win.y + 15f, 78f, 34f);
            bool hit = Ui.Button(r, "Đóng", Glyph.None, UiButton.Quiet, true, 13f);
            float keyW = key.Length > 1 ? 36f : 22f;
            Ui.Keycap(new Rect(r.x - 6f - keyW, r.y + 6f, keyW, 22f), key);
            return hit;
        }

        /// <summary>Returns where the section's content starts.</summary>
        private static float SectionTitle(float x, float y, float w, Glyph glyph, string title, string right = null)
        {
            Ui.Glyph(new Rect(x, y + 2f, 18f, 18f), glyph, Palette.UiAccent);
            Ui.Text(new Rect(x + 25f, y, w - 25f, 22f), title, 15f, Palette.UiTextLight, UiFont.Title);
            if (right != null) Ui.Text(new Rect(x, y, w, 22f), right, 12.5f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            return y + 27f;
        }

        private void DrawMenu(PlayerController p, GameManager gm, InventorySystem inv)
        {
            Rect win = WindowRect(WinW);
            GUI.enabled = _unlockCard == null && !_settingsOpen;
            WindowFrame(win, gm.InBunker ? Glyph.House : Glyph.Backpack, gm.InBunker ? "CĂN CỨ" : "TRONG TRẬN");

            float x = win.x + 206f;
            x = TabButton(gm, 0, x, win.y + 14f, 108f, Glyph.Backpack, "Ba lô");
            x = TabButton(gm, 1, x, win.y + 14f, 122f, Glyph.Crosshair, "Độ súng");
            if (gm.InBunker) x = TabButton(gm, 2, x, win.y + 14f, 126f, Glyph.Storefront, "Cửa hàng");
            if (gm.InBunker) x = TabButton(gm, GameManager.WorkshopTab, x, win.y + 14f, 126f, Glyph.Wrench, "Nâng cấp");
            TabButton(gm, 3, x, win.y + 14f, gm.InBunker ? 174f : 134f, gm.InBunker ? Glyph.Pot : Glyph.Scroll, gm.InBunker ? "Bếp & nhiệm vụ" : "Nhiệm vụ");

            var gear = new Rect(win.xMax - 304f, win.y + 15f, 36f, 34f);
            if (Ui.Button(gear, null, Glyph.Gear, UiButton.Quiet, true, 15f)) _settingsOpen = true;
            if (Ui.Hover(gear)) Ui.TipText("Điều khiển và âm lượng");
            CashPill(new Rect(win.xMax - 262f, win.y + 15f, 116f, 34f), inv);
            if (CloseButton(win, "B")) gm.ToggleInventory(false);

            var body = new Rect(win.x + 14f, win.y + 68f, WinW - 28f, WinH - 82f);
            switch (gm.ActiveMenuTab)
            {
                case 1: DrawGunsmith(body, p, gm, inv); break;
                case 2 when gm.InBunker: DrawShop(body, p, inv); break;
                case 3: DrawBunkerLife(body, gm, inv); break;
                case GameManager.WorkshopTab when gm.InBunker: DrawWorkshop(body, inv); break;
                default: DrawBags(body, p, gm, inv); break;
            }
            GUI.enabled = true;
            if (_unlockCard != null) DrawUnlockCard(win, gm, p, inv);
            if (_settingsOpen) _settingsOpen = DrawSettingsCard(win);
        }

        private static float TabButton(GameManager gm, int tab, float x, float y, float w, Glyph glyph, string text)
        {
            if (Ui.Button(new Rect(x, y, w, 36f), text, glyph, gm.ActiveMenuTab == tab ? UiButton.Primary : UiButton.Quiet, true, 14f)) gm.ActiveMenuTab = tab;
            return x + w + 6f;
        }

        // ---------------------------------------------------------------- bags
        private void DrawBags(Rect body, PlayerController p, GameManager gm, InventorySystem inv)
        {
            var gear = new Rect(body.x, body.y, 250f, body.height);
            var bags = new Rect(gear.xMax + 10f, body.y, 386f, body.height - 112f);
            var store = new Rect(bags.xMax + 10f, body.y, body.xMax - bags.xMax - 10f, bags.height);
            Ui.Card(gear);
            Ui.Card(bags);
            Ui.Card(store);
            DrawGear(Ui.Inset(gear, 10f), p, gm, inv);

            // Backpack: six wide, up to five rows; the slots not sewn on yet stay shut
            float x = bags.x + 10f, y = SectionTitle(bags.x + 10f, bags.y + 9f, 366f, Glyph.Backpack, "Ba lô", $"{inv.backpack.Count}/{inv.backpackCapacity} ô  •  {inv.CurrentWeight:0.#}/{inv.EffectiveMaxWeight:0} kg");
            const float cell = 53f, step = 58f;
            for (int i = 0; i < 30; i++)
            {
                var r = new Rect(x + i % 6 * 62f, y + i / 6 * step, 56f, cell);
                if (i >= inv.backpack.Count) { Ui.EmptySlot(r, i >= inv.backpackCapacity); continue; }
                ItemStack st = inv.backpack[i];
                UiClick c = StackCell(r, st, inv, gm.InBunker ? "Nhấp đúp: cất vào kho" : "Nhấp đúp: giấu vào rùa", st.locked ? "Chuột phải: mở khóa ô" : "Chuột phải: khóa ô, không mất khi chết");
                if (c == UiClick.Right) { inv.ToggleLockSlot(i); break; }
                if (c == UiClick.Double) { if (gm.InBunker) inv.DepositStack(i); else inv.MoveBackpackToTurtle(i); break; }
            }

            y = SectionTitle(x, y + 5f * step + 4f, 366f, Glyph.Shield, "Rùa Mai Két", "Giữ nguyên khi chết, không nặng");
            for (int i = 0; i < 6; i++)
            {
                var r = new Rect(x + i * 62f, y, 56f, cell);
                if (i >= inv.turtleSafe.Count) { Ui.EmptySlot(r, i >= inv.turtleCapacity); continue; }
                UiClick c = StackCell(r, inv.turtleSafe[i], inv, "Nhấp đúp: lấy ra ba lô");
                if (c == UiClick.Double || c == UiClick.Right) { inv.MoveTurtleToBackpack(i); break; }
            }

            if (_charmsShown) DrawCharms(Ui.Inset(store, 10f), gm, inv);
            else if (gm.InBunker) DrawStash(Ui.Inset(store, 10f), inv);
            else DrawRaidFinds(Ui.Inset(store, 10f), inv);
            DrawSelected(new Rect(bags.x, bags.yMax + 10f, store.xMax - bags.x, 102f), gm, inv);
        }

        private UiClick StackCell(Rect r, ItemStack st, InventorySystem inv, params string[] hints)
        {
            UiClick c = Ui.Slot(r, st.def.id, st.count, ReferenceEquals(st, _selected), st);
            if (st.locked)
            {
                Ui.Border(r, Palette.UiPrimary, 2.5f, 8f);
                Ui.Fill(new Rect(r.x + 1f, r.y + 1f, 20f, 20f), Palette.UiPrimary, 6f);
                Ui.Glyph(new Rect(r.x + 4f, r.y + 4f, 14f, 14f), Glyph.Lock, Palette.UiTextLight);
            }
            if (inv.IsQuestWantedItem(st.def))
            {
                Ui.Glyph(new Rect(r.xMax - 20f, r.y + 1f, 19f, 19f), Glyph.Star, Palette.UiInk);
                Ui.Glyph(new Rect(r.xMax - 18f, r.y + 3f, 15f, 15f), Glyph.Star, Palette.UiAccent);
            }
            if (Ui.Hover(r)) Ui.Tip(st.def.id, hints);
            if (c == UiClick.Left) _selected = st;
            return c;
        }

        private static readonly (Glyph glyph, string name)[] StashSections =
        {
            (Glyph.Shield, "Trang bị"), (Glyph.Crosshair, "Đạn"), (Glyph.FirstAid, "Thuốc men"), (Glyph.ForkKnife, "Đồ ăn"),
            (Glyph.Wrench, "Vật liệu"), (Glyph.Sparkle, "Đồ giá trị"), (Glyph.Key, "Chìa khóa & đồ hiếm")
        };
        private StashGroup? _stashOnly; // null = every section

        /// <summary>The stash in sections, one for each kind of thing, and a button above for looking at only one of them.</summary>
        private void DrawStash(Rect r, InventorySystem inv)
        {
            const int perRow = 8;
            const float step = 61f, head = 25f, gap = 6f;
            float y = SectionTitle(r.x, r.y - 1f, r.width, Glyph.Package, "Kho căn cứ", $"{inv.bunkerStash.Count} ô đồ");
            var held = new int[StashSections.Length];
            foreach (ItemStack st in inv.bunkerStash) held[(int)InventorySystem.GroupOf(st.def)]++;

            float w = (r.width - 7f * 5f) / 8f;
            for (int i = -1; i < StashSections.Length; i++)
            {
                var b = new Rect(r.x + (i + 1) * (w + 5f), y, w, 30f);
                bool on = i < 0 ? _stashOnly == null : _stashOnly == (StashGroup)i;
                if (Ui.Button(b, i < 0 ? "Tất cả" : held[i].ToString(), i < 0 ? Glyph.None : StashSections[i].glyph, on ? UiButton.Primary : UiButton.Quiet, true, 12.5f))
                {
                    _stashOnly = i < 0 ? null : (StashGroup?)i;
                    _scrollStash = 0f;
                }
                if (Ui.Hover(b)) Ui.TipText(i < 0 ? "Xem tất cả các mục" : "Chỉ xem: " + StashSections[i].name);
            }
            y += 37f;

            bool Shown(int section) => _stashOnly == null ? held[section] > 0 : (int)_stashOnly == section;
            float tall = 0f;
            for (int i = 0; i < held.Length; i++)
                if (Shown(i)) tall += head + Mathf.Max(1, Mathf.CeilToInt(held[i] / (float)perRow)) * step + gap;

            var view = new Rect(r.x, y, r.width, r.yMax - y - 42f);
            _scrollStash = Ui.BeginScroll(view, _scrollStash, Mathf.Max(0f, tall - gap - 5f));
            float top = 0f;
            int first = 0, take = -1, amount = 0; // the stash is sorted, so every section is one stretch of it
            for (int i = 0; i < held.Length; first += held[i], i++)
            {
                if (!Shown(i)) continue;
                Ui.Glyph(new Rect(1f, top + 2f, 15f, 15f), StashSections[i].glyph, Palette.UiAccent);
                Ui.Text(new Rect(22f, top, 260f, 19f), StashSections[i].name, 13f, Palette.UiTextLight, UiFont.Bold);
                float line = 22f + Ui.TextWidth(StashSections[i].name, 13f, UiFont.Bold) + 10f;
                Ui.Fill(new Rect(line, top + 9f, perRow * 60.5f - 5.5f - line, 1.5f), Palette.UiLine);
                top += head;
                int rows = Mathf.Max(1, Mathf.CeilToInt(held[i] / (float)perRow));
                for (int k = 0; k < rows * perRow; k++)
                {
                    var cell = new Rect(k % perRow * 60.5f, top + k / perRow * step, 55f, 56f);
                    if (k >= held[i]) { Ui.EmptySlot(cell); continue; }
                    ItemStack st = inv.bunkerStash[first + k];
                    UiClick c = StackCell(cell, st, inv, "Nhấp đúp: lấy hết", "Chuột phải: lấy 1");
                    if (c == UiClick.Right || c == UiClick.Double) { take = first + k; amount = c == UiClick.Right ? 1 : st.count; }
                }
                top += rows * step + gap;
            }
            Ui.EndScroll();
            if (take >= 0) inv.WithdrawFromStash(take, amount);
            float half = (r.width - 8f) * 0.5f;
            if (Ui.Button(new Rect(r.x, r.yMax - 34f, half, 34f), "Cất hết ba lô vào kho", Glyph.Package, UiButton.Primary)) inv.DepositEverythingToStash();
            if (Ui.Button(new Rect(r.x + half + 8f, r.yMax - 34f, half, 34f), "Bán hết đồ giá trị", Glyph.Scales)) inv.SellValuables();
        }

        private void DrawRaidFinds(Rect r, InventorySystem inv)
        {
            float y = SectionTitle(r.x, r.y - 1f, r.width, Glyph.Sparkle, "Nhặt được trận này", $"{inv.RaidFindCount} món  •  ≈ {inv.RaidFindValue} xu");
            var view = new Rect(r.x, y, r.width, r.yMax - y);
            if (inv.raidFinds.Count == 0)
            {
                Ui.Glyph(new Rect(view.center.x - 24f, view.center.y - 50f, 48f, 48f), Glyph.Hand, Palette.UiLine);
                Ui.Text(new Rect(view.x, view.center.y + 4f, view.width, 22f), "Chưa nhặt được gì", 15f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
                Ui.Text(new Rect(view.x, view.center.y + 26f, view.width, 20f), "Đứng cạnh hòm hoặc đồ phát sáng rồi bấm E", 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleCenter);
                return;
            }
            _scrollStash = Ui.BeginScroll(view, _scrollStash, Mathf.CeilToInt(inv.raidFinds.Count / 8f) * 61f - 5f);
            for (int i = 0; i < inv.raidFinds.Count; i++)
            {
                ItemStack st = inv.raidFinds[i];
                Ui.Slot(new Rect(i % 8 * 60.5f, i / 8 * 61f, 55f, 56f), st.def.id, st.count, false, st);
            }
            Ui.EndScroll();
        }

        /// <summary>Bar under the grids: the chosen stack with its facts and everything that can be done with it.</summary>
        private void DrawSelected(Rect r, GameManager gm, InventorySystem inv)
        {
            Ui.Card(r);
            int bag = -1, turtle = -1, stash = -1;
            if (_selected != null)
            {
                bag = inv.backpack.IndexOf(_selected);
                turtle = inv.turtleSafe.IndexOf(_selected);
                stash = gm.InBunker ? inv.bunkerStash.IndexOf(_selected) : -1;
            }
            if (bag < 0 && turtle < 0 && stash < 0)
            {
                _selected = null;
                Ui.Glyph(new Rect(r.x + 24f, r.center.y - 17f, 34f, 34f), Glyph.MouseLeft, Palette.UiLine);
                Ui.Text(new Rect(r.x + 74f, r.y, r.width - 90f, r.height), "Bấm vào một món để xem và chọn việc cần làm với nó. Rê chuột lên hình để xem nhanh tên và thông số.", 13.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleLeft, true);
                return;
            }

            ItemInfo info = ItemInfo.Of(_selected.def.id);
            Ui.Badge(new Rect(r.x + 11f, r.y + 11f, 80f, 80f), _selected.def.id);
            float x = r.x + 104f;
            Ui.FitText(new Rect(x, r.y + 9f, 330f, 24f), $"{info.name}{(_selected.count > 1 ? $"  ×{_selected.count}" : "")}", 18f, Color.Lerp(info.color, Palette.UiTextLight, 0.35f), UiFont.Title);
            Ui.Text(new Rect(x, r.y + 33f, 330f, 16f), info.kind, 12f, Palette.UiTextMuted);
            float lx = x, ly = r.y + 54f;
            foreach (var line in info.lines)
            {
                float w = Ui.TextWidth(line.text, 12.5f) + 34f;
                if (lx > x && lx + w > x + 350f) { lx = x; ly += 20f; }
                Ui.Glyph(new Rect(lx, ly + 2f, 15f, 15f), line.glyph, Palette.UiAccent);
                Ui.Text(new Rect(lx + 20f, ly, w, 19f), line.text, 12.5f, Palette.UiTextLight);
                lx += w;
            }

            Ui.Icon(new Rect(x + 356f, r.y + 11f, 22f, 22f), "ui_cash");
            Ui.Text(new Rect(x + 382f, r.y + 10f, 70f, 24f), _selected.TotalValue.ToString(), 16f, Palette.UiAccent, UiFont.Title);

            const float bw = 158f, bh = 38f;
            float bx = r.xMax - 11f - bw, by = r.y + 11f;
            if (gm.InBunker && turtle < 0 && _selected.def.category == ItemCategory.Valuable && SellButtons(new Rect(bag < 0 && _selected.count == 1 ? bx : bx - bw - 8f, by + bh + 5f, bw, bh), _selected, inv)) return;
            if (bag >= 0)
            {
                bool room = inv.FitsInTurtle(_selected);
                if (gm.InBunker && Ui.Button(new Rect(bx, by, bw, bh), "Cất vào kho", Glyph.Package, UiButton.Primary)) inv.DepositStack(bag);
                else if (Ui.Button(gm.InBunker ? new Rect(bx - bw - 8f, by, bw, bh) : new Rect(bx, by, bw, bh), "Giấu vào rùa", Glyph.Shield, gm.InBunker ? UiButton.Normal : UiButton.Primary, room)) inv.MoveBackpackToTurtle(bag);
                else if (!gm.InBunker && Ui.Button(new Rect(bx - bw - 8f, by, bw, bh), _selected.count > 1 ? "Vứt hết" : "Vứt", Glyph.Trash, UiButton.Normal, !_selected.locked)) inv.DropStack(bag, _selected.count);
                else if (!gm.InBunker && _selected.count > 1 && Ui.Button(new Rect(bx - bw - 8f, by + bh + 5f, bw, bh), "Vứt 1", Glyph.Trash, UiButton.Normal, !_selected.locked)) inv.DropStack(bag, 1);
                else if (Ui.Button(new Rect(bx, by + bh + 5f, bw, bh), _selected.locked ? "Mở khóa ô" : "Khóa ô", _selected.locked ? Glyph.LockOpen : Glyph.Lock)) inv.ToggleLockSlot(bag);
            }
            else if (turtle >= 0)
            {
                if (Ui.Button(new Rect(bx, by, bw, bh), "Lấy ra ba lô", Glyph.Backpack, UiButton.Primary)) inv.MoveTurtleToBackpack(turtle);
            }
            else if (Ui.Button(new Rect(bx, by, bw, bh), "Lấy hết", Glyph.Backpack, UiButton.Primary)) inv.WithdrawFromStash(stash, _selected.count);
            else if (_selected.count > 1 && Ui.Button(new Rect(bx, by + bh + 5f, bw, bh), "Lấy 1", Glyph.Hand)) inv.WithdrawFromStash(stash, 1);
        }

        /// <summary>Sells the chosen valuables, one or all of them. True when something was sold.</summary>
        private static bool SellButtons(Rect r, ItemStack stack, InventorySystem inv)
        {
            bool sold = false;
            if (stack.count == 1) sold = Ui.Button(r, $"Bán: {stack.def.value}", Glyph.Scales, UiButton.Normal, !stack.locked, 13f, "ui_cash") && inv.SellStack(stack, 1);
            else
            {
                float half = (r.width - 6f) * 0.5f;
                if (Ui.Button(new Rect(r.x, r.y, half, r.height), "Bán 1", Glyph.Scales, UiButton.Normal, !stack.locked, 12.5f)) sold = inv.SellStack(stack, 1);
                else if (Ui.Button(new Rect(r.x + half + 6f, r.y, half, r.height), "Bán hết", Glyph.None, UiButton.Normal, !stack.locked, 12.5f)) sold = inv.SellStack(stack, stack.count);
            }
            if (Ui.Hover(r))
            {
                if (stack.locked) Ui.TipText("Ô đang khóa! Mở khóa trước khi bán.");
                else if (inv.ReservedCount(stack.def.id) > 0) Ui.TipText("Món này còn cần cho công trình, vẫn có thể bán lẻ.");
            }
            return sold;
        }

        /// <summary>What the cat wears and holds, saved keys, and the way out.</summary>
        private void DrawGear(Rect r, PlayerController p, GameManager gm, InventorySystem inv)
        {
            float y = SectionTitle(r.x, r.y - 1f, r.width, Glyph.Paw, "Trang bị");
            if (Ui.Slot(new Rect(r.x, y, r.width, 66f), p.primaryGun.id) == UiClick.Left) { _editingSecondaryGun = false; gm.ActiveMenuTab = 1; }
            GearKey(new Rect(r.x, y, r.width, 66f), "1", $"{p.primaryAmmo}/{p.EffectiveMagSize(p.primaryGun, p.primaryMods)}  +{p.ReserveAmmo(p.primaryGun)}");
            y += 71f;
            if (Ui.Slot(new Rect(r.x, y, r.width, 66f), p.secondaryGun.id) == UiClick.Left) { _editingSecondaryGun = true; gm.ActiveMenuTab = 1; }
            GearKey(new Rect(r.x, y, r.width, 66f), "2", $"{p.secondaryAmmo}/{p.EffectiveMagSize(p.secondaryGun, p.secondaryMods)}  +{p.ReserveAmmo(p.secondaryGun)}");
            y += 71f;

            float third = (r.width - 10f) / 3f;
            var c = new Rect(r.x, y, third * 1.5f + 2.5f, 66f);
            Ui.Slot(c, p.equippedMelee.id);
            GearKey(c, "3", null);
            c.x = c.xMax + 5f;
            if (p.equippedArmor != null)
            {
                Ui.Slot(c, p.equippedArmor.id);
                GearKey(c, null, p.equippedArmor.maxArmorPoints > 0f ? $"{p.armorPoints:0}/{p.equippedArmor.maxArmorPoints:0}" : null);
            }
            else Ui.EmptySlot(c);
            y += 71f;
            for (int i = 0; i < 3; i++)
            {
                c = new Rect(r.x + i * (third + 5f), y, third, 66f);
                if (p.throwSlots[i] == null) { Ui.EmptySlot(c); continue; }
                Ui.Slot(c, p.throwSlots[i].id);
                GearKey(c, (i + 4).ToString(), p.throwCounts[i].ToString());
            }

            SectionTitle(r.xMax - 97f, y + 75f, 97f, Glyph.Ghost, "Bùa");
            y = SectionTitle(r.x, y + 75f, r.width - 100f, Glyph.Key, "Chìa đã lưu");
            WornCharms(new Rect(r.xMax - 97f, y, 97f, 46f), inv);
            float kx = r.x;
            foreach (var def in ItemCatalog.All.Values)
            {
                if (!def.isKey || !inv.IsKeyRegistered(def.keyDoorId)) continue;
                Ui.Badge(new Rect(kx, y, 36f, 36f), def.id);
                kx += 41f;
            }
            if (kx == r.x) Ui.Text(new Rect(r.x, y, 120f, 30f), "Chưa có chìa nào", 12.5f, Palette.UiTextMuted);

            if (gm.InBunker) DrawSaveAndDeploy(r, gm);
            else
            {
                Ui.Text(new Rect(r.x, r.yMax - 92f, r.width, 20f), "Đường về Căn cứ lượt này", 13f, Palette.UiTextLight, UiFont.Bold);
                float step = Mathf.Min(58f, (r.width + 5f) / Mathf.Max(1, _cachedExtracts.Length));
                for (int i = 0; i < _cachedExtracts.Length; i++)
                    if (_cachedExtracts[i] != null) ExtractPill(new Rect(r.x + i * step, r.yMax - 68f, step - 5f, 26f), _cachedExtracts[i], 14f);
                bool blocked = ExtractZone.DrainRouteBlocked;
                if (blocked) Ui.FitText(new Rect(r.x, r.yMax - 40f, r.width, 15f), ExtractZone.DrainBlockedText, 11.5f, Palette.UiBad, UiFont.Bold);
                Ui.Text(new Rect(r.x, r.yMax - (blocked ? 25f : 38f), r.width, blocked ? 31f : 38f), "Xem chỗ rút trên bản đồ [M]. Thoát game lúc này tính như gục ngã!", 11.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperLeft, true);
            }
        }

        private static void GearKey(Rect r, string key, string amount)
        {
            if (key != null) Ui.Keycap(new Rect(r.x + 5f, r.y + 5f, 17f, 17f), key);
            if (amount != null) Ui.Outlined(new Rect(r.x, r.yMax - 22f, r.width - 7f, 20f), amount, 14f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
        }

        private void DrawSaveAndDeploy(Rect r, GameManager gm)
        {
            if (Ui.Button(new Rect(r.x, r.yMax - 48f, r.width, 48f), "XUẤT KÍCH", Glyph.Play, UiButton.Primary, true, 18f)) gm.OpenDeploy();
            float y = r.yMax - 82f;
            bool saved = SaveSystem.LastSavedAt.HasValue;
            Ui.Glyph(new Rect(r.x, y + 6f, 16f, 16f), saved ? Glyph.Save : Glyph.Warning, saved ? Palette.UiGood : Palette.UiBad);
            Ui.Text(new Rect(r.x + 22f, y, 110f, 28f), saved ? $"Đã lưu {SaveSystem.LastSavedAt.Value:HH:mm}" : "Chưa lưu được!", 12f, Palette.UiTextMuted);
            if (Ui.Button(new Rect(r.xMax - 124f, y, 124f, 28f), "Màn hình chính", Glyph.Exit, UiButton.Quiet, true, 11.5f)) gm.BackToTitle();
        }

        // ---------------------------------------------------------------- gunsmith
        private static readonly AttachmentSlot[] ModSlots = { AttachmentSlot.Muzzle, AttachmentSlot.Optic, AttachmentSlot.Underbarrel, AttachmentSlot.Magazine, AttachmentSlot.AmmoType };

        private void DrawGunsmith(Rect body, PlayerController p, GameManager gm, InventorySystem inv)
        {
            GunDef gun = _editingSecondaryGun ? p.secondaryGun : p.primaryGun;
            GunModState mods = _editingSecondaryGun ? p.secondaryMods : p.primaryMods;
            var left = new Rect(body.x, body.y, 372f, body.height);
            var right = new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height);
            Ui.Card(left);
            Ui.Card(right);

            // Right side first: the part under the mouse is previewed in the bars on the left
            AttachmentDef preview = null;
            const float rowH = 77f;
            float labelW = 104f, cellW = (right.width - 20f - labelW - 12f) / 3f, y = right.y + 9f;
            foreach (AttachmentSlot slot in ModSlots)
            {
                AttachmentDef fitted = mods.GetSlot(slot);
                Ui.Text(new Rect(right.x + 12f, y, labelW, rowH - 7f), ItemInfo.SlotName(slot), 13.5f, Palette.UiTextLight, UiFont.Bold);
                int col = 0;
                foreach (var a in ArsenalCatalog.Attachments)
                {
                    if (a.slot != slot) continue;
                    bool owned = inv.unlockedAttachments.Contains(a.id), on = fitted != null && fitted.id == a.id;
                    var r = new Rect(right.x + 10f + labelW + col++ * (cellW + 6f), y, cellW, rowH - 7f);
                    if (!owned && !gm.InBunker) { Ui.EmptySlot(r, true); continue; } // the shop is closed in the streets
                    if (Ui.Hover(r)) preview = a;
                    if (PartCell(r, a, on, owned, inv.cash) && !on && inv.BuyOrEquipAttachment(a, mods))
                    {
                        p.primaryAmmo = Mathf.Min(p.primaryAmmo, p.EffectiveMagSize(p.primaryGun, p.primaryMods));
                        p.secondaryAmmo = Mathf.Min(p.secondaryAmmo, p.EffectiveMagSize(p.secondaryGun, p.secondaryMods));
                    }
                }
                y += rowH;
            }
            DrawOwnedGuns(new Rect(right.x + 10f, y + 3f, right.width - 20f, right.yMax - y - 13f), p, inv);

            float half = (left.width - 26f) * 0.5f;
            GunPick(new Rect(left.x + 10f, left.y + 10f, half, 66f), p.primaryGun.id, "1", !_editingSecondaryGun, false);
            GunPick(new Rect(left.x + 16f + half, left.y + 10f, half, 66f), p.secondaryGun.id, "2", _editingSecondaryGun, true);
            var show = new Rect(left.x + 10f, left.y + 84f, left.width - 20f, 158f);
            Ui.Fill(show, Palette.UiInk, 10f);
            Ui.Glow(new Rect(show.x + 40f, show.y - 20f, show.width - 80f, show.height + 40f), Ui.Fade(ItemInfo.Of(gun.id).color, 0.30f));
            Ui.Icon(Ui.Inset(show, 8f), gun.id);
            if (Ui.Hover(show)) Ui.Tip(gun.id);
            int n = 0;
            foreach (AttachmentSlot slot in ModSlots)
            {
                AttachmentDef a = mods.GetSlot(slot);
                if (a != null) Ui.Badge(new Rect(show.x + 6f + n * 37f, show.yMax - 40f, 34f, 34f), a.id);
                n++;
            }
            DrawGunStats(new Rect(left.x + 12f, show.yMax + 10f, left.width - 24f, left.yMax - show.yMax - 20f), p, gun, mods, preview);
        }

        private void GunPick(Rect r, string id, string key, bool on, bool secondary)
        {
            if (Ui.Slot(r, id, 1, on) == UiClick.Left) _editingSecondaryGun = secondary;
            Ui.Keycap(new Rect(r.x + 5f, r.y + 5f, 17f, 17f), key);
        }

        private static bool PartCell(Rect r, AttachmentDef a, bool on, bool owned, int cash)
        {
            bool hover = Ui.Hover(r);
            Ui.Fill(r, on ? Color.Lerp(Palette.UiSlot, Palette.UiPrimary, 0.45f) : hover ? Color.Lerp(Palette.UiSlot, Palette.UiTextLight, 0.1f) : Palette.UiSlot, 8f);
            Ui.Border(r, on ? Palette.UiAccent : Ui.Fade(Palette.UiLine, 0.9f), on ? 2f : 1f, 8f);
            Ui.Icon(new Rect(r.x + 4f, r.y + 5f, 60f, 60f), a.id, owned ? 1f : 0.75f);
            Ui.Text(new Rect(r.x + 68f, r.y + 3f, r.width - 74f, 42f), a.summary, 11f, Palette.UiTextLight, UiFont.Text, TextAnchor.MiddleLeft, true);
            var foot = new Rect(r.x + 68f, r.yMax - 24f, r.width - 74f, 20f);
            if (owned)
            {
                Ui.Glyph(new Rect(foot.x, foot.y + 2f, 16f, 16f), on ? Glyph.Check : Glyph.Plus, on ? Palette.UiGood : Palette.UiTextMuted);
                Ui.Text(new Rect(foot.x + 21f, foot.y, 90f, 20f), on ? "Đang gắn" : "Gắn vào", 12f, on ? Palette.UiGood : Palette.UiTextMuted, UiFont.Bold);
            }
            else Price(foot, a.price, cash, TextAnchor.MiddleLeft);
            if (hover) Ui.Tip(a.id);
            return Ui.Click(r) == UiClick.Left;
        }

        private static void Price(Rect r, int price, int cash, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            string text = price.ToString();
            float w = Ui.TextWidth(text, 14f, UiFont.Title) + 22f;
            float x = anchor == TextAnchor.MiddleCenter ? r.center.x - w * 0.5f : r.x;
            Ui.Icon(new Rect(x, r.center.y - 9f, 18f, 18f), "ui_cash");
            Ui.Text(new Rect(x + 22f, r.y, w, r.height), text, 14f, cash >= price ? Palette.UiAccent : Palette.UiBad, UiFont.Title);
        }

        private void DrawOwnedGuns(Rect r, PlayerController p, InventorySystem inv)
        {
            float y = SectionTitle(r.x, r.y, r.width, Glyph.Repeat, $"Đổi súng {(_editingSecondaryGun ? "phụ" : "chính")}", "Các khẩu bạn đang có");
            var guns = new List<GunDef>();
            foreach (var g in ArsenalCatalog.Guns)
                if (inv.unlockedWeapons.Contains(g.id) && g.id != p.primaryGun.id && g.id != p.secondaryGun.id) guns.Add(g);
            var view = new Rect(r.x, y, r.width, r.yMax - y);
            if (guns.Count == 0)
            {
                Ui.Text(view, "Chưa có khẩu nào khác. Mua ở Cửa hàng trong Căn cứ hoặc tìm trong hòm vũ khí.", 13f, Palette.UiTextMuted);
                return;
            }
            const int columns = 6;
            float w = (r.width - 10f) / columns;
            _scrollOwnedGuns = Ui.BeginScroll(view, _scrollOwnedGuns, Mathf.CeilToInt(guns.Count / (float)columns) * 58f);
            for (int i = 0; i < guns.Count; i++)
                if (Ui.Slot(new Rect(i % columns * w, i / columns * 58f, w - 6f, 53f), guns[i].id) == UiClick.Left) { inv.BuyOrEquipGun(guns[i], !_editingSecondaryGun); break; }
            Ui.EndScroll();
        }

        private static void DrawGunStats(Rect r, PlayerController p, GunDef gun, GunModState now, AttachmentDef preview)
        {
            var next = new GunModState { muzzle = now.muzzle, optic = now.optic, underbarrel = now.underbarrel, magazine = now.magazine, ammo = now.ammo };
            next.SetSlot(preview);
            float step = r.height / 8f, y = r.y, quick = 1f - InventorySystem.Skill(SkillId.Reload);
            Stat(r, ref y, step, Glyph.Target, "Sát thương", gun.damage * now.DamageMult * gun.pellets, gun.damage * next.DamageMult * gun.pellets, 190f, "0", true);
            Stat(r, ref y, step, Glyph.Shield, "Xuyên giáp", Mathf.Clamp(gun.armorPen + now.ArmorPenBonus, 0, 5), Mathf.Clamp(gun.armorPen + next.ArmorPenBonus, 0, 5), 5f, "0", true);
            Stat(r, ref y, step, Glyph.Gauge, "Tốc độ bắn", gun.rpm, gun.rpm, 1000f, "0", true);
            Stat(r, ref y, step, Glyph.Repeat, "Độ giật", gun.recoilKick * now.RecoilMult, gun.recoilKick * next.RecoilMult, 3.2f, "0.00", false);
            Stat(r, ref y, step, Glyph.Package, "Băng đạn", p.EffectiveMagSize(gun, now), p.EffectiveMagSize(gun, next), 100f, "0", true);
            Stat(r, ref y, step, Glyph.Timer, "Thay đạn (giây)", gun.FullReloadWith(now) * quick, gun.FullReloadWith(next) * quick, 5f, "0.0", false);
            Stat(r, ref y, step, Glyph.Ruler, "Tầm bắn (m)", gun.range * now.RangeMult, gun.range * next.RangeMult, 80f, "0", true);
            Stat(r, ref y, step, Glyph.Speaker, "Tiếng ồn (m)", gun.NoiseWith(now), gun.NoiseWith(next), 62f, "0", false);
        }

        private static void Stat(Rect r, ref float y, float step, Glyph glyph, string name, float now, float next, float max, string format, bool moreIsBetter)
        {
            bool changed = Mathf.Abs(now - next) > 0.001f, better = next > now == moreIsBetter;
            Color tint = !changed ? Palette.UiTextLight : better ? Palette.UiGood : Palette.UiBad;
            Ui.Glyph(new Rect(r.x, y + step * 0.5f - 8f, 16f, 16f), glyph, Palette.UiAccent);
            Ui.Text(new Rect(r.x + 23f, y, 116f, step), name, 12.5f, Palette.UiTextMuted);
            var bar = new Rect(r.x + 140f, y + step * 0.5f - 5f, r.width - 140f - 88f, 10f);
            float low = Mathf.Min(now, next) / max, high = Mathf.Max(now, next) / max;
            Ui.Bar(bar, high, changed ? tint : Palette.WallCream);
            if (changed) Ui.Fill(new Rect(bar.x + 1.5f, bar.y + 1.5f, (bar.width - 3f) * Mathf.Clamp01(low), 7f), Palette.WallCream, 3f);
            Ui.Text(new Rect(bar.xMax, y, 88f, step), changed ? $"{now.ToString(format)} → {next.ToString(format)}" : now.ToString(format), 13f, tint, UiFont.Bold, TextAnchor.MiddleRight);
            y += step;
        }

        // ---------------------------------------------------------------- shop
        private static readonly (string name, WeaponCategory[] kinds)[] ShopFilters =
        {
            ("Tất cả", null),
            ("Ngắn", new[] { WeaponCategory.Pistol }),
            ("Tiểu liên", new[] { WeaponCategory.SMG }),
            ("Hoa cải", new[] { WeaponCategory.Shotgun }),
            ("Trường", new[] { WeaponCategory.AR, WeaponCategory.DMR }),
            ("Bắn tỉa", new[] { WeaponCategory.Sniper }),
            ("Hạng nặng", new[] { WeaponCategory.LMG, WeaponCategory.Special })
        };

        private void DrawShop(Rect body, PlayerController p, InventorySystem inv)
        {
            var guns = new Rect(body.x, body.y, 604f, body.height);
            var mid = new Rect(guns.xMax + 10f, body.y, 274f, body.height);
            var end = new Rect(mid.xMax + 10f, body.y, body.xMax - mid.xMax - 10f, body.height);
            Ui.Card(guns);
            Ui.Card(mid);
            Ui.Card(end);

            float y = SectionTitle(guns.x + 12f, guns.y + 9f, guns.width - 24f, Glyph.Crosshair, "Súng & Đạn", "Bấm 1 hoặc 2 để cầm làm súng chính / phụ");
            float chip = (guns.width - 20f - 6f * 4f) / ShopFilters.Length;
            for (int i = 0; i < ShopFilters.Length; i++)
                if (Ui.Button(new Rect(guns.x + 10f + i * (chip + 4f), y, chip, 26f), ShopFilters[i].name, Glyph.None, i == _shopFilter ? UiButton.Primary : UiButton.Quiet, true, 12f)) { _shopFilter = i; _scrollShop = 0f; }
            y += 32f;

            const float shelfH = 88f, h = 106f;
            var shown = new List<GunDef>();
            foreach (var g in ArsenalCatalog.Guns)
                if (ShopFilters[_shopFilter].kinds == null || System.Array.IndexOf(ShopFilters[_shopFilter].kinds, g.category) >= 0) shown.Add(g);
            var view = new Rect(guns.x + 10f, y, guns.width - 20f, guns.yMax - 10f - shelfH - 8f - y);
            float w = (view.width - 12f - 18f) / 4f;
            _scrollShop = Ui.BeginScroll(view, _scrollShop, Mathf.CeilToInt(shown.Count / 4f) * (h + 6f) - 6f);
            for (int i = 0; i < shown.Count; i++)
                ShopGun(new Rect(i % 4 * (w + 6f), i / 4 * (h + 6f), w, h), shown[i], p, inv);
            Ui.EndScroll();

            // Rounds have a shelf of their own under the guns
            var shelf = new Rect(guns.x + 10f, guns.yMax - 10f - shelfH, guns.width - 20f, shelfH);
            int kinds = ItemCatalog.AmmoIds.Length;
            float pw = (shelf.width - (kinds - 1) * 5f) / kinds;
            for (int i = 0; i < kinds; i++)
            {
                ItemDef rounds = ItemCatalog.Get(ItemCatalog.AmmoIds[i]);
                var r = new Rect(shelf.x + i * (pw + 5f), shelf.y, pw, shelfH);
                bool stocked = !rounds.scarce || inv.ScarceLeft(rounds) > 0;
                if (WareCell(r, rounds.id, false, false, rounds.BundlePrice, inv.cash, "")) inv.BuyAmmo(rounds);
                bool fits = p.primaryGun.AmmoId == rounds.id || p.secondaryGun.AmmoId == rounds.id;
                Ui.Outlined(new Rect(r.x + 6f, r.y + 4f, pw, 18f), $"+{rounds.bundle}", 13f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleLeft);
                if (rounds.scarce) Ui.Outlined(new Rect(r.x + 6f, r.yMax - 46f, r.width, 18f), stocked ? $"còn {inv.ScarceLeft(rounds)}" : "hết", 12f, stocked ? Palette.UiAccent : Palette.UiBad, UiFont.Bold, TextAnchor.MiddleLeft);
                if (fits) Ui.Border(r, Palette.UiAccent, 2f, 8f);
                int have = inv.CountTotal(rounds.id);
                Ui.Outlined(new Rect(r.x, r.yMax - 46f, r.width - 6f, 18f), have.ToString(), 14f, have > 0 ? Palette.UiGood : Palette.UiBad, UiFont.Title, TextAnchor.MiddleRight);
            }

            // Melee and armour
            y = SectionTitle(mid.x + 12f, mid.y + 9f, mid.width - 24f, Glyph.Sword, "Cận chiến");
            float cw = (mid.width - 20f - 12f) / 3f;
            const float ch = 87f;
            for (int i = 0; i < ArsenalCatalog.Melees.Count; i++)
            {
                MeleeDef m = ArsenalCatalog.Melees[i];
                var r = new Rect(mid.x + 10f + i % 3 * (cw + 6f), y + i / 3 * (ch + 6f), cw, ch);
                if (WareCell(r, m.id, p.equippedMelee.id == m.id, inv.unlockedWeapons.Contains(m.id), m.price, inv.cash, "Cầm")) inv.BuyOrEquipMelee(m);
            }
            y = SectionTitle(mid.x + 12f, y + 3f * (ch + 6f) + 6f, mid.width - 24f, Glyph.Shield, "Áo giáp");
            float aw = (mid.width - 20f - 6f) / 2f, ah = (mid.yMax - 10f - y - 6f) / 2f;
            for (int i = 0; i < ItemCatalog.Armors.Count; i++)
            {
                ArmorDef a = ItemCatalog.Armors[i];
                var r = new Rect(mid.x + 10f + i % 2 * (aw + 6f), y + i / 2 * (ah + 6f), aw, ah);
                if (WareCell(r, a.id, p.equippedArmor != null && p.equippedArmor.id == a.id, inv.unlockedArmors.Contains(a.id), a.price, inv.cash, "Mặc")) inv.BuyOrEquipArmor(a);
            }

            // Throwables and the backpack
            y = SectionTitle(end.x + 12f, end.y + 9f, end.width - 24f, Glyph.Bomb, "Đồ ném", "đổi ô 6");
            for (int i = 0; i < ArsenalCatalog.Throwables.Count; i++)
            {
                ThrowableDef t = ArsenalCatalog.Throwables[i];
                var r = new Rect(end.x + 10f + i % 3 * (cw + 6f), y + i / 3 * (ch + 6f), cw, ch);
                if (!WareCell(r, t.id, p.throwSlots[2] != null && p.throwSlots[2].id == t.id, true, 0, inv.cash, "Chọn")) continue;
                p.throwSlots[2] = t;
                p.selectedThrowIndex = 2;
            }
            y += 3f * (ch + 6f) + 2f;
            if (Ui.Button(new Rect(end.x + 10f, y, end.width - 20f, 36f), $"Nạp đầy cả 3 ô: {inv.GrenadeRefillCost}", Glyph.Repeat, UiButton.Normal, inv.cash >= inv.GrenadeRefillCost, 13f, "ui_cash")) inv.CraftGrenadeRefill();

            y = SectionTitle(end.x + 12f, y + 46f, end.width - 24f, Glyph.Backpack, "May ba lô to hơn");
            Ui.Icon(new Rect(end.x + 10f, y - 2f, 66f, 66f), "ui_backpack");
            bool top = inv.backpackLevel >= InventorySystem.MaxBackpackLevel;
            Ui.Text(new Rect(end.x + 86f, y, 170f, 30f), top ? $"{inv.backpackCapacity} ô" : $"{inv.backpackCapacity} → {Mathf.Min(30, inv.backpackCapacity + 7)} ô", 20f, Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(end.x + 86f, y + 30f, 170f, 20f), top ? "Đã to nhất" : $"Cấp {inv.backpackLevel}/{InventorySystem.MaxBackpackLevel}", 12.5f, Palette.UiTextMuted);
            if (!top && Ui.Button(new Rect(end.x + 10f, end.yMax - 48f, end.width - 20f, 38f), "May ở tab Nâng cấp", Glyph.Wrench, UiButton.Normal, true, 14f)) GameManager.Instance.ActiveMenuTab = GameManager.WorkshopTab;
        }

        private void ShopGun(Rect r, GunDef g, PlayerController p, InventorySystem inv)
        {
            bool owned = inv.unlockedWeapons.Contains(g.id), first = p.primaryGun.id == g.id, second = p.secondaryGun.id == g.id;
            Color c = ItemInfo.Of(g.id).color;
            Ui.Fill(r, !owned && Ui.Hover(r) ? Color.Lerp(Palette.UiSlot, Palette.UiTextLight, 0.12f) : Palette.UiSlot, 8f);
            Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(c, 0.28f), 6f, fromBottom: true);
            Ui.Border(r, first || second ? Palette.UiAccent : Ui.Fade(c, 0.6f), first || second ? 2.5f : 1.5f, 8f);
            GunUnlock unlock = GunUnlockCatalog.For(g.id);
            bool sealedOff = !owned && !inv.gunUnlocks.Ready(g.id);
            var pic = new Rect(r.x + 6f, r.y + 4f, r.width - 12f, r.height - 38f);
            if (sealedOff) MysteryGun(pic, g.id);
            else Ui.Icon(pic, g.id, owned ? 1f : 0.8f);
            if (unlock != null) DrawStars(r.xMax - 6f, r.y + 5f, unlock.stars);
            for (int i = 0; i < g.tier; i++) Ui.Fill(new Rect(r.x + 8f + i * 9f, r.y + 8f, 6f, 6f), c, 3f);
            if (Ui.Hover(r)) Ui.Tip(g.id);
            var foot = new Rect(r.x + 5f, r.yMax - 32f, r.width - 10f, 27f);
            if (!owned && unlock != null && (sealedOff || unlock.stars > 1))
            {
                Ui.Fill(foot, Ui.Fade(Palette.UiInk, 0.75f), 6f);
                if (sealedOff)
                {
                    Ui.Glyph(new Rect(foot.x + 6f, foot.y + 6f, 15f, 15f), Glyph.Lock, Palette.UiTextMuted);
                    Ui.Bar(new Rect(foot.x + 26f, foot.y + 9f, foot.width - 76f, 9f), inv.gunUnlocks.Share(unlock), Palette.UiAccent);
                    Ui.Text(new Rect(foot.xMax - 48f, foot.y, 43f, 27f), inv.gunUnlocks.ShortProgress(unlock), 13f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
                }
                else Ui.Text(foot, "Ráp ở bàn của Tí", 12.5f, Palette.UiAccent, UiFont.Bold, TextAnchor.MiddleCenter);
                if (Ui.Click(r) == UiClick.Left) _unlockCard = g.id;
                return;
            }
            if (!owned)
            {
                Ui.Fill(foot, Ui.Fade(Palette.UiInk, 0.75f), 6f);
                Price(foot, g.price, inv.cash);
                if (Ui.Click(r) == UiClick.Left) inv.BuyOrEquipGun(g, true);
                return;
            }
            float half = (foot.width - 5f) * 0.5f;
            if (Ui.Button(new Rect(foot.x, foot.y, half, 27f), "1", first ? Glyph.Check : Glyph.None, first ? UiButton.Primary : UiButton.Quiet, true, 14f) && !first) inv.BuyOrEquipGun(g, true);
            if (Ui.Button(new Rect(foot.x + half + 5f, foot.y, half, 27f), "2", second ? Glyph.Check : Glyph.None, second ? UiButton.Primary : UiButton.Quiet, true, 14f) && !second) inv.BuyOrEquipGun(g, false);
        }

        /// <summary>Goods with one action: buy, or put on when owned. True when it was pressed and is not in use yet.</summary>
        private static bool WareCell(Rect r, string id, bool on, bool owned, int price, int cash, string verb)
        {
            bool hover = Ui.Hover(r);
            Color c = ItemInfo.Of(id).color;
            Ui.Fill(r, hover ? Color.Lerp(Palette.UiSlot, Palette.UiTextLight, 0.12f) : Palette.UiSlot, 8f);
            Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(c, 0.28f), 6f, fromBottom: true);
            Ui.Border(r, on ? Palette.UiAccent : Ui.Fade(c, hover ? 0.95f : 0.55f), on ? 2.5f : 1.5f, 8f);
            Ui.Icon(new Rect(r.x + 5f, r.y + 4f, r.width - 10f, r.height - 32f), id, owned ? 1f : 0.8f);
            var foot = new Rect(r.x + 4f, r.yMax - 26f, r.width - 8f, 22f);
            Ui.Fill(foot, on ? Palette.UiPrimary : Ui.Fade(Palette.UiInk, 0.7f), 6f);
            if (on) Ui.Glyph(Ui.Inset(foot, 2f), Glyph.Check, Palette.UiTextLight);
            else if (owned) Ui.Text(foot, verb, 12f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleCenter);
            else Price(foot, price, cash);
            if (hover) Ui.Tip(id);
            return Ui.Click(r) == UiClick.Left && !on;
        }

        // ---------------------------------------------------------------- kitchen, difficulty, quests
        private void DrawBunkerLife(Rect body, GameManager gm, InventorySystem inv)
        {
            if (!gm.InBunker) { DrawQuestBoard(body, inv, 2); return; }
            var left = new Rect(body.x, body.y, 578f, body.height);
            Ui.Card(left);
            float x = left.x + 12f, w = left.width - 24f;
            float y = SectionTitle(x, left.y + 8f, w, Glyph.Pot, "Bếp của Bơ", "Nấu bằng đồ trong kho và ba lô");
            foreach (var meal in ItemCatalog.Meals)
                if (MealRow(x, ref y, w, inv, meal)) inv.CookMeal(meal);

            bool best = inv.kitchenLevel >= InventorySystem.MaxKitchenLevel;
            Ui.Stitches(x, y + 8f, w, Ui.Fade(Palette.UiAccent, 0.35f));
            Ui.Text(new Rect(x + 2f, y + 18f, w - 170f, 36f), inv.kitchenLevel > 1 ? $"Bếp cấp {inv.kitchenLevel}: món ăn kéo dài thêm {(inv.kitchenLevel - 1) * 25}%" : "Nâng cấp bếp để món ăn kéo dài hơn", 13f, best ? Palette.UiGood : Palette.UiTextLight, UiFont.Bold);
            if (!best && Ui.Button(new Rect(x + w - 158f, y + 18f, 150f, 36f), "Nâng cấp bếp", Glyph.Wrench, UiButton.Normal, true, 14f)) gm.ActiveMenuTab = GameManager.WorkshopTab;

            y = left.yMax - 44f;
            Ui.Glyph(new Rect(x, y + 8f, 18f, 18f), Glyph.Sliders, Palette.UiAccent);
            Ui.Text(new Rect(x + 25f, y, 120f, 34f), "Độ khó", 15f, Palette.UiTextLight, UiFont.Title);
            Difficulty(gm, GameDifficulty.Chill, "Dễ", new Rect(x + w - 420f, y, 136f, 34f));
            Difficulty(gm, GameDifficulty.Standard, "Tiêu chuẩn", new Rect(x + w - 278f, y, 136f, 34f));
            Difficulty(gm, GameDifficulty.Spicy, "Gắt", new Rect(x + w - 136f, y, 136f, 34f));

            DrawQuestBoard(new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height), inv, 1);
        }

        private static void Difficulty(GameManager gm, GameDifficulty d, string text, Rect r)
        {
            if (Ui.Button(r, text, Glyph.None, gm.difficulty == d ? UiButton.Primary : UiButton.Quiet)) gm.difficulty = d;
        }

        private void DrawQuestBoard(Rect r, InventorySystem inv, int columns)
        {
            Ui.Card(r);
            float y = SectionTitle(r.x + 12f, r.y + 8f, r.width - 24f, Glyph.Scroll, "Bảng nhiệm vụ", $"Đã xong {CountCompletedQuests(inv)}/{inv.OfferedQuests.Count}");
            var view = new Rect(r.x + 10f, y, r.width - 20f, r.yMax - y - 10f);
            var order = new List<QuestState>();
            foreach (var q in inv.OfferedQuests) if (!q.completed) order.Add(q);
            foreach (var q in inv.quests) if (q.completed) order.Add(q);
            const float h = 78f;
            float w = (view.width - 12f - (columns - 1) * 8f) / columns;
            // Open quests, then the special guns, then what is done
            int open = inv.OfferedQuests.Count - CountCompletedQuests(inv), specials = GunUnlockCatalog.All.Length;
            _scrollQuests = Ui.BeginScroll(view, _scrollQuests, Mathf.CeilToInt((order.Count + specials) / (float)columns) * (h + 6f) - 6f);
            for (int i = 0; i < order.Count + specials; i++)
            {
                var cell = new Rect(i % columns * (w + 8f), i / columns * (h + 6f), w, h);
                if (i >= open && i < open + specials) GunChallengeCard(cell, GunUnlockCatalog.All[i - open], inv);
                else QuestCard(cell, order[i < open ? i : i - specials]);
            }
            Ui.EndScroll();
        }

        private static void QuestCard(Rect r, QuestState q)
        {
            float a = q.completed ? 0.55f : 1f;
            Ui.Fill(r, Ui.Fade(Palette.UiInk, 0.45f), 8f);
            Ui.Fill(new Rect(r.x, r.y + 9f, 4f, r.height - 18f), q.completed ? Palette.UiGood : Palette.UiAccent, 2f);
            const float s = 40f;
            float icons = q.itemIds.Length * (s + 4f), textW = r.width - 24f - Mathf.Max(icons, 74f);
            Ui.FitText(new Rect(r.x + 14f, r.y + 6f, textW, 22f), q.title, 15f, Ui.Fade(Palette.UiTextLight, a), UiFont.Title);
            Ui.FitText(new Rect(r.x + 14f, r.y + 28f, textW, 18f), q.description, 12f, Ui.Fade(Palette.UiTextLight, a * 0.9f));
            for (int i = 0; i < q.itemIds.Length; i++) Ui.Badge(new Rect(r.xMax - 8f - icons + i * (s + 4f), r.y + 7f, s, s), q.itemIds[i], a);
            Ui.Text(new Rect(r.x + 14f, r.y + 51f, 110f, 20f), q.npcName, 11.5f, Ui.Fade(Palette.UiTextMuted, a));
            Ui.Icon(new Rect(r.xMax - 70f, r.y + 51f, 20f, 20f), "ui_cash", a);
            Ui.Text(new Rect(r.xMax - 47f, r.y + 51f, 45f, 20f), $"+{q.rewardCash}", 13f, Ui.Fade(Palette.UiAccent, a), UiFont.Bold);
            if (q.completed)
            {
                Ui.Glyph(new Rect(r.x + 128f, r.y + 52f, 17f, 17f), Glyph.Check, Palette.UiGood);
                Ui.Text(new Rect(r.x + 150f, r.y + 51f, 100f, 20f), "Đã xong", 12.5f, Palette.UiGood, UiFont.Bold);
                return;
            }
            Ui.Bar(new Rect(r.x + 128f, r.y + 57f, r.width - 128f - 124f, 9f), q.progress / (float)Mathf.Max(1, q.target), Palette.UiAccent);
            Ui.Text(new Rect(r.xMax - 122f, r.y + 51f, 44f, 20f), $"{q.progress}/{q.target}", 12.5f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleCenter);
        }
    }
}
