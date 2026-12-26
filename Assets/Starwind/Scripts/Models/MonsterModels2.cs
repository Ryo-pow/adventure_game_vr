using UnityEngine;

namespace StarwindVR
{
    /// <summary>追加モンスターのモデル（可愛い・弱そう・強そう）。</summary>
    public static partial class ModelFactory
    {
        static float Sn(float deg) => Mathf.Sin(deg * Mathf.Deg2Rad);
        static float Cs(float deg) => Mathf.Cos(deg * Mathf.Deg2Rad);

        // =====================================================================
        // かわいい
        // =====================================================================

        /// <summary>もこひつじ：いつも ねむそうな ひつじ</summary>
        static GameObject Sheep()
        {
            var root = new GameObject("Sheep");
            var rig = root.AddComponent<CreatureRig>();
            Color wool = H("FFF9F0"), wool2 = H("F1E6F5"), face = H("6B5566"), horn = H("E8C68A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(wool, V(0, 0.42f, -0.04f), V(0.62f, 0.52f, 0.7f));
            for (int k = 0; k < 14; k++) // もこもこ
            {
                float a = k * 137.5f, y = 1f - (k + 0.5f) / 14f * 1.6f, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                m.Soft(k % 3 == 0 ? wool2 : wool, V(Sn(a) * r * 0.27f, 0.43f + y * 0.21f, -0.04f + Cs(a) * r * 0.3f), S(0.27f));
            }
            m.Soft(wool, V(0, 0.47f, -0.42f), S(0.17f));
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 0.5f, 0.3f));
            var h = new ModelBuilder();
            h.Soft(face, V(0, 0, 0.06f), V(0.32f, 0.32f, 0.28f));
            h.Soft(H("8A7082"), V(0, -0.07f, 0.15f), V(0.2f, 0.14f, 0.13f));
            h.Soft(H("FF9FB0"), V(0, -0.045f, 0.213f), V(0.05f, 0.032f, 0.03f));
            Blush(h, V(0, -0.03f, 0.155f), 0.115f, 0.07f);
            for (int k = 0; k < 5; k++) h.Soft(wool, V((k - 2) * 0.075f, 0.16f - Mathf.Abs(k - 2) * 0.02f, 0.05f), S(0.14f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Limb(face, V(0.13f * s, 0.05f, 0.02f), V(0.29f * s, 0.0f, 0.0f), 0.045f, 0.03f);
                h.Tube(horn, P(V(0.12f * s, 0.15f, -0.02f), V(0.22f * s, 0.2f, -0.05f), V(0.27f * s, 0.11f, -0.02f), V(0.21f * s, 0.06f, 0.04f)), R(0.045f, 0.045f, 0.035f, 0.012f), 8);
            }
            Mesh(h, "HeadMesh", head);
            // とろんとした目（上まぶたつき）
            rig.eyes = CuteEyes(head, V(0, 0.025f, 0.185f), 0.08f, 0.07f, H("C9A25A"));
            var lid = new ModelBuilder();
            for (int s = -1; s <= 1; s += 2) lid.Soft(H("7C6476"), V(0.08f * s, 0.06f, 0.186f), V(0.095f, 0.04f, 0.055f), V(0, 16 * s, -16 * s));
            Mesh(lid, "Lids", head);

            rig.legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                rig.legs[i] = Piv("Leg" + i, root.transform, V(i % 2 == 0 ? -0.15f : 0.15f, 0.22f, i < 2 ? 0.14f : -0.2f));
                var l = new ModelBuilder();
                l.Limb(face, V(0, 0.05f, 0), V(0, -0.17f, 0), 0.05f, 0.045f).Soft(H("4A3A46"), V(0, -0.19f, 0.01f), V(0.11f, 0.07f, 0.12f));
                Mesh(l, "LegMesh" + i, rig.legs[i]);
            }
            rig.body = body; rig.head = head; rig.bobAmp = 0.012f; rig.bobSpeed = 2.5f; rig.hop = 0.08f;
            rig.Init();
            return root;
        }

        /// <summary>ゆきペン：マフラーを まいた 子ペンギン</summary>
        static GameObject Penguin()
        {
            var root = new GameObject("Penguin");
            var rig = root.AddComponent<CreatureRig>();
            Color navy = H("4A6FA5"), white = H("FDFBF5"), orange = H("FFA63D"), red = H("E8505B");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(navy, V(0, 0.32f, 0), V(0.5f, 0.6f, 0.48f));
            m.Soft(white, V(0, 0.245f, 0.085f), V(0.38f, 0.42f, 0.4f));
            m.Soft(navy, V(0, 0.58f, 0), V(0.47f, 0.42f, 0.44f));
            for (int s = -1; s <= 1; s += 2)
            {
                m.Soft(white, V(0.085f * s, 0.565f, 0.125f), V(0.21f, 0.25f, 0.25f));
                m.Soft(orange, V(0.11f * s, 0.03f, 0.1f), V(0.16f, 0.07f, 0.24f));
            }
            m.Soft(orange, V(0, 0.525f, 0.245f), V(0.12f, 0.055f, 0.12f));
            Blush(m, V(0, 0.51f, 0.205f), 0.15f, 0.075f);
            m.Tube(red, P(V(0, 0.44f, 0), V(0, 0.38f, 0)), R(0.25f, 0.25f), 16);
            m.Tube(red, P(V(0.12f, 0.4f, 0.24f), V(0.15f, 0.28f, 0.29f), V(0.15f, 0.16f, 0.3f)), R(0.045f, 0.045f, 0.055f), 8);
            for (int k = 0; k < 2; k++) m.Soft(white, V(0.15f, 0.24f - k * 0.06f, 0.295f), V(0.118f, 0.022f, 0.118f));
            m.Limb(navy, V(0, 0.77f, 0), V(0.02f, 0.88f, -0.05f), 0.035f, 0.005f, 6).Limb(navy, V(-0.02f, 0.77f, 0), V(-0.05f, 0.85f, -0.04f), 0.03f, 0.005f, 6);
            Mesh(m, "BodyMesh", body);
            rig.eyes = CuteEyes(body, V(0, 0.585f, 0.252f), 0.09f, 0.08f, H("3E7BC0"));

            Transform Flip(string n, float s)
            {
                var w = Piv(n, body, V(0.23f * s, 0.4f, 0));
                var wm = new ModelBuilder();
                wm.Soft(navy, V(0.05f * s, -0.09f, 0), V(0.08f, 0.27f, 0.17f), V(0, 0, 26 * s));
                Mesh(wm, n + "Mesh", w);
                return w;
            }
            rig.body = body; rig.leftWing = Flip("WingL", -1); rig.rightWing = Flip("WingR", 1);
            rig.flapAngle = 16f; rig.flapSpeed = 7f; rig.bobAmp = 0.012f; rig.bobSpeed = 6f; rig.hop = 0.1f;
            rig.Init();
            return root;
        }

