using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 勇者（プレイヤー自身）のモデル。
    /// HeroTorso … 自分の体として見下ろしたときに見える胴・ベルト・マント・ブーツ（原点は首もと、足は -HeroNeckHeight）
    /// HeroHead  … 鏡に映ったときだけ見える頭（原点は目の位置）
    /// </summary>
    public static partial class ModelFactory
    {
        /// <summary>首もとから足の裏までの長さ</summary>
        public const float HeroNeckHeight = 1.42f;

        static readonly Color HeroBlue = H("2C5FA8"), HeroBlueDark = H("1F4478"), HeroCape = H("C23A34"), HeroSkin = H("F1C9A0"), HeroHair = H("6A4326");

        public static GameObject HeroTorso()
        {
            var m = new ModelBuilder();
            // 胴着と胸当て
            m.Tube(HeroBlue, P(V(0, 0.0f, -0.02f), V(0, -0.08f, -0.02f), V(0, -0.3f, 0), V(0, -0.52f, 0), V(0, -0.6f, 0)), R(0.07f, 0.17f, 0.175f, 0.145f, 0.155f), 12);
            m.Tube(HeroBlue, P(V(0, -0.56f, 0), V(0, -0.72f, 0), V(0, -0.84f, 0)), R(0.16f, 0.2f, 0.225f), 12);
            m.Tube(Gold, P(V(0, -0.83f, 0), V(0, -0.86f, 0)), R(0.228f, 0.23f), 12);
            m.Tube(Steel, P(V(0, -0.1f, 0), V(0, -0.2f, 0.01f), V(0, -0.34f, 0.005f)), R(0.185f, 0.2f, 0.185f), 14);
            m.Tube(SteelDark, P(V(0, -0.33f, 0.005f), V(0, -0.43f, 0)), R(0.18f, 0.17f), 14);
            m.Tube(Gold, P(V(0, -0.325f, 0.005f), V(0, -0.345f, 0.005f)), R(0.191f, 0.191f), 14);
            Star(m, V(0, -0.2f, 0.212f), 0.055f, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Soft(Steel, V(0.21f * s, -0.1f, -0.01f), V(0.19f, 0.15f, 0.2f), V(0, 0, -20 * s));
                m.Soft(Gold, V(0.225f * s, -0.145f, -0.01f), V(0.18f, 0.05f, 0.19f), V(0, 0, -20 * s));
            }
            // ベルトと小物
            m.Tube(Leather, P(V(0, -0.545f, 0), V(0, -0.605f, 0)), R(0.175f, 0.178f), 12);
            m.Box(Gold, V(0, -0.575f, 0.175f), V(0.075f, 0.065f, 0.025f));
            m.Box(Leather, V(0.13f, -0.65f, 0.135f), V(0.09f, 0.1f, 0.06f), V(0, 40, 0));
            m.Glow(Prims.SmoothLow, H("FF6F91"), V(-0.13f, -0.65f, 0.14f), V(0.055f, 0.075f, 0.055f)); // きずぐすりの小びん
            m.Cyl(Wood, V(-0.13f, -0.6f, 0.14f), V(0.025f, 0.03f, 0.025f));
            // 足とブーツ
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(H("D9CDB4"), P(V(0.09f * s, -0.75f, 0), V(0.1f * s, -1.0f, 0.01f), V(0.1f * s, -1.08f, 0)), R(0.085f, 0.075f, 0.07f), 9);
                m.Tube(Leather, P(V(0.1f * s, -1.02f, 0), V(0.1f * s, -1.2f, -0.005f), V(0.1f * s, -1.38f, -0.01f)), R(0.09f, 0.075f, 0.07f), 9);
                m.Tube(Gold, P(V(0.1f * s, -1.01f, 0), V(0.1f * s, -1.035f, 0)), R(0.094f, 0.094f), 9);
                m.Soft(Leather, V(0.1f * s, -1.375f, 0.05f), V(0.12f, 0.1f, 0.27f));
            }
            // マント
            m.Tube(HeroCape, P(V(-0.2f, -0.06f, 0.05f), V(-0.12f, -0.02f, -0.09f), V(0.12f, -0.02f, -0.09f), V(0.2f, -0.06f, 0.05f)), R(0.03f, 0.05f, 0.05f, 0.03f), 7);
            Vector3 c = V(0, -0.12f, -0.26f);
            m.Skin(HeroCape, c, V(-0.21f, -0.03f, -0.1f), V(-0.28f, -0.6f, -0.24f), V(-0.34f, -1.18f, -0.28f), V(-0.17f, -1.2f, -0.37f), V(0, -1.18f, -0.31f), V(0.17f, -1.2f, -0.37f), V(0.34f, -1.18f, -0.28f), V(0.28f, -0.6f, -0.24f), V(0.21f, -0.03f, -0.1f), V(0, -0.0f, -0.12f), V(-0.21f, -0.03f, -0.1f));
            return m.Build("HeroTorso");
        }

        public static GameObject HeroHead()
        {
            var root = new GameObject("HeroHead");
            var m = new ModelBuilder();
            m.Limb(HeroSkin, V(0, -0.2f, -0.09f), V(0, -0.08f, -0.08f), 0.05f, 0.05f);
            m.Soft(HeroSkin, V(0, -0.01f, -0.07f), V(0.2f, 0.26f, 0.21f));
            m.Soft(HeroSkin, V(0, -0.03f, 0.038f), V(0.026f, 0.036f, 0.03f));
            m.Tube(H("A0563F"), P(V(-0.026f, -0.072f, 0.022f), V(0, -0.078f, 0.03f), V(0.026f, -0.072f, 0.022f)), R(0.003f, 0.005f, 0.003f), 5);
            for (int s = -1; s <= 1; s += 2)
            {
                m.Limb(HeroHair, V(0.018f * s, 0.045f, 0.03f), V(0.062f * s, 0.048f, 0.015f), 0.006f, 0.004f, 5);
                m.Limb(HeroHair, V(0.095f * s, 0.05f, -0.03f), V(0.095f * s, -0.07f, -0.02f), 0.022f, 0.003f, 6);
            }
            for (int k = 0; k < 5; k++) // 前髪
                m.Limb(HeroHair, V(-0.064f + k * 0.032f, 0.062f, 0.026f - Mathf.Abs(k - 2) * 0.012f), V(-0.072f + k * 0.034f, 0.026f + (k % 2) * 0.012f, 0.044f - Mathf.Abs(k - 2) * 0.012f), 0.02f, 0.003f, 6);
            m.Soft(HeroHair, V(0, -0.01f, -0.12f), V(0.215f, 0.25f, 0.18f));
            // 星のかぶと
            m.Tube(Steel, P(V(0, 0.055f, -0.075f), V(0, 0.1f, -0.075f), V(0, 0.15f, -0.08f), V(0, 0.175f, -0.085f)), R(0.122f, 0.118f, 0.08f, 0.02f), 14);
            m.Tube(Gold, P(V(0, 0.055f, -0.075f), V(0, 0.08f, -0.075f)), R(0.127f, 0.127f), 14);
            Star(m, V(0, 0.095f, 0.05f), 0.032f, 0f);
            for (int s = -1; s <= 1; s += 2) // 羽かざり
                for (int k = 0; k < 3; k++)
                    m.Limb(White, V(0.12f * s, 0.075f + k * 0.012f, -0.07f - k * 0.012f), V((0.17f - k * 0.008f) * s, 0.14f + k * 0.035f, -0.16f - k * 0.02f), 0.018f, 0.002f, 5);
            Mesh(m, "HeadMesh", root.transform);
            CuteEyes(root.transform, V(0, 0.005f, 0.026f), 0.042f, 0.026f, H("3E7BE0"));
            return root;
        }

        /// <summary>鏡に映る上腕（原点=肩、+Z 方向へ長さ 1）</summary>
        public static GameObject HeroArm()
        {
            var m = new ModelBuilder();
            m.Tube(HeroBlue, P(V(0, 0, 0), V(0, 0, 0.35f), V(0, 0, 1f)), R(0.07f, 0.06f, 0.045f), 8);
            return m.Build("HeroArm");
        }

        /// <summary>立体の星マーク（XY 平面、+Z が表）</summary>
        static void Star(ModelBuilder m, Vector3 center, float r, float yaw)
        {
            var d = new Vector3[10];
            for (int k = 0; k < 10; k++)
            {
                float a = k * Mathf.PI / 5f, q = k % 2 == 0 ? r : r * 0.45f;
                d[k] = center + Quaternion.Euler(0, yaw, 0) * V(Mathf.Sin(a) * q, Mathf.Cos(a) * q, 0);
            }
            var top = center + Quaternion.Euler(0, yaw, 0) * V(0, 0, r * 0.35f);
            for (int k = 0; k < 10; k++) m.Skin(Gold, top, d[k], d[(k + 1) % 10]);
        }

        /// <summary>剣が刺さっている いのりのほこらの台座（上面の高さ 0.62）</summary>
        public static GameObject SwordAltar()
        {
            var m = new ModelBuilder();
            m.Cyl(StoneDark, V(0, 0.08f, 0), V(2.0f, 0.16f, 2.0f));
            m.Cyl(Stone, V(0, 0.22f, 0), V(1.4f, 0.14f, 1.4f));
            m.Add(Prims.Rock(2), Stone, V(0, 0.42f, 0), V(0.85f, 0.55f, 0.7f));
            m.Box(StoneDark, V(0, 0.6f, 0), V(0.34f, 0.06f, 0.26f));
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f;
                m.Glow(Prims.Gem, H("7FD8FF"), V(Mathf.Sin(a) * 0.86f, 0.17f, Mathf.Cos(a) * 0.86f), V(0.07f, 0.03f, 0.07f));
            }
            return m.Build("SwordAltar");
        }

        /// <summary>かがみのほこらの枠（手前 -Z 側が開いた箱）。w,h は鏡面の大きさ。</summary>
        public static GameObject MirrorFrame(float w, float h, float depth)
        {
            var m = new ModelBuilder();
            Color inside = H("22304E");
            m.Box(inside, V(0, h / 2f, depth), V(w + 1.4f, h + 0.6f, 0.06f));
            m.Box(inside, V(0, -0.02f, depth / 2f), V(w + 1.4f, 0.08f, depth));
            m.Box(inside, V(0, h + 0.25f, depth / 2f), V(w + 1.4f, 0.06f, depth));
            for (int s = -1; s <= 1; s += 2)
            {
                m.Box(inside, V((w / 2f + 0.68f) * s, h / 2f, depth / 2f), V(0.06f, h + 0.6f, depth));
                m.Box(Stone, V((w / 2f + 0.36f) * s, h / 2f, 0), V(0.72f, h + 0.1f, 0.16f)); // 正面の壁
                m.Cyl(Stone, V((w / 2f + 0.08f) * s, h / 2f, -0.1f), V(0.2f, h, 0.2f));
                m.Glow(Prims.Gem, H("7FD8FF"), V((w / 2f + 0.08f) * s, h + 0.2f, -0.1f), V(0.14f, 0.24f, 0.14f));
            }
            m.Box(Stone, V(0, h + 0.18f, 0), V(w + 1.44f, 0.36f, 0.18f));
            m.Box(StoneDark, V(0, 0.05f, -0.25f), V(w + 1.1f, 0.1f, 0.5f));
            m.Add(Prims.Prism, H("3C6FA8"), V(0, h + 0.75f, depth / 2f), V(w + 1.9f, 0.8f, depth + 0.5f));
            Star(m, V(0, h + 0.18f, -0.1f), 0.13f, 180f);
            return m.Build("MirrorFrame");
        }

        /// <summary>オーブ（森・岩）</summary>
        public static GameObject Orb(Color c)
        {
            var m = new ModelBuilder();
            m.Glow(Prims.Smooth, c, Vector3.zero, S(0.26f));
            m.Glow(Prims.SmoothLow, White, V(-0.06f, 0.07f, 0.08f), S(0.06f));
            for (int k = 0; k < 3; k++)
            {
                float a = k * Mathf.PI * 2f / 3f;
                m.Limb(Gold, V(Mathf.Sin(a) * 0.03f, -0.15f, Mathf.Cos(a) * 0.03f), V(Mathf.Sin(a) * 0.14f, -0.02f, Mathf.Cos(a) * 0.14f), 0.018f, 0.004f, 5);
            }
            return m.Build("Orb");
        }

        /// <summary>魔法弾：ゆらりびの青い火 / ゴーレムの岩</summary>
        public static GameObject SpiritOrb(float size)
        {
            var m = new ModelBuilder();
            m.Glow(Prims.Lumpy(2), H("3FA8FF"), Vector3.zero, S(size));
            m.Glow(Prims.SmoothLow, H("DDF6FF"), Vector3.zero, S(size * 0.7f));
            return m.Build("SpiritOrb");
        }

        public static GameObject Boulder(float size)
        {
            var m = new ModelBuilder();
            m.Add(Prims.Rock(1), H("7B7F86"), Vector3.zero, S(size));
            m.Glow(Prims.Gem, H("FF7A1F"), V(0, 0, size * 0.33f), S(size * 0.35f));
            m.Glow(Prims.Gem, H("FF7A1F"), V(0, 0, -size * 0.33f), S(size * 0.35f));
            return m.Build("Boulder");
        }
    }
}
