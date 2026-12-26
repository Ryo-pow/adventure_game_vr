using UnityEngine;

namespace StarwindVR
{
    public enum Garb { Tunic, Dress, Robe, Armor }
    public enum HairCut { None, Short, Bob, Long, Bun, Twin, Tail }
    public enum HeadGear { None, Wizard, Helmet, Straw, Bandana, Circlet, Feather, SunCrown, Shawl }
    public enum Carry { None, Staff, Spear, Axe, Hoe, Book, Lute, SunStaff, GreatSword, Pray }
    public enum Mood { Smile, Calm, Worried, Stern }

    /// <summary>人物の見た目。服・道具・表情で「何をしている人か」が ひと目で分かるようにする。</summary>
    public class VillagerStyle
    {
        public Color skin = C("F1C7A0"), hair = C("5A3A22"), eye = C("6E4A2A");
        public Color cloth = C("4F81BD"), cloth2 = C("E9DFC8"), pants = C("5B4636"), trim = C("D4AF37"), gear = C("8A8F99");
        public Garb garb;
        public HairCut cut = HairCut.Short;
        public HeadGear hat;
        public Carry carry;
        public Mood mood;
        public bool beard, bigBeard, mustache, apron, glasses, backpack, cape, bandage, sitting, blush;
        public float size = 1f;
        public bool child;

        static Color C(string hex) => ModelFactory.H(hex);

        // --- 村の人 ---
        public static VillagerStyle Elder => new VillagerStyle { garb = Garb.Robe, cloth = C("6A4C9C"), cloth2 = C("4B367C"), hair = C("ECECEC"), beard = true, hat = HeadGear.Wizard, gear = C("4B367C"), carry = Carry.Staff, mood = Mood.Worried, size = 0.97f };
        public static VillagerStyle Innkeeper => new VillagerStyle { garb = Garb.Dress, cloth = C("C0504D"), cloth2 = C("F3EBDD"), hair = C("7B3F00"), cut = HairCut.Bun, apron = true, blush = true, eye = C("5E8C3A") };
        public static VillagerStyle Shopkeeper => new VillagerStyle { cloth = C("3D6BA8"), pants = C("4A4038"), hair = C("2B1B0E"), hat = HeadGear.Bandana, gear = C("D98A2B"), apron = true, mustache = true };
        public static VillagerStyle Girl => new VillagerStyle { garb = Garb.Dress, cloth = C("F0A93C"), cloth2 = C("FFF3DC"), hair = C("B5622B"), cut = HairCut.Twin, trim = C("E0483E"), blush = true, child = true, eye = C("4E9A3A") };
        public static VillagerStyle Man => new VillagerStyle { cloth = C("2E8B57"), pants = C("5C4033"), hair = C("2A221C"), cape = false, trim = C("D9CDB4") };
        public static VillagerStyle Guard => new VillagerStyle { garb = Garb.Armor, cloth = C("7A3B32"), pants = C("4A4A4A"), hair = C("3A2A1A"), hat = HeadGear.Helmet, carry = Carry.Spear, mood = Mood.Stern, size = 1.03f };
        /// <summary>語り部のヨナ：いすに座って むかし話をしてくれる</summary>
        public static VillagerStyle Storyteller => new VillagerStyle { garb = Garb.Robe, cloth = C("7A4A5E"), cloth2 = C("C98B6B"), hair = C("D9D3CC"), cut = HairCut.Bun, hat = HeadGear.Shawl, gear = C("C98B6B"), glasses = true, sitting = true, size = 0.94f, blush = true };

        // --- 各地で待つ人 ---
        /// <summary>ほこらもりのセラ</summary>
        public static VillagerStyle Priestess => new VillagerStyle { garb = Garb.Robe, cloth = C("F4F1EA"), cloth2 = C("3E7BC8"), hair = C("8FA9D8"), cut = HairCut.Long, hat = HeadGear.Circlet, carry = Carry.Pray, mood = Mood.Calm, eye = C("3E7BE0") };
        /// <summary>農夫のハンス</summary>
        public static VillagerStyle Farmer => new VillagerStyle { cloth = C("C9B07A"), pants = C("3D5A80"), hair = C("8C5A2E"), hat = HeadGear.Straw, carry = Carry.Hoe, mood = Mood.Worried, blush = true, trim = C("E0483E"), size = 0.98f };
        /// <summary>きこりのガンツ</summary>
        public static VillagerStyle Lumberjack => new VillagerStyle { cloth = C("B23A2E"), pants = C("4A3B2A"), hair = C("6B3A1E"), bigBeard = true, bandage = true, carry = Carry.Axe, mood = Mood.Stern, size = 1.12f, trim = C("2B2522") };
        /// <summary>学者のオルガ</summary>
        public static VillagerStyle Scholar => new VillagerStyle { cloth = C("8A6B3F"), pants = C("5B4636"), hair = C("C9553A"), cut = HairCut.Tail, glasses = true, backpack = true, carry = Carry.Book, mood = Mood.Calm, eye = C("4E9A3A"), trim = C("4E9A8A") };
        /// <summary>騎士のレオン</summary>
        public static VillagerStyle Knight => new VillagerStyle { garb = Garb.Armor, cloth = C("2C5FA8"), pants = C("3B3F4A"), hair = C("E0B44A"), cape = true, carry = Carry.GreatSword, mood = Mood.Stern, eye = C("3E7BE0"), size = 1.06f, gear = C("C9D1D9") };
        /// <summary>吟遊詩人のシグ</summary>
        public static VillagerStyle Bard => new VillagerStyle { cloth = C("4E9A8A"), pants = C("6A4C9C"), hair = C("F0D9A0"), cut = HairCut.Bob, hat = HeadGear.Feather, gear = C("2F6E66"), carry = Carry.Lute, cape = true, eye = C("6A4C9C"), trim = C("FFD84A") };
        /// <summary>太陽の神官ヘリオ</summary>
        public static VillagerStyle SunPriest => new VillagerStyle { garb = Garb.Robe, skin = C("C98B5E"), cloth = C("F2E2B8"), cloth2 = C("E08A2E"), hair = C("2A1C14"), hat = HeadGear.SunCrown, carry = Carry.SunStaff, mood = Mood.Worried, eye = C("8A4A1E") };
    }

