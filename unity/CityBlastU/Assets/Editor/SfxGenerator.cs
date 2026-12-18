// U-85: Offline Physical-Modeling & ASMR DSP Sound Effects Generator for City Blast.
// 100% original procedural acoustics (modal resonator banks, Poisson micro-impact trains,
// biquad resonant filtering, chirp sub-bass with phone-speaker harmonics, soft saturation).
// Generates all 64 WAV files (28 event groups, 44.1 kHz, 16-bit PCM Mono, Peak <= -2.0 dBFS)
// into Assets/Resources/Audio/SFX/ and configures optimal mobile AudioImporter settings.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public static class SfxGenerator
    {
        public const int SampleRate = 44100;
        public const string DefaultAssetDir = "Assets/Resources/Audio/SFX";

        public struct ClipSpec
        {
            public string Name;
            public float Duration;
            public float TargetPeakDb;
            public Action<float[], System.Random> Render;
        }

        public struct ClipMetrics
        {
            public string Name;
            public int Samples;
            public float Duration;
            public float PeakDb;
            public float RmsDb;
            public float DcOffset;
            public bool Valid;
        }

        // ---------- Public Entry Points ----------

        [MenuItem("CityBlast/Generate ASMR SFX (U-85)")]
        public static void GenerateAll()
        {
            string absDir = Path.GetFullPath(DefaultAssetDir);
            var metrics = GenerateAllToFolder(absDir);

            AssetDatabase.Refresh();
            int configured = ConfigureAudioImporters(DefaultAssetDir, metrics);
            AssetDatabase.SaveAssets();

            Debug.Log(BuildSummary("GENERATE -> " + DefaultAssetDir + " (importers=" + configured + ")", metrics));
        }

        [MenuItem("CityBlast/Verify ASMR SFX In Memory (U-85)")]
        public static void VerifyAllInMemoryMenu()
        {
            VerifyAllInMemory();
        }

        public static string VerifyAllInMemory()
        {
            var specs = BuildSpecs();
            var metrics = new List<ClipMetrics>(specs.Count);
            for (int i = 0; i < specs.Count; i++)
            {
                float[] buf = Synthesize(specs[i], 1009 + i * 7919);
                metrics.Add(Measure(specs[i].Name, buf));
            }
            string report = BuildSummary("IN-MEMORY VERIFY", metrics);
            Debug.Log(report);
            return report;
        }

        public static List<ClipMetrics> GenerateAllToFolder(string absDir)
        {
            Directory.CreateDirectory(absDir);
            var specs = BuildSpecs();
            var metrics = new List<ClipMetrics>(specs.Count);
            for (int i = 0; i < specs.Count; i++)
            {
                var spec = specs[i];
                float[] buf = Synthesize(spec, 1009 + i * 7919);
                metrics.Add(Measure(spec.Name, buf));
                WriteWav16Mono(Path.Combine(absDir, spec.Name + ".wav"), buf, SampleRate);
            }
            return metrics;
        }

        static int ConfigureAudioImporters(string assetDir, List<ClipMetrics> metrics)
        {
            int count = 0;
            for (int i = 0; i < metrics.Count; i++)
            {
                string path = assetDir + "/" + metrics[i].Name + ".wav";
                var imp = AssetImporter.GetAtPath(path) as AudioImporter;
                if (imp == null) continue;
                // Clips are synthesized as native 1-channel Mono; keep forceToMono=false so Unity preserves our -2.0 dBFS headroom
                imp.forceToMono = false;
                var settings = imp.defaultSampleSettings;
                settings.loadType = metrics[i].Duration < 1.0f
                    ? AudioClipLoadType.DecompressOnLoad
                    : AudioClipLoadType.CompressedInMemory;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                settings.quality = 0.70f;
                settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                imp.defaultSampleSettings = settings;
                imp.SaveAndReimport();
                count++;
            }
            return count;
        }

        static string BuildSummary(string header, List<ClipMetrics> metrics)
        {
            int valid = 0;
            float maxPeak = -999f;
            float minPeak = 999f;
            float maxDc = 0f;
            double totalSec = 0;
            long totalBytes = 0;
            var bad = new List<string>();

            for (int i = 0; i < metrics.Count; i++)
            {
                var m = metrics[i];
                if (m.Valid && m.PeakDb <= -1.95f && m.DcOffset < 1e-3f) valid++;
                else bad.Add(m.Name + "(pk=" + m.PeakDb.ToString("F2") + "dB,dc=" + m.DcOffset.ToString("E1") + ")");
                if (m.PeakDb > maxPeak) maxPeak = m.PeakDb;
                if (m.PeakDb < minPeak) minPeak = m.PeakDb;
                if (m.DcOffset > maxDc) maxDc = m.DcOffset;
                totalSec += m.Duration;
                totalBytes += 44L + m.Samples * 2L;
            }

            var sb = new StringBuilder();
            sb.AppendFormat("[SfxGenerator U-85] {0}: {1}/{2} PASS | dur={3:F2}s | raw={4:F2}MB | peak=[{5:F2}, {6:F2}] dBFS | maxDC={7:E1}",
                header, valid, metrics.Count, totalSec, totalBytes / (1024.0 * 1024.0), minPeak, maxPeak, maxDc);
            if (bad.Count > 0)
                sb.Append(" | FAIL: ").Append(string.Join(", ", bad));
            return sb.ToString();
        }

        // ---------- Clip Registry (64 WAVs across 28 Event Groups) ----------

        public static List<ClipSpec> BuildSpecs()
        {
            var list = new List<ClipSpec>(64);

            // 1. boom_hero (2, 0.95s) — first TNT blast / Sky Strike
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "boom_hero_" + vv, Duration = 0.95f, TargetPeakDb = -2.1f, Render = (b, r) => RenderBoomHero(b, r, vv) });
            }
            // 2. boom_chain (4, 0.62s) — subsequent TNT volleys (high-passed 85Hz to prevent mud)
            for (int v = 0; v < 4; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "boom_chain_" + vv, Duration = 0.62f, TargetPeakDb = -2.5f, Render = (b, r) => RenderBoomChain(b, r, vv) });
            }
            // 3. boom_tank (2, 1.15s) — red fuel barrel detonation
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "boom_tank_" + vv, Duration = 1.15f, TargetPeakDb = -2.1f, Render = (b, r) => RenderBoomTank(b, r, vv) });
            }
            // 4. wood_snap (4, 0.30s) — dry wood fiber snap + hollow timber body
            for (int v = 0; v < 4; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "wood_snap_" + vv, Duration = 0.30f, TargetPeakDb = -2.4f, Render = (b, r) => RenderWoodSnap(b, r, vv) });
            }
            // 5. brick_crack (4, 0.38s) — stiff mortar crack + terracotta clacks
            for (int v = 0; v < 4; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "brick_crack_" + vv, Duration = 0.38f, TargetPeakDb = -2.4f, Render = (b, r) => RenderBrickCrack(b, r, vv) });
            }
            // 6. tile_clatter (3, 0.42s) — thinner roof tile clatter
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "tile_clatter_" + vv, Duration = 0.42f, TargetPeakDb = -2.6f, Render = (b, r) => RenderTileClatter(b, r, vv) });
            }
            // 7. stone_fracture (3, 0.45s) — heavy limestone split + dry rock grit
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "stone_fracture_" + vv, Duration = 0.45f, TargetPeakDb = -2.3f, Render = (b, r) => RenderStoneFracture(b, r, vv) });
            }
            // 8. glass_shatter (3, 0.65s) — crisp burst + sparkling shard rain
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "glass_shatter_" + vv, Duration = 0.65f, TargetPeakDb = -2.6f, Render = (b, r) => RenderGlassShatter(b, r, vv) });
            }
            // 9. concrete_crack (3, 0.48s) — heavy concrete/RC fracture + dry grit
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "concrete_crack_" + vv, Duration = 0.48f, TargetPeakDb = -2.2f, Render = (b, r) => RenderConcreteCrack(b, r, vv) });
            }
            // 10. steel_clang (3, 0.45s) — controlled steel beam strike
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "steel_clang_" + vv, Duration = 0.45f, TargetPeakDb = -2.5f, Render = (b, r) => RenderSteelClang(b, r, vv) });
            }
            // 11. crush_pancake (3, 0.34s) — heavy floor-pancake slam
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "crush_pancake_" + vv, Duration = 0.34f, TargetPeakDb = -2.2f, Render = (b, r) => RenderCrushPancake(b, r, vv) });
            }
            // 12. land_wood (3, 0.32s) — wood panel landing on sand + bounce clacks
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "land_wood_" + vv, Duration = 0.32f, TargetPeakDb = -2.6f, Render = (b, r) => RenderLandWood(b, r, vv) });
            }
            // 13. land_brick (3, 0.38s) — brick/stone block landing on sand + ceramic scatter
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "land_brick_" + vv, Duration = 0.38f, TargetPeakDb = -2.5f, Render = (b, r) => RenderLandBrick(b, r, vv) });
            }
            // 14. land_heavy (2, 0.44s) — concrete/steel heavy thud on sand
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "land_heavy_" + vv, Duration = 0.44f, TargetPeakDb = -2.2f, Render = (b, r) => RenderLandHeavy(b, r, vv) });
            }
            // 15. rubble_settle (2, 1.10s) — tapering pebble/brick ASMR settle
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "rubble_settle_" + vv, Duration = 1.10f, TargetPeakDb = -3.0f, Render = (b, r) => RenderRubbleSettle(b, r, vv) });
            }
            // 16. dust_whoosh (1, 1.05s) — soft filtered dust cloud hush
            list.Add(new ClipSpec { Name = "dust_whoosh", Duration = 1.05f, TargetPeakDb = -3.2f, Render = RenderDustWhoosh });
            // 17. groan_creak (2, 1.05s) — structural lean tension groan
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "groan_creak_" + vv, Duration = 1.05f, TargetPeakDb = -2.8f, Render = (b, r) => RenderGroanCreak(b, r, vv) });
            }
            // 18. timber_cascade (1, 1.50s) — cascading collapse swell (slow-mo friendly)
            list.Add(new ClipSpec { Name = "timber_cascade", Duration = 1.50f, TargetPeakDb = -2.2f, Render = RenderTimberCascade });

            // 19. tnt_place (3, 0.16s) — tactile mechanical snap-thock for TNT placement
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "tnt_place_" + vv, Duration = 0.16f, TargetPeakDb = -2.6f, Render = (b, r) => RenderTntPlace(b, r, vv) });
            }
            // 20. tnt_remove (1, 0.14s) — gentle downward pop on Undo / TNT remove
            list.Add(new ClipSpec { Name = "tnt_remove", Duration = 0.14f, TargetPeakDb = -3.0f, Render = RenderTntRemove });
            // 21. blast_press (1, 0.24s) — chunky switch detent + warm low pulse
            list.Add(new ClipSpec { Name = "blast_press", Duration = 0.24f, TargetPeakDb = -2.4f, Render = RenderBlastPress });
            // 22. fuse_tick & fuse_tick_hi (2, 0.10s) — countdown ticks + spark sizzle
            list.Add(new ClipSpec { Name = "fuse_tick", Duration = 0.10f, TargetPeakDb = -2.8f, Render = (b, r) => RenderFuseTick(b, r, false) });
            list.Add(new ClipSpec { Name = "fuse_tick_hi", Duration = 0.10f, TargetPeakDb = -2.6f, Render = (b, r) => RenderFuseTick(b, r, true) });
            // 23. pass_85 (1, 0.45s) — uplifting C6-G6 fifth chime on crossing 85%
            list.Add(new ClipSpec { Name = "pass_85", Duration = 0.45f, TargetPeakDb = -2.6f, Render = RenderPass85 });
            // 24. coin_clink (3, 0.18s) — crisp warm metallic coin clink (base C6 for pentatonic climb)
            for (int v = 0; v < 3; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "coin_clink_" + vv, Duration = 0.18f, TargetPeakDb = -2.8f, Render = (b, r) => RenderCoinClink(b, r, vv) });
            }
            // 25. chest_open (1, 0.75s) — wood latch + bright major arpeggio + coin trickle
            list.Add(new ClipSpec { Name = "chest_open", Duration = 0.75f, TargetPeakDb = -2.4f, Render = RenderChestOpen });
            // 26. ui_tap (2, 0.08s) — clean architectural toy click
            for (int v = 0; v < 2; v++)
            {
                int vv = v;
                list.Add(new ClipSpec { Name = "ui_tap_" + vv, Duration = 0.08f, TargetPeakDb = -3.2f, Render = (b, r) => RenderUiTap(b, r, vv) });
            }
            // 27. protected_warn (1, 0.30s) — soft wooden two-tone warning for keep building
            list.Add(new ClipSpec { Name = "protected_warn", Duration = 0.30f, TargetPeakDb = -2.8f, Render = RenderProtectedWarn });
            // 28. ball_swing (1, 0.55s) — sweeping low wind whoosh + chain rattle
            list.Add(new ClipSpec { Name = "ball_swing", Duration = 0.55f, TargetPeakDb = -2.6f, Render = RenderBallSwing });

            return list;
        }

        // ---------- Synthesis + Mastering Pipeline ----------

        static float[] Synthesize(ClipSpec spec, int seed)
        {
            int n = Mathf.Max(64, Mathf.RoundToInt(spec.Duration * SampleRate));
            float[] buf = new float[n];
            var rng = new System.Random(seed);
            spec.Render(buf, rng);
            Master(buf, spec.TargetPeakDb);
            return buf;
        }

        static void Master(float[] buf, float targetPeakDb)
        {
            int n = buf.Length;
            // 1) Guard NaN/Inf and compute DC mean
            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                float x = buf[i];
                if (float.IsNaN(x) || float.IsInfinity(x)) x = 0f;
                buf[i] = x;
                sum += x;
            }
            float dc = (float)(sum / n);
            for (int i = 0; i < n; i++) buf[i] -= dc;

            // 2) Smooth edge fades (1 ms in, 8-25 ms out) + weighted DC removal so DC == 0 while edges stay strictly 0 (zero click)
            int fi = Mathf.Min(n / 6, Mathf.RoundToInt(0.001f * SampleRate));
            int fo = Mathf.Min(n / 3, Mathf.RoundToInt(Mathf.Clamp(n / (float)SampleRate * 0.08f, 0.008f, 0.025f) * SampleRate));
            double sumAfterFade = 0.0;
            double sumW = 0.0;
            for (int i = 0; i < n; i++)
            {
                float w = 1f;
                if (i < fi)
                    w *= 0.5f - 0.5f * Mathf.Cos(Mathf.PI * i / Mathf.Max(1, fi));
                int ri = n - 1 - i;
                if (ri < fo)
                    w *= 0.5f - 0.5f * Mathf.Cos(Mathf.PI * ri / Mathf.Max(1, fo));
                buf[i] *= w;
                sumAfterFade += buf[i];
                sumW += w;
            }
            if (sumW > 1.0)
            {
                float dcW = (float)(sumAfterFade / sumW);
                for (int i = 0; i < n; i++)
                {
                    float w = 1f;
                    if (i < fi)
                        w *= 0.5f - 0.5f * Mathf.Cos(Mathf.PI * i / Mathf.Max(1, fi));
                    int ri = n - 1 - i;
                    if (ri < fo)
                        w *= 0.5f - 0.5f * Mathf.Cos(Mathf.PI * ri / Mathf.Max(1, fo));
                    buf[i] -= dcW * w;
                }
            }

            // 3) Normalize peak strictly to targetPeakDb (<= -2.0 dBFS headroom)
            float peak = 0f;
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Abs(buf[i]);
                if (a > peak) peak = a;
            }
            if (peak > 1e-6f)
            {
                float targetLin = Mathf.Pow(10f, Mathf.Min(targetPeakDb, -2.05f) / 20f);
                float g = targetLin / peak;
                for (int i = 0; i < n; i++) buf[i] *= g;
            }
        }

        static ClipMetrics Measure(string name, float[] buf)
        {
            float peak = 0f;
            double sum = 0.0;
            double sq = 0.0;
            bool ok = true;
            for (int i = 0; i < buf.Length; i++)
            {
                float x = buf[i];
                if (float.IsNaN(x) || float.IsInfinity(x)) { ok = false; continue; }
                float a = Mathf.Abs(x);
                if (a > peak) peak = a;
                sum += x;
                sq += x * x;
            }
            float rms = Mathf.Sqrt((float)(sq / Mathf.Max(1, buf.Length)));
            return new ClipMetrics
            {
                Name = name,
                Samples = buf.Length,
                Duration = buf.Length / (float)SampleRate,
                PeakDb = peak > 1e-7f ? 20f * Mathf.Log10(peak) : -120f,
                RmsDb = rms > 1e-7f ? 20f * Mathf.Log10(rms) : -120f,
                DcOffset = Mathf.Abs((float)(sum / Mathf.Max(1, buf.Length))),
                Valid = ok && peak > 1e-3f
            };
        }

        // ---------- DSP Primitives (Biquad, Modal Resonator, Noise) ----------

        struct Biquad
        {
            float b0, b1, b2, a1, a2, z1, z2;

            public static Biquad LowPass(float freq, float q)
            {
                float w0 = 2f * Mathf.PI * Mathf.Clamp(freq, 20f, SampleRate * 0.45f) / SampleRate;
                float c = Mathf.Cos(w0), s = Mathf.Sin(w0), alpha = s / (2f * Mathf.Max(0.1f, q));
                float a0 = 1f + alpha;
                return new Biquad { b0 = (1f - c) * 0.5f / a0, b1 = (1f - c) / a0, b2 = (1f - c) * 0.5f / a0, a1 = -2f * c / a0, a2 = (1f - alpha) / a0 };
            }

            public static Biquad HighPass(float freq, float q)
            {
                float w0 = 2f * Mathf.PI * Mathf.Clamp(freq, 20f, SampleRate * 0.45f) / SampleRate;
                float c = Mathf.Cos(w0), s = Mathf.Sin(w0), alpha = s / (2f * Mathf.Max(0.1f, q));
                float a0 = 1f + alpha;
                return new Biquad { b0 = (1f + c) * 0.5f / a0, b1 = -(1f + c) / a0, b2 = (1f + c) * 0.5f / a0, a1 = -2f * c / a0, a2 = (1f - alpha) / a0 };
            }

            public static Biquad BandPass(float freq, float q)
            {
                float w0 = 2f * Mathf.PI * Mathf.Clamp(freq, 20f, SampleRate * 0.45f) / SampleRate;
                float c = Mathf.Cos(w0), s = Mathf.Sin(w0), alpha = s / (2f * Mathf.Max(0.1f, q));
                float a0 = 1f + alpha;
                return new Biquad { b0 = alpha / a0, b1 = 0f, b2 = -alpha / a0, a1 = -2f * c / a0, a2 = (1f - alpha) / a0 };
            }

            public float Process(float x)
            {
                float y = b0 * x + z1;
                z1 = b1 * x - a1 * y + z2;
                z2 = b2 * x - a2 * y;
                return y;
            }
        }

        static float NextF(System.Random r, float lo, float hi) { return lo + (float)r.NextDouble() * (hi - lo); }
        static float White(System.Random r) { return (float)(r.NextDouble() * 2.0 - 1.0); }
        static float SoftClip(float x) { return (float)Math.Tanh(x); }

        static void ApplyFilter(float[] buf, ref Biquad f)
        {
            for (int i = 0; i < buf.Length; i++) buf[i] = f.Process(buf[i]);
        }

        // Physical modal strike: contact transient click + damped resonant body modes
        static void AddModalStrike(float[] buf, System.Random r, float tStart, float amp, float[] freqs, float[] decays, float[] gains, float clickFreq, float clickAmp, float clickMs)
        {
            int i0 = Mathf.RoundToInt(tStart * SampleRate);
            if (i0 >= buf.Length) return;
            int n = buf.Length;

            float[] phases = new float[freqs.Length];
            for (int m = 0; m < freqs.Length; m++) phases[m] = NextF(r, 0f, Mathf.PI * 0.35f);

            var clickBp = Biquad.BandPass(clickFreq, 1.4f);
            int clickSamples = Mathf.Max(8, Mathf.RoundToInt(clickMs * 0.001f * SampleRate));

            float maxDecay = 0.02f;
            for (int m = 0; m < decays.Length; m++) if (decays[m] > maxDecay) maxDecay = decays[m];
            int iEnd = Mathf.Min(n, i0 + Mathf.RoundToInt((maxDecay * 5.5f + 0.01f) * SampleRate));

            for (int i = i0; i < iEnd; i++)
            {
                int k = i - i0;
                float t = k / (float)SampleRate;
                float s = 0f;

                if (k < clickSamples)
                {
                    float cEnv = Mathf.Exp(-t / Mathf.Max(0.001f, clickMs * 0.00038f));
                    s += clickBp.Process(White(r)) * cEnv * clickAmp;
                }

                for (int m = 0; m < freqs.Length; m++)
                {
                    float env = Mathf.Exp(-t / decays[m]);
                    if (env < 1e-4f) continue;
                    s += Mathf.Sin(2f * Mathf.PI * freqs[m] * t + phases[m]) * env * gains[m];
                }
                buf[i] += s * amp;
            }
        }

        static void AddFilteredNoiseBurst(float[] buf, System.Random r, float tStart, float dur, float amp, Biquad filter, float attackMs, float decayTau)
        {
            int i0 = Mathf.RoundToInt(tStart * SampleRate);
            int len = Mathf.Min(buf.Length - i0, Mathf.RoundToInt(dur * SampleRate));
            if (i0 < 0 || len <= 0) return;
            float attS = Mathf.Max(0.0005f, attackMs * 0.001f);
            for (int k = 0; k < len; k++)
            {
                float t = k / (float)SampleRate;
                float att = Mathf.Clamp01(t / attS);
                float env = att * Mathf.Exp(-t / Mathf.Max(0.003f, decayTau));
                buf[i0 + k] += filter.Process(White(r)) * env * amp;
            }
        }

        // ---------- 28 Event-Group Recipes ----------

        // 1. boom_hero (0.95s): crisp 18ms crack + sub chirp 135->36Hz + phone-friendly 2nd/3rd harmonics + tight air roar
        static void RenderBoomHero(float[] buf, System.Random r, int v)
        {
            float fStart = v == 0 ? 138f : 126f;
            float fEnd = v == 0 ? 36f : 33f;
            float phase = 0f;
            var crackBp = Biquad.BandPass(v == 0 ? 2500f : 2150f, 0.9f);
            var bodyLp = Biquad.LowPass(v == 0 ? 420f : 370f, 0.72f);
            var airBp = Biquad.BandPass(780f, 0.75f);

            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                // Layer 1: sharp initial detonation transient (0-24 ms)
                float crack = crackBp.Process(White(r)) * Mathf.Exp(-t / 0.011f) * 1.15f;
                // Layer 2: sub-bass chirp + warm harmonics for mobile speaker punch
                float f = fEnd + (fStart - fEnd) * Mathf.Exp(-t / 0.055f);
                phase += 2f * Mathf.PI * f / SampleRate;
                float subEnv = Mathf.Exp(-t / 0.19f) * (1f - Mathf.Exp(-t / 0.003f));
                float sub = (Mathf.Sin(phase) + 0.42f * Mathf.Sin(phase * 2f) + 0.18f * Mathf.Sin(phase * 3f)) * subEnv * 0.95f;
                // Layer 3: tight roaring shock tail (0.95s)
                float w = White(r);
                float roar = bodyLp.Process(w) * Mathf.Exp(-t / 0.25f) * 0.90f;
                float air = airBp.Process(w) * Mathf.Exp(-t / 0.14f) * 0.40f;
                buf[i] = SoftClip((crack + sub + roar + air) * 1.15f);
            }
        }

        // 2. boom_chain (0.62s): punchy volley explosions, HP 85Hz so 15-26 TNT stay crisp & un-muddied
        static void RenderBoomChain(float[] buf, System.Random r, int v)
        {
            float[] fStarts = { 165f, 150f, 178f, 142f };
            float[] crackFs = { 2800f, 2300f, 3200f, 1950f };
            float phase = 0f;
            var crackBp = Biquad.BandPass(crackFs[v % 4], 1.1f);
            var roarLp = Biquad.LowPass(520f + v * 55f, 0.75f);

            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float crack = crackBp.Process(White(r)) * Mathf.Exp(-t / 0.009f) * 1.10f;
                float f = 68f + (fStarts[v % 4] - 68f) * Mathf.Exp(-t / 0.040f);
                phase += 2f * Mathf.PI * f / SampleRate;
                float punch = (Mathf.Sin(phase) + 0.36f * Mathf.Sin(phase * 2f)) * Mathf.Exp(-t / 0.12f) * 0.85f;
                float roar = roarLp.Process(White(r)) * Mathf.Exp(-t / 0.16f) * 0.78f;
                buf[i] = SoftClip((crack + punch + roar) * 1.1f);
            }
            var hp = Biquad.HighPass(85f, 0.707f);
            ApplyFilter(buf, ref hp);
        }

        // 3. boom_tank (1.15s): metallic canister rupture + pressurized fireball rumble
        static void RenderBoomTank(float[] buf, System.Random r, int v)
        {
            RenderBoomHero(buf, r, v);
            AddModalStrike(buf, r, 0.0f, 0.42f,
                new[] { 640f + v * 45f, 1380f, 2420f, 3650f },
                new[] { 0.16f, 0.11f, 0.07f, 0.04f },
                new[] { 0.55f, 0.45f, 0.35f, 0.25f },
                3100f, 0.7f, 12f);
            // Secondary pressurized fire-whoosh swell
            AddFilteredNoiseBurst(buf, r, 0.03f, 1.05f, 0.55f, Biquad.BandPass(340f, 0.65f), 40f, 0.36f);
        }

        // 4. wood_snap (0.30s): 2-4 dry timber fiber cracks + hollow resonant body
        static void RenderWoodSnap(float[] buf, System.Random r, int v)
        {
            float baseF = 390f + v * 58f;
            int snaps = 2 + (v % 3);
            for (int k = 0; k < snaps; k++)
            {
                float t0 = k == 0 ? 0f : NextF(r, 0.012f, 0.065f) * k;
                float amp = k == 0 ? 1.0f : NextF(r, 0.45f, 0.78f);
                float pitch = NextF(r, 0.92f, 1.12f);
                AddModalStrike(buf, r, t0, amp,
                    new[] { baseF * pitch, baseF * 1.64f * pitch, baseF * 2.41f * pitch, baseF * 3.55f * pitch },
                    new[] { 0.055f, 0.034f, 0.020f, 0.011f },
                    new[] { 0.65f, 0.50f, 0.35f, 0.20f },
                    NextF(r, 2400f, 4400f), 1.35f, NextF(r, 4.5f, 8.0f));
            }
        }

        // 5. brick_crack (0.38s): stiff mortar fracture + 3-5 dry terracotta ceramic clacks
        static void RenderBrickCrack(float[] buf, System.Random r, int v)
        {
            // Initial dry mortar split
            AddFilteredNoiseBurst(buf, r, 0f, 0.14f, 0.75f, Biquad.BandPass(1350f + v * 160f, 1.1f), 1.5f, 0.032f);
            AddFilteredNoiseBurst(buf, r, 0f, 0.18f, 0.55f, Biquad.LowPass(420f, 0.8f), 2f, 0.045f);

            int clacks = 3 + (v % 3);
            for (int k = 0; k < clacks; k++)
            {
                float t0 = k == 0 ? 0.005f : NextF(r, 0.025f, 0.22f);
                float p = NextF(r, 0.88f, 1.18f);
                AddModalStrike(buf, r, t0, NextF(r, 0.45f, 0.95f),
                    new[] { 1280f * p, 2140f * p, 3380f * p, 4750f * p },
                    new[] { 0.052f, 0.036f, 0.022f, 0.013f },
                    new[] { 0.62f, 0.55f, 0.40f, 0.24f },
                    2900f * p, 0.85f, 5.5f);
            }
        }

        // 6. tile_clatter (0.42s): higher, thinner roof tile cascade
        static void RenderTileClatter(float[] buf, System.Random r, int v)
        {
            int hits = 5 + v;
            for (int k = 0; k < hits; k++)
            {
                float t0 = k * NextF(r, 0.024f, 0.052f);
                float p = NextF(r, 0.90f, 1.16f);
                float amp = Mathf.Lerp(0.95f, 0.32f, k / (float)hits);
                AddModalStrike(buf, r, t0, amp,
                    new[] { 1820f * p, 3040f * p, 4560f * p, 6100f * p },
                    new[] { 0.046f, 0.032f, 0.020f, 0.012f },
                    new[] { 0.55f, 0.62f, 0.44f, 0.24f },
                    3800f * p, 0.72f, 4.0f);
            }
        }

        // 7. stone_fracture (0.45s): deep heavy limestone split + dry rock slide
        static void RenderStoneFracture(float[] buf, System.Random r, int v)
        {
            float p = 0.94f + v * 0.06f;
            AddModalStrike(buf, r, 0f, 0.95f,
                new[] { 235f * p, 485f * p, 890f * p, 1520f * p },
                new[] { 0.11f, 0.075f, 0.045f, 0.024f },
                new[] { 0.78f, 0.56f, 0.42f, 0.26f },
                1900f * p, 1.05f, 9f);
            AddFilteredNoiseBurst(buf, r, 0.015f, 0.34f, 0.62f, Biquad.BandPass(2150f * p, 1.0f), 8f, 0.11f);
            for (int k = 0; k < 3; k++)
            {
                float t0 = NextF(r, 0.045f, 0.25f);
                float sp = NextF(r, 0.85f, 1.22f);
                AddModalStrike(buf, r, t0, NextF(r, 0.30f, 0.55f),
                    new[] { 780f * sp, 1490f * sp, 2450f * sp },
                    new[] { 0.040f, 0.025f, 0.014f },
                    new[] { 0.55f, 0.45f, 0.30f },
                    2400f, 0.55f, 4f);
            }
        }

        // 8. glass_shatter (0.65s): crystalline crack + sparkling cascade of 11-14 tiny glass shards
        static void RenderGlassShatter(float[] buf, System.Random r, int v)
        {
            AddFilteredNoiseBurst(buf, r, 0f, 0.09f, 0.85f, Biquad.HighPass(3800f, 0.85f), 0.6f, 0.022f);
            int shards = 11 + v * 2;
            for (int k = 0; k < shards; k++)
            {
                float u = k / (float)shards;
                float t0 = u * u * 0.42f + NextF(r, 0f, 0.025f);
                float f0 = NextF(r, 3400f, 7200f);
                float amp = Mathf.Lerp(0.75f, 0.18f, u) * NextF(r, 0.7f, 1.1f);
                AddModalStrike(buf, r, t0, amp,
                    new[] { f0, f0 * 1.37f, Mathf.Min(12500f, f0 * 1.89f) },
                    new[] { NextF(r, 0.045f, 0.12f), NextF(r, 0.030f, 0.08f), 0.024f },
                    new[] { 0.65f, 0.48f, 0.30f },
                    Mathf.Min(11000f, f0 * 1.2f), 0.42f, 2.5f);
            }
        }

        // 9. concrete_crack (0.48s): heavy deep break + dry aggregate grit
        static void RenderConcreteCrack(float[] buf, System.Random r, int v)
        {
            float p = 0.92f + v * 0.08f;
            AddModalStrike(buf, r, 0f, 1.0f,
                new[] { 118f * p, 232f * p, 410f * p, 780f * p },
                new[] { 0.13f, 0.085f, 0.050f, 0.028f },
                new[] { 0.85f, 0.60f, 0.38f, 0.22f },
                1450f, 1.1f, 10f);
            AddFilteredNoiseBurst(buf, r, 0.008f, 0.38f, 0.68f, Biquad.BandPass(2800f, 0.8f), 5f, 0.12f);
            AddFilteredNoiseBurst(buf, r, 0f, 0.25f, 0.65f, Biquad.LowPass(260f, 0.75f), 2f, 0.08f);
        }

        // 10. steel_clang (0.45s): punchy controlled inharmonic metal impact (no shrill fatigue)
        static void RenderSteelClang(float[] buf, System.Random r, int v)
        {
            float p = 0.93f + v * 0.075f;
            AddModalStrike(buf, r, 0f, 0.95f,
                new[] { 560f * p, 1435f * p, 2610f * p, 3980f * p },
                new[] { 0.24f, 0.17f, 0.11f, 0.065f },
                new[] { 0.62f, 0.58f, 0.40f, 0.22f },
                3200f, 0.85f, 6f);
        }

        // 11. crush_pancake (0.34s): weighty slab slam
        static void RenderCrushPancake(float[] buf, System.Random r, int v)
        {
            float phase = 0f;
            var crunchBp = Biquad.BandPass(640f + v * 90f, 0.85f);
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float f = 42f + (96f - 42f) * Mathf.Exp(-t / 0.045f);
                phase += 2f * Mathf.PI * f / SampleRate;
                float thump = (Mathf.Sin(phase) + 0.35f * Mathf.Sin(phase * 2f)) * Mathf.Exp(-t / 0.095f) * 0.95f;
                float crunch = crunchBp.Process(White(r)) * Mathf.Exp(-t / 0.065f) * 0.85f;
                buf[i] = SoftClip((thump + crunch) * 1.1f);
            }
        }

        // 12. land_wood (0.32s): sand thud + hollow bouncing wood clacks
        static void RenderLandWood(float[] buf, System.Random r, int v)
        {
            AddFilteredNoiseBurst(buf, r, 0f, 0.18f, 0.65f, Biquad.LowPass(240f, 0.8f), 2f, 0.055f);
            AddFilteredNoiseBurst(buf, r, 0.005f, 0.16f, 0.35f, Biquad.BandPass(1300f, 0.9f), 4f, 0.045f);
            float baseF = 340f + v * 50f;
            AddModalStrike(buf, r, 0f, 0.85f,
                new[] { baseF, baseF * 1.58f, baseF * 2.32f },
                new[] { 0.060f, 0.036f, 0.020f },
                new[] { 0.65f, 0.45f, 0.25f },
                1800f, 0.6f, 5f);
            // Secondary bounce clack
            AddModalStrike(buf, r, NextF(r, 0.065f, 0.115f), 0.48f,
                new[] { baseF * 1.12f, baseF * 1.76f },
                new[] { 0.045f, 0.025f },
                new[] { 0.55f, 0.35f },
                2100f, 0.45f, 4f);
        }

        // 13. land_brick (0.38s): sand thump + 4-5 ceramic brick scatter clacks
        static void RenderLandBrick(float[] buf, System.Random r, int v)
        {
            AddFilteredNoiseBurst(buf, r, 0f, 0.20f, 0.72f, Biquad.LowPass(230f, 0.75f), 2f, 0.060f);
            AddFilteredNoiseBurst(buf, r, 0.008f, 0.22f, 0.40f, Biquad.BandPass(1650f, 0.85f), 5f, 0.065f);
            int clacks = 4 + (v % 2);
            for (int k = 0; k < clacks; k++)
            {
                float t0 = k == 0 ? 0.004f : NextF(r, 0.03f, 0.24f);
                float p = NextF(r, 0.86f, 1.18f);
                AddModalStrike(buf, r, t0, Mathf.Lerp(0.75f, 0.26f, k / (float)clacks),
                    new[] { 1220f * p, 2080f * p, 3260f * p },
                    new[] { 0.042f, 0.028f, 0.016f },
                    new[] { 0.58f, 0.48f, 0.30f },
                    2600f, 0.55f, 4f);
            }
        }

        // 14. land_heavy (0.44s): deep sand-pad thump + earth vibration
        static void RenderLandHeavy(float[] buf, System.Random r, int v)
        {
            float phase = 0f;
            var sandLp = Biquad.LowPass(210f + v * 25f, 0.75f);
            var gritBp = Biquad.BandPass(1400f, 0.8f);
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float f = 38f + (88f - 38f) * Mathf.Exp(-t / 0.060f);
                phase += 2f * Mathf.PI * f / SampleRate;
                float thud = (Mathf.Sin(phase) + 0.30f * Mathf.Sin(phase * 2f)) * Mathf.Exp(-t / 0.13f) * 0.95f;
                float sand = sandLp.Process(White(r)) * Mathf.Exp(-t / 0.12f) * 0.70f;
                float grit = gritBp.Process(White(r)) * Mathf.Exp(-t / 0.085f) * 0.32f;
                buf[i] = SoftClip((thud + sand + grit) * 1.1f);
            }
        }

        // 15. rubble_settle (1.10s): tapering ASMR pebble/brick roll settle
        static void RenderRubbleSettle(float[] buf, System.Random r, int v)
        {
            int grains = 30 + v * 6;
            for (int k = 0; k < grains; k++)
            {
                float u = k / (float)grains;
                float t0 = (u * u * 0.82f + NextF(r, 0f, 0.08f)) * 0.96f;
                if (t0 >= 1.02f) continue;
                float p = NextF(r, 0.75f, 1.45f);
                float amp = Mathf.Lerp(0.62f, 0.14f, u) * NextF(r, 0.6f, 1.15f);
                AddModalStrike(buf, r, t0, amp,
                    new[] { 1450f * p, 2650f * p, 4100f * p },
                    new[] { 0.026f, 0.018f, 0.011f },
                    new[] { 0.52f, 0.44f, 0.28f },
                    3100f * p, 0.55f, 3.0f);
            }
            AddFilteredNoiseBurst(buf, r, 0f, 1.0f, 0.24f, Biquad.BandPass(1800f, 0.7f), 60f, 0.36f);
        }

        // 16. dust_whoosh (1.05s): smooth warm settling air & dust wave
        static void RenderDustWhoosh(float[] buf, System.Random r)
        {
            float z1 = 0f, z2 = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / 1.05f;
                float env = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.68f)) * Mathf.Exp(-t * 1.1f);
                float fc = Mathf.Lerp(920f, 240f, u);
                float a = Mathf.Clamp(2f * Mathf.PI * fc / SampleRate, 0.01f, 0.45f);
                float x = White(r);
                z1 += a * (x - z1);
                z2 += a * (z1 - z2);
                buf[i] = z2 * env * 2.2f;
            }
        }

        // 17. groan_creak (1.05s): organic structural tension groan + stick-slip creaks
        static void RenderGroanCreak(float[] buf, System.Random r, int v)
        {
            float baseF = v == 0 ? 94f : 112f;
            float phase = 0f;
            var bp = Biquad.BandPass(baseF * 2.8f, 2.2f);
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / 1.05f;
                float env = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.75f));
                float vib = Mathf.Sin(2f * Mathf.PI * (6.5f + u * 5.0f) * t);
                float f = baseF * (1f - 0.18f * u + 0.035f * vib);
                phase += 2f * Mathf.PI * f / SampleRate;
                // Saw-like bowed wood/masonry tension harmonic spectrum
                float saw = Mathf.Sin(phase) * 0.65f + Mathf.Sin(phase * 2f) * 0.42f + Mathf.Sin(phase * 3f) * 0.28f + Mathf.Sin(phase * 5f) * 0.14f;
                float grit = bp.Process(White(r)) * (0.25f + 0.25f * Mathf.Max(0f, vib));
                buf[i] = (saw + grit) * env * 0.65f;
            }
            for (int k = 0; k < 4; k++)
                AddModalStrike(buf, r, NextF(r, 0.12f, 0.78f), 0.24f,
                    new[] { 620f, 1180f }, new[] { 0.03f, 0.018f }, new[] { 0.5f, 0.4f }, 1900f, 0.45f, 3.5f);
        }

        // 18. timber_cascade (1.50s): sweeping multi-story collapse rumble (slow-mo 0.35x ready)
        static void RenderTimberCascade(float[] buf, System.Random r)
        {
            var lp = Biquad.LowPass(380f, 0.75f);
            var mid = Biquad.BandPass(920f, 0.8f);
            float phase = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / 1.50f;
                float env = Mathf.Clamp01(t / 0.16f) * Mathf.Exp(-Mathf.Max(0f, t - 0.28f) / 0.52f);
                float w = White(r);
                float f = Mathf.Lerp(74f, 40f, u);
                phase += 2f * Mathf.PI * f / SampleRate;
                float rumble = lp.Process(w) * 1.15f + Mathf.Sin(phase) * 0.42f;
                float crunches = mid.Process(w) * (0.35f + 0.35f * Mathf.Sin(t * 28f) * Mathf.Sin(t * 17f));
                buf[i] = SoftClip((rumble + crunches) * env * 1.05f);
            }
            // Layered mid-collapse structural thuds
            for (int k = 0; k < 7; k++)
            {
                float t0 = 0.08f + k * 0.15f + NextF(r, -0.02f, 0.03f);
                float p = NextF(r, 0.85f, 1.25f);
                AddModalStrike(buf, r, t0, Mathf.Lerp(0.55f, 0.22f, k / 7f),
                    new[] { 320f * p, 780f * p, 1450f * p },
                    new[] { 0.075f, 0.045f, 0.025f },
                    new[] { 0.6f, 0.45f, 0.3f },
                    1800f, 0.45f, 6f);
            }
        }

        // 19. tnt_place (0.16s): satisfying tactile snap-thock (scales cleanly with +2.5% combo pitch)
        static void RenderTntPlace(float[] buf, System.Random r, int v)
        {
            float p = 0.97f + v * 0.03f;
            float phase = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float f = (128f + 98f * Mathf.Exp(-t / 0.018f)) * p;
                phase += 2f * Mathf.PI * f / SampleRate;
                buf[i] = Mathf.Sin(phase) * Mathf.Exp(-t / 0.032f) * 0.75f;
            }
            AddModalStrike(buf, r, 0f, 0.82f,
                new[] { 620f * p, 1480f * p, 2450f * p },
                new[] { 0.028f, 0.018f, 0.010f },
                new[] { 0.55f, 0.50f, 0.30f },
                2200f * p, 0.90f, 4.0f);
        }

        // 20. tnt_remove (0.14s): soft downward pitch pop
        static void RenderTntRemove(float[] buf, System.Random r)
        {
            float phase = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float f = 185f + 240f * Mathf.Exp(-t / 0.026f);
                phase += 2f * Mathf.PI * f / SampleRate;
                buf[i] = (Mathf.Sin(phase) + 0.22f * Mathf.Sin(phase * 2f)) * Mathf.Exp(-t / 0.038f) * 0.85f;
            }
            AddFilteredNoiseBurst(buf, r, 0f, 0.03f, 0.22f, Biquad.BandPass(1600f, 1.4f), 1f, 0.008f);
        }

        // 21. blast_press (0.24s): mechanical red-button click + warm arming thump
        static void RenderBlastPress(float[] buf, System.Random r)
        {
            float phase = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float f = 82f + 130f * Mathf.Exp(-t / 0.025f);
                phase += 2f * Mathf.PI * f / SampleRate;
                buf[i] = (Mathf.Sin(phase) + 0.30f * Mathf.Sin(phase * 2f)) * Mathf.Exp(-t / 0.068f) * 0.90f;
            }
            AddModalStrike(buf, r, 0f, 0.85f,
                new[] { 980f, 2150f, 3600f },
                new[] { 0.024f, 0.014f, 0.009f },
                new[] { 0.60f, 0.50f, 0.30f },
                2800f, 0.95f, 4.5f);
            // Second switch release detent at 38ms
            AddModalStrike(buf, r, 0.038f, 0.42f,
                new[] { 1320f, 2750f }, new[] { 0.016f, 0.010f }, new[] { 0.5f, 0.35f }, 3200f, 0.5f, 3f);
        }

        // 22. fuse_tick / fuse_tick_hi (0.10s): woody-metallic tick + 25ms spark hiss
        static void RenderFuseTick(float[] buf, System.Random r, bool hi)
        {
            float f0 = hi ? 1174.66f : 783.99f; // D6 / G5
            AddModalStrike(buf, r, 0f, 0.90f,
                new[] { f0, f0 * 2.0f, f0 * 3.12f },
                new[] { 0.032f, 0.018f, 0.010f },
                new[] { 0.72f, 0.38f, 0.18f },
                3800f, 0.55f, 3.0f);
            AddFilteredNoiseBurst(buf, r, 0.006f, 0.045f, 0.32f, Biquad.HighPass(4800f, 0.9f), 2f, 0.015f);
        }

        // 23. pass_85 (0.45s): warm C6 -> G6 marimba-bell chime on passing 85%
        static void RenderPass85(float[] buf, System.Random r)
        {
            AddModalStrike(buf, r, 0.000f, 0.78f,
                new[] { 1046.50f, 2093.00f, 3139.50f },
                new[] { 0.18f, 0.10f, 0.055f },
                new[] { 0.75f, 0.32f, 0.14f },
                2600f, 0.25f, 3f);
            AddModalStrike(buf, r, 0.052f, 0.90f,
                new[] { 1567.98f, 3135.96f, 4703.94f },
                new[] { 0.26f, 0.14f, 0.075f },
                new[] { 0.80f, 0.34f, 0.16f },
                3200f, 0.28f, 3f);
        }

        // 24. coin_clink (0.18s): clean warm metallic coin chime (tuned to C6 for pentatonic scaling)
        static void RenderCoinClink(float[] buf, System.Random r, int v)
        {
            float det = 1f + (v - 1) * 0.006f;
            float f0 = 1046.50f * det;
            AddModalStrike(buf, r, 0f, 0.92f,
                new[] { f0, f0 * 2.0f, f0 * 2.71f, f0 * 4.18f },
                new[] { 0.105f, 0.068f, 0.042f, 0.024f },
                new[] { 0.68f, 0.42f, 0.28f, 0.14f },
                4600f, 0.32f, 2.5f);
        }

        // 25. chest_open (0.75s): wood latch pop + C5-E5-G5-C6 arpeggio + short coin trickle
        static void RenderChestOpen(float[] buf, System.Random r)
        {
            // Wooden chest latch pop
            AddModalStrike(buf, r, 0f, 0.75f,
                new[] { 360f, 780f, 1420f }, new[] { 0.045f, 0.026f, 0.014f }, new[] { 0.65f, 0.45f, 0.25f },
                2100f, 0.65f, 5f);
            // Bright ascending major arpeggio
            float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
            for (int k = 0; k < notes.Length; k++)
            {
                float t0 = 0.055f + k * 0.068f;
                float f = notes[k];
                AddModalStrike(buf, r, t0, 0.62f + k * 0.06f,
                    new[] { f, f * 2f, f * 3f },
                    new[] { 0.24f, 0.13f, 0.07f },
                    new[] { 0.72f, 0.32f, 0.14f },
                    3000f, 0.18f, 2.5f);
            }
            // Short celebratory coin trickle
            float[] penta = { 1046.5f, 1174.7f, 1318.5f, 1568.0f, 1760.0f };
            for (int k = 0; k < 5; k++)
            {
                float f = penta[k];
                AddModalStrike(buf, r, 0.28f + k * 0.055f, 0.34f,
                    new[] { f, f * 2.71f }, new[] { 0.075f, 0.032f }, new[] { 0.65f, 0.28f }, 4800f, 0.18f, 2f);
            }
        }

        // 26. ui_tap (0.08s): clean tactile wood-matte toy click (800-3500 Hz, zero 8kHz harshness)
        static void RenderUiTap(float[] buf, System.Random r, int v)
        {
            float f0 = v == 0 ? 1120f : 1240f;
            AddModalStrike(buf, r, 0f, 0.88f,
                new[] { f0, f0 * 1.92f },
                new[] { 0.016f, 0.009f },
                new[] { 0.72f, 0.34f },
                2100f, 0.65f, 3.0f);
        }

        // 27. protected_warn (0.30s): soft two-beat wooden marimba warning (F4 -> C4)
        static void RenderProtectedWarn(float[] buf, System.Random r)
        {
            AddModalStrike(buf, r, 0.000f, 0.80f,
                new[] { 349.23f, 698.46f, 1047.69f },
                new[] { 0.085f, 0.045f, 0.022f },
                new[] { 0.78f, 0.30f, 0.12f },
                1100f, 0.22f, 4f);
            AddModalStrike(buf, r, 0.105f, 0.85f,
                new[] { 261.63f, 523.25f, 784.88f },
                new[] { 0.125f, 0.060f, 0.028f },
                new[] { 0.82f, 0.30f, 0.12f },
                900f, 0.22f, 4f);
        }

        // 28. ball_swing (0.55s): sweeping low air whoosh + light steel chain links
        static void RenderBallSwing(float[] buf, System.Random r)
        {
            float z1 = 0f, z2 = 0f;
            for (int i = 0; i < buf.Length; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / 0.55f;
                float env = Mathf.Sin(Mathf.PI * u);
                float fc = 220f + 520f * env * env;
                float a = Mathf.Clamp(2f * Mathf.PI * fc / SampleRate, 0.01f, 0.45f);
                float x = White(r);
                z1 += a * (x - z1);
                z2 += a * (z1 - z2);
                buf[i] = (z1 - z2) * env * 2.8f;
            }
            // Subtle steel chain rattle during swing
            for (int k = 0; k < 5; k++)
            {
                float t0 = 0.06f + k * 0.082f + NextF(r, -0.01f, 0.015f);
                float p = NextF(r, 0.90f, 1.18f);
                AddModalStrike(buf, r, t0, 0.26f,
                    new[] { 2250f * p, 3950f * p, 5800f * p },
                    new[] { 0.032f, 0.020f, 0.012f },
                    new[] { 0.55f, 0.42f, 0.24f },
                    4400f, 0.35f, 2.5f);
            }
        }

        // ---------- 16-bit PCM Mono WAV Writer ----------

        static void WriteWav16Mono(string filePath, float[] samples, int sampleRate)
        {
            int dataBytes = samples.Length * 2;
            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write(Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1);             // PCM
                bw.Write((short)1);             // Mono
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);       // ByteRate
                bw.Write((short)2);             // BlockAlign
                bw.Write((short)16);            // BitsPerSample
                bw.Write(Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    float s = Mathf.Clamp(samples[i], -1f, 1f);
                    bw.Write((short)Mathf.RoundToInt(s * 32767f));
                }
            }
        }
    }
}
