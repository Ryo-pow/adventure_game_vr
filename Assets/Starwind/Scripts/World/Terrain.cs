using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR
{
    /// <summary>
    /// 地面のメッシュ。3m 格子の ローポリの地形に、道・広場・石だたみの 色のさかい目を なめらかに切りぬく。
    /// 切りぬいた三角形は もとの三角形と同じ平面にあるので、高さも 当たり判定も変わらない。
    /// </summary>
    public partial class World
    {
        const int GridCount = (int)(Size / Cell);
        const int Fine = 4;           // さかい目が通る三角形の 1 辺を いくつに分けるか
        const float ChunkCells = 20f; // 60m ごとに分けて、見えない所を描かない
        static float[,] grid;

        /// <summary>格子点の高さ（いちど計算したら おぼえておく）</summary>
        static float GridHeight(int i, int j)
        {
            if (grid == null)
            {
                const float half = Size / 2f;
                var g = new float[GridCount + 1, GridCount + 1];
                for (int a = 0; a <= GridCount; a++)
                    for (int b = 0; b <= GridCount; b++)
                        g[a, b] = HeightAt(-half + a * Cell, -half + b * Cell);
                grid = g;
            }
            return grid[i, j];
        }

        static Vector3 GridPoint(int i, int j) => new Vector3(-Size / 2f + i * Cell, GridHeight(i, j), -Size / 2f + j * Cell);

        // --- 地面の色 ---

        static readonly Color[] GroundColors =
        {
            ModelFactory.H("6FAE45"), // 0:草1
            ModelFactory.H("82BC52"), // 1:草2
            ModelFactory.H("B08A5A"), // 2:土
            ModelFactory.H("E3D19B"), // 3:砂
            ModelFactory.H("8A8478"), // 4:岩
            ModelFactory.H("A8A39A"), // 5:石だたみ
            ModelFactory.H("4A7040"), // 6:森の暗い草
            ModelFactory.H("9A9A58"), // 7:枯れ草
            ModelFactory.H("9C7748"), // 8:道のふち
        };

        /// <summary>上にかさなる色の順。0 より小さい所が その色になる。</summary>
        static readonly int[] LayerColor = { 5, 2, 6, 2, 8 };

        static float Layer(int k, float x, float z)
        {
            switch (k)
            {
                case 0: return Mathf.Min(Mathf.Min(LairDistance(x, z) - LairRadius + 1f, Dist(x, z, ShrineCenter) - 5.5f), Mathf.Min(Dist(x, z, RuinsCenter) - ArenaRadius + 3f, Dist(x, z, SunCenter) - ArenaRadius - 1.5f));
                case 1: return Dist(x, z, ForestCenter) - ArenaRadius + 3f;
                case 2: return Dist(x, z, MoonCenter) - ArenaRadius - 1f;
                default:
                    float wave = (Mathf.PerlinNoise(x * 0.31f + 60f, z * 0.31f + 20f) - 0.5f) * 0.9f; // 道ばたの ゆらぎ
                    float d = Mathf.Min(PathDistance(x, z) - 2.25f, Mathf.Sqrt(x * x + z * z) - 9f) + wave;
                    return k == 3 ? d + 0.3f : d;
            }
        }

        static int BaseColor(Vector3 ctr, float ny)
        {
            float r = Mathf.Sqrt(ctr.x * ctr.x + ctr.z * ctr.z);
            if (ctr.y < WaterLevel + 0.5f) return 3;
            if (r > 106f || ctr.y > 8f || ny < 0.7f) return 4;
            if (ctr.x > 44f && Mathf.PerlinNoise(ctr.x * 0.06f, ctr.z * 0.06f) < 0.15f + (ctr.x - 44f) * 0.05f) return 6;
            if (ctr.x < -46f && Mathf.PerlinNoise(ctr.x * 0.06f + 50f, ctr.z * 0.06f) < 0.15f + (-ctr.x - 46f) * 0.04f) return 7;
            return Mathf.PerlinNoise(ctr.x * 0.05f + 9f, ctr.z * 0.05f + 3f) > 0.5f ? 0 : 1;
        }

        // --- メッシュ ---

        void BuildTerrain()
        {
            // 三角形ごとに、色のさかい目が通っているかを調べる（k = 0：左上　k = 1：右下）
            var fine = new bool[GridCount, GridCount, 2];
            for (int i = 0; i < GridCount; i++)
                for (int j = 0; j < GridCount; j++)
                    for (int k = 0; k < 2; k++)
                    {
                        Corners(i, j, k, out Vector3 a, out Vector3 b, out Vector3 c);
                        fine[i, j, k] = HasBorder(a, b, c);
                    }
            bool IsFine(int i, int j, int k) => i >= 0 && j >= 0 && i < GridCount && j < GridCount && fine[i, j, k];

            int chunks = Mathf.CeilToInt(GridCount / ChunkCells);
            for (int ci = 0; ci < chunks; ci++)
                for (int cj = 0; cj < chunks; cj++)
                {
                    var md = new TerrainMesh();
                    for (int i = (int)(ci * ChunkCells); i < (ci + 1) * ChunkCells && i < GridCount; i++)
                        for (int j = (int)(cj * ChunkCells); j < (cj + 1) * ChunkCells && j < GridCount; j++)
                            for (int k = 0; k < 2; k++)
                            {
                                Corners(i, j, k, out Vector3 a, out Vector3 b, out Vector3 c);
                                if (fine[i, j, k]) md.AddFine(a, b, c);
                                else if (k == 0) md.AddPlain(a, b, c, IsFine(i - 1, j, 1), IsFine(i, j + 1, 1), IsFine(i, j, 1));
                                else md.AddPlain(a, b, c, IsFine(i, j, 0), IsFine(i + 1, j, 0), IsFine(i, j - 1, 0));
                            }
                    var go = new GameObject("Terrain" + ci + cj);
                    go.transform.SetParent(transform, false);
                    go.AddComponent<MeshFilter>().sharedMesh = md.ToMesh();
                    var mr = go.AddComponent<MeshRenderer>();
                    mr.shadowCastingMode = ShadowCastingMode.Off;
                    mr.sharedMaterial = MaterialLibrary.Palette;
                }

            // 当たり判定は もとの格子のまま（軽い）
            var verts = new Vector3[(GridCount + 1) * (GridCount + 1)];
            var tris = new int[GridCount * GridCount * 6];
            for (int i = 0; i <= GridCount; i++)
                for (int j = 0; j <= GridCount; j++) verts[i * (GridCount + 1) + j] = GridPoint(i, j);
            int t = 0;
            for (int i = 0; i < GridCount; i++)
                for (int j = 0; j < GridCount; j++)
                {
                    int p00 = i * (GridCount + 1) + j, p01 = p00 + 1, p10 = p00 + GridCount + 1, p11 = p10 + 1;
                    foreach (int v in new[] { p00, p01, p11, p00, p11, p10 }) tris[t++] = v;
                }
            var mesh = new Mesh { name = "TerrainCollider", vertices = verts, triangles = tris };
            mesh.RecalculateBounds();
            var col = new GameObject("TerrainCollider");
            col.transform.SetParent(transform, false);
            col.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        /// <summary>k = 0：左・上・ななめの辺　k = 1：ななめ・右・下の辺（この順に a-b, b-c, c-a）</summary>
        static void Corners(int i, int j, int k, out Vector3 a, out Vector3 b, out Vector3 c)
        {
            a = GridPoint(i, j);
            b = k == 0 ? GridPoint(i, j + 1) : GridPoint(i + 1, j + 1);
            c = k == 0 ? GridPoint(i + 1, j + 1) : GridPoint(i + 1, j);
        }

        static bool HasBorder(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 m = (a + b + c) / 3f;
            for (int k = 0; k < LayerColor.Length; k++)
            {
                float f = Layer(k, m.x, m.z);
                if (Mathf.Abs(f) > 3.6f) continue; // さかい目は ずっと遠い
                for (int u = 0; u <= Fine; u++)
                    for (int v = 0; v <= Fine - u; v++)
                    {
                        Vector3 p = TerrainMesh.At(a, b, c, u, v);
                        if (Layer(k, p.x, p.z) < 0f != f < 0f) return true;
                    }
            }
            return false;
        }

        /// <summary>地面 1 区画ぶんの頂点を集める。</summary>
        sealed class TerrainMesh
        {
            readonly System.Collections.Generic.List<Vector3> verts = new System.Collections.Generic.List<Vector3>(), normals = new System.Collections.Generic.List<Vector3>();
            readonly System.Collections.Generic.List<Vector2> uvs = new System.Collections.Generic.List<Vector2>();
            readonly System.Collections.Generic.List<int> tris = new System.Collections.Generic.List<int>();
            readonly Vector3[] poly = new Vector3[12], rest = new Vector3[12], inside = new Vector3[12];
            readonly float[] value = new float[12];

            /// <summary>三角形 abc の中の点（b へ u、c へ v だけ進んだ所）。となりの三角形と ぴったり同じ点になるよう、辺の上では 端から順に計算する。</summary>
            public static Vector3 At(Vector3 a, Vector3 b, Vector3 c, int u, int v)
            {
                if (v == 0) return OnEdge(a, b, u);
                if (u == 0) return OnEdge(a, c, v);
                if (u + v == Fine) return OnEdge(b, c, v);
                return a + (b - a) * (u / (float)Fine) + (c - a) * (v / (float)Fine);
            }

            static Vector3 OnEdge(Vector3 a, Vector3 b, int k)
            {
                if (k == 0) return a;
                if (k == Fine) return b;
                return Before(a, b) ? a + (b - a) * (k / (float)Fine) : b + (a - b) * ((Fine - k) / (float)Fine);
            }

            static bool Before(Vector3 a, Vector3 b) => a.x < b.x || (a.x == b.x && a.z < b.z);

            void Fan(Vector3[] p, int n, Vector3 normal, int color)
            {
                if (n < 3) return;
                int v0 = verts.Count;
                Vector2 uv = MaterialLibrary.PaletteUV(GroundColors[color], false);
                for (int i = 0; i < n; i++)
                {
                    verts.Add(p[i]);
                    normals.Add(normal);
                    uvs.Add(uv);
                }
                for (int i = 1; i < n - 1; i++)
                {
                    tris.Add(v0);
                    tris.Add(v0 + i);
                    tris.Add(v0 + i + 1);
                }
            }

            static Vector3 Normal(Vector3 a, Vector3 b, Vector3 c) => Vector3.Cross(b - a, c - a).normalized;

            static int ColorOf(Vector3 a, Vector3 b, Vector3 c, float ny)
            {
                Vector3 m = (a + b + c) / 3f;
                for (int k = 0; k < LayerColor.Length; k++)
                    if (Layer(k, m.x, m.z) < 0f) return LayerColor[k];
                return BaseColor(m, ny);
            }

            /// <summary>さかい目の通らない三角形。となりが細かく分かれている辺には 同じ点を入れて、すき間ができないようにする。</summary>
            public void AddPlain(Vector3 a, Vector3 b, Vector3 c, bool ab, bool bc, bool ca)
            {
                Vector3 n = Normal(a, b, c);
                int color = ColorOf(a, b, c, n.y);
                if (!ab && !bc && !ca)
                {
                    poly[0] = a;
                    poly[1] = b;
                    poly[2] = c;
                    Fan(poly, 3, n, color);
                    return;
                }
                Vector3 m = (a + b + c) / 3f;
                Side(m, a, b, ab, n, color);
                Side(m, b, c, bc, n, color);
                Side(m, c, a, ca, n, color);
            }

            void Side(Vector3 m, Vector3 a, Vector3 b, bool split, Vector3 n, int color)
            {
                int steps = split ? Fine : 1;
                for (int i = 0; i < steps; i++)
                {
                    poly[0] = m;
                    poly[1] = split ? OnEdge(a, b, i) : a;
                    poly[2] = split ? OnEdge(a, b, i + 1) : b;
                    Fan(poly, 3, n, color);
                }
            }

            /// <summary>さかい目の通る三角形。細かく分けてから、色の さかい目の線で切る。</summary>
            public void AddFine(Vector3 a, Vector3 b, Vector3 c)
            {
                Vector3 n = Normal(a, b, c);
                int ground = BaseColor((a + b + c) / 3f, n.y);
                for (int u = 0; u < Fine; u++)
                    for (int v = 0; v < Fine - u; v++)
                    {
                        Cut(At(a, b, c, u, v), At(a, b, c, u + 1, v), At(a, b, c, u, v + 1), n, ground);
                        if (u + v < Fine - 1) Cut(At(a, b, c, u + 1, v), At(a, b, c, u + 1, v + 1), At(a, b, c, u, v + 1), n, ground);
                    }
            }

            void Cut(Vector3 a, Vector3 b, Vector3 c, Vector3 n, int ground)
            {
                poly[0] = a;
                poly[1] = b;
                poly[2] = c;
                int count = 3;
                for (int k = 0; k < LayerColor.Length && count >= 3; k++)
                {
                    int neg = 0;
                    for (int i = 0; i < count; i++)
                    {
                        value[i] = Layer(k, poly[i].x, poly[i].z);
                        if (value[i] < 0f) neg++;
                    }
                    if (neg == 0) continue;
                    if (neg == count)
                    {
                        Fan(poly, count, n, LayerColor[k]);
                        return;
                    }
                    int ni = 0, nr = 0;
                    for (int i = 0; i < count; i++)
                    {
                        int j = (i + 1) % count;
                        if (value[i] < 0f) inside[ni++] = poly[i];
                        else rest[nr++] = poly[i];
                        if (value[i] < 0f == value[j] < 0f) continue;
                        Vector3 p = Before(poly[i], poly[j])
                            ? Vector3.Lerp(poly[i], poly[j], value[i] / (value[i] - value[j]))
                            : Vector3.Lerp(poly[j], poly[i], value[j] / (value[j] - value[i]));
                        inside[ni++] = p;
                        rest[nr++] = p;
                    }
                    Fan(inside, ni, n, LayerColor[k]);
                    System.Array.Copy(rest, poly, nr);
                    count = nr;
                }
                Fan(poly, count, n, ground);
            }

            public Mesh ToMesh()
            {
                var m = new Mesh { name = "Terrain", indexFormat = verts.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                m.SetVertices(verts);
                m.SetNormals(normals);
                m.SetUVs(0, uvs);
                m.SetTriangles(tris, 0);
                m.RecalculateBounds();
                return m;
            }
        }
    }
}