    /// <summary>人物（村人・旅の仲間）と、案内役のミル、頭の上の目じるしのモデル。</summary>
    public static partial class ModelFactory
    {
        static readonly Color Shoe = H("3A2A1A"), MouthC = H("9A4A3C");

        public static GameObject Villager(VillagerStyle st)
        {
            var root = new GameObject("Villager");
            var rig = root.AddComponent<CreatureRig>();
            var fig = Piv("Figure", root.transform, Vector3.zero);
            fig.localScale = S(st.size * (st.child ? 0.7f : 1f));
            bool robe = st.garb == Garb.Robe, skirt = robe || st.garb == Garb.Dress;
            float hip = st.sitting ? 0.52f : 0.8f;

            var body = Piv("Body", fig, V(0, hip, 0));
            var m = new ModelBuilder();
            Torso(m, st, skirt, hip);
            Mesh(m, "BodyMesh", body);

            if (!skirt)
            {
                Transform Leg(string n, float s)
                {
                    var l = Piv(n, fig, V(0.095f * s, hip, 0));
                    var lm = new ModelBuilder();
                    lm.Tube(st.pants, P(V(0, 0.02f, 0), V(0.004f * s, -0.32f, 0.012f), V(0, -0.52f, 0)), R(0.092f, 0.072f, 0.062f), 9);
                    lm.Tube(Shoe, P(V(0, -0.47f, 0), V(0, -0.64f, 0), V(0, -0.75f, 0)), R(0.08f, 0.068f, 0.068f), 9);
                    lm.Soft(Shoe, V(0, -0.752f, 0.05f), V(0.13f, 0.1f, 0.27f));
                    if (st.garb == Garb.Armor) lm.Soft(st.gear, V(0, -0.4f, 0.06f), V(0.14f, 0.16f, 0.1f)); // ひざあて
                    Mesh(lm, n + "Mesh", l);
                    return l;
                }
                rig.legs = new[] { Leg("LegL", -1), Leg("LegR", 1) };
            }

            var head = Piv("Head", body, V(0, 0.58f, st.sitting ? 0.02f : 0f));
            head.localScale = S(st.child ? 1.34f : 1.14f);
            var h = new ModelBuilder();
            Face(h, st);
            Hair(h, st);
            Hat(h, st);
            Mesh(h, "HeadMesh", head);
            rig.eyes = CuteEyes(head, V(0, 0.182f, 0.109f), 0.057f, st.child ? 0.062f : 0.048f, st.eye);

            rig.leftArm = Arm(st, body, -1);
            rig.rightArm = Arm(st, body, 1);
            rig.body = body;
            rig.head = head;
            rig.bobAmp = 0.006f;
            rig.bobSpeed = 2f;
            rig.Init();
            return root;
        }

        static void Torso(ModelBuilder m, VillagerStyle st, bool skirt, float hip)
        {
            m.Base = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, V(1f, 1f, 0.78f)); // 前後に少し平たく
            Color c = st.cloth;
            if (st.sitting) // ひざを前に出して 座った すそ
                m.Tube(c, P(V(0, -0.46f, 0.42f), V(0, -0.2f, 0.44f), V(0, -0.02f, 0.3f), V(0, 0.02f, 0.08f), V(0, 0.12f, 0), V(0, 0.36f, 0), V(0, 0.5f, 0), V(0, 0.57f, 0)), R(0.24f, 0.21f, 0.19f, 0.2f, 0.185f, 0.2f, 0.17f, 0.07f), 12);
            else if (st.garb == Garb.Robe)
                m.Tube(c, P(V(0, -0.78f, 0), V(0, -0.76f, 0), V(0, -0.5f, 0), V(0, -0.15f, 0), V(0, 0.12f, 0), V(0, 0.36f, 0), V(0, 0.5f, 0), V(0, 0.57f, 0)), R(0.03f, 0.33f, 0.28f, 0.215f, 0.175f, 0.2f, 0.175f, 0.07f), 14);
            else if (st.garb == Garb.Dress)
                m.Tube(c, P(V(0, -0.58f, 0), V(0, -0.56f, 0), V(0, -0.35f, 0), V(0, -0.08f, 0), V(0, 0.12f, 0), V(0, 0.36f, 0), V(0, 0.5f, 0), V(0, 0.57f, 0)), R(0.03f, 0.33f, 0.28f, 0.2f, 0.15f, 0.185f, 0.165f, 0.07f), 14);
            else
                m.Tube(c, P(V(0, -0.22f, 0), V(0, -0.2f, 0), V(0, -0.02f, 0), V(0, 0.12f, 0), V(0, 0.36f, 0), V(0, 0.5f, 0), V(0, 0.57f, 0)), R(0.03f, 0.235f, 0.195f, 0.17f, 0.205f, 0.18f, 0.07f), 12);

            // すその ふちどりと ベルト
            if (!st.sitting)
            {
                float y = st.garb == Garb.Robe ? -0.75f : st.garb == Garb.Dress ? -0.55f : -0.2f, r = st.garb == Garb.Tunic || st.garb == Garb.Armor ? 0.24f : 0.336f;
                m.Cyl(st.trim, V(0, y + 0.008f, 0), V(r * 2f, 0.04f, r * 2f));
            }
            m.Tube(skirt ? st.cloth2 : Leather, P(V(0, 0.06f, 0), V(0, 0.125f, 0)), R(skirt && st.garb == Garb.Dress ? 0.166f : 0.186f, skirt && st.garb == Garb.Dress ? 0.156f : 0.18f), 12);
            if (st.garb == Garb.Robe && !st.sitting) // 前に たれる 帯
            {
                m.Box(st.cloth2, V(0, -0.28f, 0.27f), V(0.13f, 0.66f, 0.02f), V(-9, 0, 0));
                m.Tube(st.cloth2, P(V(0, 0.44f, 0), V(0, 0.52f, 0), V(0, 0.56f, 0)), R(0.215f, 0.18f, 0.1f), 12);
            }
            if (st.garb == Garb.Dress) m.Tube(st.cloth2, P(V(0, 0.48f, 0), V(0, 0.55f, 0)), R(0.17f, 0.09f), 12);
            if (st.garb == Garb.Tunic) m.Tube(st.trim, P(V(0, 0.5f, 0), V(0, 0.565f, 0)), R(0.135f, 0.085f), 10);
            if (st.garb == Garb.Armor)
            {
                m.Tube(st.gear, P(V(0, 0.15f, 0), V(0, 0.34f, 0.01f), V(0, 0.47f, 0), V(0, 0.52f, 0)), R(0.192f, 0.225f, 0.2f, 0.15f), 14);
                m.Tube(st.trim, P(V(0, 0.14f, 0), V(0, 0.17f, 0)), R(0.2f, 0.202f), 14);
            }
            m.Base = Matrix4x4.identity;

