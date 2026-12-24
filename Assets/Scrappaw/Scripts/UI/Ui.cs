using System.Collections.Generic;
using UnityEngine;
using Scrappaw.Core;

namespace Scrappaw.UI
{
    public enum UiFont { Text, Bold, Title }
    public enum UiButton { Normal, Primary, Danger, Quiet }
    public enum UiClick { None, Left, Right, Double }

    /// <summary>
    /// Drawing kit for the immediate-mode interface. Callers work in a 1280×720 design space whose size grows with
    /// the screen; everything is converted to whole pixels here, so text and corners stay sharp at any resolution.
    /// </summary>
    public static class Ui
    {
        public static float Scale { get; private set; } = 1f;
        /// <summary>Size of the screen in design units (at least 1280×720).</summary>
        public static float W { get; private set; } = 1280f;
        public static float H { get; private set; } = 720f;
        /// <summary>Fades everything drawn while it is below one.</summary>
        public static float Alpha = 1f;
        /// <summary>Off while the mouse is a crosshair.</summary>
        public static bool TipsEnabled = true;

        private static Texture2D _white, _glyphs, _stripes, _stitch, _fade, _glow, _vignette, _shade;
        private static readonly Font[] Fonts = new Font[3];
        private static readonly Dictionary<int, GUIStyle> Styles = new Dictionary<int, GUIStyle>();
        private static readonly GUIContent Content = new GUIContent();
        private static string _tipId, _tipText;
        private static string[] _tipHints;
        private static bool _linear;
        private static Vector2 _pointer, _origin;
        private static bool _mouseInView = true; // false while the mouse is outside the scroll area being drawn
        private static object _lastClicked;
        private static float _lastClickTime;

        public static bool Repainting => Event.current.type == EventType.Repaint;
        /// <summary>Mouse in the coordinates of the area being drawn (scroll areas have their own).</summary>
        public static Vector2 Mouse => _pointer - _origin;

        public static void Begin()
        {
            Scale = Mathf.Max(0.5f, Mathf.Min(Screen.width / 1280f, Screen.height / 720f));
            W = Screen.width / Scale;
            H = Screen.height / Scale;
            Alpha = 1f;
            _pointer = Event.current.mousePosition / Scale;
            _origin = Vector2.zero;
            _mouseInView = true;
            _linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
            if (_white == null)
            {
                _white = Texture2D.whiteTexture;
                _glyphs = Load("Glyphs");
                _stripes = Load("Stripes");
                _stitch = Load("Stitch");
                _fade = Load("Fade");
                _glow = Load("Glow");
                _vignette = Load("Vignette");
                Fonts[0] = Resources.Load<Font>("UI/BeVietnamPro-Medium");
                Fonts[1] = Resources.Load<Font>("UI/BeVietnamPro-Bold");
                Fonts[2] = Resources.Load<Font>("UI/Baloo2-Bold");
                Styles.Clear();
            }
            if (_shade == null) _shade = MakeShade();
            if (Repainting) { _tipId = null; _tipText = null; _tipHints = null; }
        }

        private static Texture2D Load(string name) => Resources.Load<Texture2D>("UI/" + name);

        // ---------------------------------------------------------------- basics
        /// <summary>Design units to whole screen pixels.</summary>
        public static Rect Px(Rect r)
        {
            float x = Mathf.Round(r.x * Scale), y = Mathf.Round(r.y * Scale);
            return new Rect(x, y, Mathf.Round(r.xMax * Scale) - x, Mathf.Round(r.yMax * Scale) - y);
        }

        public static Rect Inset(Rect r, float by) => new Rect(r.x + by, r.y + by, r.width - by * 2f, r.height - by * 2f);

        public static Color Fade(Color c, float alpha) { c.a *= alpha; return c; }

        public static bool Hover(Rect r) => _mouseInView && GUI.enabled && r.Contains(Mouse);

        public static void Fill(Rect r, Color c, float radius = 0f) => Shape(r, _white, c, 0f, radius);

        public static void Border(Rect r, Color c, float width = 1.5f, float radius = 0f) => Shape(r, _white, c, Mathf.Max(1f, Mathf.Round(width * Scale)), radius);

