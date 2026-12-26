using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 効果音と BGM をすべてプログラムで合成する（音声ファイル不要）。
    /// BGM はこのゲームのためのオリジナル曲（村・フィールド・ボス・物語の本など）。
    /// </summary>
    public class AudioFX : MonoBehaviour
    {
        const int SR = 22050;
        static readonly System.Random rng = new System.Random(7);

        readonly Dictionary<string, AudioClip> sfx = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, AudioClip> music = new Dictionary<string, AudioClip>();
        AudioSource ui, musicA, musicB;
        bool aIsActive;
        string currentTrack = "";
        Coroutine fadeRoutine;

        public static AudioFX Create()
        {
            var go = new GameObject("Audio");
            var a = go.AddComponent<AudioFX>();
            a.Build();
            return a;
        }

        void Build()
        {
            ui = gameObject.AddComponent<AudioSource>();
            ui.spatialBlend = 0f;
            musicA = gameObject.AddComponent<AudioSource>();
            musicB = gameObject.AddComponent<AudioSource>();
            foreach (var m in new[] { musicA, musicB })
            {
                m.loop = true;
                m.spatialBlend = 0f;
                m.volume = 0f;
            }

            // --- 効果音 ---
            sfx["swing"] = Clip("swing", Swing());
            sfx["hit"] = Clip("hit", Hit(110f, 0.25f));
            sfx["crit"] = Clip("crit", Mix(Hit(80f, 0.35f), Sweep(0.25f, 900f, 1800f, 1, 0.25f, 8f)));
            sfx["block"] = Clip("block", Metal());
            sfx["cute"] = Clip("cute", Notes("E6:0.25 A6:0.25 C7:0.5", 420f, 2, 0.35f));
            sfx["windup"] = Clip("windup", Sweep(0.35f, 220f, 520f, 3, 0.25f, 2f));
            sfx["explode"] = Clip("explode", Noise(0.5f, 0.06f, 6f, 0.9f));
            sfx["cast"] = Clip("cast", Mix(Sweep(0.4f, 300f, 1200f, 3, 0.25f, 4f), Noise(0.4f, 0.3f, 6f, 0.25f)));
            sfx["fire"] = Clip("fire", Mix(Noise(0.45f, 0.12f, 5f, 0.7f), Sweep(0.45f, 180f, 90f, 1, 0.3f, 4f)));
            sfx["heal"] = Clip("heal", Notes("C6:0.25 E6:0.25 G6:0.25 C7:0.75", 360f, 0, 0.35f));
            sfx["potion"] = Clip("potion", Notes("G5:0.25 C6:0.25 E6:0.5", 300f, 2, 0.35f));
            sfx["hurt"] = Clip("hurt", Mix(Sweep(0.3f, 320f, 90f, 1, 0.35f, 6f), Noise(0.25f, 0.2f, 12f, 0.4f)));
            sfx["defeat"] = Clip("defeat", Sweep(0.45f, 700f, 120f, 3, 0.3f, 3f));
            sfx["roar"] = Clip("roar", Mix(Noise(1.4f, 0.04f, 1.5f, 0.9f), Sweep(1.4f, 140f, 60f, 1, 0.35f, 1.5f)));
            sfx["bite"] = Clip("bite", Mix(Hit(70f, 0.3f), Noise(0.15f, 0.5f, 20f, 0.4f)));
            sfx["blip"] = Clip("blip", Sweep(0.035f, 900f, 900f, 3, 0.15f, 30f));
            sfx["error"] = Clip("error", Notes("C4:0.5 C4:0.5", 400f, 1, 0.2f));
            sfx["laugh"] = Clip("laugh", Notes("E3:0.5 D3:0.5 E3:0.5 C3:0.5 D3:0.5 B2:1.5", 260f, 1, 0.32f));
            sfx["warp"] = Clip("warp", Mix(Sweep(0.6f, 1100f, 160f, 0, 0.3f, 3f), Noise(0.5f, 0.2f, 6f, 0.2f)));
            sfx["chirp"] = Clip("chirp", Notes("G6:0.2 C7:0.2 E7:0.4", 420f, 0, 0.3f));
            sfx["quest"] = Clip("quest", Notes("G5:0.5 D6:0.5 G6:1.5", 230f, 2, 0.3f));
            sfx["lute"] = Clip("lute", Notes("A4:0.5 E5:0.5 C5:0.5 A5:1 G5:0.5 E5:0.5 F5:0.5 D5:0.5 E5:1.5", 190f, 2, 0.32f));
            sfx["coin"] = Clip("coin", Notes("B5:0.25 E6:1", 400f, 3, 0.25f));
            sfx["page"] = Clip("page", Mix(Noise(0.3f, 0.45f, 9f, 0.16f), Notes("G5:0.3 D6:0.5", 420f, 0, 0.2f)));
            sfx["rumble"] = Clip("rumble", Mix(Noise(2.2f, 0.02f, 1.2f, 1f), Sweep(2.2f, 55f, 38f, 0, 0.4f, 1f)));

            // --- ジングル ---
            sfx["levelup"] = Clip("levelup", Notes("C5:0.5 E5:0.5 G5:0.5 C6:0.5 R:0.25 A5:0.5 B5:0.5 C6:1.5", 170f, 3, 0.25f));
            sfx["fanfare"] = Clip("fanfare", Notes("G4:0.5 C5:0.5 E5:0.5 G5:1 E5:0.5 G5:2 F5:0.5 A5:0.5 C6:2.5", 130f, 3, 0.25f));
            sfx["chapter"] = Clip("chapter", Notes("G4:1 D5:1 G5:1 A5:1 B5:1 D6:1 A5:1 G5:4", 150f, 0, 0.32f));
            sfx["clear"] = Clip("clear", Notes("C5:0.5 C5:0.25 C5:0.25 F5:1 A5:0.5 G5:0.5 F5:0.5 G5:0.5 A5:0.5 C6:0.5 A5:0.5 C6:3", 150f, 3, 0.25f));
            sfx["inn"] = Clip("inn", Notes("C5:1 E5:1 G5:1 E5:1 F5:1 D5:1 C5:2", 110f, 2, 0.35f));
            sfx["encounter"] = Clip("encounter", Notes("A4:0.25 C5:0.25 E5:0.25 A5:0.75", 260f, 1, 0.2f));
            sfx["chest"] = Clip("chest", Notes("E5:0.25 G5:0.25 C6:0.75", 280f, 3, 0.25f));
            sfx["save"] = Clip("save", Notes("C5:0.5 G5:0.5 C6:1", 200f, 2, 0.35f));
            sfx["death"] = Clip("death", Notes("E4:1 D#4:1 D4:1 C#4:2", 80f, 2, 0.4f));

            // --- BGM（オリジナル） ---
            music["field"] = Clip("bgm_field", Song(132f,
                "G4:1 C5:1 E5:1.5 D5:0.5 D5:1 B4:1 G4:2 A4:1 C5:1 E5:1 A5:1 G5:1.5 F5:0.5 E5:1 C5:1 " +
                "E5:1 G5:1 C6:1.5 B5:0.5 A5:1 G5:1 D5:2 F5:1 E5:1 D5:1 C5:1 B4:1 D5:1 G5:2",
                "C:4 G:4 Am:4 F:4 C:4 G:4 F:4 G:4", 3, 0.13f, false));
            music["village"] = Clip("bgm_village", Song(96f,
                "A4:2 C5:1 A4:1 G4:2 E4:2 F4:1 A4:1 D5:2 D5:1.5 C5:0.5 Bb4:1 A4:1 " +
                "A4:1 C5:1 F5:2 E5:1 D5:1 C5:2 D5:1 Bb4:1 G4:1 Bb4:1 C5:3 R:1",
                "F:4 C:4 Dm:4 Bb:4 F:4 C:4 Bb:4 C:4", 2, 0.22f, false));
            music["danger"] = Clip("bgm_danger", Song(84f,
                "E4:2 G4:1 F#4:1 E4:3 R:1 B4:2 A4:1 G4:1 F#4:3 R:1 " +
                "G4:2 B4:1 A4:1 C5:2 B4:2 A4:1 G4:1 F#4:1 D#4:1 E4:3 R:1",
                "Em:4 Em:4 G:4 Bm:4 Em:4 Am:4 B:4 Em:4", 2, 0.2f, false));
            music["night"] = Clip("bgm_night", Song(76f,
                "D5:2 A4:1 F4:1 G4:3 R:1 Bb4:2 A4:1 G4:1 A4:3 R:1 " +
                "D5:2 E5:1 F5:1 E5:2 C5:2 Bb4:1 A4:1 G4:1 E4:1 D4:3 R:1",
                "Dm:4 Gm:4 Bb:4 A:4 Dm:4 C:4 Gm:4 Dm:4", 2, 0.2f, false));
            music["story"] = Clip("bgm_story", Song(84f,
                "B4:1 D5:1 G5:1 F#5:1 E5:2 D5:2 C5:1 E5:1 A5:1 G5:1 F#5:2 D5:2 " +
                "B4:1 D5:1 G5:1 B5:1 A5:2 E5:2 C5:1 B4:1 A4:1 F#5:1 G5:3 R:1",
                "G:4 Em:4 Am:4 D:4 G:4 C:4 D:4 G:4", 0, 0.2f, false)); // 物語の本
            music["final"] = Clip("bgm_final", Song(172f,
                "E5:1 B4:0.5 E5:0.5 G5:1 F#5:0.5 E5:0.5 D5:1 E5:0.5 D5:0.5 C5:1 B4:1 " +
                "A4:0.5 B4:0.5 C5:1 E5:1 A5:1 G5:1 F#5:1 D#5:1 F#5:1 " +
                "G5:1 G5:0.5 A5:0.5 B5:1 G5:1 F#5:1 F#5:0.5 G5:0.5 A5:1 F#5:1 " +
                "E5:0.5 G5:0.5 C6:1 B5:1 A5:1 B5:2 F#5:1 D#5:1",
                "Em:4 C:4 Am:4 B:4 G:4 D:4 C:4 B:4", 1, 0.11f, true));
            music["boss"] = Clip("bgm_boss", Song(160f,
                "D5:0.5 D5:0.5 F5:0.5 D5:0.5 A5:1 G5:1 F5:0.5 E5:0.5 D5:1 C5:1 D5:1 " +
                "Bb4:0.5 D5:0.5 F5:1 Bb5:1 A5:1 G5:0.5 F5:0.5 E5:1 C5:1 E5:1 " +
                "D5:0.5 D5:0.5 F5:0.5 D5:0.5 A5:1 C6:1 Bb5:0.5 A5:0.5 G5:1 F5:1 E5:1 " +
                "D5:1 F5:1 Bb5:1 D6:1 C#6:2 A5:1 E5:1",
                "Dm:4 Dm:4 Bb:4 C:4 Dm:4 Dm:4 Bb:4 A:4", 1, 0.1f, true));
        }

        public void Play(string name, Vector3? pos = null, float volume = 1f)
        {
            if (!sfx.TryGetValue(name, out var clip)) return;
            if (pos.HasValue) AudioSource.PlayClipAtPoint(clip, pos.Value, volume);
            else ui.PlayOneShot(clip, volume);
        }

        /// <summary>BGM を切り替える（null で止める）。</summary>
        public void PlayMusic(string track)
        {
            string key = track ?? "";
            if (key == currentTrack) return;
            currentTrack = key;
            AudioClip clip = null;
            if (track != null) music.TryGetValue(track, out clip);
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);
            fadeRoutine = StartCoroutine(Crossfade(clip));
        }

        IEnumerator Crossfade(AudioClip clip)
        {
            var from = aIsActive ? musicA : musicB;
            var to = aIsActive ? musicB : musicA;
            aIsActive = !aIsActive;
            if (clip != null)
            {
                to.clip = clip;
                to.volume = 0f;
                to.Play();
            }
            float t = 0f;
            float fromVol = from.volume;
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                float k = t / 1.2f;
                from.volume = Mathf.Lerp(fromVol, 0f, k);
                if (clip != null) to.volume = Mathf.Lerp(0f, 0.5f, k);
                yield return null;
            }
            from.Stop();
        }

        // =====================================================================
        // 合成
        // =====================================================================

        static AudioClip Clip(string name, float[] data)
        {
            var c = AudioClip.Create(name, data.Length, 1, SR, false);
            c.SetData(data, 0);
            return c;
        }

        static float[] Buf(float dur) => new float[Mathf.Max(1, Mathf.CeilToInt(dur * SR))];
        static float Rand() => (float)(rng.NextDouble() * 2.0 - 1.0);

        /// <summary>0:サイン 1:矩形 2:三角 3:パルス(25%)</summary>
        static float Osc(int wave, float ph)
        {
            switch (wave)
            {
                case 1: return ph < 0.5f ? 0.5f : -0.5f;
                case 2: return 4f * Mathf.Abs(ph - 0.5f) - 1f;
                case 3: return ph < 0.25f ? 0.5f : -0.5f;
                default: return Mathf.Sin(ph * Mathf.PI * 2f);
            }
        }

        static float[] Mix(float[] a, float[] b)
        {
            var d = new float[Mathf.Max(a.Length, b.Length)];
            for (int i = 0; i < d.Length; i++)
                d[i] = (i < a.Length ? a[i] : 0f) + (i < b.Length ? b[i] : 0f);
            return d;
        }

        static float[] Swing()
        {
            const float dur = 0.28f;
            var d = Buf(dur);
            float lp = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)SR;
                float env = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / dur));
                lp += (Rand() - lp) * (0.04f + 0.3f * env);
                d[i] = lp * env * 1.2f;
            }
            return d;
        }

        static float[] Hit(float freq, float dur)
        {
            var d = Buf(dur);
            float lp = 0f, ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)SR;
                lp += (Rand() - lp) * 0.35f;
                float f = freq * (1f - t * 1.5f);
                ph += Mathf.Max(20f, f) / SR;
                d[i] = lp * Mathf.Exp(-t * 30f) * 0.8f + Mathf.Sin(ph * Mathf.PI * 2f) * Mathf.Exp(-t * 12f) * 0.7f;
            }
            return d;
        }

        static float[] Metal()
        {
            var d = Buf(0.35f);
            float[] fr = { 1200f, 1730f, 2550f, 3300f };
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)SR;
                float s = 0f;
                foreach (var f in fr) s += Mathf.Sin(2f * Mathf.PI * f * t);
                d[i] = s * 0.12f * Mathf.Exp(-t * 14f) + Rand() * 0.3f * Mathf.Exp(-t * 60f);
            }
            return d;
        }

        static float[] Noise(float dur, float cutoff, float decay, float vol)
        {
            var d = Buf(dur);
            float lp = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)SR;
                lp += (Rand() - lp) * cutoff;
                d[i] = lp * Mathf.Exp(-t * decay) * vol * Mathf.Min(1f, t / 0.005f) * 3f;
            }
            return d;
        }

        static float[] Sweep(float dur, float f0, float f1, int wave, float vol, float decay)
        {
            var d = Buf(dur);
            float ph = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)SR;
                float f = Mathf.Lerp(f0, f1, t / dur);
                ph += f / SR;
                ph -= Mathf.Floor(ph);
                d[i] = Osc(wave, ph) * vol * Mathf.Exp(-t * decay) * Mathf.Min(1f, t / 0.004f);
            }
            return d;
        }

        // --- 音符 ---

        static readonly int[] NoteSemis = { 9, 11, 0, 2, 4, 5, 7 }; // A B C D E F G

        static int ParseNote(string s)
        {
            if (s == "R") return -1;
            int semi = NoteSemis[s[0] - 'A'];
            int i = 1;
            if (i < s.Length && s[i] == '#') { semi++; i++; }
            else if (i < s.Length && s[i] == 'b') { semi--; i++; }
            int oct = int.Parse(s.Substring(i));
            return (oct + 1) * 12 + semi;
        }

        static float Hz(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        static List<(int note, float beats)> ParseSeq(string seq)
        {
            var list = new List<(int, float)>();
            foreach (var tok in seq.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                if (tok == "|") continue;
                var parts = tok.Split(':');
                list.Add((ParseNote(parts[0]), float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture)));
            }
            return list;
        }

        static void RenderNote(float[] d, float start, float dur, float hz, int wave, float vol)
        {
            int s0 = (int)(start * SR);
            int len = (int)((dur + 0.05f) * SR);
            float ph = 0f, inc = hz / SR;
            for (int i = 0; i < len && s0 + i < d.Length; i++)
            {
                if (s0 + i < 0) continue;
                float t = i / (float)SR;
                float env = Mathf.Min(1f, t / 0.008f) * (t < dur ? Mathf.Lerp(1f, 0.7f, t / dur) : Mathf.Max(0f, 1f - (t - dur) / 0.05f));
                d[s0 + i] += Osc(wave, ph) * env * vol;
                ph += inc;
                if (ph >= 1f) ph -= 1f;
            }
        }

        static float[] Notes(string seq, float bpm, int wave, float vol)
        {
            float beat = 60f / bpm;
            var notes = ParseSeq(seq);
            float total = 0f;
            foreach (var n in notes) total += n.beats;
            var d = Buf(total * beat + 0.15f);
            float pos = 0f;
            foreach (var n in notes)
            {
                if (n.note >= 0) RenderNote(d, pos * beat, n.beats * beat * 0.9f, Hz(n.note), wave, vol);
                pos += n.beats;
            }
            return d;
        }

        static float[] Song(float bpm, string melody, string chords, int melWave, float melVol, bool driving)
        {
            float beat = 60f / bpm;
            var mel = ParseSeq(melody);
            float total = 0f;
            foreach (var n in mel) total += n.beats;
            var d = new float[(int)(total * beat * SR)];

            // メロディ
            float pos = 0f;
            foreach (var n in mel)
            {
                if (n.note >= 0) RenderNote(d, pos * beat, n.beats * beat * 0.92f, Hz(n.note), melWave, melVol);
                pos += n.beats;
            }

            // コード：ベースとアルペジオ
            pos = 0f;
            foreach (var tok in chords.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = tok.Split(':');
                string name = parts[0];
                float beats = float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                int root = NoteSemis[name[0] - 'A'];
                int idx = 1;
                if (idx < name.Length && name[idx] == '#') { root++; idx++; }
                else if (idx < name.Length && name[idx] == 'b') { root--; idx++; }
                bool minor = idx < name.Length && name[idx] == 'm';
                int[] tones = minor ? new[] { 0, 3, 7, 12 } : new[] { 0, 4, 7, 12 };

                float step = driving ? 0.5f : 1f;
                int k = 0;
                for (float b = 0f; b < beats - 0.001f; b += step, k++)
                {
                    int bassNote = 36 + root + (!driving && k % 2 == 1 ? 7 : 0);
                    RenderNote(d, (pos + b) * beat, beat * step * 0.85f, Hz(bassNote), 2, 0.22f);
                }
                for (int a = 0; a < beats * 2; a++)
                    RenderNote(d, (pos + a * 0.5f) * beat, beat * 0.45f, Hz(60 + root + tones[a % 4]), 0, 0.06f);
                pos += beats;
            }

            for (int i = 0; i < d.Length; i++) d[i] = (float)System.Math.Tanh(d[i] * 1.2f) * 0.8f;
            return d;
        }
    }
}
