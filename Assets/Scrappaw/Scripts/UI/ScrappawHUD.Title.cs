using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Scrappaw.Core;
using Scrappaw.Data;
using Scrappaw.Gameplay;
using Scrappaw.Inventory;

namespace Scrappaw.UI
{
    /// <summary>The first screen: a column on the left, the living bunker on the right. Mouse and keyboard do the same.</summary>
    public partial class ScrappawHUD
    {
        private enum TitlePage { Main, NewGame, Overwrite, Controls, Sound }

        private class TitleItem
        {
            public string text, note;
            public Glyph glyph;
            public UiButton kind = UiButton.Quiet;
            public float height = 44f;
            public Action press;
            public Func<float> volume;       // a slider instead of a button
            public Action<float> setVolume;
        }

        private const float TitleX = 64f, TitleW = 372f;

        private readonly List<TitleItem> _titleItems = new List<TitleItem>();
        private TitlePage _titlePage;
        private int _titleFocus;
        private float[] _titleNudge = new float[8];
        private Vector2 _titleMouse;
        private GameDifficulty _titleDifficulty;

        private static readonly (GameDifficulty id, string name, string note)[] Difficulties =
        {
            (GameDifficulty.Chill, "Dễ", "Địch gây 55% sát thương. Gục ngã không mất đồ."),
            (GameDifficulty.Standard, "Tiêu chuẩn", "Địch gây 85% sát thương. Gục ngã mất đồ chưa khóa trong ba lô."),
            (GameDifficulty.Spicy, "Gắt", "Địch gây 125% sát thương. Gục ngã mất đồ chưa khóa trong ba lô.")
        };

        private static string DifficultyName(GameDifficulty d) => Array.Find(Difficulties, x => x.id == d).name;

        private static bool TitleReady(GameManager gm) => gm.phase == GamePhase.Title && gm.ScreenFade < 0.5f && TopDownCameraRig.Instance != null && TopDownCameraRig.Instance.TitleView > 0.95f;

        // ---------------------------------------------------------------- what can be chosen
        private void OpenTitlePage(TitlePage page, int focus = 0)
        {
            _titlePage = page;
            _titleFocus = focus;
            Array.Clear(_titleNudge, 0, _titleNudge.Length);
            FillTitleItems(GameManager.Instance);
        }

        private void FillTitleItems(GameManager gm)
        {
            _titleItems.Clear();
            switch (_titlePage)
            {
                case TitlePage.Main:
                    if (gm.CanContinue) Add("Tiếp tục", Glyph.Play, gm.ContinueFromTitle, UiButton.Primary, 52f);
                    Add("Chơi mới", Glyph.Paw, () => OpenTitlePage(TitlePage.NewGame), gm.CanContinue ? UiButton.Quiet : UiButton.Primary, gm.CanContinue ? 44f : 52f);
                    Add("Điều khiển", Glyph.MouseLeft, () => OpenTitlePage(TitlePage.Controls));
                    Add("Âm lượng", Glyph.Speaker, () => OpenTitlePage(TitlePage.Sound));
                    Add("Thoát", Glyph.Exit, GameManager.Quit);
                    break;
                case TitlePage.NewGame:
                    foreach (var d in Difficulties)
                    {
                        GameDifficulty id = d.id;
                        Add(d.name, Glyph.None, () => PickDifficulty(gm, id), UiButton.Quiet, 74f).note = d.note;
                    }
                    Add("Quay lại", Glyph.ArrowLeft, () => OpenTitlePage(TitlePage.Main, gm.CanContinue ? 1 : 0));
                    break;
                case TitlePage.Overwrite: // the harmless answer comes first and is the one Enter would take
                    Add("Không, giữ lại", Glyph.ArrowLeft, () => OpenTitlePage(TitlePage.NewGame, (int)_titleDifficulty));
                    Add("Xóa và chơi mới", Glyph.Trash, () => gm.NewGameFromTitle(_titleDifficulty), UiButton.Danger);
                    break;
                case TitlePage.Controls:
                    Add("Quay lại", Glyph.ArrowLeft, () => OpenTitlePage(TitlePage.Main, gm.CanContinue ? 2 : 1));
                    break;
                case TitlePage.Sound:
                    AddVolume("Âm lượng chung", () => SoundSettings.Master, SoundSettings.SetMaster);
                    AddVolume("Môi trường", () => SoundSettings.Ambient, SoundSettings.SetAmbient);
                    Add("Quay lại", Glyph.ArrowLeft, () => OpenTitlePage(TitlePage.Main, gm.CanContinue ? 3 : 2));
                    break;
            }
        }

