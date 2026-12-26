using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 「いま そこで何が起きているか」を見せる場所づくり：
    ///  ・人が待つキャンプ（畑・森・遺跡・北のとりで・月の谷・太陽の神殿の手前）… モンスターが入ってこない
    ///  ・物語の進みぐあいで変わる小物（あらされた畑→みのった畑、バリケード、夜のたいまつ、おまつり など）
    /// </summary>
    public partial class World
    {
        // =====================================================================
        // 人のいる場所
        // =====================================================================

        /// <summary>地面をならしておく円（x, z, 半径, 高さ）</summary>
        static readonly Vector4[] Flats =
        {
            new Vector4(-26f, -27.5f, 11f, 0.5f),  // ハンスの はたけ
            new Vector4(31f, -30.5f, 9f, 0.6f),    // りんごの おか
            new Vector4(44f, -6f, 5f, 0.6f),       // ゴブリンの かくれが（東）
            new Vector4(-42f, -7f, 5f, 0.6f),      // ゴブリンの かくれが（西）
            new Vector4(51f, 15f, 7.5f, 0.8f),     // きこりの キャンプ
            new Vector4(-51f, 12.5f, 7.5f, 0.8f),  // 学者の キャンプ
            new Vector4(12.5f, 42f, 7.5f, 0.8f),   // 北の とりで
            new Vector4(39f, 64f, 5f, 0.8f),       // 月の谷の 手前
            new Vector4(-33.5f, 64f, 5f, 0.8f),    // 太陽の神殿の 手前
        };

        /// <summary>モンスターの来ないキャンプ（x, z, 半径）</summary>
        static readonly Vector3[] SafeCamps =
        {
            new Vector3(-19.5f, -27.5f, 4f), new Vector3(51f, 15f, 6.5f), new Vector3(-51f, 12f, 6.5f),
            new Vector3(12f, 42f, 6.5f), new Vector3(39f, 64f, 4.5f), new Vector3(-33.5f, 64f, 4.5f),
        };

        public static readonly Vector3 SeraPos = new Vector3(2.4f, 0f, -34f);
        public static readonly Vector3 FarmPos = new Vector3(-19.3f, 0f, -27.2f);
        public static readonly Vector3 OrchardPos = new Vector3(31f, 0f, -30.5f);
        public static readonly Vector3 ForestCampPos = new Vector3(51f, 0f, 15f);
        public static readonly Vector3 RuinsCampPos = new Vector3(-51f, 0f, 12.5f);
        public static readonly Vector3 OutpostPos = new Vector3(12.5f, 0f, 42f);
        public static readonly Vector3 MoonPost = new Vector3(39f, 0f, 64f);
        public static readonly Vector3 SunPost = new Vector3(-33.5f, 0f, 64f);
        public static readonly Vector3 MapBoardPos = new Vector3(4.2f, 0f, 10.2f);
        /// <summary>語り部ヨナの ゆりいす（x, z, 向き）</summary>
        static readonly Vector3 YonaSeat = new Vector3(7.4f, 8.6f, 215f);

        public static bool InCamp(Vector3 p, float margin)
        {
            foreach (var c in SafeCamps)
                if ((p.x - c.x) * (p.x - c.x) + (p.z - c.y) * (p.z - c.y) < (c.z + margin) * (c.z + margin)) return true;
            return false;
        }

        static float FlattenCamps(float x, float z, float h)
        {
            foreach (var f in Flats)
            {
                float dx = x - f.x, dz = z - f.y, d2 = dx * dx + dz * dz, outer = f.z + 7f;
                if (d2 < outer * outer) h = Mathf.Lerp(f.w, h, Smooth(f.z, outer, Mathf.Sqrt(d2)));
            }
            return h;
        }

        static bool OnFlat(float x, float z, float margin)
        {
            foreach (var f in Flats)
                if ((x - f.x) * (x - f.x) + (z - f.y) * (z - f.y) < (f.z + margin) * (f.z + margin)) return true;
            return false;
        }

        /// <summary>地面メッシュの表面の高さ（3m 格子の三角形と同じ補間）。小物が浮いたり うまったりしない。</summary>
        public static float SurfaceAt(float x, float z)
        {
            if (z > FinalZone) return 0f;
            const float half = Size / 2f;
            float gx = Mathf.Clamp((x + half) / Cell, 0f, Size / Cell - 0.001f), gz = Mathf.Clamp((z + half) / Cell, 0f, Size / Cell - 0.001f);
            int i = (int)gx, j = (int)gz;
            float u = gx - i, v = gz - j, h00 = GridHeight(i, j), h11 = GridHeight(i + 1, j + 1);
            if (v >= u)
            {
                float h01 = GridHeight(i, j + 1);
                return h00 + v * (h01 - h00) + u * (h11 - h01);
            }
            float h10 = GridHeight(i + 1, j);
            return h00 + u * (h10 - h00) + v * (h11 - h10);
        }

        static float YawTo(Vector3 from, float x, float z) => Mathf.Atan2(x - from.x, z - from.z) * Mathf.Rad2Deg;

        // =====================================================================
        // 物語で変わる小物
        // =====================================================================

        struct StoryProp
        {
            public GameObject go;
            public System.Func<Quest, bool> show;
        }

        readonly List<StoryProp> storyProps = new List<StoryProp>();

        /// <summary>show が true の間だけ見える小物のまとまり。t の子にした当たり判定や ほのおも いっしょに切りかわる。</summary>
        void StoryProps(string name, System.Func<Quest, bool> show, System.Action<ModelBuilder, Transform> build)
        {
            var t = new GameObject(name).transform;
            t.SetParent(transform, false);
            var mb = new ModelBuilder();
            build(mb, t);
            if (!mb.IsEmpty) mb.Build(name + "Mesh", t);
            storyProps.Add(new StoryProp { go = t.gameObject, show = show });
        }

        /// <summary>クエストが進むたびに呼ばれ、村や各地のようすを 物語に合わせる。</summary>
        public void RefreshStory()
        {
            var q = Game.Quest;
            foreach (var p in storyProps) p.go.SetActive(p.show(q));
            PlaceCast();
            RefreshRoads();
        }

        void OnDestroy()
        {
            if (Game.Quest != null) Game.Quest.Changed -= RefreshStory;
        }

        static readonly Color FireOuter = ModelFactory.H("FF8A2E"), FireInner = ModelFactory.H("FFE27A");

        static void AddFlame(Transform parent, Vector3 pos, float size)
        {
            var f = ModelFactory.Flame(size, FireOuter, FireInner);
            f.transform.SetParent(parent, false);
            f.transform.position = pos;
            f.AddComponent<FlameFx>();
        }

        /// <summary>看板などに文字を書く。forward は 読む人の 見る向き</summary>
        static void SignText(Transform parent, string name, Vector3 pos, Quaternion rot, string text, float w, float h, int size, Color color)
        {
            const float scale = 0.002f;
            var c = UIFactory.WorldCanvas(name, new Vector2(w / scale, h / scale), scale, parent);
            c.transform.SetPositionAndRotation(pos, rot);
            UIFactory.Text(c.transform, text, size, color, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        static readonly Color Ink = new Color(0.98f, 0.94f, 0.82f);

        /// <summary>行き先の矢じるしを たばねた 道案内</summary>
        void ArrowSign(ChunkBuilder cb, Transform col, float x, float z, params (Place place, string text, float tx, float tz)[] arms)
        {
            Vector3 p = Ground(x, z);
            float h = 1.2f + arms.Length * 0.4f;
            ModelFactory.ArrowPost(cb.At(p), p, h);
            CapCol(col, p, 0.15f, h);
            for (int i = 0; i < arms.Length; i++)
            {
                Vector3 b = p + Vector3.up * (h - 0.25f - i * 0.4f);
                float yaw = YawTo(p, arms[i].tx, arms[i].tz);
                ModelFactory.ArrowBoard(cb.At(p), b, yaw, ModelFactory.PlaceColor(arms[i].place));
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                for (int s = -1; s <= 1; s += 2)
                    SignText(transform, "ArrowText", b + q * new Vector3(0.037f * s, 0f, 0.72f), Quaternion.LookRotation(q * new Vector3(-s, 0f, 0f)), arms[i].text, 1.02f, 0.3f, arms[i].text.Length > 7 ? 60 : 72, Ink);
            }
        }

        void DangerSign(ChunkBuilder cb, float x, float z, float yaw, string text) => DangerSign(cb.At(new Vector3(x, 0f, z)), transform, x, z, yaw, text);

        void DangerSign(ModelBuilder mb, Transform parent, float x, float z, float yaw, string text)
        {
            Vector3 p = Ground(x, z);
            ModelFactory.DangerSign(mb, p, yaw);
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            SignText(parent, "DangerText", p + Vector3.up * 0.82f + q * new Vector3(0f, 0f, 0.032f), Quaternion.LookRotation(q * Vector3.back), text, 0.9f, 0.28f, 66, Ink);
        }

        /// <summary>「しらべる」で ようすが分かる場所</summary>
        void Examine(Vector3 pos, float promptHeight, System.Func<string[]> lines, System.Func<bool> active = null, float range = 2.2f, string prompt = "しらべる")
        {
            var go = new GameObject("Examine");
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            var e = go.AddComponent<ExamineSpot>();
            e.PromptText = prompt;
            e.PromptHeight = promptHeight;
            e.Range = range;
            e.Lines = lines;
            e.Active = active;
        }

        /// <summary>たき火（やすむと すこし回復する）</summary>
        void RestFire(ChunkBuilder cb, Transform col, float x, float z)
        {
            Vector3 p = Ground(x, z);
            ModelFactory.Campfire(cb.At(p), p);
            AddFlame(transform, p + Vector3.up * 0.1f, 0.8f);
            CapCol(col, p, 0.45f, 0.8f);
            var go = new GameObject("RestFire");
            go.transform.SetParent(transform, false);
            go.transform.position = p;
            var r = go.AddComponent<CampfireRest>();
            r.PromptText = "たきびで やすむ";
            r.PromptHeight = 1.35f;
            r.Range = 1.9f;
        }

        // =====================================================================
        // それぞれの場所
        // =====================================================================

        void BuildStoryPlaces(ChunkBuilder cb, Transform col)
        {
            BuildVillageLife(cb, col);
            BuildShrineTablets(cb, col);
            BuildFarm(cb, col);
            BuildOrchard(cb, col);
            BuildForestCamp(cb, col);
            BuildRuinsCamp(cb, col);
            BuildOutpost(cb, col);
            BuildNightPosts(cb, col);
            BuildDangerPlaces(cb, col);
            BuildRoads(cb, col);
        }

        /// <summary>家の正面を +Z とした位置</summary>
        static Vector3 HouseLocal(float cx, float cz, float lx, float lz, out float yaw)
        {
            yaw = Mathf.Atan2(-cx, -cz) * Mathf.Rad2Deg;
            Vector3 p = new Vector3(cx, 0f, cz) + Quaternion.Euler(0f, yaw, 0f) * new Vector3(lx, 0f, lz);
            return Ground(p.x, p.z);
        }

        // --- 村のくらし：店のかんばん、屋台、せんたくもの、からっぽの台座、門のバリケード、夜のあかり、おまつり ---

        void BuildVillageLife(ChunkBuilder cb, Transform col)
        {
            var mb = cb.At(Vector3.zero);
            float yaw;
            foreach (bool inn in new[] { true, false })
            {
                float x = inn ? -11f : 11f;
                Vector3 s = HouseLocal(x, 5f, -2.75f, 2.9f, out yaw);
                ModelFactory.ShopSign(mb, s, yaw, inn);
                CapCol(col, s, 0.12f, 2.6f);
                Quaternion q = Quaternion.Euler(0f, yaw, 0f);
                for (int k = -1; k <= 1; k += 2)
                    SignText(transform, "ShopText", s + q * new Vector3(0.55f, 1.6f, 0.02f * k), Quaternion.LookRotation(q * new Vector3(0f, 0f, -k)), inn ? "やどや" : "どうぐや", 1.1f, 0.26f, 84, Ink);
            }
            ModelFactory.Bench(mb, HouseLocal(-11f, 5f, 2.5f, 2.9f, out yaw), yaw);
            ModelFactory.Laundry(mb, Ground(-15.8f, 8.6f), Ground(-13.4f, 12f));
            Vector3 b = HouseLocal(11f, 5f, 2.1f, 2.85f, out yaw);
            ModelFactory.Barrel(mb, b);
            ModelFactory.Crate(mb, HouseLocal(11f, 5f, 2.9f, 2.8f, out _), yaw + 12f);
            ModelFactory.Crate(mb, HouseLocal(11f, 5f, 2.8f, 2.8f, out _) + Vector3.up * 0.7f, yaw - 20f, 0.7f);
            BoxCol(col, HouseLocal(11f, 5f, 2.5f, 2.8f, out _) + Vector3.up * 0.5f, new Vector3(1.6f, 1f, 0.7f), yaw);

            // 屋台：東は ボブの くだもの、西は リナの おはな
            ModelFactory.Stall(mb, Ground(10f, -3.6f), -90f, ModelFactory.H("C0392B"), 0);
            ModelFactory.Stall(mb, Ground(-10f, -3.8f), 90f, ModelFactory.H("E08AB4"), 2);
            BoxCol(col, Ground(10f, -3.6f) + Vector3.up * 0.48f, new Vector3(2.3f, 0.96f, 0.85f), 90f);
            BoxCol(col, Ground(-10f, -3.8f) + Vector3.up * 0.48f, new Vector3(2.3f, 0.96f, 0.85f), 90f);
            ModelFactory.AppleBasket(mb, Ground(9.2f, -5.4f), false);
            ModelFactory.Sack(mb, Ground(11.4f, -1.9f), 40f);

            ModelFactory.FlowerBed(mb, Ground(-9.4f, 12.8f), 1.1f, 1);
            ModelFactory.FlowerBed(mb, Ground(-1.6f, 13.6f), 0.8f, 3);
            ModelFactory.Bench(mb, Ground(-6.6f, -1.4f), 40f);
            ModelFactory.RockingChair(mb, Ground(YonaSeat.x, YonaSeat.y), YonaSeat.z);
            ModelFactory.FlowerBed(mb, Ground(8.6f, 11.2f), 0.7f, 2);
            ModelFactory.Crate(mb, Ground(-6.4f, 19.8f), 15f);
            ModelFactory.Barrel(mb, Ground(-7.3f, 19.4f));
            ModelFactory.WeaponRack(mb, Ground(6.4f, 20.2f), 200f);
            ModelFactory.Cart(mb, Ground(15.8f, 4.6f), 200f, false);
            ModelFactory.HayBale(mb, Ground(-16.4f, -13.4f), 30f);

            // からっぽの台座：ひびと、村の人たちの おそなえ
            StoryProps("EmptyPedestal", q => !q.Finished, (m, t) =>
            {
                Vector3 p = Ground(PedestalPos.x, PedestalPos.z);
                var crack = ModelFactory.H("2B2622");
                m.Limb(crack, p + new Vector3(-0.45f, 1.115f, -0.4f), p + new Vector3(0.05f, 1.115f, 0.05f), 0.012f, 0.02f, 4).Limb(crack, p + new Vector3(0.05f, 1.115f, 0.05f), p + new Vector3(0.42f, 1.115f, 0.3f), 0.02f, 0.008f, 4);
                for (int k = 0; k < 6; k++)
                {
                    float a = k * 60f * Mathf.Deg2Rad;
                    Vector3 c = p + new Vector3(Mathf.Sin(a) * 0.95f, 0f, Mathf.Cos(a) * 0.95f);
                    if (k % 2 == 0)
                    {
                        m.Cyl(ModelFactory.H("F5F5F5"), c + Vector3.up * 0.12f, new Vector3(0.09f, 0.24f, 0.09f));
                        m.Glow(Prims.Gem, FireInner, c + Vector3.up * 0.3f, new Vector3(0.05f, 0.12f, 0.05f));
                    }
                    else ModelFactory.Flowers(m, c, k);
                }
            });
            Examine(Ground(PedestalPos.x, PedestalPos.z), 1.75f, Story.PedestalLines, null, 2.3f);

            // 東の門は第3章、西の門は第4章になるまで、バリケードで ふさがれている
            foreach (int s in new[] { 1, -1 })
            {
                float g = 23.2f * s;
                var opens = s > 0 ? QuestStep.Ogre : QuestStep.Golem;
                StoryProps(s > 0 ? "EastGateClosed" : "WestGateClosed", q => q.Step < opens, (m, t) =>
                {
                    for (int k = -1; k <= 1; k++)
                    {
                        ModelFactory.Barricade(m, Ground(g, 2.45f * k), 90f, 2.3f);
                        BoxCol(t, Ground(g, 2.45f * k) + Vector3.up * 0.6f, new Vector3(0.7f, 1.3f, 2.4f), 0f);
                    }
                    DangerSign(m, t, g - 1.5f * s, 2.7f, -90f * s, "とおれません");
                });
                StoryProps(s > 0 ? "EastGateOpen" : "WestGateOpen", q => q.Step >= opens, (m, t) =>
                {
                    ModelFactory.Barricade(m, Ground(g + 1.2f * s, 5.6f), 90f - 25f * s, 2.3f);
                    ModelFactory.Barricade(m, Ground(g + 1.2f * s, -5.6f), 90f + 25f * s, 2.3f);
                });
                Examine(Ground(g, 0f), 1.7f, () => Story.GateLines(s > 0), () => Game.Quest.Step < opens, 3f);
            }

            // 夜：門の たいまつと、みんなで かこむ たき火
            StoryProps("NightLights", q => q.Night, (m, t) =>
            {
                foreach (var p in new[] { new Vector2(2.9f, -22.6f), new Vector2(-2.9f, -22.6f), new Vector2(5.2f, 22.4f), new Vector2(-5.2f, 22.4f), new Vector2(21.6f, 3.6f), new Vector2(21.6f, -3.6f), new Vector2(-21.6f, 3.6f), new Vector2(-21.6f, -3.6f), new Vector2(2.4f, 11.6f) })
                {
                    ModelFactory.TorchStand(m, Ground(p.x, p.y));
                    AddFlame(t, Ground(p.x, p.y) + Vector3.up * 1.58f, 0.42f);
                }
                Vector3 f = Ground(4f, -5.2f);
                ModelFactory.Campfire(m, f);
                AddFlame(t, f + Vector3.up * 0.1f, 0.95f);
                for (int k = 0; k < 3; k++)
                {
                    float a = (k * 100f + 20f) * Mathf.Deg2Rad;
                    m.Cyl(ModelFactory.H("6B4A2E"), f + new Vector3(Mathf.Sin(a) * 1.5f, 0.18f, Mathf.Cos(a) * 1.5f), new Vector3(0.36f, 1.4f, 0.36f), new Vector3(90f, k * 100f + 110f, 0f));
                }
            });

            // 朝がもどった村の おまつり
            StoryProps("Festival", q => q.Finished, (m, t) =>
            {
                Vector3 Up(float x, float z, float h) => Ground(x, z) + Vector3.up * h;
                ModelFactory.Garland(m, Up(-7f, -6f, 2.75f), Up(7f, -6f, 2.75f));
                ModelFactory.Garland(m, Up(-4f, 17f, 2.75f), Up(4f, 17f, 2.75f));
                ModelFactory.Garland(m, Up(-7f, -6f, 2.75f), Up(-8.7f, 4.2f, 3.2f));
                ModelFactory.Garland(m, Up(7f, -6f, 2.75f), Up(8.7f, 4.2f, 3.2f));
                ModelFactory.Garland(m, Up(-8.7f, 4.2f, 3.2f), Up(-4f, 17f, 2.75f));
                ModelFactory.Garland(m, Up(8.7f, 4.2f, 3.2f), Up(4f, 17f, 2.75f));
                ModelFactory.FeastTable(m, Ground(-3.4f, -5.4f), 25f);
                ModelFactory.FeastTable(m, Ground(3.6f, -5.4f), -25f);
                BoxCol(t, Up(-3.4f, -5.4f, 0.4f), new Vector3(3f, 0.8f, 1f), 25f);
                BoxCol(t, Up(3.6f, -5.4f, 0.4f), new Vector3(3f, 0.8f, 1f), -25f);
                for (int k = 0; k < 12; k++) ModelFactory.Flowers(m, Ground(Mathf.Sin(k * 0.52f) * 8.4f, Mathf.Cos(k * 0.52f) * 8.4f), k);
            });
        }

        // --- ほこらの石碑：むかしの物語 ---

        void BuildShrineTablets(ChunkBuilder cb, Transform col)
        {
            float[] angles = { 247.5f, 292.5f, 67.5f, 112.5f, 157.5f };
            for (int i = 0; i < angles.Length; i++)
            {
                float a = angles[i] * Mathf.Deg2Rad;
                Vector3 p = Ground(ShrineCenter.x + Mathf.Sin(a) * 6.2f, ShrineCenter.z + Mathf.Cos(a) * 6.2f);
                float yaw = angles[i] + 180f; // 剣のほうを向く
                int motif = i;
                if (i < 4) ModelFactory.StoryTablet(cb.At(p), p, yaw, i);
                else
                {
                    StoryProps("BlankTablet", q => !q.Finished, (m, t) => ModelFactory.StoryTablet(m, p, yaw, -1));
                    StoryProps("HeroTablet", q => q.Finished, (m, t) => ModelFactory.StoryTablet(m, p, yaw, 4));
                }
                BoxCol(col, p + Vector3.up * 1.2f, new Vector3(1.9f, 2.4f, 0.7f), yaw);
                Examine(p, 2.75f, () => Story.TabletLines(motif), () => Game.Quest.HasSword, 2.2f);
            }
        }

        // --- ハンスの はたけ ---

        void BuildFarm(ChunkBuilder cb, Transform col)
        {
            var mb = cb.At(Ground(-26f, -27f));
            void Crops(ModelBuilder m, bool raided)
            {
                for (int k = 0; k < 6; k++)
                {
                    float x = -24.6f - k * 1.45f;
                    ModelFactory.CropRow(m, Ground(x, -32f), Ground(x, -23f), k % 3, raided);
                }
            }
            void Fence(ModelBuilder m, bool broken)
            {
                for (int k = 0; k < 6; k++)
                {
                    Vector3 a = Ground(-23f, -33.4f + k * 2.2f), c = Ground(-23f, -33.4f + (k + 1) * 2.2f);
                    ModelFactory.FencePost(m, a);
                    if (broken && (k == 2 || k == 3)) // たおされた さく
                    {
                        m.Box(ModelFactory.H("5A3A22"), (a + c) * 0.5f + new Vector3(0.6f, 0.06f, 0f), new Vector3(0.07f, 0.1f, 2f), new Vector3(0f, 35f * (k - 2.4f), 0f));
                        m.Box(ModelFactory.H("5A3A22"), (a + c) * 0.5f + new Vector3(1.1f, 0.06f, 0.3f), new Vector3(0.07f, 0.1f, 1.7f), new Vector3(0f, -50f, 0f));
                        continue;
                    }
                    ModelFactory.FenceRail(m, a, c);
                }
                ModelFactory.FencePost(m, Ground(-23f, -20.2f));
                for (int k = 0; k < 5; k++)
                {
                    Vector3 a = Ground(-23f - k * 2.2f, -20.2f), c = Ground(-23f - (k + 1) * 2.2f, -20.2f);
                    ModelFactory.FenceRail(m, a, c);
                    ModelFactory.FencePost(m, c);
                }
            }
            StoryProps("FarmRaided", q => q.Step < QuestStep.Ogre, (m, t) =>
            {
                Crops(m, true);
                Fence(m, true);
                var rnd = new System.Random(12);
                for (int k = 0; k < 12; k++) // 食べちらかされた やさい
                {
                    Vector3 p = Ground(-24f + (float)rnd.NextDouble() * 3.4f, -32f + (float)rnd.NextDouble() * 9f);
                    if (k % 4 == 3) m.Soft(ModelFactory.H("E8822A"), p + Vector3.up * 0.14f, new Vector3(0.4f, 0.3f, 0.4f));
                    else ModelFactory.Carrot(m, p, k * 73f, k % 2 == 0);
                }
            });
            StoryProps("FarmGrown", q => q.Step >= QuestStep.Ogre, (m, t) =>
            {
                Crops(m, false);
                Fence(m, false);
                for (int k = 0; k < 3; k++) ModelFactory.AppleBasket(m, Ground(-21.6f, -23.6f + k * 0.8f), false);
            });
            ModelFactory.EmptyScarecrowPole(mb, Ground(-28.25f, -27.4f), 90f);
            ModelFactory.HayBale(mb, Ground(-20.8f, -34.4f), 70f);
            ModelFactory.HayBale(mb, Ground(-19.4f, -35.3f), 100f);
            ModelFactory.HayBale(mb, Ground(-20.1f, -34.9f) + Vector3.up * 0.95f, 85f);
            ModelFactory.Cart(mb, Ground(-16.8f, -32.6f), 15f, false);
            ModelFactory.Sack(mb, Ground(-17.6f, -24.4f), 0f);
            ModelFactory.Sack(mb, Ground(-18.2f, -24f), 60f, 0.85f);
            ModelFactory.Crate(mb, Ground(-19.2f, -23.8f), 10f);
            CapCol(col, Ground(-20.1f, -34.8f), 1.1f, 1.8f);
            BoxCol(col, Ground(-16.8f, -32.6f) + Vector3.up * 0.5f, new Vector3(1.3f, 1f, 2f), 15f);
            Examine(Ground(-23.4f, -27.8f), 1.2f, Story.FarmLines, null, 2.4f);

            // もふもふたちの 巣あな
            foreach (var h in new[] { new Vector3(-41f, -34f, 60f), new Vector3(-43.5f, -26f, 95f), new Vector3(-38.5f, -40f, 35f) })
            {
                Vector3 p = Ground(h.x, h.y);
                ModelFactory.Burrow(cb.At(p), p, h.z, 1.1f);
                CapCol(col, p, 0.9f, 0.9f);
            }
        }

        // --- りんごの おか ---

        void BuildOrchard(ChunkBuilder cb, Transform col)
        {
            foreach (var t in new[] { new Vector2(26.5f, -25.8f), new Vector2(31.5f, -25.2f), new Vector2(36f, -26.6f), new Vector2(27f, -35.4f), new Vector2(32f, -36f), new Vector2(37f, -34.6f) })
            {
                Vector3 p = Ground(t.x, t.y);
                ModelFactory.AppleTree(cb.At(p), p, t.x * 40f, 1.05f);
                CapCol(col, p, 0.25f, 4f);
            }
            var mb = cb.At(Ground(31f, -30f));
            ModelFactory.AppleBasket(mb, Ground(28.4f, -32.6f), false);
            ModelFactory.AppleBasket(mb, Ground(27.7f, -33f), false);
            ModelFactory.AppleBasket(mb, Ground(33.2f, -29f), true);
            ModelFactory.Ladder(mb, Ground(31.5f, -26.6f), 0f, 2.7f, 18f);
            ModelFactory.Crate(mb, Ground(26.4f, -33.9f), 25f);
            Examine(Ground(33.4f, -28.8f), 1.2f, Story.OrchardLines);
        }

        // --- きこりの キャンプ：オーガに こわされた荷車と、森の奥へ続く 大きな足あと ---

        void BuildForestCamp(ChunkBuilder cb, Transform col)
        {
            var mb = cb.At(ForestCampPos);
            RestFire(cb, col, 51.6f, 16.4f);
            Vector3 tent = Ground(55.4f, 18.8f);
            ModelFactory.Tent(mb, tent, YawTo(tent, 51.6f, 16.4f), ModelFactory.H("B98A4A"));
            BoxCol(col, tent + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 2.6f), YawTo(tent, 51.6f, 16.4f));
            ModelFactory.LogPile(mb, Ground(46.6f, 18.2f), 35f);
            BoxCol(col, Ground(46.6f, 18.2f) + Vector3.up * 0.6f, new Vector3(1.8f, 1.2f, 2f), 35f);
            ModelFactory.Stump(mb, Ground(48.6f, 15.6f), 30f, true);
            CapCol(col, Ground(48.6f, 15.6f), 0.35f, 0.6f);
            ModelFactory.Stump(mb, Ground(53.2f, 20.4f), 0f, false);
            ModelFactory.SnappedTree(mb, Ground(46.4f, 13f), 160f);
            CapCol(col, Ground(46.4f, 13f), 0.45f, 2f);

            // 荷車は、第3章で オーガを しずめるまでの間だけ こわれている
            StoryProps("CartBroken", q => q.Step == QuestStep.Ogre, (m, t) =>
            {
                ModelFactory.Cart(m, Ground(56f, 13.4f), 120f, true);
                BoxCol(t, Ground(56f, 13.4f) + Vector3.up * 0.4f, new Vector3(1.4f, 0.9f, 2f), 120f);
                for (int k = 0; k < 4; k++)
                {
                    Vector3 p = Ground(57.4f + k * 0.35f, 12f + (k % 2) * 2.6f);
                    m.Cyl(ModelFactory.H("6B4A2E"), p + Vector3.up * 0.18f, new Vector3(0.36f, 1.7f, 0.36f), new Vector3(90f, k * 47f, 0f));
                }
            });
            StoryProps("CartFixed", q => q.Step != QuestStep.Ogre, (m, t) =>
            {
                ModelFactory.Cart(m, Ground(56f, 13.8f), 100f, false);
                BoxCol(t, Ground(56f, 13.8f) + Vector3.up * 0.5f, new Vector3(1.4f, 1f, 2f), 100f);
                for (int k = 0; k < 3; k++) m.Cyl(ModelFactory.H("6B4A2E"), Ground(56f, 13.8f) + new Vector3(0f, k == 2 ? 1.12f : 0.82f, k == 2 ? 0f : (k - 0.5f) * 0.4f), new Vector3(0.36f, 1.7f, 0.36f), new Vector3(90f, 100f, 0f));
            });
            Examine(Ground(56f, 13.4f), 1.6f, Story.CartLines, null, 2.4f);

            // 道にのこる 巨人の足あと（キャンプ → ねぐら）
            StoryProps("OgrePrints", q => q.Step == QuestStep.Ogre, (m, t) =>
            {
                for (int k = 0; k < 13; k++)
                {
                    float x = 55f + k * 1.55f, dz = EastRoad(x + 0.5f) - EastRoad(x - 0.5f);
                    bool left = k % 2 == 0;
                    ModelFactory.Footprint(m, Ground(x, EastRoad(x) + (left ? 0.62f : -0.62f)), Mathf.Atan2(1f, dz) * Mathf.Rad2Deg, left, 1.15f);
                }
            });
            StoryProps("OgreSign", q => q.Step == QuestStep.Ogre, (m, t) => DangerSign(m, t, 59.6f, EastRoad(59.6f) + 3.4f, -90f, "オーガ！"));
            // なわばりの しるし
            foreach (float a in new[] { 228f, 262f })
            {
                Vector3 p = Ground(ForestCenter.x + Mathf.Sin(a * Mathf.Deg2Rad) * 15.5f, ForestCenter.z + Mathf.Cos(a * Mathf.Deg2Rad) * 15.5f);
                ModelFactory.SkullTotem(cb.At(p), p, 245f, 1.25f);
                CapCol(col, p, 0.2f, 3f);
            }
            // オーガが あつめた がらくた（食べのこしと ぬすんだ荷物）
            Vector3 loot = Ground(ForestCenter.x + 2f, ForestCenter.z - 11.2f);
            var lm = cb.At(loot);
            ModelFactory.Crate(lm, loot, 15f);
            ModelFactory.Barrel(lm, loot + new Vector3(1.1f, 0f, 0.3f), 60f, true);
            ModelFactory.Sack(lm, loot + new Vector3(-0.9f, 0f, 0.2f), 20f);
            ModelFactory.Crate(lm, loot + new Vector3(0.3f, 0f, -1f), 50f, 0.8f);
            CapCol(col, loot, 0.9f, 1f);
            // オーガが しずまった森
            StoryProps("ForestHealed", q => q.ForestOrb, (m, t) =>
            {
                for (int k = 0; k < 8; k++) ModelFactory.Flowers(m, Ground(47f + k * 1.3f, 11.6f + (k % 3) * 0.5f), k);
                for (int k = 0; k < 16; k++)
                {
                    float a = k * 2.4f, r = 3f + (k * 5 % 9);
                    ModelFactory.Flowers(m, Ground(ForestCenter.x + Mathf.Sin(a) * r, ForestCenter.z + Mathf.Cos(a) * r), k);
                    if (k % 2 == 0) m.Glow(Prims.Gem, ModelFactory.H("8FF0A4"), Ground(ForestCenter.x + Mathf.Sin(a + 0.6f) * r, ForestCenter.z + Mathf.Cos(a + 0.6f) * r) + Vector3.up * (1.1f + k * 0.09f), new Vector3(0.11f, 0.16f, 0.11f));
                }
            });
        }

        // --- 学者の キャンプ：発掘の道具と、台座から にげだした ゴーレム像 ---

        void BuildRuinsCamp(ChunkBuilder cb, Transform col)
        {
            var mb = cb.At(RuinsCampPos);
            RestFire(cb, col, -52.4f, 13.4f);
            Vector3 tent = Ground(-56f, 16f);
            ModelFactory.Tent(mb, tent, YawTo(tent, -52.4f, 13.4f), ModelFactory.H("8FA8A0"));
            BoxCol(col, tent + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 2.6f), YawTo(tent, -52.4f, 13.4f));
            ModelFactory.ScholarDesk(mb, Ground(-47f, 11.6f), 215f);
            BoxCol(col, Ground(-47f, 11.6f) + Vector3.up * 0.4f, new Vector3(1.5f, 0.8f, 0.75f), 215f);
            ModelFactory.DigSite(mb, Ground(-50.6f, 18.2f), 170f);
            BoxCol(col, Ground(-50.6f, 18.2f) + Vector3.up * 0.35f, new Vector3(2.9f, 0.7f, 2.5f), 170f);
            ModelFactory.Crate(mb, Ground(-46.2f, 15f), 20f);
            ModelFactory.Crate(mb, Ground(-46.4f, 15.9f), 70f, 0.75f);
            ModelFactory.Barrel(mb, Ground(-54.6f, 11f));
            Examine(Ground(-50.6f, 18.2f), 1.5f, Story.DigLines, null, 2.8f);

            // 道の両がわの ゴーレム像。片ほうは 台座だけ
            float rz = WestRoad(-60.5f);
            Vector3 s1 = Ground(-60.5f, rz + 4.9f), s2 = Ground(-60.5f, rz - 4.7f);
            ModelFactory.GolemStatue(cb.At(s1), s1, 120f, true);
            BoxCol(col, s1 + Vector3.up * 1.2f, new Vector3(1.8f, 2.4f, 1.4f), 120f);
            BoxCol(col, s2 + Vector3.up * 0.25f, new Vector3(1.9f, 0.5f, 1.6f), 60f);
            // 第4章の間だけ、動きだして いなくなる
            StoryProps("GolemGone", q => q.Step == QuestStep.Golem, (m, t) =>
            {
                ModelFactory.GolemStatue(m, s2, 60f, false);
                for (int k = 0; k < 6; k++) // 遺跡へ向かう 四角い足あと
                {
                    float x = -61.8f - k * 1.15f;
                    Vector3 p = Ground(x, Mathf.Lerp(s2.z + 1.2f, WestRoad(-66f), k / 5f) + (k % 2 == 0 ? 0.45f : -0.45f));
                    m.Box(ModelFactory.H("4E3522"), p + Vector3.up * 0.02f, new Vector3(0.75f, 0.05f, 0.55f), new Vector3(0f, 20f, 0f));
                }
            });
            StoryProps("GolemAsleep", q => q.Step != QuestStep.Golem, (m, t) => ModelFactory.GolemStatue(m, s2, 60f, true));
            StoryProps("GolemBack", q => q.StoneOrb, (m, t) => // また ねむりについた
            {
                for (int k = 0; k < 6; k++) ModelFactory.Flowers(m, s2 + new Vector3(Mathf.Sin(k) * 1.6f, 0f, Mathf.Cos(k) * 1.6f), k);
            });
            Examine(s2, 2.2f, Story.GolemBaseLines, null, 2.6f);

            Vector3 arch = Ground(-64.4f, WestRoad(-64.4f));
            ModelFactory.RuinArch(cb.At(arch), arch, 80f, 6.4f, ModelFactory.H("9A9A92"), ModelFactory.H("6F6F68"));
            for (int s = -1; s <= 1; s += 2) CapCol(col, arch + Quaternion.Euler(0f, 80f, 0f) * new Vector3(3.2f * s, 0f, 0f), 0.6f, 4f);
            StoryProps("GolemSign", q => q.Step == QuestStep.Golem, (m, t) => DangerSign(m, t, -53.5f, WestRoad(-53.5f) + 3.3f, 90f, "ゴーレム！")); // 像を かくさないように、すこし手前
        }

        // --- 北のとりで：竜と けっかいを 見はる騎士 ---

        void BuildOutpost(ChunkBuilder cb, Transform col)
        {
            var mb = cb.At(OutpostPos);
            RestFire(cb, col, 12.8f, 41f);
            Vector3 tent = Ground(17f, 45f);
            ModelFactory.Tent(mb, tent, YawTo(tent, 12.8f, 41f), ModelFactory.H("3D6BA8"));
            BoxCol(col, tent + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 2.6f), YawTo(tent, 12.8f, 41f));
            Vector3 tower = Ground(17.6f, 38f);
            ModelFactory.WatchTower(mb, tower, 250f, ModelFactory.H("3D6BA8"));
            BoxCol(col, tower + Vector3.up * 2f, new Vector3(2.7f, 4f, 2.7f), 250f);
            ModelFactory.WeaponRack(mb, Ground(12.4f, 36.6f), 0f);
            BoxCol(col, Ground(12.4f, 36.6f) + Vector3.up * 0.6f, new Vector3(2f, 1.2f, 0.6f), 0f);
            ModelFactory.Barricade(mb, Ground(10.4f, 46.4f), 12f, 2.6f);
            ModelFactory.Barricade(mb, Ground(13.6f, 47.2f), 6f, 2.6f);
            BoxCol(col, Ground(12f, 46.8f) + Vector3.up * 0.6f, new Vector3(5.8f, 1.2f, 0.9f), 9f);
            ModelFactory.Banner(mb, Ground(8.8f, 38.6f), 0f, ModelFactory.H("3D6BA8"));
            ModelFactory.Crate(mb, Ground(15.4f, 41.6f), 30f);
            ModelFactory.Barrel(mb, Ground(15.8f, 42.6f));
        }

        // --- 月の谷・太陽の神殿の 手前（物語の後半） ---

        /// <summary>まゆが つり下がっている場所（まゆの中心）</summary>
        static Vector3 CocoonPos => Ground(39.2f, 63.2f) + Vector3.up * 1.5f;

        void BuildNightPosts(ChunkBuilder cb, Transform col)
        {
            Color bark = ModelFactory.H("4B4458"), web = ModelFactory.H("DDE2F2");
            // 月の谷：糸の からんだ 枯れ木
            Vector3 a = Ground(41.4f, 65.8f), b = Ground(36.2f, 67f), hang = CocoonPos + Vector3.up * 1.72f;
            var mb = cb.At(a);
            mb.Tube(bark, new[] { a - Vector3.up * 0.3f, a + new Vector3(0.4f, 1.7f, 0.2f), a + new Vector3(-0.3f, 3.2f, -0.6f), hang }, new[] { 0.36f, 0.26f, 0.17f, 0.04f }, 7);
            mb.Tube(bark, new[] { b - Vector3.up * 0.3f, b + new Vector3(-0.3f, 1.8f, 0f), b + new Vector3(0.5f, 3.6f, -0.3f), b + new Vector3(1.6f, 4.3f, -0.5f) }, new[] { 0.33f, 0.24f, 0.14f, 0.02f }, 7);
            CapCol(col, a, 0.4f, 4f);
            CapCol(col, b, 0.4f, 4f);
            Vector3 c = (a + b) * 0.5f + Vector3.up * 2f, across = (b - a) * 0.5f;
            var spokes = new Vector3[8];
            for (int k = 0; k < 8; k++)
            {
                float q = k * Mathf.PI / 4f;
                spokes[k] = c + across * Mathf.Cos(q) * 0.95f + Vector3.up * Mathf.Sin(q) * 1.7f;
                mb.Limb(web, c, spokes[k], 0.018f, 0.024f, 4);
            }
            for (int ring = 1; ring <= 3; ring++)
                for (int k = 0; k < 8; k++) mb.Limb(web, Vector3.Lerp(c, spokes[k], ring * 0.27f), Vector3.Lerp(c, spokes[(k + 1) % 8], ring * 0.27f), 0.015f, 0.015f, 4);
            // 落ちている リュート（まゆの中の人の もちもの）
            StoryProps("LostLute", q => q.Step == QuestStep.Spider, (m, t) =>
            {
                Vector3 l = Ground(37.3f, 61.3f);
                m.Soft(ModelFactory.H("B5763A"), l + Vector3.up * 0.09f, new Vector3(0.3f, 0.16f, 0.36f), new Vector3(0f, 35f, 0f));
                m.Limb(ModelFactory.H("5A3A22"), l + new Vector3(0.1f, 0.12f, 0.14f), l + new Vector3(0.4f, 0.1f, 0.56f), 0.024f, 0.016f, 6);
            });

            // 夜のあいだだけ、とりでの兵が立てた 立てふだ
            StoryProps("SpiderSign", q => q.Step == QuestStep.Spider, (m, t) => DangerSign(m, t, 42.9f, 58.1f, -110f, "よるぐも！"));
            StoryProps("SorcererSign", q => q.Step == QuestStep.Sorcerer, (m, t) => DangerSign(m, t, -37.8f, 56.6f, 107f, "まどうし！"));

            // 太陽の神殿：消えない火と、太陽を かかげる像
            Vector3 g1 = Ground(-40.7f, 65.6f), g2 = Ground(-43.4f, 57f);
            ModelFactory.SunStatue(cb.At(g1), g1, 125f);
            ModelFactory.SunStatue(cb.At(g2), g2, 65f);
            BoxCol(col, g1 + Vector3.up * 1.5f, new Vector3(1.2f, 3f, 1.2f), 125f);
            BoxCol(col, g2 + Vector3.up * 1.5f, new Vector3(1.2f, 3f, 1.2f), 65f);
            RestFire(cb, col, -31.6f, 64.4f);
            Vector3 st = Ground(-36.6f, 67.2f);
            ModelFactory.Tent(cb.At(st), st, YawTo(st, -31.6f, 64.4f), ModelFactory.H("F2E2B8"), 0.9f);
            BoxCol(col, st + Vector3.up * 0.6f, new Vector3(1.8f, 1.2f, 2.4f), YawTo(st, -31.6f, 64.4f));
            // かがり火：夜になってから、ゼルグを たおすまでの間は 消えている
            var fires = new List<Vector3>();
            foreach (float ang in new[] { 15f, 75f, 195f, 255f, 315f, 96f, 130f })
            {
                float r = ang == 96f || ang == 130f ? 19.5f : ArenaRadius - 1f;
                Vector3 p = Ground(SunCenter.x + Mathf.Sin(ang * Mathf.Deg2Rad) * r, SunCenter.z + Mathf.Cos(ang * Mathf.Deg2Rad) * r);
                ModelFactory.Brazier(cb.At(p), p, ModelFactory.H("C9A66B"));
                CapCol(col, p, 0.45f, 1.2f);
                fires.Add(p);
            }
            StoryProps("TempleFires", q => !q.Night || q.SunKey, (m, t) =>
            {
                foreach (var p in fires) AddFlame(t, p + Vector3.up * 1.15f, 0.7f);
            });
        }

        // --- 戦いのあと、ゴブリンの かくれが、竜のすみかの まわり ---

        void BuildDangerPlaces(ChunkBuilder cb, Transform col)
        {
            foreach (int s in new[] { 1, -1 })
            {
                Vector3 p = s > 0 ? Ground(44f, -6.6f) : Ground(-42f, -7.4f);
                ModelFactory.GoblinCamp(cb.At(p), p, 0f);
                CapCol(col, p, 1.1f, 2f);
                AddFlame(transform, p + new Vector3(0f, 0.1f, 2.6f), 0.75f);
                Examine(p + new Vector3(2f, 0f, 1f), 1.5f, Story.GoblinCampLines);
            }

            // ほねのけんしが さまよう 古い戦場
            var rnd = new System.Random(66);
            foreach (var c in new[] { new Vector2(-70f, -20f), new Vector2(-66f, 30f) })
                for (int i = 0; i < 13; i++)
                {
                    float a = i * 2.4f, r = 1.5f + i * 0.55f;
                    Vector3 p = Ground(c.x + Mathf.Cos(a) * r, c.y + Mathf.Sin(a) * r);
                    if (PathDistance(p.x, p.z) < 3f || p.y < WaterLevel + 0.2f) continue;
                    var mb = cb.At(p);
                    float yaw = (float)rnd.NextDouble() * 360f;
                    if (i % 4 == 0) ModelFactory.Cairn(mb, p, yaw);
                    else if (i % 4 == 1) ModelFactory.StuckSword(mb, p, yaw, 8f + (float)rnd.NextDouble() * 22f, 1.15f);
                    else if (i % 4 == 2) ModelFactory.LostShield(mb, p, yaw);
                    else ModelFactory.LostHelmet(mb, p, yaw);
                }

            // 竜のすみかへの道：こげた木と、いどんだ者たちの 武具
            foreach (var t in new[] { new Vector3(-8.5f, 56f, 1f), new Vector3(9.5f, 57.5f, 1.15f), new Vector3(-12f, 61.5f, 0.9f), new Vector3(12.6f, 62.5f, 1f), new Vector3(-6.6f, 51.6f, 0.8f) })
            {
                Vector3 p = Ground(t.x, t.y);
                ModelFactory.CharredTree(cb.At(p), p, t.x * 30f, t.z);
                CapCol(col, p, 0.3f, 3f);
            }
            foreach (var t in new[] { new Vector3(1.6f, 55f, 1.1f), new Vector3(-2.6f, 58.4f, 1.3f), new Vector3(4.4f, 59.2f, 0.9f) })
            {
                Vector3 p = Ground(t.x, t.y) + Vector3.up * 0.02f;
                ModelFactory.ScorchMark(cb.At(p), p, t.x * 50f, t.z, t.z < 1.2f);
            }
            var lb = cb.At(Ground(1f, 57f));
            ModelFactory.StuckSword(lb, Ground(4f, 56.6f), 20f, 16f, 1.2f);
            ModelFactory.StuckSword(lb, Ground(-4.4f, 59.6f), 130f, 22f, 1.1f);
            ModelFactory.LostShield(lb, Ground(3.2f, 55.6f), 70f);
            ModelFactory.LostHelmet(lb, Ground(-3.4f, 56.4f), 200f);
            ModelFactory.LostShield(lb, Ground(-1.6f, 60.6f), 10f);
            StoryProps("DrakeSign", q => q.Step <= QuestStep.Drake, (m, t) => DangerSign(m, t, 4.9f, 53.4f, 180f, "竜に ちゅうい"));
            // すみかの奥に ためこまれた宝
            foreach (int s in new[] { 1, -1 })
            {
                Vector3 p = Ground(9.6f * s, 93.6f);
                ModelFactory.TreasureHoard(cb.At(p), p, s > 0 ? 215f : 145f, 1.15f);
                CapCol(col, p, 1.5f, 1f);
            }
            for (int i = 0; i < 9; i++) // こげあと
            {
                float a = i * 2.4f, r = 5f + i * 1.3f;
                Vector3 p = Ground(LairCenter.x + Mathf.Cos(a) * r, LairCenter.z + Mathf.Sin(a) * r) + Vector3.up * 0.015f;
                ModelFactory.ScorchMark(cb.At(p), p, i * 47f, 1f + (i % 3) * 0.25f, i % 2 == 0);
            }
            // 結界：柱のあいだを ふさぐ 光のすじ（オーブが そろうまで）
            StoryProps("BarrierBeams", q => !q.LairOpen, (m, t) =>
            {
                var violet = ModelFactory.H("B05CFF");
                Vector3 Post(int i) => Ground(LairCenter.x + Mathf.Cos((i * 30f + 15f) * Mathf.Deg2Rad) * LairRadius, LairCenter.z + Mathf.Sin((i * 30f + 15f) * Mathf.Deg2Rad) * LairRadius);
                for (int i = 0; i < 12; i++)
                {
                    Vector3 a = Post(i), b = Post(i + 1), mid = (a + b) * 0.5f;
                    for (int k = 0; k < 4; k++)
                    {
                        Vector3 up = Vector3.up * (0.55f + k * 0.85f);
                        m.Tube(violet, new[] { a + up, mid + up + Vector3.up * (k % 2 == 0 ? 0.16f : -0.16f), b + up }, new[] { 0.02f, 0.045f, 0.02f }, 5, true);
                    }
                    m.Glow(Prims.Gem, violet, mid + Vector3.up * 1.8f, new Vector3(0.55f, 1.1f, 0.55f));
                }
            });
            // 平和がもどった 北の地
            StoryProps("LairHealed", q => q.Finished, (m, t) =>
            {
                for (int k = 0; k < 52; k++) // 焼けあとから 草と花が めぶく
                {
                    float a = k * 2.4f, r = 2.5f + (k * 7 % 33) * 0.48f;
                    Vector3 p = Ground(LairCenter.x + Mathf.Sin(a) * r, LairCenter.z + Mathf.Cos(a) * r);
                    m.Base = Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * 1.45f);
                    ModelFactory.Flowers(m, Vector3.zero, k);
                    if (k % 3 == 0) m.Add(Prims.Lumpy(k), ModelFactory.H("7DBB55"), new Vector3(0.25f, 0.02f, 0.1f), new Vector3(1.5f, 0.12f, 1.2f), new Vector3(0f, k * 50f, 0f));
                }
                m.Base = Matrix4x4.identity;
                for (int k = 0; k < 7; k++)
                {
                    float a = 0.5f + k * 0.9f;
                    ModelFactory.Bush(m, Ground(LairCenter.x + Mathf.Sin(a) * 15.5f, LairCenter.z + Mathf.Cos(a) * 15.5f), 0.7f, k);
                }
            });
        }
    }

    /// <summary>ほのおの ゆらめき</summary>
    public class FlameFx : MonoBehaviour
    {
        Vector3 scale;
        float seed;

        void Start()
        {
            scale = transform.localScale;
            seed = transform.position.x * 1.7f + transform.position.z;
        }

        void Update()
        {
            float t = Time.time * 9f + seed;
            transform.localScale = new Vector3(scale.x * (1f + 0.08f * Mathf.Sin(t * 1.3f)), scale.y * (1f + 0.16f * Mathf.Sin(t) + 0.08f * Mathf.Sin(t * 2.7f)), scale.z * (1f + 0.08f * Mathf.Cos(t)));
            transform.localRotation = Quaternion.Euler(0f, t * 12f, 0f);
        }
    }
}
