// Sound, as the web build plays it (src/main/audio-el.js + the SFX engine; spec in unity/PORT-NOTES.md §Sound):
//   music: menu.mp3 on Home / Map / Upgrades, play.mp3 in a level, ~0.8 s crossfade; ducked to 0.25 at BLAST (2 s), booms
//   (1.5 s), TIMBER (slow-mo + 0.5 s), stings (2.2 s); slow-mo low-pass 500 + 6000 k^2 Hz and rate 0.9 + 0.1 k.
//   stings: win / lose 0.85, unlock / new 0.7, hard 0.9. Random city one-shots (horn, beep, birds, crane, pigeon) every 6-18 s
//   at -28..-20 dB, never during the countdown, the booms or slow-mo. TIMBER voice at 0.6, at most once per 6 s.
//   The web's procedural WebAudio effects are approximated here with small synthesized clips (same events, same roles).
// U-13 (web index.html "density control" + SFX.setSlowmo): effects play on a pool of NV voices (each its own pitch, pan and
//   low-pass, so nothing overruns Unity's voice budget); break sounds go through the web's token buckets (Take, real time);
//   a sound at a world point is panned by its screen x (web sndPan) with +-8 % pitch jitter; slow-mo k muffles the effects
//   (low-pass 900 + 3000 (k - 0.1) Hz, Q 1.4) and pitches them by sqrt(k), as the web does.
// U-291 (Khai 22/12 picks, levels 31/12, unity/.loop/run/audio-3112/levels.csv): every sound is ONE row of SOUNDS below (id, file in
//   Resources/Audio, extra dB). The files are levelled so that at volume 1 they play at their levels.csv level, so a row's dB is 0
//   unless noted, and callers pass only what changes with force / count (stack, volley density, panes). To swap a pick: replace
//   the file (or point the row at another), and adjust dB. A file that is missing falls back to the row's old clip with a warning
//   in the Console (never silent). Music: one file (The Blueprint Plot, seamless loop), menu at -23 LUFS, play 3 dB lower.
// U-293 (Khai 31/12, round 2: the mix while playing, files unchanged): a limiter on the master bus (AudioLimiter, on the
//   listener: the mix peaks at <= -1 dBFS however many booms stack); the music ducks softly (down over DUCK_IN, back over
//   DUCK_OUT, in dB, so it never drops all at once); a volley that runs out of boom voices drops its quietest, never the
//   first (loudest) one; brick / wood / concrete / glass / steel breaks: at most MAT_N voices of one kind within MAT_WIN,
//   each a little off the last one's pitch (a cycle, not one sample repeated); Sound off stops what is playing at once.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class AudioMan : MonoBehaviour
    {
        public static AudioMan I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }
        AudioSource musA, musB, sfx, voice;   // sfx: stings only (not muffled by slow-mo)
        AudioLowPassFilter lp;
        public AudioLimiter limiter;   // U-293: on the listener (the whole mix); bench meters
        const int NV = 16;
        readonly AudioSource[] pool = new AudioSource[NV];
        readonly AudioLowPassFilter[] poolLp = new AudioLowPassFilter[NV];
        readonly float[] poolPitch = new float[NV], poolT = new float[NV];
        readonly bool[] poolKeep = new bool[NV];   // U-293: a full-volume boom (the first / last of a BLAST): taken last when the pool is full
        float slowPitch = 1f;
        readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        string musicNow;
        float fade = 1f, duckUntil, nextAmb, slowK = 1f, lastVoice = -99f;
        // U-293: the duck, in dB: down to DUCK_DB over DUCK_IN, back over DUCK_OUT (was a 0.4 s linear move both ways)
        const float DUCK_DB = -12.04f, DUCK_IN = 0.08f, DUCK_OUT = 0.6f;
        float duckDb, musOn = 1f;
        bool soundWas = true;
        public float DuckDb { get { return duckDb; } }   // bench
        public bool quietTime;   // countdown / booms / slow-mo: no random one-shots
        const int SR = 44100;

        // ------------------------------------------------------------------ U-291: THE sound table
        sealed class Snd
        {
            public readonly string id, file, old; public readonly float db;
            public Snd(string id, string file, float db, string old) { this.id = id; this.file = file; this.db = db; this.old = old; }
        }
        // id, file (Resources/Audio, no extension), dB on top of the file's own level, old clip if the file is missing
        static readonly Snd[] SOUNDS =
        {
            new Snd("tap", "sx2_tap", 0f, "sx_tap"),                   // -26  button
            new Snd("coin", "sx2_coin", 0f, "sx_coin"),                // -25  coin flies in
            new Snd("upgrade", "sx2_upgrade", 0f, "sx_upgrade"),       // -20  bought
            new Snd("place", "sx2_place", 0f, "sx_place"),             // -21  TNT placed
            new Snd("place_stack", "sx2_place_stack", 0f, "sx_place"), // -20  TNT stacked
            new Snd("press", "sx2_press", 0f, "sx_press"),             // -20  BLAST pressed
            new Snd("tick", "sx2_tick", 0f, "sx_tickHi"),              // -22  3-2-1
            new Snd("boom_first", "sx2_boom_first", 0f, "sx_boom"),    // -13  first TNT of a BLAST
            new Snd("boom_follow", "sx2_boom_follow", 0f, "sx_boom"),  // -17  the TNT after it
            new Snd("boom_stack", "sx2_boom_stack", 0f, "sx_boom"),    // -12.5 a stack, a red barrel
            new Snd("ball", "sx2_ball", 0f, "sx_clang"),               // -14.5 Wrecking Ball hit (sample A until Khai picks)
            new Snd("sky", "sx2_sky", 0f, "sx_boom"),                  // -14  Sky Strike
            new Snd("wood", "sx2_wood", 0f, "sx_snap"),                // -22  timber breaks
            new Snd("wood_knock", "sx2_wood_knock", 0f, "sx_thud"),    // -24  timber lands
            new Snd("brick", "sx2_brick", 0f, "sx_crack"),             // -22  brick breaks
            new Snd("brick_break", "sx2_brick_break", 0f, "sx_crack"), // -20  brick pier snaps
            new Snd("concrete", "sx2_concrete", 0f, "sx_crack"),       // -20  concrete breaks
            new Snd("glass", "sx2_glass", 0f, "sx_glass"),             // -23
            new Snd("steel", "sx2_steel", 0f, "sx_clang"),             // -22
            new Snd("groan", "sx2_groan", 0f, "sx_groan"),             // -23  before the fall
            new Snd("timber", "sx2_timber", 0f, "sx_timber"),          // -16  the fall
            new Snd("pancake", "sx2_pancake", 0f, "sx_thud"),          // -20  a floor slams down
            new Snd("rubble", "sx2_rubble", 0f, "sx_gravel"),          // -26  rubble settles
            new Snd("voice", "sx2_voice", 0f, "timber-call"),          // -17  "Timber!" voice
            new Snd("pass", "sx2_pass", 0f, null),                     // -17  past 85 %
            new Snd("chime", "sx2_chime", -9f, null),                  // chime A (file -14.9): -23.9, with pass -16.2 (<= -16)
            new Snd("win", "sx2_win", 0f, "win"),                      // -16
            new Snd("oops", "sx2_oops", 0f, "lose"),                   // -17  hit the blue building (school bell)
            new Snd("lose", "sx2_lose", 0f, "lose"),                   // -18
            new Snd("star", "sx2_star", 0f, "sx_star"),                // -18  chest, gift
            new Snd("new", "sx2_new", 0f, "new"),                      // -19  new material card
            new Snd("unlock", "sx2_unlock", 0f, "unlock"),             // -19  new booster card
            new Snd("hard", "sx2_hard", 0f, "hard"),                   // -18  Hard / Boss level
            // not in levels.csv: kept at their old level
            new Snd("protected", "sx_protected", 0f, null),            // tap on a blue building
            new Snd("dust", "sx_dust", -4.4f, null),                   // wave ready (old volume 0.6)
            new Snd("horn", "horn", 0f, null), new Snd("birds", "birds", 0f, null),   // city one-shots, random -28..-20 dB on top
            // music: the same seamless loop for both
            new Snd("menu", "mus_blueprint", 0f, null),                // -23 LUFS (whole song)
            new Snd("play", "mus_blueprint", -3f, null),               // -26 LUFS
        };
        readonly Dictionary<string, float> gain = new Dictionary<string, float>();   // id -> linear gain of its row
        readonly HashSet<string> warned = new HashSet<string>();
        void Warn(string m) { if (warned.Add(m)) Debug.LogWarning("[AudioMan] " + m); }

        bool Get(string id, out AudioClip c, out float g)
        {
            g = 1f;
            if (clips.TryGetValue(id, out c) && c != null) { if (!gain.TryGetValue(id, out g)) g = 1f; return true; }
            Warn(gain.ContainsKey(id) ? "no clip for '" + id + "' (file and old clip both missing)" : "unknown sound id '" + id + "'");
            return false;
        }

        void Awake()
        {
            I = this;
            // the listener on its own child: a filter on the listener's object would filter everything, the music low-pass
            // below must only touch the music sources on this object
            var lgo = new GameObject("listener"); lgo.transform.SetParent(transform, false); lgo.AddComponent<AudioListener>();
            limiter = lgo.AddComponent<AudioLimiter>();   // U-293: the listener's filter = the master bus, music and effects alike
            musA = gameObject.AddComponent<AudioSource>(); musB = gameObject.AddComponent<AudioSource>();
            foreach (var m in new[] { musA, musB }) { m.loop = true; m.playOnAwake = false; m.volume = 0; }
            lp = gameObject.AddComponent<AudioLowPassFilter>(); lp.cutoffFrequency = 22000;
            var c = new GameObject("sfx"); c.transform.SetParent(transform);
            sfx = c.AddComponent<AudioSource>(); sfx.playOnAwake = false;
            voice = c.AddComponent<AudioSource>(); voice.playOnAwake = false;
            for (int i = 0; i < NV; i++)
            {
                var g = new GameObject("sfx" + i); g.transform.SetParent(transform, false);
                pool[i] = g.AddComponent<AudioSource>(); pool[i].playOnAwake = false;
                poolLp[i] = g.AddComponent<AudioLowPassFilter>(); poolLp[i].cutoffFrequency = 22000f;
                poolPitch[i] = 1f; poolT[i] = -99f;
            }
            // U-291: the old clips (Resources/Audio/<name>, else the synth ones) are only the fallbacks of SOUNDS
            foreach (var n in new[] { "win", "lose", "unlock", "new", "hard", "timber-call" })
            { var a = Resources.Load<AudioClip>("Audio/" + n); if (a != null) clips[n] = a; }
            Synth();
            // U-85c: the web build's WebAudio set rendered to WAV (Resources/Audio/sx_*.wav) replaces the synth clips;
            // Synth() stays as the fallback for any file that is missing
            foreach (var k in new List<string>(clips.Keys))
            {
                if (!k.StartsWith("sx_", System.StringComparison.Ordinal)) continue;
                var w = Resources.Load<AudioClip>("Audio/" + k); if (w != null) clips[k] = w;
            }
            var byFile = new Dictionary<string, AudioClip>();
            foreach (var r in SOUNDS)
            {
                AudioClip a;
                if (!byFile.TryGetValue(r.file, out a)) { a = Resources.Load<AudioClip>("Audio/" + r.file); byFile[r.file] = a; }
                if (a == null && r.old != null && clips.TryGetValue(r.old, out a) && a != null)
                    Warn("missing Audio/" + r.file + " for '" + r.id + "', playing old '" + r.old + "'");
                else if (a == null) Warn("missing Audio/" + r.file + " for '" + r.id + "': silent");
                if (a != null) clips[r.id] = a;
                gain[r.id] = Mathf.Pow(10f, r.db / 20f);
            }
            nextAmb = Time.unscaledTime + Random.Range(6f, 18f);
        }

        bool SoundOn { get { return !Save.D.mute; } }
        bool MusicOn { get { return Save.D.music; } }

        float musGain = 1f;   // gain of the row now playing (musA)
        float musGNow = 1f;   // U-293: musGain reached over 0.8 s (menu -> play is the same song 3 dB lower: a glide, not a step)
        public void Music(string name)
        {
            if (musicNow == name) return;
            musicNow = name;
            AudioClip c; float g;
            if (!Get(name, out c, out g)) return;
            musGain = g;
            if (musA.clip == c && musA.isPlaying) return;   // U-291: menu and play are one song: it goes on, only the level moves
            var t = musA; musA = musB; musB = t;   // musA = incoming
            musA.clip = c; musA.volume = 0; musA.Play(); fade = 0; musGNow = g;
        }

        public void Duck(float s) { duckUntil = Mathf.Max(duckUntil, Time.unscaledTime + s); }
        public void SlowMo(float k) { slowK = k; }   // 1 = normal time

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            fade = Mathf.Min(1f, fade + dt / 0.8f);
            bool ducked = Time.unscaledTime < duckUntil;
            duckDb = ducked ? Mathf.MoveTowards(duckDb, DUCK_DB, dt * (-DUCK_DB / DUCK_IN))
                            : Mathf.MoveTowards(duckDb, 0f, dt * (-DUCK_DB / DUCK_OUT));
            musOn = Mathf.MoveTowards(musOn, MusicOn ? 1f : 0f, dt / 0.15f);   // the Music switch: 0.15 s, no click
            musGNow = Mathf.MoveTowards(musGNow, musGain, dt / 0.8f);
            musA.volume = musGNow * fade * musOn * Mathf.Pow(10f, duckDb / 20f);
            musB.volume = Mathf.MoveTowards(musB.volume, 0f, dt / 0.8f);
            if (musB.volume <= 0 && musB.isPlaying) musB.Stop();
            // U-293: Sound off takes effect at once (what is ringing stops too, not only what starts after)
            bool son = SoundOn;
            if (soundWas && !son) StopEffects();
            soundWas = son;
            float k = Mathf.Clamp01(slowK);
            lp.cutoffFrequency = k >= 0.999f ? 22000f : 500f + 6000f * k * k;
            musA.pitch = musB.pitch = 0.9f + 0.1f * k;
            // effects: web SFX.setSlowmo (k clamped 0.1..1)
            float ks = Mathf.Clamp(slowK, 0.1f, 1f);
            bool slow = ks < 0.999f;
            slowPitch = slow ? Mathf.Sqrt(ks) : 1f;
            float cut = slow ? 900f + 3000f * (ks - 0.1f) : 22000f;
            for (int i = 0; i < NV; i++)
            {
                poolLp[i].cutoffFrequency = cut; poolLp[i].lowpassResonanceQ = slow ? 1.4f : 1f;
                if (pool[i].isPlaying) pool[i].pitch = poolPitch[i] * slowPitch;
            }
            // random city one-shots
            if (Time.unscaledTime > nextAmb)
            {
                nextAmb = Time.unscaledTime + Random.Range(6f, 18f);
                if (SoundOn && !quietTime)
                {
                    var n = Random.Range(0, 2) == 0 ? "horn" : "birds";   // U-291: no beep, crane, pigeon
                    AudioClip c; float g;
                    if (Get(n, out c, out g)) Play(c, g * Mathf.Pow(10f, Random.Range(-28f, -20f) / 20f), Random.Range(0.92f, 1.08f), Random.Range(-0.6f, 0.6f));
                }
            }
        }

        // win / lose / oops / unlock / new / hard: not muffled by slow-mo; win, lose and oops duck the music
        public void Sting(string name)
        {
            AudioClip c; float g;
            if (!SoundOn || !Get(name, out c, out g)) return;
            sfx.PlayOneShot(c, g);
            if (name == "win" || name == "lose" || name == "oops") Duck(2.2f);
        }

        void StopEffects()
        {
            for (int i = 0; i < NV; i++) if (pool[i].isPlaying) pool[i].Stop();
            sfx.Stop(); voice.Stop();
        }

        public void TimberVoice()
        {
            AudioClip c; float g;
            if (!SoundOn || Time.unscaledTime - lastVoice < 6f || !Get("voice", out c, out g)) return;
            lastVoice = Time.unscaledTime; voice.PlayOneShot(c, g);
        }

        public void Sfx(string name, float vol = 1f) { Sfx(name, vol, 1f); }

        public void Sfx(string name, float vol, float pitch)
        {
            AudioClip c; float g;
            if (!SoundOn || !Get(name, out c, out g)) return;
            Play(c, vol * g, pitch, 0f);
        }

        static float PanOf(Vector3 at)
        {
            var cam = Camera.main; if (cam == null) return 0f;
            var v = cam.WorldToViewportPoint(at); return v.z > 0 ? Mathf.Clamp(v.x * 2f - 1f, -1f, 1f) : 0f;
        }

        // a sound at a world point: panned by where it is on screen (web sndPan), pitch +-8 % unless jitter is off
        public void Sfx(string name, float vol, Vector3 at, bool jitter = true)
        {
            AudioClip c; float g;
            if (!SoundOn || !Get(name, out c, out g)) return;
            float pitch = jitter ? Random.Range(0.92f, 1.08f) : 1f;
            string fam;
            if (MAT.TryGetValue(name, out fam) && !MatVoice(fam, out pitch)) { limited++; return; }
            Play(c, vol * g, pitch, PanOf(at), vol >= 0.999f && name.StartsWith("boom_", System.StringComparison.Ordinal));
        }

        // U-293: break sounds of one material. At most MAT_N starts of a kind within MAT_WIN (real time); each start takes the next
        // step of a pitch cycle (+-7 % at most, no two neighbours closer than ~2.5 %) plus a little noise, so ten bricks in a row
        // never sound like one sample on repeat
        const int MAT_N = 3; const float MAT_WIN = 0.15f;
        static readonly Dictionary<string, string> MAT = new Dictionary<string, string>
        {
            { "brick", "brick" }, { "brick_break", "brick" }, { "rubble", "rubble" },
            { "wood", "wood" }, { "wood_knock", "wood" },
            { "concrete", "concrete" }, { "pancake", "concrete" },
            { "glass", "glass" }, { "steel", "steel" },
        };
        static readonly float[] MAT_PITCH = { 1f, 1.045f, 0.97f, 1.07f, 0.945f, 1.02f, 0.93f, 1.055f };
        readonly Dictionary<string, float[]> matT = new Dictionary<string, float[]>();   // kind -> last MAT_N start times (ring)
        readonly Dictionary<string, int> matI = new Dictionary<string, int>();           // kind -> starts so far
        public int matDropped;   // bench: starts the MAT_N rule dropped (also counted in limited)

        bool MatVoice(string fam, out float pitch)
        {
            pitch = 1f;
            float now = Time.unscaledTime;
            float[] t; if (!matT.TryGetValue(fam, out t)) { t = new float[MAT_N]; for (int i = 0; i < MAT_N; i++) t[i] = -99f; matT[fam] = t; }
            int k; matI.TryGetValue(fam, out k);
            if (now - t[k % MAT_N] < MAT_WIN) { matDropped++; return false; }   // the MAT_N-th start back is still inside the window
            t[k % MAT_N] = now; matI[fam] = k + 1;
            pitch = MAT_PITCH[k % MAT_PITCH.Length] * Random.Range(0.99f, 1.01f);
            return true;
        }

        // U-126: the booms of a fast volley. At most BOOMS of them sound at once (a new one takes over the oldest), so 20-30 TNT in a
        // second neither clip nor push every other sound out of the pool. U-291: counted over the three boom clips together.
        // U-293: the one that gives way is the quietest (oldest among equals): the first boom (full volume) rings out to its end.
        const int BOOMS = 5;
        public void Boom(string name, Vector3 at, float vol, float pitch)
        {
            AudioClip c; float g;
            if (!SoundOn || !Get(name, out c, out g)) return;
            AudioClip b1, b2, b3;
            clips.TryGetValue("boom_first", out b1); clips.TryGetValue("boom_follow", out b2); clips.TryGetValue("boom_stack", out b3);
            int n = 0, old = -1;
            for (int i = 0; i < NV; i++)
            {
                var pc = pool[i].clip;
                if (pool[i].isPlaying && pc != null && (pc == c || pc == b1 || pc == b2 || pc == b3))
                {
                    n++;
                    if (old < 0 || pool[i].volume < pool[old].volume - 0.01f || (Mathf.Abs(pool[i].volume - pool[old].volume) <= 0.01f && poolT[i] < poolT[old])) old = i;
                }
            }
            if (n >= BOOMS) pool[old].Stop();
            Play(c, vol * g, pitch, PanOf(at), vol >= 0.999f);
        }

        // one voice from the pool: a free one, else the one that started longest ago. U-293: a kept one (a full-volume boom) is
        // taken only when every voice is kept
        void Play(AudioClip c, float vol, float pitch, float pan, bool keep = false)
        {
            int best = -1, bestK = 0; float oldest = float.MaxValue, oldestK = float.MaxValue;
            for (int i = 0; i < NV; i++)
            {
                if (!pool[i].isPlaying) { best = i; break; }
                if (poolKeep[i]) { if (poolT[i] < oldestK) { oldestK = poolT[i]; bestK = i; } }
                else if (poolT[i] < oldest) { oldest = poolT[i]; best = i; }
            }
            if (best < 0) best = bestK;
            var s = pool[best];
            s.Stop(); s.clip = c; s.volume = Mathf.Clamp01(vol); s.panStereo = pan;
            poolPitch[best] = pitch; s.pitch = pitch * slowPitch; poolT[best] = Time.unscaledTime; poolKeep[best] = keep;
            s.Play();
        }

        // ------------------------------------------------------------------ density control (web index.html BUCKETS / take)
        // per second of real time: [rate, burst]. Break sounds take their own bucket and then "all" (web matSnd).
        static readonly Dictionary<string, float[]> BUCKETS = new Dictionary<string, float[]>
        {
            { "concrete", new[] { 4f, 2f } }, { "glass", new[] { 3f, 2f } }, { "steel", new[] { 2f, 1f } }, { "crate", new[] { 3f, 2f } },
            { "concrete_crack", new[] { 3f, 2f } }, { "beam_snap", new[] { 2f, 1f } }, { "glass_shatter", new[] { 3f, 2f } }, { "steel_clang", new[] { 2f, 1f } },
            { "pancake", new[] { 5f, 2f } }, { "gravel", new[] { 1f, 1f } }, { "all", new[] { 8f, 3f } },
            { "wood_knock", new[] { 3f, 2f } }   // U-291: timber landing (OnLand), like a crate
        };
        readonly Dictionary<string, float[]> tok = new Dictionary<string, float[]>();   // [tokens, last time]
        public int limited;   // sounds the buckets dropped (web AUD.stats.impactLimited)

        public bool Take(string k)
        {
            float[] cfg;
            if (!BUCKETS.TryGetValue(k, out cfg)) return true;
            float now = Time.unscaledTime;
            float[] b;
            if (!tok.TryGetValue(k, out b)) { b = new[] { cfg[1], now }; tok[k] = b; }
            b[0] = Mathf.Min(cfg[1], b[0] + (now - b[1]) * cfg[0]); b[1] = now;
            if (b[0] < 1f) return false;
            b[0] -= 1f; return true;
        }

        // web matSnd: the sound's own bucket, then the shared one
        public void MatSfx(string bucket, string clip, float vol, Vector3 at)
        {
            if (!SoundOn) return;
            if (!Take(bucket) || !Take("all")) { limited++; return; }
            Sfx(clip, vol, at);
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
            Make("glass", 0.6f, t => (Noise() * 0.35f + Sin(2600f, t) * 0.3f + Sin(4100f, t) * 0.2f + Sin(6300f, t) * 0.15f) * Env(t, 0.001f, 0.09f) * 0.5f
                + (Sin(3300f, t) + Sin(5200f, t)) * Env(Mathf.Max(0, t - 0.06f), 0.002f, 0.12f) * 0.1f);   // web glass_shatter: bright partials 2.3-7.8 kHz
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
