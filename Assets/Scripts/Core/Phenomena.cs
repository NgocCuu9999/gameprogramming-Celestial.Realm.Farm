using System;

namespace CelestialFarm
{
    // Draw without replacement so every event can be seen before a repeat.
    public sealed class Phenomena
    {
        public static readonly string[] Names = { "Bình yên", "Huyết Nguyệt", "Thiên Thạch", "Thương nhân thần bí",
            "Linh Khí Bạo Phát", "Thần Thú Giáng Lâm", "Đại Hội Luyện Đan", "Ma Khí Xâm Nhập" };
        public static readonly string[] Notes = {
            "Dược cốc đang yên ổn. Kỳ ngộ kế tiếp sẽ tự tới, bạn cũng có thể thắp hương để mời sớm.", "Quái mạnh, rơi thêm yêu đan. Tưới cây để đón ánh trăng đỏ.",
            "Thiên thạch rơi gần sân. Đến gần nhặt tinh quặng.", "Pháp bảo có ấn Vân Du mạnh hơn một bậc khi trang bị, kể cả khi đã rèn tối đa. Mỗi món mua một lần.",
            "Cây lớn nhanh hơn 65%, dễ lên phẩm và có hạt lai.", "Một linh thú muốn kết duyên miễn phí. Chọn thu phục trước khi hết giờ.",
            "Ba đan sư đã nộp bài. Mẻ đan luyện tay tốt nhất của bạn sẽ được chấm điểm và xếp hạng cùng họ.",
            "Hạ ba yêu quái trước khi hết giờ để nhận thưởng. Mỗi đợt sau đến nhanh hơn."
        };
        public static readonly string[] Rivals = { "Tiểu Dược", "Thanh Hà", "Cổ Đan Sư" };
        // Between the beds, so that neither the stone nor a click on it covers a plot.
        public const float MeteorX = -.8f, MeteorY = -2.95f;
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        public Phenomena(Farm farm) => f = farm;
        public bool Meteor => J.festival == Festival.Meteor && (J.stockFlags & 1) == 0;
        public int Offer => Herbs.Secret + J.eventCycle % 12;
        public string Title => Names[(int)J.festival];
        public static int Duration(Festival kind) => kind == Festival.Invasion ? 85 : 60;

        public bool Begin(Festival kind)
        {
            if (!S.IsPlaying || J.Trial || J.raid != RaidPhase.None || J.festival != Festival.None || kind <= Festival.None || kind > Festival.Invasion) return false;
            J.festival = kind;
            J.eventBag |= 1 << ((int)kind - 1);
            J.eventLeft = Duration(kind);
            J.stockFlags = J.killsInEvent = J.contestBest = 0;
            J.eventCycle++;
            J.eventsSeen |= 1 << ((int)kind - 1);
            if (kind == Festival.Trader)
            {
                J.rareItem = S.Dice(Companions.Relics.Length);
                for (int n = 0; n < Companions.Relics.Length && J.Marked(J.rareItem); n++)
                    J.rareItem = (J.rareItem + 1) % Companions.Relics.Length;
            }
            if (kind == Festival.Visitor)
            {
                J.visitor = 1 + S.Dice(5);
                for (int n = 0; n < 5 && J.Has((Spirit)J.visitor); n++) J.visitor = J.visitor % 5 + 1;
            }
            if (kind == Festival.Invasion) S.threatIn = 1;
            return true;
        }

        public string Invite()
        {
            if (!S.IsPlaying || J.Trial || J.raid != RaidPhase.None || J.festival != Festival.None || S.harvests == 0)
                return "Chưa thể thắp hương lúc này.";
            if (J.incense == 0 && J.cores < 2) return "Cần một nén hương hoặc hai yêu đan.";
            if (J.incense > 0) J.incense--; else J.cores -= 2;
            Draw();
            return "Đã gọi sự kiện " + Title + ".";
        }

        void Draw()
        {
            if (J.eventBag == 127) J.eventBag = 0;
            int available = 127 & ~J.eventBag;
            if (S.level < 3 && (available & 63) != 0) available &= 63;
            int choice = S.Dice(Journey.Bits(available));
            for (int i = 0; i < 7; i++)
                if ((available & (1 << i)) != 0 && choice-- == 0) { Begin((Festival)(i + 1)); return; }
        }

