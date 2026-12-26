using UnityEngine;

namespace StarwindVR
{
    /// <summary>物語の後半に登場する 中ボス 2 体と、ラスボス（2 形態）のモデル。</summary>
    public static partial class ModelFactory
    {
        /// <summary>よるぐもの女王：月のカギを守る 巨大グモ</summary>
        static GameObject SpiderQueen(bool queen = true)
        {
            var root = new GameObject(queen ? "SpiderQueen" : "Spiderling");
            var rig = root.AddComponent<CreatureRig>();
            Color black = H("231B2E"), purple = H("5B2A6E"), mark = H("FF3D7F"), eye = H("FF2E4A"), fang = H("EADFC8");
            var body = Piv("Body", root.transform, V(0, 1.25f, 0));
            var m = new ModelBuilder();
            m.Soft(black, V(0, 0.05f, 0.35f), V(1.15f, 0.8f, 1.2f));
            m.Soft(black, V(0, 0.45f, -1.2f), V(1.9f, 1.65f, 2.1f), V(18, 0, 0));
            for (int k = 0; k < 4; k++) // 腹の もよう
            {
                float z = -0.6f - k * 0.38f, y = 1.22f - Mathf.Abs(k - 1.2f) * 0.13f;
                m.Glow(Prims.Gem, mark, V(0, y, z), V(0.5f - k * 0.08f, 0.16f, 0.34f), V(-10 + k * 14, 0, 0));
                for (int s = -1; s <= 1; s += 2) m.Limb(purple, V(0.45f * s, y - 0.1f, z), V(0.72f * s, y + 0.3f, z - 0.25f), 0.1f, 0.005f, 6);
            }
            Mesh(m, "BodyMesh", body);

            // 頭と、女王の 冠のような角
            var head = Piv("Head", body, V(0, 0.15f, 0.9f));
            var h = new ModelBuilder();
            h.Soft(purple, V(0, 0, 0.05f), V(0.85f, 0.68f, 0.7f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Glow(Prims.Smooth, eye, V(0.16f * s, 0.1f, 0.36f), V(0.17f, 0.2f, 0.11f));
                h.Glow(Prims.Smooth, eye, V(0.31f * s, 0.16f, 0.25f), S(0.11f)).Glow(Prims.SmoothLow, eye, V(0.09f * s, 0.26f, 0.28f), S(0.075f)).Glow(Prims.SmoothLow, eye, V(0.25f * s, 0.27f, 0.18f), S(0.065f));
                h.Tube(black, P(V(0.15f * s, -0.18f, 0.3f), V(0.24f * s, -0.32f, 0.48f), V(0.17f * s, -0.5f, 0.55f)), R(0.13f, 0.1f, 0.06f), 8);
                h.Tube(fang, P(V(0.17f * s, -0.48f, 0.55f), V(0.12f * s, -0.66f, 0.55f), V(0.05f * s, -0.76f, 0.46f)), R(0.06f, 0.04f, 0.003f), 7);
            }
            for (int k = 0; k < 5 && queen; k++)
            {
                float x = (k - 2) * 0.14f, tall = 0.62f - Mathf.Abs(k - 2) * 0.13f;
                h.Tube(H("D4AF37"), P(V(x, 0.28f, 0), V(x * 1.35f, 0.28f + tall * 0.55f, -0.08f), V(x * 1.7f, 0.28f + tall, -0.02f)), R(0.055f, 0.04f, 0.003f), 6);
            }
            if (queen) h.Glow(Prims.Gem, H("9FD8FF"), V(0, 0.42f, 0.13f), V(0.11f, 0.17f, 0.09f));
            Mesh(h, "HeadMesh", head);

            rig.legs = new Transform[8];
            for (int i = 0; i < 8; i++)
            {
                float s = i % 2 == 0 ? -1 : 1;
                int row = i / 2;
                rig.legs[i] = Piv("Leg" + i, body, V(0.42f * s, 0.05f, 0.72f - row * 0.26f));
                var l = new ModelBuilder();
                float dz = 0.85f - row * 0.62f;
                l.Tube(black, P(V(0, 0, 0), V(0.72f * s, 1.0f, dz * 0.45f), V(1.45f * s, 0.55f, dz * 0.85f), V(1.85f * s, -0.4f, dz * 1.1f), V(2.0f * s, -1.28f, dz * 1.2f)), R(0.15f, 0.115f, 0.1f, 0.075f, 0.01f), 7);
                l.Glow(Prims.Smooth, mark, V(0.72f * s, 1.0f, dz * 0.45f), S(0.2f)).Soft(purple, V(1.45f * s, 0.55f, dz * 0.85f), S(0.26f));
                for (int k = 0; k < 3; k++) l.Limb(purple, V((1.52f + k * 0.12f) * s, 0.36f - k * 0.3f, dz * 0.9f), V((1.8f + k * 0.12f) * s, 0.46f - k * 0.3f, dz * 0.9f), 0.04f, 0.003f, 5);
                Mesh(l, "LegMesh" + i, rig.legs[i]);
            }
            rig.body = body; rig.head = head; rig.bobAmp = 0.05f; rig.bobSpeed = 2.4f; rig.legSwing = 12f; rig.legSpeed = 9f;
            if (!queen) // こぐも：体を小さくして、せわしなく動かす
            {
                body.localPosition *= 0.3f;
                body.localScale = S(0.3f);
                rig.bobAmp = 0.015f; rig.legSwing = 22f; rig.legSpeed = 18f;
            }
            rig.Init();
            return root;
        }

        /// <summary>まどうしゼルグ：太陽のカギを守る 三つ目の仮面の魔道士</summary>
        static GameObject Sorcerer()
        {
            var root = new GameObject("Sorcerer");
            var rig = root.AddComponent<CreatureRig>();
            Color robe = H("1F4A4A"), robe2 = H("2F6E66"), gold = H("D9A441"), mask = H("F2EBDC"), dark = H("0E1518"), fire = H("FFB52E");
            var body = Piv("Body", root.transform, V(0, 0.2f, 0));
            var m = new ModelBuilder();
            m.Tube(robe, P(V(0, 1.95f, 0), V(0, 1.75f, 0), V(0, 1.3f, 0), V(0, 0.8f, -0.02f), V(0, 0.3f, -0.08f), V(0, 0.02f, -0.12f)), R(0.16f, 0.36f, 0.3f, 0.38f, 0.56f, 0.7f), 12);
            m.Tube(robe2, P(V(0, 1.74f, 0.05f), V(0, 1.3f, 0.09f), V(0, 0.8f, 0.12f), V(0, 0.3f, 0.12f), V(0, 0.05f, 0.12f)), R(0.27f, 0.23f, 0.29f, 0.41f, 0.5f), 12);
            m.Tube(gold, P(V(0, 1.22f, 0.02f), V(0, 1.12f, 0.02f)), R(0.345f, 0.355f), 12);
            m.Glow(Prims.Gem, fire, V(0, 1.17f, 0.37f), V(0.15f, 0.2f, 0.09f));
            for (int k = 0; k < 10; k++) m.Limb(k % 2 == 0 ? robe : gold, V(Sn(k * 36f) * 0.62f, 0.12f, Cs(k * 36f) * 0.62f - 0.1f), V(Sn(k * 36f) * 0.78f, -0.16f - (k % 3) * 0.05f, Cs(k * 36f) * 0.78f - 0.12f), 0.11f, 0.005f, 5);
            for (int s = -1; s <= 1; s += 2) // 大きな 三日月の 肩かざり
                m.Tube(gold, P(V(0.22f * s, 1.7f, 0), V(0.62f * s, 1.72f, 0), V(0.84f * s, 2.0f, 0), V(0.74f * s, 2.38f, 0)), R(0.12f, 0.12f, 0.08f, 0.004f), 8);
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 1.98f, 0.03f));
            var h = new ModelBuilder();
            h.Tube(robe, P(V(0, -0.06f, -0.03f), V(0, 0.18f, -0.05f), V(0, 0.42f, -0.06f), V(0, 0.7f, -0.16f), V(0, 0.86f, -0.4f)), R(0.2f, 0.29f, 0.26f, 0.12f, 0.01f), 10);
            h.Soft(dark, V(0, 0.18f, 0.08f), V(0.42f, 0.5f, 0.3f));
            h.Soft(mask, V(0, 0.17f, 0.155f), V(0.35f, 0.46f, 0.2f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Soft(dark, V(0.075f * s, 0.185f, 0.235f), V(0.1f, 0.05f, 0.05f), V(0, 0, 20 * s)).Glow(Prims.SmoothLow, fire, V(0.072f * s, 0.184f, 0.258f), S(0.026f));
                h.Limb(gold, V(0.075f * s, 0.13f, 0.245f), V(0.06f * s, -0.02f, 0.225f), 0.013f, 0.004f, 5); // 涙のもよう
            }
            h.Soft(dark, V(0, 0.29f, 0.225f), V(0.07f, 0.12f, 0.05f)).Glow(Prims.Smooth, H("FF5A2E"), V(0, 0.29f, 0.245f), V(0.045f, 0.085f, 0.03f)); // 第三の目
            h.Tube(gold, P(V(-0.25f, 0.33f, 0.06f), V(0, 0.42f, 0.19f), V(0.25f, 0.33f, 0.06f)), R(0.02f, 0.03f, 0.02f), 7);
            Mesh(h, "HeadMesh", head);

            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.34f * s, 1.66f, 0.04f));
                var am = new ModelBuilder();
                am.Tube(robe, P(V(0, 0, 0), V(0.2f * s, -0.32f, 0.08f), V(0.2f * s, -0.5f, 0.42f)), R(0.15f, 0.14f, 0.18f), 10);
                am.Tube(gold, P(V(0.2f * s, -0.49f, 0.4f), V(0.2f * s, -0.505f, 0.455f)), R(0.19f, 0.2f), 14);
                am.Soft(dark, V(0.2f * s, -0.505f, 0.455f), V(0.35f, 0.35f, 0.07f));
                am.Limb(H("8FA8A0"), V(0.2f * s, -0.5f, 0.42f), V(0.2f * s, -0.5f, 0.62f), 0.055f, 0.05f, 6);
                for (int k = 0; k < 4; k++) am.Limb(H("8FA8A0"), V((0.17f + k * 0.02f) * s, -0.5f, 0.6f), V((0.13f + k * 0.05f) * s, -0.54f, 0.78f), 0.02f, 0.005f, 5);
                if (s > 0)
                {
                    am.Limb(H("3A2A20"), V(0.2f, -1.7f, 0.66f), V(0.2f, 0.55f, 0.66f), 0.035f, 0.03f, 7); // 太陽の杖
                    am.Glow(Prims.Smooth, fire, V(0.2f, 0.85f, 0.66f), S(0.34f));
                    for (int k = 0; k < 8; k++) am.Limb(gold, V(0.2f + Sn(k * 45f) * 0.19f, 0.85f + Cs(k * 45f) * 0.19f, 0.66f), V(0.2f + Sn(k * 45f) * 0.4f, 0.85f + Cs(k * 45f) * 0.4f, 0.66f), 0.045f, 0.004f, 5);
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.armScale = 0.3f; rig.bobAmp = 0.08f; rig.bobSpeed = 2f;
            // まわりを回る 火の玉
            for (int k = 0; k < 3; k++)
            {
                var orb = new ModelBuilder();
                orb.Glow(Prims.Lumpy(k), fire, V(Sn(k * 120f) * 1.15f, 0, Cs(k * 120f) * 1.15f), S(0.2f));
                var o = Piv("Orbit" + k, body, V(0, 1.2f, 0));
                Mesh(orb, "OrbitMesh" + k, o);
                o.gameObject.AddComponent<Spinner>().speed = V(0, 90, 0);
            }
            rig.Init();
            return root;
        }

