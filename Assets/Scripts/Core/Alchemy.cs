using System;

namespace CelestialFarm
{
    public enum Formula { Ascent, Renewal, Beast, Warding, Dew, Gale }
    public enum Batch { None, Failed, Ordinary, Perfect }

    // An attempt lives only while the fire is on. Recheck and settle everything once, at the instant of sealing.
    public sealed class Alchemy
    {
        public const int Count = 6, Mastery = 3;
        public const float Duration = 7;
        static readonly string[] Names = { "Đột Phá Đan", "Chuyển Đạo Đan", "Ngự Linh Hoàn", "Kim Cương Đan", "Ngọc Lộ", "Tật Phong Đan" };
        public static readonly string[] Effects = {
            "Mở thử thách độ kiếp khi tu vi đầy.", "Đổi đạo và hoàn điểm kỹ năng.",
            "Thêm 3 mật linh để dưỡng thú.", "Khiên giảm sát thương trong 90 giây.",
            "Tăng chất lượng và tu vi trong 3 phút.", "Tăng tốc lớn của cây gấp 4 trong 45 giây."
        };
        static readonly int[,] Costs = { { 3, 2, 1, 1 }, { 2, 1, 2, 2 }, { 2, 1, 0, 0 }, { 1, 2, 1, 1 }, { 2, 0, 2, 0 }, { 0, 3, 2, 1 } };
        readonly FarmState s;
        Journey J => s.journey;
        public Formula Recipe { get; private set; }
        public int Catalyst { get; private set; } = -1;
        public bool Running { get; private set; }
        public float TimeLeft { get; private set; }
        public float Heat { get; private set; }
        public float InZone { get; private set; }
        public float Center => 51 + 4 * ((int)Recipe % 3) + (TimeLeft < 3.5f ? 8 : 0);
        public float Width => 12 + (J.Skill(PathKind.Elixir, 0) ? 7 : 0) + (J.With(Spirit.Phoenix) ? 4 : 0) +
            (J.path == PathKind.Elixir && J.techniqueTime > 0 ? 8 : 0);
        public bool InRange => Math.Abs(Heat - Center) <= Width;
        public Batch Result { get; private set; }
        // 0 to 100, the mark of the last batch at a contest.
        public int Points { get; private set; }
        public int Needed => J.Skill(PathKind.Elixir, 1) ? 2 : Mastery;
        public Alchemy(FarmState state) => s = state;

        static readonly string[] GateNames = {
            "Trúc Cơ Đan", "Kết Kim Đan", "Ngưng Anh Đan", "Hóa Thần Đan", "Luyện Hư Đan",
            "Hợp Thể Đan", "Đại Thừa Đan", "Độ Kiếp Đan", "Chân Tiên Đan", "Tiên Đế Đan"
        };

        public string Name(Formula recipe) => recipe == Formula.Ascent && s.level < Cultivator.MaxLevel ?
            GateNames[(s.level - 1) / 20] : Names[(int)recipe];

        public int Need(Formula recipe, int material) => Costs[(int)recipe, material];
        public bool Enough(Formula recipe, int catalyst = -1)
        {
            int i = (int)recipe;
            if (!s.IsPlaying || i < 0 || i >= Count || J.cores < Costs[i, 3] || catalyst < -1 || catalyst >= Herbs.Count) return false;
            for (int k = 0; k < 3; k++) if (s.stock[k] < Costs[i, k] + (k == catalyst ? 1 : 0)) return false;
            return catalyst < 3 || s.stock[catalyst] > 0;
        }

        public int Spare(Formula recipe, int kind) =>
            Math.Max(0, s.stock[kind] - (kind < 3 ? Need(recipe, kind) : 0));

        public static float Aid(int kind) => kind < 0 ? 0 : .7f + .25f * (int)Herbs.All[kind].Rank;

        public bool Start(Formula recipe, int catalyst = -1, bool automatic = false)
        {
            if (Running || !Enough(recipe, catalyst) || (automatic && J.mastery[(int)recipe] < Needed)) return false;
            Recipe = recipe;
            Catalyst = catalyst;
            TimeLeft = Duration;
            InZone = 0;
            Heat = 40;
            Running = true;
            Result = Batch.None;
            if (automatic) Finish(true);
            return true;
        }

        public void Cancel() { Running = false; }

        public void Tick(float seconds, bool flame)
        {
            if (!Running || !(seconds > 0)) return;
            for (float left = Math.Min(seconds, TimeLeft); left > 0 && Running;)
            {
                float dt = Math.Min(left, .025f);
                Heat = Math.Min(100, Math.Max(0, Heat + (flame ? 31 : -18) * dt));
                if (InRange) InZone += dt;
                TimeLeft -= dt;
                left -= dt;
                if (TimeLeft <= .0001f) Finish(false);
            }
        }

        public Batch Seal()
        {
            if (!Running || TimeLeft > 3) return Batch.None;
            return Finish(false);
        }

        int GradeSum(int kind, int count)
        {
            int points = 0;
            for (int g = 0; g < 4 && count > 0; g++)
            {
                int n = Math.Min(count, Produce.Qty(s, kind, g));
                points += g * n;
                count -= n;
            }
            return points;
        }

        Batch Finish(bool auto)
        {
            Running = false;
            if (!Enough(Recipe, Catalyst)) return Result = Batch.None;
            int i = (int)Recipe, grades = 0;
            for (int k = 0; k < 3; k++)
            {
                int n = Costs[i, k];
                grades += GradeSum(k, n);
                Produce.Value(s, k, n, true);
            }
            if (Catalyst >= 0)
            {
                grades += GradeSum(Catalyst, 1);
                Produce.Value(s, Catalyst, 1, true);
            }
            J.cores -= Costs[i, 3];
            float aid = Math.Min(1, grades * .12f) + Aid(Catalyst) +
                (J.With(Spirit.Phoenix) ? .35f : 0);
            float score = InZone + aid + (InRange ? .5f : 0);
            Result = auto ? Batch.Ordinary : score >= 5.6f && InRange ? Batch.Perfect : score >= 2.7f ? Batch.Ordinary : Batch.Failed;
            Points = auto ? 0 : Math.Max(1, Math.Min(100, (int)(score * 12)));
            if (Result == Batch.Failed) { J.failed++; return Result; }
            if (!auto) J.mastery[i]++;
            J.mixed++;
            int amount = Result == Batch.Perfect ? 2 : 1;
            if (Result == Batch.Perfect) J.perfect++;
            if (J.Skill(PathKind.Elixir, 2) && s.Chance(.4f)) amount++;
            switch (Recipe)
            {
                case Formula.Ascent: J.keys += amount; break;
                case Formula.Renewal: J.changes += amount; break;
                case Formula.Beast: J.nectar += 3 * amount; break;
                case Formula.Warding: J.spectral = Math.Max(J.spectral, 90 * amount); break;
                case Formula.Dew:
                    J.tea = Math.Max(J.tea, 180 * amount);
                    J.focus = Math.Max(J.focus, 180 * amount);
                    break;
                case Formula.Gale: J.haste = Math.Max(J.haste, 45 * amount); break;
            }
            J.pillsMade += amount;
            if (!auto) Phenomena.Judge(s, Points);
            return Result;
        }
    }
}
