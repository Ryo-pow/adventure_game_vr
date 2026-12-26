using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 「物語の本」の 章ごとの さし絵（丸い紋章）。画像ファイルを使わず、多角形を重ねて描く。
    /// 座標は 絵の中心が (0, 0)、ふちが半径 1。丸からはみ出した部分は 自動で切りとる。
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class Emblem : MaskableGraphic
    {
        public struct Shape
        {
            public Vector2[] pts; // 出っぱった多角形（扇形に分けて ぬる）
            public Color color;
        }

        static readonly Dictionary<int, List<Shape>> cache = new Dictionary<int, List<Shape>>();
        int chapter = 1;

        /// <summary>描いている図形（章の番号ごとに 1 度だけ組み立てる）</summary>
        public List<Shape> Shapes => Art(chapter);

        public static Emblem Create(Transform parent, int chapter, Vector2 center, float size)
        {
            var rt = UIFactory.Rect("Emblem", parent, center, center, -Vector2.one * size * 0.5f, Vector2.one * size * 0.5f);
            var e = rt.gameObject.AddComponent<Emblem>();
            e.raycastTarget = false;
            e.Show(chapter);
            return e;
        }

        public void Show(int number)
        {
            chapter = number;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var r = GetPixelAdjustedRect();
            foreach (var s in Shapes)
            {
                int first = vh.currentVertCount;
                Color32 c = s.color * color;
                foreach (var p in s.pts) vh.AddVert(new Vector3(r.center.x + p.x * r.width * 0.5f, r.center.y + p.y * r.height * 0.5f), c, Vector2.zero);
                for (int i = 2; i < s.pts.Length; i++) vh.AddTriangle(first, first + i - 1, first + i);
            }
        }

        // =====================================================================
        // 図形の部品
        // =====================================================================

        static List<Shape> art; // いま組み立てている絵
        static Vector2[] disk;

        static Color C(string hex, float a = 1f)
        {
            var c = ModelFactory.H(hex);
            c.a = a;
            return c;
        }

        static Vector2 Dir(float deg) => new Vector2(Mathf.Sin(deg * Mathf.Deg2Rad), Mathf.Cos(deg * Mathf.Deg2Rad)); // 0 度が上、時計まわり

        /// <summary>多角形を 丸の中だけ残して加える。</summary>
        static void Put(Color c, List<Vector2> pts)
        {
            float area = 0f;
            for (int i = 0; i < pts.Count; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % pts.Count];
                area += a.x * b.y - b.x * a.y;
            }
            if (area < 0f) pts.Reverse();
            for (int e = 0; e < disk.Length && pts.Count > 0; e++) // 丸のふち 1 辺ずつで 切りとる
            {
                Vector2 a = disk[e], b = disk[(e + 1) % disk.Length];
                float Side(Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
                var next = new List<Vector2>();
                for (int i = 0; i < pts.Count; i++)
                {
                    Vector2 p = pts[i], q = pts[(i + 1) % pts.Count];
                    float sp = Side(p), sq = Side(q);
                    if (sp >= 0f) next.Add(p);
                    if (sp > 0f && sq < 0f || sp < 0f && sq > 0f) next.Add(Vector2.Lerp(p, q, sp / (sp - sq)));
                }
                pts = next;
            }
            if (pts.Count >= 3) art.Add(new Shape { pts = pts.ToArray(), color = c });
        }

        static void Poly(Color c, params float[] xy)
        {
            var l = new List<Vector2>();
            for (int i = 0; i < xy.Length; i += 2) l.Add(new Vector2(xy[i], xy[i + 1]));
            Put(c, l);
        }

        /// <summary>左右対称に 2 つ</summary>
        static void Pair(Color c, params float[] xy)
        {
            Poly(c, xy);
            var m = (float[])xy.Clone();
            for (int i = 0; i < m.Length; i += 2) m[i] = -m[i];
            Poly(c, m);
        }

        static void Oval(Color c, float x, float y, float rx, float ry, float rot = 0f, int seg = 26)
        {
            var l = new List<Vector2>();
            float cos = Mathf.Cos(rot * Mathf.Deg2Rad), sin = Mathf.Sin(rot * Mathf.Deg2Rad);
            for (int i = 0; i < seg; i++)
            {
                Vector2 d = Dir(i * 360f / seg);
                float px = d.x * rx, py = d.y * ry;
                l.Add(new Vector2(x + px * cos - py * sin, y + px * sin + py * cos));
            }
            Put(c, l);
        }

        static void Ovals(Color c, float x, float y, float rx, float ry, float rot = 0f, int seg = 22)
        {
            Oval(c, x, y, rx, ry, rot, seg);
            Oval(c, -x, y, rx, ry, -rot, seg);
        }

        /// <summary>先の細くなる棒</summary>
        static void Bar(Color c, float x0, float y0, float x1, float y1, float w0, float w1)
        {
            var d = new Vector2(x1 - x0, y1 - y0).normalized;
            float nx = -d.y * 0.5f, ny = d.x * 0.5f;
            Poly(c, x0 + nx * w0, y0 + ny * w0, x1 + nx * w1, y1 + ny * w1, x1 - nx * w1, y1 - ny * w1, x0 - nx * w0, y0 - ny * w0);
        }

        static void Bars(Color c, float x0, float y0, float x1, float y1, float w0, float w1)
        {
            Bar(c, x0, y0, x1, y1, w0, w1);
            Bar(c, -x0, y0, -x1, y1, w0, w1);
        }

        static void Rays(Color c, float x, float y, float r0, float r1, float w, int n, float turn = 0f)
        {
            for (int i = 0; i < n; i++)
            {
                Vector2 d = Dir(i * 360f / n + turn);
                float r = i % 2 == 0 ? r1 : Mathf.Lerp(r0, r1, 0.7f);
                Bar(c, x + d.x * r0, y + d.y * r0, x + d.x * r, y + d.y * r, w, 0.004f);
            }
        }

        /// <summary>左右の高さが y0・y1 の線より 下を ぬる（地面や丘）。</summary>
        static void Below(Color c, float y0, float y1) => Poly(c, -1.1f, y0, 1.1f, y1, 1.1f, -1.1f, -1.1f, -1.1f);

        /// <summary>三日月。rot は ふくらんでいる向き</summary>
        static void Moon(Color c, float x, float y, float r, float bite, float rot)
        {
            const int n = 16;
            Vector2 At(float a, float squash)
            {
                Vector2 d = Dir(a);
                float px = d.x * squash, py = d.y;
                float cos = Mathf.Cos(rot * Mathf.Deg2Rad), sin = Mathf.Sin(rot * Mathf.Deg2Rad);
                return new Vector2(x + r * (px * cos - py * sin), y + r * (px * sin + py * cos));
            }
            for (int i = 0; i < n; i++)
            {
                float a = i * 180f / n, b = (i + 1) * 180f / n;
                Vector2 p = At(a, 1f), q = At(b, 1f), s = At(b, bite), t = At(a, bite);
                Put(c, new List<Vector2> { p, q, s, t });
            }
        }

        static void Star(Color c, float x, float y, float r, float thin = 0.22f)
        {
            Poly(c, x, y + r, x + r * thin, y, x, y - r, x - r * thin, y);
            Poly(c, x + r, y, x, y + r * thin, x - r, y, x, y - r * thin);
        }

        // =====================================================================
        // 章ごとの絵
        // =====================================================================

        static List<Shape> Art(int chapter)
        {
            if (cache.TryGetValue(chapter, out var done)) return done;
            if (disk == null)
            {
                disk = new Vector2[48];
                for (int i = 0; i < disk.Length; i++) disk[i] = Dir(-i * 360f / disk.Length) * 0.95f;
            }
            art = new List<Shape>();
            switch (chapter)
            {
                case 1: SwordInStone(); break;
                case 2: Rabbit(); break;
                case 3: Ogre(); break;
                case 4: Golem(); break;
                case 5: Dragon(); break;
                case 6: MoonSpider(); break;
                case 7: SunSorcerer(); break;
                case 8: NightKing(); break;
                default: Dawn(); break;
            }
            Ring();
            cache[chapter] = art;
            return art;
        }

        /// <summary>金のふち</summary>
        static void Ring()
        {
            const int n = 48;
            void Band(Color c, float r0, float r1)
            {
                for (int i = 0; i < n; i++)
                {
                    Vector2 a = Dir(i * 360f / n), b = Dir((i + 1) * 360f / n);
                    art.Add(new Shape { pts = new[] { a * r0, a * r1, b * r1, b * r0 }, color = c });
                }
            }
            Band(C("7A4E22"), 0.9f, 1f);
            Band(C("D9A441"), 0.915f, 0.98f);
            for (int i = 0; i < 8; i++)
            {
                Vector2 p = Dir(i * 45f) * 0.948f;
                art.Add(new Shape { pts = new[] { p + Vector2.up * 0.045f, p + Vector2.right * 0.045f, p + Vector2.down * 0.045f, p + Vector2.left * 0.045f }, color = C("FFF1C2") });
            }
        }

        static void SwordInStone()
        {
            Below(C("7FBCE6"), 1f, 1f);
            Below(C("B9DDF0"), 0.12f, 0.12f);
            Below(C("8FBF62"), -0.4f, -0.34f);
            Below(C("78AC4F"), -0.56f, -0.62f);
            Oval(C("FFF3C4", 0.75f), 0f, 0.22f, 0.4f, 0.4f);
            Rays(C("FFD25A"), 0f, 0.22f, 0.36f, 0.72f, 0.06f, 16);
            Poly(C("6F6F68"), -0.56f, -0.7f, 0.56f, -0.7f, 0.42f, -0.42f, -0.42f, -0.42f);
            Poly(C("9A9A92"), -0.42f, -0.42f, 0.42f, -0.42f, 0.3f, -0.18f, -0.26f, -0.16f);
            Poly(C("B4B4AB"), -0.26f, -0.16f, 0.02f, -0.17f, -0.1f, -0.42f, -0.42f, -0.42f);
            Poly(C("F4F8FF"), -0.065f, -0.17f, 0f, -0.2f, 0f, 0.4f, -0.065f, 0.4f);
            Poly(C("BFCBE0"), 0f, -0.2f, 0.065f, -0.17f, 0.065f, 0.4f, 0f, 0.4f);
            Poly(C("E0A93A"), -0.27f, 0.4f, 0.27f, 0.4f, 0.21f, 0.49f, -0.21f, 0.49f);
            Poly(C("6B4226"), -0.045f, 0.49f, 0.045f, 0.49f, 0.045f, 0.68f, -0.045f, 0.68f);
            Oval(C("E0A93A"), 0f, 0.73f, 0.075f, 0.075f);
            Star(C("7FD8FF"), 0f, 0.445f, 0.05f, 0.6f);
        }

        static void Rabbit()
        {
            Below(C("BFE6F5"), 1f, 1f);
            Oval(C("FFFFFF", 0.85f), -0.5f, 0.6f, 0.2f, 0.08f);
            Oval(C("FFFFFF", 0.85f), 0.52f, 0.5f, 0.17f, 0.07f);
            Below(C("A6D274"), 0.02f, 0.16f);
            Below(C("83BC52"), -0.3f, -0.42f);
            // にんじん畑
            for (int i = 0; i < 4; i++)
            {
                float x = -0.72f + i * 0.48f, y = -0.72f - Mathf.Abs(x) * 0.02f;
                Poly(C("F08A2C"), x - 0.075f, y + 0.1f, x + 0.075f, y + 0.1f, x + 0.01f, y - 0.14f);
                foreach (float a in new[] { -26f, 0f, 26f })
                {
                    Vector2 d = Dir(a);
                    Bar(C("4E9A3A"), x, y + 0.08f, x + d.x * 0.15f, y + 0.08f + d.y * 0.15f, 0.045f, 0.02f);
                }
            }
            Oval(C("6E9E45", 0.6f), 0f, -0.46f, 0.5f, 0.09f);
            Ovals(C("FBFBFB"), 0.17f, 0.52f, 0.1f, 0.3f, 9f);
            Ovals(C("F7B7C6"), 0.175f, 0.52f, 0.05f, 0.21f, 9f);
            Oval(C("FBFBFB"), 0f, -0.05f, 0.5f, 0.43f);
            Oval(C("E9EEF2"), 0f, -0.3f, 0.36f, 0.16f);
            Ovals(C("FBFBFB"), 0.2f, -0.44f, 0.15f, 0.075f);
            Ovals(C("F9A8BC"), 0.29f, -0.06f, 0.085f, 0.055f);
            Ovals(C("33231C"), 0.165f, 0.06f, 0.055f, 0.085f);
            Oval(C("FFFFFF"), 0.18f, 0.095f, 0.02f, 0.028f);
            Oval(C("FFFFFF"), -0.15f, 0.095f, 0.02f, 0.028f);
            Poly(C("F28CA5"), -0.04f, -0.015f, 0.04f, -0.015f, 0f, -0.06f);
            Bars(C("33231C"), 0f, -0.07f, 0.06f, -0.115f, 0.018f, 0.018f);
        }

        static void Ogre()
        {
            Below(C("5E8F7A"), 1f, 1f);
            Oval(C("CFE3C9", 0.35f), 0f, 0.25f, 0.75f, 0.6f);
            foreach (var t in new[] { new Vector3(-0.78f, 0.55f, 0.36f), new Vector3(0.8f, 0.62f, 0.38f), new Vector3(-0.5f, 0.72f, 0.3f), new Vector3(0.52f, 0.78f, 0.3f) })
                for (int k = 0; k < 3; k++) Poly(C(k % 2 == 0 ? "24503F" : "2C5E49"), t.x - t.z * (1f + k * 0.25f), t.y - 0.34f - k * 0.34f, t.x + t.z * (1f + k * 0.25f), t.y - 0.34f - k * 0.34f, t.x, t.y - k * 0.26f);
            Below(C("4B3A28"), -0.62f, -0.6f);
            // こんぼう
            Bar(C("6E4A2A"), 0.5f, -0.75f, 0.76f, 0.3f, 0.12f, 0.3f);
            Oval(C("7D5630"), 0.77f, 0.33f, 0.16f, 0.14f);
            foreach (var p in new[] { new Vector2(0.66f, 0.1f), new Vector2(0.8f, 0.2f), new Vector2(0.72f, 0.36f) }) Poly(C("D9D2BC"), p.x - 0.03f, p.y - 0.03f, p.x + 0.03f, p.y - 0.03f, p.x, p.y + 0.06f);
            // からだ
            Oval(C("4E3560"), 0f, -0.72f, 0.66f, 0.5f);
            Oval(C("6B4A82"), 0f, -0.7f, 0.42f, 0.42f);
            Ovals(C("4E3560"), 0.52f, -0.46f, 0.2f, 0.26f, -20f);
            Pair(C("5C3F70"), 0.36f, 0.16f, 0.66f, 0.3f, 0.4f, -0.02f);
            Oval(C("5C3F70"), 0f, 0.06f, 0.46f, 0.42f);
            Oval(C("6F4E86"), 0f, -0.1f, 0.38f, 0.25f);
            Bars(C("EADFC2"), 0.2f, 0.36f, 0.4f, 0.56f, 0.15f, 0.1f);
            Bars(C("EADFC2"), 0.4f, 0.56f, 0.37f, 0.8f, 0.1f, 0.01f);
            // 目
            Oval(C("FFF7DE"), 0f, 0.15f, 0.22f, 0.19f);
            Oval(C("F2B632"), 0f, 0.13f, 0.12f, 0.13f);
            Oval(C("241628"), 0f, 0.13f, 0.055f, 0.085f);
            Oval(C("FFFFFF"), 0.035f, 0.185f, 0.025f, 0.03f);
            Bars(C("3A2548"), 0f, 0.29f, 0.27f, 0.38f, 0.085f, 0.05f);
            // 口と きば
            Oval(C("2A1530"), 0f, -0.18f, 0.24f, 0.085f);
            Pair(C("FFF7DE"), 0.1f, -0.22f, 0.2f, -0.21f, 0.17f, -0.03f);
        }

        static void Golem()
        {
            Below(C("E9D9A2"), 1f, 1f);
            Oval(C("FFF3C9"), 0.34f, 0.5f, 0.2f, 0.2f);
            // 遺跡の柱と アーチ
            foreach (float s in new[] { -1f, 1f })
            {
                Poly(C("C9B983"), 0.62f * s, -0.7f, 0.84f * s, -0.7f, 0.82f * s, 0.5f, 0.64f * s, 0.5f);
                Poly(C("B9A874"), 0.58f * s, 0.46f, 0.88f * s, 0.46f, 0.88f * s, 0.56f, 0.58f * s, 0.56f);
            }
            Poly(C("C9B983"), -0.9f, 0.56f, 0.2f, 0.62f, 0.2f, 0.72f, -0.9f, 0.7f);
            Below(C("AFA068"), -0.62f, -0.56f);
            Below(C("8FA05A"), -0.76f, -0.78f);
            Color stone = C("8E8E86"), light = C("A9A99F"), dark = C("66665F"), moss = C("6E9A48");
            Pair(dark, 0.12f, -0.8f, 0.42f, -0.8f, 0.38f, -0.46f, 0.14f, -0.46f);
            Pair(dark, 0.4f, -0.02f, 0.64f, 0.02f, 0.7f, -0.56f, 0.44f, -0.58f);
            Pair(stone, 0.42f, -0.52f, 0.76f, -0.5f, 0.74f, -0.26f, 0.44f, -0.28f);
            Poly(stone, -0.46f, -0.5f, 0.46f, -0.5f, 0.54f, 0.14f, -0.54f, 0.14f);
            Poly(light, -0.54f, 0.14f, 0.1f, 0.14f, -0.06f, -0.5f, -0.46f, -0.5f);
            Pair(light, 0.34f, 0.24f, 0.68f, 0.18f, 0.66f, -0.08f, 0.36f, -0.06f);
            Poly(stone, -0.27f, 0.12f, 0.27f, 0.12f, 0.24f, 0.56f, -0.22f, 0.58f);
            Poly(light, -0.27f, 0.12f, 0.02f, 0.12f, 0.03f, 0.57f, -0.22f, 0.58f);
            Poly(dark, -0.29f, 0.36f, 0.29f, 0.36f, 0.27f, 0.46f, -0.27f, 0.47f);
            Pair(C("FFD24A"), 0.06f, 0.37f, 0.19f, 0.37f, 0.17f, 0.45f, 0.08f, 0.44f);
            Poly(moss, -0.68f, 0.18f, -0.36f, 0.25f, -0.4f, 0.13f, -0.62f, 0.08f);
            Poly(moss, 0.05f, 0.57f, 0.24f, 0.56f, 0.25f, 0.47f, 0.16f, 0.51f);
            // むねの 岩のオーブ
            Oval(C("FFE2A6", 0.6f), 0f, -0.18f, 0.24f, 0.24f);
            Oval(C("FF9A35"), 0f, -0.18f, 0.15f, 0.15f);
            Star(C("FFE98A"), 0f, -0.18f, 0.19f, 0.32f);
        }

        static void Dragon()
        {
            Below(C("6E1F22"), 1f, 1f);
            Oval(C("B8432B", 0.7f), 0f, -0.55f, 0.95f, 0.7f);
            // つばさ
            Pair(C("4A1418"), 0.2f, 0.02f, 0.92f, 0.62f, 0.9f, -0.06f);
            Pair(C("4A1418"), 0.2f, 0.02f, 0.9f, -0.06f, 0.6f, -0.42f);
            Bars(C("8E2B26"), 0.2f, 0.02f, 0.93f, 0.64f, 0.08f, 0.03f);
            Bars(C("8E2B26"), 0.24f, 0f, 0.92f, -0.06f, 0.05f, 0.02f);
            // 首と あたま
            Poly(C("A5302A"), -0.3f, -0.95f, 0.3f, -0.95f, 0.24f, 0.05f, -0.24f, 0.05f);
            Poly(C("EFC98A"), -0.15f, -0.95f, 0.15f, -0.95f, 0.11f, -0.1f, -0.11f, -0.1f);
            for (int i = 0; i < 4; i++) Bar(C("C99B5C"), -0.13f, -0.78f + i * 0.17f, 0.13f, -0.78f + i * 0.17f, 0.018f, 0.018f);
            Bars(C("F0E2C0"), 0.2f, 0.42f, 0.42f, 0.84f, 0.13f, 0.02f);
            Pair(C("8E2620"), 0.26f, 0.28f, 0.56f, 0.4f, 0.3f, 0.12f);
            Poly(C("C23A30"), -0.33f, 0.42f, 0.33f, 0.42f, 0.36f, 0.14f, 0.2f, -0.28f, -0.2f, -0.28f, -0.36f, 0.14f);
            Poly(C("D9503F"), -0.14f, 0.5f, 0.14f, 0.5f, 0.12f, -0.1f, -0.12f, -0.1f);
            Pair(C("FFD94A"), 0.1f, 0.13f, 0.29f, 0.24f, 0.27f, 0.1f, 0.17f, 0.06f);
            Pair(C("2A0E0E"), 0.18f, 0.09f, 0.21f, 0.18f, 0.23f, 0.09f);
            Bars(C("7A1D1A"), 0.06f, 0.18f, 0.33f, 0.32f, 0.07f, 0.03f);
            Ovals(C("5A1414"), 0.08f, -0.15f, 0.03f, 0.022f);
            Poly(C("3A0E10"), -0.19f, -0.24f, 0.19f, -0.24f, 0.13f, -0.38f, -0.13f, -0.38f);
            Pair(C("FFF7E0"), 0.11f, -0.23f, 0.18f, -0.23f, 0.145f, -0.34f);
            Pair(C("FFF7E0"), 0.02f, -0.23f, 0.08f, -0.23f, 0.05f, -0.31f);
            // ほのお
            for (int i = 0; i < 9; i++)
            {
                float x = -0.86f + i * 0.215f, h = 0.34f + 0.16f * (i * 7 % 3), b = -0.98f;
                if (Mathf.Abs(x) < 0.12f) continue;
                Poly(C("F2792B"), x - 0.15f, b, x + 0.15f, b, x + 0.03f, b + h);
                Poly(C("FFC94A"), x - 0.08f, b, x + 0.08f, b, x + 0.01f, b + h * 0.6f);
            }
        }

        static void MoonSpider()
        {
            Below(C("1C2150"), 1f, 1f);
            Below(C("2A2F6B"), 0.1f, 0.1f);
            Oval(C("9FA9F0", 0.22f), 0.02f, 0.2f, 0.72f, 0.72f);
            Oval(C("9FA9F0", 0.2f), 0.02f, 0.2f, 0.6f, 0.6f);
            Moon(C("F4F1D8"), 0f, 0.2f, 0.56f, 0.45f, 160f);
            foreach (var p in new[] { new Vector3(-0.7f, 0.42f, 0.05f), new Vector3(0.72f, 0.36f, 0.06f), new Vector3(0.44f, 0.76f, 0.045f), new Vector3(-0.42f, 0.8f, 0.04f), new Vector3(0.26f, 0.36f, 0.035f), new Vector3(-0.82f, 0.08f, 0.035f) })
                Star(C("FFFFFF"), p.x, p.y, p.z, 0.3f);
            Below(C("151738"), -0.66f, -0.58f);
            // 枯れ木と くもの糸
            foreach (float s in new[] { -1f, 1f })
            {
                Bar(C("0E0F26"), 0.86f * s, -0.9f, 0.7f * s, 0.12f, 0.2f, 0.07f);
                Bar(C("0E0F26"), 0.72f * s, 0.02f, 0.4f * s, 0.32f, 0.07f, 0.015f);
                Bar(C("0E0F26"), 0.76f * s, -0.2f, 0.95f * s, 0.2f, 0.06f, 0.015f);
            }
            var web = C("DDE2F2", 0.85f);
            Bar(web, 0f, 1f, 0f, -0.1f, 0.014f, 0.014f);
            for (int k = 1; k <= 3; k++)
            {
                float r = 0.26f * k;
                Bars(web, 0f, 1f - r * 1.05f, r * 0.72f, 1f - r * 0.55f, 0.01f, 0.01f);
            }
            Bars(web, 0f, 0.98f, 0.62f, 0.52f, 0.012f, 0.01f);
            Bars(web, 0f, 0.98f, 0.3f, 0.2f, 0.012f, 0.01f);
            // くもの女王
            Color body = C("2A1436"), leg = C("3B1D4C"), pink = C("FF5C93");
            for (int i = 0; i < 4; i++)
            {
                float a = 0.1f - i * 0.14f, knee = 0.24f - i * 0.17f;
                Bars(leg, 0.1f, -0.3f - i * 0.03f, 0.4f + (i % 2) * 0.05f, -0.3f + knee, 0.06f, 0.05f);
                Bars(leg, 0.4f + (i % 2) * 0.05f, -0.3f + knee, 0.56f + (i == 0 ? 0.04f : -0.03f * i), -0.52f + a, 0.05f, 0.008f);
            }
            Oval(body, 0f, -0.52f, 0.27f, 0.25f);
            Poly(pink, 0f, -0.42f, 0.07f, -0.52f, 0f, -0.62f, -0.07f, -0.52f);
            Oval(leg, 0f, -0.24f, 0.17f, 0.15f);
            Ovals(pink, 0.065f, -0.25f, 0.035f, 0.04f);
            Ovals(pink, 0.125f, -0.2f, 0.02f, 0.024f);
            Poly(C("F0C24A"), -0.12f, -0.13f, 0.12f, -0.13f, 0.14f, 0.02f, 0.06f, -0.06f, -0.06f, -0.06f, -0.14f, 0.02f);
            Poly(C("F0C24A"), -0.05f, -0.1f, 0.05f, -0.1f, 0f, 0.06f);
        }

        static void SunSorcerer()
        {
            Below(C("5A2E17"), 1f, 1f);
            Below(C("7A4420"), 0f, 0f);
            Rays(C("F2A63A"), 0f, 0.2f, 0.5f, 0.98f, 0.17f, 16);
            Oval(C("FFC84A"), 0f, 0.2f, 0.54f, 0.54f, 0f, 36);
            Oval(C("FFE08A"), 0f, 0.2f, 0.42f, 0.42f, 0f, 32);
            // オベリスク
            foreach (float s in new[] { -1f, 1f })
            {
                Poly(C("3A2112"), 0.66f * s, -0.9f, 0.86f * s, -0.9f, 0.81f * s, 0.12f, 0.71f * s, 0.12f);
                Poly(C("E8B23C"), 0.7f * s, 0.12f, 0.82f * s, 0.12f, 0.76f * s, 0.24f);
            }
            Below(C("2E1A10"), -0.78f, -0.78f);
            // フードをかぶった まどうし
            Color robe = C("17464C"), robe2 = C("20606A"), gold = C("D9A23A");
            Bars(gold, 0.24f, 0.24f, 0.5f, 0.36f, 0.1f, 0.07f);
            Bars(gold, 0.5f, 0.36f, 0.56f, 0.66f, 0.07f, 0.01f);
            Poly(robe, -0.56f, -0.95f, 0.56f, -0.95f, 0.38f, -0.2f, -0.38f, -0.2f);
            Pair(robe2, 0.2f, -0.12f, 0.46f, -0.3f, 0.66f, -0.66f, 0.42f, -0.6f);
            Poly(robe2, -0.4f, -0.16f, 0.4f, -0.16f, 0.27f, 0.3f, -0.27f, 0.3f);
            Poly(robe2, -0.27f, 0.3f, 0.27f, 0.3f, 0f, 0.66f);
            Oval(C("0B2528"), 0f, 0.14f, 0.2f, 0.25f);
            Oval(C("EFE3C8"), 0f, 0.12f, 0.145f, 0.2f);
            Pair(C("0B2528"), 0.03f, 0.13f, 0.11f, 0.19f, 0.1f, 0.12f);
            Bar(C("A8472F"), 0f, 0.3f, 0f, 0.2f, 0.03f, 0.015f);
            Bar(C("8E7A58"), -0.05f, 0f, 0.05f, 0f, 0.018f, 0.018f);
            Poly(gold, -0.09f, -0.24f, 0f, -0.14f, 0.09f, -0.24f, 0f, -0.34f);
            Bar(gold, 0f, -0.34f, 0f, -0.95f, 0.05f, 0.12f);
            // つえの 先の 太陽
            Bar(C("6B4226"), -0.62f, -0.95f, -0.54f, 0.18f, 0.05f, 0.05f);
            Rays(C("FFF0B0"), -0.53f, 0.27f, 0.08f, 0.2f, 0.05f, 10);
            Oval(C("FFF7D6"), -0.53f, 0.27f, 0.1f, 0.1f);
        }

        static void NightKing()
        {
            Below(C("120E2C"), 1f, 1f);
            Below(C("241C52"), -0.1f, -0.1f);
            Oval(C("6C55C8", 0.3f), 0f, 0.12f, 0.8f, 0.8f);
            foreach (var p in new[] { new Vector3(-0.72f, 0.5f, 0.05f), new Vector3(0.74f, 0.46f, 0.06f), new Vector3(0.6f, 0.74f, 0.04f), new Vector3(-0.56f, 0.78f, 0.045f), new Vector3(-0.86f, 0.06f, 0.04f), new Vector3(0.88f, 0f, 0.035f) })
                Star(C("FFFFFF"), p.x, p.y, p.z, 0.3f);
            // うしろの 光の輪
            Color silver = C("B9BEE6"), robe = C("1F1846"), robe2 = C("352A72"), violet = C("B06BFF");
            for (int i = 0; i < 36; i++)
            {
                Vector2 a = Dir(i * 10f) * 0.6f, b = Dir((i + 1) * 10f) * 0.6f;
                Bar(silver, a.x, a.y + 0.14f, b.x, b.y + 0.14f, 0.035f, 0.035f);
            }
            for (int i = 0; i < 12; i++)
            {
                Vector2 d = Dir(i * 30f);
                Bar(silver, d.x * 0.6f, d.y * 0.6f + 0.14f, d.x * 0.78f, d.y * 0.78f + 0.14f, 0.06f, 0.006f);
            }
            // マントと かた
            Poly(robe, -0.7f, -0.95f, 0.7f, -0.95f, 0.42f, -0.14f, -0.42f, -0.14f);
            Poly(robe2, -0.34f, -0.95f, 0.34f, -0.95f, 0.22f, -0.12f, -0.22f, -0.12f);
            Pair(silver, 0.24f, -0.06f, 0.72f, 0.12f, 0.44f, -0.24f);
            Pair(silver, 0.3f, -0.18f, 0.74f, -0.14f, 0.46f, -0.36f);
            foreach (var p in new[] { new Vector2(-0.18f, -0.5f), new Vector2(0.14f, -0.62f), new Vector2(-0.06f, -0.76f), new Vector2(0.2f, -0.42f) }) Star(C("DDE2FF"), p.x, p.y, 0.035f, 0.35f);
            Poly(violet, -0.08f, -0.26f, 0f, -0.15f, 0.08f, -0.26f, 0f, -0.38f);
            // かぶとと つの
            Bars(silver, 0.16f, 0.32f, 0.4f, 0.44f, 0.12f, 0.09f);
            Bars(silver, 0.4f, 0.44f, 0.38f, 0.8f, 0.09f, 0.01f);
            Poly(robe2, -0.2f, -0.08f, 0.2f, -0.08f, 0.24f, 0.3f, 0f, 0.46f, -0.24f, 0.3f);
            Poly(C("0D0A22"), -0.15f, -0.04f, 0.15f, -0.04f, 0.17f, 0.26f, 0f, 0.36f, -0.17f, 0.26f);
            for (int i = -2; i <= 2; i++) Poly(silver, i * 0.095f - 0.045f, 0.34f - Mathf.Abs(i) * 0.03f, i * 0.095f + 0.045f, 0.34f - Mathf.Abs(i) * 0.03f, i * 0.1f, 0.6f - Mathf.Abs(i) * 0.07f);
            Star(C("FFFFFF"), 0f, 0.14f, 0.13f, 0.2f);
        }

        static void Dawn()
        {
            Below(C("F2935C"), 1f, 1f);
            Below(C("F8BE72"), 0.42f, 0.42f);
            Below(C("FFE3A0"), 0.08f, 0.08f);
            Rays(C("FFF3C4", 0.75f), 0f, -0.16f, 0.36f, 1.1f, 0.16f, 22);
            Oval(C("FFF6D8"), 0f, -0.16f, 0.4f, 0.4f, 0f, 32);
            Below(C("7FB65A"), -0.22f, -0.3f);
            Below(C("5F9C48"), -0.44f, -0.34f);
            Below(C("4C8740"), -0.68f, -0.72f);
            // 村の家
            void House(float x, float y, float s, string wall, string roof)
            {
                Poly(C(wall), x - 0.16f * s, y, x + 0.16f * s, y, x + 0.16f * s, y + 0.2f * s, x - 0.16f * s, y + 0.2f * s);
                Poly(C(roof), x - 0.22f * s, y + 0.19f * s, x + 0.22f * s, y + 0.19f * s, x, y + 0.4f * s);
                Poly(C("6B4226"), x - 0.04f * s, y, x + 0.04f * s, y, x + 0.04f * s, y + 0.12f * s, x - 0.04f * s, y + 0.12f * s);
            }
            House(-0.56f, -0.42f, 1f, "F4E8CC", "C0452E");
            House(0.58f, -0.4f, 1.05f, "E4EDF2", "3D6BA8");
            House(-0.22f, -0.36f, 0.6f, "F0E2C4", "5E8C3A");
            // 星のクリスタルと 台座
            Poly(C("9A9A92"), -0.13f, -0.72f, 0.13f, -0.72f, 0.1f, -0.5f, -0.1f, -0.5f);
            Poly(C("B9B9B0"), -0.16f, -0.52f, 0.16f, -0.52f, 0.14f, -0.45f, -0.14f, -0.45f);
            Oval(C("FFFFFF", 0.45f), 0f, -0.16f, 0.26f, 0.32f);
            Poly(C("7FE0FF"), 0f, 0.14f, 0.13f, -0.14f, 0f, -0.42f, -0.13f, -0.14f);
            Poly(C("DDF7FF"), 0f, 0.14f, 0f, -0.42f, -0.13f, -0.14f);
            Star(C("FFFFFF"), 0.05f, 0.02f, 0.09f, 0.18f);
            foreach (var p in new[] { new Vector3(-0.5f, 0.56f, 1f), new Vector3(0.46f, 0.66f, 0.8f), new Vector3(0.64f, 0.44f, 0.7f) }) // 鳥
            {
                Bar(C("8A4B33"), p.x, p.y, p.x - 0.1f * p.z, p.y + 0.05f * p.z, 0.03f, 0.006f);
                Bar(C("8A4B33"), p.x, p.y, p.x + 0.1f * p.z, p.y + 0.05f * p.z, 0.03f, 0.006f);
            }
            foreach (var p in new[] { new Vector2(-0.4f, -0.8f), new Vector2(0.36f, -0.82f), new Vector2(0.62f, -0.62f), new Vector2(-0.68f, -0.6f) }) // 花
            {
                foreach (float a in new[] { 0f, 72f, 144f, 216f, 288f }) Oval(C("FFD1DC"), p.x + Dir(a).x * 0.035f, p.y + Dir(a).y * 0.035f, 0.024f, 0.024f, 0f, 8);
                Oval(C("FFC93A"), p.x, p.y, 0.02f, 0.02f, 0f, 8);
            }
        }
    }
}
