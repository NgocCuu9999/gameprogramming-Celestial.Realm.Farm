using System.Collections.Generic;
using UnityEngine;

namespace CelestialFarm
{
    public enum Cue { Click, Seed, Water, Ripe, Harvest, Coin, Magic, Bruise, Level, Win, Lose }

    public sealed class SoundBus : MonoBehaviour
    {
        static SoundBus instance;
        readonly Dictionary<Cue, AudioClip> clips = new Dictionary<Cue, AudioClip>();
        AudioSource music, effects;
        public static bool MusicOn => PlayerPrefs.GetInt("music", 1) == 1;
        public static bool EffectsOn => PlayerPrefs.GetInt("effects", 1) == 1;

        void Awake()
        {
            instance = this;
            music = gameObject.AddComponent<AudioSource>();
            effects = gameObject.AddComponent<AudioSource>();
            music.clip = Resources.Load<AudioClip>("Audio/ThanhAm");
            music.loop = true;
            music.volume = .32f;
            music.mute = !MusicOn;
            music.Play();
            effects.volume = .72f;
            foreach (Cue cue in System.Enum.GetValues(typeof(Cue))) clips[cue] = Synthesize(cue);
        }

        void Update()
        {
            // The original recording has a silent tail beyond the last reverberation.
            if (music.isPlaying && music.time > 59.3f) music.time = 0;
        }

        public static void ToggleMusic()
        {
            PlayerPrefs.SetInt("music", MusicOn ? 0 : 1);
            PlayerPrefs.Save();
            if (instance) instance.music.mute = !MusicOn;
        }

        public static void ToggleEffects()
        {
            PlayerPrefs.SetInt("effects", EffectsOn ? 0 : 1);
            PlayerPrefs.Save();
            Play(Cue.Click);
        }

        public static void Play(Cue cue)
        {
            if (instance && EffectsOn) instance.effects.PlayOneShot(instance.clips[cue]);
        }

        // Short, original feedback sounds. The ambient score is an imported audio asset.
        static AudioClip Synthesize(Cue cue)
        {
            const int rate = 44100;
            float seconds = .28f, start = 550, end = 780, noise = 0, gain = .32f;
            int pulses = 1;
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
                float env = Mathf.Min(1, local * 24) * (1 - local) * (1 - local);
                data[i] = wave * env * gain;
            }
            var clip = AudioClip.Create(cue.ToString(), data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
