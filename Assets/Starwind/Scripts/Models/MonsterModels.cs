using UnityEngine;

namespace StarwindVR
{
    /// <summary>可愛いものから、だんだん本物の「モンスター」になる順。</summary>
    public enum EnemyKind
    {
        // かわいい
        MochiRabbit, Chick, Mushroom, Sheep, Penguin, StarJelly,
        // よわそう
        Acorn, Snail, Scarecrow,
        // ちょっと こわい
        FangBat, Ghost, Goblin,
        // こわい
        ShadowWolf, Skeleton,
        // つよそう
        DarkArmor, Scorpion, Minotaur, CursedTree,
        // 中ボス
        Ogre, Golem, EmberDrake, SpiderQueen, Sorcerer,
        Spiderling, // 女王が よびだす こぐも
        // ラスボス（第一形態・最終形態）
        NightKing, NightEmperor,
    }

    /// <summary>
    /// モンスターのモデル。
    /// 可愛いものは「まるい・なめらか・目が大きい」、怖いものは「とがる・ごつい・目が小さく光る」で作り分けている。
    /// </summary>
    public static partial class ModelFactory
    {
        public static GameObject Creature(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.MochiRabbit: return MochiRabbit();
                case EnemyKind.Chick: return Chick();
                case EnemyKind.Mushroom: return Mushroom();
                case EnemyKind.FangBat: return Bat();
                case EnemyKind.Ghost: return Ghost();
                case EnemyKind.Goblin: return Goblin();
                case EnemyKind.ShadowWolf: return Wolf();
                case EnemyKind.Skeleton: return Skeleton();
                case EnemyKind.Sheep: return Sheep();
                case EnemyKind.Penguin: return Penguin();
                case EnemyKind.StarJelly: return StarJelly();
                case EnemyKind.Acorn: return Acorn();
                case EnemyKind.Snail: return Snail();
                case EnemyKind.Scarecrow: return Scarecrow();
                case EnemyKind.DarkArmor: return DarkArmor();
                case EnemyKind.Scorpion: return Scorpion();
                case EnemyKind.Minotaur: return Minotaur();
                case EnemyKind.CursedTree: return CursedTree();
                case EnemyKind.SpiderQueen: return SpiderQueen();
                case EnemyKind.Spiderling: return SpiderQueen(false);
                case EnemyKind.Sorcerer: return Sorcerer();
                case EnemyKind.NightKing: return NightKing();
                case EnemyKind.NightEmperor: return NightEmperor();
                case EnemyKind.Ogre: return Ogre();
                case EnemyKind.Golem: return Golem();
                default: return Drake();
            }
        }

        static Vector3[] P(params Vector3[] p) => p;
        static float[] R(params float[] r) => r;

        /// <summary>黒目がちの大きな目。まばたきできるよう別パーツにする。</summary>
        static Transform CuteEyes(Transform parent, Vector3 center, float spread, float size, Color iris)
        {
            var piv = Piv("Eyes", parent, center);
            var m = new ModelBuilder();
            for (int s = -1; s <= 1; s += 2)
            {
                var e = V(spread * s, 0, 0);
                var yaw = V(0, 16 * s, 0);
                m.Soft(Black, e, V(size, size * 1.25f, size * 0.45f), yaw);
                m.Soft(iris, e + V(0.02f * s * size, -size * 0.3f, size * 0.13f), V(size * 0.62f, size * 0.45f, size * 0.25f), yaw);
                m.Glow(Prims.SmoothLow, White, e + V(-size * 0.17f, size * 0.28f, size * 0.2f), S(size * 0.32f));
                m.Glow(Prims.SmoothLow, White, e + V(size * 0.2f, -size * 0.18f, size * 0.22f), S(size * 0.14f));
            }
            Mesh(m, "EyesMesh", piv);
            return piv;
        }

        static void Blush(ModelBuilder m, Vector3 center, float spread, float size)
        {
            for (int s = -1; s <= 1; s += 2)
                m.Soft(H("FF9FB0"), center + V(spread * s, 0, 0), V(size, size * 0.6f, size * 0.3f), V(0, 28 * s, 0));
        }

        // =====================================================================
        // かわいい
        // =====================================================================

        /// <summary>もちうさ：おもちのような うさぎ</summary>
        static GameObject MochiRabbit()
        {
            var root = new GameObject("MochiRabbit");
            var rig = root.AddComponent<CreatureRig>();
            Color fur = H("FFF6EC"), shade = H("F3DFD0"), pink = H("FFB7C2");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(fur, V(0, 0.29f, 0), V(0.68f, 0.56f, 0.62f));
            m.Soft(fur, V(0, 0.18f, 0), V(0.74f, 0.34f, 0.66f));
            m.Soft(White, V(0, 0.24f, -0.33f), S(0.2f));
            m.Soft(shade, V(-0.17f, 0.04f, 0.22f), V(0.17f, 0.1f, 0.24f));
            m.Soft(shade, V(0.17f, 0.04f, 0.22f), V(0.17f, 0.1f, 0.24f));
            m.Soft(fur, V(-0.13f, 0.17f, 0.32f), V(0.11f, 0.1f, 0.1f));
            m.Soft(fur, V(0.13f, 0.17f, 0.32f), V(0.11f, 0.1f, 0.1f));
            Blush(m, V(0, 0.27f, 0.265f), 0.2f, 0.11f);
            m.Soft(H("FF8FA3"), V(0, 0.305f, 0.315f), V(0.05f, 0.035f, 0.03f));
            m.Tube(H("8A5A5A"), P(V(-0.045f, 0.265f, 0.312f), V(-0.022f, 0.25f, 0.318f), V(0, 0.27f, 0.32f), V(0.022f, 0.25f, 0.318f), V(0.045f, 0.265f, 0.312f)), R(0.006f, 0.007f, 0.007f, 0.007f, 0.006f), 5);
            Mesh(m, "BodyMesh", body);
            rig.eyes = CuteEyes(body, V(0, 0.345f, 0.275f), 0.145f, 0.12f, H("B0586E"));

            // 耳：片方だけ ぺたんと折れている（羽ばたきの仕組みでぴょこぴょこ動く）
            var el = Piv("EarL", body, V(-0.13f, 0.52f, -0.02f));
            var lm = new ModelBuilder();
            lm.Tube(fur, P(V(0, -0.04f, 0), V(-0.03f, 0.14f, 0), V(-0.05f, 0.3f, 0.01f), V(-0.055f, 0.42f, 0.02f)), R(0.055f, 0.08f, 0.075f, 0.03f), 12);
            lm.Soft(pink, V(-0.036f, 0.2f, 0.07f), V(0.09f, 0.3f, 0.05f), V(0, 0, 8));
            Mesh(lm, "EarLMesh", el);
            var er = Piv("EarR", body, V(0.13f, 0.52f, -0.02f));
            var rm = new ModelBuilder();
            rm.Tube(fur, P(V(0, -0.04f, 0), V(0.04f, 0.14f, 0), V(0.13f, 0.22f, 0.02f), V(0.24f, 0.15f, 0.05f), V(0.28f, 0.05f, 0.06f)), R(0.055f, 0.078f, 0.078f, 0.07f, 0.03f), 12);
            Mesh(rm, "EarRMesh", er);

            rig.body = body; rig.leftWing = el; rig.rightWing = er;
            rig.flapAngle = 6f; rig.flapSpeed = 3f; rig.bobAmp = 0.012f; rig.bobSpeed = 4f; rig.hop = 0.28f;
            rig.Init();
            return root;
        }

