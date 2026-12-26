using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 「ここで何が起きているのか」を伝える小物。どれも +Z が正面で、ModelBuilder にまとめて追加する。
    /// </summary>
    public static partial class ModelFactory
    {
        static readonly Color Red = H("C0392B"), Linen = H("E4D3AE"), Cobalt = H("3D6BA8"), Orange = H("E8822A"), Soil = H("6B4A30"), Bone = H("DDD3B8"), Char = H("2B2622");
        static readonly Color SunStone = H("C9A66B"), SunStoneDark = H("8E6E42"), Iron = H("2F2F2F"), Moss = H("6C8A4A");

        /// <summary>場所ごとの色（道しるべ・地図・案内の文字で共通に使う）</summary>
        public static Color PlaceColor(Place p)
        {
            switch (p)
            {
                case Place.Shrine: return H("6FD3FF");
                case Place.Field: return H("FF9CC2");
                case Place.Forest: return H("4FA85A");
                case Place.Ruins: return H("C9A24A");
                case Place.Lair: return H("E0483E");
                case Place.Moon: return H("A9B4FF");
                case Place.Sun: return H("FFB52E");
                default: return H("F2A65A");
            }
        }

        static void Tilt(ModelBuilder mb, Vector3 pivot, Vector3 euler) =>
            mb.Base = mb.Base * Matrix4x4.TRS(pivot, Quaternion.Euler(euler), Vector3.one);

        /// <summary>三日月（右がわが 欠けている）</summary>
        static void Crescent(ModelBuilder mb, Color c, Vector3 center, float r, float thick, bool glow)
        {
            var pts = new Vector3[9];
            var rad = new float[9];
            for (int k = 0; k < 9; k++)
            {
                float a = 45f + k * 33.75f;
                pts[k] = center + V(Sn(a) * r, Cs(a) * r, 0);
                rad[k] = 0.003f + thick * Sn(k * 22.5f);
            }
            mb.Tube(c, pts, rad, 6, glow);
        }

        /// <summary>遠目に見る小物用の、面の少ない球</summary>
        static ModelBuilder Low(this ModelBuilder mb, Color c, Vector3 p, Vector3 s, Vector3 e = default) => mb.Add(Prims.SmoothLow, c, p, s, e);

        // =====================================================================
        // 荷物・家具
        // =====================================================================

        public static void Crate(ModelBuilder mb, Vector3 pos, float yaw, float scale = 1f)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Box(Wood, V(0, 0.35f, 0), V(0.66f, 0.66f, 0.66f));
            for (int s = -1; s <= 1; s += 2)
                for (int t = -1; t <= 1; t += 2) mb.Box(WoodDark, V(0.31f * s, 0.35f, 0.31f * t), V(0.1f, 0.7f, 0.1f));
            mb.Box(WoodDark, V(0, 0.67f, 0), V(0.72f, 0.07f, 0.72f)).Box(WoodDark, V(0, 0.35f, 0.33f), V(0.84f, 0.08f, 0.03f), V(0, 0, 42));
            mb.Base = prev;
        }

        public static void Barrel(ModelBuilder mb, Vector3 pos, float yaw = 0f, bool lying = false)
        {
            Begin(mb, lying ? pos + V(0, 0.3f, 0) : pos, yaw, 1f, out var prev);
            if (lying) Tilt(mb, Vector3.zero, V(90, 0, 0));
            mb.Tube(Wood, P(V(0, -0.015f, 0), V(0, 0, 0), V(0, 0.4f, 0), V(0, 0.8f, 0), V(0, 0.815f, 0)), R(0.02f, 0.24f, 0.31f, 0.24f, 0.02f), 10);
            mb.Cyl(SteelDark, V(0, 0.16f, 0), V(0.58f, 0.05f, 0.58f)).Cyl(SteelDark, V(0, 0.64f, 0), V(0.58f, 0.05f, 0.58f));
            mb.Base = prev;
        }

        public static void Sack(ModelBuilder mb, Vector3 pos, float yaw = 0f, float scale = 1f)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Low(Linen, V(0, 0.24f, 0), V(0.5f, 0.52f, 0.42f)).Limb(Linen, V(0, 0.44f, 0), V(0, 0.6f, 0), 0.06f, 0.1f, 7).Cyl(Leather, V(0, 0.49f, 0), V(0.15f, 0.035f, 0.15f));
            mb.Base = prev;
        }

        /// <summary>荷車。broken なら 車輪が外れて かたむいている</summary>
        public static void Cart(ModelBuilder mb, Vector3 pos, float yaw, bool broken)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            var root = mb.Base;
            if (broken) Tilt(mb, V(0, -0.12f, 0), V(4, 0, -19));
            mb.Box(Wood, V(0, 0.62f, 0), V(1.15f, 0.08f, 1.9f));
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Box(Wood, V(0.56f * s, 0.84f, 0), V(0.05f, 0.3f, 1.9f)).Box(WoodDark, V(0.56f * s, 0.98f, 0), V(0.08f, 0.06f, 1.95f));
                mb.Limb(WoodDark, V(0.38f * s, 0.6f, 0.9f), V(0.34f * s, broken ? 0.12f : 0.42f, 2.35f), 0.04f, 0.035f, 6);
                if (!broken || s > 0) Wheel(mb, V(0.66f * s, 0.45f, -0.1f), V(0, 0, 90));
            }
            mb.Box(Wood, V(0, 0.84f, -0.94f), V(1.1f, 0.3f, 0.05f)).Cyl(WoodDark, V(0, 0.45f, -0.1f), V(0.08f, 1.3f, 0.08f), V(0, 0, 90));
            mb.Base = root;
            if (broken) Wheel(mb, V(-1.35f, 0.06f, 0.65f), V(6, 0, 4));
            mb.Base = prev;
        }

        static void Wheel(ModelBuilder mb, Vector3 p, Vector3 euler)
        {
            var prev = mb.Base;
            Tilt(mb, p, euler);
            const int N = 10;
            for (int k = 0; k < N; k++)
            {
                float a = k * 360f / N, b = a + 360f / N;
                mb.Limb(WoodDark, V(Sn(a) * 0.42f, 0, Cs(a) * 0.42f), V(Sn(b) * 0.42f, 0, Cs(b) * 0.42f), 0.045f, 0.045f, 5);
                if (k % 2 == 0) mb.Limb(Wood, V(0, 0, 0), V(Sn(a) * 0.42f, 0, Cs(a) * 0.42f), 0.03f, 0.03f, 4);
            }
            mb.Cyl(WoodDark, Vector3.zero, V(0.16f, 0.14f, 0.16f));
            mb.Base = prev;
        }

        public static void Bench(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Wood, V(0, 0.42f, 0), V(1.5f, 0.07f, 0.4f)).Box(Wood, V(0, 0.78f, -0.2f), V(1.5f, 0.2f, 0.05f), V(-8, 0, 0));
            for (int s = -1; s <= 1; s += 2) mb.Box(WoodDark, V(0.6f * s, 0.2f, 0), V(0.09f, 0.42f, 0.36f)).Box(WoodDark, V(0.6f * s, 0.62f, -0.19f), V(0.07f, 0.45f, 0.06f), V(-8, 0, 0));
            mb.Base = prev;
        }

        /// <summary>語り部の ゆりいす（座面の高さ 0.5）</summary>
        public static void RockingChair(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Wood, V(0, 0.47f, 0), V(0.62f, 0.06f, 0.58f)).Soft(Red, V(0, 0.5f, 0.02f), V(0.56f, 0.09f, 0.5f));
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Limb(WoodDark, V(0.28f * s, 0.1f, 0.24f), V(0.28f * s, 0.74f, 0.24f), 0.03f, 0.028f, 6).Limb(WoodDark, V(0.28f * s, 0.1f, -0.24f), V(0.28f * s, 1.32f, -0.36f), 0.03f, 0.026f, 6);
                mb.Limb(Wood, V(0.28f * s, 0.74f, 0.28f), V(0.28f * s, 0.76f, -0.3f), 0.035f, 0.03f, 6);
                mb.Tube(WoodDark, P(V(0.28f * s, 0.14f, 0.55f), V(0.28f * s, 0.05f, 0.2f), V(0.28f * s, 0.05f, -0.2f), V(0.28f * s, 0.14f, -0.6f)), R(0.03f, 0.035f, 0.035f, 0.03f), 6);
            }
            for (int k = 0; k < 4; k++) mb.Box(Wood, V(0, 0.72f + k * 0.16f, -0.285f - k * 0.018f), V(0.56f, 0.09f, 0.03f), V(-6, 0, 0));
            mb.Base = prev;
        }

        public static void Ladder(ModelBuilder mb, Vector3 pos, float yaw, float length, float lean)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            Tilt(mb, Vector3.zero, V(lean, 0, 0));
            for (int s = -1; s <= 1; s += 2) mb.Box(Wood, V(0.22f * s, length * 0.5f, 0), V(0.06f, length, 0.06f));
            for (float y = 0.3f; y < length - 0.1f; y += 0.35f) mb.Box(WoodDark, V(0, y, 0), V(0.42f, 0.045f, 0.045f));
            mb.Base = prev;
        }

        // =====================================================================
        // 村
        // =====================================================================

        /// <summary>村の市場の屋台。kind 0:くだもの 1:パン 2:花</summary>
        public static void Stall(ModelBuilder mb, Vector3 pos, float yaw, Color stripe, int kind)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Wood, V(0, 0.45f, 0), V(2.2f, 0.9f, 0.8f)).Box(WoodDark, V(0, 0.92f, 0.03f), V(2.35f, 0.07f, 0.95f)).Box(WoodDark, V(0, 0.45f, 0.41f), V(2.22f, 0.06f, 0.03f));
            for (int s = -1; s <= 1; s += 2) mb.Box(WoodDark, V(1.08f * s, 1.15f, -0.36f), V(0.08f, 2.3f, 0.08f)).Box(WoodDark, V(1.08f * s, 1.0f, 0.42f), V(0.08f, 2.0f, 0.08f));
            for (int k = 0; k < 7; k++)
            {
                float x = -1.08f + k * 0.36f;
                Color c = k % 2 == 0 ? stripe : White;
                mb.Box(c, V(x, 2.17f, 0.14f), V(0.36f, 0.05f, 1.3f), V(17, 0, 0)).Box(c, V(x, 1.88f, 0.755f), V(0.36f, 0.2f, 0.04f));
            }
            for (int k = 0; k < 3; k++)
            {
                var b = V(-0.72f + k * 0.72f, 0.96f, 0.08f);
                mb.Box(Linen, b + V(0, 0.06f, 0), V(0.58f, 0.13f, 0.5f));
                for (int i = 0; i < 5; i++)
                {
                    var q = b + V((i % 3 - 1) * 0.16f + (i / 3) * 0.08f, 0.17f, (i / 3) * 0.17f - 0.08f);
                    if (kind == 0) mb.Soft(k == 0 ? Red : k == 1 ? Orange : Leaf2, q, S(0.15f));
                    else if (kind == 1) mb.Low(H("C98B4B"), q, V(0.16f, 0.1f, 0.22f), V(0, k * 40, 0));
                    else mb.Limb(Leaf1, q + V(0, -0.05f, 0), q + V(0, 0.17f, 0), 0.012f, 0.012f, 4).Gem(k == 0 ? H("FF7BA9") : k == 1 ? H("FFD84A") : H("9C7BFF"), q + V(0, 0.2f, 0), V(0.13f, 0.08f, 0.13f));
                }
            }
            mb.Base = prev;
        }

        /// <summary>店の つりかんばん。inn … ベッド、それ以外 … 剣と くすりびん</summary>
        public static void ShopSign(ModelBuilder mb, Vector3 pos, float yaw, bool inn)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(WoodDark, V(0, 1.35f, 0), V(0.12f, 2.7f, 0.12f)).Box(WoodDark, V(0.5f, 2.6f, 0), V(1.15f, 0.09f, 0.09f)).Limb(WoodDark, V(0, 2.2f, 0), V(0.42f, 2.58f, 0), 0.035f, 0.035f, 5);
            for (int s = -1; s <= 1; s += 2) mb.Box(Iron, V(0.55f + 0.32f * s, 2.5f, 0), V(0.025f, 0.16f, 0.025f));
            mb.Box(Wood, V(0.55f, 2.08f, 0), V(0.98f, 0.74f, 0.07f)).Box(Linen, V(0.55f, 2.08f, 0), V(0.86f, 0.62f, 0.09f));
            for (int s = -1; s <= 1; s += 2) // 表と裏の両方に絵
            {
                float z = 0.055f * s;
                if (inn)
                {
                    mb.Box(WoodDark, V(0.55f, 1.95f, z), V(0.62f, 0.07f, 0.03f)).Box(WoodDark, V(0.55f - 0.29f * s, 2.04f, z), V(0.05f, 0.34f, 0.03f)).Box(WoodDark, V(0.55f + 0.29f * s, 1.95f, z), V(0.05f, 0.2f, 0.03f));
                    mb.Box(Cobalt, V(0.55f + 0.06f * s, 2.03f, z), V(0.42f, 0.1f, 0.03f)).Soft(White, V(0.55f - 0.2f * s, 2.06f, z), V(0.14f, 0.1f, 0.04f));
                    Crescent(mb, Gold, V(0.78f, 2.27f, z), 0.075f, 0.026f, false);
                }
                else
                {
                    mb.Box(Steel, V(0.4f, 2.13f, z), V(0.07f, 0.4f, 0.03f), V(0, 0, 28)).Box(Gold, V(0.465f, 1.99f, z), V(0.22f, 0.05f, 0.035f), V(0, 0, 28)).Box(Leather, V(0.495f, 1.93f, z), V(0.045f, 0.11f, 0.03f), V(0, 0, 28));
                    mb.Soft(Red, V(0.76f, 2.03f, z), V(0.22f, 0.24f, 0.05f)).Box(Linen, V(0.76f, 2.17f, z), V(0.07f, 0.1f, 0.035f)).Box(Leather, V(0.76f, 2.24f, z), V(0.09f, 0.05f, 0.04f));
                }
            }
            mb.Base = prev;
        }

        public static void Laundry(ModelBuilder mb, Vector3 a, Vector3 b)
        {
            Vector3 up = V(0, 1.75f, 0), d = b - a;
            mb.Limb(WoodDark, a, a + up, 0.045f, 0.035f, 6).Limb(WoodDark, b, b + up, 0.045f, 0.035f, 6).Limb(Linen, a + up, b + up, 0.012f, 0.012f, 4);
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + 90f;
            Color[] cs = { White, H("F0A93C"), White, H("6A9BD8"), H("E08A9A") };
            for (int k = 0; k < 5; k++)
            {
                float h = k % 2 == 0 ? 0.75f : 0.5f;
                mb.Box(cs[k], a + d * (0.16f + k * 0.17f) + up - V(0, h * 0.5f, 0), V(d.magnitude * 0.13f, h, 0.025f), V(0, yaw, 0));
                if (k % 2 == 1) mb.Box(cs[k], a + d * (0.16f + k * 0.17f) + up - V(0, 0.1f, 0), V(d.magnitude * 0.2f, 0.16f, 0.026f), V(0, yaw, 0)); // そで
            }
        }

        /// <summary>花だん（まるく ならべた石と花）</summary>
        public static void FlowerBed(ModelBuilder mb, Vector3 pos, float radius, int seed)
        {
            for (int k = 0; k < 9; k++) mb.Add(Prims.Rock(k), Stone, pos + V(Sn(k * 40f) * radius, 0.04f, Cs(k * 40f) * radius), V(0.3f, 0.2f, 0.24f), V(0, k * 40f, 0));
            mb.Cyl(Soil, pos + V(0, 0.02f, 0), V(radius * 1.9f, 0.08f, radius * 1.9f));
            Color[] cols = { H("FFD84A"), H("FF7BA9"), H("FFFFFF"), H("9C7BFF") };
            for (int k = 0; k < 9; k++)
            {
                float a = k * 137f + seed * 20f, r = radius * 0.28f * Mathf.Sqrt(k);
                var p = pos + V(Sn(a) * r, 0.04f, Cs(a) * r);
                mb.Limb(Leaf1, p, p + V(0, 0.3f, 0), 0.015f, 0.012f, 4).Gem(cols[(seed + k) % 4], p + V(0, 0.33f, 0), V(0.17f, 0.09f, 0.17f), V(0, k * 25f, 0));
            }
        }

        /// <summary>2 点の間に 三角の旗を かざる</summary>
        public static void Garland(ModelBuilder mb, Vector3 a, Vector3 b)
        {
            Color[] cols = { Red, H("FFD84A"), H("6FD3FF"), White, H("7FD06A") };
            Vector3 At(float t) => Vector3.Lerp(a, b, t) - V(0, 0.55f * 4f * t * (1f - t), 0);
            int n = Mathf.Max(4, Mathf.RoundToInt((b - a).magnitude / 0.7f));
            for (int k = 0; k < n; k++)
            {
                Vector3 p = At(k / (float)n), q = At((k + 1f) / n);
                mb.Limb(Linen, p, q, 0.012f, 0.012f, 4).Skin(cols[k % cols.Length], Vector3.Lerp(p, q, 0.15f), Vector3.Lerp(p, q, 0.85f), Vector3.Lerp(p, q, 0.5f) - V(0, 0.38f, 0));
            }
        }

        /// <summary>おいわいの ごちそうが ならんだ長テーブル</summary>
        public static void FeastTable(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(White, V(0, 0.76f, 0), V(3.0f, 0.05f, 1.0f));
            for (int s = -1; s <= 1; s += 2) mb.Box(White, V(0, 0.62f, 0.5f * s), V(3.0f, 0.26f, 0.02f)).Box(WoodDark, V(1.35f * s, 0.37f, 0), V(0.1f, 0.74f, 0.8f));
            mb.Cyl(H("FFE9C9"), V(0, 0.87f, 0), V(0.52f, 0.18f, 0.52f)).Cyl(White, V(0, 1.02f, 0), V(0.36f, 0.14f, 0.36f)); // ケーキ
            for (int k = 0; k < 6; k++) mb.Soft(Red, V(Sn(k * 60f) * 0.21f, 0.99f, Cs(k * 60f) * 0.21f), S(0.07f));
            Star(mb, V(0, 1.2f, 0), 0.1f, 0f);
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Soft(H("A65F2B"), V(0.72f * s, 0.88f, 0), V(0.42f, 0.24f, 0.3f)).Limb(Bone, V(0.88f * s, 0.92f, 0), V(1.02f * s, 0.98f, 0), 0.03f, 0.04f, 6); // まるやき
                for (int k = 0; k < 3; k++) mb.Cyl(k == 1 ? Orange : Leaf2, V((0.4f + k * 0.4f) * s, 0.83f, 0.34f), V(0.15f, 0.1f, 0.15f)).Cyl(Wood, V((0.4f + k * 0.4f) * s, 0.86f, -0.34f), V(0.12f, 0.17f, 0.12f)).Cyl(White, V((0.4f + k * 0.4f) * s, 0.95f, -0.34f), V(0.1f, 0.03f, 0.1f));
            }
            mb.Base = prev;
        }

        // =====================================================================
        // 畑・果樹園（みなみの そうげん）
        // =====================================================================

        /// <summary>畑の うね。kind 0:にんじん 1:キャベツ 2:かぼちゃ。raided なら 食いあらされている</summary>
        public static void CropRow(ModelBuilder mb, Vector3 a, Vector3 b, int kind, bool raided)
        {
            Vector3 d = b - a;
            float len = d.magnitude, yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            mb.Box(Soil, (a + b) * 0.5f + V(0, 0.05f, 0), V(0.62f, 0.2f, len + 0.4f), V(-Mathf.Asin(d.y / len) * Mathf.Rad2Deg, yaw, 0));
            int n = Mathf.RoundToInt(len / 0.75f);
            for (int k = 0; k <= n; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, k / (float)n) + V(0, 0.14f, 0);
                if (raided && Prims.Hash(k, kind, 5) < 0.72f) // ほりかえされた 穴と ちぎれた葉
                {
                    mb.Cyl(Char, p + V(0, 0.012f, 0), V(0.26f, 0.02f, 0.26f));
                    mb.Limb(Leaf1, p + V(0.1f, 0.02f, 0.12f), p + V(0.3f, 0.06f, 0.22f), 0.035f, 0.004f, 4);
                    continue;
                }
                if (kind == 0) { mb.Soft(Orange, p, V(0.13f, 0.12f, 0.13f)); for (int i = 0; i < 4; i++) mb.Limb(Leaf2, p + V(0, 0.03f, 0), p + V(Sn(i * 90f + k * 30f) * 0.16f, 0.3f, Cs(i * 90f + k * 30f) * 0.16f), 0.02f, 0.03f, 4); }
                else if (kind == 1) mb.Add(Prims.Lumpy(k % 4), Leaf2, p + V(0, 0.12f, 0), V(0.42f, 0.32f, 0.42f), V(0, k * 50f, 0)).Add(Prims.Lumpy((k + 1) % 4), Leaf1, p + V(0, 0.05f, 0), V(0.56f, 0.2f, 0.56f));
                else mb.Low(Orange, p + V(0, 0.13f, 0), V(0.42f, 0.32f, 0.42f)).Limb(Leaf1, p + V(0, 0.27f, 0), p + V(0.04f, 0.38f, 0), 0.03f, 0.02f, 5);
            }
        }

        public static void Carrot(ModelBuilder mb, Vector3 pos, float yaw, bool bitten)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Limb(Orange, V(0, 0.05f, 0), V(0, 0.04f, bitten ? 0.13f : 0.3f), 0.06f, bitten ? 0.05f : 0.008f, 7);
            for (int k = -1; k <= 1; k++) mb.Limb(Leaf2, V(0, 0.05f, -0.02f), V(k * 0.09f, 0.08f, -0.2f), 0.015f, 0.02f, 4);
            mb.Base = prev;
        }

        /// <summary>かかしが にげだして、からっぽになった くい（ぼうしだけ のこっている）</summary>
        public static void EmptyScarecrowPole(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Limb(Wood, V(0, -0.1f, 0), V(0.06f, 1.75f, 0), 0.05f, 0.04f, 6).Limb(Wood, V(-0.65f, 1.28f, 0), V(0.72f, 1.36f, 0), 0.038f, 0.038f, 6);
            mb.Limb(Linen, V(-0.55f, 1.28f, 0), V(-0.58f, 0.85f, 0.04f), 0.02f, 0.012f, 4).Limb(Linen, V(0.6f, 1.33f, 0), V(0.66f, 1.0f, -0.03f), 0.02f, 0.012f, 4);
            mb.Skin(H("7F93A8"), V(0.2f, 1.33f, 0.04f), V(0.5f, 1.34f, 0.04f), V(0.46f, 1.02f, 0.06f), V(0.34f, 1.12f, 0.06f), V(0.25f, 0.95f, 0.06f));
            for (int k = 0; k < 8; k++) mb.Limb(Straw, V(0.1f, 0.03f, 0.1f), V(0.1f + Sn(k * 45f) * 0.42f, 0.03f, 0.1f + Cs(k * 45f) * 0.36f), 0.025f, 0.01f, 4);
            mb.Cyl(Straw, V(0.7f, 0.05f, 0.5f), V(0.56f, 0.03f, 0.56f), V(9, 0, 5)).Soft(Straw, V(0.7f, 0.1f, 0.5f), V(0.28f, 0.2f, 0.28f));
            mb.Base = prev;
        }

        public static void HayBale(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Cyl(Straw, V(0, 0.5f, 0), V(1.0f, 1.1f, 1.0f), V(0, 0, 90)).Cyl(H("C7A44E"), V(-0.28f, 0.5f, 0), V(1.03f, 0.05f, 1.03f), V(0, 0, 90)).Cyl(H("C7A44E"), V(0.28f, 0.5f, 0), V(1.03f, 0.05f, 1.03f), V(0, 0, 90));
            mb.Base = prev;
        }

        public static void AppleTree(ModelBuilder mb, Vector3 pos, float yaw, float scale)
        {
            Tree(mb, pos, yaw, scale, 0);
            Begin(mb, pos, yaw, scale, out var prev);
            for (int k = 0; k < 9; k++) mb.Low(Red, V(Sn(k * 80f) * (0.85f + (k % 3) * 0.12f), 2.15f + (k * 5 % 7) * 0.16f, Cs(k * 80f) * (0.85f + (k % 3) * 0.12f)), S(0.2f));
            mb.Base = prev;
        }

        public static void AppleBasket(ModelBuilder mb, Vector3 pos, bool spilled)
        {
            Begin(mb, spilled ? pos + V(0, 0.2f, 0) : pos, spilled ? 40f : 0f, 1f, out var prev);
            if (spilled) Tilt(mb, Vector3.zero, V(82, 0, 0));
            mb.Tube(H("B98A4A"), P(V(0, 0, 0), V(0, 0.34f, 0), V(0, 0.35f, 0)), R(0.2f, 0.29f, 0.22f), 10);
            if (!spilled) for (int k = 0; k < 7; k++) mb.Soft(Red, V(Sn(k * 60f) * (k == 6 ? 0f : 0.15f), k == 6 ? 0.45f : 0.38f, Cs(k * 60f) * (k == 6 ? 0f : 0.15f)), S(0.15f));
            mb.Base = prev;
            if (spilled) for (int k = 0; k < 6; k++) mb.Soft(Red, pos + V(0.35f + Sn(k * 70f) * 0.4f, 0.07f, 0.45f + Cs(k * 110f) * 0.45f), S(0.15f));
        }

        /// <summary>もふもふたちの 巣あな（小さな丘と まるい入口）</summary>
        public static void Burrow(ModelBuilder mb, Vector3 pos, float yaw, float scale)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Soft(Leaf2, V(0, 0.05f, -0.2f), V(2.0f, 1.3f, 1.8f)).Soft(Char, V(0, 0.2f, 0.62f), V(0.7f, 0.74f, 0.2f));
            for (int k = 0; k < 10; k++) mb.Limb(Soil, V(Sn(k * 36f) * 0.36f, 0.2f + Cs(k * 36f) * 0.38f, 0.64f), V(Sn(k * 36f + 36f) * 0.36f, 0.2f + Cs(k * 36f + 36f) * 0.38f, 0.64f), 0.085f, 0.085f, 6);
            for (int k = 0; k < 5; k++) mb.Gem(k % 2 == 0 ? H("FF7BA9") : H("FFD84A"), V(Sn(k * 72f) * 0.55f, 0.6f, Cs(k * 72f) * 0.5f - 0.25f), V(0.14f, 0.08f, 0.14f));
            mb.Base = prev;
        }

        // =====================================================================
        // 森・木こり
        // =====================================================================

        public static void LogPile(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            for (int row = 0, k = 0; row < 3; row++)
                for (int i = 0; i < 4 - row; i++, k++)
                {
                    var p = V((i - (3 - row) * 0.5f) * 0.44f, 0.21f + row * 0.37f, (k % 3 - 1) * 0.06f);
                    mb.Cyl(Trunk, p, V(0.43f, 2.0f, 0.43f), V(90, 0, 0)).Cyl(Linen, p, V(0.35f, 2.03f, 0.35f), V(90, 0, 0));
                }
            mb.Base = prev;
        }

        public static void Stump(ModelBuilder mb, Vector3 pos, float yaw, bool axe)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Tube(Trunk, P(V(0, -0.1f, 0), V(0, 0.2f, 0), V(0, 0.46f, 0), V(0, 0.475f, 0)), R(0.42f, 0.32f, 0.3f, 0.02f), 9).Cyl(Linen, V(0, 0.47f, 0), V(0.5f, 0.02f, 0.5f));
            if (axe) mb.Limb(Wood, V(0.05f, 0.5f, 0.02f), V(0.38f, 1.12f, 0.12f), 0.025f, 0.022f, 6).Box(SteelDark, V(0.04f, 0.54f, 0.02f), V(0.12f, 0.22f, 0.05f), V(0, 0, -28));
            mb.Base = prev;
        }

        /// <summary>巨人の足あと（地面の くぼみ）</summary>
        public static void Footprint(ModelBuilder mb, Vector3 pos, float yaw, bool left, float size)
        {
            Begin(mb, pos, yaw, size, out var prev);
            Color c = H("4E3522");
            mb.Cyl(c, V(0, 0.015f, 0), V(0.5f, 0.03f, 0.85f)).Cyl(c, V(0, 0.015f, 0.2f), V(0.62f, 0.03f, 0.55f));
            for (int k = 0; k < 3; k++) mb.Cyl(c, V((k - 1) * 0.24f, 0.015f, 0.62f - Mathf.Abs(k - 1) * 0.07f + (k == (left ? 2 : 0) ? 0.05f : 0f)), V(0.22f, 0.03f, 0.3f));
            mb.Base = prev;
        }

        /// <summary>木や岩に のこった 3 本の つめあと。pos は中心、yaw は向き</summary>
        public static void ClawMarks(ModelBuilder mb, Vector3 pos, float yaw, float size)
        {
            Begin(mb, pos, yaw, size, out var prev);
            for (int k = -1; k <= 1; k++) mb.Tube(H("3A1A14"), P(V(k * 0.17f + 0.12f, 0.36f, 0), V(k * 0.17f, 0f, 0.05f), V(k * 0.17f - 0.13f, -0.36f, 0)), R(0.006f, 0.045f, 0.004f), 5);
            mb.Base = prev;
        }

        /// <summary>オーガの なわばりを しめす、頭のほねを のせた くい</summary>
        public static void SkullTotem(ModelBuilder mb, Vector3 pos, float yaw, float scale)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Limb(WoodDark, V(0, -0.2f, 0), V(0.06f, 2.3f, 0), 0.11f, 0.08f, 7).Limb(WoodDark, V(-0.55f, 1.55f, 0), V(0.62f, 1.7f, 0), 0.05f, 0.05f, 6);
            mb.Soft(Bone, V(0.06f, 2.55f, 0), V(0.5f, 0.44f, 0.5f)).Box(Bone, V(0.06f, 2.34f, 0.12f), V(0.28f, 0.18f, 0.24f)).Soft(Char, V(0.06f, 2.56f, 0.21f), V(0.19f, 0.19f, 0.12f)); // ひとつ目の 大きな穴
            for (int s = -1; s <= 1; s += 2) mb.Tube(Bone, P(V(0.06f + 0.2f * s, 2.66f, 0), V(0.06f + 0.42f * s, 2.74f, 0), V(0.06f + 0.5f * s, 2.98f, 0)), R(0.07f, 0.055f, 0.005f), 6);
            for (int k = -1; k <= 1; k++) mb.Box(Red, V(0.03f + k * 0.42f, 1.36f + k * 0.05f, 0), V(0.15f, 0.42f, 0.02f), V(0, 0, k * 6));
            mb.Base = prev;
        }

        /// <summary>森の奥で ぼんやり光る きのこの むれ</summary>
        public static void GlowShroom(ModelBuilder mb, Vector3 pos, int seed, float scale)
        {
            Begin(mb, pos, seed * 47f, scale, out var prev);
            Color cap = seed % 2 == 0 ? H("7FE0C8") : H("9FA8F0");
            for (int k = 0; k < 4; k++)
            {
                float h = 0.16f + (k * 7 % 4) * 0.1f, w = 0.13f + (k * 5 % 3) * 0.05f;
                var b = V(Sn(k * 100f) * 0.24f * (k > 0 ? 1 : 0), 0, Cs(k * 100f) * 0.24f * (k > 0 ? 1 : 0));
                mb.Limb(Linen, b, b + V(0.02f, h, 0), 0.028f, 0.02f, 5).Tube(cap, P(b + V(0.02f, h - 0.02f, 0), b + V(0.02f, h + w * 0.25f, 0), b + V(0.02f, h + w * 0.55f, 0)), R(w, w * 0.8f, 0.01f), 8, true);
            }
            mb.Base = prev;
        }

        /// <summary>水べに はえる あしと がまの穂</summary>
        public static void Reeds(ModelBuilder mb, Vector3 pos, int seed)
        {
            for (int k = 0; k < 7; k++)
            {
                float a = seed * 31f + k * 51f, r = 0.12f + (k * 3 % 5) * 0.09f, h = 0.8f + ((k * 5 + seed) % 4) * 0.22f;
                Vector3 b = pos + V(Sn(a) * r, -0.05f, Cs(a) * r), t = b + V(Sn(a) * 0.12f, h, Cs(a) * 0.12f);
                mb.Limb(H("6E8F45"), b, t, 0.018f, 0.006f, 4);
                if (k % 3 == 0) mb.Limb(H("7A4A28"), t - V(0, 0.02f, 0), t + V(0, 0.2f, 0), 0.032f, 0.028f, 6);
            }
        }

        // =====================================================================
        // 野営・見張り
        // =====================================================================

        public static void Campfire(ModelBuilder mb, Vector3 pos)
        {
            for (int k = 0; k < 9; k++) mb.Add(Prims.Rock(k), StoneDark, pos + V(Sn(k * 40f) * 0.5f, 0.07f, Cs(k * 40f) * 0.5f), V(0.27f, 0.22f, 0.22f), V(0, k * 40f, 0));
            for (int k = 0; k < 4; k++) mb.Limb(WoodDark, pos + V(Sn(k * 90f + 20f) * 0.36f, 0.05f, Cs(k * 90f + 20f) * 0.36f), pos + V(0, 0.3f, 0), 0.055f, 0.05f, 6);
        }

        /// <summary>たき火・たいまつの ほのお（ゆらめく部品なので 別オブジェクト）</summary>
        public static GameObject Flame(float size, Color outer, Color inner)
        {
            var m = new ModelBuilder();
            m.Tube(outer, P(V(0, 0, 0), V(0, 0.3f, 0), V(0.04f, 0.62f, 0), V(-0.02f, 1.0f, 0)) , R(0.2f, 0.3f, 0.17f, 0.01f), 7, true);
            m.Tube(outer, P(V(0.12f, 0.1f, 0.08f), V(0.22f, 0.36f, 0.12f), V(0.2f, 0.62f, 0.1f)), R(0.1f, 0.1f, 0.005f), 6, true).Tube(outer, P(V(-0.12f, 0.1f, 0.04f), V(-0.23f, 0.32f, -0.06f), V(-0.2f, 0.54f, -0.08f)), R(0.1f, 0.1f, 0.005f), 6, true);
            m.Tube(inner, P(V(0, 0.02f, 0.05f), V(0, 0.26f, 0.12f), V(0.02f, 0.58f, 0.1f)), R(0.14f, 0.2f, 0.01f), 7, true).Tube(inner, P(V(0, 0.02f, -0.05f), V(0, 0.26f, -0.12f), V(0.02f, 0.58f, -0.1f)), R(0.14f, 0.2f, 0.01f), 7, true);
            var go = m.Build("Flame");
            go.transform.localScale = S(size);
            return go;
        }

        public static void Tent(ModelBuilder mb, Vector3 pos, float yaw, Color cloth, float scale = 1f)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            const float w = 1.25f, h = 1.75f, l = 1.35f;
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Skin(cloth, V(0, h, -l), V(0, h, l), V(w * s, 0, l), V(w * s, 0, -l));
                mb.Skin(cloth * 0.86f, V(0, h, l), V(w * s, 0, l), V(w * 0.62f * s, 0, l + 0.35f), V(w * 0.25f * s, h * 0.55f, l + 0.12f)); // めくった入口
                mb.Limb(WoodDark, V(0.06f * s, h + 0.12f, l), V(-w * s * 1.02f, -0.05f, l), 0.035f, 0.035f, 5);
                mb.Limb(Linen, V(0, h, l * s), V(0, 0, (l + 0.95f) * s), 0.012f, 0.012f, 4);
            }
            mb.Skin(cloth * 0.86f, V(0, h, -l), V(-w, 0, -l), V(w, 0, -l)).Limb(WoodDark, V(0, h, -l - 0.12f), V(0, h, l + 0.12f), 0.03f, 0.03f, 5);
            mb.Box(H("8A5A6B"), V(0.35f, 0.08f, -0.1f), V(0.7f, 0.14f, 1.9f)).Soft(Linen, V(0.35f, 0.2f, -0.85f), V(0.5f, 0.16f, 0.3f)); // ねどこ
            mb.Base = prev;
        }

        /// <summary>とがった くいの バリケード</summary>
        public static void Barricade(ModelBuilder mb, Vector3 pos, float yaw, float width)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Limb(WoodDark, V(-width * 0.5f, 0.62f, 0), V(width * 0.5f, 0.62f, 0), 0.08f, 0.08f, 7);
            int n = Mathf.Max(3, Mathf.RoundToInt(width / 0.42f));
            for (int k = 0; k < n; k++)
            {
                float x = -width * 0.5f + 0.15f + k * (width - 0.3f) / (n - 1), s = k % 2 == 0 ? 1 : -1;
                mb.Limb(Wood, V(x, -0.05f, -0.48f * s), V(x, 1.05f, 0.42f * s), 0.06f, 0.055f, 6).Limb(Linen, V(x, 1.05f, 0.42f * s), V(x, 1.28f, 0.6f * s), 0.055f, 0.004f, 6);
            }
            mb.Base = prev;
        }

        public static void WeaponRack(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            for (int s = -1; s <= 1; s += 2) mb.Box(WoodDark, V(0.9f * s, 0.6f, 0), V(0.1f, 1.2f, 0.1f)).Box(WoodDark, V(0.9f * s, 0.05f, 0), V(0.12f, 0.1f, 0.7f));
            mb.Box(Wood, V(0, 1.1f, 0), V(1.95f, 0.09f, 0.09f)).Box(Wood, V(0, 0.35f, 0.02f), V(1.95f, 0.09f, 0.09f));
            for (int k = 0; k < 4; k++)
            {
                float x = -0.66f + k * 0.3f;
                mb.Limb(Wood, V(x, 0.02f, 0.26f), V(x, 1.75f, -0.06f), 0.022f, 0.02f, 6).Cone(Steel, V(x, 1.87f, -0.082f), V(0.1f, 0.28f, 0.04f), V(-10, 0, 0));
            }
            mb.Cyl(Cobalt, V(0.62f, 0.72f, 0.1f), V(0.6f, 0.05f, 0.6f), V(80, 0, 0)).Cyl(Steel, V(0.62f, 0.72f, 0.13f), V(0.2f, 0.05f, 0.2f), V(80, 0, 0));
            mb.Base = prev;
        }

        /// <summary>見張りやぐら（遠くからの目じるしにもなる）</summary>
        public static void WatchTower(ModelBuilder mb, Vector3 pos, float yaw, Color flag)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            for (int s = -1; s <= 1; s += 2)
                for (int t = -1; t <= 1; t += 2) mb.Limb(WoodDark, V(1.35f * s, -0.2f, 1.35f * t), V(0.95f * s, 6.1f, 0.95f * t), 0.12f, 0.09f, 6);
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Limb(Wood, V(1.3f * s, 0.5f, 1.3f), V(1.05f * s, 3.7f, -1.05f), 0.06f, 0.06f, 5).Limb(Wood, V(1.3f, 0.5f, 1.3f * s), V(-1.05f, 3.7f, 1.05f * s), 0.06f, 0.06f, 5);
                mb.Box(Wood, V(0, 4.55f, 1.12f * s), V(2.4f, 0.12f, 0.08f)).Box(Wood, V(1.12f * s, 4.55f, 0), V(0.08f, 0.12f, 2.4f)).Box(Wood, V(0, 4.15f, 1.12f * s), V(2.4f, 0.4f, 0.06f)).Box(Wood, V(1.12f * s, 4.15f, 0), V(0.06f, 0.4f, 2.4f));
            }
            mb.Box(WoodDark, V(0, 3.86f, 0), V(2.6f, 0.14f, 2.6f)).Add(Prims.Prism, H("7A4A30"), V(0, 6.6f, 0), V(3.0f, 1.1f, 3.0f));
            Ladder(mb, V(0, 0, 1.75f), 180f, 4.2f, 8f);
            mb.Limb(WoodDark, V(0, 7.1f, 0), V(0, 8.7f, 0), 0.04f, 0.03f, 5).Skin(flag, V(0, 8.65f, 0), V(1.3f, 8.4f, 0.1f), V(1.05f, 8.15f, 0.05f), V(1.3f, 7.85f, 0.1f), V(0, 7.75f, 0));
            mb.Base = prev;
        }

        /// <summary>巨人の こんぼうで へしおられた木（正面に つめあと）</summary>
        public static void SnappedTree(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Tube(Trunk, P(V(0, -0.2f, 0), V(0, 0.3f, 0), V(0, 1.75f, 0), V(0.05f, 2.0f, 0)), R(0.62f, 0.46f, 0.38f, 0.3f), 9);
            for (int k = 0; k < 7; k++) mb.Limb(Linen, V(Sn(k * 51f) * 0.22f, 1.85f, Cs(k * 51f) * 0.22f), V(Sn(k * 51f) * 0.27f, 2.2f + (k * 3 % 4) * 0.13f, Cs(k * 51f) * 0.27f), 0.1f, 0.005f, 4);
            for (int k = -1; k <= 1; k++) mb.Tube(H("E9C9A0"), P(V(k * 0.17f + 0.13f, 1.65f, 0.4f), V(k * 0.17f, 1.25f, 0.44f), V(k * 0.17f - 0.13f, 0.85f, 0.42f)), R(0.006f, 0.05f, 0.005f), 5);
            mb.Tube(Trunk, P(V(0.7f, 0.5f, -0.5f), V(2.0f, 0.38f, -1.0f), V(4.2f, 0.34f, -1.9f)), R(0.36f, 0.32f, 0.2f), 8).Add(Prims.Lumpy(2), Leaf1, V(4.6f, 0.9f, -2.1f), V(2.3f, 1.8f, 2.1f)).Add(Prims.Lumpy(0), Leaf2, V(3.7f, 0.9f, -1.3f), V(1.3f, 1.1f, 1.2f));
            mb.Base = prev;
        }

        /// <summary>たいまつ（ほのおは 別に付ける。火の高さ 1.62）</summary>
        public static void TorchStand(ModelBuilder mb, Vector3 pos)
        {
            mb.Limb(WoodDark, pos + V(0, -0.1f, 0), pos + V(0, 1.5f, 0), 0.055f, 0.045f, 6).Tube(Iron, P(pos + V(0, 1.42f, 0), pos + V(0, 1.62f, 0)), R(0.05f, 0.13f), 8);
        }

        /// <summary>石の かがり火台（火の高さ 1.2）</summary>
        public static void Brazier(ModelBuilder mb, Vector3 pos, Color stone)
        {
            mb.Box(stone, pos + V(0, 0.12f, 0), V(0.9f, 0.24f, 0.9f)).Tube(stone, P(pos + V(0, 0.2f, 0), pos + V(0, 0.75f, 0), pos + V(0, 0.95f, 0), pos + V(0, 1.2f, 0), pos + V(0, 1.22f, 0)), R(0.28f, 0.18f, 0.36f, 0.52f, 0.05f), 9).Cyl(Char, pos + V(0, 1.21f, 0), V(0.86f, 0.05f, 0.86f));
        }

        // =====================================================================
        // 戦いの あと
        // =====================================================================

        public static void StuckSword(ModelBuilder mb, Vector3 pos, float yaw, float lean, float scale = 1f)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            Tilt(mb, Vector3.zero, V(lean, 0, 0));
            mb.Box(SteelDark, V(0, 0.35f, 0), V(0.08f, 0.8f, 0.02f)).Box(H("7A5230"), V(0, 0.77f, 0), V(0.28f, 0.05f, 0.05f)).Limb(Leather, V(0, 0.79f, 0), V(0, 0.98f, 0), 0.02f, 0.02f, 6);
            mb.Base = prev;
        }

        public static void LostShield(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Cyl(H("7A5230"), V(0, 0.12f, 0), V(0.62f, 0.04f, 0.62f), V(16, 0, 0)).Cyl(SteelDark, V(0, 0.145f, 0.005f), V(0.2f, 0.05f, 0.2f), V(16, 0, 0)).Box(Char, V(0.13f, 0.14f, 0.1f), V(0.03f, 0.06f, 0.4f), V(16, 30, 0));
            mb.Base = prev;
        }

        public static void LostHelmet(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            Tilt(mb, V(0, 0.08f, 0), V(0, 0, 38));
            mb.Tube(SteelDark, P(V(0, -0.05f, 0), V(0, 0.08f, 0), V(0, 0.19f, 0)), R(0.17f, 0.16f, 0.06f), 9).Box(Char, V(0, 0.02f, 0.15f), V(0.2f, 0.05f, 0.05f));
            mb.Base = prev;
        }

        /// <summary>古い戦場の はか（つみ石と さびた剣）</summary>
        public static void Cairn(ModelBuilder mb, Vector3 pos, float yaw)
        {
            for (int k = 0; k < 7; k++) mb.Add(Prims.Rock(k), k % 2 == 0 ? Stone : StoneDark, pos + V(Sn(k * 60f) * (k == 6 ? 0f : 0.38f), k == 6 ? 0.36f : 0.12f, Cs(k * 60f) * (k == 6 ? 0f : 0.38f)), V(0.5f, 0.36f, 0.42f), V(0, k * 60f, 0));
            StuckSword(mb, pos + V(0, 0.42f, 0), yaw, 6f);
        }

        public static void CharredTree(ModelBuilder mb, Vector3 pos, float yaw, float scale)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Tube(Char, P(V(0, -0.2f, 0), V(0.05f, 1.2f, 0), V(-0.12f, 2.4f, 0.1f), V(0.12f, 3.7f, 0.05f)), R(0.32f, 0.22f, 0.15f, 0.01f), 7);
            for (int k = 0; k < 4; k++)
            {
                Vector3 a = V(0, 1.4f + k * 0.42f, 0), b = a + V(Sn(k * 100f) * 0.8f, 0.35f, Cs(k * 100f) * 0.8f);
                mb.Tube(Char, P(a, b, b + V(Sn(k * 100f) * 0.25f, 0.55f, Cs(k * 100f) * 0.25f)), R(0.09f, 0.06f, 0.004f), 5);
            }
            mb.Base = prev;
        }

        /// <summary>こげた地面。中心に まだ熱い ひびが のこる</summary>
        public static void ScorchMark(ModelBuilder mb, Vector3 pos, float yaw, float size, bool hot)
        {
            Begin(mb, pos, yaw, size, out var prev);
            mb.Add(Prims.Lumpy(3), Char, Vector3.zero, V(2.2f, 0.09f, 1.7f)).Add(Prims.Lumpy(1), Char, V(0.9f, 0, 0.5f), V(1.2f, 0.07f, 0.9f));
            if (hot) for (int k = 0; k < 4; k++) mb.Glow(Prims.Cube, H("FF6A1F"), V(Sn(k * 90f + 15f) * 0.34f, 0.042f, Cs(k * 90f + 15f) * 0.26f), V(0.05f, 0.02f, 0.5f), V(0, k * 90f + 30f, 0));
            mb.Base = prev;
        }

        /// <summary>竜が ためこんだ 宝の山</summary>
        public static void TreasureHoard(ModelBuilder mb, Vector3 pos, float yaw, float scale)
        {
            Begin(mb, pos, yaw, scale, out var prev);
            mb.Add(Prims.Lumpy(2), Gold, V(0, 0, 0), V(3.0f, 1.3f, 2.4f)).Add(Prims.Lumpy(5), Gold, V(1.3f, 0, 0.6f), V(1.7f, 0.7f, 1.5f));
            for (int k = 0; k < 16; k++)
            {
                float a = k * 67f, r = 0.5f + (k * 5 % 9) * 0.17f;
                mb.Cyl(H("F2CF5B"), V(Sn(a) * r, Mathf.Max(0.05f, 0.62f - r * 0.32f), Cs(a) * r * 0.85f), V(0.2f, 0.03f, 0.2f), V(20 + k * 13 % 50, a, 0));
            }
            mb.Gem(H("E0447A"), V(0.35f, 0.66f, 0.45f), S(0.26f), V(20, 0, 10), true).Gem(H("4FB8FF"), V(-0.7f, 0.5f, 0.5f), S(0.22f), V(0, 30, 20), true).Gem(H("5FE08A"), V(1.4f, 0.4f, 0.95f), S(0.2f), V(0, 0, 30), true);
            mb.Tube(H("F2CF5B"), P(V(-0.1f, 0.66f, 0.1f), V(-0.1f, 0.84f, 0.1f)), R(0.2f, 0.23f), 9); // かんむり
            for (int k = 0; k < 6; k++) mb.Limb(H("F2CF5B"), V(-0.1f + Sn(k * 60f) * 0.21f, 0.82f, 0.1f + Cs(k * 60f) * 0.21f), V(-0.1f + Sn(k * 60f) * 0.25f, 1.04f, 0.1f + Cs(k * 60f) * 0.25f), 0.05f, 0.005f, 4);
            StuckSword(mb, V(-1.0f, 0.3f, -0.1f), 30f, -24f, 1.1f);
            mb.Base = prev;
        }

        /// <summary>ゴブリンの かくれが：皮のテントと、村から ぬすんだ荷物</summary>
        public static void GoblinCamp(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            var here = mb.Base;
            Color hide = H("7A5A3C");
            for (int k = 0; k < 6; k++)
            {
                float a = k * 60f + 30f;
                Vector3 p = V(Sn(a) * 1.25f, 0, Cs(a) * 1.25f), q = V(Sn(a + 60f) * 1.25f, 0, Cs(a + 60f) * 1.25f), t = V(0, 1.9f, 0);
                mb.Limb(WoodDark, p, t + (t - p) * 0.14f, 0.035f, 0.025f, 5);
                if (k != 5) mb.Skin(k % 2 == 0 ? hide : hide * 0.86f, t, p, q); // 1 面だけ あけて入口に
            }
            mb.Base = here;
            Crate(mb, V(1.9f, 0, 0.5f), 20f, 0.9f);
            Sack(mb, V(1.7f, 0, 1.3f), 30f);
            Sack(mb, V(2.4f, 0, 1.2f), 80f, 0.85f);
            Barrel(mb, V(-1.8f, 0, 1.0f), 35f, true);
            Campfire(mb, V(0, 0, 2.6f));
            SkullTotem(mb, V(-1.9f, 0, -0.6f), 15f, 0.62f);
            mb.Base = prev;
        }

        // =====================================================================
        // 遺跡・学者のキャンプ
        // =====================================================================

        /// <summary>眠っている 石のゴーレム像。figure=false なら 台座だけ（にげだした あと）</summary>
        public static void GolemStatue(ModelBuilder mb, Vector3 pos, float yaw, bool figure)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(StoneDark, V(0, 0.2f, 0), V(1.9f, 0.4f, 1.6f)).Box(Stone, V(0, 0.45f, 0), V(1.65f, 0.14f, 1.35f));
            if (figure)
            {
                mb.Box(Stone, V(0, 1.5f, 0), V(1.0f, 1.0f, 0.62f)).Box(StoneDark, V(0, 0.98f, 0), V(0.78f, 0.3f, 0.5f)).Box(Stone, V(0, 2.24f, 0.08f), V(0.56f, 0.46f, 0.5f)).Box(Char, V(0, 2.27f, 0.335f), V(0.36f, 0.07f, 0.02f));
                for (int s = -1; s <= 1; s += 2)
                    mb.Box(StoneDark, V(0.68f * s, 1.78f, 0), V(0.42f, 0.42f, 0.46f)).Box(Stone, V(0.72f * s, 1.25f, 0.06f), V(0.32f, 0.72f, 0.36f)).Box(StoneDark, V(0.72f * s, 0.84f, 0.1f), V(0.4f, 0.3f, 0.42f)).Box(Stone, V(0.27f * s, 0.7f, 0), V(0.34f, 0.42f, 0.44f));
                mb.Add(Prims.Lumpy(2), Moss, V(-0.3f, 2.02f, 0), V(0.75f, 0.16f, 0.6f)).Add(Prims.Lumpy(4), Moss, V(0.62f, 2.0f, 0.02f), V(0.45f, 0.12f, 0.46f)).Add(Prims.Lumpy(1), Moss, V(0.05f, 2.48f, 0.05f), V(0.5f, 0.1f, 0.44f));
            }
            else // 足あとの形に へこんだ台座と、くだけた石
            {
                for (int s = -1; s <= 1; s += 2) mb.Box(Char, V(0.27f * s, 0.525f, 0), V(0.36f, 0.012f, 0.46f)).Add(Prims.Rock(s + 2), Stone, V(0.9f * s, 0.12f, 1.0f - 0.2f * s), V(0.5f, 0.34f, 0.42f));
                mb.Limb(Char, V(-0.6f, 0.525f, 0.6f), V(0.5f, 0.525f, -0.5f), 0.012f, 0.012f, 4).Limb(Char, V(0.1f, 0.525f, 0.05f), V(0.75f, 0.525f, 0.45f), 0.012f, 0.008f, 4);
            }
            mb.Base = prev;
        }

        /// <summary>遺跡の入口に立つ 石のアーチ</summary>
        public static void RuinArch(ModelBuilder mb, Vector3 pos, float yaw, float width, Color stone, Color dark)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            for (int s = -1; s <= 1; s += 2)
            {
                mb.Box(dark, V(width * 0.5f * s, 0.25f, 0), V(1.2f, 0.6f, 1.2f)).Box(stone, V(width * 0.5f * s, 2.0f, 0), V(0.86f, 3.1f, 0.86f)).Box(dark, V(width * 0.5f * s, 3.6f, 0), V(1.1f, 0.3f, 1.1f));
                mb.Box(stone, V(width * 0.27f * s, 4.0f, 0), V(width * 0.62f, 0.6f, 0.8f), V(0, 0, s < 0 ? 0 : -3)).Add(Prims.Lumpy(s + 3), Moss, V(width * 0.3f * s, 4.33f, 0), V(width * 0.42f, 0.22f, 0.86f));
            }
            mb.Base = prev;
        }

        /// <summary>発掘の現場：なわばりした穴と、のぞきかけた 石の顔</summary>
        public static void DigSite(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Soil, V(0, 0.03f, 0), V(2.6f, 0.06f, 2.2f));
            mb.Box(Stone, V(0, 0.18f, 0), V(0.95f, 0.7f, 0.8f), V(-28, 18, 6)).Box(Char, V(-0.06f, 0.36f, 0.36f), V(0.6f, 0.11f, 0.06f), V(-28, 18, 6));
            Vector3[] c = { V(-1.4f, 0, -1.2f), V(1.4f, 0, -1.2f), V(1.4f, 0, 1.2f), V(-1.4f, 0, 1.2f) };
            for (int k = 0; k < 4; k++) mb.Limb(Wood, c[k], c[k] + V(0, 0.62f, 0), 0.035f, 0.03f, 5).Limb(Linen, c[k] + V(0, 0.55f, 0), c[(k + 1) % 4] + V(0, 0.55f, 0), 0.012f, 0.012f, 4);
            mb.Add(Prims.Lumpy(2), Soil, V(2.0f, 0.1f, -0.4f), V(1.2f, 0.7f, 1.0f)).Limb(Wood, V(2.0f, 0.3f, -0.4f), V(2.25f, 1.35f, -0.55f), 0.022f, 0.022f, 5).Box(SteelDark, V(1.98f, 0.32f, -0.4f), V(0.22f, 0.3f, 0.03f), V(8, 0, -12));
            mb.Base = prev;
        }

        /// <summary>学者の つくえ：本と 地図と ランタン</summary>
        public static void ScholarDesk(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Wood, V(0, 0.74f, 0), V(1.5f, 0.06f, 0.75f));
            for (int s = -1; s <= 1; s += 2) for (int t = -1; t <= 1; t += 2) mb.Box(WoodDark, V(0.68f * s, 0.36f, 0.3f * t), V(0.07f, 0.72f, 0.07f));
            Color[] cs = { Red, Cobalt, Moss, H("7A4A5E") };
            for (int k = 0; k < 4; k++) mb.Box(cs[k], V(-0.52f, 0.8f + k * 0.065f, -0.05f), V(0.34f, 0.055f, 0.26f), V(0, k * 17 - 20, 0));
            mb.Box(H("F6EFD9"), V(0.12f, 0.778f, 0.05f), V(0.62f, 0.012f, 0.46f), V(0, 8, 0)).Limb(H("F6EFD9"), V(0.42f, 0.8f, 0.3f), V(0.7f, 0.8f, 0.12f), 0.03f, 0.03f, 7);
            mb.Box(Red, V(0.02f, 0.788f, 0.1f), V(0.16f, 0.008f, 0.03f), V(0, 45, 0)).Box(Red, V(0.02f, 0.788f, 0.1f), V(0.16f, 0.008f, 0.03f), V(0, -45, 0));
            mb.Box(Iron, V(0.55f, 0.79f, -0.2f), V(0.15f, 0.03f, 0.15f)).Glow(Prims.Cube, H("FFC861"), V(0.55f, 0.89f, -0.2f), V(0.1f, 0.16f, 0.1f)).Box(Iron, V(0.55f, 0.985f, -0.2f), V(0.15f, 0.03f, 0.15f));
            mb.Base = prev;
        }

        /// <summary>太陽の円ばんを かかげる 石像（太陽の神殿）</summary>
        public static void SunStatue(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(SunStoneDark, V(0, 0.3f, 0), V(1.3f, 0.6f, 1.3f));
            mb.Tube(SunStone, P(V(0, 0.6f, 0), V(0, 1.4f, 0), V(0, 2.05f, 0), V(0, 2.4f, 0), V(0, 2.52f, 0)), R(0.5f, 0.36f, 0.3f, 0.3f, 0.12f), 9).Soft(SunStone, V(0, 2.75f, 0), V(0.42f, 0.5f, 0.42f)).Box(SunStoneDark, V(0, 2.92f, 0), V(0.5f, 0.12f, 0.5f));
            for (int s = -1; s <= 1; s += 2) mb.Tube(SunStone, P(V(0.28f * s, 2.35f, 0), V(0.62f * s, 2.62f, 0.12f), V(0.42f * s, 3.3f, 0.1f)), R(0.14f, 0.11f, 0.09f), 7);
            mb.Cyl(H("E8B23C"), V(0, 3.62f, 0.1f), V(1.05f, 0.12f, 1.05f), V(90, 0, 0));
            for (int k = 0; k < 8; k++) mb.Limb(H("E8B23C"), V(Sn(k * 45f) * 0.5f, 3.62f + Cs(k * 45f) * 0.5f, 0.1f), V(Sn(k * 45f) * 0.82f, 3.62f + Cs(k * 45f) * 0.82f, 0.1f), 0.09f, 0.008f, 5);
            mb.Base = prev;
        }

        // =====================================================================
        // 物語の石碑・道しるべ・地図
        // =====================================================================

        /// <summary>
        /// ほこらの石碑。うきぼりで 物語の あらすじを見せる。
        /// 0:星のクリスタルと村 1:よるの王と 勇者 2:ほこらに ねむる剣 3:竜 4:（クリア後）あなたの すがた -1:まだ何もない石
        /// </summary>
        public static void StoryTablet(ModelBuilder mb, Vector3 pos, float yaw, int motif)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            Color relief = H("C7C3B4"), night = H("3A3F6E"), cyan = H("8FF3FF"), glowGold = H("FFD45A");
            mb.Box(StoneDark, V(0, 0.14f, 0), V(1.9f, 0.28f, 0.7f)).Box(Stone, V(0, 1.25f, 0), V(1.56f, 2.0f, 0.24f)).Cyl(Stone, V(0, 2.25f, 0), V(1.56f, 0.24f, 0.8f), V(90, 0, 0));
            const float z = 0.13f;
            mb.Box(motif == 1 ? night : StoneDark, V(0, 1.28f, z - 0.01f), V(1.28f, 1.62f, 0.03f)); // うきぼりの地
            switch (motif)
            {
                case 0: // 村を てらす クリスタル
                    mb.Gem(cyan, V(0, 1.72f, z + 0.03f), V(0.3f, 0.6f, 0.08f), default, true);
                    for (int k = 0; k < 8; k++) mb.Box(relief, V(Sn(k * 45f) * 0.42f, 1.72f + Cs(k * 45f) * 0.42f, z + 0.01f), V(0.035f, 0.17f, 0.03f), V(0, 0, -k * 45f));
                    for (int k = -1; k <= 1; k++) mb.Box(relief, V(k * 0.4f, 0.75f, z + 0.02f), V(0.3f, 0.26f, 0.05f)).Add(Prims.Prism, Red, V(k * 0.4f, 0.98f, z + 0.02f), V(0.4f, 0.2f, 0.06f));
                    break;
                case 1: // よるの王と、剣を かかげる 勇者
                    mb.Tube(H("14183A"), P(V(0.28f, 0.55f, z), V(0.26f, 1.0f, z), V(0.24f, 1.5f, z), V(0.24f, 1.72f, z)), R(0.3f, 0.22f, 0.2f, 0.06f), 7).Soft(H("14183A"), V(0.24f, 1.8f, z + 0.02f), V(0.24f, 0.28f, 0.1f));
                    for (int k = -1; k <= 1; k++) mb.Limb(H("C7CEE6"), V(0.24f + k * 0.08f, 1.9f, z + 0.03f), V(0.24f + k * 0.15f, 2.08f, z + 0.03f), 0.03f, 0.003f, 4);
                    Crescent(mb, H("DDE2F2"), V(-0.36f, 1.84f, z + 0.02f), 0.13f, 0.045f, false);
                    ReliefHero(mb, V(-0.3f, 0.55f, z), relief, glowGold, 0.8f);
                    break;
                case 2: // 台座に ねむる剣
                    mb.Add(Prims.Rock(2), relief, V(0, 0.72f, z + 0.02f), V(0.8f, 0.5f, 0.14f)).Box(Steel, V(0, 1.12f, z + 0.03f), V(0.08f, 0.62f, 0.03f)).Box(Gold, V(0, 1.42f, z + 0.035f), V(0.34f, 0.06f, 0.04f)).Box(Leather, V(0, 1.54f, z + 0.035f), V(0.05f, 0.2f, 0.035f));
                    for (int k = -2; k <= 2; k++) mb.Glow(Prims.Cube, cyan, V(Sn(k * 32f) * 0.44f, 1.3f + Cs(k * 32f) * 0.62f, z + 0.015f), V(0.035f, 0.2f, 0.02f), V(0, 0, -k * 32f));
                    break;
                case 3: // クリスタルを うばう 竜
                    mb.Tube(H("A33226"), P(V(0.35f, 0.62f, z), V(0.1f, 0.85f, z), V(-0.02f, 1.2f, z), V(-0.18f, 1.48f, z), V(-0.4f, 1.5f, z)), R(0.03f, 0.2f, 0.17f, 0.09f, 0.07f), 7);
                    for (int s = -1; s <= 1; s += 2) mb.Skin(H("A33226"), V(0.02f, 1.15f, z + 0.04f), V(0.02f + 0.3f * s, 1.82f, z + 0.04f), V(0.02f + 0.56f * s, 1.5f, z + 0.04f), V(0.02f + 0.42f * s, 1.32f, z + 0.04f), V(0.02f + 0.5f * s, 1.08f, z + 0.04f));
                    mb.Gem(cyan, V(-0.42f, 0.95f, z + 0.03f), V(0.17f, 0.34f, 0.07f), default, true);
                    break;
                case 4: // 新しく ほられた あなたの すがた
                    ReliefHero(mb, V(0, 0.55f, z), relief, glowGold, 1.15f);
                    for (int k = -3; k <= 3; k++) mb.Glow(Prims.Cube, glowGold, V(Sn(k * 30f) * 0.52f, 1.32f + Cs(k * 30f) * 0.62f, z + 0.01f), V(0.03f, 0.14f, 0.02f), V(0, 0, -k * 30f));
                    break;
            }
            mb.Base = prev;
        }

        static void ReliefHero(ModelBuilder mb, Vector3 p, Color c, Color blade, float s)
        {
            mb.Tube(c, P(p + V(0, 0.02f, 0) * s, p + V(0, 0.3f, 0) * s, p + V(0, 0.62f, 0) * s, p + V(0, 0.7f, 0) * s), R(0.15f * s, 0.11f * s, 0.12f * s, 0.05f * s), 7).Soft(c, p + V(0, 0.8f, 0.02f) * s, V(0.19f, 0.21f, 0.1f) * s);
            mb.Limb(c, p + V(0.08f, 0.6f, 0.03f) * s, p + V(0.2f, 0.86f, 0.03f) * s, 0.04f * s, 0.03f * s, 5).Glow(Prims.Cube, blade, p + V(0.235f, 1.08f, 0.03f) * s, V(0.04f, 0.42f, 0.03f) * s, V(0, 0, -8));
            mb.Cyl(Gold, p + V(-0.16f, 0.45f, 0.05f) * s, V(0.22f, 0.05f, 0.22f) * s, V(90, 0, 0));
            mb.Skin(Red, p + V(0, 0.64f, -0.01f) * s, p + V(-0.24f, 0.12f, -0.01f) * s, p + V(0.2f, 0.1f, -0.01f) * s);
        }

        /// <summary>矢じるしの 案内板（柱から yaw の方向へ のびる）。pos は柱の位置＋高さ</summary>
        public static void ArrowBoard(ModelBuilder mb, Vector3 pos, float yaw, Color mark)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(Wood, V(0, 0, 0.62f), V(0.06f, 0.34f, 1.24f)).Box(mark, V(0, 0, 0.13f), V(0.075f, 0.35f, 0.12f));
            for (int s = -1; s <= 1; s += 2) mb.Skin(Wood, V(0.03f * s, 0.25f, 1.24f), V(0.03f * s, -0.25f, 1.24f), V(0.03f * s, 0, 1.52f));
            mb.Skin(WoodDark, V(-0.03f, 0.25f, 1.24f), V(0.03f, 0.25f, 1.24f), V(0.03f, 0, 1.52f), V(-0.03f, 0, 1.52f)).Skin(WoodDark, V(-0.03f, -0.25f, 1.24f), V(0.03f, -0.25f, 1.24f), V(0.03f, 0, 1.52f), V(-0.03f, 0, 1.52f));
            mb.Base = prev;
        }

        public static void ArrowPost(ModelBuilder mb, Vector3 pos, float height)
        {
            mb.Box(WoodDark, pos + V(0, height * 0.5f, 0), V(0.14f, height, 0.14f)).Cone(WoodDark, pos + V(0, height + 0.08f, 0), V(0.24f, 0.18f, 0.24f));
            for (int k = 0; k < 5; k++) mb.Add(Prims.Rock(k), Stone, pos + V(Sn(k * 72f) * 0.22f, 0.05f, Cs(k * 72f) * 0.22f), V(0.28f, 0.22f, 0.24f), V(0, k * 72f, 0));
        }

        /// <summary>「きけん」の 三角の立てふだ</summary>
        public static void DangerSign(ModelBuilder mb, Vector3 pos, float yaw)
        {
            Begin(mb, pos, yaw, 1f, out var prev);
            mb.Box(WoodDark, V(0, 0.7f, -0.04f), V(0.1f, 1.5f, 0.07f)).Box(WoodDark, V(0, 0.82f, 0), V(0.92f, 0.3f, 0.05f));
            Vector3 a = V(-0.52f, 1.12f, 0), b = V(0.52f, 1.12f, 0), c = V(0, 2.02f, 0);
            mb.Skin(Red, a, b, c).Skin(H("FFD84A"), V(-0.36f, 1.21f, 0.012f), V(0.36f, 1.21f, 0.012f), V(0, 1.84f, 0.012f)).Skin(H("FFD84A"), V(-0.36f, 1.21f, -0.012f), V(0.36f, 1.21f, -0.012f), V(0, 1.84f, -0.012f));
            mb.Limb(Black, V(0, 1.4f, 0.02f), V(0, 1.65f, 0.02f), 0.025f, 0.045f, 6).Soft(Black, V(0, 1.3f, 0.02f), S(0.075f));
            mb.Base = prev;
        }

        /// <summary>道ばたの 星の石（宝石は 光らせるために 別メッシュ）</summary>
        public static void GuideStone(ModelBuilder mb, ModelBuilder gems, Vector3 pos, int seed)
        {
            mb.Add(Prims.Rock(seed), Stone, pos + V(0, 0.08f, 0), V(0.5f, 0.42f, 0.46f), V(0, seed * 53f, 0));
            gems.Gem(White, pos + V(0, 0.4f, 0), V(0.17f, 0.3f, 0.17f), V(0, seed * 30f, 0));
        }

        /// <summary>
        /// 村の 大きな地図（板の中心が原点。x=東, y=北。1m = MapScale）。
        /// </summary>
        public const float MapScale = 0.0088f;

        public static GameObject MapBoard()
        {
            var root = new GameObject("MapBoard");
            var m = new ModelBuilder();
            for (int s = -1; s <= 1; s += 2) m.Box(WoodDark, V(1.22f * s, 1.25f, 0.06f), V(0.14f, 2.7f, 0.14f));
            m.Add(Prims.Prism, H("8C5A2E"), V(0, 2.76f, 0.02f), V(0.9f, 0.34f, 2.9f), V(0, 90, 0));
            m.Box(WoodDark, V(0, 1.55f, 0.04f), V(2.44f, 2.12f, 0.06f)).Box(H("EBDDB8"), V(0, 1.55f, 0.0f), V(2.24f, 1.94f, 0.04f));
            var o = V(0, 1.55f, -0.022f);
            Vector3 At(float x, float z) => o + V(x * MapScale, z * MapScale, 0);
            void Road(float ax, float az, float bx, float bz)
            {
                Vector3 a = At(ax, az), b = At(bx, bz), d = b - a;
                m.Box(H("B08A5A"), (a + b) * 0.5f + V(0, 0, -0.012f), V(d.magnitude + 0.03f, 0.03f, 0.006f), V(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            }
            m.Cyl(H("8FBF62"), o, V(1.9f, 0.014f, 1.9f), V(90, 0, 0)); // 平原
            for (int k = 0; k < 26; k++) // まわりの山
            {
                float a = k * 360f / 26f;
                m.Cone(k % 2 == 0 ? RockGray : StoneDark, o + V(Sn(a) * 0.95f, Cs(a) * 0.95f - 0.01f, -0.02f), V(0.2f, 0.17f, 0.03f));
            }
            Road(0, 20, 5, 42); Road(5, 42, 4, 47); Road(4, 47, 0, 62); Road(0, -20, 0, -36); Road(22, 0, 76, 14); Road(-22, 0, -74, 6); Road(4, 47, 47, 63); Road(4, 47, -47, 63); Road(0, -29, -24, -29); Road(0, -29, 26, -31);
            // 村
            for (int k = 0; k < 3; k++) m.Box(White, At(-9 + k * 9, k == 1 ? 6 : -4) + V(0, 0, -0.02f), V(0.075f, 0.055f, 0.03f)).Add(Prims.Prism, Red, At(-9 + k * 9, k == 1 ? 6 : -4) + V(0, 0.045f, -0.02f), V(0.1f, 0.045f, 0.034f));
            // ほこら
            m.Glow(Prims.Gem, PlaceColor(Place.Shrine), At(0, -43) + V(0, 0, -0.02f), V(0.055f, 0.12f, 0.03f));
            // 草原の もふもふ
            for (int s = -1; s <= 1; s += 2) m.Soft(White, At(36 * s, -31) + V(0, 0, -0.012f), V(0.11f, 0.09f, 0.04f)).Soft(PlaceColor(Place.Field), At(36 * s, -31) + V(-0.03f, 0.055f, -0.014f), V(0.026f, 0.06f, 0.02f)).Soft(PlaceColor(Place.Field), At(36 * s, -31) + V(0.03f, 0.055f, -0.014f), V(0.026f, 0.06f, 0.02f));
            // 森・遺跡・竜・月・太陽
            for (int k = 0; k < 4; k++) m.Cone(PlaceColor(Place.Forest) * 0.8f, At(69 + k * 7, 13 + (k % 2) * 9) + V(0, 0, -0.02f), V(0.1f, 0.15f, 0.03f));
            for (int k = 0; k < 3; k++) m.Box(PlaceColor(Place.Ruins), At(-86 + k * 8, 5) + V(0, k == 1 ? -0.015f : 0.01f, -0.02f), V(0.035f, k == 1 ? 0.07f : 0.12f, 0.03f));
            m.Box(PlaceColor(Place.Ruins), At(-82, 5) + V(0, 0.08f, -0.02f), V(0.13f, 0.025f, 0.032f));
            var l = At(0, 80);
            m.Soft(PlaceColor(Place.Lair), l + V(0, 0, -0.02f), V(0.11f, 0.13f, 0.05f)).Soft(PlaceColor(Place.Lair), l + V(0, -0.055f, -0.024f), V(0.07f, 0.07f, 0.05f));
            for (int s = -1; s <= 1; s += 2) m.Limb(Bone, l + V(0.035f * s, 0.045f, -0.02f), l + V(0.075f * s, 0.12f, -0.02f), 0.016f, 0.002f, 5).Soft(H("FFE27A"), l + V(0.026f * s, 0.01f, -0.046f), V(0.022f, 0.016f, 0.01f));
            var c = At(58, 68);
            Crescent(m, PlaceColor(Place.Moon), c + V(0, 0, -0.02f), 0.062f, 0.024f, true);
            var u = At(-58, 68);
            m.Glow(Prims.Cylinder, PlaceColor(Place.Sun), u + V(0, 0, -0.02f), V(0.1f, 0.02f, 0.1f), V(90, 0, 0));
            for (int k = 0; k < 8; k++) m.Limb(PlaceColor(Place.Sun), u + V(Sn(k * 45f) * 0.055f, Cs(k * 45f) * 0.055f, -0.02f), u + V(Sn(k * 45f) * 0.09f, Cs(k * 45f) * 0.09f, -0.02f), 0.012f, 0.002f, 4);
            m.Build("Board", root.transform);
            return root;
        }

        /// <summary>地図の上で「つぎの もくてき」を指す 金のピン</summary>
        public static GameObject MapPin(Color c)
        {
            var m = new ModelBuilder();
            m.Tube(c, P(V(0, 0, 0), V(0, 0.06f, -0.02f), V(0, 0.1f, -0.03f)), R(0.003f, 0.028f, 0.036f), 8, true).Glow(Prims.SmoothLow, White, V(0, 0.095f, -0.055f), S(0.03f));
            return m.Build("MapPin");
        }
    }

    /// <summary>物語に出てくる場所</summary>
    public enum Place { None, Village, Shrine, Field, Forest, Ruins, Outpost, Lair, Moon, Sun }
}
