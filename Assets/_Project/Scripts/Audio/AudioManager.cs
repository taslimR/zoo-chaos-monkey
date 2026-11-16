using System.Collections.Generic;
using UnityEngine;
using ZooChaos.SaveSystem;

namespace ZooChaos.Audio
{
    /// <summary>
    /// Fully procedural placeholder audio. Short synthesized clips cover every
    /// hook so the game has feedback before licensed recordings are dropped in;
    /// docs/AUDIO_SLOTS.md lists the final slots.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private const int SampleRate = 22050;

        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private AudioSource _music;
        private AudioSource _sfx;
        private bool _musicEnabled = true;
        private bool _sfxEnabled = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }

            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.playOnAwake = false;
            _music.volume = 0.16f;

            _sfx = gameObject.AddComponent<AudioSource>();
            _sfx.playOnAwake = false;
            _sfx.volume = 0.7f;

            BuildClips();
        }

        private void Start()
        {
            PlayMusic();
        }

        public void ApplySettings(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            SetSfxEnabled(data.soundEnabled);
            SetMusicEnabled(data.musicEnabled);
        }

        public void SetSfxEnabled(bool enabled)
        {
            _sfxEnabled = enabled;
        }

        public void SetMusicEnabled(bool enabled)
        {
            _musicEnabled = enabled;
            if (!enabled)
            {
                _music.Stop();
            }
            else if (!_music.isPlaying)
            {
                PlayMusic();
            }
        }

        public void PlayMusic()
        {
            if (!_musicEnabled || _music == null)
            {
                return;
            }

            if (!_clips.TryGetValue("music", out AudioClip clip))
            {
                return;
            }

            _music.clip = clip;
            if (!_music.isPlaying)
            {
                _music.Play();
            }
        }

        public void Play(string id, float volume = 0.7f, float pitch = 1f)
        {
            if (!_sfxEnabled || string.IsNullOrEmpty(id) || !_clips.TryGetValue(id, out AudioClip clip))
            {
                return;
            }

            _sfx.pitch = Mathf.Clamp(pitch, 0.55f, 1.65f);
            _sfx.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        private void BuildClips()
        {
            _clips["click"] = Tone("click", 720f, 0.07f, Wave.Square, 0.25f, 980f);
            _clips["jump"] = Tone("jump", 360f, 0.18f, Wave.Sine, 0.35f, 760f);
            _clips["coin"] = Tone("coin", 1040f, 0.16f, Wave.Sine, 0.32f, 1560f);
            _clips["prank"] = Tone("prank", 260f, 0.22f, Wave.Square, 0.28f, 180f);
            _clips["chaos"] = Tone("chaos", 520f, 0.28f, Wave.Triangle, 0.3f, 880f);
            _clips["splash"] = Noise("splash", 0.35f, 0.35f, 1200f);
            _clips["slip"] = Tone("slip", 900f, 0.3f, Wave.Sine, 0.3f, 180f);
            _clips["scream"] = Tone("scream", 620f, 0.38f, Wave.Triangle, 0.3f, 1100f);
            _clips["whoopee"] = Tone("whoopee", 140f, 0.35f, Wave.Saw, 0.4f, 90f);
            _clips["pop"] = Noise("pop", 0.12f, 0.4f, 2400f);
            _clips["win"] = Arpeggio("win", new[] { 523f, 659f, 784f, 1047f }, 0.13f, 0.3f);
            _clips["lose"] = Arpeggio("lose", new[] { 392f, 330f, 262f, 196f }, 0.18f, 0.3f);
            _clips["monkey"] = Arpeggio("monkey", new[] { 880f, 1120f, 940f }, 0.09f, 0.22f);
            _clips["music"] = BuildMusic();
        }

        private enum Wave
        {
            Sine,
            Square,
            Triangle,
            Saw
        }

        private static AudioClip Tone(string name, float startFrequency, float duration, Wave wave, float volume, float endFrequency)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, t);
                phase += frequency / SampleRate;
                phase -= Mathf.Floor(phase);

                float sample;
                switch (wave)
                {
                    case Wave.Square:
                        sample = phase < 0.5f ? 1f : -1f;
                        break;
                    case Wave.Triangle:
                        sample = 1f - 4f * Mathf.Abs(phase - 0.5f);
                        break;
                    case Wave.Saw:
                        sample = phase * 2f - 1f;
                        break;
                    default:
                        sample = Mathf.Sin(phase * Mathf.PI * 2f);
                        break;
                }

                float envelope = Mathf.Pow(1f - t, 1.7f);
                data[i] = sample * envelope * volume;
            }

            return CreateClip(name, data);
        }

        private static AudioClip Noise(string name, float duration, float volume, float brightness)
        {
            int samples = Mathf.Max(1, Mathf.RoundToInt(duration * SampleRate));
            float[] data = new float[samples];
            float previous = 0f;
            float smoothing = Mathf.Clamp01(brightness / SampleRate);

            for (int i = 0; i < samples; i++)
            {
                float t = i / (float)samples;
                float white = Random.Range(-1f, 1f);
                previous += (white - previous) * smoothing;
                data[i] = previous * Mathf.Pow(1f - t, 2f) * volume * 6f;
            }

            return CreateClip(name, data);
        }

        private static AudioClip Arpeggio(string name, float[] notes, float noteDuration, float volume)
        {
            int perNote = Mathf.Max(1, Mathf.RoundToInt(noteDuration * SampleRate));
            float[] data = new float[perNote * notes.Length];

            for (int n = 0; n < notes.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = i / (float)perNote;
                    phase += notes[n] / SampleRate;
                    phase -= Mathf.Floor(phase);
                    float envelope = Mathf.Sin(t * Mathf.PI);
                    data[n * perNote + i] = Mathf.Sin(phase * Mathf.PI * 2f) * envelope * volume;
                }
            }

            return CreateClip(name, data);
        }

        private static AudioClip BuildMusic()
        {
            const float bpm = 112f;
            const int bars = 8;
            float beat = 60f / bpm;
            int samples = Mathf.RoundToInt(beat * 4f * bars * SampleRate);
            float[] data = new float[samples];

            float[] melody = { 523.25f, 659.25f, 783.99f, 659.25f, 587.33f, 698.46f, 880f, 698.46f };
            float[] bass = { 130.81f, 164.81f, 196f, 164.81f, 146.83f, 174.61f, 220f, 174.61f };
            int melodyStep = Mathf.RoundToInt(beat * SampleRate);
            int bassStep = Mathf.RoundToInt(beat * 2f * SampleRate);

            for (int i = 0; i < samples; i++)
            {
                int melodyIndex = (i / melodyStep) % melody.Length;
                int bassIndex = (i / bassStep) % bass.Length;
                float t = i / (float)SampleRate;

                float melodyPhase = t * melody[melodyIndex];
                melodyPhase -= Mathf.Floor(melodyPhase);
                float bassPhase = t * bass[bassIndex];
                bassPhase -= Mathf.Floor(bassPhase);

                float noteT = (i % melodyStep) / (float)melodyStep;
                float pluck = Mathf.Pow(1f - noteT, 2.6f);
                float melodySample = Mathf.Sin(melodyPhase * Mathf.PI * 2f) * pluck * 0.28f;
                float bassSample = Mathf.Sin(bassPhase * Mathf.PI * 2f) * 0.16f;
                float shaker = ((i / (SampleRate / 8)) % 2 == 0) ? Random.Range(-0.015f, 0.015f) : 0f;

                data[i] = melodySample + bassSample + shaker;
            }

            return CreateClip("music", data);
        }

        private static AudioClip CreateClip(string name, float[] data)
        {
            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
