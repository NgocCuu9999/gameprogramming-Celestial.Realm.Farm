using System;

namespace CelestialFarm
{
    // A gate only opens on request. Saved warning coordinates let a paused trial resume at the same strike.
    public sealed class Ascension
    {
        public static readonly string[] Paths = { "Chưa chọn đạo", "Kiếm Tu", "Đan Tu", "Mộc Tu", "Trận Tu", "Ngự Thú Sư" };
        public static readonly string[,] Skills = {
            { "Kiếm khí", "Đoạn ngọc", "Liên trảm", "Vạn kiếm" },
            { "Ôn hỏa", "Tâm pháp", "Song đan", "Linh hỏa" },
            { "Dưỡng căn", "Song sinh", "Phấn hoa", "Xuân về" },
            { "Tụ khí", "Luân trận", "Bất phá", "Thiên đồ" },
            { "Song thú", "Đồng tâm", "Tam linh", "Thú triều" }
        };
        public static readonly string[,] Details = {
            { "Công kích +18%", "Chí mạng +22%", "Đánh nhanh hơn 20%", "Tăng công và gọi phi kiếm" },
            { "Vùng nhiệt rộng hơn", "Thành thạo sau 2 mẻ", "40% thêm 1 phần đan", "Nới vùng nhiệt, hồi 40% máu" },
            { "Cây lớn nhanh 25%", "Thêm 18% hái đôi", "Thêm 25% hạt lai", "Tưới vườn và tăng trưởng gấp đôi" },
            { "Trận mạnh hơn 35%", "Hồi trận nhanh gấp đôi", "Hộ Sơn giảm thêm 12%", "Hồi trận ngay, tăng sức mạnh" },
            { "Mang hai linh thú", "Nhân đôi thân mật", "Mang ba linh thú", "Gọi thú trợ chiến liên tục" }
        };
        public static readonly string[] Gifts = { "Ngự kiếm", "Phi kiếm", "Phân thân", "Gọi thời tiết", "Linh điền", "Hợp thể", "Hồi sinh", "Thiên lôi", "Chuyển thời", "Khai tông" };
        public static readonly string[] Notes = {
            "Cưỡi kiếm, đi nhanh hơn 52%.", "Kiếm tự tìm địch trong 18 giây.", "Bóng phân thân tưới và hái các ô ngoài trận khóa.",
            "Chọn thời tiết cho cả vườn.", "Một ô linh điền riêng, luôn ẩm và lớn nhanh gấp đôi.", "Hợp nhất với linh thú, tăng công và giảm sát thương.",
            "Hồi sinh cây vừa nhổ ở ô cũ. Nếu ô đã có cây, thu lại hạt.", "Đánh sét lên mọi địch trong vườn.", "Cây lớn nhanh gấp bốn trong 45 giây.", "Dựng tông môn, nhận và giao việc cho đệ tử."
        };
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        public Ascension(Farm farm) => f = farm;
        // Ten gates, one pill for each. The pill is named after the realm behind the gate.
        public const int Gates = 10;
        public static int Gate(int level) => level >= Cultivator.MaxLevel ? -1 : (level - 1) / Cultivator.RealmLevels;
        public int Pills => Gate(S.level) < 0 ? 0 : J.gatePills[Gate(S.level)];
        // Gate pills that are found instead of brewed fit the gate ahead. Behind the last one they turn into incense.
        public static void Grant(FarmState s, int amount = 1)
        {
            int gate = Gate(s.level);
            if (gate >= 0) s.journey.gatePills[gate] += amount;
            else s.journey.incense += amount;
        }