            if (!skirt) m.Box(Gold, V(0, 0.092f, 0.145f), V(0.06f, 0.055f, 0.02f)); // バックル
            if (st.garb == Garb.Armor)
            {
                for (int s = -1; s <= 1; s += 2) m.Soft(st.gear, V(0.215f * s, 0.49f, 0), V(0.18f, 0.14f, 0.19f), V(0, 0, -18 * s));
                Star(m, V(0, 0.36f, 0.178f), 0.05f, 0f);
            }
            if (st.apron)
            {
                if (st.garb == Garb.Dress) Wrap(m, White, P(V(0.315f, -0.47f, 48), V(0.28f, -0.33f, 50), V(0.21f, -0.08f, 52), V(0.167f, 0.1f, 50)));
                else Wrap(m, White, P(V(0.262f, -0.3f, 48), V(0.246f, -0.2f, 50), V(0.208f, -0.02f, 52), V(0.192f, 0.1f, 50)));
                Wrap(m, White, P(V(0.19f, 0.1f, 32), V(0.215f, 0.34f, 28), V(0.202f, 0.45f, 26)));
                for (int s = -1; s <= 1; s += 2) m.Limb(White, V(0.085f * s, 0.44f, 0.14f), V(0.075f * s, 0.56f, 0.01f), 0.012f, 0.012f, 5);
            }
            if (st.backpack)
            {
                m.Box(Leather, V(0, 0.27f, -0.22f), V(0.3f, 0.36f, 0.17f)).Box(WoodDark, V(0, 0.42f, -0.225f), V(0.32f, 0.08f, 0.19f));
                m.Cyl(H("9A9A58"), V(0, 0.51f, -0.22f), V(0.13f, 0.4f, 0.13f), V(0, 0, 90)); // まるめた毛布
                for (int s = -1; s <= 1; s += 2) m.Limb(Leather, V(0.11f * s, 0.5f, -0.1f), V(0.115f * s, 0.18f, 0.145f), 0.016f, 0.016f, 5);
            }
            if (st.cape)
            {
                Color cape = st.garb == Garb.Armor ? H("B2362E") : st.trim;
                m.Tube(cape, P(V(-0.17f, 0.5f, 0.05f), V(-0.1f, 0.54f, -0.07f), V(0.1f, 0.54f, -0.07f), V(0.17f, 0.5f, 0.05f)), R(0.03f, 0.045f, 0.045f, 0.03f), 7);
                float b = st.garb == Garb.Armor ? -0.62f : -0.25f;
                m.Skin(cape, V(0, 0.4f, -0.22f), V(-0.18f, 0.52f, -0.09f), V(-0.24f, 0.1f, -0.2f), V(-0.29f, b, -0.25f), V(-0.14f, b - 0.03f, -0.31f), V(0, b, -0.27f), V(0.14f, b - 0.03f, -0.31f), V(0.29f, b, -0.25f), V(0.24f, 0.1f, -0.2f), V(0.18f, 0.52f, -0.09f), V(0, 0.55f, -0.1f), V(-0.18f, 0.52f, -0.09f));
            }
            if (st.carry == Carry.Lute) // むねに かかえた リュート
            {
                m.Soft(H("B5763A"), V(0.09f, 0.1f, 0.21f), V(0.27f, 0.32f, 0.13f), V(0, 0, 58));
                m.Cyl(Shoe, V(0.07f, 0.115f, 0.272f), V(0.08f, 0.012f, 0.08f), V(90, 0, 0));
                m.Limb(WoodDark, V(0.0f, 0.15f, 0.235f), V(-0.43f, 0.37f, 0.22f), 0.022f, 0.016f, 6).Box(WoodDark, V(-0.47f, 0.39f, 0.2f), V(0.1f, 0.05f, 0.04f), V(0, 0, 150));
                m.Limb(White, V(0.13f, 0.09f, 0.28f), V(-0.42f, 0.375f, 0.24f), 0.004f, 0.004f, 4);
            }
            if (st.carry == Carry.GreatSword) // 地面に立てた 大剣
            {
                m.Box(Steel, V(0, -0.36f, 0.34f), V(0.09f, 0.86f, 0.02f)).Box(SteelDark, V(0, -0.33f, 0.34f), V(0.025f, 0.8f, 0.026f));
                m.Box(Gold, V(0, 0.09f, 0.34f), V(0.3f, 0.045f, 0.05f)).Limb(Leather, V(0, 0.1f, 0.34f), V(0, 0.31f, 0.34f), 0.02f, 0.02f, 7).Soft(Gold, V(0, 0.335f, 0.34f), S(0.06f));
            }
            if (st.sitting) m.Soft(Shoe, V(-0.08f, -0.47f, 0.42f), V(0.11f, 0.09f, 0.2f)).Soft(Shoe, V(0.08f, -0.47f, 0.42f), V(0.11f, 0.09f, 0.2f));
            else if (st.garb == Garb.Robe) m.Soft(Shoe, V(-0.1f, -0.765f, 0.2f), V(0.12f, 0.07f, 0.2f)).Soft(Shoe, V(0.1f, -0.765f, 0.2f), V(0.12f, 0.07f, 0.2f));
            else if (st.garb == Garb.Dress)
                for (int s = -1; s <= 1; s += 2)
                    m.Limb(st.skin, V(0.085f * s, -0.45f, 0), V(0.085f * s, -0.7f, 0), 0.05f, 0.04f, 7).Tube(Shoe, P(V(0.085f * s, -0.62f, 0), V(0.085f * s, -0.77f, 0)), R(0.055f, 0.055f), 8).Soft(Shoe, V(0.085f * s, -0.765f, 0.045f), V(0.11f, 0.075f, 0.22f));
        }