        /// <summary>ひよまる：たまごの殻をかぶった ひよこ</summary>
        static GameObject Chick()
        {
            var root = new GameObject("Chick");
            var rig = root.AddComponent<CreatureRig>();
            Color yellow = H("FFD94D"), light = H("FFEFA0"), orange = H("FF9A3C"), shell = H("FBF7EE");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(yellow, V(0, 0.33f, 0), V(0.6f, 0.58f, 0.57f));
            m.Soft(light, V(0, 0.23f, 0.09f), V(0.42f, 0.34f, 0.42f));
            m.Cone(orange, V(0, 0.335f, 0.32f), V(0.12f, 0.12f, 0.06f), V(90, 0, 0));
            m.Cone(H("E87F22"), V(0, 0.305f, 0.3f), V(0.09f, 0.09f, 0.04f), V(100, 0, 0));
            Blush(m, V(0, 0.31f, 0.235f), 0.19f, 0.1f);
            for (int s = -1; s <= 1; s += 2)
                for (int k = -1; k <= 1; k++)
                    m.Limb(orange, V(0.12f * s, 0.03f, 0.08f), V((0.12f + k * 0.055f) * s, 0.015f, 0.22f), 0.025f, 0.014f, 6);
            m.Limb(yellow, V(0, 0.36f, -0.24f), V(0, 0.47f, -0.38f), 0.09f, 0.02f, 8);
            // たまごの殻のぼうし（ふちは ギザギザ）
            m.Soft(shell, V(0, 0.5f, -0.02f), V(0.52f, 0.4f, 0.5f), V(-6, 0, 0));
            for (int k = 0; k < 11; k++)
            {
                float a = k * Mathf.PI * 2f / 11f;
                m.Cone(shell, V(Mathf.Sin(a) * 0.262f, 0.45f + Mathf.Cos(a) * 0.027f, Mathf.Cos(a) * 0.252f - 0.02f), V(0.15f, 0.13f, 0.035f), V(180, a * Mathf.Rad2Deg, 0));
            }
            m.Soft(H("CFE8C6"), V(-0.13f, 0.62f, 0.13f), V(0.09f, 0.07f, 0.09f));
            m.Soft(H("CFE8C6"), V(0.12f, 0.66f, 0.02f), V(0.07f, 0.05f, 0.07f));
            Mesh(m, "BodyMesh", body);
            rig.eyes = CuteEyes(body, V(0, 0.375f, 0.245f), 0.125f, 0.095f, H("6E4A2A"));

            Transform Wing(string n, float s)
            {
                var w = Piv(n, body, V(0.27f * s, 0.34f, 0));
                var wm = new ModelBuilder();
                wm.Soft(H("FFC93A"), V(0.06f * s, -0.05f, -0.01f), V(0.1f, 0.22f, 0.24f), V(0, 0, 24 * s));
                Mesh(wm, n + "Mesh", w);
                return w;
            }
            rig.body = body; rig.leftWing = Wing("WingL", -1); rig.rightWing = Wing("WingR", 1);
            rig.flapAngle = 14f; rig.flapSpeed = 9f; rig.bobAmp = 0.015f; rig.bobSpeed = 7f; rig.hop = 0.14f;
            rig.Init();
            return root;
        }

