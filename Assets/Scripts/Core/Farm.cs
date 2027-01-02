using System;

namespace CelestialFarm
{
    public enum Outcome
    {
        None, Plant, Water, Harvest, Waiting, Locked, NoSeeds, NoMoney, NoItems, Buy, Sell, Expand, FullyOpen, SellSeed,
        Heal, FullHealth, NoPill, Wind, Rain, Sow, NoRoom, Cooldown, NeedLevel, NoRipe, NoDry, Uproot,
        Ward, Hit, Rescue, NoRescue, Raise, NoPoints, FullTrait, Forget, Brew, Drink, Meditate, Danger,
        Mend, Broken, NoCrystal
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
        public readonly Ascension Ascension;
        public readonly Tribulation Tribulation;
        public readonly Alchemy Alchemy;
        public readonly Armoury Armoury;
        public readonly Phenomena Events;
        public readonly Chronicle Chronicle;
        public readonly Raid Raid;
        public readonly Pharmacy Pharmacy;

        public Farm(FarmState state)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
            Sky = new Almanac(state);
            Hero = new Cultivator(state);
            Field = new Field(state, Sky, Hero);
            Market = new Market(state);
            Furnace = new Furnace(state);
            Battle = new Battle(state, Hero, Sky);
            Ascension = new Ascension(this);
            Tribulation = new Tribulation(this);
            Alchemy = new Alchemy(state);
            Armoury = new Armoury(state);
            Events = new Phenomena(this);
            Chronicle = new Chronicle(this);
            Raid = new Raid(this);
            Pharmacy = new Pharmacy(state);
        }

        public void Tick(float seconds)
        {
            if (!State.IsPlaying || !(seconds > 0)) return;
            State.played += seconds;
            Sky.Tick(seconds);
            Events.Tick(seconds);
            Chronicle.Tick(seconds);
            Ascension.Tick(seconds);
            Tribulation.Tick(seconds);
            Field.Tick(seconds);
            Field.Cool(seconds * Hero.CooldownFactor * Sky.CooldownFactor);
            Battle.Tick(seconds);
            Raid.Tick(seconds);
            Furnace.Tick(seconds);
            State.springCooldown = Math.Max(0, State.springCooldown - seconds);
            State.restCooldown = Math.Max(0, State.restCooldown - seconds);
            Hero.Heal((Hero.Recovery + (Arrays.NearLife(State) ? Hero.MaxHealth * .018f * Arrays.Strength(State) : 0)) * seconds);
        }

        public Outcome UsePill()
        {
            if (!State.IsPlaying) return Outcome.None;
            if (State.health >= Hero.MaxHealth) return Outcome.FullHealth;
            if (State.pills == 0) return Outcome.NoPill;
            if (State.journey.Trial)
            {
                // Between two bolts there is time for one pill only.
                if (State.journey.dosed) return Outcome.Cooldown;
                State.journey.dosed = true;
            }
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
            if (State.HasFoes || State.journey.within || State.journey.raid != RaidPhase.None) return Outcome.Danger;
            if (State.restCooldown > 0) return Outcome.Cooldown;
            for (float left = Sky.UntilTurn; left > 0; left -= 5)
            {
                float step = Math.Min(5, left);
                Sky.Tick(step);
                Field.Tick(step);
                // Powers run out during the rest too, otherwise a short one would last the whole night.
                Ascension.Tick(step);
                Hero.Heal(Hero.Recovery * step * 3);
            }
            State.restCooldown = RestDelay;
            return Outcome.Meditate;
        }
    }
}
