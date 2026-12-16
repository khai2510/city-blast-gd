// Sound, as the web build plays it (src/main/audio-el.js + the SFX engine; spec in unity/PORT-NOTES.md §Sound):
//   music: menu.mp3 on Home / Map / Upgrades, play.mp3 in a level, ~0.8 s crossfade; ducked to 0.25 at BLAST (2 s), booms
//   (1.5 s), TIMBER (slow-mo + 0.5 s), stings (2.2 s); slow-mo low-pass 500 + 6000 k^2 Hz and rate 0.9 + 0.1 k.
//   stings: win / lose 0.85, unlock / new 0.7, hard 0.9. Random city one-shots (horn, beep, birds, crane, pigeon) every 6-18 s
//   at -28..-20 dB, never during the countdown, the booms or slow-mo. TIMBER voice at 0.6, at most once per 6 s.
//   The web's procedural WebAudio effects are approximated here with small synthesized clips (same events, same roles).
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class AudioMan : MonoBehaviour
    {
        public static AudioMan I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        AudioSource musA, musB, sfx, voice;
        AudioLowPassFilter lp;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        string musicNow;
        float fade = 1f, duckUntil, nextAmb, slowK = 1f, lastVoice = -99f;
        public bool quietTime;   // countdown / booms / slow-mo: no random one-shots
        const int SR = 44100;

        void Awake()
        {
            I = this;
            gameObject.AddComponent<AudioListener>();
            musA = gameObject.AddComponent<AudioSource>(); musB = gameObject.AddComponent<AudioSource>();
            foreach (var m in new[] { musA, musB }) { m.loop = true; m.playOnAwake = false; m.volume = 0; }
            lp = gameObject.AddComponent<AudioLowPassFilter>(); lp.cutoffFrequency = 22000;
            var c = new GameObject("sfx"); c.transform.SetParent(transform);
            sfx = c.AddComponent<AudioSource>(); sfx.playOnAwake = false;
            voice = c.AddComponent<AudioSource>(); voice.playOnAwake = false;
            foreach (var n in new[] { "menu", "play", "win", "lose", "unlock", "new", "hard", "horn", "beep", "birds", "crane", "pigeon", "timber-call" })
            { var a = Resources.Load<AudioClip>("Audio/" + n); if (a != null) clips[n] = a; }
            Synth();
            nextAmb = Time.unscaledTime + Random.Range(6f, 18f);
        }

        bool SoundOn { get { return !Save.D.mute; } }
        bool MusicOn { get { return Save.D.music; } }

        public void Music(string name)
        {
            if (musicNow == name) return;
            musicNow = name;
            if (!clips.TryGetValue(name, out var c)) return;
            var t = musA; musA = musB; musB = t;   // musA = incoming
            musA.clip = c; musA.volume = 0; musA.Play(); fade = 0;
        }

        public void Duck(float s) { duckUntil = Mathf.Max(duckUntil, Time.unscaledTime + s); }
        public void SlowMo(float k) { slowK = k; }   // 1 = normal time

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            fade = Mathf.Min(1f, fade + dt / 0.8f);
            float duck = Time.unscaledTime < duckUntil ? 0.25f : 1f;
            float target = MusicOn ? duck : 0f;
            musA.volume = Mathf.MoveTowards(musA.volume, target * fade, dt / 0.4f);
            musB.volume = Mathf.MoveTowards(musB.volume, 0f, dt / 0.8f);
            if (musB.volume <= 0 && musB.isPlaying) musB.Stop();
            float k = Mathf.Clamp01(slowK);
            lp.cutoffFrequency = k >= 0.999f ? 22000f : 500f + 6000f * k * k;
            musA.pitch = musB.pitch = 0.9f + 0.1f * k;
            // random city one-shots
            if (Time.unscaledTime > nextAmb)
            {
                nextAmb = Time.unscaledTime + Random.Range(6f, 18f);
                if (SoundOn && !quietTime)
                {
                    var n = new[] { "horn", "beep", "birds", "crane", "pigeon" }[Random.Range(0, 5)];
                    if (clips.TryGetValue(n, out var c)) { sfx.pitch = Random.Range(0.92f, 1.08f); sfx.panStereo = Random.Range(-0.6f, 0.6f); sfx.PlayOneShot(c, Mathf.Pow(10f, Random.Range(-28f, -20f) / 20f)); sfx.pitch = 1; sfx.panStereo = 0; }
                }
            }
        }

        public void Sting(string name)
        {
            if (!SoundOn || !clips.TryGetValue(name, out var c)) return;
            float v = name == "win" || name == "lose" ? 0.85f : name == "hard" ? 0.9f : 0.7f;
            sfx.PlayOneShot(c, v);
            if (name == "win" || name == "lose") Duck(2.2f);
        }

        public void TimberVoice()
        {
            if (!SoundOn || Time.unscaledTime - lastVoice < 6f || !clips.TryGetValue("timber-call", out var c)) return;
            lastVoice = Time.unscaledTime; voice.PlayOneShot(c, 0.6f);
        }

        public void Sfx(string name, float vol = 1f)
        {
            if (!SoundOn || !clips.TryGetValue("sx_" + name, out var c)) return;
            sfx.PlayOneShot(c, vol);
        }

        // ------------------------------------------------------------------ synthesized effects (approximations of the web synth)
        float seed = 1f;
        float Noise() { seed = (seed * 16807f) % 2147483647f; return seed / 1073741823.5f - 1f; }

        AudioClip Make(string name, float dur, System.Func<float, float> f)
        {
            int n = Mathf.CeilToInt(dur * SR); var d = new float[n];
            for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(f(i / (float)SR), -1f, 1f);
            var c = AudioClip.Create("sx_" + name, n, 1, SR, false); c.SetData(d, 0); clips["sx_" + name] = c; return c;
        }

        static float Env(float t, float a, float d) { return t < a ? t / a : Mathf.Exp(-(t - a) / d); }
        static float Sin(float hz, float t) { return Mathf.Sin(2f * Mathf.PI * hz * t); }

        void Synth()
        {
            float lpState = 0;
            Make("tap", 0.12f, t => Sin(660f - 1800f * t, t) * Env(t, 0.004f, 0.03f) * 0.5f);                                  // bubble "bong"
            Make("place", 0.22f, t => (Sin(180f, t) * Env(t, 0.002f, 0.03f) + Noise() * Env(Mathf.Max(0, t - 0.05f), 0.01f, 0.05f) * 0.25f) * 0.6f);   // clamp + "tssk"
            Make("press", 0.25f, t => Sin(220f - 400f * t, t) * Env(t, 0.003f, 0.08f) * 0.7f);                                 // "pow"
            Make("tick", 0.08f, t => Sin(784f, t) * Env(t, 0.002f, 0.025f) * 0.4f);                                            // G5
            Make("tickHi", 0.08f, t => Sin(1175f, t) * Env(t, 0.002f, 0.025f) * 0.4f);                                         // D6
            Make("boom", 2.4f, t => { lpState += (Noise() - lpState) * (0.02f + 0.3f * Mathf.Exp(-t * 8f)); return (lpState * 2.2f * Env(t, 0.008f, 0.5f) + Sin(65f, t) * Env(t, 0.01f, 0.35f) * 0.8f + Noise() * Env(t, 0.001f, 0.03f) * 0.6f); });
            Make("crack", 0.5f, t => Noise() * Env(t, 0.001f, 0.06f) * 0.7f + Noise() * Env(Mathf.Max(0, t - 0.08f), 0.01f, 0.12f) * 0.25f);
            Make("snap", 0.35f, t => (Noise() * 0.5f + Sin(140f, t) * 0.5f) * Env(t, 0.001f, 0.05f) * 0.7f);
            Make("clang", 0.9f, t => (Sin(523f, t) + 0.6f * Sin(1398f, t) + 0.4f * Sin(2203f, t)) * Env(t, 0.001f, 0.25f) * 0.3f);
            Make("gravel", 0.8f, t => Noise() * (0.5f + 0.5f * Mathf.Sin(t * 90f)) * Env(t, 0.02f, 0.25f) * 0.35f);
            Make("thud", 0.4f, t => (Sin(70f, t) * 0.8f + Noise() * 0.2f) * Env(t, 0.003f, 0.09f) * 0.8f);
            Make("groan", 1.2f, t => Sin(55f + 8f * Mathf.Sin(t * 5f), t) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / 1.2f)) * 0.5f);
            Make("timber", 1.6f, t => { lpState += (Noise() - lpState) * Mathf.Lerp(0.2f, 0.02f, t / 1.6f); return lpState * Env(t, 0.05f, 0.6f) * 1.5f + Sin(98f - 49f * t / 1.6f, t) * 0.25f * Env(t, 0.1f, 0.6f); });
            Make("coin", 0.18f, t => (Sin(1047f, t) + 0.5f * Sin(2093f, t)) * Env(t, 0.002f, 0.06f) * 0.35f);              // C6 clink
            Make("star", 0.7f, t => (t < 0.15f ? Sin(1047f, t) : t < 0.3f ? Sin(1319f, t) : Sin(1568f, t)) * Env(t % 0.15f, 0.003f, 0.12f) * 0.4f);   // C6-E6-G6
            Make("protected", 0.4f, t => (Sin(220f, t) + Sin(311f, t)) * Env(t, 0.005f, 0.12f) * 0.3f);                       // tritone buzz
            Make("upgrade", 0.4f, t => Sin(660f + 900f * t, t) * Env(t, 0.005f, 0.12f) * 0.4f);
            Make("dust", 1.2f, t => { lpState += (Noise() - lpState) * 0.03f; return lpState * Env(t, 0.2f, 0.5f) * 1.2f; });
        }
    }
}
