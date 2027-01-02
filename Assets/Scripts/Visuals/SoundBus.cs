using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    public enum Cue { Click, Seed, Water, Ripe, Harvest, Coin, Magic, Bruise, Level, Win, Lose, Strike, Slay, Thunder, Drink, Crash, Laugh, Gate, Gather, Guard, Block, Perfect }
    public enum Ambience { None, Rain, Crickets }

    public sealed class SoundBus : MonoBehaviour
    {
        static SoundBus instance;
        readonly Dictionary<Cue, AudioClip> clips = new Dictionary<Cue, AudioClip>();
        readonly AudioClip[] loops = new AudioClip[3];
        readonly float[] played = new float[System.Enum.GetValues(typeof(Cue)).Length];
        AudioSource music, combat, effects, ambience;
        bool fighting;
        float mix, release;
        float musicLevel, effectLevel;
        public static int MusicLevel => Mathf.Clamp(PlayerPrefs.GetInt("musicLevel", 70), 0, 100);
        public static int EffectLevel => Mathf.Clamp(PlayerPrefs.GetInt("effectLevel", 80), 0, 100);
        Ambience wanted;
        public static bool MusicOn => PlayerPrefs.GetInt("music", 1) == 1;
        public static bool EffectsOn => PlayerPrefs.GetInt("effects", 1) == 1;

        void Awake()
        {
            instance = this;
            music = gameObject.AddComponent<AudioSource>();
            effects = gameObject.AddComponent<AudioSource>();
            music.clip = Resources.Load<AudioClip>("Audio/ThanhAm");
            music.loop = true;
            combat = gameObject.AddComponent<AudioSource>();
            combat.clip = Resources.Load<AudioClip>("Audio/ThienKiep");
            combat.loop = true;
            combat.volume = 0;
            combat.mute = !MusicOn;
            music.volume = .32f;
            music.mute = !MusicOn;
            music.Play();
            ReadLevels();
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue))) clips[cue] = Synthesize(cue);
            ambience = gameObject.AddComponent<AudioSource>();
            ambience.loop = true;
            ambience.volume = 0;
            loops[1] = Loop(Ambience.Rain);
            loops[2] = Loop(Ambience.Crickets);
        }

        void Update()
        {
            // The original recording has a silent tail beyond the last reverberation.
            if (music.isPlaying && music.time > 59.3f) music.time = 0;
            float dt = Time.unscaledDeltaTime;
            release = fighting ? 3.5f : Mathf.Max(0, release - dt);
            bool duel = release > 0;
            if (duel && !combat.isPlaying) combat.Play();
            mix = Mathf.MoveTowards(mix, duel ? 1 : 0, dt * (duel ? .85f : .5f));
            music.volume = musicLevel * .46f * Mathf.Sqrt(1 - mix);
            combat.volume = musicLevel * .58f * Mathf.Sqrt(mix);
            if (!duel && mix == 0 && combat.isPlaying) combat.Stop();
            var loop = loops[(int)wanted];
            bool fits = ambience.clip == loop && EffectsOn;
            ambience.volume = Mathf.MoveTowards(ambience.volume, fits && loop ? effectLevel * (wanted == Ambience.Rain ? .375f : .125f) : 0, Time.unscaledDeltaTime * .25f);
            if (ambience.clip == loop || ambience.volume > 0) return;
            ambience.clip = loop;
            if (loop) ambience.Play();
        }

        public static void BattleMusic(bool active)
        {
            if (instance) instance.fighting = active;
        }

        void ReadLevels()
        {
            musicLevel = MusicLevel / 100f;
            effectLevel = EffectLevel / 100f;
            effects.volume = effectLevel * .9f;
        }

        public static void Adjust(bool score, int delta)
        {
            PlayerPrefs.SetInt(score ? "musicLevel" : "effectLevel", Mathf.Clamp((score ? MusicLevel : EffectLevel) + delta, 0, 100));
            PlayerPrefs.Save();
            if (instance) instance.ReadLevels();
        }

        public static void ToggleMusic()
        {
            PlayerPrefs.SetInt("music", MusicOn ? 0 : 1);
            PlayerPrefs.Save();
            if (instance) instance.music.mute = instance.combat.mute = !MusicOn;
        }

        public static void ToggleEffects()
        {
            PlayerPrefs.SetInt("effects", EffectsOn ? 0 : 1);
            PlayerPrefs.Save();
            Play(Cue.Click);
        }

        public static void Play(Cue cue)
        {
            // Monsters that fall in the same moment sound once, not four times as loud.
            if (!instance || !EffectsOn || Time.unscaledTime - instance.played[(int)cue] < .05f) return;
            instance.played[(int)cue] = Time.unscaledTime;
            instance.effects.PlayOneShot(instance.clips[cue]);
        }

        public static void Surround(Ambience sound)
        {
            if (instance) instance.wanted = sound;
        }

        // Filtered noise for rain, short chirps for the night. The end is blended into the start, so the loop has no click.
        static AudioClip Loop(Ambience kind)
        {
            const int rate = 22050, length = rate * 3, fade = rate / 4;
            var raw = new float[length + fade];
            var random = new System.Random(5);
            float low = 0, slow = 0;
            for (int i = 0; i < raw.Length; i++)
            {
                float t = (float)i / rate;
                if (kind == Ambience.Rain)
                {
                    low = Mathf.Lerp(low, (float)random.NextDouble() * 2 - 1, .42f);
                    slow = Mathf.Lerp(slow, low, .05f);
                    raw[i] = (low - slow) * (.62f + .10f * Mathf.Sin(t * Mathf.PI * 2 / 3));
                    continue;
                }
                float beat = Mathf.Repeat(t, 1.5f), pulse = Mathf.Repeat(beat, .075f) / .075f;
                raw[i] = beat < .45f ? Mathf.Sin(t * 4300 * Mathf.PI * 2) * Mathf.Sin(pulse * Mathf.PI) * .5f : 0;
            }
            var data = new float[length];
            for (int i = 0; i < length; i++)
                data[i] = i < fade ? Mathf.Lerp(raw[length + i], raw[i], (float)i / fade) : raw[i];
            var clip = AudioClip.Create(kind.ToString(), length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        // Short, original feedback sounds. The ambient score is an imported audio asset.
        static AudioClip Synthesize(Cue cue)
        {
            const int rate = 44100;
            float seconds = .28f, start = 550, end = 780, noise = 0, gain = .32f;
            int pulses = 1;
            // Most sounds start with their peak. These two grow until something happens.
            bool swells = false;
            switch (cue)
            {
                case Cue.Click: seconds = .08f; start = 990; end = 590; gain = .18f; break;
                case Cue.Seed: seconds = .16f; start = 300; end = 120; noise = .3f; break;
                case Cue.Water: seconds = .52f; start = 410; end = 1020; pulses = 4; noise = .38f; gain = .23f; break;
                case Cue.Ripe: start = 1090; end = 1130; gain = .12f; break;
                case Cue.Harvest: seconds = .32f; start = 570; end = 890; pulses = 2; break;
                case Cue.Coin: seconds = .27f; start = 1230; end = 1260; pulses = 2; gain = .24f; break;
                case Cue.Magic: seconds = .52f; start = 280; end = 1050; noise = .24f; break;
                case Cue.Bruise: seconds = .34f; start = 187; end = 70; noise = .46f; break;
                case Cue.Level: seconds = .65f; start = 580; end = 640; pulses = 3; break;
                case Cue.Win: seconds = .9f; start = 650; end = 720; pulses = 4; break;
                case Cue.Lose: seconds = .72f; start = 340; end = 110; break;
                case Cue.Strike: seconds = .20f; start = 760; end = 190; noise = .5f; gain = .26f; break;
                case Cue.Slay: seconds = .46f; start = 520; end = 130; pulses = 2; noise = .35f; break;
                case Cue.Thunder: seconds = 1.5f; start = 74; end = 38; noise = 1.5f; gain = .36f; break;
                case Cue.Drink: seconds = .8f; start = 520; end = 860; pulses = 3; gain = .24f; break;
                case Cue.Crash: seconds = .62f; start = 150; end = 46; pulses = 2; noise = 1.3f; gain = .34f; break;
                case Cue.Laugh: seconds = 1.05f; start = 290; end = 176; pulses = 5; noise = .24f; gain = .34f; break;
                case Cue.Gate: seconds = 1.1f; start = 130; end = 420; noise = .8f; gain = .28f; swells = true; break;
                case Cue.Gather: seconds = .8f; start = 210; end = 980; noise = .55f; gain = .24f; swells = true; break;
                case Cue.Guard: seconds = .30f; start = 620; end = 930; noise = .12f; gain = .22f; break;
                case Cue.Block: seconds = .42f; start = 360; end = 210; noise = .65f; gain = .34f; break;
                case Cue.Perfect: seconds = .62f; start = 980; end = 1320; pulses = 2; gain = .30f; break;
            }
            var data = new float[Mathf.RoundToInt(seconds * rate)];
            var random = new System.Random(14);
            float phase = 0, hiss = 0;
            for (int i = 0; i < data.Length; i++)
            {
                float progress = (float)i / data.Length * pulses;
                float local = progress % 1;
                float frequency = Mathf.Lerp(start, end, local) * (1 + .2f * Mathf.Floor(progress));
                phase += frequency * Mathf.PI * 2 / rate;
                hiss = Mathf.Lerp(hiss, (float)random.NextDouble() * 2 - 1, .26f);
                float wave = Mathf.Sin(phase) + .19f * Mathf.Sin(phase * 2.01f) + noise * hiss;
                float env = swells ? local * local * Mathf.Min(1, (1 - local) * 16) : Mathf.Min(1, local * 24) * (1 - local) * (1 - local);
                data[i] = wave * env * gain;
            }
            var clip = AudioClip.Create(cue.ToString(), data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