        /// <summary>マッシュボウ：いつも ごきげんな キノコ</summary>
        static GameObject Mushroom()
        {
            var root = new GameObject("Mushroom");
            var rig = root.AddComponent<CreatureRig>();
            Color cream = H("FFF0D6"), cap = H("E8503F"), brown = H("B07A4A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(cream, V(0, 0.29f, 0), V(0.46f, 0.6f, 0.43f));
            m.Soft(brown, V(-0.11f, 0.04f, 0.05f), V(0.16f, 0.1f, 0.22f));
            m.Soft(brown, V(0.11f, 0.04f, 0.05f), V(0.16f, 0.1f, 0.22f));
            m.Limb(cream, V(-0.2f, 0.25f, 0.02f), V(-0.31f, 0.33f, 0.07f), 0.045f, 0.05f);
            m.Limb(cream, V(0.2f, 0.25f, 0.02f), V(0.31f, 0.2f, 0.07f), 0.045f, 0.05f);
            Blush(m, V(0, 0.215f, 0.185f), 0.14f, 0.085f);
            m.Soft(H("7A2A22"), V(0, 0.205f, 0.21f), V(0.07f, 0.055f, 0.02f));
            m.Soft(H("FF8A8A"), V(0, 0.19f, 0.216f), V(0.045f, 0.025f, 0.015f));
            Mesh(m, "BodyMesh", body);
            rig.eyes = CuteEyes(body, V(0, 0.29f, 0.19f), 0.095f, 0.09f, H("7A4A3A"));

            var head = Piv("Cap", body, V(0, 0.5f, -0.02f));
            var c = new ModelBuilder();
            c.Soft(cap, V(0, 0.1f, 0), V(0.86f, 0.5f, 0.86f));
            c.Soft(H("FFE3C2"), V(0, 0.025f, 0), V(0.78f, 0.28f, 0.78f));
            for (int k = 0; k < 7; k++)
            {
                float el = k < 1 ? 85f : 38f, az = k * 60f + 20f;
                var d = V(Mathf.Cos(el * Mathf.Deg2Rad) * Mathf.Sin(az * Mathf.Deg2Rad), Mathf.Sin(el * Mathf.Deg2Rad), Mathf.Cos(el * Mathf.Deg2Rad) * Mathf.Cos(az * Mathf.Deg2Rad));
                c.Soft(White, V(d.x * 0.425f, 0.1f + d.y * 0.245f, d.z * 0.425f), V(0.17f, 0.05f, 0.17f) * (k % 2 == 0 ? 1f : 0.75f), V((90f - el) * 0.7f, az, 0));
            }
            Mesh(c, "CapMesh", head);
            rig.body = body; rig.head = head; rig.bobAmp = 0.02f; rig.bobSpeed = 6f; rig.hop = 0.16f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // ちょっと こわい
        // =====================================================================

        /// <summary>キバコウモリ：いたずらずきの コウモリ</summary>
        static GameObject Bat()
        {
            var root = new GameObject("FangBat");
            var rig = root.AddComponent<CreatureRig>();
            Color fur = H("6A4AA0"), dark = H("33205A"), skin = H("9C5CB8"), eye = H("FFD84A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(fur, V(0, 0.27f, 0), V(0.42f, 0.4f, 0.38f));
            m.Soft(H("8D70C4"), V(0, 0.19f, 0.07f), V(0.28f, 0.22f, 0.26f));
            for (int s = -1; s <= 1; s += 2)
            {
                m.Limb(fur, V(0.11f * s, 0.4f, 0), V(0.2f * s, 0.65f, -0.02f), 0.085f, 0.008f, 7);
                m.Limb(H("E58AB0"), V(0.118f * s, 0.42f, 0.035f), V(0.185f * s, 0.59f, 0.015f), 0.052f, 0.006f, 7);
                m.Glow(Prims.Smooth, eye, V(0.09f * s, 0.315f, 0.165f), V(0.11f, 0.085f, 0.05f), V(0, 18 * s, 22 * s));
                m.Soft(Black, V(0.082f * s, 0.313f, 0.19f), V(0.025f, 0.065f, 0.02f));
                m.Limb(dark, V(0.03f * s, 0.345f, 0.195f), V(0.15f * s, 0.395f, 0.15f), 0.014f, 0.02f, 5); // つりまゆ
                m.Cone(White, V(0.05f * s, 0.18f, 0.175f), V(0.035f, 0.08f, 0.035f), V(180, 0, 0));
                m.Limb(dark, V(0.07f * s, 0.1f, 0), V(0.08f * s, 0.02f, 0.03f), 0.018f, 0.01f, 5);
            }
            m.Soft(H("3A1030"), V(0, 0.215f, 0.17f), V(0.15f, 0.045f, 0.04f));
            m.Soft(H("D86A9A"), V(0, 0.265f, 0.2f), V(0.05f, 0.035f, 0.03f));
            Mesh(m, "BodyMesh", body);

            Transform Wing(string n, float s)
            {
                var w = Piv(n, body, V(0.16f * s, 0.31f, -0.02f));
                var wm = new ModelBuilder();
                Vector3 o = Vector3.zero, elbow = V(0.26f * s, 0.18f, 0), tip = V(0.72f * s, 0.06f, -0.04f);
                Vector3 f1 = V(0.52f * s, -0.2f, -0.05f), f2 = V(0.28f * s, -0.24f, -0.04f), f3 = V(0.05f * s, -0.16f, -0.02f);
                wm.Limb(dark, o, elbow, 0.025f, 0.018f, 6).Limb(dark, elbow, tip, 0.018f, 0.005f, 6);
                wm.Limb(dark, elbow, f1, 0.012f, 0.004f, 5).Limb(dark, elbow, f2, 0.012f, 0.004f, 5);
                wm.Skin(skin, elbow, tip, (tip + f1) * 0.5f + V(-0.05f * s, 0.05f, 0), f1, (f1 + f2) * 0.5f + V(0, 0.06f, 0), f2, (f2 + f3) * 0.5f + V(0, 0.05f, 0), f3, o);
                wm.Cone(White, elbow + V(0, 0.04f, 0), V(0.03f, 0.08f, 0.03f));
                Mesh(wm, n + "Mesh", w);
                return w;
            }
            rig.body = body; rig.leftWing = Wing("WingL", -1); rig.rightWing = Wing("WingR", 1);
            rig.flapAngle = 38f; rig.flapSpeed = 14f; rig.bobAmp = 0.05f; rig.bobSpeed = 4f;
            rig.Init();
            return root;
        }

        /// <summary>ゆらりび：ランタンをさげた さまよう おばけ（遠くから 青い火を とばす）</summary>
        static GameObject Ghost()
        {
            var root = new GameObject("Ghost");
            var rig = root.AddComponent<CreatureRig>();
            Color cloth = H("BFD6E6"), shade = H("88A6C0"), voidC = H("141A2C"), fire = H("55C8FF");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(cloth, P(V(0, 1.2f, 0), V(0, 1.12f, 0), V(0, 0.9f, 0), V(0, 0.65f, -0.02f), V(0, 0.42f, -0.06f), V(0.04f, 0.2f, -0.18f), V(0.1f, 0.08f, -0.36f)), R(0.06f, 0.2f, 0.29f, 0.3f, 0.24f, 0.13f, 0.015f), 14);
            for (int k = 0; k < 9; k++) // ぼろぼろの すそ
            {
                float a = k * Mathf.PI * 2f / 9f;
                var d = V(Mathf.Sin(a), 0, Mathf.Cos(a));
                float len = 0.26f + 0.1f * (k % 3);
                m.Limb(shade, V(0, 0.62f, -0.02f) + d * 0.24f, V(0, 0.62f - len, -0.06f) + d * 0.31f, 0.075f, 0.006f, 6);
            }
            m.Soft(voidC, V(0, 0.94f, 0.155f), V(0.4f, 0.38f, 0.29f)); // フードの中の闇
            m.Tube(shade, P(V(-0.21f, 0.8f, 0.2f), V(-0.24f, 0.98f, 0.19f), V(-0.14f, 1.14f, 0.18f), V(0, 1.2f, 0.17f), V(0.14f, 1.14f, 0.18f), V(0.24f, 0.98f, 0.19f), V(0.21f, 0.8f, 0.2f)), R(0.03f, 0.04f, 0.045f, 0.05f, 0.045f, 0.04f, 0.03f), 7);
            for (int s = -1; s <= 1; s += 2)
                m.Glow(Prims.Smooth, fire, V(0.08f * s, 0.96f, 0.285f), V(0.075f, 0.1f, 0.04f), V(0, 0, 14 * s));
            m.Tube(fire, P(V(-0.08f, 0.85f, 0.285f), V(-0.04f, 0.825f, 0.298f), V(0, 0.85f, 0.3f), V(0.04f, 0.825f, 0.298f), V(0.08f, 0.85f, 0.285f)), R(0.006f, 0.01f, 0.01f, 0.01f, 0.006f), 5, true);
            Mesh(m, "BodyMesh", body);

            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.24f * s, 0.8f, 0.05f));
                var am = new ModelBuilder();
                am.Tube(cloth, P(V(0, 0, 0), V(0.1f * s, -0.06f, 0.1f), V(0.12f * s, -0.08f, 0.28f)), R(0.09f, 0.085f, 0.1f), 9);
                am.Soft(voidC, V(0.12f * s, -0.08f, 0.3f), V(0.13f, 0.13f, 0.08f));
                for (int k = -1; k <= 1; k++)
                    am.Limb(cloth, V(0.12f * s + k * 0.04f, -0.09f, 0.32f), V(0.12f * s + k * 0.05f, -0.15f, 0.42f), 0.016f, 0.005f, 5);
                if (s > 0)
                {
                    Vector3 l = V(0.13f, -0.42f, 0.4f); // ランタン
                    am.Limb(H("4A3A2A"), V(0.12f, -0.12f, 0.4f), l + V(0, 0.13f, 0), 0.008f, 0.008f, 4);
                    am.Cone(H("4A3A2A"), l + V(0, 0.12f, 0), V(0.2f, 0.09f, 0.2f)).Cyl(H("4A3A2A"), l + V(0, -0.11f, 0), V(0.18f, 0.03f, 0.18f));
                    am.Glow(Prims.Gem, fire, l, V(0.14f, 0.2f, 0.14f)).Glow(Prims.Gem, White, l + V(0, -0.02f, 0), V(0.07f, 0.11f, 0.07f), V(0, 45, 0));
                    for (int k = 0; k < 4; k++)
                        am.Limb(H("4A3A2A"), l + V(k < 2 ? -0.07f : 0.07f, 0.09f, k % 2 == 0 ? -0.07f : 0.07f), l + V(k < 2 ? -0.07f : 0.07f, -0.1f, k % 2 == 0 ? -0.07f : 0.07f), 0.007f, 0.007f, 4);
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.07f; rig.bobSpeed = 2.4f;
            rig.Init();
            return root;
        }

        /// <summary>ゴブリン：こんぼうを持った小鬼</summary>
        static GameObject Goblin()
        {
            var root = new GameObject("Goblin");
            var rig = root.AddComponent<CreatureRig>();
            Color skin = H("7CA83C"), skinD = H("55802A"), cloth = H("7A4E2C"), eye = H("FFE14A");

            Transform Leg(string n, float x)
            {
                var l = Piv(n, root.transform, V(x, 0.45f, 0));
                var lm = new ModelBuilder();
                lm.Tube(skinD, P(V(0, 0.04f, 0), V(x * 0.2f, -0.2f, 0.05f), V(x * 0.1f, -0.38f, 0)), R(0.1f, 0.075f, 0.055f), 8);
                lm.Soft(skinD, V(x * 0.1f, -0.41f, 0.07f), V(0.14f, 0.09f, 0.28f));
                for (int k = -1; k <= 1; k++) lm.Cone(H("EDE6C0"), V(x * 0.1f + k * 0.04f, -0.42f, 0.21f), V(0.03f, 0.06f, 0.03f), V(90, 0, 0));
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            var legL = Leg("LegL", -0.13f);
            var legR = Leg("LegR", 0.13f);

            var body = Piv("Body", root.transform, V(0, 0.45f, 0));
            var m = new ModelBuilder();
            m.Soft(skin, V(0, 0.14f, 0.03f), V(0.46f, 0.42f, 0.42f));
            m.Soft(skin, V(0, 0.34f, 0), V(0.48f, 0.36f, 0.32f));
            m.Soft(H("A7C766"), V(0, 0.15f, 0.11f), V(0.32f, 0.34f, 0.3f));
            m.Tube(cloth, P(V(0, 0.07f, 0), V(0, -0.02f, 0), V(0, -0.14f, 0)), R(0.215f, 0.235f, 0.25f), 9);
            m.Tube(H("3A2616"), P(V(0, 0.07f, 0), V(0, 0.03f, 0)), R(0.24f, 0.24f), 12);
            m.Tube(cloth, P(V(-0.2f, 0.46f, 0.08f), V(-0.04f, 0.28f, 0.24f), V(0.17f, 0.08f, 0.2f)), R(0.035f, 0.035f, 0.035f), 6);
            m.Soft(H("EDE6D6"), V(0, 0.04f, 0.245f), V(0.12f, 0.11f, 0.05f)); // ほねの バックル
            m.Soft(Black, V(-0.025f, 0.05f, 0.27f), 0.025f).Soft(Black, V(0.025f, 0.05f, 0.27f), 0.025f);
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 0.5f, 0.03f));
            var h = new ModelBuilder();
            h.Soft(skin, V(0, 0.17f, 0), V(0.46f, 0.4f, 0.4f));
            h.Soft(skin, V(0, 0.07f, 0.08f), V(0.36f, 0.22f, 0.3f));
            h.Tube(skinD, P(V(0, 0.19f, 0.18f), V(0, 0.14f, 0.29f), V(0, 0.08f, 0.34f)), R(0.035f, 0.05f, 0.02f), 7);
            h.Tube(H("4A1A1A"), P(V(-0.13f, 0.07f, 0.19f), V(-0.05f, 0.035f, 0.235f), V(0.05f, 0.035f, 0.235f), V(0.13f, 0.07f, 0.19f)), R(0.008f, 0.018f, 0.018f, 0.008f), 6);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Tube(skin, P(V(0.18f * s, 0.18f, 0), V(0.34f * s, 0.24f, -0.03f), V(0.52f * s, 0.33f, -0.1f)), R(0.07f, 0.075f, 0.008f), 7);
                h.Tube(H("C98A6A"), P(V(0.2f * s, 0.185f, 0.035f), V(0.34f * s, 0.24f, 0.015f), V(0.46f * s, 0.3f, -0.05f)), R(0.035f, 0.045f, 0.006f), 6);
                h.Glow(Prims.Smooth, eye, V(0.1f * s, 0.2f, 0.17f), V(0.115f, 0.085f, 0.06f), V(0, 14 * s, 12 * s));
                h.Soft(Black, V(0.092f * s, 0.197f, 0.2f), V(0.035f, 0.045f, 0.02f));
                h.Limb(skinD, V(0.03f * s, 0.23f, 0.2f), V(0.18f * s, 0.285f, 0.14f), 0.026f, 0.022f, 6);
                h.Cone(White, V(0.075f * s, 0.065f, 0.225f), V(0.035f, 0.08f, 0.035f));
            }
            for (int k = 0; k < 4; k++) h.Limb(H("3A2616"), V(0, 0.35f - k * 0.03f, -0.02f - k * 0.05f), V(0, 0.47f - k * 0.04f, -0.08f - k * 0.08f), 0.03f, 0.004f, 5);
            Mesh(h, "HeadMesh", head);

            Transform Arm(string n, float s, bool club)
            {
                var a = Piv(n, body, V(0.24f * s, 0.42f, 0));
                var am = new ModelBuilder();
                am.Tube(skin, P(V(0, 0, 0), V(0.07f * s, -0.2f, -0.02f), V(0.05f * s, -0.4f, 0.08f)), R(0.085f, 0.055f, 0.06f), 8);
                am.Soft(skin, V(0.05f * s, -0.43f, 0.1f), S(0.14f));
                if (club)
                {
                    am.Tube(Wood, P(V(0.05f, -0.45f, -0.06f), V(0.05f, -0.42f, 0.2f), V(0.05f, -0.36f, 0.5f), V(0.05f, -0.33f, 0.62f)), R(0.03f, 0.04f, 0.1f, 0.085f), 7);
                    for (int k = 0; k < 6; k++)
                    {
                        float q = k * Mathf.PI / 3f;
                        am.Cone(SteelDark, V(0.05f + Mathf.Cos(q) * 0.11f, -0.35f + Mathf.Sin(q) * 0.11f, 0.5f + (k % 2) * 0.06f), V(0.04f, 0.09f, 0.04f), V(0, 0, q * Mathf.Rad2Deg - 90f));
                    }
                }
                else for (int k = -1; k <= 1; k++) am.Cone(H("EDE6C0"), V(-0.05f + k * 0.035f, -0.5f, 0.13f), V(0.025f, 0.07f, 0.025f), V(160, 0, 0));
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1, false); rig.rightArm = Arm("ArmR", 1, true);
            rig.legs = new[] { legL, legR }; rig.bobAmp = 0.015f; rig.bobSpeed = 6f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // こわい
        // =====================================================================

        /// <summary>かげオオカミ：逆立つ毛と 赤い目の 大きなオオカミ</summary>
        static GameObject Wolf()
        {
            var root = new GameObject("ShadowWolf");
            var rig = root.AddComponent<CreatureRig>();
            Color fur = H("2B3040"), dark = H("171A25"), light = H("4B546B"), eye = H("FF3B30"), bone = H("E9E2CF");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(fur, P(V(0, 0.72f, -0.62f), V(0, 0.76f, -0.45f), V(0, 0.74f, -0.1f), V(0, 0.82f, 0.25f), V(0, 0.92f, 0.52f)), R(0.1f, 0.2f, 0.19f, 0.29f, 0.2f), 9);
            for (int k = 0; k < 9; k++) // 背中の逆毛
            {
                float z = 0.55f - k * 0.13f, y = 0.98f + (k < 4 ? 0.1f - k * 0.03f : -0.05f - (k - 4) * 0.012f);
                for (int s = -1; s <= 1; s++)
                    m.Limb(s == 0 ? dark : fur, V(s * 0.1f, y - 0.06f, z), V(s * 0.2f, y + (s == 0 ? 0.24f : 0.13f) - k * 0.012f, z - 0.2f), 0.07f, 0.004f, 5);
            }
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) m.Limb(light, V(0.12f * s, 0.75f - k * 0.05f, 0.42f - k * 0.1f), V(0.25f * s, 0.52f - k * 0.02f, 0.46f - k * 0.12f), 0.08f, 0.005f, 5);
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 0.98f, 0.62f));
            var h = new ModelBuilder();
            h.Tube(fur, P(V(0, -0.02f, -0.14f), V(0, 0.03f, 0.05f), V(0, 0.0f, 0.22f), V(0, -0.04f, 0.46f)), R(0.17f, 0.18f, 0.115f, 0.06f), 8);
            h.Soft(Black, V(0, -0.02f, 0.5f), V(0.08f, 0.06f, 0.06f));
            h.Tube(H("7A1020"), P(V(0, -0.1f, 0.05f), V(0, -0.11f, 0.38f)), R(0.07f, 0.03f), 6);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Tube(fur, P(V(0.11f * s, 0.13f, 0), V(0.15f * s, 0.27f, -0.05f), V(0.17f * s, 0.4f, -0.16f)), R(0.07f, 0.05f, 0.004f), 5);
                h.Glow(Prims.Gem, eye, V(0.1f * s, 0.075f, 0.165f), V(0.1f, 0.045f, 0.06f), V(0, 25 * s, 25 * s));
                h.Limb(dark, V(0.03f * s, 0.095f, 0.2f), V(0.16f * s, 0.155f, 0.08f), 0.03f, 0.035f, 5);
                for (int k = 0; k < 4; k++) h.Cone(bone, V((0.055f - k * 0.005f) * s, -0.105f, 0.44f - k * 0.075f), V(0.03f, k == 0 ? 0.13f : 0.07f, 0.03f), V(180, 0, 0));
                h.Limb(light, V(0.13f * s, -0.02f, -0.02f), V(0.27f * s, -0.12f, -0.16f), 0.08f, 0.005f, 5);
            }
            Mesh(h, "HeadMesh", head);
            var jaw = Piv("Jaw", head, V(0, -0.1f, 0.05f));
            var j = new ModelBuilder();
            j.Tube(dark, P(V(0, 0, 0), V(0, -0.11f, 0.2f), V(0, -0.15f, 0.34f)), R(0.08f, 0.05f, 0.025f), 6);
            j.Soft(H("C2384A"), V(0, -0.075f, 0.2f), V(0.07f, 0.02f, 0.24f), V(24, 0, 0));
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) j.Cone(bone, V(0.035f * s, -0.075f + k * 0.03f, 0.31f - k * 0.08f), V(0.025f, k == 0 ? 0.11f : 0.06f, 0.025f));
            Mesh(j, "JawMesh", jaw);

            var legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float s = i % 2 == 0 ? -1 : 1;
                bool front = i < 2;
                legs[i] = Piv("Leg" + i, body, V(0.17f * s, 0.7f, front ? 0.33f : -0.45f));
                var l = new ModelBuilder();
                if (front) l.Tube(fur, P(V(0, 0.05f, 0), V(0.03f * s, -0.3f, -0.05f), V(0.02f * s, -0.62f, 0.02f)), R(0.13f, 0.065f, 0.045f), 7);
                else l.Tube(fur, P(V(0, 0.08f, 0), V(0.04f * s, -0.2f, 0.09f), V(0.03f * s, -0.4f, -0.12f), V(0.02f * s, -0.63f, -0.02f)), R(0.15f, 0.1f, 0.05f, 0.045f), 7);
                l.Soft(dark, V(0.02f * s, -0.66f, 0.05f), V(0.14f, 0.09f, 0.2f));
                for (int k = -1; k <= 1; k++) l.Cone(bone, V(0.02f * s + k * 0.045f, -0.67f, 0.17f), V(0.03f, 0.09f, 0.03f), V(100, 0, 0));
                Mesh(l, "LegMesh" + i, legs[i]);
            }
            var tail = Piv("Tail", body, V(0, 0.76f, -0.62f));
            var t = new ModelBuilder();
            t.Tube(fur, P(V(0, 0, 0.05f), V(0, 0.03f, -0.2f), V(0, -0.05f, -0.42f), V(0, -0.02f, -0.66f)), R(0.06f, 0.12f, 0.12f, 0.005f), 7);
            t.Limb(dark, V(0, 0.05f, -0.25f), V(0, 0.14f, -0.5f), 0.07f, 0.004f, 5);
            Mesh(t, "TailMesh", tail);

            rig.body = body; rig.head = head; rig.jaw = jaw; rig.legs = legs; rig.tail = tail;
            rig.legSwing = 35f; rig.legSpeed = 12f; rig.bobAmp = 0.015f; rig.tailSwing = 16f;
            rig.Init();
            return root;
        }

        /// <summary>ほねのけんし：古い遺跡をまもる 骸骨の剣士</summary>
        static GameObject Skeleton()
        {
            var root = new GameObject("Skeleton");
            var rig = root.AddComponent<CreatureRig>();
            Color bone = H("DDD3B8"), boneD = H("A99C7C"), eye = H("FF4A2A"), rust = H("8A6A52"), cape = H("4A1F2A");

            Transform Leg(string n, float s)
            {
                var l = Piv(n, root.transform, V(0.12f * s, 0.92f, 0));
                var lm = new ModelBuilder();
                lm.Tube(bone, P(V(0, 0.02f, 0), V(0, -0.05f, 0), V(0.02f * s, -0.38f, 0.03f), V(0.02f * s, -0.44f, 0.03f)), R(0.055f, 0.032f, 0.03f, 0.055f), 6);
                lm.Tube(bone, P(V(0.02f * s, -0.47f, 0.03f), V(0.02f * s, -0.55f, 0.02f), V(0.02f * s, -0.86f, -0.02f)), R(0.05f, 0.03f, 0.032f), 6);
                for (int k = -1; k <= 1; k++) lm.Limb(boneD, V(0.02f * s, -0.88f, -0.02f), V(0.02f * s + k * 0.045f, -0.9f, 0.19f), 0.028f, 0.012f, 5);
                lm.Tube(rust, P(V(0.02f * s, -0.52f, 0.03f), V(0.02f * s, -0.76f, 0)), R(0.065f, 0.055f), 6); // すねあて
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            var legL = Leg("LegL", -1);
            var legR = Leg("LegR", 1);

            var body = Piv("Body", root.transform, V(0, 0.92f, 0));
            var m = new ModelBuilder();
            m.Tube(bone, P(V(-0.17f, 0.07f, 0), V(-0.08f, 0, 0.02f), V(0.08f, 0, 0.02f), V(0.17f, 0.07f, 0)), R(0.05f, 0.06f, 0.06f, 0.05f), 7);
            for (int k = 0; k < 8; k++) m.Soft(boneD, V(0, 0.07f + k * 0.075f, -0.05f), V(0.085f, 0.055f, 0.085f));
            for (int k = 0; k < 5; k++)
            {
                float y = 0.28f + k * 0.075f, w = 0.17f + (k < 3 ? k * 0.022f : 0.044f - (k - 2) * 0.015f);
                for (int s = -1; s <= 1; s += 2)
                    m.Tube(bone, P(V(0.02f * s, y + 0.03f, -0.07f), V(w * 0.85f * s, y + 0.035f, -0.06f), V(w * s, y, 0.05f), V(w * 0.6f * s, y - 0.035f, 0.14f), V(0.03f * s, y - 0.03f, 0.16f)), R(0.014f, 0.018f, 0.019f, 0.017f, 0.013f), 5);
            }
            m.Limb(bone, V(0, 0.62f, 0.13f), V(0, 0.28f, 0.165f), 0.026f, 0.016f, 5);
            m.Tube(bone, P(V(-0.25f, 0.65f, 0), V(0, 0.63f, 0.09f), V(0.25f, 0.65f, 0)), R(0.022f, 0.02f, 0.022f), 5);
            m.Add(Prims.Lumpy(1), rust, V(-0.27f, 0.68f, 0), V(0.26f, 0.2f, 0.27f)); // 肩当て
            m.Cone(rust, V(-0.31f, 0.81f, 0), V(0.08f, 0.17f, 0.08f), V(0, 0, 22));
            m.Skin(cape, V(0, 0.68f, -0.11f), V(-0.27f, 0.68f, -0.08f), V(-0.35f, 0.2f, -0.2f), V(-0.33f, -0.38f, -0.28f), V(-0.22f, -0.2f, -0.26f), V(-0.12f, -0.5f, -0.31f), V(0, -0.26f, -0.27f), V(0.1f, -0.42f, -0.3f), V(0.2f, -0.14f, -0.25f), V(0.32f, -0.3f, -0.27f), V(0.33f, 0.2f, -0.2f), V(0.25f, 0.68f, -0.08f));
            m.Tube(rust, P(V(0, 0.08f, 0), V(0, 0.02f, 0)), R(0.2f, 0.2f), 8);
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 0.72f, 0));
            var h = new ModelBuilder();
            h.Limb(boneD, V(0, -0.04f, -0.03f), V(0, 0.08f, -0.01f), 0.035f, 0.035f, 6);
            h.Soft(bone, V(0, 0.22f, -0.01f), V(0.27f, 0.27f, 0.31f));
            h.Soft(bone, V(0, 0.12f, 0.07f), V(0.2f, 0.17f, 0.18f));
            h.Soft(Black, V(0, 0.125f, 0.155f), V(0.03f, 0.05f, 0.03f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Soft(Black, V(0.062f * s, 0.195f, 0.12f), V(0.09f, 0.085f, 0.07f), V(0, 0, 14 * s));
                h.Glow(Prims.Smooth, eye, V(0.062f * s, 0.195f, 0.15f), S(0.032f));
                h.Soft(bone, V(0.09f * s, 0.13f, 0.1f), V(0.07f, 0.045f, 0.09f));
            }
            for (int k = 0; k < 6; k++) h.Box(White, V(-0.05f + k * 0.02f, 0.05f, 0.152f), V(0.016f, 0.035f, 0.015f));
            h.Tube(rust, P(V(0, 0.27f, -0.01f), V(0, 0.33f, -0.01f), V(0, 0.4f, -0.02f)), R(0.155f, 0.13f, 0.03f), 8); // さびた兜
            for (int s = -1; s <= 1; s += 2) h.Tube(boneD, P(V(0.13f * s, 0.3f, 0), V(0.25f * s, 0.36f, 0.01f), V(0.29f * s, 0.5f, 0.05f)), R(0.04f, 0.03f, 0.004f), 6);
            Mesh(h, "HeadMesh", head);
            var jaw = Piv("Jaw", head, V(0, 0.09f, 0.02f));
            var j = new ModelBuilder();
            j.Tube(bone, P(V(-0.085f, 0, 0), V(-0.065f, -0.075f, 0.08f), V(0, -0.09f, 0.135f), V(0.065f, -0.075f, 0.08f), V(0.085f, 0, 0)), R(0.015f, 0.022f, 0.026f, 0.022f, 0.015f), 6);
            for (int k = 0; k < 5; k++) j.Box(White, V(-0.04f + k * 0.02f, -0.06f, 0.13f), V(0.015f, 0.03f, 0.014f));
            Mesh(j, "JawMesh", jaw);
            rig.jawOpen = 6f;

            Transform Arm(string n, float s, bool sword)
            {
                var a = Piv(n, body, V(0.26f * s, 0.63f, 0));
                var am = new ModelBuilder();
                am.Tube(bone, P(V(0, 0.02f, 0), V(0.01f * s, -0.05f, 0), V(0.04f * s, -0.3f, -0.02f)), R(0.05f, 0.027f, 0.035f), 6);
                am.Tube(bone, P(V(0.04f * s, -0.32f, -0.02f), V(0.03f * s, -0.58f, 0.09f)), R(0.032f, 0.022f), 6);
                am.Soft(boneD, V(0.03f * s, -0.62f, 0.11f), V(0.075f, 0.085f, 0.075f));
                if (sword)
                {
                    Vector3 g = V(0.03f, -0.62f, 0.12f);
                    am.Limb(H("3A2616"), g + V(0, 0, -0.12f), g + V(0, 0.01f, 0.08f), 0.018f, 0.018f, 6);
                    am.Box(rust, g + V(0, 0.01f, 0.1f), V(0.045f, 0.2f, 0.035f), V(-4, 0, 0));
                    am.Skin(H("9A8F86"), g + V(0, 0.045f, 0.1f), g + V(0, 0.075f, 0.45f), g + V(0, 0.05f, 0.6f), g + V(0, 0.09f, 0.75f), g + V(0, 0.09f, 1.0f), g + V(0, -0.02f, 0.7f), g + V(0, 0.0f, 0.52f), g + V(0, -0.035f, 0.1f));
                }
                else
                {
                    Vector3 c = V(-0.05f, -0.55f, 0.16f); // われた 丸盾
                    am.Cyl(rust, c, V(0.46f, 0.04f, 0.46f), V(90, -20, 0)).Soft(SteelDark, c + V(-0.01f, 0, 0.03f), V(0.13f, 0.13f, 0.1f));
                    for (int k = 0; k < 3; k++) am.Limb(Black, c + V(0.03f + k * 0.05f, 0.05f + k * 0.03f, 0.03f), c + V(0.07f + k * 0.05f, 0.11f + k * 0.02f, 0.045f), 0.006f, 0.004f, 4);
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.jaw = jaw; rig.leftArm = Arm("ArmL", -1, false); rig.rightArm = Arm("ArmR", 1, true);
            rig.legs = new[] { legL, legR }; rig.bobAmp = 0.01f; rig.bobSpeed = 3f; rig.legSwing = 26f; rig.legSpeed = 7f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // 中ボス
        // =====================================================================

        /// <summary>ヒトツメオーガ：影の森の主。身長 2.9m の一つ目の巨人</summary>
        static GameObject Ogre()
        {
            var root = new GameObject("Ogre");
            var rig = root.AddComponent<CreatureRig>();
            Color skin = H("7C5A86"), dark = H("523A5E"), belly = H("A98A9E"), bone = H("EDE2C8"), hide = H("4A3322");

            Transform Leg(string n, float s)
            {
                var l = Piv(n, root.transform, V(0.42f * s, 0.95f, 0));
                var lm = new ModelBuilder();
                lm.Tube(skin, P(V(0, 0.15f, 0), V(0.05f * s, -0.35f, 0.06f), V(0.03f * s, -0.75f, 0)), R(0.36f, 0.27f, 0.2f), 9);
                lm.Soft(dark, V(0.03f * s, -0.85f, 0.12f), V(0.44f, 0.24f, 0.62f));
                for (int k = -1; k <= 1; k++) lm.Cone(bone, V(0.03f * s + k * 0.13f, -0.87f, 0.45f), V(0.1f, 0.16f, 0.08f), V(95, 0, 0));
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            var legL = Leg("LegL", -1);
            var legR = Leg("LegR", 1);

            var body = Piv("Body", root.transform, V(0, 0.95f, 0));
            var m = new ModelBuilder();
            m.Soft(skin, V(0, 0.4f, 0.05f), V(1.35f, 1.15f, 1.15f));
            m.Soft(belly, V(0, 0.36f, 0.2f), V(1.02f, 0.92f, 0.95f));
            m.Soft(dark, V(0, 0.34f, 0.675f), V(0.09f, 0.07f, 0.03f));
            m.Soft(skin, V(0, 0.98f, -0.05f), V(1.5f, 0.85f, 0.9f));
            m.Tube(hide, P(V(0, 0.12f, 0.02f), V(0, -0.08f, 0.02f), V(0, -0.32f, 0.02f)), R(0.62f, 0.64f, 0.6f), 11);
            for (int k = 0; k < 10; k++)
            {
                float a = k * Mathf.PI / 5f;
                m.Limb(hide, V(Mathf.Sin(a) * 0.5f, -0.25f, Mathf.Cos(a) * 0.5f), V(Mathf.Sin(a) * 0.56f, -0.55f - 0.1f * (k % 2), Mathf.Cos(a) * 0.56f), 0.17f, 0.01f, 5);
            }
            m.Soft(bone, V(0, 0.02f, 0.66f), V(0.24f, 0.24f, 0.14f)).Soft(Black, V(-0.05f, 0.04f, 0.72f), 0.06f).Soft(Black, V(0.05f, 0.04f, 0.72f), 0.06f);
            m.Tube(H("8A6A4A"), P(V(-0.62f, 1.22f, 0.2f), V(-0.2f, 0.92f, 0.62f), V(0.3f, 0.6f, 0.68f), V(0.62f, 0.2f, 0.32f)), R(0.05f, 0.05f, 0.05f, 0.05f), 6);
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) m.Limb(bone, V((0.46f + k * 0.12f) * s, 1.24f - k * 0.05f, -0.12f), V((0.52f + k * 0.2f) * s, 1.55f - k * 0.1f, -0.28f), 0.075f, 0.005f, 6);
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 1.25f, 0.32f));
            var h = new ModelBuilder();
            h.Soft(skin, V(0, 0.22f, 0), V(0.72f, 0.7f, 0.66f));
            h.Soft(skin, V(0, 0.0f, 0.12f), V(0.7f, 0.42f, 0.6f));
            h.Soft(H("F3E6B8"), V(0, 0.27f, 0.24f), V(0.36f, 0.3f, 0.24f)); // 一つ目
            h.Glow(Prims.Smooth, H("FF6A1A"), V(0, 0.265f, 0.325f), V(0.17f, 0.18f, 0.09f));
            h.Soft(Black, V(0, 0.265f, 0.365f), V(0.05f, 0.14f, 0.04f));
            h.Tube(dark, P(V(-0.26f, 0.42f, 0.2f), V(0, 0.385f, 0.36f), V(0.26f, 0.42f, 0.2f)), R(0.07f, 0.085f, 0.07f), 7);
            h.Tube(dark, P(V(-0.2f, 0.13f, 0.27f), V(0, 0.115f, 0.35f), V(0.2f, 0.13f, 0.27f)), R(0.03f, 0.045f, 0.03f), 6);
            h.Tube(H("3A0E18"), P(V(-0.27f, -0.02f, 0.3f), V(0, -0.055f, 0.42f), V(0.27f, -0.02f, 0.3f)), R(0.03f, 0.055f, 0.03f), 7);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Tube(bone, P(V(0.19f * s, -0.07f, 0.33f), V(0.24f * s, 0.05f, 0.42f), V(0.22f * s, 0.2f, 0.42f)), R(0.05f, 0.042f, 0.004f), 7);
                h.Tube(bone, P(V(0.26f * s, 0.42f, 0), V(0.5f * s, 0.52f, 0.03f), V(0.6f * s, 0.78f, 0.12f)), R(0.1f, 0.075f, 0.005f), 8);
                h.Tube(skin, P(V(0.33f * s, 0.2f, -0.02f), V(0.52f * s, 0.18f, -0.08f)), R(0.09f, 0.01f), 6);
                for (int k = 0; k < 2; k++) h.Cone(bone, V((0.05f + k * 0.07f) * s, -0.045f, 0.435f - k * 0.03f), V(0.05f, 0.07f, 0.04f), V(180, 0, 0));
            }
            Mesh(h, "HeadMesh", head);

            Transform Arm(string n, float s, bool club)
            {
                var a = Piv(n, body, V(0.74f * s, 1.02f, 0));
                var am = new ModelBuilder();
                am.Soft(skin, V(0, 0, 0), S(0.55f));
                am.Tube(skin, P(V(0, 0.05f, 0), V(0.14f * s, -0.5f, -0.02f), V(0.1f * s, -0.85f, 0.15f), V(0.06f * s, -1.1f, 0.24f)), R(0.24f, 0.19f, 0.22f, 0.15f), 9);
                am.Soft(dark, V(0.05f * s, -1.18f, 0.28f), V(0.36f, 0.34f, 0.36f));
                am.Tube(hide, P(V(0.09f * s, -0.88f, 0.16f), V(0.07f * s, -1.04f, 0.22f)), R(0.235f, 0.19f), 9);
                if (club)
                {
                    am.Tube(H("6B4A2E"), P(V(0.05f, -1.22f, -0.1f), V(0.05f, -1.18f, 0.35f), V(0.05f, -1.08f, 0.9f), V(0.05f, -1.0f, 1.35f), V(0.05f, -0.98f, 1.5f)), R(0.07f, 0.09f, 0.17f, 0.25f, 0.18f), 8);
                    for (int k = 0; k < 10; k++)
                    {
                        float q = k * Mathf.PI * 0.4f, z = 1.0f + (k / 5) * 0.28f;
                        am.Cone(SteelDark, V(0.05f + Mathf.Cos(q) * 0.27f, -1.05f + Mathf.Sin(q) * 0.27f, z), V(0.1f, 0.2f, 0.1f), V(0, 0, q * Mathf.Rad2Deg - 90f));
                    }
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1, false); rig.rightArm = Arm("ArmR", 1, true);
            rig.legs = new[] { legL, legR }; rig.bobAmp = 0.03f; rig.bobSpeed = 2.2f; rig.legSwing = 20f; rig.legSpeed = 4.5f;
            rig.Init();
            return root;
        }

        /// <summary>いわゴーレム：遺跡で ねむっていた 岩の巨人。コアが あかく光る</summary>
        static GameObject Golem()
        {
            var root = new GameObject("Golem");
            var rig = root.AddComponent<CreatureRig>();
            Color rock = H("7B7F86"), dark = H("54585F"), moss = H("5E7F3A"), core = H("FF7A1F");

            Transform Leg(string n, float s)
            {
                var l = Piv(n, root.transform, V(0.48f * s, 1.05f, 0));
                var lm = new ModelBuilder();
                lm.Add(Prims.Rock(0), rock, V(0, -0.2f, 0), V(0.8f, 0.9f, 0.8f));
                lm.Glow(Prims.Smooth, core, V(0, -0.56f, 0.02f), V(0.32f, 0.2f, 0.32f));
                lm.Add(Prims.Rock(1), dark, V(0.02f * s, -0.82f, 0.08f), V(0.95f, 0.62f, 1.1f));
                Mesh(lm, n + "Mesh", l);
                return l;
            }
            var legL = Leg("LegL", -1);
            var legR = Leg("LegR", 1);

            var body = Piv("Body", root.transform, V(0, 1.05f, 0));
            var m = new ModelBuilder();
            m.Add(Prims.Rock(2), dark, V(0, 0.22f, 0), V(1.25f, 0.85f, 0.95f));
            m.Add(Prims.Rock(3), rock, V(0, 1.05f, -0.05f), V(2.2f, 1.5f, 1.35f));
            m.Add(Prims.Rock(1), rock, V(-0.75f, 1.55f, -0.1f), V(1.0f, 0.85f, 1.0f), V(20, 40, 0));
            m.Add(Prims.Rock(0), rock, V(0.78f, 1.55f, -0.1f), V(1.05f, 0.9f, 1.0f), V(0, 100, 15));
            m.Add(Prims.Lumpy(0), moss, V(-0.8f, 1.88f, -0.1f), V(0.85f, 0.3f, 0.8f));
            m.Add(Prims.Lumpy(2), moss, V(0.55f, 1.86f, -0.3f), V(0.7f, 0.28f, 0.6f));
            // 胸のコアと、体じゅうに走る光るひび
            m.Glow(Prims.Gem, core, V(0, 1.02f, 0.58f), V(0.46f, 0.6f, 0.34f));
            for (int k = 0; k < 6; k++)
            {
                float a = (k * 60f + 25f) * Mathf.Deg2Rad;
                Vector3 d = V(Mathf.Cos(a), Mathf.Sin(a) * 0.8f, 0);
                m.Tube(core, P(V(0, 1.02f, 0.58f) + d * 0.2f, V(0, 1.02f, 0.545f) + d * 0.36f + V(0.05f, 0.03f, 0), V(0, 1.02f, 0.42f) + d * 0.6f), R(0.028f, 0.03f, 0.008f), 4, true);
            }
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 1.72f, 0.28f));
            var h = new ModelBuilder();
            h.Add(Prims.Rock(1), rock, V(0, 0.2f, 0), V(0.85f, 0.72f, 0.8f), V(0, 30, 0));
            h.Box(dark, V(0, 0.33f, 0.3f), V(0.66f, 0.15f, 0.28f), V(10, 0, 0));
            h.Box(dark, V(0, 0.0f, 0.28f), V(0.56f, 0.18f, 0.32f), V(-6, 0, 0));
            h.Box(Black, V(0, 0.17f, 0.3f), V(0.56f, 0.2f, 0.14f));
            h.Glow(Prims.Gem, core, V(-0.14f, 0.185f, 0.375f), V(0.17f, 0.1f, 0.08f), V(0, 0, -14));
            h.Glow(Prims.Gem, core, V(0.14f, 0.185f, 0.375f), V(0.17f, 0.1f, 0.08f), V(0, 0, 14));
            h.Add(Prims.Lumpy(1), moss, V(0.05f, 0.53f, -0.08f), V(0.6f, 0.22f, 0.55f));
            Mesh(h, "HeadMesh", head);

            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(1.12f * s, 1.42f, 0));
                var am = new ModelBuilder();
                am.Add(Prims.Rock(2), dark, V(0.08f * s, -0.32f, 0), V(0.62f, 0.85f, 0.62f));
                am.Glow(Prims.Smooth, core, V(0.12f * s, -0.72f, 0.04f), V(0.28f, 0.24f, 0.28f));
                am.Add(Prims.Rock(0), rock, V(0.14f * s, -1.15f, 0.1f), V(0.88f, 1.0f, 0.88f), V(0, 50 * s, 0));
                am.Add(Prims.Rock(3), dark, V(0.14f * s, -1.68f, 0.16f), V(0.95f, 0.75f, 0.95f), V(0, 20, 0));
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1); rig.bothArms = true;
            rig.legs = new[] { legL, legR }; rig.bobAmp = 0.025f; rig.bobSpeed = 1.6f; rig.legSwing = 16f; rig.legSpeed = 3.5f;
            rig.Init();
            return root;
        }

        // =====================================================================
        // ボス
        // =====================================================================

        /// <summary>エンバードレイク：星のクリスタルを うばった 炎の竜</summary>
        static GameObject Drake()
        {
            var root = new GameObject("EmberDrake");
            var rig = root.AddComponent<CreatureRig>();
            Color red = H("8E1B18"), dark = H("3E0E10"), belly = H("E0A24A"), horn = H("E6D9BE"), wing = H("C9462A"), eye = H("FFD23A"), ember = H("FF6A1A");

            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Tube(red, P(V(0, 1.75f, -1.5f), V(0, 1.85f, -0.9f), V(0, 1.9f, 0), V(0, 2.1f, 0.8f), V(0, 2.4f, 1.45f)), R(0.45f, 0.85f, 0.95f, 0.98f, 0.5f), 11);
            // 腹側の明るい甲羅
            m.Tube(belly, P(V(0, 1.52f, -1.35f), V(0, 1.42f, -0.8f), V(0, 1.38f, 0), V(0, 1.6f, 0.85f), V(0, 2.05f, 1.45f)), R(0.28f, 0.52f, 0.55f, 0.68f, 0.5f), 10);
            for (int k = 0; k < 9; k++) // 背びれ
            {
                float z = 1.35f - k * 0.34f, y = k < 3 ? 2.95f - k * 0.02f : 2.85f - (k - 3) * 0.085f;
                m.Skin(k % 2 == 0 ? ember : horn, V(0, y - 0.35f, z + 0.18f), V(0, y + 0.42f - Mathf.Abs(k - 3) * 0.04f, z - 0.28f), V(0, y - 0.38f, z - 0.2f));
                m.Limb(dark, V(0, y - 0.3f, z + 0.16f), V(0, y + 0.45f - Mathf.Abs(k - 3) * 0.04f, z - 0.29f), 0.07f, 0.005f, 5);
            }
            Mesh(m, "TorsoMesh", body);

            var legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float s = i % 2 == 0 ? -1 : 1;
                bool front = i < 2;
                legs[i] = Piv("Leg" + i, body, V(0.8f * s, 1.65f, front ? 0.85f : -0.85f));
                var l = new ModelBuilder();
                if (front) l.Tube(red, P(V(-0.1f * s, 0.1f, 0), V(0.2f * s, -0.45f, -0.15f), V(0.12f * s, -1.0f, 0.12f), V(0.1f * s, -1.45f, 0.1f)), R(0.45f, 0.3f, 0.19f, 0.17f), 9);
                else l.Tube(red, P(V(-0.1f * s, 0.1f, 0), V(0.22f * s, -0.45f, 0.25f), V(0.14f * s, -0.95f, -0.15f), V(0.1f * s, -1.45f, 0.05f)), R(0.52f, 0.42f, 0.2f, 0.18f), 9);
                l.Soft(dark, V(0.1f * s, -1.52f, 0.2f), V(0.52f, 0.26f, 0.66f));
                for (int c = -1; c <= 1; c++)
                    l.Tube(horn, P(V((0.1f + c * 0.16f) * s, -1.48f, 0.42f), V((0.1f + c * 0.19f) * s, -1.46f, 0.6f), V((0.1f + c * 0.2f) * s, -1.62f, 0.75f)), R(0.075f, 0.055f, 0.004f), 6);
                l.Limb(horn, V(0.22f * s, front ? -0.45f : -0.9f, -0.25f), V(0.32f * s, front ? -0.3f : -0.75f, -0.65f), 0.1f, 0.005f, 6);
                Mesh(l, "LegMesh" + i, legs[i]);
            }

            var neck = Piv("Neck", body, V(0, 2.3f, 1.3f));
            var nm = new ModelBuilder();
            nm.Tube(red, P(V(0, -0.05f, -0.1f), V(0, 0.45f, 0.4f), V(0, 0.95f, 0.62f), V(0, 1.4f, 0.95f)), R(0.56f, 0.44f, 0.36f, 0.34f), 10);
            nm.Tube(belly, P(V(0, -0.2f, 0.08f), V(0, 0.32f, 0.56f), V(0, 0.83f, 0.78f), V(0, 1.25f, 1.05f)), R(0.45f, 0.33f, 0.265f, 0.24f), 10);
            for (int k = 0; k < 6; k++) nm.Limb(H("B87A32"), V(-0.2f + k * 0.012f, 0.06f + k * 0.2f, 0.66f + k * 0.095f + (k == 1 ? 0.05f : 0)), V(0.2f - k * 0.012f, 0.06f + k * 0.2f, 0.66f + k * 0.095f + (k == 1 ? 0.05f : 0)), 0.035f, 0.035f, 5);
            for (int k = 0; k < 5; k++) nm.Limb(dark, V(0, 0.5f + k * 0.22f, 0.08f + k * 0.14f), V(0, 0.78f + k * 0.24f, -0.3f + k * 0.14f), 0.11f, 0.005f, 5);
            Mesh(nm, "NeckMesh", neck);

            var head = Piv("Head", neck, V(0, 1.4f, 1.0f));
            var h = new ModelBuilder();
            h.Tube(red, P(V(0, 0, -0.3f), V(0, 0.08f, 0.05f), V(0, 0.04f, 0.45f), V(0, -0.03f, 0.9f), V(0, -0.02f, 1.2f)), R(0.36f, 0.44f, 0.34f, 0.25f, 0.18f), 9);
            for (int s = -1; s <= 1; s += 2)
            {
                h.Tube(horn, P(V(0.24f * s, 0.32f, -0.1f), V(0.42f * s, 0.6f, -0.5f), V(0.5f * s, 0.72f, -0.95f), V(0.44f * s, 1.0f, -1.35f)), R(0.14f, 0.115f, 0.075f, 0.005f), 8);
                h.Tube(horn, P(V(0.36f * s, 0.05f, -0.1f), V(0.58f * s, 0.05f, -0.42f), V(0.66f * s, 0.15f, -0.75f)), R(0.09f, 0.065f, 0.004f), 7);
                h.Limb(horn, V(0.32f * s, -0.12f, 0), V(0.55f * s, -0.25f, -0.35f), 0.07f, 0.004f, 6);
                h.Tube(dark, P(V(0.08f * s, 0.3f, 0.72f), V(0.26f * s, 0.4f, 0.42f), V(0.4f * s, 0.36f, 0.05f)), R(0.07f, 0.11f, 0.1f), 6);
                h.Glow(Prims.Gem, eye, V(0.3f * s, 0.215f, 0.48f), V(0.16f, 0.14f, 0.26f), V(0, 28 * s, 16 * s));
                h.Soft(Black, V(0.345f * s, 0.215f, 0.5f), V(0.03f, 0.12f, 0.04f), V(0, 28 * s, 0));
                h.Soft(dark, V(0.1f * s, 0.12f, 1.24f), V(0.12f, 0.12f, 0.16f)).Glow(Prims.Smooth, ember, V(0.1f * s, 0.12f, 1.31f), S(0.055f));
                for (int k = 0; k < 6; k++) h.Cone(horn, V((0.15f + k * 0.026f) * s, -0.24f + k * 0.003f, 1.18f - k * 0.15f), V(0.075f, k == 1 ? 0.3f : 0.17f, 0.075f), V(180, 0, 0));
            }
            h.Soft(H("5A1010"), V(0, -0.17f, 0.65f), V(0.42f, 0.1f, 1.1f));
            for (int k = 0; k < 3; k++) h.Limb(dark, V(0, 0.22f - k * 0.02f, 0.95f - k * 0.25f), V(0, 0.42f, 0.8f - k * 0.27f), 0.06f, 0.004f, 5);
            Mesh(h, "HeadMesh", head);

            var jaw = Piv("Jaw", head, V(0, -0.26f, 0.05f));
            var j = new ModelBuilder();
            j.Tube(dark, P(V(0, 0, -0.1f), V(0, -0.13f, 0.3f), V(0, -0.15f, 0.75f), V(0, -0.12f, 1.08f)), R(0.26f, 0.2f, 0.16f, 0.1f), 8);
            j.Tube(H("D0342C"), P(V(0, 0, 0.2f), V(0, 0.02f, 0.6f), V(0, 0.05f, 0.92f)), R(0.09f, 0.08f, 0.02f), 6);
            j.Glow(Prims.Smooth, ember, V(0, 0.02f, 0.1f), V(0.3f, 0.16f, 0.24f)); // のどの奥の炎
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 5; k++) j.Cone(horn, V((0.07f + k * 0.022f) * s, 0.02f, 1.08f - k * 0.16f), V(0.06f, k == 0 ? 0.22f : 0.14f, 0.06f));
                j.Limb(horn, V(0.1f * s, -0.22f, 0.7f), V(0.13f * s, -0.5f, 0.52f), 0.05f, 0.004f, 5);
            }
            Mesh(j, "JawMesh", jaw);
            rig.jawOpen = 0f;

            Transform Wing(string n, float s)
            {
                var w = Piv(n, body, V(0.55f * s, 2.65f, 0.45f));
                var wm = new ModelBuilder();
                Vector3 o = Vector3.zero, e = V(1.35f * s, 1.15f, -0.25f), t = V(3.6f * s, 1.5f, -0.75f);
                Vector3 f1 = V(3.0f * s, 0.15f, -1.6f), f2 = V(2.0f * s, -0.35f, -2.05f), f3 = V(0.95f * s, -0.45f, -2.0f);
                wm.Limb(red, o, e, 0.2f, 0.12f, 8).Limb(red, e, t, 0.11f, 0.02f, 7);
                wm.Limb(dark, e, f1, 0.07f, 0.012f, 6).Limb(dark, e, f2, 0.07f, 0.012f, 6).Limb(dark, e, f3, 0.06f, 0.012f, 6);
                wm.Skin(wing, e, t, Vector3.Lerp(t, f1, 0.5f) + V(-0.35f * s, 0.05f, 0.25f), f1);
                wm.Skin(H("B03A22"), e, f1, Vector3.Lerp(f1, f2, 0.5f) + V(-0.12f * s, 0.12f, 0.3f), f2);
                wm.Skin(wing, e, f2, Vector3.Lerp(f2, f3, 0.5f) + V(0, 0.12f, 0.3f), f3);
                wm.Skin(H("B03A22"), e, f3, V(0.2f * s, -0.35f, -1.4f), o);
                wm.Tube(horn, P(e, e + V(0.05f * s, 0.25f, 0.12f), e + V(0.15f * s, 0.42f, 0.32f)), R(0.1f, 0.07f, 0.004f), 6);
                Mesh(wm, n + "Mesh", w);
                return w;
            }

            var tail = Piv("Tail", body, V(0, 1.75f, -1.4f));
            var tm = new ModelBuilder();
            tm.Tube(red, P(V(0, 0, 0.1f), V(0, -0.2f, -0.8f), V(0.05f, -0.6f, -1.6f), V(0.15f, -0.95f, -2.4f), V(0.35f, -1.0f, -3.2f), V(0.6f, -0.8f, -3.9f)), R(0.48f, 0.38f, 0.27f, 0.18f, 0.11f, 0.04f), 9);
            for (int k = 0; k < 7; k++)
            {
                float z = -0.3f - k * 0.45f, y = 0.32f - k * 0.17f + (k > 4 ? (k - 4) * 0.1f : 0);
                tm.Limb(dark, V(k * 0.03f, y - 0.1f, z + 0.1f), V(k * 0.035f, y + 0.32f - k * 0.02f, z - 0.25f), 0.1f, 0.004f, 5);
            }
            tm.Skin(ember, V(0.55f, -0.8f, -3.65f), V(0.1f, -0.62f, -4.05f), V(0.45f, -0.72f, -4.15f), V(0.85f, -0.6f, -5.0f), V(0.85f, -0.78f, -4.1f), V(1.15f, -0.72f, -3.8f));
            Mesh(tm, "TailMesh", tail);

            rig.body = body; rig.neck = neck; rig.head = head; rig.jaw = jaw; rig.tail = tail; rig.legs = legs;
            rig.leftWing = Wing("WingL", -1); rig.rightWing = Wing("WingR", 1);
            rig.flapAngle = 8f; rig.flapSpeed = 2.5f; rig.bobAmp = 0.05f; rig.bobSpeed = 2f;
            rig.legSwing = 15f; rig.legSpeed = 5f; rig.tailSwing = 15f;
            rig.Init();
            return root;
        }
    }
}
