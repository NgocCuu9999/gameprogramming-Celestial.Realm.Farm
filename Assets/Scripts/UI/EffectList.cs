using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Everything that runs for a while: medicine, tea, powers and a slowing web. Hover for a description.
    public sealed class EffectList
    {
        sealed class Effect
        {
            public Func<string> name;
            public Func<float> left;
            public RectTransform chip;
            public Text time;
        }

        const int Columns = 6;
        const float Left = 24, Top = 112, Wide = 44, High = 50, StepX = 48, StepY = 54;
        readonly List<Effect> effects = new List<Effect>();
        public RectTransform Panel { get; }
        public string Hint { get; private set; }

        public EffectList(FarmState state, Transform sheet)
        {
            var j = state.journey;
            Panel = Ui.Rect(sheet, "Effects", Left, Top, Wide, High);
            Add(Art.Symbol(Glyph.Insight), "Tu vi +50%", () => state.buffs[(int)Brew.Insight]);
            Add(Art.Symbol(Glyph.Power), "Công +30%", () => state.buffs[(int)Brew.Might]);
            Add(Art.Symbol(Glyph.Root), "Cây lớn +50%", () => state.buffs[(int)Brew.Bloom]);
            Add(Art.Symbol(Glyph.Gale), "Cây lớn ×4", () => j.haste);
            Add(Art.Crop(Herbs.Classic), "Dễ lên phẩm", () => j.tea);
            Add(Art.Crop(Herbs.Classic + 8), "Tu vi +30%", () => j.focus);
            Add(Art.Symbol(Glyph.Guard), "Kim cương hộ thể", () => j.spectral);
            Add(Art.Gift(Rite.Blades), "Phi kiếm", () => j.blades);
            Add(Art.Gift(Rite.Clone), "Phân thân", () => j.copy);
            Add(Art.Gift(Rite.Union), "Hợp thể", () => j.fusion);
            Add(Art.Symbol(Glyph.Star), "", () => j.techniqueTime, () => j.path == PathKind.None ? "" : Ascension.Skills[(int)j.path - 1, 3]);
            Add(Art.SpiritArt(45), "Bị làm chậm", () => j.snare, null, true);
            Panel.gameObject.SetActive(false);
        }

        void Add(Sprite icon, string name, Func<float> left, Func<string> changing = null, bool harmful = false)
        {
            var chip = Ui.Rect(Panel, "Effect " + effects.Count, 0, 0, Wide, High);
            Ui.Box(chip, 0, 0, Wide, High, Ui.Alpha(harmful ? Ui.Red : Ui.Dark, .92f), true).raycastTarget = true;
            Ui.IconImage(chip, icon, 7, 1, 30);
            var time = Ui.Center(chip, "", 1, 29, Wide - 2, 19, 14, Ui.LightGold, true);
            Ui.Fit(time, 11);
            effects.Add(new Effect { name = changing ?? (() => name), left = left, chip = chip, time = time });
        }

        public void Refresh()
        {
            int count = 0;
            Hint = null;
            foreach (var effect in effects)
            {
                float left = effect.left();
                bool on = left > 0;
                if (effect.chip.gameObject.activeSelf != on) effect.chip.gameObject.SetActive(on);
                if (!on) continue;
                effect.chip.anchoredPosition = new Vector2(count % Columns * StepX, -(count / Columns) * StepY);
                effect.time.text = Herbs.Time(left);
                if (RectTransformUtility.RectangleContainsScreenPoint(effect.chip, Controls.Pointer))
                    Hint = effect.name() + "  ·  Còn " + effect.time.text;
                count++;
            }
            if (Panel.gameObject.activeSelf != count > 0) Panel.gameObject.SetActive(count > 0);
            Panel.sizeDelta = new Vector2(Wide + Mathf.Min(Columns - 1, Mathf.Max(count - 1, 0)) * StepX, High + Mathf.Max(count - 1, 0) / Columns * StepY);
        }
    }
}