        public string Collect()
        {
            if (!S.IsPlaying || !Meteor) return "Đã nhặt thiên thạch.";
            float dx = S.playerX - MeteorX, dy = S.playerY - MeteorY;
            if (dx * dx + dy * dy > 3.24f) return "Đến gần tảng đá sáng ở sân giữa vườn.";
            J.stockFlags |= 1;
            J.ore += 6;
            J.incense++;
            return "Thiên thạch  ·  +6 tinh quặng và 1 nén hương.";
        }

        public string Visit()
        {
            if (!S.IsPlaying || J.festival != Festival.Visitor || (J.stockFlags & 1) != 0) return "Chưa có linh thú ghé thăm.";
            J.stockFlags |= 1;
            if (!J.Has((Spirit)J.visitor)) return f.Pets.Tame((Spirit)J.visitor);
            J.nectar += 5;
            return "Linh thú tặng bạn 5 mật linh.";
        }

        public string Trade(int index)
        {
            if (!S.IsPlaying || J.festival != Festival.Trader || index < 0 || index > 3 || (index == 3 && J.Marked(J.rareItem)) || (J.stockFlags & (1 << index)) != 0)
                return "Món này đã bán hết.";
            int cost = Price(index);
            if (S.stones < cost) return "Chưa đủ nguyên thạch.";
            S.stones -= cost;
            J.stockFlags |= 1 << index;
            if (index == 0) Lineage.Discover(S, Offer);
            if (index == 1) J.ore += 4;
            if (index == 2) J.incense += 2;
            if (index == 3)
            {
                int i = J.rareItem;
                J.enchanted |= 1 << i;
                J.forge[i] = Math.Max(J.forge[i], 1);
                if (Journey.Bits(J.equipped) < 3) J.equipped |= 1 << i;
                return Companions.Relics[i] + " đã có ấn Vân Du. Mở Pháp bảo để xem.";
            }
            return "Đã nhận hàng của Vân Du.";
        }

        public static int Price(int index) => index == 0 ? 100 : index == 1 ? 75 : index == 2 ? 45 : 680;

        public void Tick(float seconds)
        {
            J.tea = Math.Max(0, J.tea - seconds);
            J.focus = Math.Max(0, J.focus - seconds);
            J.spectral = Math.Max(0, J.spectral - seconds);
            if (J.Trial || S.harvests == 0 || J.raid != RaidPhase.None) return;
            if (J.festival == Festival.None)
            {
                // The great demons go first. They wait for a running event, and the next event waits for them.
                if (Raid.Due(S)) return;
                J.eventIn = Math.Max(0, J.eventIn - seconds);
                if (J.eventIn <= 0) Draw();
                return;
            }
            J.eventLeft = Math.Max(0, J.eventLeft - seconds);
            if (J.eventLeft <= 0)
            {
                J.festival = Festival.None;
                J.eventIn = 48 + S.Dice(29);
                J.stockFlags = 0;
            }
        }

        // A rival is better than the one before and scores differently at every contest.
        public static int Rival(FarmState s, int index) => 36 + 17 * index + (s.journey.eventCycle * 7 + index * 5) % 13;

        static int Beaten(FarmState s, int points)
        {
            int count = 0;
            for (int i = 0; i < Rivals.Length; i++) if (points > Rival(s, i)) count++;
            return count;
        }

        // 1 is the best place. Without a batch the player stands behind everyone.
        public static int Place(FarmState s) => Rivals.Length + 1 - Beaten(s, s.journey.contestBest);

        // Every rival left behind pays once. A second, better batch only adds the difference.
        public static void Judge(FarmState s, int points)
        {
            var j = s.journey;
            if (j.festival != Festival.Contest || points <= j.contestBest) return;
            int before = j.contestBest == 0 ? 0 : 1 + Beaten(s, j.contestBest), after = 1 + Beaten(s, points), steps = after - before;
            j.contestBest = points;
            j.ore += steps;
            s.stones = Math.Min(FarmState.MaxStones, s.stones + 50 * steps);
            s.AddScore(100 * steps);
            if (steps == 0 || after <= Rivals.Length) return;
            j.contests++;
            j.incense++;
        }

        public static void Defeat(FarmState s)
        {
            var j = s.journey;
            if (j.festival != Festival.Invasion || j.killsInEvent >= 3) return;
            j.killsInEvent++;
            if (j.killsInEvent < 3) { s.threatIn = 3; return; }
            j.peaceful++;
            j.incense++;
            j.ore += 4;
            s.AddScore(500);
            s.stones = Math.Min(FarmState.MaxStones, s.stones + 150);
            j.eventLeft = Math.Min(j.eventLeft, 8);
        }
    }
}
