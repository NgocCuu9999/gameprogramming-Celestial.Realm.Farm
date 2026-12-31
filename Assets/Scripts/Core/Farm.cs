using System;

namespace CelestialFarm
{
    public enum Outcome
    {
        None, Plant, Water, Harvest, Waiting, Locked, NoSeeds, NoMoney, NoItems, Buy, Sell, Expand, FullyOpen, SellSeed,
        Heal, FullHealth, NoPill, Wind, Rain, Sow, NoRoom, Cooldown, NeedLevel, NoRipe, NoDry, Uproot,
        Ward, Hit, Rescue, NoRescue, Raise, NoPoints, FullTrait, Forget, Brew, Drink, Meditate, Danger
    }

    // One ruleset for clicks, keyboard actions, and tests. Time only advances from explicit calls.
    public sealed class Farm
    {
        public const int SpringDelay = 90, RestDelay = 120;
        public readonly FarmState State;
        public readonly Almanac Sky;
        public readonly Cultivator Hero;
        public readonly Field Field;
        public readonly Market Market;
        public readonly Furnace Furnace;
        public readonly Battle Battle;

        public Farm(FarmState state)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
            Sky = new Almanac(state);
            Hero = new Cultivator(state);
            Field = new Field(state, Sky, Hero);
            Market = new Market(state);
            Furnace = new Furnace(state);
            Battle = new Battle(state, Hero, Sky);
        }

        public void Tick(float seconds)
        {
            if (!State.IsPlaying || !(seconds > 0)) return;
            State.played += seconds;
            Sky.Tick(seconds);
            Field.Tick(seconds);
            Field.Cool(seconds * Hero.CooldownFactor * Sky.CooldownFactor);
            Battle.Tick(seconds);
            Furnace.Tick(seconds);
            State.springCooldown = Math.Max(0, State.springCooldown - seconds);
            State.restCooldown = Math.Max(0, State.restCooldown - seconds);
            Hero.Heal(Hero.Recovery * seconds);
        }

        public Outcome UsePill()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.health >= Hero.MaxHealth) return Outcome.FullHealth;
            if (State.pills == 0) return Outcome.NoPill;
            State.pills--;
            Hero.Heal(Hero.MaxHealth * .4f);
            return Outcome.Heal;
        }

        public Outcome Drink()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.springCooldown > 0) return Outcome.Cooldown;
            if (State.health >= Hero.MaxHealth) return Outcome.FullHealth;
            State.springCooldown = SpringDelay;
            Hero.Heal(Hero.MaxHealth);
            return Outcome.Drink;
        }

        // Sit until the sun or the moon rises. The garden lives through the skipped time.
        public Outcome Meditate()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.HasFoes) return Outcome.Danger;
            if (State.restCooldown > 0) return Outcome.Cooldown;
            for (float left = Sky.UntilTurn; left > 0; left -= 5)
            {
                float step = Math.Min(5, left);
                Sky.Tick(step);
                Field.Tick(step);
                Hero.Heal(Hero.Recovery * step * 3);
            }
            State.restCooldown = RestDelay;
            return Outcome.Meditate;
        }
    }
}