        /// <summary>体の前がわに まきつける布（エプロンなど）。各点は (半径, 高さ, 片側の角度)</summary>
        static void Wrap(ModelBuilder m, Color c, Vector3[] rows)
        {
            const int N = 4;
            Vector3 At(Vector3 r, int i)
            {
                float a = Mathf.Lerp(-r.z, r.z, i / (float)N);
                return V(Sn(a) * r.x, r.y, Cs(a) * r.x * 0.78f + 0.006f);
            }
            for (int k = 0; k < rows.Length - 1; k++)
                for (int i = 0; i < N; i++)
                    m.Skin(c, At(rows[k], i), At(rows[k], i + 1), At(rows[k + 1], i + 1), At(rows[k + 1], i));
        }

        static void Face(ModelBuilder h, VillagerStyle st)
        {
            h.Limb(st.skin, V(0, -0.05f, 0), V(0, 0.07f, 0), 0.055f, 0.055f);
            h.Soft(st.skin, V(0, 0.17f, 0), V(0.255f, 0.285f, 0.255f));
            h.Soft(st.skin * 0.94f, V(0, 0.142f, 0.128f), V(0.032f, 0.036f, 0.036f));
            Color brow = st.hair;
            float inner = st.mood == Mood.Worried ? 0.256f : st.mood == Mood.Stern ? 0.224f : 0.242f;
            float outer = st.mood == Mood.Worried ? 0.23f : st.mood == Mood.Stern ? 0.246f : 0.238f;
            float mc = st.mood == Mood.Smile ? 0.012f : st.mood == Mood.Calm ? 0.005f : st.mood == Mood.Worried ? -0.009f : 0f;
            for (int s = -1; s <= 1; s += 2)
            {
                h.Soft(st.skin, V(0.126f * s, 0.16f, -0.005f), V(0.045f, 0.075f, 0.05f));
                h.Limb(brow, V(0.026f * s, inner, 0.119f), V(0.086f * s, outer, 0.1f), 0.009f, 0.006f, 5);
            }
            h.Tube(MouthC, P(V(-0.034f, 0.093f + mc, 0.111f), V(0, 0.091f - mc * 0.6f, 0.118f), V(0.034f, 0.093f + mc, 0.111f)), R(0.004f, 0.007f, 0.004f), 5);
            if (st.blush) Blush(h, V(0, 0.13f, 0.1f), 0.083f, 0.05f);
            if (st.beard)
            {
                h.Tube(st.hair, P(V(0, 0.09f, 0.085f), V(0, 0.0f, 0.12f), V(0, -0.15f, 0.13f), V(0, -0.29f, 0.12f)), R(0.09f, 0.095f, 0.06f, 0.004f), 9);
                for (int s = -1; s <= 1; s += 2)
                    h.Limb(st.hair, V(0.008f * s, 0.118f, 0.126f), V(0.085f * s, 0.075f, 0.115f), 0.02f, 0.006f, 6).Limb(st.hair, V(0.118f * s, 0.2f, 0.03f), V(0.075f * s, 0.05f, 0.08f), 0.035f, 0.04f, 7);
            }
            if (st.bigBeard)
            {
                h.Soft(st.hair, V(0, 0.055f, 0.055f), V(0.27f, 0.2f, 0.2f)).Limb(st.hair, V(0, 0.03f, 0.09f), V(0, -0.13f, 0.12f), 0.1f, 0.01f, 9);
                for (int s = -1; s <= 1; s += 2) h.Limb(st.hair, V(0.006f * s, 0.12f, 0.128f), V(0.09f * s, 0.095f, 0.1f), 0.024f, 0.012f, 6);
                h.Soft(MouthC, V(0, 0.09f, 0.146f), V(0.055f, 0.022f, 0.02f));
            }
            if (st.mustache)
                for (int s = -1; s <= 1; s += 2) h.Tube(st.hair, P(V(0.004f * s, 0.118f, 0.128f), V(0.05f * s, 0.112f, 0.12f), V(0.088f * s, 0.13f, 0.1f)), R(0.017f, 0.013f, 0.003f), 6);
            if (st.glasses)
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int k = 0; k < 10; k++)
                        h.Limb(Gold, V(0.057f * s + Sn(k * 36f) * 0.042f, 0.182f + Cs(k * 36f) * 0.042f, 0.135f), V(0.057f * s + Sn(k * 36f + 36f) * 0.042f, 0.182f + Cs(k * 36f + 36f) * 0.042f, 0.135f), 0.004f, 0.004f, 4);
                    h.Limb(Gold, V(0.098f * s, 0.185f, 0.133f), V(0.128f * s, 0.182f, 0.01f), 0.004f, 0.004f, 4).Limb(Gold, V(0, 0.186f, 0.138f), V(0.016f * s, 0.186f, 0.137f), 0.004f, 0.004f, 4);
                }
            if (st.bandage)
                h.Tube(White, P(V(0, 0.236f, -0.006f), V(0, 0.282f, -0.012f)), R(0.142f, 0.134f), 12).Glow(Prims.SmoothLow, H("C0392B"), V(0.06f, 0.262f, 0.118f), V(0.04f, 0.03f, 0.02f));
        }

        static void Hair(ModelBuilder h, VillagerStyle st)
        {
            if (st.cut == HairCut.None) return;
            Color c = st.hair;
            h.Soft(c, V(0, 0.226f, -0.03f), V(0.288f, 0.25f, 0.278f));
            h.Soft(c, V(0, 0.15f, -0.062f), V(0.272f, 0.28f, 0.2f));
            for (int k = 0; k < 5; k++) // 前髪
            {
                float x = -0.08f + k * 0.04f;
                h.Limb(c, V(x * 0.8f, 0.315f, 0.055f - Mathf.Abs(k - 2) * 0.008f), V(x * 1.12f, 0.246f + (k % 2) * 0.014f, 0.118f - Mathf.Abs(k - 2) * 0.014f), 0.034f, 0.005f, 6);
            }
            switch (st.cut)
            {
                case HairCut.Bob:
                    for (int s = -1; s <= 1; s += 2) h.Soft(c, V(0.108f * s, 0.13f, -0.01f), V(0.085f, 0.25f, 0.2f));
                    h.Soft(c, V(0, 0.07f, -0.08f), V(0.27f, 0.16f, 0.16f));
                    break;
                case HairCut.Long:
                    h.Tube(c, P(V(0, 0.2f, -0.075f), V(0, 0.02f, -0.115f), V(0, -0.24f, -0.15f), V(0, -0.46f, -0.16f)), R(0.13f, 0.135f, 0.105f, 0.015f), 10);
                    for (int s = -1; s <= 1; s += 2) h.Tube(c, P(V(0.115f * s, 0.24f, 0.03f), V(0.134f * s, 0.08f, 0.045f), V(0.125f * s, -0.12f, 0.085f)), R(0.035f, 0.032f, 0.005f), 7);
                    break;
                case HairCut.Bun:
                    h.Soft(c, V(0, 0.37f, -0.09f), S(0.15f)).Tube(st.trim, P(V(0, 0.318f, -0.07f), V(0, 0.335f, -0.077f)), R(0.062f, 0.062f), 9);
                    break;
                case HairCut.Twin:
                    for (int s = -1; s <= 1; s += 2)
                    {
                        h.Tube(c, P(V(0.12f * s, 0.27f, -0.03f), V(0.2f * s, 0.25f, -0.04f), V(0.235f * s, 0.1f, -0.03f), V(0.22f * s, -0.04f, 0f)), R(0.035f, 0.055f, 0.055f, 0.005f), 8);
                        h.Soft(st.trim, V(0.145f * s, 0.275f, -0.03f), S(0.06f)).Limb(st.trim, V(0.145f * s, 0.28f, -0.03f), V(0.17f * s, 0.35f, -0.03f), 0.01f, 0.03f, 5).Limb(st.trim, V(0.145f * s, 0.28f, -0.03f), V(0.1f * s, 0.345f, -0.03f), 0.01f, 0.03f, 5);
                    }
                    break;
                case HairCut.Tail:
                    h.Tube(c, P(V(0, 0.31f, -0.12f), V(0, 0.32f, -0.22f), V(0, 0.16f, -0.29f), V(0, -0.06f, -0.27f)), R(0.045f, 0.068f, 0.06f, 0.005f), 8).Soft(st.trim, V(0, 0.315f, -0.15f), V(0.1f, 0.1f, 0.05f));
                    break;
            }
        }

        static void Hat(ModelBuilder h, VillagerStyle st)
        {
            Color g = st.gear;
            switch (st.hat)
            {
                case HeadGear.Wizard:
                    h.Cyl(g, V(0, 0.29f, -0.01f), V(0.5f, 0.022f, 0.5f), V(-4, 0, 0));
                    h.Tube(g, P(V(0, 0.28f, -0.015f), V(0, 0.4f, -0.025f), V(0, 0.55f, -0.07f), V(0.02f, 0.66f, -0.15f)), R(0.15f, 0.115f, 0.06f, 0.008f), 11);
                    h.Tube(Gold, P(V(0, 0.302f, -0.016f), V(0, 0.335f, -0.018f)), R(0.151f, 0.144f), 12);
                    Star(h, V(0, 0.4f, 0.095f), 0.034f, 0f);
                    break;
                case HeadGear.Helmet:
                    h.Tube(st.garb == Garb.Armor ? H("A9B0B8") : g, P(V(0, 0.2f, -0.015f), V(0, 0.29f, -0.018f), V(0, 0.365f, -0.02f), V(0, 0.4f, -0.02f)), R(0.158f, 0.155f, 0.105f, 0.02f), 14);
                    h.Tube(SteelDark, P(V(0, 0.198f, -0.015f), V(0, 0.226f, -0.015f)), R(0.163f, 0.163f), 14);
                    h.Box(SteelDark, V(0, 0.2f, 0.14f), V(0.022f, 0.11f, 0.02f));
                    h.Tube(H("C0392B"), P(V(0, 0.4f, 0.08f), V(0, 0.47f, 0), V(0, 0.42f, -0.13f), V(0, 0.28f, -0.2f)), R(0.012f, 0.04f, 0.045f, 0.01f), 7); // かざり羽
                    break;
                case HeadGear.Straw:
                    h.Cyl(Straw, V(0, 0.29f, 0), V(0.62f, 0.018f, 0.62f), V(-5, 0, 0)).Soft(Straw, V(0, 0.325f, -0.005f), V(0.31f, 0.2f, 0.31f));
                    h.Tube(H("C0392B"), P(V(0, 0.3f, 0), V(0, 0.335f, 0)), R(0.157f, 0.155f), 12);
                    break;
                case HeadGear.Bandana:
                    h.Soft(g, V(0, 0.262f, -0.014f), V(0.3f, 0.2f, 0.295f)).Soft(g, V(0.02f, 0.2f, -0.165f), S(0.055f));
                    h.Limb(g, V(0.02f, 0.2f, -0.165f), V(0.075f, 0.1f, -0.2f), 0.03f, 0.004f, 5).Limb(g, V(0.02f, 0.2f, -0.165f), V(-0.03f, 0.09f, -0.2f), 0.03f, 0.004f, 5);
                    break;
                case HeadGear.Circlet:
                    h.Tube(Gold, P(V(0, 0.262f, -0.012f), V(0, 0.28f, -0.014f)), R(0.14f, 0.137f), 14).Gem(H("7FD8FF"), V(0, 0.277f, 0.128f), V(0.032f, 0.055f, 0.022f), default, true);
                    break;
                case HeadGear.Feather:
                    h.Cyl(g, V(0, 0.292f, 0), V(0.42f, 0.02f, 0.46f), V(-6, 0, 10)).Soft(g, V(0.01f, 0.33f, -0.01f), V(0.29f, 0.17f, 0.3f));
                    h.Tube(st.trim, P(V(0, 0.302f, 0), V(0, 0.328f, 0)), R(0.147f, 0.147f), 12);
                    h.Tube(White, P(V(0.13f, 0.32f, 0.02f), V(0.2f, 0.45f, -0.05f), V(0.17f, 0.53f, -0.18f)), R(0.012f, 0.035f, 0.004f), 6);
                    break;
                case HeadGear.SunCrown:
                    h.Tube(Gold, P(V(0, 0.262f, -0.012f), V(0, 0.294f, -0.014f)), R(0.143f, 0.138f), 14);
                    for (int k = -3; k <= 3; k++)
                        h.Limb(Gold, V(Sn(k * 24f) * 0.135f, 0.285f, Cs(k * 24f) * 0.135f - 0.012f), V(Sn(k * 24f) * 0.19f, 0.42f - Mathf.Abs(k) * 0.03f, Cs(k * 24f) * 0.16f - 0.012f), 0.02f, 0.003f, 5);
                    h.Glow(Prims.Smooth, H("FFB52E"), V(0, 0.29f, 0.132f), V(0.05f, 0.05f, 0.025f));
                    break;
                case HeadGear.Shawl:
                    h.Soft(g, V(0, 0.2f, -0.045f), V(0.33f, 0.38f, 0.29f)).Tube(g, P(V(0, -0.17f, 0.005f), V(0, -0.15f, 0.005f), V(0, -0.06f, 0), V(0, 0.0f, -0.02f)), R(0.03f, 0.235f, 0.18f, 0.09f), 12);
                    break;
            }
        }

        static Transform Arm(VillagerStyle st, Transform body, int s)
        {
            var a = Piv(s < 0 ? "ArmL" : "ArmR", body, V(0.2f * s, 0.475f, 0));
            bool wide = st.garb == Garb.Robe;
            Vector3 hand = V(0.045f * s, -0.46f, 0.045f);
            var m = new ModelBuilder();
            m.Soft(st.cloth, V(0, -0.01f, 0), V(0.16f, 0.15f, 0.15f));
            if (st.carry == Carry.Pray)
            {
                m.Tube(st.cloth, P(V(0, -0.02f, 0), V(0.05f * s, -0.2f, 0.06f), V(0.01f * s, -0.24f, 0.15f), V(-0.1f * s, -0.16f, 0.24f)), R(0.075f, 0.075f, 0.085f, 0.095f), 9);
                m.Tube(st.cloth2, P(V(-0.085f * s, -0.172f, 0.226f), V(-0.107f * s, -0.155f, 0.247f)), R(0.099f, 0.1f), 9);
                m.Limb(st.skin, V(-0.1f * s, -0.16f, 0.24f), V(-0.166f * s, -0.11f, 0.29f), 0.036f, 0.034f, 7).Soft(st.skin, V(-0.182f * s, -0.075f, 0.3f), V(0.034f, 0.13f, 0.07f), V(-14, 0, 6 * s));
                Mesh(m, a.name + "Mesh", a);
                return a;
            }
            m.Tube(st.cloth, P(V(0, -0.02f, 0), V(0.035f * s, -0.22f, 0), V(0.043f * s, -0.4f, 0.035f)), wide ? R(0.078f, 0.078f, 0.105f) : R(0.074f, 0.06f, 0.052f), 9);
            m.Tube(st.garb == Garb.Armor ? st.gear : wide ? st.cloth2 : st.trim, P(V(0.042f * s, -0.37f, 0.03f), V(0.044f * s, -0.41f, 0.037f)), wide ? R(0.106f, 0.11f) : R(0.058f, 0.057f), 9);
            m.Soft(st.skin, hand, V(0.085f, 0.1f, 0.085f));
            if (st.bandage && s < 0) m.Tube(White, P(V(0.025f * s, -0.14f, 0), V(0.038f * s, -0.27f, 0.006f)), R(0.074f, 0.068f), 9);

            Vector3 g = hand + V(0, 0, 0.035f);
            const float Ground = -1.24f;
            if (s > 0)
                switch (st.carry)
                {
                    case Carry.Staff:
                        m.Limb(Wood, V(g.x, Ground, g.z), V(g.x, 0.28f, g.z), 0.022f, 0.026f, 7);
                        m.Tube(Wood, P(V(g.x, 0.26f, g.z), V(g.x + 0.08f, 0.36f, g.z), V(g.x + 0.05f, 0.48f, g.z), V(g.x - 0.05f, 0.47f, g.z)), R(0.026f, 0.026f, 0.02f, 0.006f), 7);
                        m.Gem(H("7FE7FF"), V(g.x + 0.005f, 0.39f, g.z), S(0.1f), default, true);
                        break;
                    case Carry.Spear:
                        m.Limb(WoodDark, V(g.x, Ground, g.z), V(g.x, 0.72f, g.z), 0.02f, 0.018f, 7).Cone(Steel, V(g.x, 0.84f, g.z), V(0.09f, 0.26f, 0.035f)).Soft(H("C0392B"), V(g.x, 0.7f, g.z), V(0.07f, 0.09f, 0.07f));
                        break;
                    case Carry.Axe:
                    {
                        // 刃は ななめ外むき（正面から見ても オノと分かるように）
                        Vector3 Blade(float side, float y, float d) => V(g.x + d * 0.92f - side * 0.39f, y, g.z + d * 0.39f + side * 0.92f);
                        m.Limb(Wood, V(g.x, Ground, g.z), V(g.x, 0.02f, g.z), 0.024f, 0.022f, 7);
                        m.Box(SteelDark, Blade(0f, -0.06f, 0.03f), V(0.12f, 0.13f, 0.045f), V(0, -23, 0));
                        for (int k = -1; k <= 1; k += 2)
                            m.Skin(Steel, Blade(0.021f * k, -0.06f, 0.06f), Blade(0.021f * k, 0f, 0.09f), Blade(0f, 0.1f, 0.2f), Blade(0f, -0.06f, 0.25f), Blade(0f, -0.22f, 0.2f), Blade(0.021f * k, -0.12f, 0.09f));
                        break;
                    }
                    case Carry.Hoe:
                        m.Limb(Wood, V(g.x, Ground, g.z), V(g.x, 0.34f, g.z), 0.02f, 0.02f, 7).Box(SteelDark, V(g.x + 0.1f, 0.32f, g.z), V(0.2f, 0.03f, 0.15f), V(0, 0, -24));
                        break;
                    case Carry.SunStaff:
                        m.Limb(H("6B4226"), V(g.x, Ground, g.z), V(g.x, 0.36f, g.z), 0.022f, 0.02f, 7).Glow(Prims.Smooth, H("FFC84A"), V(g.x, 0.5f, g.z), V(0.16f, 0.16f, 0.05f));
                        for (int k = 0; k < 8; k++) m.Limb(Gold, V(g.x + Sn(k * 45f) * 0.085f, 0.5f + Cs(k * 45f) * 0.085f, g.z), V(g.x + Sn(k * 45f) * 0.17f, 0.5f + Cs(k * 45f) * 0.17f, g.z), 0.02f, 0.003f, 5);
                        break;
                }
            if (s < 0 && st.carry == Carry.Book)
            {
                // 開いた本（両手の間に くるように 左手の先に付ける）
                Vector3 b = hand + V(0.1f, -0.05f, 0.02f);
                m.Box(H("7A2E2E"), b + V(-0.075f, -0.012f, 0), V(0.16f, 0.012f, 0.22f), V(0, 0, 8)).Box(H("7A2E2E"), b + V(0.075f, -0.012f, 0), V(0.16f, 0.012f, 0.22f), V(0, 0, -8));
                m.Box(H("F6EFD9"), b + V(-0.072f, 0, 0), V(0.145f, 0.016f, 0.2f), V(0, 0, 8)).Box(H("F6EFD9"), b + V(0.072f, 0, 0), V(0.145f, 0.016f, 0.2f), V(0, 0, -8));
            }
            Mesh(m, a.name + "Mesh", a);

            Vector3 rest = V(0, 0, 5 * s);
            switch (st.carry)
            {
                case Carry.Book: rest = V(-58, -16 * s, 0); break;
                case Carry.Lute: rest = s > 0 ? V(-52, -34, 0) : V(-82, -20, 0); break;
                case Carry.GreatSword: rest = V(-40, -20 * s, 0); break;
            }
            if (st.sitting) rest = V(-38, -12 * s, 0);
            a.localRotation = Quaternion.Euler(rest);
            return a;
        }

        // =====================================================================
        // 案内役のミル（ほうき星の こぎつね）
        // =====================================================================

        /// <summary>勇者といっしょに旅をする、空とぶ こぎつね。しっぽが ほうき星になっている。</summary>
        public static GameObject CometFox()
        {
            var root = new GameObject("CometFox");
            var rig = root.AddComponent<CreatureRig>();
            Color fur = H("F2F8FF"), tip = H("4F74D8"), pink = H("FFB7C2"), scarf = H("E0483E"), comet = H("8FE3FF"), gold = H("FFE27A");
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            m.Soft(fur, V(0, 0, -0.02f), V(0.165f, 0.155f, 0.22f), V(-14, 0, 0)).Soft(White, V(0, 0.01f, 0.065f), V(0.12f, 0.13f, 0.09f));
            m.Tube(scarf, P(V(0, 0.045f, 0.045f), V(0, 0.082f, 0.062f)), R(0.082f, 0.076f), 11).Soft(scarf, V(0.03f, 0.045f, 0.125f), V(0.05f, 0.05f, 0.04f));
            m.Skin(scarf, V(-0.03f, 0.07f, -0.02f), V(0.03f, 0.075f, -0.02f), V(0.075f, 0.1f, -0.15f), V(0.05f, 0.075f, -0.24f), V(0.02f, 0.085f, -0.17f), V(-0.02f, 0.07f, -0.25f), V(-0.035f, 0.08f, -0.14f));
            Mesh(m, "BodyMesh", body);

            var head = Piv("Head", body, V(0, 0.1f, 0.08f));
            var h = new ModelBuilder();
            h.Soft(fur, V(0, 0.035f, 0.02f), V(0.215f, 0.18f, 0.185f));
            for (int s = -1; s <= 1; s += 2)
            {
                h.Soft(fur, V(0.075f * s, 0.0f, 0.03f), V(0.1f, 0.085f, 0.1f));
                h.Limb(tip, V(0.03f * s, 0.075f, 0.105f), V(0.062f * s, 0.082f, 0.094f), 0.006f, 0.004f, 5);
            }
            h.Soft(White, V(0, -0.012f, 0.1f), V(0.09f, 0.062f, 0.085f)).Soft(Black, V(0, 0.006f, 0.142f), V(0.028f, 0.02f, 0.018f));
            h.Tube(MouthC, P(V(-0.02f, -0.018f, 0.135f), V(-0.009f, -0.024f, 0.14f), V(0, -0.016f, 0.143f), V(0.009f, -0.024f, 0.14f), V(0.02f, -0.018f, 0.135f)), R(0.003f, 0.003f, 0.003f, 0.003f, 0.003f), 4);
            Blush(h, V(0, 0.004f, 0.092f), 0.074f, 0.045f);
            Star(h, V(0, 0.088f, 0.1f), 0.024f, 0f); // ひたいの 星
            Mesh(h, "HeadMesh", head);
            rig.eyes = CuteEyes(head, V(0, 0.04f, 0.1f), 0.05f, 0.052f, H("3E7BE0"));

            Transform Ear(string n, float s)
            {
                var e = Piv(n, head, V(0.06f * s, 0.1f, 0.005f));
                var em = new ModelBuilder();
                em.Tube(fur, P(V(0, -0.02f, 0), V(0.018f * s, 0.05f, 0), V(0.034f * s, 0.1f, -0.005f)), R(0.046f, 0.036f, 0.018f), 8);
                em.Limb(tip, V(0.03f * s, 0.085f, -0.004f), V(0.05f * s, 0.155f, -0.01f), 0.024f, 0.002f, 8).Soft(pink, V(0.016f * s, 0.045f, 0.026f), V(0.036f, 0.07f, 0.02f), V(0, 0, -14 * s));
                Mesh(em, n + "Mesh", e);
                return e;
            }
            rig.leftWing = Ear("EarL", -1);
            rig.rightWing = Ear("EarR", 1);

            var tail = Piv("Tail", body, V(0, 0.0f, -0.11f));
            var t = new ModelBuilder();
            t.Tube(fur, P(V(0, 0, 0), V(0, 0.04f, -0.08f), V(0, 0.12f, -0.15f), V(0, 0.2f, -0.18f)), R(0.03f, 0.065f, 0.082f, 0.07f), 10);
            t.Tube(comet, P(V(0, 0.18f, -0.175f), V(0, 0.27f, -0.18f), V(0, 0.36f, -0.15f)), R(0.076f, 0.055f, 0.02f), 9, true);
            t.Tube(gold, P(V(0, 0.33f, -0.162f), V(0, 0.4f, -0.12f), V(0, 0.45f, -0.06f)), R(0.032f, 0.02f, 0.002f), 7, true);
            for (int k = 0; k < 4; k++) t.Gem(k % 2 == 0 ? gold : White, V(Sn(k * 90f + 20f) * 0.1f, 0.2f + k * 0.07f, -0.16f + Cs(k * 90f + 20f) * 0.08f), S(0.028f - k * 0.003f), V(0, k * 30, 0), true);
            Mesh(t, "TailMesh", tail);

            rig.legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                float s = i % 2 == 0 ? -1 : 1, z = i < 2 ? 0.055f : -0.085f;
                rig.legs[i] = Piv("Leg" + i, body, V(0.05f * s, -0.05f, z));
                var l = new ModelBuilder();
                l.Tube(fur, P(V(0, 0.01f, 0), V(0, -0.045f, i < 2 ? 0.015f : -0.02f)), R(0.028f, 0.022f), 7).Soft(tip, V(0, -0.058f, i < 2 ? 0.024f : -0.018f), V(0.044f, 0.036f, 0.052f));
                Mesh(l, "LegMesh" + i, rig.legs[i]);
                rig.legs[i].localRotation = Quaternion.Euler(i < 2 ? -28 : 34, 0, 0);
            }
            rig.body = body; rig.head = head; rig.tail = tail;
            rig.bobAmp = 0.022f; rig.bobSpeed = 3.2f; rig.flapAngle = 5f; rig.flapSpeed = 2.6f; rig.tailSwing = 22f; rig.legSwing = 14f; rig.legSpeed = 5f;
            rig.Init();
            return root;
        }

        /// <summary>行き先をさす 金の矢じるし（+Z の方向をさす。上面が +Y）</summary>
        public static GameObject GuideArrow()
        {
            var m = new ModelBuilder();
            Color gold = H("FFD23E"), pale = H("FFF0B0");
            for (int k = 0; k < 3; k++) // くの字が 3 つ、だんだん大きく
            {
                float z = -0.11f + k * 0.085f, w = 0.05f + k * 0.022f, r = 0.011f + k * 0.004f;
                m.Tube(k == 2 ? pale : gold, P(V(-w, 0, z - w * 0.9f), V(0, 0, z), V(w, 0, z - w * 0.9f)), R(r * 0.6f, r, r * 0.6f), 6, true);
            }
            m.Tube(pale, P(V(0, 0, 0.05f), V(0, 0, 0.09f), V(0, 0, 0.16f)), R(0.012f, 0.03f, 0.002f), 6, true);
            return m.Build("GuideArrow");
        }

        /// <summary>頭の上の目じるし。main：いま話すべき人の「！」／そうでなければ「…」</summary>
        public static GameObject NewsMark(bool main)
        {
            var m = new ModelBuilder();
            if (main)
            {
                m.Tube(H("FFD23E"), P(V(0, 0.13f, 0), V(0, 0.24f, 0), V(0, 0.4f, 0), V(0, 0.45f, 0)), R(0.028f, 0.048f, 0.066f, 0.045f), 10, true);
                m.Glow(Prims.Smooth, H("FFD23E"), V(0, 0.045f, 0), S(0.095f));
            }
            else
            {
                m.Soft(White, V(0, 0.13f, 0), V(0.32f, 0.2f, 0.09f)).Limb(White, V(-0.04f, 0.06f, 0), V(-0.085f, -0.02f, 0), 0.035f, 0.003f, 6);
                for (int k = -1; k <= 1; k++) m.Soft(H("4A4F63"), V(k * 0.075f, 0.13f, 0), V(0.04f, 0.04f, 0.1f));
            }
            return m.Build("NewsMark");
        }

        /// <summary>よるぐもの糸に つかまった 吟遊詩人（顔だけ出ている）。原点は まゆの中心</summary>
        public static GameObject CocoonBard()
        {
            var root = new GameObject("CocoonBard");
            var rig = root.AddComponent<CreatureRig>();
            var body = Piv("Body", root.transform, Vector3.zero);
            var m = new ModelBuilder();
            Color sack = H("DDE2F2"), shade = H("B9BFD6");
            m.Tube(sack, P(V(0, -0.72f, 0), V(0, -0.5f, 0), V(0, -0.1f, 0), V(0, 0.3f, 0), V(0, 0.56f, 0), V(0, 0.72f, -0.03f)), R(0.03f, 0.24f, 0.34f, 0.31f, 0.2f, 0.06f), 12);
            for (int k = 0; k < 7; k++) // まきついた糸
            {
                float y = -0.5f + k * 0.13f, r = 0.36f - Mathf.Abs(k - 3) * 0.028f;
                var a = new Vector3[9];
                var w = new float[9];
                for (int i = 0; i < 9; i++)
                {
                    a[i] = V(Sn(i * 45f) * r, y + Sn(i * 45f + k * 70f) * 0.07f, Cs(i * 45f) * r);
                    w[i] = 0.014f;
                }
                m.Tube(shade, a, w, 5);
            }
            m.Limb(sack, V(0, 0.68f, -0.03f), V(0, 1.7f, -0.05f), 0.025f, 0.012f, 5);
            Mesh(m, "BodyMesh", body);
            var head = Piv("Head", body, V(0, 0.16f, 0.2f));
            head.localScale = S(1.25f);
            var st = VillagerStyle.Bard;
            st.mood = Mood.Worried;
            var h = new ModelBuilder();
            Face(h, st);
            Hair(h, st);
            Mesh(h, "HeadMesh", head);
            rig.eyes = CuteEyes(head, V(0, 0.182f, 0.109f), 0.057f, 0.048f, st.eye);
            rig.body = body; rig.head = head; rig.bobAmp = 0.012f; rig.bobSpeed = 1.6f;
            rig.Init();
            return root;
        }
    }
}
