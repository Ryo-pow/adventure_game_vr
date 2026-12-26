using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// ゲームに登場するすべての 3D モデルをコードで生成する。
    /// メニュー「Starwind/4. モデルをPrefabとして書き出す」で Prefab にも保存できる。
    /// </summary>
    public static partial class ModelFactory
    {
        public static Color H(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector3 S(float s) => new Vector3(s, s, s);

        // --- パレット ---
        static readonly Color Black = H("141414"), White = H("F5F5F5"), Gold = H("D4AF37"), Steel = H("C9D1D9"), SteelDark = H("6E7781");
        static readonly Color Wood = H("8B5A2B"), WoodDark = H("5A3A22"), Leather = H("6B4226"), Stone = H("9A9A92"), StoneDark = H("6F6F68");
        static readonly Color Straw = H("E3C46B");
        static readonly Color Trunk = H("6B4A2E"), Leaf1 = H("4E9A3A"), Leaf2 = H("6DB54A"), Pine = H("2F6B3A"), RockGray = H("8C8C84");

        static Transform Piv(string name, Transform parent, Vector3 pos)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            return t;
        }

        static void Mesh(ModelBuilder mb, string name, Transform parent)
        {
            if (!mb.IsEmpty) mb.Build(name, parent);
        }

        /// <summary>モンスターの足元に置く丸い影</summary>
        public static GameObject BlobShadow(float radius)
        {
            var go = new GameObject("BlobShadow");
            go.AddComponent<MeshFilter>().sharedMesh = Prims.Cylinder;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = MaterialLibrary.Get(H("24301E"));
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.transform.localScale = new Vector3(radius * 2f, 0.01f, radius * 2f);
            return go;
        }

        // =====================================================================
        // 勇者の装備
        //   コントローラーのグリップ姿勢: +Z = 握りこぶしの小指→親指方向（剣の刃の向き）
        //                                 +Y = こぶしの前方（盾の正面）
        // =====================================================================

        public static GameObject Gauntlet(bool left)
        {
            var mb = new ModelBuilder();
            mb.Box(SteelDark, V(0, 0, 0), V(0.085f, 0.1f, 0.11f));
            mb.Box(Steel, V(0, 0.06f, 0.0f), V(0.09f, 0.03f, 0.1f));
            mb.Box(Steel, V(left ? -0.05f : 0.05f, 0.0f, 0.0f), V(0.02f, 0.08f, 0.1f));
            mb.Cyl(Leather, V(0, -0.1f, 0), V(0.09f, 0.1f, 0.09f));
            mb.Cyl(Gold, V(0, -0.05f, 0), V(0.095f, 0.015f, 0.095f));
            return mb.Build(left ? "GauntletL" : "GauntletR");
        }

        public static GameObject Sword(int tier)
        {
            Color[] blades = { H("C98B52"), H("D3DAE0"), H("BFE6FF"), H("FFF0B8") };
            Color[] gems = { H("E0443E"), H("3E7BE0"), H("7FFFE0"), H("9C6BFF") };
            Color blade = blades[Mathf.Clamp(tier, 0, 3)];
            var mb = new ModelBuilder();
            mb.Cyl(WoodDark, V(0, 0, 0), V(0.035f, 0.22f, 0.035f), V(90, 0, 0));
            mb.Ball(Gold, V(0, 0, -0.125f), 0.055f);
            mb.Box(Gold, V(0, 0, 0.12f), V(0.045f, 0.26f, 0.05f));
            mb.Ball(Gold, V(0, 0.13f, 0.12f), 0.045f);
            mb.Ball(Gold, V(0, -0.13f, 0.12f), 0.045f);
            mb.Gem(gems[Mathf.Clamp(tier, 0, 3)], V(0.025f, 0, 0.12f), S(0.045f), default, true);
            mb.Gem(gems[Mathf.Clamp(tier, 0, 3)], V(-0.025f, 0, 0.12f), S(0.045f), default, true);
            mb.Add(Prims.Cube, blade, V(0, 0, 0.6f), V(0.014f, 0.06f, 0.92f), default, tier >= 2);
            mb.Box(blade * 0.75f, V(0, 0, 0.52f), V(0.016f, 0.012f, 0.7f));
            mb.Add(Prims.Cone, blade, V(0, 0, 1.12f), V(0.014f, 0.12f, 0.06f), V(90, 0, 0), tier >= 2);
            if (tier >= 3) // 星風の剣：つばさのような つばと 星のかざり
                for (int s = -1; s <= 1; s += 2)
                {
                    mb.Tube(Gold, P(V(0, 0.1f * s, 0.12f), V(0, 0.19f * s, 0.17f), V(0, 0.21f * s, 0.29f)), R(0.022f, 0.02f, 0.003f), 6);
                    for (int k = 0; k < 3; k++) mb.Gem(H("BFA8FF"), V(0.011f * s, 0, 0.32f + k * 0.24f), V(0.012f, 0.03f, 0.06f), default, true);
                }
            return mb.Build("SwordModel");
        }

        public static GameObject Shield(int tier)
        {
            Color face = tier == 0 ? Wood : H("8C96A3");
            Color rim = tier == 0 ? SteelDark : Gold;
            Color emblem = tier == 0 ? H("C0392B") : H("2E6FD8");
            var mb = new ModelBuilder();
            mb.Cyl(rim, V(0, 0.1f, 0), V(0.56f, 0.03f, 0.56f));
            mb.Cyl(face, V(0, 0.118f, 0), V(0.5f, 0.03f, 0.5f));
            mb.Gem(emblem, V(0, 0.134f, 0), V(0.24f, 0.02f, 0.34f));
            mb.Ball(rim, V(0, 0.14f, 0), V(0.11f, 0.06f, 0.11f));
            mb.Box(Leather, V(0, 0.07f, 0), V(0.05f, 0.03f, 0.3f));
            return mb.Build("ShieldModel");
        }

        public static GameObject FireOrb(float size, bool player)
        {
            var root = new GameObject("FireOrb");
            Color outer = player ? H("FF9A2E") : H("FF3B1F");
            Color inner = player ? H("FFF2A8") : H("FFC233");
            var o = new GameObject("Outer");
            o.transform.SetParent(root.transform, false);
            o.transform.localScale = S(size);
            o.AddComponent<MeshFilter>().sharedMesh = Prims.Lumpy(1);
            o.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Glow(outer, 2.2f);
            var i = new GameObject("Inner");
            i.transform.SetParent(root.transform, false);
            i.transform.localScale = S(size * 0.6f);
            i.AddComponent<MeshFilter>().sharedMesh = Prims.Sphere;
            i.AddComponent<MeshRenderer>().sharedMaterial = MaterialLibrary.Glow(inner, 2.5f);
            return root;
        }

        // =====================================================================
        // 小物（単体）
        // =====================================================================

        public static GameObject Chest(out Transform lid)
        {
            var root = new GameObject("Chest");
            var mb = new ModelBuilder();
            mb.Box(H("8B4F1F"), V(0, 0.25f, 0), V(0.9f, 0.5f, 0.6f));
            mb.Box(Gold, V(-0.3f, 0.25f, 0), V(0.06f, 0.52f, 0.62f));
            mb.Box(Gold, V(0.3f, 0.25f, 0), V(0.06f, 0.52f, 0.62f));
            mb.Box(Gold, V(0, 0.42f, 0.31f), V(0.12f, 0.14f, 0.04f));
            mb.Build("Base", root.transform);

            lid = Piv("LidPivot", root.transform, V(0, 0.5f, -0.3f));
            var lm = new ModelBuilder();
            lm.Box(H("9C5A24"), V(0, 0.11f, 0.3f), V(0.92f, 0.22f, 0.62f));
            lm.Box(Gold, V(-0.3f, 0.11f, 0.3f), V(0.06f, 0.24f, 0.64f));
            lm.Box(Gold, V(0.3f, 0.11f, 0.3f), V(0.06f, 0.24f, 0.64f));
            lm.Build("Lid", lid);
            return root;
        }

        public static GameObject StarCrystal()
        {
            var root = new GameObject("StarCrystal");
            var core = new ModelBuilder();
            core.Gem(H("8FF3FF"), V(0, 0, 0), V(0.32f, 0.7f, 0.32f), default, true);
            core.Gem(H("FFFFFF"), V(0, 0, 0), V(0.16f, 0.4f, 0.16f), V(0, 45, 0), true);
            var c = core.Build("Core", root.transform);
            c.AddComponent<Spinner>().speed = new Vector3(0, 70, 0);
            var ring = new ModelBuilder();
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                ring.Gem(H("FFE680"), V(Mathf.Cos(a) * 0.42f, 0, Mathf.Sin(a) * 0.42f), S(0.08f), default, true);
            }
            var r = ring.Build("Ring", root.transform);
            r.AddComponent<Spinner>().speed = new Vector3(0, -40, 0);
            return root;
        }

        public static GameObject Signpost(out Transform board)
        {
            var root = new GameObject("Signpost");
            var mb = new ModelBuilder();
            mb.Box(WoodDark, V(0, 0.8f, 0), V(0.12f, 1.6f, 0.12f));
            mb.Box(Wood, V(0, 1.45f, -0.09f), V(1.3f, 0.6f, 0.06f)); // 板は 柱の手前（字が柱に かくれないように）
            mb.Box(WoodDark, V(0, 1.77f, -0.06f), V(1.36f, 0.06f, 0.16f));
            mb.Build("Mesh", root.transform);
            board = Piv("Board", root.transform, V(0, 1.45f, -0.125f));
            return root;
        }

        // =====================================================================
        // 背景オブジェクト（ModelBuilder にまとめて追加する。ワールド座標）
        // =====================================================================

        static void Begin(ModelBuilder mb, Vector3 pos, float yaw, float scale, out Matrix4x4 prev)
        {
            prev = mb.Base;
            mb.Base = prev * Matrix4x4.TRS(pos, Quaternion.Euler(0, yaw, 0), S(scale)); // 小物の中に小物を置いてもよい
        }

        public static void Tree(ModelBuilder mb, Vector3 pos, float yaw, float scale, int variant)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            if (variant % 2 == 0)
            {
                mb.Cyl(Trunk, V(0, 1.0f, 0), V(0.35f, 2.0f, 0.35f));
                mb.Add(Prims.Lumpy(variant), Leaf1, V(0, 2.7f, 0), V(2.4f, 2.1f, 2.4f));
                mb.Add(Prims.Lumpy(variant + 1), Leaf2, V(0.4f, 3.4f, 0.2f), V(1.6f, 1.4f, 1.6f));
            }
            else
            {
                mb.Cyl(Trunk, V(0, 0.8f, 0), V(0.3f, 1.6f, 0.3f));
                mb.Cone(Pine, V(0, 2.0f, 0), V(2.4f, 2.0f, 2.4f));
                mb.Cone(Pine, V(0, 3.1f, 0), V(1.9f, 1.8f, 1.9f));
                mb.Cone(Pine, V(0, 4.1f, 0), V(1.3f, 1.5f, 1.3f));
            }
            mb.Base = prev;
        }

        public static void Rock(ModelBuilder mb, Vector3 pos, float yaw, float scale, int variant)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Add(Prims.Rock(variant), variant % 2 == 0 ? RockGray : StoneDark, V(0, 0.25f, 0), V(1.3f, 0.9f, 1.1f));
            mb.Base = prev;
        }

        public static void Flowers(ModelBuilder mb, Vector3 pos, int seed)
        {
            Color[] cols = { H("FFD84A"), H("FF7BA9"), H("FFFFFF"), H("9C7BFF") };
            Begin(mb, pos, seed * 37f, 1f, out var prev);
            for (int i = 0; i < 4; i++)
            {
                float a = i * 1.7f + seed;
                var p = V(Mathf.Cos(a) * 0.4f, 0.12f, Mathf.Sin(a) * 0.4f);
                mb.Cyl(Leaf1, p, V(0.02f, 0.24f, 0.02f));
                mb.Gem(cols[(seed + i) % cols.Length], p + V(0, 0.13f, 0), V(0.12f, 0.06f, 0.12f));
            }
            mb.Base = prev;
        }

        public static void Bush(ModelBuilder mb, Vector3 pos, float scale, int variant)
        {
            Begin(mb, pos, variant * 50f, scale, out var prev);
            mb.Add(Prims.Lumpy(variant), Leaf1, V(0, 0.35f, 0), V(1.2f, 0.8f, 1.1f));
            mb.Add(Prims.Lumpy(variant + 2), Leaf2, V(0.3f, 0.45f, 0.2f), V(0.7f, 0.6f, 0.7f));
            mb.Base = prev;
        }

        public static void House(ModelBuilder mb, Vector3 pos, float yaw, Color wall, Color roof, float w, float d, float h)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            float y0 = 0.3f;
            mb.Box(Stone, V(0, 0.15f, 0), V(w + 0.3f, 0.3f, d + 0.3f));
            mb.Box(wall, V(0, y0 + h / 2f, 0), V(w, h, d));
            foreach (float x in new[] { -w / 2f, w / 2f })
                foreach (float z in new[] { -d / 2f, d / 2f })
                    mb.Box(WoodDark, V(x, y0 + h / 2f, z), V(0.22f, h + 0.02f, 0.22f));
            mb.Box(WoodDark, V(0, y0 + h, 0), V(w + 0.1f, 0.18f, d + 0.1f));
            float rh = 1.8f;
            mb.Add(Prims.Prism, roof, V(0, y0 + h + rh / 2f, 0), V(d + 0.8f, rh, w + 0.8f), V(0, 90, 0));
            mb.Box(StoneDark, V(w * 0.25f, y0 + h + rh * 0.7f, -d * 0.15f), V(0.45f, 1.2f, 0.45f));
            // 扉と窓（正面 = +Z）
            mb.Box(WoodDark, V(0, y0 + 0.95f, d / 2f + 0.03f), V(1.0f, 1.9f, 0.08f));
            mb.Box(Wood, V(0, y0 + 0.9f, d / 2f + 0.06f), V(0.85f, 1.75f, 0.04f));
            mb.Ball(Gold, V(0.28f, y0 + 0.9f, d / 2f + 0.1f), 0.07f);
            mb.Glow(Prims.Cube, H("FFD98A"), V(-w * 0.3f, y0 + h * 0.6f, d / 2f + 0.03f), V(0.7f, 0.6f, 0.05f));
            mb.Glow(Prims.Cube, H("FFD98A"), V(w * 0.3f, y0 + h * 0.6f, d / 2f + 0.03f), V(0.7f, 0.6f, 0.05f));
            mb.Box(WoodDark, V(-w * 0.3f, y0 + h * 0.6f, d / 2f + 0.06f), V(0.06f, 0.62f, 0.04f));
            mb.Box(WoodDark, V(w * 0.3f, y0 + h * 0.6f, d / 2f + 0.06f), V(0.06f, 0.62f, 0.04f));
            mb.Base = prev;
        }

        public static void FencePost(ModelBuilder mb, Vector3 pos)
        {
            mb.Box(Wood, pos + V(0, 0.55f, 0), V(0.14f, 1.1f, 0.14f));
        }

        public static void FenceRail(ModelBuilder mb, Vector3 a, Vector3 b)
        {
            Vector3 dir = b - a;
            float len = dir.magnitude;
            if (len < 0.01f) return;
            var rot = Quaternion.LookRotation(dir).eulerAngles;
            Vector3 mid = (a + b) * 0.5f;
            mb.Box(WoodDark, mid + V(0, 0.75f, 0), V(0.07f, 0.1f, len), rot);
            mb.Box(WoodDark, mid + V(0, 0.4f, 0), V(0.07f, 0.1f, len), rot);
        }

        public static void Well(ModelBuilder mb, Vector3 pos)
        {
            Begin(mb, pos, 0, 1f, out var prev);
            mb.Cyl(Stone, V(0, 0.45f, 0), V(1.7f, 0.9f, 1.7f));
            mb.Cyl(StoneDark, V(0, 0.92f, 0), V(1.8f, 0.08f, 1.8f));
            mb.Glow(Prims.Cylinder, H("3A8BD5"), V(0, 0.8f, 0), V(1.35f, 0.05f, 1.35f));
            mb.Box(WoodDark, V(-0.75f, 1.5f, 0), V(0.12f, 1.4f, 0.12f));
            mb.Box(WoodDark, V(0.75f, 1.5f, 0), V(0.12f, 1.4f, 0.12f));
            mb.Add(Prims.Prism, H("A0412D"), V(0, 2.45f, 0), V(1.4f, 0.6f, 2.0f), V(0, 90, 0));
            mb.Cyl(Wood, V(0, 1.75f, 0), V(0.08f, 1.5f, 0.08f), V(0, 0, 90));
            mb.Cyl(H("7A5230"), V(0, 1.35f, 0), V(0.25f, 0.25f, 0.25f));
            mb.Base = prev;
        }

        public static void Lamp(ModelBuilder mb, Vector3 pos)
        {
            Begin(mb, pos, 0, 1f, out var prev);
            mb.Cyl(StoneDark, V(0, 0.1f, 0), V(0.4f, 0.2f, 0.4f));
            mb.Cyl(H("2F2F2F"), V(0, 1.2f, 0), V(0.1f, 2.2f, 0.1f));
            mb.Box(H("2F2F2F"), V(0, 2.35f, 0), V(0.35f, 0.08f, 0.35f));
            mb.Glow(Prims.Cube, H("FFC861"), V(0, 2.55f, 0), V(0.25f, 0.32f, 0.25f));
            mb.Cone(H("2F2F2F"), V(0, 2.82f, 0), V(0.4f, 0.22f, 0.4f));
            mb.Base = prev;
        }

        public static void Pedestal(ModelBuilder mb, Vector3 pos, float scale)
        {
            Begin(mb, pos, 0, scale, out var prev);
            mb.Box(Stone, V(0, 0.15f, 0), V(1.2f, 0.3f, 1.2f));
            mb.Box(StoneDark, V(0, 0.65f, 0), V(0.7f, 0.7f, 0.7f));
            mb.Box(Stone, V(0, 1.05f, 0), V(1.0f, 0.12f, 1.0f));
            mb.Base = prev;
        }

        public static void Pillar(ModelBuilder mb, Vector3 pos, float yaw, float height, bool broken)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(StoneDark, V(0, 0.2f, 0), V(1.3f, 0.4f, 1.3f));
            mb.Cyl(Stone, V(0, 0.4f + height / 2f, 0), V(0.9f, height, 0.9f));
            if (broken)
                mb.Add(Prims.Rock(2), Stone, V(0.4f, 0.3f, 0.7f), V(0.8f, 0.5f, 0.7f));
            else
                mb.Box(StoneDark, V(0, 0.5f + height, 0), V(1.2f, 0.25f, 1.2f));
            mb.Base = prev;
        }

        public static void Banner(ModelBuilder mb, Vector3 pos, float yaw, Color color)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Cyl(WoodDark, V(0, 1.6f, 0), V(0.08f, 3.2f, 0.08f));
            mb.Box(color, V(0.35f, 2.7f, 0), V(0.65f, 0.9f, 0.03f));
            mb.Base = prev;
        }
    }
}
