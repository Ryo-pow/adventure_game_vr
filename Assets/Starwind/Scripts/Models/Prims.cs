using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR
{
    /// <summary>
    /// ローポリ（フラットシェーディング）のプリミティブメッシュを生成する。
    /// すべて原点中心・大きさ 1 の形状。ModelBuilder で拡大縮小して組み合わせる。
    /// </summary>
    public static class Prims
    {
        static Mesh cube, sphere, cylinder, cone, gem, prism, smooth, smoothLow;
        static readonly Dictionary<int, Mesh> lumpy = new Dictionary<int, Mesh>();
        static readonly Dictionary<int, Mesh> rocks = new Dictionary<int, Mesh>();

        public static Mesh Cube => cube != null ? cube : (cube = BuildCube());
        public static Mesh Sphere => sphere != null ? sphere : (sphere = BuildSphere(10, 7, "Sphere"));
        public static Mesh Cylinder => cylinder != null ? cylinder : (cylinder = BuildCylinder(12));
        public static Mesh Cone => cone != null ? cone : (cone = BuildCone(10));
        public static Mesh Gem => gem != null ? gem : (gem = BuildSphere(4, 2, "Gem"));
        public static Mesh Prism => prism != null ? prism : (prism = BuildPrism());

        /// <summary>なめらかな球（可愛いモンスターや人の顔など）</summary>
        public static Mesh Smooth => smooth != null ? smooth : (smooth = BuildSmoothSphere(18, 12));
        /// <summary>小さなパーツ用の軽い球</summary>
        public static Mesh SmoothLow => smoothLow != null ? smoothLow : (smoothLow = BuildSmoothSphere(10, 7));

        /// <summary>でこぼこした球（木の葉など）</summary>
        public static Mesh Lumpy(int variant)
        {
            variant = Mathf.Abs(variant) % 4;
            if (!lumpy.TryGetValue(variant, out var m) || m == null)
            {
                m = BuildBumpy(8, 6, 0.25f, 100 + variant, "Lumpy" + variant);
                lumpy[variant] = m;
            }
            return m;
        }

        /// <summary>岩</summary>
        public static Mesh Rock(int variant)
        {
            variant = Mathf.Abs(variant) % 4;
            if (!rocks.TryGetValue(variant, out var m) || m == null)
            {
                m = BuildBumpy(6, 4, 0.4f, 300 + variant, "Rock" + variant);
                rocks[variant] = m;
            }
            return m;
        }

        // ------------------------------------------------------------------

        public class MeshData
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<int>[] Subs;

            public MeshData(int subMeshCount = 1)
            {
                Subs = new List<int>[subMeshCount];
                for (int i = 0; i < subMeshCount; i++) Subs[i] = new List<int>();
            }

            /// <summary>Cross(b-a, c-a) が表面の向きになるように渡すこと。</summary>
            public void Tri(Vector3 a, Vector3 b, Vector3 c, int sub = 0)
            {
                int i = V.Count;
                V.Add(a);
                V.Add(b);
                V.Add(c);
                var s = Subs[sub];
                s.Add(i);
                s.Add(i + 1);
                s.Add(i + 2);
            }

            /// <summary>center から外向きになるよう自動で向きを揃える（凸形状用）。</summary>
            public void TriOut(Vector3 a, Vector3 b, Vector3 c, Vector3 center)
            {
                Vector3 n = Vector3.Cross(b - a, c - a);
                if (n.sqrMagnitude < 1e-12f) return; // 縮退した三角形は捨てる
                Vector3 centroid = (a + b + c) / 3f;
                if (Vector3.Dot(n, centroid - center) < 0f) Tri(a, c, b);
                else Tri(a, b, c);
            }

            public void QuadOut(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 center)
            {
                TriOut(a, b, c, center);
                TriOut(a, c, d, center);
            }

            public Mesh ToMesh(string name)
            {
                var m = new Mesh { name = name };
                if (V.Count > 65000) m.indexFormat = IndexFormat.UInt32;
                m.SetVertices(V);
                m.subMeshCount = Subs.Length;
                for (int i = 0; i < Subs.Length; i++) m.SetTriangles(Subs[i], i);
                m.RecalculateNormals();
                m.RecalculateBounds();
                return m;
            }
        }

        static Mesh spark;

        /// <summary>とびちる光：小さな玉から 外へのびる とげ。大きくしても 視界をふさがない。</summary>
        public static Mesh Spark => spark != null ? spark : (spark = BuildSpark());

        static Mesh BuildSpark()
        {
            var d = new MeshData();
            const int n = 18;
            for (int i = 0; i < n; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / n, r = Mathf.Sqrt(1f - y * y), a = i * 2.39996f;
                Vector3 dir = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
                Vector3 side = Vector3.Cross(dir, Mathf.Abs(dir.y) < 0.9f ? Vector3.up : Vector3.right).normalized, up = Vector3.Cross(dir, side);
                float len = i % 3 == 0 ? 0.5f : i % 3 == 1 ? 0.4f : 0.3f;
                Vector3 root = dir * 0.02f, tip = dir * len, mid = dir * len * 0.4f;
                for (int k = 0; k < 4; k++)
                {
                    float q = k * Mathf.PI / 2f, q2 = q + Mathf.PI / 2f;
                    Vector3 e = mid + (side * Mathf.Cos(q) + up * Mathf.Sin(q)) * 0.045f, f = mid + (side * Mathf.Cos(q2) + up * Mathf.Sin(q2)) * 0.045f;
                    d.TriOut(root, e, f, mid);
                    d.TriOut(tip, e, f, mid);
                }
            }
            return d.ToMesh("Spark");
        }

        static Mesh BuildCube()
        {
            var d = new MeshData();
            const float h = 0.5f;
            Vector3[] p =
            {
                new Vector3(-h, -h, -h), new Vector3(h, -h, -h), new Vector3(h, h, -h), new Vector3(-h, h, -h),
                new Vector3(-h, -h, h), new Vector3(h, -h, h), new Vector3(h, h, h), new Vector3(-h, h, h),
            };
            int[,] f = { { 0, 1, 2, 3 }, { 5, 4, 7, 6 }, { 4, 0, 3, 7 }, { 1, 5, 6, 2 }, { 3, 2, 6, 7 }, { 4, 5, 1, 0 } };
            for (int i = 0; i < 6; i++)
                d.QuadOut(p[f[i, 0]], p[f[i, 1]], p[f[i, 2]], p[f[i, 3]], Vector3.zero);
            return d.ToMesh("Cube");
        }

        static Mesh BuildSphere(int lon, int lat, string name)
        {
            var d = new MeshData();
            Vector3 P(int i, int j)
            {
                float th = Mathf.PI * j / lat;
                float ph = 2f * Mathf.PI * i / lon;
                return new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph)) * 0.5f;
            }
            for (int j = 0; j < lat; j++)
                for (int i = 0; i < lon; i++)
                    d.QuadOut(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), Vector3.zero);
            return d.ToMesh(name);
        }

        static Mesh BuildSmoothSphere(int lon, int lat)
        {
            // 頂点を共有するので、法線の再計算でなめらかな陰影になる
            var v = new List<Vector3> { new Vector3(0f, 0.5f, 0f) };
            for (int j = 1; j < lat; j++)
            {
                float th = Mathf.PI * j / lat;
                for (int i = 0; i < lon; i++)
                {
                    float ph = 2f * Mathf.PI * i / lon;
                    v.Add(new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph)) * 0.5f);
                }
            }
            v.Add(new Vector3(0f, -0.5f, 0f));
            int R(int j, int i) => 1 + (j - 1) * lon + i % lon;
            var t = new List<int>();
            for (int i = 0; i < lon; i++)
            {
                FaceOut(v, t, 0, R(1, i), R(1, i + 1), Vector3.zero);
                FaceOut(v, t, v.Count - 1, R(lat - 1, i), R(lat - 1, i + 1), Vector3.zero);
                for (int j = 1; j < lat - 1; j++)
                {
                    FaceOut(v, t, R(j, i), R(j, i + 1), R(j + 1, i + 1), Vector3.zero);
                    FaceOut(v, t, R(j, i), R(j + 1, i + 1), R(j + 1, i), Vector3.zero);
                }
            }
            return Finish(v, t, "Smooth");
        }

        /// <summary>点列にそった先細りの管（首・しっぽ・角・腕など）。両端は閉じる。</summary>
        public static Mesh Tube(Vector3[] pts, float[] radii, int seg)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            int n = pts.Length;
            Vector3 side = Vector3.zero;
            for (int k = 0; k < n; k++)
            {
                Vector3 dir = (pts[Mathf.Min(k + 1, n - 1)] - pts[Mathf.Max(k - 1, 0)]).normalized;
                if (k == 0) side = Vector3.Cross(dir, Mathf.Abs(dir.y) < 0.9f ? Vector3.up : Vector3.right);
                side = (side - dir * Vector3.Dot(side, dir)).normalized; // ねじれないように前の輪から引き継ぐ
                Vector3 up = Vector3.Cross(dir, side);
                for (int i = 0; i < seg; i++)
                {
                    float a = 2f * Mathf.PI * i / seg;
                    v.Add(pts[k] + (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * radii[k]);
                }
            }
            for (int k = 0; k < n - 1; k++)
            {
                Vector3 axis = (pts[k] + pts[k + 1]) * 0.5f;
                for (int i = 0; i < seg; i++)
                {
                    int a = k * seg + i, b = k * seg + (i + 1) % seg;
                    FaceOut(v, t, a, b, b + seg, axis);
                    FaceOut(v, t, a, b + seg, a + seg, axis);
                }
            }
            int c0 = v.Count;
            v.Add(pts[0] - (pts[1] - pts[0]).normalized * radii[0] * 0.5f);
            int c1 = v.Count;
            v.Add(pts[n - 1] + (pts[n - 1] - pts[n - 2]).normalized * radii[n - 1] * 0.5f);
            for (int i = 0; i < seg; i++)
            {
                FaceOut(v, t, c0, i, (i + 1) % seg, pts[1]);
                FaceOut(v, t, c1, (n - 1) * seg + i, (n - 1) * seg + (i + 1) % seg, pts[n - 2]);
            }
            return Finish(v, t, "Tube");
        }

        /// <summary>両面の膜（翼・マントなど）。最初の点を中心にした扇形。</summary>
        public static Mesh Membrane(Vector3[] pts)
        {
            var d = new MeshData();
            for (int i = 1; i < pts.Length - 1; i++)
            {
                d.Tri(pts[0], pts[i], pts[i + 1]);
                d.Tri(pts[0], pts[i + 1], pts[i]);
            }
            return d.ToMesh("Membrane");
        }

        static void FaceOut(List<Vector3> v, List<int> t, int a, int b, int c, Vector3 center)
        {
            Vector3 n = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            bool flip = Vector3.Dot(n, (v[a] + v[b] + v[c]) / 3f - center) < 0f;
            t.Add(a);
            t.Add(flip ? c : b);
            t.Add(flip ? b : c);
        }

        static Mesh Finish(List<Vector3> v, List<int> t, string name)
        {
            var m = new Mesh { name = name };
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        static Mesh BuildBumpy(int lon, int lat, float amount, int seed, string name)
        {
            var d = new MeshData();
            Vector3 P(int i, int j)
            {
                float th = Mathf.PI * j / lat;
                float ph = 2f * Mathf.PI * i / lon;
                var dir = new Vector3(Mathf.Sin(th) * Mathf.Cos(ph), Mathf.Cos(th), Mathf.Sin(th) * Mathf.Sin(ph));
                float r = 0.5f;
                if (j > 0 && j < lat) r *= 1f - amount * 0.5f + amount * Hash(i % lon, j, seed);
                return dir * r;
            }
            for (int j = 0; j < lat; j++)
                for (int i = 0; i < lon; i++)
                    d.QuadOut(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), Vector3.zero);
            return d.ToMesh(name);
        }

        static Mesh BuildCylinder(int seg)
        {
            var d = new MeshData();
            Vector3 R(int i, float y)
            {
                float a = 2f * Mathf.PI * i / seg;
                return new Vector3(Mathf.Cos(a) * 0.5f, y, Mathf.Sin(a) * 0.5f);
            }
            var top = new Vector3(0, 0.5f, 0);
            var bottom = new Vector3(0, -0.5f, 0);
            for (int i = 0; i < seg; i++)
            {
                Vector3 a0 = R(i, -0.5f), a1 = R(i + 1, -0.5f), b1 = R(i + 1, 0.5f), b0 = R(i, 0.5f);
                d.QuadOut(a0, a1, b1, b0, Vector3.zero);
                d.TriOut(top, b0, b1, Vector3.zero);
                d.TriOut(bottom, a0, a1, Vector3.zero);
            }
            return d.ToMesh("Cylinder");
        }

        static Mesh BuildCone(int seg)
        {
            var d = new MeshData();
            var apex = new Vector3(0, 0.5f, 0);
            var bottom = new Vector3(0, -0.5f, 0);
            for (int i = 0; i < seg; i++)
            {
                float a0 = 2f * Mathf.PI * i / seg, a1 = 2f * Mathf.PI * (i + 1) / seg;
                var p0 = new Vector3(Mathf.Cos(a0) * 0.5f, -0.5f, Mathf.Sin(a0) * 0.5f);
                var p1 = new Vector3(Mathf.Cos(a1) * 0.5f, -0.5f, Mathf.Sin(a1) * 0.5f);
                d.TriOut(p0, p1, apex, Vector3.zero);
                d.TriOut(bottom, p0, p1, Vector3.zero);
            }
            return d.ToMesh("Cone");
        }

        static Mesh BuildPrism()
        {
            // 断面が三角形（XY 平面）で Z 方向に伸びる。屋根用。
            var d = new MeshData();
            var c = new Vector3(0, -1f / 6f, 0);
            Vector3 a0 = new Vector3(-0.5f, -0.5f, -0.5f), b0 = new Vector3(0.5f, -0.5f, -0.5f), t0 = new Vector3(0, 0.5f, -0.5f);
            Vector3 a1 = new Vector3(-0.5f, -0.5f, 0.5f), b1 = new Vector3(0.5f, -0.5f, 0.5f), t1 = new Vector3(0, 0.5f, 0.5f);
            d.TriOut(a0, b0, t0, c);
            d.TriOut(a1, b1, t1, c);
            d.QuadOut(a0, b0, b1, a1, c);
            d.QuadOut(b0, t0, t1, b1, c);
            d.QuadOut(t0, a0, a1, t1, c);
            return d.ToMesh("Prism");
        }

        public static float Hash(int x, int y, int s)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + s * 982451653;
                h = (h ^ (h >> 13)) * 1274126177;
                h ^= h >> 16;
                return (h & 0xFFFF) / 65535f;
            }
        }
    }
}
