using System;

namespace CelestialFarm
{
    // How a bolt was met: without any cover, behind the guard, or with the guard raised at the very last moment.
    public enum Block { None, Held, Perfect }

    // The way into the next realm. The gate in the garden opens for a completed realm with its pill and leads to an altar in the clouds.
    // Nothing is dodged there: every bolt falls on the hero, who stays on the altar and raises a guard against it.
    public sealed class Tribulation
    {
        // The altar shares the scene with the garden, but lies far outside of it.
        public const float AltarX = 60, AltarY = 0;
        // Half the width and half the depth of the ground around it.
        public const float Wide = 3.95f, Deep = 1.9f;
        // One step out of the gate, in the garden and up there.
        public const float GardenX = -5.75f, GardenY = 3.3f, LandingX = 58.75f, LandingY = .3f;
        public const int MostBolts = 6;
        // The guard holds for a moment and then needs a rest, so it cannot be up all the time.
        public const float GuardTime = .8f, GuardRest = 1, Precise = .25f, Breath = 1;
        // Every bolt gathers at its own pace. Nobody gets through by counting.
        static readonly float[] Rhythm = { 1, .8f, 1.15f, .7f, 1, .6f };
        // What is left of a bolt, by the way it was met.
        static readonly float[] Share = { 1, .35f, 0 };
        readonly Farm f;
        FarmState S => f.State;
        Journey J => S.journey;
        public event Action<Block, int> Struck;
        public event Action<bool> Finished;

        public Tribulation(Farm farm) => f = farm;

        public int Bolts => Math.Min(MostBolts, 3 + (S.level - 1) / 60);
        // The part of all health that an open hit costs.
        public float Power => .46f + .002f * S.level;
        // Seconds from the first spark of this bolt to its strike.
        public float Charge => Math.Max(1.5f, 2.5f - .005f * S.level) * Rhythm[(Math.Max(0, J.trialRound - 1) + Math.Max(0, Ascension.Gate(S.level))) % Rhythm.Length];
        public bool Gathering => J.Trial && !J.trialHit;
        public bool CanGuard => Gathering && J.guardWait <= 0;
        // From now on a guard holds until the bolt is there.
        public bool Closing => Gathering && J.trialTimer <= GuardTime;

        // Why the gate stays shut. Nothing when it is open.
        public string Obstacle =>
            f.Hero.AtPeak ? "Bạn đã là Tiên Đế. Không còn lôi kiếp nào để vượt nữa." :
            !f.Hero.Waiting ? "Cổng Độ Kiếp chưa mở. Hãy tu đến viên mãn và tích đầy tu vi." :
            S.HasFoes ? "Cổng Độ Kiếp chưa mở. Hãy trấn hết yêu quái trước." :
            J.raid != RaidPhase.None ? "Cổng Độ Kiếp chưa mở, vì đại yêu đang kéo tới." :
            f.Ascension.Pills == 0 ? "Chưa có " + Alchemy.GatePill(S.level) + ". Hãy luyện ở lò hoặc mua ở Dược Các." : null;
        public bool Ready => S.IsPlaying && !J.Trial && Obstacle == null;

        public static bool Holds(float x, float y) => Math.Abs(x - AltarX) <= Wide + .5f && Math.Abs(y - AltarY) <= Deep + .5f;

        public bool Enter()
        {
            if (J.within || !Ready) return false;
            J.within = true;
            Stand(LandingX, LandingY);
            return true;
        }

        // The way back is open at any time except during the trial.
        public bool Leave()
        {
            if (!J.within || J.Trial) return false;
            J.within = false;
            Stand(GardenX, GardenY);
            f.Market.CheckOrder();
            return true;
        }

        void Stand(float x, float y)
        {
            S.playerX = x;
            S.playerY = y;
        }

        // Swallows the pill and calls the first bolt.
        public bool Start()
        {
            if (!J.within || !Ready) return false;
            J.gatePills[Ascension.Gate(S.level)]--;
            J.snare = 0;
            J.dosed = false;
            Stand(AltarX, AltarY);
            Gather(1);
            J.trialTimer += Breath;
            return true;
        }

        // Whoever opens the game in the middle of a storm has to find the ring first, so the same bolt gathers once more.
        public void Resume()
        {
            if (!Gathering) return;
            J.guard = J.guardWait = 0;
            J.trialTimer = Charge + Breath;
        }

        void Gather(int round)
        {
            J.trialRound = round;
            J.trialHit = false;
            J.guard = J.guardWait = 0;
            J.trialTimer = Charge;
        }

        // Raises the guard. Too early and it is gone when the bolt arrives.
        public bool Guard()
        {
            if (!S.IsPlaying || !CanGuard) return false;
            J.guard = GuardTime;
            J.guardWait = GuardTime + GuardRest;
            return true;
        }

        public void Tick(float seconds)
        {
            if (!J.Trial) return;
            float until = J.trialTimer;
            J.trialTimer = Math.Max(0, until - seconds);
            if (J.trialTimer <= 0)
            {
                if (J.trialHit) Gather(J.trialRound + 1);
                else Strike(J.guard - until);
                return;
            }
            J.guard = Math.Max(0, J.guard - seconds);
            J.guardWait = Math.Max(0, J.guardWait - seconds);
        }

        // "left" is how long the guard would have held on after the strike. What counts is that moment, not the end of the frame.
        void Strike(float left)
        {
            var block = left <= 0 ? Block.None : GuardTime - left <= Precise ? Block.Perfect : Block.Held;
            int damage = (int)(f.Hero.MaxHealth * Power * Share[(int)block] * Battle.Protected(S));
            if (block != Block.None) J.blocked++;
            J.guard = J.guardWait = 0;
            J.dosed = false;
            S.health = Math.Max(0, S.health - damage);
            Struck?.Invoke(block, damage);
            if (S.health == 0 || J.trialRound >= Bolts) { Finish(S.health > 0); return; }
            J.trialHit = true;
            J.trialTimer = Breath;
        }

        // The hero stays up there. Whoever watches decides when to go home.
        void Finish(bool passed)
        {
            J.trialRound = 0;
            J.trialHit = false;
            if (passed)
            {
                J.breakthroughs++;
                f.Hero.Breakthrough();
                J.ore += 3;
                S.AddScore(400 * J.breakthroughs);
            }
            else S.health = f.Hero.MaxHealth / 3;
            S.threatIn = Math.Max(S.threatIn, 15);
            J.raidIn = Math.Max(J.raidIn, 30);
            Finished?.Invoke(passed);
        }
    }
}
