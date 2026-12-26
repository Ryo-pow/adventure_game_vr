using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR
{
    /// <summary>
    /// プリミティブを位置・大きさ・回転・色を指定して積み重ね、
    /// 1 つのメッシュに結合する。色は 色見本（MaterialLibrary.Palette）のマスを UV で指すので、何色使っても 1 回で描ける。
    /// </summary>
    public sealed class ModelBuilder
    {
        struct Part
        {
            public Mesh mesh;
            public Matrix4x4 matrix;
            public Color color;
            public bool glow;
        }

        readonly List<Part> parts = new List<Part>();
        readonly List<Mesh> owned = new List<Mesh>(); // このビルダー専用に作ったメッシュ（結合後に破棄）

        /// <summary>以降に追加するパーツすべてに掛かる基準の変換。</summary>
        public Matrix4x4 Base = Matrix4x4.identity;

        public bool IsEmpty => parts.Count == 0;

        public ModelBuilder Add(Mesh mesh, Color color, Vector3 pos, Vector3 size, Vector3 euler = default, bool glow = false)
        {
            parts.Add(new Part
            {
                mesh = mesh,
                matrix = Base * Matrix4x4.TRS(pos, Quaternion.Euler(euler), size),
                color = color,
                glow = glow,
            });
            return this;
        }

        public ModelBuilder Box(Color c, Vector3 p, Vector3 s, Vector3 e = default) => Add(Prims.Cube, c, p, s, e);
        public ModelBuilder Ball(Color c, Vector3 p, Vector3 s, Vector3 e = default) => Add(Prims.Sphere, c, p, s, e);
        public ModelBuilder Ball(Color c, Vector3 p, float s) => Add(Prims.Sphere, c, p, Vector3.one * s);
        public ModelBuilder Cyl(Color c, Vector3 p, Vector3 s, Vector3 e = default) => Add(Prims.Cylinder, c, p, s, e);
        public ModelBuilder Cone(Color c, Vector3 p, Vector3 s, Vector3 e = default) => Add(Prims.Cone, c, p, s, e);
        public ModelBuilder Gem(Color c, Vector3 p, Vector3 s, Vector3 e = default, bool glow = false) => Add(Prims.Gem, c, p, s, e, glow);
        public ModelBuilder Glow(Mesh m, Color c, Vector3 p, Vector3 s, Vector3 e = default) => Add(m, c, p, s, e, true);

        /// <summary>なめらかな楕円体</summary>
        public ModelBuilder Soft(Color c, Vector3 p, Vector3 s, Vector3 e = default) =>
            Add(Mathf.Max(s.x, Mathf.Max(s.y, s.z)) < 0.16f ? Prims.SmoothLow : Prims.Smooth, c, p, s, e);
        public ModelBuilder Soft(Color c, Vector3 p, float s) => Soft(c, p, Vector3.one * s);

        /// <summary>点列にそった管。radii は各点の半径。</summary>
        public ModelBuilder Tube(Color c, Vector3[] pts, float[] radii, int seg = 8, bool glow = false)
        {
            var m = Prims.Tube(pts, radii, seg);
            owned.Add(m);
            return Add(m, c, Vector3.zero, Vector3.one, default, glow);
        }

        /// <summary>2 点を結ぶ、太さの変わる棒</summary>
        public ModelBuilder Limb(Color c, Vector3 a, Vector3 b, float ra, float rb, int seg = 8) => Tube(c, new[] { a, b }, new[] { ra, rb }, seg);

        /// <summary>両面の膜</summary>
        public ModelBuilder Skin(Color c, params Vector3[] pts)
        {
            var m = Prims.Membrane(pts);
            owned.Add(m);
            return Add(m, c, Vector3.zero, Vector3.one);
        }

        struct Source
        {
            public Vector3[] verts;
            public int[] tris;
        }

        static readonly Dictionary<Mesh, Source> sources = new Dictionary<Mesh, Source>(); // 使い回す基本形の頂点

        static Source Read(Mesh m, bool keep)
        {
            if (sources.TryGetValue(m, out Source s)) return s;
            s = new Source { verts = m.vertices, tris = m.triangles };
            if (keep) sources[m] = s;
            return s;
        }

        public GameObject Build(string name, Transform parent = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            if (parts.Count == 0) return go;

            var own = new HashSet<Mesh>(owned);
            var src = new Source[parts.Count];
            int vertCount = 0, triCount = 0;
            for (int i = 0; i < src.Length; i++)
            {
                src[i] = Read(parts[i].mesh, !own.Contains(parts[i].mesh));
                vertCount += src[i].verts.Length;
                triCount += src[i].tris.Length;
            }

            var verts = new Vector3[vertCount];
            var uvs = new Vector2[vertCount];
            var tris = new int[triCount];
            int v = 0, t = 0;
            for (int i = 0; i < src.Length; i++)
            {
                var p = parts[i];
                Vector2 uv = MaterialLibrary.PaletteUV(p.color, p.glow);
                int first = v;
                foreach (var q in src[i].verts)
                {
                    verts[v] = p.matrix.MultiplyPoint3x4(q);
                    uvs[v++] = uv;
                }
                int flip = p.matrix.determinant < 0f ? 1 : 0; // うら返しに置いた形は、面の向きを直す
                var s = src[i].tris;
                for (int k = 0; k < s.Length; k += 3)
                {
                    tris[t++] = first + s[k];
                    tris[t++] = first + s[k + 1 + flip];
                    tris[t++] = first + s[k + 2 - flip];
                }
            }

            var mesh = new Mesh { name = name, indexFormat = vertCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            foreach (var o in owned) Game.Kill(o);
            owned.Clear();
            parts.Clear();

            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialLibrary.Palette;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }
    }
}