        public int Waves => Math.Min(6, 3 + (S.level - 1) / 60);
        public float Radius => 1.42f + .003f * S.level;
        public float Warning => Math.Max(1.1f, 1.85f - .003f * S.level);
        public int SkillPoints => S.Peak < 21 ? 0 : Math.Min(4, 1 + (S.Peak - 21) / 5) - Journey.Bits(J.skills);
        public bool Ready => f.Hero.Waiting && !J.Trial && !S.HasFoes && J.raid == RaidPhase.None && Pills > 0 && S.IsPlaying;
        public event Action<float, float, int> Strike;
        public event Action<bool> Finished;
        public string Start()
        {
            if (!S.IsPlaying || J.Trial) return "Đang độ kiếp.";
            if (!f.Hero.Waiting) return "Chưa thể độ kiếp. Hãy tu đến viên mãn và tích đầy tu vi.";
            if (S.HasFoes) return "Hãy trấn hết yêu quái trước.";
            if (J.raid != RaidPhase.None) return "Chưa thể độ kiếp khi đại yêu đang kéo tới.";
            if (Pills == 0) return "Chưa có " + Alchemy.GatePill(S.level) + ". Hãy luyện ở lò hoặc mua ở Dược Các.";
            J.gatePills[Gate(S.level)]--;
            J.trialRound = 1;
            J.snare = 0;
            Aim();
            return "Độ kiếp bắt đầu. Rời vòng sét trước khi sét đánh!";
        }

        void Aim()
        {
            J.trialTimer = Warning;
            J.strikeX = S.playerX;
            J.strikeY = S.playerY;
            J.trialHit = false;
        }

        public void Tick(float seconds)
        {
            J.bladesWait = Cool(J.bladesWait, seconds);
            J.cloneWait = Cool(J.cloneWait, seconds);
            J.unionWait = Cool(J.unionWait, seconds);
            J.timeWait = Cool(J.timeWait, seconds);
            J.techniqueWait = Cool(J.techniqueWait, seconds);
            J.techniqueTime = Cool(J.techniqueTime, seconds);
            J.blades = Cool(J.blades, seconds);
            J.copy = Cool(J.copy, seconds);
            J.fusion = Cool(J.fusion, seconds);
            J.haste = Cool(J.haste, seconds);
            J.resurrection = Cool(J.resurrection, seconds);
            J.weatherWait = Cool(J.weatherWait, seconds);
            J.stormWait = Cool(J.stormWait, seconds);
            if (!J.Trial) return;
            J.trialTimer -= seconds;
            if (J.trialTimer > 0) return;
            if (J.trialHit)
            {
                J.trialRound++;
                Aim();
                return;
            }
            float dx = S.playerX - J.strikeX, dy = S.playerY - J.strikeY;
            bool touched = dx * dx + dy * dy <= Radius * Radius;
            int damage = touched ? (int)(f.Hero.MaxHealth * (.39f + .00055f * S.level) * Battle.Protected(S)) : 0;
            if (!touched) J.escaped++;
            S.health = Math.Max(0, S.health - damage);
            Strike?.Invoke(J.strikeX, J.strikeY, damage);
            if (S.health == 0 || J.trialRound == Waves)
            {
                bool success = S.health > 0;
                J.trialRound = 0;
                J.trialTimer = 0;
                J.trialHit = false;
                if (success)
                {
                    J.breakthroughs++;
                    f.Hero.Breakthrough();
                    J.ore += 3;
                    S.AddScore(400 * J.breakthroughs);
                }
                else S.health = f.Hero.MaxHealth / 3;
                S.threatIn = Math.Max(S.threatIn, 15);
                J.raidIn = Math.Max(J.raidIn, 30);
                Finished?.Invoke(success);
                return;
            }
            J.trialHit = true;
            J.trialTimer = .65f;
        }

        static float Cool(float t, float seconds) => Math.Max(0, t - seconds);

        public string Follow(PathKind path)
        {
            if (!S.IsPlaying || S.Peak < 21 || path < PathKind.Sword || path > PathKind.Beast) return "Đạt Trúc Cơ để chọn đạo.";
            if (J.path == path) return "Bạn đang tu theo đạo này.";
            if (J.path != PathKind.None)
            {
                if (J.changes == 0) return "Cần một Chuyển Đạo Đan.";
                J.changes--;
            }
            J.path = path;
            J.skills = 0;
            J.techniqueTime = 0;
            if (Journey.Bits(J.party) > 1) J.party &= -J.party;
            return "Đã theo " + Paths[(int)path] + ". Hãy chọn kỹ năng gốc.";
        }