        /// <summary>Colour that is strongest at the top (or bottom) edge and fades out.</summary>
        public static void Gradient(Rect r, Color c, float radius = 0f, bool fromBottom = false)
        {
            if (!Repainting) return;
            if (!fromBottom) { Shape(r, _fade, c, 0f, radius); return; }
            GUI.color = Fade(c, Alpha);
            GUI.DrawTextureWithTexCoords(Px(r), _fade, new Rect(0f, 1f, 1f, -1f));
            GUI.color = Color.white;
        }

        private static void Shape(Rect r, Texture2D tex, Color c, float borderPixels, float radius)
        {
            if (!Repainting || r.width <= 0f || r.height <= 0f) return;
            GUI.DrawTexture(Px(r), tex, ScaleMode.StretchToFill, true, 0f, Fade(c, Alpha), borderPixels, radius * Scale);
        }

        public static void Glow(Rect r, Color c) => Shape(r, _glow, c, 0f, 0f);

        /// <summary>Colour that is strongest at the left edge and fades out to the right.</summary>
        public static void Shade(Rect r, Color c) => Shape(r, _shade, c, 0f, 0f);

        private static Texture2D MakeShade()
        {
            const int n = 128;
            var tex = new Texture2D(n, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int i = 0; i < n; i++) tex.SetPixel(i, 0, new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 1f, i / (n - 1f)))));
            tex.Apply();
            return tex;
        }

        public static void Vignette(Color c) => Shape(new Rect(0f, 0f, W, H), _vignette, c, 0f, 0f);

        /// <summary>Repeats a pattern along a strip, "size" design units per tile.</summary>
        private static void Pattern(Rect r, Texture2D tex, Color c, float tileW, float tileH)
        {
            if (!Repainting) return;
            GUI.color = Fade(c, Alpha);
            GUI.DrawTextureWithTexCoords(Px(r), tex, new Rect(0f, 0f, r.width / tileW, r.height / tileH));
            GUI.color = Color.white;
        }

        public static void Stripes(Rect r, Color c) => Pattern(r, _stripes, c, 22f, 22f);

        public static void Stitches(float x, float y, float width, Color c) => Pattern(new Rect(x, y - 3f, Mathf.Round(width / 12f) * 12f, 6f), _stitch, c, 12f, 6f);

        public static void Panel(Rect r, float radius = 12f)
        {
            Fill(new Rect(r.x - 1f, r.y + 2f, r.width + 2f, r.height + 2f), Fade(Palette.UiInk, 0.5f), radius + 1f);
            Fill(r, Palette.UiPanelDark, radius);
            Gradient(new Rect(r.x, r.y, r.width, Mathf.Min(r.height, 60f)), Fade(Palette.UiLine, 0.35f), radius);
            Border(r, Palette.UiLine, 1.5f, radius);
        }

        public static void Card(Rect r, float radius = 9f)
        {
            Fill(r, Palette.UiPanelCard, radius);
            Border(r, Fade(Palette.UiLine, 0.55f), 1f, radius);
        }

        // ---------------------------------------------------------------- text
        private static GUIStyle Style(UiFont font, float size, TextAnchor anchor, bool wrap)
        {
            int px = Mathf.Max(7, Mathf.RoundToInt(size * Scale));
            int key = px * 64 + (int)anchor * 6 + (int)font * 2 + (wrap ? 1 : 0);
            if (Styles.TryGetValue(key, out GUIStyle s)) return s;
            s = new GUIStyle { font = Fonts[(int)font], fontSize = px, alignment = anchor, wordWrap = wrap, clipping = TextClipping.Overflow };
            Styles[key] = s;
            return s;
        }

        public static void Text(Rect r, string text, float size, Color c, UiFont font = UiFont.Text, TextAnchor anchor = TextAnchor.MiddleLeft, bool wrap = false)
        {
            if (!Repainting || string.IsNullOrEmpty(text)) return;
            GUIStyle s = Style(font, size, anchor, wrap);
            // Text is drawn without the colour conversion textures get, which would turn amber into dark orange
            s.normal.textColor = Fade(_linear ? c.gamma : c, Alpha);
            Content.text = text;
            s.Draw(Px(r), Content, false, false, false, false);
        }

        /// <summary>One line that shrinks when it would not fit.</summary>
        public static void FitText(Rect r, string text, float size, Color c, UiFont font = UiFont.Text, TextAnchor anchor = TextAnchor.MiddleLeft)
        {
            if (!Repainting) return;
            while (size > 7f && TextWidth(text, size, font) > r.width) size -= 0.5f;
            Text(r, text, size, c, font, anchor);
        }

        public static void Outlined(Rect r, string text, float size, Color c, UiFont font = UiFont.Bold, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            if (!Repainting) return;
            float d = Mathf.Max(1f, Scale) / Scale;
            Color ink = Fade(Palette.UiInk, 0.85f * c.a);
            Text(new Rect(r.x - d, r.y, r.width, r.height), text, size, ink, font, anchor);
            Text(new Rect(r.x + d, r.y, r.width, r.height), text, size, ink, font, anchor);
            Text(new Rect(r.x, r.y - d, r.width, r.height), text, size, ink, font, anchor);
            Text(new Rect(r.x, r.y + d * 1.5f, r.width, r.height), text, size, ink, font, anchor);
            Text(r, text, size, c, font, anchor);
        }

        public static float TextWidth(string text, float size, UiFont font = UiFont.Text)
        {
            Content.text = text;
            return Style(font, size, TextAnchor.MiddleLeft, false).CalcSize(Content).x / Scale;
        }

        public static float TextHeight(string text, float width, float size, UiFont font = UiFont.Text)
        {
            Content.text = text;
            return Style(font, size, TextAnchor.UpperLeft, true).CalcHeight(Content, width * Scale) / Scale;
        }

        // ---------------------------------------------------------------- pictures
        public static void Glyph(Rect r, Glyph g, Color c)
        {
            if (!Repainting || g == UI.Glyph.None) return;
            float side = Mathf.Min(r.width, r.height);
            var square = new Rect(r.center.x - side * 0.5f, r.center.y - side * 0.5f, side, side);
            int i = (int)g;
            GUI.color = Fade(c, Alpha);
            GUI.DrawTextureWithTexCoords(Px(square), _glyphs, new Rect(i % 8 / 8f, 1f - (i / 8 + 1) / 8f, 0.125f, 0.125f));
            GUI.color = Color.white;
        }

        public static void Icon(Rect r, string id, float alpha = 1f)
        {
            if (!Repainting) return;
            Texture2D tex = ItemInfo.Of(id).icon;
            if (tex == null) { Glyph(Inset(r, r.height * 0.2f), UI.Glyph.Question, Fade(Palette.UiTextMuted, alpha)); return; }
            GUI.DrawTexture(Px(r), tex, ScaleMode.ScaleToFit, true, 0f, new Color(1f, 1f, 1f, alpha * Alpha), 0f, 0f);
        }

        public static void Picture(Rect r, Texture2D tex, float radius, float light = 1f)
        {
            if (tex != null) Shape(r, tex, new Color(light, light, light, 1f), 0f, radius);
        }

        /// <summary>The shape of an item without giving away more.</summary>
        public static void Silhouette(Rect r, string id)
        {
            if (!Repainting) return;
            Texture2D tex = ItemInfo.Of(id).icon;
            if (tex != null) GUI.DrawTexture(Px(r), tex, ScaleMode.ScaleToFit, true, 0f, new Color(0f, 0f, 0f, 0.94f * Alpha), 0f, 0f);
        }

        /// <summary>Small framed picture without interaction, for prompts and recipes.</summary>
        public static void Badge(Rect r, string id, float alpha = 1f)
        {
            Color c = ItemInfo.Of(id).color;
            Fill(r, Fade(Palette.UiSlot, alpha), r.height * 0.18f);
            Border(r, Fade(c, 0.75f * alpha), 1.5f, r.height * 0.18f);
            Icon(Inset(r, r.height * 0.07f), id, alpha);
            if (Hover(r)) Tip(id);
        }

        /// <summary>Inventory cell with frame, rarity colour and count.</summary>
        public static UiClick Slot(Rect r, string id, int count = 1, bool selected = false, object key = null, float alpha = 1f)
        {
            ItemInfo info = ItemInfo.Of(id);
            bool hover = Hover(r);
            Fill(r, hover ? Color.Lerp(Palette.UiSlot, Palette.UiTextLight, 0.12f) : Palette.UiSlot, 8f);
            Gradient(Inset(r, 2f), Fade(info.color, 0.30f), 6f, fromBottom: true);
            Border(r, selected ? Palette.UiAccent : Fade(info.color, hover ? 0.95f : 0.6f), selected ? 2.5f : 1.5f, 8f);
            Icon(Inset(r, 5f), id, alpha);
            if (count > 1) Outlined(new Rect(r.x, r.yMax - 19f, r.width - 5f, 18f), count.ToString(), 14f, Palette.UiTextLight, UiFont.Title, TextAnchor.MiddleRight);
            if (hover) Tip(id);
            return Click(r, key ?? id);
        }

        public static void EmptySlot(Rect r, bool blocked = false)
        {
            Fill(r, Fade(Palette.UiSlotEmpty, blocked ? 0.45f : 1f), 8f);
            Border(r, Fade(Palette.UiLine, blocked ? 0.2f : 0.45f), 1f, 8f);
            if (blocked) Glyph(Inset(r, r.width * 0.34f), UI.Glyph.Lock, Fade(Palette.UiLine, 0.5f));
        }

        // ---------------------------------------------------------------- controls
        /// <summary>Invisible button. A second click on the same key within a moment counts as a double click.</summary>
        public static UiClick Click(Rect r, object key = null)
        {
            int id = GUIUtility.GetControlID(FocusType.Passive);
            Event e = Event.current;
            EventType type = e.GetTypeForControl(id);
            if (type == EventType.MouseDown && Hover(r) && e.button <= 1)
            {
                GUIUtility.hotControl = id;
                e.Use();
            }
            if (type != EventType.MouseUp || GUIUtility.hotControl != id) return UiClick.None;
            GUIUtility.hotControl = 0;
            int button = e.button;
            e.Use();
            if (!Hover(r)) return UiClick.None;
            if (button == 1) return UiClick.Right;
            bool again = key != null && Equals(key, _lastClicked) && Time.unscaledTime - _lastClickTime < 0.35f;
            _lastClicked = again ? null : key;
            _lastClickTime = Time.unscaledTime;
            return again ? UiClick.Double : UiClick.Left;
        }

        /// <summary>Chunky toy button with a lip at the bottom.</summary>
        public static bool Button(Rect r, string text, Glyph glyph = UI.Glyph.None, UiButton kind = UiButton.Normal, bool enabled = true, float size = 13f, string costIcon = null)
        {
            Color face = kind switch
            {
                UiButton.Primary => Palette.UiPrimary,
                UiButton.Danger => Palette.EnemyRusher,
                UiButton.Quiet => Palette.UiPanelCard,
                _ => Palette.UiSlot
            };
            bool hover = enabled && Hover(r);
            bool down = hover && UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed;
            float a = enabled ? 1f : 0.45f, lip = Mathf.Min(3f, r.height * 0.12f), sink = down ? lip : 0f;
            if (hover) face = Color.Lerp(face, Palette.UiTextLight, 0.16f);
            Fill(r, Fade(Color.Lerp(face, Palette.UiInk, 0.55f), a), 8f);
            var top = new Rect(r.x, r.y + sink, r.width, r.height - lip);
            Fill(top, Fade(face, a), 8f);
            Gradient(top, Fade(Palette.UiTextLight, 0.16f * a), 8f);
            Border(top, Fade(Color.Lerp(face, Palette.UiTextLight, 0.35f), 0.5f * a), 1f, 8f);

            Color ink = Fade(Palette.UiTextLight, a);
            float side = size + 4f, gap = string.IsNullOrEmpty(text) ? 0f : 5f;
            float room = top.width - 10f - (glyph != UI.Glyph.None ? side + gap : 0f) - (costIcon != null ? side + 3f : 0f);
            while (Repainting && size > 8f && !string.IsNullOrEmpty(text) && TextWidth(text, size, UiFont.Bold) > room) size -= 0.5f;
            float textW = string.IsNullOrEmpty(text) ? 0f : TextWidth(text, size, UiFont.Bold);
            float x = top.center.x - (textW + (glyph != UI.Glyph.None ? side + gap : 0f) + (costIcon != null ? side + 3f : 0f)) * 0.5f;
            if (glyph != UI.Glyph.None) { Glyph(new Rect(x, top.center.y - side * 0.5f, side, side), glyph, ink); x += side + gap; }
            Text(new Rect(x, top.y, textW, top.height), text, size, ink, UiFont.Bold);
            if (costIcon != null) Icon(new Rect(x + textW + 3f, top.center.y - side * 0.5f, side, side), costIcon, a);
            return Click(r) == UiClick.Left && enabled;
        }

        public static void Keycap(Rect r, string key, float alpha = 1f)
        {
            Fill(r, Fade(Palette.SmokeGray, alpha), 5f);
            Fill(new Rect(r.x, r.y, r.width, r.height - 3f), Fade(Palette.UiTextLight, alpha), 5f);
            Text(new Rect(r.x, r.y - 1f, r.width, r.height - 2f), key, r.height * 0.6f, Fade(Palette.UiInk, alpha), UiFont.Bold, TextAnchor.MiddleCenter);
        }

        public static void Bar(Rect r, float value, Color c)
        {
            float radius = Mathf.Min(5f, r.height * 0.5f);
            Fill(r, Fade(Palette.UiInk, 0.85f), radius);
            Rect inner = Inset(r, Mathf.Min(1.5f, r.height * 0.15f));
            float w = inner.width * Mathf.Clamp01(value);
            if (w > 1f)
            {
                var fill = new Rect(inner.x, inner.y, w, inner.height);
                Fill(fill, c, Mathf.Min(radius, w * 0.5f));
                Gradient(fill, Fade(Palette.UiTextLight, 0.30f), Mathf.Min(radius, w * 0.5f));
            }
        }

        /// <summary>Bar with a knob that is dragged with the mouse, in steps of five percent.</summary>
        public static float Slider(Rect r, float value)
        {
            int id = GUIUtility.GetControlID(FocusType.Passive);
            Event e = Event.current;
            if (e.type == EventType.MouseDown && e.button == 0 && Hover(r)) { GUIUtility.hotControl = id; e.Use(); }
            bool held = GUIUtility.hotControl == id;
            if (held && e.GetTypeForControl(id) == EventType.MouseUp) { GUIUtility.hotControl = 0; e.Use(); }
            const float knob = 18f;
            if (held) value = Mathf.Clamp01(Mathf.Round((Mouse.x - r.x - knob * 0.5f) / (r.width - knob) * 20f) / 20f);
            Bar(new Rect(r.x, r.center.y - 5f, r.width, 10f), (value * (r.width - knob) + knob * 0.5f) / r.width, Palette.UiAccent);
            var k = new Rect(r.x + value * (r.width - knob), r.center.y - knob * 0.5f, knob, knob);
            Fill(k, held || Hover(r) ? Palette.UiTextLight : Palette.UiAccent, knob * 0.5f);
            Border(k, Palette.UiInk, 1.5f, knob * 0.5f);
            return value;
        }

        /// <summary>Scroll area with a slim bar of its own. Returns the new offset; call <see cref="EndScroll"/> after the content.</summary>
        public static float BeginScroll(Rect view, float offset, float contentHeight)
        {
            float max = Mathf.Max(0f, contentHeight - view.height);
            if (max > 0f)
            {
                var track = new Rect(view.xMax - 7f, view.y, 7f, view.height);
                float size = Mathf.Max(26f, view.height * view.height / contentHeight);
                int id = GUIUtility.GetControlID(FocusType.Passive);
                Event e = Event.current;
                if (e.type == EventType.MouseDown && e.button == 0 && track.Contains(Mouse)) { GUIUtility.hotControl = id; e.Use(); }
                if (e.GetTypeForControl(id) == EventType.MouseUp && GUIUtility.hotControl == id) { GUIUtility.hotControl = 0; e.Use(); }
                if (GUIUtility.hotControl == id) offset = (Mouse.y - view.y - size * 0.5f) / (view.height - size) * max;
                if (e.type == EventType.ScrollWheel && view.Contains(Mouse)) { offset += e.delta.y * 18f; e.Use(); }
                offset = Mathf.Clamp(offset, 0f, max);
                Fill(track, Fade(Palette.UiInk, 0.7f), 3.5f);
                Fill(new Rect(track.x + 1f, view.y + (view.height - size) * offset / max, 5f, size), GUIUtility.hotControl == id || track.Contains(Mouse) ? Palette.UiAccent : Palette.UiLine, 2.5f);
            }
            else offset = 0f;
            _mouseInView = view.Contains(Mouse);
            _origin = view.position - new Vector2(0f, Mathf.Round(offset * Scale) / Scale);
            GUI.BeginClip(Px(view), new Vector2(0f, -Mathf.Round(offset * Scale)), Vector2.zero, false);
            return offset;
        }

        public static void EndScroll()
        {
            GUI.EndClip();
            _origin = Vector2.zero;
            _mouseInView = true;
        }

        // ---------------------------------------------------------------- tooltip
        public static void Tip(string itemId, params string[] hints)
        {
            if (!Repainting || !TipsEnabled) return;
            _tipId = itemId;
            _tipText = null;
            _tipHints = hints;
        }

        public static void TipText(string text)
        {
            if (!Repainting) return;
            _tipId = null;
            _tipText = text;
        }

        /// <summary>Call last: draws the card for whatever the mouse is on.</summary>
        public static void DrawTip()
        {
            if (!Repainting || (_tipId == null && _tipText == null)) return;
            Vector2 m = Mouse;
            if (_tipText != null)
            {
                float tw = TextWidth(_tipText, 12f) + 20f;
                var box = new Rect(Mathf.Min(m.x + 16f, W - tw - 8f), Mathf.Min(m.y + 18f, H - 36f), tw, 28f);
                Panel(box, 7f);
                Text(new Rect(box.x + 10f, box.y, tw, box.height), _tipText, 12f, Palette.UiTextLight);
                return;
            }

            ItemInfo info = ItemInfo.Of(_tipId);
            const float pad = 12f, row = 18f;
            float w = Mathf.Max(170f, TextWidth(info.name, 16f, UiFont.Title), TextWidth(info.kind, 11f));
            foreach (var l in info.lines) w = Mathf.Max(w, TextWidth(l.text, 12f) + 20f);
            foreach (string h in _tipHints) w = Mathf.Max(w, TextWidth(h, 11f));
            w = Mathf.Min(w, 330f) + pad * 2f;
            float height = pad * 2f + 38f + info.lines.Count * row + (info.value > 0 ? row + 2f : 0f) + (_tipHints.Length > 0 ? _tipHints.Length * 15f + 6f : 0f);
            float x = m.x + 18f + w > W - 6f ? m.x - w - 12f : m.x + 18f;
            var r = new Rect(Mathf.Max(6f, x), Mathf.Clamp(m.y + 14f, 6f, H - height - 6f), w, height);
            Panel(r, 9f);
            Fill(new Rect(r.x + 9f, r.y + 1f, r.width - 18f, 3f), info.color, 1.5f);

            float y = r.y + pad - 1f, inner = w - pad * 2f;
            FitText(new Rect(r.x + pad, y, inner, 21f), info.name, 16f, Color.Lerp(info.color, Palette.UiTextLight, 0.35f), UiFont.Title);
            Text(new Rect(r.x + pad, y + 20f, inner, 14f), info.kind, 11f, Palette.UiTextMuted);
            y += 39f;
            foreach (var l in info.lines)
            {
                Glyph(new Rect(r.x + pad, y + 2f, 14f, 14f), l.glyph, Palette.UiAccent);
                FitText(new Rect(r.x + pad + 20f, y, inner - 20f, row), l.text, 12f, Palette.UiTextLight);
                y += row;
            }
            if (info.value > 0)
            {
                Icon(new Rect(r.x + pad - 1f, y + 1f, 16f, 16f), "ui_cash");
                Text(new Rect(r.x + pad + 20f, y, inner, row), info.value.ToString(), 13f, Palette.UiAccent, UiFont.Bold);
                y += row + 2f;
            }
            if (_tipHints.Length > 0) y += 4f;
            foreach (string h in _tipHints)
            {
                Text(new Rect(r.x + pad, y, inner, 15f), h, 11f, Palette.UiTextMuted);
                y += 15f;
            }
        }
    }
}