        private TitleItem Add(string text, Glyph glyph, Action press, UiButton kind = UiButton.Quiet, float height = 44f)
        {
            var item = new TitleItem { text = text, glyph = glyph, press = press, kind = kind, height = height };
            _titleItems.Add(item);
            return item;
        }

        private void AddVolume(string text, Func<float> get, Action<float> set) =>
            _titleItems.Add(new TitleItem { text = text, height = 62f, volume = get, setVolume = set });

        private void PickDifficulty(GameManager gm, GameDifficulty d)
        {
            _titleDifficulty = d;
            if (gm.CanContinue) OpenTitlePage(TitlePage.Overwrite);
            else gm.NewGameFromTitle(d);
        }

        // ---------------------------------------------------------------- keyboard
        private void TickTitle(GameManager gm)
        {
            if (gm.phase != GamePhase.Title) { _titleItems.Clear(); return; }
            if (_titleItems.Count == 0) OpenTitlePage(TitlePage.Main);
            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < _titleNudge.Length; i++) _titleNudge[i] = Mathf.MoveTowards(_titleNudge[i], i == _titleFocus ? 1f : 0f, dt * 9f);

            var kb = Keyboard.current;
            if (kb == null || !TitleReady(gm)) return;
            if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) FocusTitle((_titleFocus + 1) % _titleItems.Count);
            if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) FocusTitle((_titleFocus + _titleItems.Count - 1) % _titleItems.Count);
            if (kb.escapeKey.wasPressedThisFrame && _titlePage != TitlePage.Main)
            {
                PressTitle(_titlePage == TitlePage.Overwrite ? _titleItems[0] : _titleItems[_titleItems.Count - 1]); // the way back
                return;
            }
            TitleItem item = _titleItems[_titleFocus];
            if (item.setVolume != null)
            {
                float step = (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame ? 0.1f : 0f) - (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame ? 0.1f : 0f);
                if (step == 0f) return;
                item.setVolume(Mathf.Round((item.volume() + step) * 10f) / 10f);
                AudioSynth.Play("clink", 0.4f);
            }
            else if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) PressTitle(item);
        }

        private void FocusTitle(int i)
        {
            if (i == _titleFocus) return;
            _titleFocus = i;
            AudioSynth.Play("clink", 0.22f, 0.1f);
        }

        private static void PressTitle(TitleItem item)
        {
            if (item.press == null) return;
            AudioSynth.Play("bolt", 0.4f);
            item.press();
        }

        // ---------------------------------------------------------------- drawing
        private void DrawTitle(PlayerController p, GameManager gm, InventorySystem inv, float alpha)
        {
            Ui.Alpha = alpha;
            GUI.enabled = TitleReady(gm);
            Ui.Shade(new Rect(0f, 0f, Mathf.Min(Ui.W * 0.62f, 800f), Ui.H), Ui.Fade(Palette.UiInk, 0.95f));

            float x = TitleX, y = Ui.H * 0.5f - 306f;
            Ui.Outlined(new Rect(x - 2f, y, TitleW + 40f, 84f), "SCRAPPAW", 74f, Palette.UiAccent, UiFont.Title, TextAnchor.MiddleLeft);
            Ui.Stripes(new Rect(x, y + 86f, TitleW, 6f), Ui.Fade(Palette.UiAccent, 0.75f));
            Ui.Text(new Rect(x, y + 98f, TitleW, 22f), "CHIẾN KHU HẺM CẤM  •  NHẶT ĐỒ & RÚT LUI", 14f, Palette.UiTextLight, UiFont.Bold);
            Ui.Stitches(x, y + 128f, TitleW, Ui.Fade(Palette.UiAccent, 0.5f));
            y += 142f;

            switch (_titlePage)
            {
                case TitlePage.Main:
                    if (gm.CanContinue) y = DrawSaveCard(x, y, p, gm, inv);
                    break;
                case TitlePage.NewGame:
                    y = SectionTitle(x, y, TitleW, Glyph.Sliders, "Chọn độ khó", "Đổi lại được trong Căn cứ") + 4f;
                    break;
                case TitlePage.Overwrite:
                    y = SectionTitle(x, y, TitleW, Glyph.Warning, "Xóa bản lưu cũ?") + 2f;
                    Ui.Text(new Rect(x, y, TitleW, 62f), $"Chơi mới ở độ khó {DifficultyName(_titleDifficulty)} sẽ xóa TOÀN BỘ tiến trình đang có: xu, súng, đồ trong kho và nhiệm vụ. Không lấy lại được.", 14f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
                    y += 72f;
                    break;
                case TitlePage.Controls:
                    y = SectionTitle(x, y, TitleW, Glyph.MouseLeft, "Điều khiển");
                    y = DrawControls(x, y, TitleW, 22f) + 10f;
                    break;
                case TitlePage.Sound:
                    y = SectionTitle(x, y, TitleW, Glyph.Speaker, "Âm lượng") + 4f;
                    break;
            }

            bool moved = (Ui.Mouse - _titleMouse).sqrMagnitude > 0.5f; // a resting mouse does not take the choice from the keyboard
            TitleItem pressed = null;
            for (int i = 0; i < _titleItems.Count; i++)
            {
                TitleItem item = _titleItems[i];
                var hit = new Rect(x, y, TitleW, item.height);
                if (moved && Ui.Repainting && Ui.Hover(hit)) FocusTitle(i);
                if (DrawTitleItem(new Rect(x + 6f * _titleNudge[i], y, TitleW, item.height), item, i == _titleFocus)) pressed = item;
                y += item.height + 8f;
            }
            if (Ui.Repainting) _titleMouse = Ui.Mouse;

            string hint = _titlePage != TitlePage.Main ? "Quay lại" : gm.CanContinue ? "Vào nhanh" : "Chọn";
            float hintW = Ui.TextWidth(hint, 13f, UiFont.Bold), keyW = _titlePage == TitlePage.Main ? 50f : 36f;
            float right = Ui.W - 24f, foot = Ui.H - 40f;
            string version = $"v{Application.version}";
            float verW = Ui.TextWidth(version, 12f);
            Ui.Outlined(new Rect(right - verW, foot, verW + 2f, 24f), version, 12f, Palette.UiTextMuted, UiFont.Text, TextAnchor.MiddleLeft);
            float hx = right - verW - 18f - hintW;
            Ui.Outlined(new Rect(hx, foot, hintW + 2f, 24f), hint, 13f, Palette.UiTextLight, UiFont.Bold, TextAnchor.MiddleLeft);
            Ui.Keycap(new Rect(hx - keyW - 8f, foot + 1f, keyW, 22f), _titlePage == TitlePage.Main ? "Enter" : "Esc");

            DrawToast(gm, 12f);
            GUI.enabled = true;
            Ui.Alpha = 1f;
            if (pressed != null) PressTitle(pressed); // last: it may change the list
        }

        private static bool DrawTitleItem(Rect r, TitleItem item, bool focus)
        {
            if (item.setVolume != null)
            {
                float v = item.volume(), now = DrawVolume(r, item.text, v);
                if (now != v) item.setVolume(now);
                if (focus) Ui.Border(r, Palette.UiAccent, 2f, 9f);
                return false;
            }
            bool hit;
            if (item.note != null)
            {
                Ui.Card(r);
                if (focus) Ui.Fill(r, Ui.Fade(Palette.UiAccent, 0.08f), 9f);
                Ui.Text(new Rect(r.x + 16f, r.y + 5f, r.width - 50f, 24f), item.text, 17f, focus ? Palette.UiAccent : Palette.UiTextLight, UiFont.Title);
                Ui.Text(new Rect(r.x + 16f, r.y + 29f, r.width - 50f, 40f), item.note, 13f, Palette.UiTextLight, UiFont.Text, TextAnchor.UpperLeft, true);
                Ui.Glyph(new Rect(r.xMax - 32f, r.center.y - 10f, 20f, 20f), Glyph.CaretRight, focus ? Palette.UiAccent : Palette.UiTextMuted);
                hit = Ui.Click(r) == UiClick.Left;
            }
            else hit = Ui.Button(r, item.text, item.glyph, item.kind, true, item.height > 48f ? 19f : 16f);
            if (focus) Ui.Border(new Rect(r.x, r.y, r.width, r.height), Palette.UiAccent, 2f, 9f);
            return hit;
        }

        private static float DrawSaveCard(float x, float y, PlayerController p, GameManager gm, InventorySystem inv)
        {
            var r = new Rect(x, y, TitleW, gm.RaidWasCut ? 104f : 76f);
            Ui.Card(r);
            var gun = new Rect(r.x + 8f, r.y + 8f, 60f, 60f);
            if (p.primaryGun != null) Ui.Badge(gun, p.primaryGun.id);
            float tx = gun.xMax + 12f, w = r.xMax - tx - 10f;
            Ui.FitText(new Rect(tx, r.y + 8f, w, 24f), p.primaryGun != null ? p.primaryGun.displayName : "", 15f, Palette.UiTextLight, UiFont.Title);
            float lx = tx, ly = r.y + 40f;
            Ui.Icon(new Rect(lx, ly, 22f, 22f), "ui_cash");
            string cash = inv.cash.ToString();
            Ui.Text(new Rect(lx + 26f, ly, 80f, 22f), cash, 14f, Palette.UiAccent, UiFont.Title);
            lx += 26f + Ui.TextWidth(cash, 14f, UiFont.Title) + 16f;
            Ui.Glyph(new Rect(lx, ly + 2f, 18f, 18f), Glyph.Scroll, Palette.UiTextMuted);
            string quests = $"{CountCompletedQuests(inv)}/{inv.OfferedQuests.Count}";
            Ui.Text(new Rect(lx + 23f, ly, 60f, 22f), quests, 13f, Palette.UiTextLight, UiFont.Bold);
            lx += 23f + Ui.TextWidth(quests, 13f, UiFont.Bold) + 16f;
            Ui.Glyph(new Rect(lx, ly + 2f, 18f, 18f), Glyph.Sliders, Palette.UiTextMuted);
            Ui.Text(new Rect(lx + 23f, ly, 100f, 22f), DifficultyName(gm.difficulty), 13f, Palette.UiTextLight, UiFont.Bold);
            if (gm.RaidWasCut)
            {
                Ui.Glyph(new Rect(r.x + 12f, r.y + 77f, 18f, 18f), Glyph.Warning, Palette.UiPrimary);
                Ui.FitText(new Rect(r.x + 36f, r.y + 75f, r.width - 46f, 22f), "Trận trước bị ngắt giữa chừng, tính như gục ngã", 13f, Palette.UiPrimary, UiFont.Bold);
            }
            return r.yMax + 12f;
        }

        // ---------------------------------------------------------------- shared with the settings card in the bag
        private static readonly (string keys, string what)[] ControlList =
        {
            ("W A S D", "Di chuyển"), ("Ctrl", "Đi khẽ (giữ)"), ("Space", "Lộn né"),
            ("Chuột trái", "Bắn / chém"), ("Chuột phải", "Ngắm kỹ"), ("R", "Nạp đạn"), ("F", "Đánh gần khi cầm súng"),
            ("1 2 3", "Đổi vũ khí"), ("4 5 6", "Chọn đồ ném"), ("G", "Ném (giữ để ngắm)"),
            ("H", "Hồi máu"), ("T", "Đặt bẫy kẹp (giữ)"), ("X", "Đeo mặt nạ"), ("L", "Đèn pin"), ("E", "Tương tác"), ("B", "Ba lô"), ("M", "Bản đồ")
        };

        private static float DrawControls(float x, float y, float w, float row)
        {
            foreach (var (keys, what) in ControlList)
            {
                float kx = x;
                foreach (string key in keys.Contains("Chuột") ? new[] { keys } : keys.Split(' '))
                {
                    float kw = Mathf.Max(20f, Ui.TextWidth(key, 12f, UiFont.Bold) + 12f);
                    Ui.Keycap(new Rect(kx, y + 1f, kw, 20f), key);
                    kx += kw + 4f;
                }
                Ui.FitText(new Rect(x + 118f, y, w - 118f, 22f), what, 14f, Palette.UiTextLight);
                y += row;
            }
            return y;
        }

        private static float DrawVolume(Rect r, string name, float value)
        {
            Ui.Card(r);
            Ui.Text(new Rect(r.x + 14f, r.y + 6f, r.width - 28f, 22f), name, 14f, Palette.UiTextLight, UiFont.Bold);
            Ui.Text(new Rect(r.x + 14f, r.y + 6f, r.width - 28f, 22f), $"{Mathf.RoundToInt(value * 100f)}%", 14f, Palette.UiAccent, UiFont.Title, TextAnchor.MiddleRight);
            return Ui.Slider(new Rect(r.x + 14f, r.y + 32f, r.width - 28f, 20f), value);
        }

        /// <summary>Keys and volumes over the open bag. Returns false once it is closed.</summary>
        private static bool DrawSettingsCard(Rect win)
        {
            Ui.Fill(win, Ui.Fade(Palette.UiInk, 0.72f), 16f);
            var r = new Rect(win.center.x - 370f, win.center.y - 238f, 740f, 476f);
            Ui.Panel(r, 14f);
            Ui.Stripes(new Rect(r.x + 14f, r.y + 2f, r.width - 28f, 4f), Ui.Fade(Palette.UiAccent, 0.6f));
            float y = SectionTitle(r.x + 24f, r.y + 18f, 330f, Glyph.MouseLeft, "Điều khiển") + 4f;
            DrawControls(r.x + 24f, y, 330f, 23.8f);
            float x = r.x + 386f, w = 330f;
            y = SectionTitle(x, r.y + 18f, w, Glyph.Speaker, "Âm lượng") + 4f;
            float master = SoundSettings.Master, ambient = SoundSettings.Ambient;
            float m = DrawVolume(new Rect(x, y, w, 62f), "Âm lượng chung", master);
            float a = DrawVolume(new Rect(x, y + 72f, w, 62f), "Môi trường", ambient);
            if (m != master) SoundSettings.SetMaster(m);
            if (a != ambient) SoundSettings.SetAmbient(a);
            Ui.Text(new Rect(x, y + 142f, w, 40f), "Môi trường gồm radio, tiếng mưa, tiếng rừng và nước nhỏ giọt.", 12.5f, Palette.UiTextMuted, UiFont.Text, TextAnchor.UpperLeft, true);
            return !Ui.Button(new Rect(x + w - 150f, r.yMax - 62f, 150f, 42f), "Xong", Glyph.Check, UiButton.Primary, true, 15f);
        }
    }
}