        public bool CanLearn(int node)
        {
            if (!S.IsPlaying || S.Peak < 21 || J.path == PathKind.None || node < 0 || node > 3 ||
                SkillPoints < 1 || (J.skills & (1 << node)) != 0) return false;
            return node == 0 || ((J.skills & 1) != 0 && (node != 3 || (J.skills & 6) != 0));
        }

        public string Learn(int node)
        {
            if (!CanLearn(node)) return "Thiếu điểm hoặc chưa học chiêu liền trước.";
            J.skills |= 1 << node;
            return "Đã học " + Skills[(int)J.path - 1, node] + ".";
        }

        public string Technique()
        {
            if (!S.IsPlaying || (J.skills & 8) == 0) return "Học tuyệt kỹ trong Đạo tu trước.";
            if (J.techniqueWait > 0) return "Tuyệt kỹ còn hồi " + Herbs.Time(J.techniqueWait) + ".";
            J.techniqueWait = 55;
            J.techniqueTime = 20;
            switch (J.path)
            {
                case PathKind.Sword: J.blades = 20; break;
                case PathKind.Elixir: f.Hero.Heal(.4f * f.Hero.MaxHealth); break;
                case PathKind.Wood:
                    foreach (var p in S.plots) if (p.Stage == Stage.Dry) p.watered = true;
                    break;
                case PathKind.Array: J.arrayWait = 0; break;
                case PathKind.Beast: J.petWait = 0; break;
            }
            return Skills[(int)J.path - 1, 3] + "  ·  Hiệu lực 20 giây.";
        }

        public static int Required(Rite rite) => 21 + 20 * (int)rite;
        public float Wait(Rite rite)
        {
            switch (rite)
            {
                case Rite.Blades: return J.bladesWait;
                case Rite.Clone: return J.cloneWait;
                case Rite.Sky: return J.weatherWait;
                case Rite.Union: return J.unionWait;
                case Rite.Revive: return J.resurrection;
                case Rite.Storm: return J.stormWait;
                case Rite.Time: return J.timeWait;
                default: return 0;
            }
        }

        public string Cast(Rite rite, Weather weather = Weather.Rain)
        {
            if (!S.IsPlaying || (int)rite < 0 || (int)rite > 9 || S.level < Required(rite)) return "Chưa đạt cảnh giới cần thiết.";
            if (Wait(rite) > 0) return "Còn " + Herbs.Time(Wait(rite)) + " trước khi dùng lại.";
            switch (rite)
            {
                case Rite.Flight:
                    J.mounted = !J.mounted;
                    return J.mounted ? "Đã ngự kiếm." : "Đã thu kiếm.";
                case Rite.Blades: J.blades = 18; J.bladesWait = 42; break;
                case Rite.Clone: J.copy = 45; J.cloneWait = 90; break;
                case Rite.Sky:
                    if ((int)weather < 0 || (int)weather > 7) return "Thời tiết chưa hợp lệ.";
                    S.weather = (int)weather;
                    S.weatherLeft = 75;
                    J.weatherWait = 100;
                    break;
                case Rite.Field: return f.Field.Pocket();
                case Rite.Union:
                    if (J.party == 0) return "Hãy chọn linh thú đồng hành.";
                    J.fusion = 25;
                    J.unionWait = 70;
                    break;
                case Rite.Revive: return f.Field.Revive();
                case Rite.Storm:
                    if (!S.HasFoes) return "Không có yêu quái.";
                    f.Battle.Volley(2.4f);
                    J.stormWait = 28;
                    break;
                case Rite.Time: J.haste = Math.Max(J.haste, 45); J.timeWait = 100; break;
                case Rite.Sect: return f.Chronicle.Found();
            }
            return "Đã thi triển " + Gifts[(int)rite] + ".";
        }
    }
}
