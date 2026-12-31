using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // The unfilled track stays visible, so a glance tells how much is left and not only how much is done.
    public sealed class Meter
    {
        readonly RectTransform fill;
        readonly Image tone;
        readonly float width, height;

        public Meter(Transform parent, float x, float y, float w, float h, Color tint, Color? track = null)
        {
            width = w;
            height = h;
            Ui.Capsule(parent, x, y, w, h, track ?? Ui.Alpha(Ui.Pale, .24f));
            tone = Ui.Capsule(parent, x, y, w, h, tint);
            fill = tone.rectTransform;
            Set(0);
        }

        public Color Tint { set => tone.color = value; }

        // Anything above zero is at least a full dot, because a rounded bar cannot be thinner than its caps.
        public void Set(float amount)
        {
            float next = amount > 0 ? Mathf.Lerp(height, width, amount) : 0;
            if (Mathf.Abs(fill.sizeDelta.x - next) > .025f)
                fill.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, next);
        }
    }
}