        /// <summary>常夜の王 ノクターン（第一形態）：星をのみこむ 顔のない王</summary>
        static GameObject NightKing()
        {
            var root = new GameObject("NightKing");
            var rig = root.AddComponent<CreatureRig>();
            Color night = H("232A5E"), deep = H("0E1130"), silver = H("C7CEE6"), star = H("BFE0FF"), violet = H("7A4DFF"), lining = H("4A2A8A");
            var body = Piv("Body", root.transform, V(0, 0.15f, 0));
            var m = new ModelBuilder();
            m.Tube(night, P(V(0, 2.75f, 0), V(0, 2.5f, 0), V(0, 1.95f, 0.02f), V(0, 1.4f, 0), V(0, 0.7f, -0.06f), V(0, 0.05f, -0.15f)), R(0.2f, 0.46f, 0.42f, 0.34f, 0.6f, 0.92f), 12);
            // 銀の胸当てと 星座のもよう
            m.Tube(H("3D3F86"), P(V(0, 2.58f, 0.01f), V(0, 2.36f, 0.03f), V(0, 2.02f, 0.03f), V(0, 1.7f, 0.02f)), R(0.42f, 0.5f, 0.44f, 0.37f), 12);
            m.Tube(silver, P(V(0, 1.74f, 0.02f), V(0, 1.62f, 0.02f)), R(0.385f, 0.39f), 12);
            for (int s = -1; s <= 1; s += 2) m.Tube(silver, P(V(0.4f * s, 2.52f, 0.26f), V(0.24f * s, 2.36f, 0.47f), V(0, 2.02f, 0.5f)), R(0.03f, 0.045f, 0.03f), 6);
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 3; k++) m.Limb(silver, V(0.02f * s, 1.95f - k * 0.08f, 0.465f - k * 0.02f), V(0.22f * s, 2.06f - k * 0.08f, 0.41f - k * 0.02f), 0.018f, 0.006f, 4);
            m.Glow(Prims.Gem, violet, V(0, 2.25f, 0.55f), V(0.26f, 0.38f, 0.16f));
            for (int k = 0; k < 16; k++)
            {
                float a = -75f + (k * 61 % 150), y = 0.2f + (k * 37 % 100) * 0.0125f, r = y < 0.7f ? Mathf.Lerp(0.92f, 0.6f, (y - 0.05f) / 0.65f) : Mathf.Lerp(0.6f, 0.34f, (y - 0.7f) / 0.7f);
                m.Glow(Prims.Gem, star, V(Sn(a) * r, y, Cs(a) * r - Mathf.Lerp(0.14f, 0f, y / 1.4f)), S(0.07f + (k % 3) * 0.03f));
            }
            // すそに向かって 夜にとけるマント
            for (int s = -1; s <= 1; s += 2)
            {
                m.Tube(silver, P(V(0.3f * s, 2.5f, -0.02f), V(0.66f * s, 2.62f, -0.04f), V(0.98f * s, 2.95f, -0.1f)), R(0.2f, 0.19f, 0.005f), 8);
                m.Tube(silver, P(V(0.4f * s, 2.4f, 0), V(0.78f * s, 2.42f, -0.02f), V(1.12f * s, 2.62f, -0.06f)), R(0.16f, 0.14f, 0.005f), 8);
                m.Skin(s < 0 ? lining : lining, V(0.3f * s, 2.45f, -0.4f), V(0.8f * s, 2.35f, -0.3f), V(1.35f * s, 1.3f, -0.6f), V(1.75f * s, 0.2f, -1.0f), V(1.35f * s, 0.45f, -1.05f), V(1.1f * s, -0.05f, -1.25f), V(0.75f * s, 0.3f, -1.2f), V(0.4f * s, -0.08f, -1.35f), V(0, 0.25f, -1.25f), V(0, 2.4f, -0.45f));
            }
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 2.8f, 0.05f));
            var h = new ModelBuilder();
            h.Limb(deep, V(0, -0.12f, 0), V(0, 0.1f, 0), 0.13f, 0.12f);
            h.Soft(deep, V(0, 0.28f, 0), V(0.44f, 0.58f, 0.46f));
            // 顔のかわりに ひとつの 星のうず
            h.Glow(Prims.Gem, star, V(0, 0.27f, 0.235f), V(0.12f, 0.36f, 0.06f)).Glow(Prims.Gem, star, V(0, 0.27f, 0.235f), V(0.3f, 0.1f, 0.06f));
            h.Glow(Prims.Gem, violet, V(0, 0.27f, 0.23f), V(0.17f, 0.17f, 0.08f), V(0, 0, 45));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Tube(silver, P(V(0.2f * s, 0.0f, 0.1f), V(0.26f * s, 0.3f, 0.09f), V(0.18f * s, 0.55f, 0.08f)), R(0.03f, 0.05f, 0.035f), 6); // 兜のふち
                h.Tube(silver, P(V(0.2f * s, 0.42f, -0.02f), V(0.55f * s, 0.6f, -0.05f), V(0.72f * s, 1.0f, -0.05f), V(0.5f * s, 1.42f, 0)), R(0.08f, 0.085f, 0.06f, 0.004f), 8); // 三日月の冠
            }
            for (int k = 0; k < 5; k++) h.Limb(silver, V((k - 2) * 0.09f, 0.5f, 0.08f - Mathf.Abs(k - 2) * 0.03f), V((k - 2) * 0.13f, 0.95f - Mathf.Abs(k - 2) * 0.14f, 0.05f), 0.04f, 0.003f, 5);
            h.Glow(Prims.Gem, violet, V(0, 1.22f, 0), V(0.16f, 0.26f, 0.16f));
            Mesh(h, "HeadMesh", head);

            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(0.56f * s, 2.42f, 0));
                var am = new ModelBuilder();
                am.Tube(night, P(V(0, 0, 0), V(0.18f * s, -0.52f, -0.02f), V(0.12f * s, -0.95f, 0.22f)), R(0.17f, 0.13f, 0.12f), 9);
                am.Tube(silver, P(V(0.16f * s, -0.62f, 0.04f), V(0.11f * s, -1.0f, 0.25f)), R(0.17f, 0.13f), 7);
                am.Limb(silver, V(0.18f * s, -0.62f, 0), V(0.32f * s, -0.42f, -0.22f), 0.07f, 0.004f, 5);
                am.Soft(deep, V(0.1f * s, -1.1f, 0.3f), S(0.2f));
                for (int k = 0; k < 4; k++) am.Limb(silver, V((0.05f + k * 0.035f) * s, -1.14f, 0.36f), V((0.02f + k * 0.06f) * s, -1.28f, 0.52f), 0.03f, 0.003f, 5);
                if (s > 0)
                {
                    Vector3 g = V(0.1f, -1.12f, 0.3f); // 夜を切りとったような 大鎌剣
                    am.Limb(deep, g + V(0, 0, -0.35f), g + V(0, 0.03f, 0.3f), 0.035f, 0.035f, 7);
                    am.Tube(silver, P(g + V(0, 0.3f, 0.42f), g + V(0, 0.02f, 0.28f), g + V(0, -0.3f, 0.42f)), R(0.006f, 0.06f, 0.006f), 6);
                    am.Skin(lining, g + V(0, 0, 0.3f), g + V(0, 0.12f, 0.35f), g + V(0, 0.1f, 1.1f), g + V(0, 0.3f, 1.75f), g + V(0, 0.75f, 2.2f), g + V(0, 0.2f, 2.0f), g + V(0, -0.12f, 1.35f), g + V(0, -0.12f, 0.35f));
                    am.Tube(star, P(g + V(0, 0, 0.35f), g + V(0, -0.01f, 1.2f), g + V(0, 0.16f, 1.75f), g + V(0, 0.68f, 2.15f)), R(0.028f, 0.03f, 0.025f, 0.004f), 5, true);
                }
                Mesh(am, n + "Mesh", a);
                return a;
            }
            rig.body = body; rig.head = head; rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.bobAmp = 0.06f; rig.bobSpeed = 1.6f;
            Halo(body, V(0, 2.5f, -0.45f), 1.25f, silver, star, 12, 14f);
            rig.Init();
            return root;
        }

        /// <summary>背中で ゆっくり回る 光の輪</summary>
        static void Halo(Transform parent, Vector3 pos, float r, Color ring, Color gem, int n, float speed)
        {
            var o = Piv("Halo", parent, pos);
            var m = new ModelBuilder();
            var pts = new Vector3[25];
            var rad = new float[25];
            for (int k = 0; k < 25; k++)
            {
                pts[k] = V(Sn(k * 15f) * r, Cs(k * 15f) * r, 0);
                rad[k] = 0.028f * r;
            }
            m.Tube(ring, pts, rad, 5);
            for (int k = 0; k < n; k++)
            {
                float a = k * 360f / n;
                bool big = k % 3 == 0;
                m.Limb(ring, V(Sn(a) * r, Cs(a) * r, 0), V(Sn(a) * r * (big ? 1.4f : 1.18f), Cs(a) * r * (big ? 1.4f : 1.18f), 0), 0.05f * r, 0.003f, 5);
                if (big) m.Glow(Prims.Gem, gem, V(Sn(a) * r * 0.84f, Cs(a) * r * 0.84f, 0), S(0.15f * r));
            }
            Mesh(m, "HaloMesh", o);
            o.gameObject.AddComponent<Spinner>().speed = V(0, 0, speed);
        }

        /// <summary>終夜竜皇 ノクターン・ゼロ（最終形態）：四本腕と 六枚の翼を持つ 夜そのもの</summary>
        static GameObject NightEmperor()
        {
            var root = new GameObject("NightEmperor");
            var rig = root.AddComponent<CreatureRig>();
            Color hide = H("2B2558"), plate = H("54449A"), bone = H("D8D4F0"), core = H("FF4FA8"), star = H("9FE0FF"), wing = H("2E1F66"), wing2 = H("4C2F96");
            var body = Piv("Body", root.transform, V(0, 2.2f, 0));
            var m = new ModelBuilder();
            // 胴：下半身は 渦をまく 竜の尾
            m.Tube(hide, P(V(0, 1.9f, 0.05f), V(0, 1.35f, 0), V(0, 0.6f, 0), V(0, -0.2f, -0.05f), V(0, -1.0f, -0.1f)), R(0.5f, 1.05f, 0.72f, 0.72f, 0.8f), 12);
            var coil = new Vector3[17];
            var cr = new float[17];
            for (int k = 0; k < 17; k++)
            {
                float q = k / 16f, a = q * 430f + 180f, r = Mathf.Lerp(0.25f, 2.1f, Mathf.Sqrt(q));
                coil[k] = V(Sn(a) * r, Mathf.Lerp(-1.0f, -1.78f, Mathf.Min(1f, q * 2.2f)), Cs(a) * r - 0.1f);
                cr[k] = Mathf.Lerp(0.8f, 0.03f, Mathf.Pow(q, 1.4f));
            }
            for (int k = 0; k < 17; k++) coil[k].y = Mathf.Max(coil[k].y, -2.2f + cr[k] * 0.95f);
            m.Tube(hide, coil, cr, 10);
            for (int k = 3; k < 15; k++) m.Limb(bone, coil[k] + V(0, cr[k] * 0.75f, 0), coil[k] + V(0, cr[k] * 1.25f + 0.28f, 0) + (coil[k + 1] - coil[k]) * 0.4f, 0.11f, 0.004f, 5);
            // 胸：開いたあばらの中で 燃える 星の核
            m.Soft(Black, V(0, 1.12f, 0.62f), V(0.9f, 0.95f, 0.7f));
            m.Glow(Prims.Gem, core, V(0, 1.12f, 0.98f), V(0.42f, 0.56f, 0.36f)).Glow(Prims.Gem, White, V(0, 1.12f, 1.05f), V(0.18f, 0.28f, 0.3f), V(0, 45, 0));
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 4; k++)
                    m.Tube(bone, P(V(0.72f * s, 1.62f - k * 0.3f, 0.45f), V(0.66f * s, 1.56f - k * 0.29f, 0.92f), V(0.24f * s, 1.45f - k * 0.24f, 1.18f)), R(0.09f, 0.075f, 0.005f), 6);
                m.Soft(plate, V(1.02f * s, 1.72f, 0), V(0.95f, 0.72f, 0.95f), V(0, 0, -14 * s));
                for (int k = 0; k < 3; k++) m.Tube(bone, P(V((0.85f + k * 0.2f) * s, 1.92f - k * 0.08f, 0), V((1.05f + k * 0.28f) * s, 2.35f - k * 0.12f, -0.12f), V((1.05f + k * 0.38f) * s, 2.75f - k * 0.2f, 0.0f)), R(0.13f, 0.09f, 0.004f), 7);
                for (int k = 0; k < 3; k++) m.Limb(star, V(0.3f * s, 0.55f - k * 0.3f, 0.66f), V(0.62f * s, 0.68f - k * 0.3f, 0.4f), 0.03f, 0.006f, 4);
            }
            Mesh(m, "BodyMesh", body);

            var neck = Piv("Neck", body, V(0, 1.85f, 0.15f));
            var nm = new ModelBuilder();
            nm.Tube(hide, P(V(0, -0.1f, -0.05f), V(0, 0.35f, 0.08f), V(0, 0.75f, 0.28f)), R(0.46f, 0.34f, 0.3f), 10);
            for (int k = 0; k < 4; k++) nm.Limb(bone, V(0, 0.15f + k * 0.18f, -0.28f + k * 0.08f), V(0, 0.42f + k * 0.2f, -0.68f + k * 0.08f), 0.1f, 0.004f, 5);
            Mesh(nm, "NeckMesh", neck);
            var head = Piv("Head", neck, V(0, 0.85f, 0.35f));
            var h = new ModelBuilder();
            h.Tube(plate, P(V(0, 0.05f, -0.35f), V(0, 0.14f, 0), V(0, 0.06f, 0.42f), V(0, -0.04f, 0.88f)), R(0.36f, 0.42f, 0.29f, 0.14f), 8);
            h.Glow(Prims.Gem, core, V(0, 0.42f, 0.22f), V(0.17f, 0.3f, 0.14f), V(-25, 0, 0));
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 2; k++) h.Glow(Prims.Gem, star, V((0.23f + k * 0.09f) * s, 0.2f - k * 0.02f, 0.5f - k * 0.22f), V(0.2f - k * 0.05f, 0.13f, 0.24f - k * 0.05f), V(0, 25 * s, 22 * s));
                h.Limb(hide, V(0.07f * s, 0.28f, 0.66f), V(0.36f * s, 0.42f, 0.12f), 0.055f, 0.08f, 5);
                h.Tube(bone, P(V(0.24f * s, 0.32f, -0.12f), V(0.62f * s, 0.62f, -0.4f), V(0.92f * s, 1.15f, -0.4f), V(0.72f * s, 1.75f, -0.1f)), R(0.16f, 0.14f, 0.095f, 0.004f), 9);
                h.Tube(bone, P(V(0.34f * s, 0.12f, -0.15f), V(0.75f * s, 0.12f, -0.4f), V(1.1f * s, 0.34f, -0.45f)), R(0.11f, 0.08f, 0.004f), 7);
                for (int k = 0; k < 5; k++) h.Cone(bone, V((0.12f + k * 0.032f) * s, -0.16f, 0.82f - k * 0.14f), V(0.065f, k == 0 ? 0.26f : 0.15f, 0.065f), V(180, 0, 0));
            }
            Mesh(h, "HeadMesh", head);
            var jaw = Piv("Jaw", head, V(0, -0.18f, 0.05f));
            var j = new ModelBuilder();
            j.Tube(plate, P(V(0, 0, -0.1f), V(0, -0.12f, 0.3f), V(0, -0.11f, 0.74f)), R(0.24f, 0.17f, 0.06f), 8);
            j.Glow(Prims.Smooth, core, V(0, 0.02f, 0.2f), V(0.26f, 0.1f, 0.4f));
            for (int s = -1; s <= 1; s += 2)
                for (int k = 0; k < 4; k++) j.Cone(bone, V((0.07f + k * 0.03f) * s, 0.0f, 0.7f - k * 0.13f), V(0.05f, 0.14f, 0.05f));
            Mesh(j, "JawMesh", jaw);

            // 腕 4 本：上の 2 本は巨大なかぎ爪、下の 2 本は星をかかえる
            Transform Arm(string n, float s)
            {
                var a = Piv(n, body, V(1.2f * s, 1.55f, 0.05f));
                var am = new ModelBuilder();
                am.Tube(hide, P(V(0, 0, 0), V(0.5f * s, -0.6f, 0), V(0.45f * s, -1.35f, 0.5f)), R(0.34f, 0.27f, 0.24f), 9);
                am.Tube(plate, P(V(0.52f * s, -0.72f, 0.06f), V(0.46f * s, -1.3f, 0.46f)), R(0.33f, 0.28f), 7);
                am.Limb(bone, V(0.6f * s, -0.7f, -0.1f), V(0.85f * s, -0.4f, -0.5f), 0.13f, 0.004f, 6);
                am.Soft(hide, V(0.44f * s, -1.5f, 0.6f), V(0.52f, 0.46f, 0.52f));
                for (int k = 0; k < 4; k++) am.Tube(bone, P(V((0.28f + k * 0.11f) * s, -1.58f, 0.78f), V((0.22f + k * 0.15f) * s, -1.72f, 1.08f), V((0.24f + k * 0.13f) * s, -2.02f, 1.2f)), R(0.09f, 0.07f, 0.004f), 6);
                Mesh(am, n + "Mesh", a);
                return a;
            }
            var low = new ModelBuilder();
            for (int s = -1; s <= 1; s += 2)
            {
                low.Tube(hide, P(V(0.62f * s, 0.62f, 0.2f), V(1.12f * s, 0.2f, 0.6f), V(0.62f * s, 0.12f, 1.3f)), R(0.2f, 0.15f, 0.13f), 8);
                for (int k = 0; k < 4; k++) low.Limb(bone, V(0.6f * s, 0.12f, 1.34f), V((0.36f + k * 0.05f) * s, -0.02f + k * 0.11f, 1.6f), 0.05f, 0.004f, 5);
            }
            low.Glow(Prims.Lumpy(1), star, V(0, 0.16f, 1.62f), S(0.42f));
            Mesh(low, "LowerArms", body);

            Transform Wing(string n, float s)
            {
                var w = Piv(n, body, V(0.5f * s, 1.6f, -0.6f));
                var wm = new ModelBuilder();
                for (int k = 0; k < 3; k++) // 片側 3 枚
                {
                    float up = 62f - k * 42f, len = 3.6f - k * 0.55f;
                    Vector3 d = V(Cs(up) * s, Sn(up), -0.25f), side = V(-Sn(up) * s, Cs(up), -0.1f);
                    Vector3 o = V(0, -k * 0.28f, -k * 0.1f), e = o + d * len * 0.45f + side * 0.35f, t = o + d * len;
                    wm.Tube(bone, P(o, e, t), R(0.13f, 0.09f, 0.005f), 7);
                    wm.Skin(k % 2 == 0 ? wing : wing2, o, e, t, o + d * len * 0.8f - side * 0.55f, o + d * len * 0.62f - side * 0.42f, o + d * len * 0.5f - side * 0.85f, o + d * len * 0.34f - side * 0.5f, o + d * len * 0.18f - side * 0.62f);
                    for (int g = 0; g < 3; g++) wm.Glow(Prims.Gem, star, o + d * len * (0.35f + g * 0.18f) - side * 0.18f, S(0.1f));
                }
                Mesh(wm, n + "Mesh", w);
                return w;
            }
            rig.body = body; rig.neck = neck; rig.head = head; rig.jaw = jaw;
            rig.leftArm = Arm("ArmL", -1); rig.rightArm = Arm("ArmR", 1);
            rig.leftWing = Wing("WingL", -1); rig.rightWing = Wing("WingR", 1);
            rig.flapAngle = 7f; rig.flapSpeed = 1.8f; rig.bobAmp = 0.1f; rig.bobSpeed = 1.5f; rig.armScale = 0.75f;
            Halo(body, V(0, 2.3f, -0.95f), 2.1f, bone, core, 15, -10f);
            rig.Init();
            return root;
        }

        // =====================================================================
        // 夜の章の 小物
        // =====================================================================

        public static Color KeyColor(bool moon) => moon ? H("B9C8FF") : H("FFC53D");

        /// <summary>月のカギ／太陽のカギ</summary>
        public static GameObject KeyModel(bool moon)
        {
            Color c = KeyColor(moon), metal = moon ? H("D5DBEA") : H("E0A93A");
            var m = new ModelBuilder();
            m.Limb(metal, V(0, 0.02f, 0), V(0, -0.34f, 0), 0.022f, 0.022f, 8);
            m.Box(metal, V(0.055f, -0.31f, 0), V(0.1f, 0.03f, 0.03f)).Box(metal, V(0.045f, -0.24f, 0), V(0.08f, 0.03f, 0.03f));
            if (moon)
            {
                var pts = new Vector3[11];
                var rad = new float[11];
                for (int k = 0; k < 11; k++)
                {
                    float a = 40f + k * 28f;
                    pts[k] = V(Sn(a) * 0.12f, 0.15f + Cs(a) * 0.12f, 0);
                    rad[k] = 0.005f + 0.034f * Sn(k * 18f);
                }
                m.Tube(c, pts, rad, 8, true);
                m.Glow(Prims.Gem, White, V(0.03f, 0.16f, 0), S(0.08f));
            }
            else
            {
                m.Glow(Prims.Smooth, c, V(0, 0.15f, 0), V(0.17f, 0.17f, 0.07f));
                for (int k = 0; k < 8; k++) m.Limb(metal, V(Sn(k * 45f) * 0.09f, 0.15f + Cs(k * 45f) * 0.09f, 0), V(Sn(k * 45f) * 0.19f, 0.15f + Cs(k * 45f) * 0.19f, 0), 0.025f, 0.003f, 5);
            }
            return m.Build("Key");
        }

        /// <summary>夜の門：黒い石の輪の中に 星空がうずまいている</summary>
        public static GameObject NightGate()
        {
            var root = new GameObject("NightGate");
            Color stone = H("2C2A4A"), silver = H("B9C0DA"), violet = H("7A4DFF"), star = H("BFE0FF");
            var m = new ModelBuilder();
            var pts = new Vector3[21];
            var rad = new float[21];
            for (int k = 0; k < 21; k++)
            {
                float a = -160f + k * 16f;
                pts[k] = V(Sn(a) * 1.45f, 1.55f + Cs(a) * 1.6f, 0);
                rad[k] = 0.2f + 0.05f * (k % 2);
            }
            m.Tube(stone, pts, rad, 7);
            for (int k = 1; k < 20; k += 3) m.Glow(Prims.Gem, k % 2 == 0 ? violet : star, pts[k] + V(0, 0, -0.24f), V(0.16f, 0.24f, 0.1f));
            for (int s = -1; s <= 1; s += 2) m.Tube(silver, P(V(1.5f * s, 2.3f, 0), V(1.95f * s, 2.8f, 0), V(1.85f * s, 3.6f, 0)), R(0.13f, 0.11f, 0.004f), 7);
            m.Box(stone, V(0, 0.06f, 0), V(3.0f, 0.14f, 1.6f));
            Mesh(m, "GateMesh", root.transform);

            var swirl = Piv("Swirl", root.transform, V(0, 1.6f, 0.03f));
            var w = new ModelBuilder();
            w.Add(Prims.Cylinder, H("0D0B2A"), Vector3.zero, V(2.7f, 0.04f, 2.7f), V(90, 0, 0), true);
            for (int arm = 0; arm < 4; arm++)
                for (int k = 0; k < 9; k++)
                {
                    float a = arm * 90f + k * 24f, r = 0.12f + k * 0.13f;
                    w.Glow(Prims.Gem, k % 3 == 0 ? violet : star, V(Sn(a) * r, Cs(a) * r, -0.05f), S(0.05f + 0.014f * k));
                }
            Mesh(w, "SwirlMesh", swirl);
            swirl.gameObject.AddComponent<Spinner>().speed = V(0, 0, 25f);
            return root;
        }

        /// <summary>くもの糸玉（あたると 動きがにぶる）</summary>
        public static GameObject WebBall(float size)
        {
            var m = new ModelBuilder();
            m.Glow(Prims.Lumpy(4), H("E9ECF5"), Vector3.zero, S(size));
            for (int k = 0; k < 6; k++) m.Limb(H("CDD3E6"), V(Sn(k * 60f), 0.2f * Sn(k * 90f), Cs(k * 60f)) * size * 0.35f, V(Sn(k * 60f), 0.5f * Sn(k * 90f), Cs(k * 60f)) * size * 0.9f, size * 0.07f, 0.003f, 4);
            return m.Build("WebBall");
        }

        /// <summary>やみの星：剣で はねかえせる 大きな星</summary>
        public static GameObject DarkStar(float size, bool sun)
        {
            Color core = sun ? H("FFB52E") : H("7A4DFF"), edge = sun ? H("FFF0B0") : H("FF6FC8");
            var m = new ModelBuilder();
            m.Glow(Prims.Smooth, core, Vector3.zero, S(size * 0.72f));
            for (int k = 0; k < 8; k++)
                m.Glow(Prims.Gem, edge, V(Sn(k * 45f), Cs(k * 45f), 0) * size * 0.36f, V(0.16f, 0.42f, 0.16f) * size, V(0, 0, -k * 45f));
            m.Glow(Prims.Gem, edge, V(0, 0, size * 0.36f), V(0.16f, 0.16f, 0.42f) * size).Glow(Prims.Gem, edge, V(0, 0, -size * 0.36f), V(0.16f, 0.16f, 0.42f) * size);
            return m.Build("DarkStar");
        }
    }
}
