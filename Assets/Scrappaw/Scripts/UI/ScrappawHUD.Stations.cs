using UnityEngine;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The windows of the stations in the two bunker wings, and taking things apart on Tí's workbench.</summary>
    public partial class ScrappawHUD
    {
        private bool _salvaging;          // which side of Tí's workbench is on show
        private string _salvageId;        // picked to be taken apart
        private int _salvageCount = 1;

        private static Glyph StationGlyph(StationId id) => id switch
        {
            StationId.Miner => Glyph.Engine,
            StationId.Market => Glyph.Cart,
            StationId.Medic => Glyph.FirstAid,
            StationId.Altar => Glyph.Ghost,
            StationId.Gate => Glyph.Door,
            StationId.Range => Glyph.Target,
            StationId.Trophies => Glyph.Star,
            StationId.Rack => Glyph.Crosshair,
            _ => Glyph.Sparkle
        };

        private static Glyph SkillGlyph(SkillId id) => id switch
        {
            SkillId.Reload => Glyph.Repeat,
            SkillId.Steps => Glyph.Paw,
            SkillId.Calm => Glyph.Ghost,
            _ => Glyph.LockOpen
        };

        private void DrawStation(GameManager gm, InventorySystem inv)
        {
            StationId id = gm.OpenStationId;
            StationDef def = StationCatalog.Get(id); // null for what is there from the start
            bool built = def == null || inv.StationLevel(id) > 0;
            Vector2 size = !built ? new Vector2(760f, 356f) : id switch
            {
                StationId.Miner => new Vector2(800f, 356f),
                StationId.Market => new Vector2(920f, 392f),
                StationId.Medic => new Vector2(648f, 470f),
                StationId.Altar => new Vector2(880f, 480f),
                StationId.Gate => new Vector2(720f, 454f),
                StationId.Range => new Vector2(760f, 330f),
                StationId.Trophies => new Vector2(840f, 330f),
                StationId.Rack => new Vector2(860f, 360f),
                _ => new Vector2(680f, 580f)
            };
            var win = new Rect((Ui.W - size.x) * 0.5f, Mathf.Max(62f, (Ui.H - size.y) * 0.5f), size.x, size.y);
            string title = def != null ? def.name : id == StationId.Altar ? "Bàn Thờ" : id == StationId.Trophies ? "Tủ Cúp" : "Giá Súng Huyền Thoại";
            WindowFrame(win, StationGlyph(id), title.ToUpper());
            CashPill(new Rect(win.xMax - 262f, win.y + 15f, 116f, 34f), inv);
            if (CloseButton(win, "Esc")) gm.CloseStation();

            var body = new Rect(win.x + 14f, win.y + 68f, win.width - 28f, win.height - 82f);
            if (!built) { DrawBuildPlan(body, def, inv); return; }
            switch (id)
            {
                case StationId.Miner: DrawMiner(body, inv); break;
                case StationId.Market: DrawMarket(body, def, inv); break;
                case StationId.Medic: DrawMedic(body, def, inv); break;
                case StationId.Skills: DrawSkills(body, inv); break;
                case StationId.Altar: DrawAltar(body, inv); break;
                case StationId.Gate: DrawGate(body, gm, inv); break;
                case StationId.Range: DrawRangeInfo(body, def); break;
                case StationId.Trophies: DrawTrophies(body, inv); break;
                case StationId.Rack: DrawRack(body, gm, inv); break;
            }
        }

        private static void CashPill(Rect r, InventorySystem inv)
        {
            Ui.Fill(r, Palette.UiInk, 9f);
            Ui.Icon(new Rect(r.x + 6f, r.y + 3f, 28f, 28f), "ui_cash");
            Ui.Text(new Rect(r.x + 40f, r.y, 74f, 34f), inv.cash.ToString(), 18f, Palette.UiAccent, UiFont.Title);
        }

        /// <summary>Sign tile like the ones on the upgrade cards.</summary>
        private static void StationTile(Rect r, Glyph glyph, float light, float size)
        {
            Ui.Fill(r, Palette.UiSlot, 8f);
            Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(Palette.UiAccent, light), 6f, fromBottom: true);
            Ui.Border(r, Ui.Fade(Palette.UiAccent, light + 0.25f), 1.5f, 8f);
            Ui.Glyph(new Rect(r.center.x - size * 0.5f, r.center.y - size * 0.5f, size, size), glyph, Palette.UiAccent);
        }

        // ---------------------------------------------------------------- not built yet
        private static void DrawBuildPlan(Rect body, StationDef def, InventorySystem inv)
        {
            StationUpgrade step = def.steps[0];
            var left = new Rect(body.x, body.y, 210f, body.height);
            StationTile(left, StationGlyph(def.id), 0.16f, 96f);
            Ui.Glyph(new Rect(left.x + 14f, left.yMax - 33f, 16f, 16f), Glyph.Pin, Palette.UiTextMuted);
            Ui.Text(new Rect(left.x + 36f, left.yMax - 36f, 168f, 22f), $"{def.wing}  •  Chưa xây", 13f, Palette.UiTextMuted, UiFont.Bold);

            var right = new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height);
            Ui.Card(right);
            float x = right.x + 14f, w = right.width - 28f;
            Ui.Text(new Rect(x, right.y + 12f, w, 44f), def.pitch, 14.5f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
            Ui.Text(new Rect(x, right.y + 60f, w, 40f), def.perLevel[0], 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperLeft, true);
            float y = SectionTitle(x, right.y + 106f, w, Glyph.Package, "Vật liệu cần", "Trong kho và ba lô");
            for (int i = 0; i < step.parts.Length; i++) Part(new Rect(x + i * 70f, y + 2f, 60f, 60f), step.parts[i], inv, 16f);
            if (Ui.Button(new Rect(right.xMax - 14f - 220f, right.yMax - 58f, 220f, 46f), $"Xây: {step.cash}", Glyph.Hammer, UiButton.Primary, inv.CanAfford(step), 17f, "ui_cash")) inv.BuildStation(def.id);
        }

        // ---------------------------------------------------------------- miner
        private static void DrawMiner(Rect body, InventorySystem inv)
        {
            var left = new Rect(body.x, body.y, 496f, body.height);
            var right = new Rect(left.xMax + 10f, body.y, body.xMax - left.xMax - 10f, body.height);
            Ui.Card(left);
            Ui.Card(right);

            const string card = StationCatalog.CardId;
            float x = left.x + 12f, w = left.width - 24f;
            int own = inv.CountTotal(card);
            float y = SectionTitle(x, left.y + 9f, w, Glyph.Engine, "Khe cắm card RTX", $"{inv.MinerCards}/{StationCatalog.CardSlots} card  •  còn {own} trong kho, ba lô");
            float cell = (w - 24f) / 4f;
            for (int i = 0; i < StationCatalog.CardSlots; i++)
            {
                var r = new Rect(x + i * (cell + 8f), y + 2f, cell, 104f);
                bool full = i < inv.MinerCards;
                if (full) Ui.Slot(r, card);
                else
                {
                    Ui.EmptySlot(r);
                    Ui.Glyph(new Rect(r.center.x - 15f, r.center.y - 15f, 30f, 30f), Glyph.Plus, Palette.UiLine);
                }
                var act = new Rect(r.x, r.yMax + 6f, cell, 32f);
                if (full && Ui.Button(act, "Rút card", Glyph.Minus, UiButton.Quiet)) inv.RemoveCard();
                if (!full && Ui.Button(act, "Lắp card", Glyph.Plus, UiButton.Normal, own > 0)) inv.InsertCard();
            }
            y += 156f;
            Ui.Stitches(x, y, w, Ui.Fade(Palette.UiAccent, 0.35f));
            Ui.Text(new Rect(x, y + 10f, 150f, 30f), "Mỗi trận hợp lệ", 13.5f, Palette.UiTextLight, UiFont.Bold);
            Ui.Icon(new Rect(x + 128f, y + 12f, 26f, 26f), "ui_cash");
            Ui.Text(new Rect(x + 160f, y + 10f, 80f, 30f), $"+{inv.MinerRate}", 21f, Palette.UiAccent, UiFont.Title);
            Ui.Text(new Rect(x, y + 10f, w, 30f), $"{StationCatalog.CoinsPerRaid} Xu + {inv.MinerCards} card × {StationCatalog.CoinsPerCard} Xu", 12.5f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            NoteLine(x, y + 44f, w, "Chỉ tính trận rút lui hoặc gục ngã từ 3 phút trở lên.");

            x = right.x + 12f; w = right.width - 24f;
            y = SectionTitle(x, right.y + 9f, w, Glyph.Vault, "Két chờ thu hoạch");
            bool brim = inv.MinerCoins >= StationCatalog.SafeLimit;
            Ui.Icon(new Rect(right.center.x - 38f, y + 8f, 76f, 76f), "ui_cash", inv.MinerCoins > 0 ? 1f : 0.55f);
            Ui.Text(new Rect(x, y + 88f, w, 34f), inv.MinerCoins.ToString(), 30f, Palette.UiAccent, UiFont.Title, TextAnchor.MiddleCenter);
            Ui.Bar(new Rect(x, y + 128f, w, 12f), inv.MinerCoins / (float)StationCatalog.SafeLimit, brim ? Palette.UiBad : Palette.UiAccent);
            Ui.Text(new Rect(x, y + 142f, w, 20f), brim ? $"Két đã đầy {StationCatalog.SafeLimit} Xu" : $"Tối đa {StationCatalog.SafeLimit} Xu", 12.5f, brim ? Palette.UiBad : Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleCenter);
            if (Ui.Button(new Rect(x, right.yMax - 54f, w, 42f), "Thu hoạch", Glyph.Hand, UiButton.Primary, inv.MinerCoins > 0, 16f)) inv.CollectCoins();
        }

        private static void NoteLine(float x, float y, float w, string text)
        {
            Ui.Glyph(new Rect(x, y + 3f, 15f, 15f), Glyph.Clock, Palette.UiTextMuted);
            Ui.FitText(new Rect(x + 22f, y, w - 22f, 21f), text, 12.5f, Palette.UiTextMuted);
        }

        // ---------------------------------------------------------------- black market
        private static void DrawMarket(Rect body, StationDef def, InventorySystem inv)
        {
            var shelf = new Rect(body.x, body.y, body.width, body.height - 54f);
            Ui.Card(shelf);
            float y = SectionTitle(shelf.x + 12f, shelf.y + 9f, shelf.width - 24f, Glyph.Cart, "Hàng đang có", "Rê chuột vào hình để xem");
            float w = (shelf.width - 20f - 4f * 8f) / StationCatalog.MarketMost, h = shelf.yMax - 10f - y;
            for (int i = 0; i < StationCatalog.MarketMost; i++)
            {
                var r = new Rect(shelf.x + 10f + i * (w + 8f), y, w, h);
                if (i >= inv.Market.Count) { Ui.EmptySlot(r); continue; }
                if (OfferCard(r, inv.Market[i], inv)) { inv.BuyOffer(i); break; }
            }
            var foot = new Rect(body.x, body.yMax - 42f, body.width, 42f);
            NoteLine(foot.x + 4f, foot.y + 11f, foot.width - 220f, def.perLevel[0]);
            if (Ui.Button(new Rect(foot.xMax - 190f, foot.y, 190f, 42f), $"Làm mới: {StationCatalog.MarketRefreshCost}", Glyph.Repeat, UiButton.Normal, inv.cash >= StationCatalog.MarketRefreshCost, 15f, "ui_cash")) inv.RefreshMarket();
        }

        private static bool OfferCard(Rect r, MarketOffer offer, InventorySystem inv)
        {
            ItemInfo info = ItemInfo.Of(offer.itemId);
            bool owned = inv.AlreadyHasKey(offer.itemId), gone = offer.left <= 0 || owned;
            float a = gone ? 0.5f : 1f;
            Ui.Fill(r, Palette.UiSlot, 8f);
            Ui.Gradient(Ui.Inset(r, 2f), Ui.Fade(info.color, 0.28f * a), 6f, fromBottom: true);
            Ui.Border(r, Ui.Fade(info.color, 0.6f * a), 1.5f, 8f);
            var pic = new Rect(r.x + 8f, r.y + 8f, r.width - 16f, r.height - 98f);
            Ui.Icon(pic, offer.itemId, a);
            if (Ui.Hover(pic)) Ui.Tip(offer.itemId);
            if (!owned) Ui.Outlined(new Rect(r.x + 8f, r.y + 6f, r.width - 16f, 18f), offer.left > 0 ? $"còn {offer.left}" : "hết", 13f, offer.left > 0 ? Palette.UiAccent : Palette.UiBad, UiFont.Bold, TextAnchor.MiddleRight);
            Ui.Text(new Rect(r.x + 8f, r.yMax - 88f, r.width - 16f, 36f), info.name, 12.5f, Ui.Fade(Palette.UiTextLight, a), UiFont.Bold, TextAnchor.MiddleCenter, true);
            var act = new Rect(r.x + 8f, r.yMax - 46f, r.width - 16f, 38f);
            if (!owned) return Ui.Button(act, gone ? "Hết hàng" : $"Mua: {offer.Price}", gone ? Glyph.None : Glyph.Cart, UiButton.Primary, !gone && inv.cash >= offer.Price, 14f, gone ? null : "ui_cash");
            Ui.Glyph(new Rect(act.center.x - 34f, act.center.y - 9f, 18f, 18f), Glyph.Check, Palette.UiGood);
            Ui.Text(new Rect(act.center.x - 10f, act.y, 60f, act.height), "Đã có", 14f, Palette.UiGood, UiFont.Bold);
            return false;
        }

        // ---------------------------------------------------------------- medic
        private static void DrawMedic(Rect body, StationDef def, InventorySystem inv)
        {
            int level = inv.StationLevel(def.id);
            StationUpgrade step = inv.NextStation(def.id);
            string now = $"Đồ y tế hồi thêm {inv.HealBonus * 100f:0}% máu";
            if (StationCard(new Rect(body.x, body.y, body.width, 116f), Glyph.FirstAid, now, level, def.Top, step != null ? def.perLevel[level] : null, step, inv)) inv.BuildStation(def.id);

            var card = new Rect(body.x, body.y + 126f, body.width, body.height - 126f);
            Ui.Card(card);
            float x = card.x + 10f, w = card.width - 20f, cw = (w - 6f) * 0.5f;
            const float h = 53f, row = 58f;
            float y = SectionTitle(x + 2f, card.y + 9f, w - 4f, Glyph.Hammer, "Chế đồ y tế", "Rê chuột vào hình để xem");
            for (int l = 1; l <= def.Top; l++)
            {
                LevelStrip(x, ref y, w, l, level);
                int i = 0;
                foreach (var recipe in StationCatalog.Medicines)
                {
                    if (recipe.level != l) continue;
                    var r = new Rect(x + i % 2 * (cw + 6f), y + i / 2 * row, cw, h);
                    string[] either = recipe.anyOf != null ? System.Array.ConvertAll(recipe.anyOf, n => n.id) : null;
                    if (CraftCell(r, inv, either, 1, recipe.parts, recipe.id, recipe.amount, l, inv.CanCraftMedicine(recipe), false, level)) inv.CraftMedicine(recipe);
                    i++;
                }
                y += (i + 1) / 2 * row;
            }
        }

        // ---------------------------------------------------------------- skills
        private static void DrawSkills(Rect body, InventorySystem inv)
        {
            const float h = 112f, gap = 7f;
            float y = body.y;
            foreach (var skill in StationCatalog.Skills)
            {
                int level = inv.SkillLevel(skill.id);
                StationUpgrade step = inv.NextSkill(skill.id);
                string next = step != null ? $"{skill.about}\n{skill.shortEffect}: {inv.SkillEffect(skill.id) * 100f:0}% → {skill.effect[level] * 100f:0}%" : null;
                string top = $"{skill.shortEffect} {inv.SkillEffect(skill.id) * 100f:0}%";
                if (StationCard(new Rect(body.x, y, body.width, h), SkillGlyph(skill.id), skill.name, level, skill.steps.Length, next, step, inv, top)) inv.UpgradeSkill(skill.id);
                y += h + gap;
            }
            NoteLine(body.x + 4f, y, body.width - 8f, "Mắt Tinh không áp dụng cho hòm đồ vì hòm mở ngay.");
        }

        // ---------------------------------------------------------------- on the upgrade tab
        /// <summary>How far a station in the wings is. It is built and raised at the station itself.</summary>
        private static void WingRow(Rect r, StationDef def, InventorySystem inv)
        {
            int level = inv.StationLevel(def.id);
            StationUpgrade step = inv.NextStation(def.id);
            Ui.Fill(r, Ui.Fade(Palette.UiInk, 0.45f), 8f);
            Ui.Glyph(new Rect(r.x + 12f, r.center.y - 12f, 24f, 24f), StationGlyph(def.id), level > 0 ? Palette.UiAccent : Palette.UiTextMuted);
            string state = level == 0 ? $"Chưa xây  •  {def.wing}" : def.id switch
            {
                StationId.Miner => $"Đã xây  •  {inv.MinerCards}/{StationCatalog.CardSlots} card  •  {inv.MinerCoins}/{StationCatalog.SafeLimit} Xu",
                StationId.Medic => $"Cấp {level}/{def.Top}  •  {def.wing}  •  +{inv.HealBonus * 100f:0}% hồi máu",
                StationId.Gate => $"Đã xây  •  {def.wing}  •  {inv.RelaysOn}/{RaidMaps.RelayCount} Cột Tín Hiệu",
                StationId.Skills => $"Đã xây  •  {def.wing}  •  {inv.SkillLevelsDone}/{StationCatalog.Skills.Length * 3} cấp kỹ năng",
                _ => $"Đã xây  •  {def.wing}"
            };
            float w = r.width - 58f - (step != null ? step.parts.Length * 40f : 30f);
            Ui.FitText(new Rect(r.x + 48f, r.y + 5f, w, 22f), def.name, 14.5f, Palette.UiTextLight, UiFont.Title);
            Ui.FitText(new Rect(r.x + 48f, r.y + 27f, w, 18f), state, 12f, level > 0 ? Palette.UiGood : Palette.UiTextMuted, UiFont.Bold);
            if (step == null) Ui.Glyph(new Rect(r.xMax - 32f, r.center.y - 10f, 20f, 20f), Glyph.Check, Palette.UiGood);
            for (int i = 0; step != null && i < step.parts.Length; i++)
                Part(new Rect(r.xMax - 8f - (step.parts.Length - i) * 40f, r.center.y - 18f, 36f, 36f), step.parts[i], inv);
        }

        // ---------------------------------------------------------------- taking things apart
        private void DrawSalvage(Rect r, InventorySystem inv)
        {
            float y = r.y;
            for (int level = 1; level <= 2; level++)
            {
                LevelStrip(r.x, ref y, r.width, level, inv.workbenchLevel, level == 1 ? "Cấp 1: Phế liệu cơ bản" : "Cấp 2: Đồ điện tử & giá trị");
                const float gap = 6f;
                float cell = (r.width - 6f * gap) / 7f;
                int i = 0;
                foreach (var recipe in StationCatalog.Salvage)
                {
                    if (recipe.level != level) continue;
                    var c = new Rect(r.x + i++ * (cell + gap), y, cell, 60f);
                    int have = inv.SalvageableCount(recipe.id);
                    if (Ui.Slot(c, recipe.id, have, _salvageId == recipe.id, null, have > 0 && inv.workbenchLevel >= level ? 1f : 0.35f) == UiClick.None) continue;
                    _salvageId = recipe.id;
                    _salvageCount = 1;
                }
                y += 67f;
            }
            y = SalvageCharms(r, y, inv);

            var card = new Rect(r.x, y + 4f, r.width, r.yMax - y - 4f);
            Ui.Fill(card, Ui.Fade(Palette.UiInk, 0.45f), 8f);
            SalvageRecipe picked = StationCatalog.SalvageFor(_salvageId);
            bool charmPicked = CharmCatalog.TryParse(_salvageId, out Charm charm);
            if (picked == null && !charmPicked)
            {
                Ui.Glyph(new Rect(card.center.x - 20f, card.center.y - 44f, 40f, 40f), Glyph.Hammer, Palette.UiLine);
                Ui.Text(new Rect(card.x + 30f, card.center.y + 2f, card.width - 60f, 40f), "Chọn một món có thể tháo ở trên để xem nguyên liệu nhận được.", 13.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperCenter, true);
                return;
            }

            int most = charmPicked ? inv.LooseCharms(charm) : inv.SalvageableCount(picked.id), needed = charmPicked ? 1 : picked.level;
            Need[] gives = charmPicked ? new[] { new Need(CharmCatalog.FeatherId, CharmCatalog.FeathersBack[charm.tier - 1]) } : picked.gives;
            _salvageCount = Mathf.Clamp(_salvageCount, 1, Mathf.Max(1, most));
            float x = card.x + 14f, w = card.width - 28f;
            Ui.Text(new Rect(x, card.y + 10f, w, 22f), "Tháo rã món này?", 15f, Palette.UiTextLight, UiFont.Title);
            Ui.Text(new Rect(x, card.y + 10f, w, 22f), $"Có thể tháo {most}", 12.5f, Palette.UiTextMuted, UiFont.Bold, TextAnchor.MiddleRight);
            const float s = 64f;
            float cy = card.y + 42f;
            Counted(new Rect(x, cy, s, s), _salvageId, $"×{_salvageCount}");
            Ui.Glyph(new Rect(x + s + 14f, cy + s * 0.5f - 13f, 26f, 26f), Glyph.ArrowRight, Palette.UiAccent);
            for (int i = 0; i < gives.Length; i++) Counted(new Rect(x + s + 54f + i * (s + 10f), cy, s, s), gives[i].id, $"+{gives[i].count * _salvageCount}");

            var pick = new Rect(card.xMax - 14f - 176f, cy + 13f, 176f, 38f);
            if (Ui.Button(new Rect(pick.x, pick.y, 38f, 38f), null, Glyph.Minus, UiButton.Quiet, _salvageCount > 1, 14f)) _salvageCount--;
            Ui.Text(new Rect(pick.x + 40f, pick.y, 40f, 38f), _salvageCount.ToString(), 18f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleCenter);
            if (Ui.Button(new Rect(pick.x + 82f, pick.y, 38f, 38f), null, Glyph.Plus, UiButton.Quiet, _salvageCount < most, 14f)) _salvageCount++;
            if (Ui.Button(new Rect(pick.x + 126f, pick.y, 50f, 38f), "Hết", Glyph.None, UiButton.Quiet, _salvageCount < most, 13f)) _salvageCount = most;

            string reason = inv.workbenchLevel < needed ? $"Cần Bàn chế tạo cấp {needed} để tháo món này." : most > 0 ? "Món đã tháo không hoàn lại được." : charmPicked ? inv.IsWorn(charm) ? "Không tháo được bùa đang đeo." : "Không còn bùa này." : inv.CountTotal(picked.id) > 0 ? "Không tháo được đồ đang khóa ô hoặc cất trong rùa." : "Trong kho và ba lô chưa có món này.";
            var foot = new Rect(x, card.yMax - 54f, w, 42f);
            Ui.Glyph(new Rect(foot.x, foot.center.y - 8f, 16f, 16f), Glyph.Warning, Palette.UiTextMuted);
            Ui.Text(new Rect(foot.x + 24f, foot.y, w - 24f - 196f, foot.height), reason, 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleLeft, true);
            if (Ui.Button(new Rect(foot.xMax - 186f, foot.y, 186f, 42f), "Xác nhận tháo", Glyph.Hammer, UiButton.Primary, most > 0 && inv.workbenchLevel >= needed, 14.5f))
            {
                if (charmPicked) inv.SalvageCharm(charm, _salvageCount);
                else inv.Salvage(picked.id, _salvageCount);
            }
        }

        private static void Counted(Rect r, string id, string count)
        {
            Ui.Badge(r, id);
            Ui.Outlined(new Rect(r.x, r.yMax - 21f, r.width - 5f, 20f), count, 16f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
        }
    }
}
