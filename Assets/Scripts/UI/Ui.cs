using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Everything is drawn on sheets of 1600 x 900 units, with offsets from the top left corner. A sheet lies in the middle
    // of the window or against one of its edges, so a panel near an edge stays there in a window of any shape.
    public static class Ui
    {
        public const float Width = 1600, Height = 900, Narrow = 1400;
        public static readonly Color Deep = Art.ColorOf("112F32"), Dark = Art.ColorOf("123F40"),
            Teal = Art.ColorOf("196856"), Jade = Art.ColorOf("248568"), Mint = Art.ColorOf("A3F1C8"),
            Gold = Art.ColorOf("F2CA7B"), LightGold = Art.ColorOf("FFDF94"), Parchment = Art.ColorOf("FFF3D5"),
            Paper = Art.ColorOf("F8E6BE"), Ink = Art.ColorOf("233F38"), Pale = Art.ColorOf("DBEBDA"),
            Stone = Art.ColorOf("597165"), Red = Art.ColorOf("B14A36"), Coral = Art.ColorOf("FF8970"),
            Silver = Art.ColorOf("BDCEC0"), Line = Art.ColorOf("DAB377"), Cream = Art.ColorOf("FFF8E5");
        static Font normal, bold, title;
        public static Font Normal => normal ? normal : normal = Resources.Load<Font>("Fonts/BeVietnamPro-Medium");
        public static Font Bold => bold ? bold : bold = Resources.Load<Font>("Fonts/BeVietnamPro-Bold");
        public static Font Title => title ? title : title = Resources.Load<Font>("Fonts/Lora");

        public static Color Alpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);

        public static RectTransform Layer(string name, int order = 0)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = obj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = order;
            var scale = obj.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // The window always shows at least 1400 x 900 units. In 16:9 that makes exactly one sheet.
            scale.referenceResolution = new Vector2(Narrow, Height);
            scale.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return Sheet(obj.transform, "Layout", .5f, .5f);
        }

        // x: 0 left, 1 right. y: 0 bottom, 1 top. Halves are the middle.
        public static RectTransform Sheet(Transform canvas, string name, float x, float y)
        {
            var sheet = Rect(canvas, name, 0, 0, Width, Height);
            sheet.anchorMin = sheet.anchorMax = sheet.pivot = new Vector2(x, y);
            sheet.anchoredPosition = Vector2.zero;
            return sheet;
        }

        // Larger than any window, for shades behind dialogs and between scenes.
        public static Image Cover(Transform sheet, string name, Color color, bool target = false) =>
            Image(sheet, name, null, -3200, -3200, 8000, 7300, color, target);

        // Lets the parts of a finished panel follow when its size is changed later.
        public static void Elastic(RectTransform panel)
        {
            var size = panel.sizeDelta;
            foreach (RectTransform part in panel)
            {
                Vector2 at = part.anchoredPosition, own = part.sizeDelta;
                part.anchorMin = Vector2.zero;
                part.anchorMax = Vector2.one;
                part.offsetMin = new Vector2(at.x, size.y + at.y - own.y);
                part.offsetMax = new Vector2(at.x + own.x - size.x, at.y);
            }
        }

        public static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = Vector2.up;
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(width, height);
            return rt;
        }

        public static void CenterPivot(RectTransform rt)
        {
            var size = rt.sizeDelta;
            rt.pivot = new Vector2(.5f, .5f);
            rt.anchoredPosition += new Vector2(size.x / 2, -size.y / 2);
        }

        public static Image Image(Transform parent, string name, Sprite sprite, float x, float y, float w, float h,
            Color color, bool target = false)
        {
            var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = target;
            if (sprite && sprite.border.sqrMagnitude > 0)
            {
                img.type = UnityEngine.UI.Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 100f / sprite.pixelsPerUnit;
            }
            return img;
        }

        public static Image IconImage(Transform parent, Sprite sprite, float x, float y, float size) =>
            Image(parent, sprite.name, sprite, x, y, size, size, Color.white);

        public static Image Box(Transform parent, float x, float y, float w, float h, Color color, bool small = false) =>
            Image(parent, "Box", small ? Art.Pill : Art.Panel, x, y, w, h, color);

        // Caps are always half the height, so thin bars keep round ends at any length.
        public static Image Capsule(Transform parent, float x, float y, float w, float h, Color color)
        {
            var img = Image(parent, "Capsule", Art.Capsule, x, y, w, h, color);
            img.pixelsPerUnitMultiplier = 100f / h;
            return img;
        }

        public static Text Label(Transform parent, string value, float x, float y, float w, float h,
            int size, Color color, bool strong = false, TextAnchor align = TextAnchor.MiddleLeft, bool heading = false)
        {
            var text = Rect(parent, "Text", x, y, w, h).gameObject.AddComponent<Text>();
            text.raycastTarget = false;
            text.font = heading ? Title : strong ? Bold : Normal;
            text.fontSize = size;
            text.text = value;
            text.supportRichText = false;
            text.alignment = align;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.lineSpacing = 1.02f;
            return text;
        }

        public static Text Center(Transform parent, string value, float x, float y, float w, float h,
            int size, Color color, bool strong = false, bool heading = false) =>
            Label(parent, value, x, y, w, h, size, color, strong, TextAnchor.MiddleCenter, heading);

        public static void Fit(Text label, int minimum)
        {
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextMinSize = minimum;
            label.resizeTextForBestFit = true;
            label.verticalOverflow = VerticalWrapMode.Truncate;
        }

        // How wide a sentence is on one line at the full size of its label.
        public static float Length(Text label, string sentence)
        {
            var settings = label.GetGenerationSettings(Vector2.zero);
            settings.resizeTextForBestFit = false;
            return label.cachedTextGeneratorForLayout.GetPreferredWidth(sentence, settings) / label.pixelsPerUnit;
        }

        // Two lines of about the same length. A message in parts is broken between two of them, a sentence between two words,
        // if possible where it pauses anyway.
        public static string Halves(string message)
        {
            foreach (string gap in new[] { "  ·  ", " " })
            {
                int best = -1;
                float middle = (message.Length - gap.Length) / 2f, least = float.MaxValue;
                for (int at = message.IndexOf(gap); at >= 0; at = message.IndexOf(gap, at + 1))
                {
                    float cost = Mathf.Abs(at - middle) - (at > 0 && ",.!?".IndexOf(message[at - 1]) >= 0 ? 5 : 0);
                    if (cost >= least) continue;
                    least = cost;
                    best = at;
                }
                if (best >= 0) return message.Substring(0, best) + "\n" + message.Substring(best + gap.Length);
            }
            return message;
        }

        public static void Shadow(Graphic item, Color color, float x = 0, float y = -3)
        {
            var shadow = item.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = new Vector2(x, y);
        }

        public static RectTransform Frame(Transform parent, string name, float x, float y, float w,
            float h, bool paper = false, bool small = false)
        {
            var panel = Rect(parent, name, x, y, w, h);
            var corner = small ? Art.Pill : Art.Panel;
            Image(panel, "Shadow", corner, 0, 5, w, h, Alpha(Deep, .4f));
            Image(panel, "Rim", corner, 0, 0, w, h, Deep, true);
            Image(panel, "Gold", corner, 2, 2, w - 4, h - 4, Line);
            Image(panel, "Inset", corner, 4, 4, w - 8, h - 8, paper ? Parchment : Dark);
            if (!small)
                Image(panel, "Glint", Art.Sparkle, w / 2 - 9, -7, 18, 18, LightGold);
            return panel;
        }

        public static Button Bind(Image target, Action action)
        {
            target.raycastTarget = true;
            var button = target.gameObject.AddComponent<Button>();
            button.targetGraphic = target;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var colors = ColorBlock.defaultColorBlock;
            colors.highlightedColor = new Color(1.16f, 1.16f, 1.12f);
            colors.pressedColor = new Color(.78f, .83f, .82f);
            colors.fadeDuration = .07f;
            colors.disabledColor = new Color(.73f, .78f, .73f, .84f);
            button.colors = colors;
            button.onClick.AddListener(() =>
            {
                if (GameSession.Current && GameSession.Current.Loading) return;
                SoundBus.Play(Cue.Click);
                action();
            });
            return button;
        }

        public static Button Button(Transform p, string name, string label, float x, float y, float w, float h,
            Action action, Color? fill = null, Color? ink = null, int size = 23, Sprite icon = null)
        {
            var bg = Image(p, name, h < 58 ? Art.Pill : Art.Panel, x, y, w, h, fill ?? Teal, true);
            Shadow(bg, Alpha(Deep, .38f), 0, -3);
            float pad = icon ? h * .72f : 0;
            if (icon) IconImage(bg.transform, icon, 10, (h - pad) / 2, pad);
            var text = Center(bg.transform, label, pad + 5, -1, w - pad - 10, h, size, ink ?? Cream, true);
            Fit(text, Mathf.Max(12, size - 5));
            return Bind(bg, action);
        }

        // An action with nothing to act on fades as a whole. Tinting only the plate looked the same as enabled.
        public static void Available(Button button, bool available)
        {
            button.interactable = available;
            if (!available) button.gameObject.AddComponent<CanvasGroup>().alpha = .42f;
        }

        public static Text Key(Transform parent, string hotkey, float x, float y, float width = 29)
        {
            Box(parent, x, y, width, 26, Deep, true);
            return Center(parent, hotkey, x, y - 1, width, 26, 16, Cream, true);
        }

        public static void Divider(Transform p, float x, float y, float w)
        {
            Image(p, "Rule", null, x, y, w, 2, Alpha(Line, .65f));
            Image(p, "Ornament", Art.Sparkle, x + w / 2 - 9, y - 8, 18, 18, Line);
        }

        public static InputField Field(Transform p, string name, string hint, float x, float y, float w, bool password)
        {
            var bg = Image(p, name, Art.Pill, x, y, w, 57, Cream, true);
            var text = Label(bg.transform, "", 17, 0, w - 34, 57, 22, Ink);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            var input = bg.gameObject.AddComponent<InputField>();
            input.textComponent = text;
            input.targetGraphic = bg;
            var placeholder = Label(bg.transform, hint, 17, 0, w - 34, 57, 19, Stone);
            input.placeholder = placeholder;
            input.contentType = password ? InputField.ContentType.Password : InputField.ContentType.Standard;
            input.asteriskChar = '*';
            input.characterLimit = password ? 64 : 20;
            input.caretWidth = 2;
            input.customCaretColor = true;
            input.caretColor = Teal;
            input.selectionColor = Alpha(Jade, .3f);
            input.navigation = new Navigation { mode = Navigation.Mode.None };
            return input;
        }

        // 12.345 and 1,5 tr, the way numbers are written in Vietnamese.
        public static string Number(long n) => n < 1000000
            ? n.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.')
            : (n / 1000000.0).ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',') + " tr";

        static readonly Color[] Bright =
        {
            Art.ColorOf("CFE8BE"), Art.ColorOf("86D6FF"), Art.ColorOf("D9ABFF"), Art.ColorOf("FFCB66"), Art.ColorOf("FFA0A0")
        }, Printed =
        {
            Art.ColorOf("3F6B33"), Art.ColorOf("1B6C9C"), Art.ColorOf("7438AC"), Art.ColorOf("9A5C08"), Art.ColorOf("B32B39")
        };

        // Colour of a rank on dark panels or on paper. Herbs and monsters share the five steps.
        public static Color Tone(int rank, bool paper = false) => paper ? Printed[rank] : Bright[rank];

        public static Button Chip(Transform p, string name, string label, float x, float y, float w, float h, bool chosen,
            Action action, int size = 18, Sprite icon = null) =>
            Button(p, name, label, x, y, w, h, action, chosen ? Teal : Line, chosen ? Cream : Ink, size, icon);

        // A line of feedback. Refusals are red.
        public static Text Notice(Transform p, string text, float x, float y, float w, float h, int size = 19)
        {
            bool refused = text.Contains("Chưa") || text.Contains("Không") || text.Contains("Hết");
            var label = Center(p, text, x, y, w, h, size, refused ? Red : Teal, true);
            Fit(label, 13);
            return label;
        }

        public static void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var obj = parent.GetChild(i).gameObject;
                obj.SetActive(false);
                UnityEngine.Object.Destroy(obj);
            }
        }

        public static bool MouseOverUi(bool clicking)
        {
            var events = EventSystem.current;
            if (!events) return false;
            if (!clicking) return events.IsPointerOverGameObject();
            // Input and the EventSystem can update in either order. A click needs this frame's target.
            var hits = new System.Collections.Generic.List<RaycastResult>();
            events.RaycastAll(new PointerEventData(events) { position = Controls.Pointer }, hits);
            return hits.Count != 0;
        }
    }
}