        /// <summary>ほしくらげ：ふわふわ ただよう 星もようの くらげ</summary>
        static GameObject StarJelly()
        {
            var root = new GameObject("StarJelly");
            var rig = root.AddComponent<CreatureRig>();
            Color skin = H("B9A6F5"), light = H("DCD0FF"), pink = H("FFB3D9"), star = H("FFE27A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(skin, V(0, 0.6f, 0), V(0.66f, 0.56f, 0.64f));
            m.Soft(light, V(0, 0.44f, 0), V(0.6f, 0.2f, 0.58f));
            for (int k = 0; k < 9; k++) m.Soft(pink, V(Sn(k * 40f) * 0.28f, 0.44f, Cs(k * 40f) * 0.27f), S(0.15f));
            for (int k = 0; k < 6; k++) // ゆれる足
            {
                float x = Sn(k * 60f + 30f) * 0.16f, z = Cs(k * 60f + 30f) * 0.16f, w = k % 2 == 0 ? 0.05f : -0.05f;
                m.Tube(k % 2 == 0 ? light : pink, P(V(x, 0.42f, z), V(x * 1.3f + w, 0.28f, z * 1.3f), V(x * 1.3f - w, 0.14f, z * 1.35f), V(x * 1.5f + w, 0.02f, z * 1.5f)), R(0.05f, 0.042f, 0.032f, 0.012f), 7);
            }
            for (int k = 0; k < 5; k++) // 星もよう
            {
                float a = k * 72f + 36f;
                m.Glow(Prims.Gem, star, V(Sn(a) * 0.24f, 0.8f, Cs(a) * 0.235f), V(0.09f, 0.09f, 0.09f), V(40, a, 0));
            }
            m.Glow(Prims.Gem, star, V(0, 0.98f, 0), V(0.13f, 0.17f, 0.13f));
            Blush(m, V(0, 0.525f, 0.285f), 0.175f, 0.085f);
            m.Soft(H("8A5AA8"), V(0, 0.535f, 0.318f), V(0.045f, 0.035f, 0.02f));
            Mesh(m, "BodyMesh", body);
            rig.eyes = CuteEyes(body, V(0, 0.6f, 0.3f), 0.115f, 0.09f, H("7A5AD0"));
            rig.body = body; rig.bobAmp = 0.06f; rig.bobSpeed = 2.6f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // よわそう
        // =====================================================================

        /// <summary>どんぐりん：小枝を かまえて つよがる どんぐり</summary>
        static GameObject Acorn()
        {
            var root = new GameObject("Acorn");
            var rig = root.AddComponent<CreatureRig>();
            Color nut = H("C98F4E"), cap = H("7A5230"), stick = H("6B4A2E");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(nut, P(V(0, 0.14f, 0), V(0, 0.22f, 0), V(0, 0.36f, 0), V(0, 0.5f, 0)), R(0.06f, 0.17f, 0.215f, 0.19f), 16);
            m.Soft(H("E4B878"), V(0, 0.33f, 0.075f), V(0.34f, 0.29f, 0.31f));
            m.Soft(cap, V(0, 0.52f, 0), V(0.5f, 0.24f, 0.5f));
            for (int j = 0; j < 2; j++)
                for (int k = 0; k < 12; k++) m.Soft(H("8E6440"), V(Sn(k * 30f + j * 15f) * (0.235f - j * 0.055f), 0.5f + j * 0.07f, Cs(k * 30f + j * 15f) * (0.235f - j * 0.055f)), S(0.1f));
            m.Tube(cap, P(V(0, 0.62f, 0), V(0.01f, 0.7f, 0), V(0.05f, 0.76f, 0)), R(0.03f, 0.025f, 0.02f), 6);
            m.Soft(H("7DB84A"), V(0.12f, 0.77f, 0), V(0.17f, 0.03f, 0.09f), V(0, 0, 18));
            for (int s = -1; s <= 1; s += 2)
            {
                m.Limb(stick, V(0.08f * s, 0.18f, 0), V(0.1f * s, 0.03f, 0.02f), 0.022f, 0.02f, 6).Soft(stick, V(0.1f * s, 0.025f, 0.05f), V(0.09f, 0.05f, 0.13f));
                m.Soft(White, V(0.075f * s, 0.36f, 0.19f), V(0.085f, 0.1f, 0.05f), V(0, 18 * s, 0));
                m.Soft(Black, V(0.068f * s, 0.352f, 0.217f), V(0.03f, 0.036f, 0.02f)); // 点のような 小さな目
                m.Limb(cap, V(0.035f * s, 0.435f, 0.212f), V(0.115f * s, 0.408f, 0.19f), 0.011f, 0.009f, 5); // ハの字まゆ（よわき）
            }
            m.Tube(H("6A3020"), P(V(-0.045f, 0.262f, 0.212f), V(-0.02f, 0.278f, 0.222f), V(0.02f, 0.262f, 0.222f), V(0.045f, 0.278f, 0.212f)), R(0.006f, 0.008f, 0.008f, 0.006f), 5);
            m.Glow(Prims.SmoothLow, H("9FDCFF"), V(0.15f, 0.44f, 0.17f), V(0.03f, 0.05f, 0.03f)); // 冷や汗
            Mesh(m, "BodyMesh", body);

            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.2f * s, 0.32f, 0.02f));
                var am = new ModelBuilder();
                am.Limb(stick, V(0, 0, 0), V(0.09f * s, -0.05f, 0.1f), 0.02f, 0.018f, 6);
                if (s > 0) am.Limb(Wood, V(0.09f, -0.12f, 0.1f), V(0.1f, 0.22f, 0.2f), 0.02f, 0.012f, 6).Limb(Wood, V(0.098f, 0.1f, 0.16f), V(0.16f, 0.17f, 0.17f), 0.012f, 0.006f, 5);
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.012f; rig.bobSpeed = 14f; rig.hop = 0.08f; // ぷるぷる ふるえている
            rig.Init();
            return root;
        }

        /// <summary>のろかたつ：とても おそい かたつむり</summary>
        static GameObject Snail()
        {
            var root = new GameObject("Snail");
            var rig = root.AddComponent<CreatureRig>();
            Color skin = H("D9CDA0"), shell = H("D98B5F"), shell2 = H("F0C08A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(skin, P(V(0, 0.04f, -0.5f), V(0, 0.08f, -0.25f), V(0, 0.1f, 0.1f), V(0, 0.16f, 0.3f)), R(0.015f, 0.12f, 0.15f, 0.12f), 10);
            // うずまきの殻
            const int N = 22;
            var pts = new Vector3[N];
            var rad = new float[N];
            for (int k = 0; k < N; k++)
            {
                float q = k / (float)(N - 1), a = q * 800f - 60f, r = Mathf.Lerp(0.2f, 0.015f, q);
                pts[k] = V(q * 0.1f, 0.36f + Cs(a) * r, -0.12f + Sn(a) * r);
                rad[k] = Mathf.Lerp(0.14f, 0.04f, q);
            }
            m.Tube(shell, pts, rad, 10);
            m.Soft(shell2, V(0.115f, 0.36f, -0.12f), V(0.1f, 0.13f, 0.13f)).Soft(shell2, V(-0.09f, 0.36f, -0.12f), V(0.14f, 0.28f, 0.28f));
            Mesh(m, "BodyMesh", body);
            var head = Piv("Head", body, V(0, 0.16f, 0.32f));
            var h = new ModelBuilder();
            h.Soft(skin, V(0, 0.07f, 0.03f), V(0.24f, 0.26f, 0.24f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Limb(skin, V(0.055f * s, 0.16f, 0.03f), V(0.1f * s, 0.34f, 0.06f), 0.025f, 0.02f, 7);
                h.Soft(White, V(0.1f * s, 0.37f, 0.06f), S(0.115f)).Soft(Black, V(0.1f * s, 0.363f, 0.11f), V(0.04f, 0.045f, 0.03f));
                h.Soft(skin, V(0.1f * s, 0.4f, 0.062f), V(0.125f, 0.075f, 0.125f), V(0, 0, 10 * s)); // 眠そうなまぶた
            }
            h.Tube(H("8A6A50"), P(V(-0.05f, 0.045f, 0.14f), V(0, 0.03f, 0.152f), V(0.05f, 0.045f, 0.14f)), R(0.006f, 0.008f, 0.006f), 5);
            Mesh(h, "HeadMesh", head);
            rig.body = body; rig.head = head; rig.bobAmp = 0.008f; rig.bobSpeed = 2f;
            rig.Init();
            return root;
        }

        /// <summary>ぼろかかし：風で ふらふらの かかし</summary>
        static GameObject Scarecrow()
        {
            var root = new GameObject("Scarecrow");
            var rig = root.AddComponent<CreatureRig>();
            Color straw = H("E3C36A"), sack = H("CDB58A"), cloth = H("7F93A8"), patch = H("B5654A"), hat = H("9A7A42");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Limb(WoodDark, V(0, 0, 0), V(0.02f, 1.1f, 0), 0.03f, 0.028f, 7);
            m.Tube(cloth, P(V(0, 1.06f, 0), V(0, 0.95f, 0), V(0, 0.72f, 0), V(0, 0.5f, 0)), R(0.07f, 0.15f, 0.16f, 0.21f), 10);
            for (int k = 0; k < 9; k++) m.Limb(straw, V(Sn(k * 40f) * 0.12f, 0.54f, Cs(k * 40f) * 0.12f), V(Sn(k * 40f) * 0.23f, 0.33f - (k % 3) * 0.05f, Cs(k * 40f) * 0.23f), 0.045f, 0.006f, 5);
            m.Box(patch, V(0.06f, 0.75f, 0.158f), V(0.12f, 0.11f, 0.02f), V(-4, 14, 12)).Box(H("C9B24A"), V(-0.07f, 0.62f, 0.172f), V(0.09f, 0.1f, 0.02f), V(-10, -16, -8));
            Mesh(m, "BodyMesh", body);
            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.12f * s, 0.95f, 0));
                var am = new ModelBuilder();
                am.Limb(cloth, V(0, 0, 0), V(0.36f * s, -0.02f - 0.05f * s, 0.03f), 0.075f, 0.09f, 8);
                for (int k = 0; k < 6; k++) am.Limb(straw, V(0.33f * s, -0.02f - 0.05f * s, 0.03f), V(0.52f * s, -0.12f + Sn(k * 60f) * 0.09f, 0.03f + Cs(k * 60f) * 0.09f), 0.03f, 0.004f, 5);
                Mesh(am, n + "Mesh", a);
                return a;
            }
            var head = Piv("Head", body, V(0.02f, 1.08f, 0));
            var h = new ModelBuilder();
            h.Soft(sack, V(0, 0.15f, 0), V(0.34f, 0.35f, 0.32f), V(0, 0, 9));
            h.Tube(H("8A5A3A"), P(V(0, 0.03f, 0), V(0, 0, 0)), R(0.09f, 0.1f), 9);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Limb(Black, V(0.07f * s - 0.03f, 0.21f, 0.145f), V(0.07f * s + 0.03f, 0.15f, 0.158f), 0.009f, 0.009f, 5); // ぬいめの × 目
                h.Limb(Black, V(0.07f * s + 0.03f, 0.21f, 0.145f), V(0.07f * s - 0.03f, 0.15f, 0.158f), 0.009f, 0.009f, 5);
            }
            h.Tube(Black, P(V(-0.09f, 0.075f, 0.135f), V(-0.03f, 0.09f, 0.152f), V(0.03f, 0.07f, 0.152f), V(0.09f, 0.09f, 0.135f)), R(0.007f, 0.007f, 0.007f, 0.007f), 5);
            for (int k = 0; k < 4; k++) h.Limb(Black, V(-0.07f + k * 0.045f, 0.1f, 0.148f), V(-0.07f + k * 0.045f, 0.06f, 0.148f), 0.005f, 0.005f, 4);
            h.Tube(hat, P(V(0, 0.255f, 0), V(0, 0.28f, 0)), R(0.31f, 0.29f), 12);
            h.Tube(hat, P(V(0, 0.27f, 0), V(0.01f, 0.4f, -0.01f), V(0.08f, 0.52f, -0.04f), V(0.18f, 0.52f, -0.06f)), R(0.17f, 0.12f, 0.06f, 0.012f), 10);
            for (int k = 0; k < 7; k++) h.Limb(straw, V(Sn(k * 51f) * 0.13f, 0.25f, Cs(k * 51f) * 0.13f - 0.03f), V(Sn(k * 51f) * 0.2f, 0.13f, Cs(k * 51f) * 0.2f - 0.05f), 0.022f, 0.004f, 4);
            Mesh(h, "HeadMesh", head);
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.02f; rig.bobSpeed = 5f; rig.hop = 0.22f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // つよそう
        // =====================================================================

        /// <summary>やみよろい：中身のない 黒い鎧の騎士</summary>
        static GameObject DarkArmor()
        {
            var root = new GameObject("DarkArmor");
            var rig = root.AddComponent<CreatureRig>();
            Color iron = H("2E3440"), edge = H("8C2F39"), dark = H("14161D"), glow = H("FF3355"), cape = H("5A1420"), steel = H("AEB6C2");
            Transform Leg(string n, float s)
            {
                var l = Piv(n, root.transform, V(0.2f * s, 1.0f, 0));
                var lm = new ModelBuilder();
                lm.Tube(iron, P(V(0, 0.08f, 0), V(0.02f * s, -0.4f, 0.02f)), R(0.17f, 0.12f), 8);
                lm.Tube(iron, P(V(0.02f * s, -0.42f, 0.02f), V(0.03f * s, -0.9f, 0)), R(0.13f, 0.15f), 8);
                lm.Cone(edge, V(0.02f * s, -0.38f, 0.17f), V(0.14f, 0.2f, 0.1f), V(60, 0, 0));
                lm.Tube(dark, P(V(0.03f * s, -0.93f, -0.1f), V(0.03f * s, -0.93f, 0.14f), V(0.03f * s, -0.96f, 0.34f)), R(0.1f, 0.1f, 0.02f), 7);
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            rig.legs = new[] { Leg("LegL", -1), Leg("LegR", 1) };
            var body = Piv("Body", root.transform, V(0, 1.0f, 0));
            var m = new ModelBuilder();
            m.Tube(dark, P(V(0, 0.02f, 0), V(0, 0.32f, 0)), R(0.25f, 0.22f), 9);
            m.Tube(iron, P(V(0, 0.26f, 0), V(0, 0.55f, 0.02f), V(0, 0.8f, 0), V(0, 0.9f, 0)), R(0.27f, 0.4f, 0.36f, 0.16f), 8);
            m.Limb(edge, V(0, 0.88f, 0.22f), V(0, 0.3f, 0.3f), 0.05f, 0.02f, 4);
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) m.Limb(glow, V(0.08f * s, 0.7f - k * 0.11f, 0.375f + k * 0.008f), V(0.25f * s, 0.75f - k * 0.11f, 0.305f + k * 0.008f), 0.02f, 0.006f, 4);
            m.Tube(edge, P(V(0, 0.12f, 0), V(0, -0.02f, 0)), R(0.31f, 0.33f), 8);
            for (int k = 0; k < 7; k++) m.Limb(iron, V(Sn(k * 51f) * 0.24f, 0.04f, Cs(k * 51f) * 0.22f), V(Sn(k * 51f) * 0.32f, -0.32f, Cs(k * 51f) * 0.29f), 0.12f, 0.03f, 4);
            m.Skin(cape, V(0, 0.8f, -0.32f), V(-0.42f, 0.86f, -0.18f), V(-0.55f, 0.1f, -0.38f), V(-0.6f, -0.85f, -0.6f), V(-0.35f, -0.6f, -0.55f), V(-0.15f, -0.92f, -0.66f), V(0.08f, -0.66f, -0.58f), V(0.3f, -0.9f, -0.64f), V(0.6f, -0.75f, -0.55f), V(0.55f, 0.1f, -0.38f), V(0.42f, 0.86f, -0.18f), V(0, 0.92f, -0.16f), V(-0.42f, 0.86f, -0.18f));
            Mesh(m, "BodyMesh", body);
            var head = Piv("Head", body, V(0, 0.93f, 0.02f));
            var h = new ModelBuilder();
            h.Tube(iron, P(V(0, -0.02f, 0), V(0, 0.12f, 0.01f), V(0, 0.28f, 0), V(0, 0.38f, -0.03f)), R(0.14f, 0.19f, 0.18f, 0.06f), 8);
            h.Box(dark, V(0, 0.2f, 0.13f), V(0.27f, 0.09f, 0.12f));
            h.Limb(iron, V(0, 0.3f, 0.19f), V(0, -0.03f, 0.22f), 0.035f, 0.02f, 4);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Glow(Prims.Gem, glow, V(0.075f * s, 0.2f, 0.195f), V(0.09f, 0.035f, 0.03f), V(0, 0, 16 * s));
                h.Tube(edge, P(V(0.15f * s, 0.27f, 0), V(0.32f * s, 0.32f, -0.03f), V(0.38f * s, 0.55f, 0.02f)), R(0.06f, 0.045f, 0.004f), 6);
            }
            h.Tube(edge, P(V(0, 0.36f, 0), V(0, 0.52f, -0.12f), V(0, 0.42f, -0.36f), V(0, 0.18f, -0.46f)), R(0.03f, 0.06f, 0.055f, 0.006f), 6);
            Mesh(h, "HeadMesh", head);
            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.42f * s, 0.74f, 0));
                var am = new ModelBuilder();
                am.Soft(iron, V(0.03f * s, 0.05f, 0), V(0.36f, 0.32f, 0.36f));
                am.Tube(edge, P(V(0.1f * s, 0.12f, 0), V(0.24f * s, 0.34f, 0)), R(0.07f, 0.004f), 6);
                am.Tube(iron, P(V(0.03f * s, 0, 0), V(0.08f * s, -0.32f, -0.02f), V(0.05f * s, -0.62f, 0.14f)), R(0.12f, 0.1f, 0.13f), 8);
                am.Soft(dark, V(0.05f * s, -0.68f, 0.17f), S(0.19f));
                if (s > 0)
                {
                    Vector3 g = V(0.05f, -0.68f, 0.18f); // 大剣
                    am.Limb(dark, g + V(0, -0.02f, -0.24f), g + V(0, 0, 0.14f), 0.025f, 0.025f, 6);
                    am.Tube(edge, P(g + V(0, 0.24f, 0.22f), g + V(0, 0, 0.14f), g + V(0, -0.24f, 0.22f)), R(0.01f, 0.045f, 0.01f), 5);
                    am.Skin(steel, g + V(0, 0, 0.15f), g + V(0, 0.11f, 0.17f), g + V(0, 0.09f, 0.7f), g + V(0, 0.13f, 1.15f), g + V(0, 0, 1.55f), g + V(0, -0.13f, 1.15f), g + V(0, -0.09f, 0.7f), g + V(0, -0.11f, 0.17f));
                    am.Limb(glow, g + V(0, 0, 0.2f), g + V(0, 0, 1.3f), 0.016f, 0.006f, 4);
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.012f; rig.bobSpeed = 2f; rig.legSwing = 22f; rig.legSpeed = 5.5f;
            rig.Init();
            return root;
        }

        /// <summary>ようがんサソリ：マグマの通う 巨大サソリ</summary>
        static GameObject Scorpion()
        {
            var root = new GameObject("Scorpion");
            var rig = root.AddComponent<CreatureRig>();
            Color shell = H("4A2A2A"), shell2 = H("6E3A30"), lava = H("FF7A1F"), claw = H("8A3A2A");
            var body = Piv("Body", root.transform, V(0, 0.5f, 0));
            var m = new ModelBuilder();
            for (int k = 0; k < 6; k++)
            {
                float z = 0.45f - k * 0.24f, w = 0.95f - Mathf.Abs(k - 1.5f) * 0.12f;
                m.Soft(k % 2 == 0 ? shell : shell2, V(0, 0.02f + (k == 0 ? -0.02f : 0), z), V(w, 0.46f - k * 0.02f, 0.36f), V(-8, 0, 0));
                if (k > 0) m.Glow(Prims.Smooth, lava, V(0, 0.0f, z + 0.12f), V(w * 0.9f, 0.38f, 0.1f));
                for (int s = -1; s <= 1; s += 2) m.Limb(shell, V(0.25f * s, 0.18f, z), V(0.38f * s, 0.36f, z - 0.12f), 0.07f, 0.005f, 5);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                m.Glow(Prims.Smooth, lava, V(0.13f * s, 0.13f, 0.6f), V(0.09f, 0.07f, 0.06f)).Glow(Prims.SmoothLow, lava, V(0.25f * s, 0.1f, 0.54f), S(0.05f));
                m.Tube(claw, P(V(0.08f * s, -0.06f, 0.58f), V(0.13f * s, -0.1f, 0.74f), V(0.04f * s, -0.14f, 0.82f)), R(0.05f, 0.04f, 0.004f), 6);
            }
            Mesh(m, "BodyMesh", body);

            rig.legs = new Transform[8];
            for (int i = 0; i < 8; i++)
            {
                float s = i % 2 == 0 ? -1 : 1;
                int row = i / 2;
                rig.legs[i] = Piv("Leg" + i, body, V(0.38f * s, 0, 0.32f - row * 0.27f));
                var l = new ModelBuilder();
                float dz = 0.18f - row * 0.17f;
                l.Tube(shell2, P(V(0, 0, 0), V(0.36f * s, 0.28f, dz * 0.5f), V(0.62f * s, 0.02f, dz), V(0.76f * s, -0.49f, dz * 1.3f)), R(0.075f, 0.06f, 0.05f, 0.008f), 6);
                Mesh(l, "LegMesh" + i, rig.legs[i]);
            }
            Transform Claw(string n, float s)
            {
                var a = Piv(n, body, V(0.36f * s, 0.02f, 0.5f));
                var c = new ModelBuilder();
                c.Tube(shell2, P(V(0, 0, 0), V(0.3f * s, 0.06f, 0.2f), V(0.28f * s, 0.05f, 0.5f)), R(0.09f, 0.08f, 0.1f), 7);
                c.Soft(claw, V(0.26f * s, 0.06f, 0.72f), V(0.36f, 0.28f, 0.48f));
                c.Tube(claw, P(V(0.37f * s, 0.06f, 0.86f), V(0.42f * s, 0.07f, 1.1f), V(0.27f * s, 0.07f, 1.32f)), R(0.11f, 0.085f, 0.005f), 7);
                c.Tube(claw, P(V(0.16f * s, 0.06f, 0.88f), V(0.1f * s, 0.07f, 1.06f), V(0.2f * s, 0.07f, 1.24f)), R(0.085f, 0.06f, 0.005f), 7);
                for (int k = 0; k < 2; k++) c.Limb(lava, V((0.2f + k * 0.12f) * s, 0.195f, 0.6f), V((0.22f + k * 0.07f) * s, 0.17f, 0.88f), 0.014f, 0.006f, 4);
                Mesh(c, n + "Mesh", a);
                return a;
            }
            // しっぽ（neckPitch で 前へ つきだす）
            var tail = Piv("Stinger", body, V(0, 0.08f, -0.85f));
            var t = new ModelBuilder();
            Vector3[] tp = { V(0, 0, 0), V(0, 0.25f, -0.32f), V(0, 0.68f, -0.42f), V(0, 1.1f, -0.25f), V(0, 1.36f, 0.12f), V(0, 1.38f, 0.5f) };
            for (int k = 0; k < tp.Length - 1; k++)
            {
                t.Limb(k % 2 == 0 ? shell : shell2, tp[k], Vector3.Lerp(tp[k], tp[k + 1], 0.86f), 0.17f - k * 0.014f, 0.15f - k * 0.014f, 8);
                t.Glow(Prims.Smooth, lava, tp[k + 1], S(0.2f - k * 0.018f));
            }
            t.Soft(claw, V(0, 1.38f, 0.58f), S(0.3f));
            t.Tube(H("FFD27A"), P(V(0, 1.4f, 0.68f), V(0, 1.32f, 0.92f), V(0, 1.08f, 1.0f)), R(0.08f, 0.05f, 0.003f), 7, true);
            Mesh(t, "StingerMesh", tail);
            rig.body = body; rig.neck = tail; rig.leftArm = Claw("ClawL", -1); rig.rightArm = Claw("ClawR", 1);
            rig.armScale = 0.25f; rig.bobAmp = 0.02f; rig.bobSpeed = 3f; rig.legSwing = 14f; rig.legSpeed = 14f;
            rig.Init();
            return root;
        }

        /// <summary>あばれミノス：大斧をかつぐ 牛の戦士</summary>
        static GameObject Minotaur()
        {
            var root = new GameObject("Minotaur");
            var rig = root.AddComponent<CreatureRig>();
            Color fur = H("6A3A24"), dark = H("3A1E14"), skin = H("A0603E"), horn = H("EFE3C6"), eye = H("FFB020"), iron = H("8C929C");
            Transform Leg(string n, float s)
            {
                var l = Piv(n, root.transform, V(0.24f * s, 1.05f, 0));
                var lm = new ModelBuilder();
                lm.Tube(fur, P(V(0, 0.1f, 0), V(0.06f * s, -0.3f, 0.14f), V(0.05f * s, -0.66f, -0.12f), V(0.04f * s, -0.95f, 0)), R(0.25f, 0.2f, 0.1f, 0.12f), 9);
                lm.Tube(dark, P(V(0.04f * s, -0.9f, 0.02f), V(0.04f * s, -1.04f, 0.05f)), R(0.13f, 0.16f), 8);
                for (int k = 0; k < 5; k++) lm.Limb(dark, V(0.04f * s + Sn(k * 72f) * 0.09f, -0.72f, -0.04f + Cs(k * 72f) * 0.09f), V(0.04f * s + Sn(k * 72f) * 0.17f, -0.93f, Cs(k * 72f) * 0.17f), 0.06f, 0.005f, 5);
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            rig.legs = new[] { Leg("LegL", -1), Leg("LegR", 1) };
            var body = Piv("Body", root.transform, V(0, 1.05f, 0));
            var m = new ModelBuilder();
            m.Soft(skin, V(0, 0.26f, 0.02f), V(0.68f, 0.68f, 0.52f));
            m.Soft(skin, V(0, 0.72f, 0), V(1.08f, 0.68f, 0.66f));
            for (int s = -1; s <= 1; s += 2)
            {
                m.Soft(H("B4714C"), V(0.21f * s, 0.7f, 0.2f), V(0.44f, 0.36f, 0.3f));
                for (int k = 0; k < 3; k++) m.Soft(H("B4714C"), V(0.09f * s, 0.42f - k * 0.12f, 0.225f + k * 0.012f), V(0.18f, 0.125f, 0.1f));
            }
            for (int k = 0; k < 9; k++) m.Limb(dark, V((k - 4) * 0.1f, 1.02f, -0.1f), V((k - 4) * 0.14f, 0.7f - (k % 2) * 0.12f, -0.4f), 0.13f, 0.01f, 5);
            m.Tube(iron, P(V(0, 0.06f, 0), V(0, -0.06f, 0)), R(0.35f, 0.37f), 10);
            m.Soft(Gold, V(0, 0, 0.37f), V(0.2f, 0.2f, 0.08f));
            m.Skin(H("7A2A22"), V(0, -0.04f, 0.36f), V(-0.2f, -0.05f, 0.33f), V(-0.24f, -0.55f, 0.38f), V(0, -0.7f, 0.42f), V(0.24f, -0.55f, 0.38f), V(0.2f, -0.05f, 0.33f));
            Mesh(m, "BodyMesh", body);
            var head = Piv("Head", body, V(0, 1.05f, 0.16f));
            var h = new ModelBuilder();
            h.Soft(fur, V(0, 0.14f, 0.02f), V(0.46f, 0.46f, 0.5f));
            h.Tube(fur, P(V(0, 0.12f, 0.15f), V(0, 0.02f, 0.38f), V(0, -0.02f, 0.48f)), R(0.2f, 0.16f, 0.13f), 9);
            h.Soft(H("C08A6A"), V(0, -0.01f, 0.48f), V(0.3f, 0.22f, 0.18f));
            h.Tube(Gold, P(V(-0.06f, -0.05f, 0.57f), V(-0.07f, -0.14f, 0.6f), V(0, -0.18f, 0.61f), V(0.07f, -0.14f, 0.6f), V(0.06f, -0.05f, 0.57f)), R(0.014f, 0.014f, 0.014f, 0.014f, 0.014f), 6);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Soft(Black, V(0.075f * s, 0.01f, 0.565f), V(0.06f, 0.045f, 0.03f));
                h.Tube(horn, P(V(0.18f * s, 0.27f, 0), V(0.42f * s, 0.32f, 0.02f), V(0.58f * s, 0.46f, 0.14f), V(0.56f * s, 0.72f, 0.3f)), R(0.1f, 0.09f, 0.065f, 0.004f), 9);
                h.Limb(fur, V(0.2f * s, 0.16f, -0.03f), V(0.42f * s, 0.1f, -0.1f), 0.075f, 0.012f, 6);
                h.Glow(Prims.Gem, eye, V(0.135f * s, 0.19f, 0.245f), V(0.1f, 0.05f, 0.05f), V(0, 25 * s, 20 * s));
                h.Limb(dark, V(0.03f * s, 0.2f, 0.29f), V(0.21f * s, 0.29f, 0.17f), 0.045f, 0.035f, 5);
            }
            for (int k = 0; k < 5; k++) h.Limb(dark, V((k - 2) * 0.06f, 0.35f, 0.05f), V((k - 2) * 0.05f, 0.28f + (k % 2) * 0.05f, 0.28f), 0.06f, 0.005f, 5);
            Mesh(h, "HeadMesh", head);
            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.56f * s, 0.82f, 0));
                var am = new ModelBuilder();
                am.Soft(skin, V(0, 0, 0), S(0.42f));
                am.Tube(skin, P(V(0, 0, 0), V(0.1f * s, -0.38f, -0.02f), V(0.06f * s, -0.78f, 0.18f)), R(0.18f, 0.16f, 0.12f), 9);
                am.Tube(iron, P(V(0.085f * s, -0.52f, 0.05f), V(0.065f * s, -0.72f, 0.15f)), R(0.165f, 0.15f), 8);
                am.Soft(skin, V(0.05f * s, -0.86f, 0.21f), S(0.24f));
                if (s > 0)
                {
                    Vector3 g = V(0.05f, -0.87f, 0.22f); // 両刃の大斧
                    am.Limb(Wood, g + V(0, 0, -0.45f), g + V(0, 0.08f, 1.15f), 0.035f, 0.04f, 7);
                    Vector3 c = g + V(0, 0.07f, 0.95f);
                    for (int q = -1; q <= 1; q += 2)
                        am.Skin(iron, c + V(0, 0.03f * q, 0), c + V(0.02f, 0.05f * q, -0.12f), c + V(0, 0.36f * q, -0.32f), c + V(0, 0.46f * q, 0), c + V(0, 0.36f * q, 0.32f), c + V(0.02f, 0.05f * q, 0.12f));
                    am.Cone(iron, g + V(0, 0.085f, 1.24f), V(0.09f, 0.22f, 0.09f), V(86, 0, 0)).Soft(Gold, c, V(0.13f, 0.13f, 0.2f));
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.025f; rig.bobSpeed = 2.6f; rig.legSwing = 26f; rig.legSpeed = 6f;
            rig.Init();
            return root;
        }

        /// <summary>のろいのき：顔のある 枯れ木の魔物</summary>
        static GameObject CursedTree()
        {
            var root = new GameObject("CursedTree");
            var rig = root.AddComponent<CreatureRig>();
            Color bark = H("4A3B34"), bark2 = H("33282A"), glow = H("B8FF3A"), leaf = H("5B4A6E");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(bark, P(V(0, 0.1f, 0), V(0.03f, 0.6f, 0), V(-0.04f, 1.3f, 0.02f), V(0.03f, 1.95f, -0.04f), V(0.0f, 2.4f, -0.1f)), R(0.5f, 0.4f, 0.42f, 0.34f, 0.2f), 9);
            for (int k = 0; k < 8; k++) // 根っこの足
            {
                float a = k * 45f + 12f, r = 0.85f + (k % 3) * 0.14f;
                m.Tube(bark2, P(V(Sn(a) * 0.3f, 0.3f, Cs(a) * 0.3f), V(Sn(a) * 0.6f, 0.2f, Cs(a) * 0.6f), V(Sn(a + 15) * r, 0.0f, Cs(a + 15) * r)), R(0.16f, 0.1f, 0.01f), 6);
            }
            for (int k = 0; k < 7; k++) // 枝
            {
                float a = k * 51f + 20f;
                Vector3 d = V(Sn(a), 0, Cs(a));
                Vector3 b = V(0, 2.1f + (k % 3) * 0.12f, -0.07f);
                m.Tube(bark2, P(b, b + d * 0.4f + V(0, 0.4f, 0), b + d * 0.55f + V(0.12f, 0.85f, 0), b + d * 0.95f + V(0.05f, 1.05f, 0)), R(0.12f, 0.075f, 0.045f, 0.004f), 6);
                m.Limb(bark2, b + d * 0.45f + V(0, 0.5f, 0), b + d * 0.95f + V(0, 0.55f, 0), 0.05f, 0.004f, 5);
                if (k % 2 == 0) m.Add(Prims.Lumpy(k), leaf, b + d * 0.75f + V(0.08f, 0.98f, 0), V(0.75f, 0.45f, 0.75f));
            }
            // 顔：ほらあなのような目と口
            for (int s = -1; s <= 1; s += 2)
            {
                m.Soft(Black, V(0.17f * s, 1.5f, 0.34f), V(0.24f, 0.2f, 0.16f), V(0, 0, 24 * s));
                m.Glow(Prims.Smooth, glow, V(0.16f * s, 1.49f, 0.405f), S(0.075f));
                m.Limb(bark2, V(0.03f * s, 1.55f, 0.42f), V(0.34f * s, 1.74f, 0.26f), 0.05f, 0.04f, 5);
            }
            m.Limb(bark2, V(0, 1.44f, 0.38f), V(0, 1.2f, 0.54f), 0.05f, 0.04f, 6);
            m.Soft(Black, V(0, 0.98f, 0.27f), V(0.66f, 0.36f, 0.34f));
            m.Glow(Prims.Smooth, H("6FA61E"), V(0, 0.95f, 0.295f), V(0.4f, 0.17f, 0.32f));
            for (int k = 0; k < 6; k++)
            {
                float x = -0.23f + k * 0.092f, y = 0.15f - Mathf.Abs(x) * 0.3f, z = 0.44f - Mathf.Abs(x) * 0.42f;
                m.Limb(bark, V(x, 0.99f + y, z - 0.02f), V(x + 0.015f, 1.0f + y * 0.25f, z + 0.02f), 0.045f, 0.003f, 5);
                if (k < 5) m.Limb(bark, V(x + 0.046f, 0.96f - y, z - 0.02f), V(x + 0.04f, 0.95f - y * 0.25f, z + 0.02f), 0.045f, 0.003f, 5);
            }
            Mesh(m, "BodyMesh", body);
            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.36f * s, 1.55f, 0));
                var am = new ModelBuilder();
                am.Tube(bark, P(V(0, 0, 0), V(0.42f * s, 0.02f, 0.05f), V(0.58f * s, -0.45f, 0.15f), V(0.5f * s, -0.95f, 0.38f)), R(0.16f, 0.13f, 0.1f, 0.12f), 7);
                for (int k = 0; k < 4; k++)
                    am.Tube(bark2, P(V(0.5f * s, -0.95f, 0.38f), V((0.4f + k * 0.08f) * s, -1.12f, 0.56f), V((0.36f + k * 0.11f) * s, -1.35f, 0.6f)), R(0.06f, 0.04f, 0.003f), 5);
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1); rig.bothArms = true;
            rig.bobAmp = 0.02f; rig.bobSpeed = 1.8f;
            rig.Init();
            return root;
        }
    }
}
