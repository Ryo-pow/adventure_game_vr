using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR
{
    /// <summary>
    /// ワールドをまるごとコードで生成する：
    ///  ・中央：ほしかぜの村（やどや・どうぐや・井戸・村人）
    ///  ・南：物語が始まる いのりのほこら（剣が刺さった台座）
    ///  ・まわり：草原（可愛いモンスター）、湖、山（世界の端）
    ///  ・東：かげの森（奥に ヒトツメオーガ）　・西：わすれられた遺跡（奥に いわゴーレム）
    ///  ・北：竜のすみか（けっかいの柱とボス）　・北東：月の谷　・北西：太陽の神殿（物語の後半。NightWorld.cs）
    /// 村から離れるほど、モンスターは可愛いものから怖いものに変わる。
    /// 人のいるキャンプや 物語で変わる小物は StoryWorld.cs、道しるべは Roads.cs、旅先の人物は StoryCast.cs。
    /// </summary>
    public partial class World : MonoBehaviour
    {
        public const float Size = 240f;
        const float Cell = 3f;
        public const float VillageRadius = 24f;
        public const float WorldRadius = 104f;
        public const float LairRadius = 20f;
        public const float WaterLevel = -1.8f;
        public static readonly Vector3 LairCenter = new Vector3(0f, 0f, 80f);
        public static readonly Vector3 ShrineCenter = new Vector3(0f, 0f, -40f);
        public const float ShrineRadius = 7f;
        public static readonly Vector3 ForestCenter = new Vector3(80f, 0f, 14f);
        public static readonly Vector3 RuinsCenter = new Vector3(-78f, 0f, 6f);
        public const float ArenaRadius = 14f;
        public static readonly Vector3 ElderPos = new Vector3(0f, 0f, 5f);
        public static readonly Vector3 MirrorPos = new Vector3(-5.5f, 0f, 12f);
        /// <summary>可愛いモンスターのいる草原</summary>
        public static readonly Vector3[] CuteFields = { new Vector3(-36f, 0f, -30f), new Vector3(36f, 0f, -32f) };
        public static readonly Color SkyColor = new Color(0.55f, 0.75f, 0.95f);

        static readonly Vector3 PedestalPos = new Vector3(5f, 0f, 1f);

        public DrakeBoss Boss { get; private set; }
        public readonly List<EnemySpawner> Spawners = new List<EnemySpawner>();

        /// <summary>中ボス（その章だけに いる。倒し終わっていれば null）</summary>
        public Enemy Ogre { get; private set; }
        public Enemy Golem { get; private set; }

        readonly List<NPC> villagers = new List<NPC>();
        Light sun;
        float gloom;
        Color gloomColor = SkyColor;
        MeshRenderer barrierRenderer;
        int barrierState = -1;
        Transform actorsRoot;
        /// <summary>章ごとに置きなおすもの（ボス・宝・門など）の親</summary>
        public Transform Stage { get; private set; }
        /// <summary>第5章の おわり：まだ章は変わっていないが、空が夜に変わっていく</summary>
        public bool NightComing;

        public Vector3 SpawnPoint => Ground(0f, -8f);
        public Vector3 ShrineSpawn => Ground(ShrineCenter.x, ShrineCenter.z - 3.2f);
        public Vector3 ElderFront => Ground(0f, 2.5f);

        /// <summary>地面の表面の位置（見た目のメッシュと同じ高さ）</summary>
        public static Vector3 Ground(float x, float z) => new Vector3(x, SurfaceAt(x, z), z);

        // =====================================================================
        // 地形の高さ
        // =====================================================================

        public static float HeightAt(float x, float z)
        {
            if (z > FinalZone) return 0f; // 星のはざま（世界の外に うかぶ 平らな足場）
            float h = (Mathf.PerlinNoise(x * 0.022f + 31.7f, z * 0.022f + 12.3f) - 0.45f) * 8f
                    + (Mathf.PerlinNoise(x * 0.09f + 5.1f, z * 0.09f + 77.7f) - 0.5f) * 1.4f;
            float r = Mathf.Sqrt(x * x + z * z);
            if (r > 100f) // まわりの山（高さに上限をつけて、空が見えるようにする）
            {
                float peak = 7f + Mathf.PerlinNoise(x * 0.06f + 400f, z * 0.06f + 400f) * 18f;
                h += Mathf.Min((r - 100f) * (r - 100f) * 0.09f, peak);
            }

            float pd = PathDistance(x, z);
            if (pd < 6f)
            {
                float pathH = Mathf.Clamp(h, -0.5f, 2f) * 0.5f;
                h = Mathf.Lerp(pathH, h, Smooth(2.5f, 6f, pd));
            }
            h = FlattenCamps(x, z, h);
            h = Mathf.Lerp(0f, h, Smooth(VillageRadius - 4f, VillageRadius + 8f, r));
            float lr = Vector2.Distance(new Vector2(x, z), new Vector2(LairCenter.x, LairCenter.z));
            h = Mathf.Lerp(1f, h, Smooth(LairRadius, LairRadius + 10f, lr));
            h = Mathf.Lerp(0.5f, h, Smooth(ShrineRadius, ShrineRadius + 6f, Dist(x, z, ShrineCenter)));
            h = Mathf.Lerp(1f, h, Smooth(ArenaRadius, ArenaRadius + 8f, Dist(x, z, ForestCenter)));
            h = Mathf.Lerp(1f, h, Smooth(ArenaRadius, ArenaRadius + 8f, Dist(x, z, RuinsCenter)));
            h = Mathf.Lerp(1f, h, Smooth(ArenaRadius, ArenaRadius + 8f, Dist(x, z, MoonCenter)));
            h = Mathf.Lerp(1f, h, Smooth(ArenaRadius, ArenaRadius + 8f, Dist(x, z, SunCenter)));
            return h;
        }

        static float Smooth(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        static float Dist(float x, float z, Vector3 c) => Mathf.Sqrt((x - c.x) * (x - c.x) + (z - c.z) * (z - c.z));

        // それぞれの道の まんなか
        static float NorthRoad(float z) => Mathf.Sin((z - 24f) * 0.09f) * 5f;
        static float EastRoad(float x) => (x - 24f) * 0.25f + Mathf.Sin((x - 24f) * 0.09f) * 4f;
        static float WestRoad(float x) => (-x - 24f) * 0.11f + Mathf.Sin((-x - 24f) * 0.09f) * 4f;

        /// <summary>いちばん近い道までの距離。村の四方の門から、竜のすみか・ほこら・森・遺跡へ道が続く。</summary>
        public static float PathDistance(float x, float z)
        {
            // 村の中：広場から 四方の門へ（家のあいだは すこし細い）
            float d = Mathf.Min(SegDistance(x, z, 0f, -24f, 0f, 24f), SegDistance(x, z, -24f, 0f, 24f, 0f));
            d += 0.8f * (1f - Smooth(16f, 23f, Mathf.Sqrt(x * x + z * z)));
            if (z > 24f && z < 64f) d = Mathf.Min(d, Mathf.Abs(x - NorthRoad(z)));
            if (z < -24f && z > -38f) d = Mathf.Min(d, Mathf.Abs(x));
            if (x > 24f && x < 76f) d = Mathf.Min(d, Mathf.Abs(z - EastRoad(x)));
            if (x < -24f && x > -74f) d = Mathf.Min(d, Mathf.Abs(z - WestRoad(x)));
            // 南の道のとちゅうから、ハンスの はたけと りんごの おかへ
            d = Mathf.Min(d, SegDistance(x, z, 0f, -29f, -23f, -29f));
            d = Mathf.Min(d, SegDistance(x, z, 0f, -29f, 27f, -31f));
            // 北の道のとちゅうから、月の谷と 太陽の神殿への わかれ道
            d = Mathf.Min(d, SegDistance(x, z, 4f, 47f, 47f, 63f));
            d = Mathf.Min(d, SegDistance(x, z, 4f, 47f, -47f, 63f));
            return d;
        }

        static float SegDistance(float x, float z, float ax, float az, float bx, float bz)
        {
            float dx = bx - ax, dz = bz - az;
            float k = Mathf.Clamp01(((x - ax) * dx + (z - az) * dz) / (dx * dx + dz * dz));
            return Mathf.Sqrt((x - ax - dx * k) * (x - ax - dx * k) + (z - az - dz * k) * (z - az - dz * k));
        }

        /// <summary>モンスターの来ない場所（村・ほこら・人のいるキャンプ）。margin で少し広げられる。</summary>
        public static bool InSafeArea(Vector3 p, float margin)
        {
            return Game.Flat(p).magnitude < VillageRadius + margin || Dist(p.x, p.z, ShrineCenter) < ShrineRadius + 3f + margin || InCamp(p, margin);
        }

        /// <summary>道・ほこら・ボスの広場など、木や岩を置かない場所か。</summary>
        static bool Occupied(float x, float z, float path)
        {
            return PathDistance(x, z) < path || LairDistance(x, z) < LairRadius + path
                || Dist(x, z, ShrineCenter) < ShrineRadius + 2f
                || Dist(x, z, ForestCenter) < ArenaRadius || Dist(x, z, RuinsCenter) < ArenaRadius
                || Dist(x, z, MoonCenter) < ArenaRadius + 1f || Dist(x, z, SunCenter) < ArenaRadius + 1f
                || OnFlat(x, z, 1f);
        }

        static float LairDistance(float x, float z) => Vector2.Distance(new Vector2(x, z), new Vector2(LairCenter.x, LairCenter.z));

        // =====================================================================
        // 生成
        // =====================================================================

        public void Build()
        {
            var statics = new ChunkBuilder();
            var colRoot = new GameObject("Colliders").transform;
            colRoot.SetParent(transform, false);

            BuildLighting();
            BuildTerrain();
            BuildWater();
            BuildVillage(statics, colRoot);
            BuildScenery(statics, colRoot);
            BuildShrine(statics, colRoot);
            BuildForestDen(statics, colRoot);
            BuildRuins(statics, colRoot);
            BuildLair(statics, colRoot);
            BuildMoonValley(statics, colRoot);
            BuildSunTemple(statics, colRoot);
            BuildStoryPlaces(statics, colRoot);
            statics.Build(transform, "Static");
        }

        public void BuildActors()
        {
            actorsRoot = new GameObject("Actors").transform;
            actorsRoot.SetParent(transform, false);
            BuildNPCs();
            BuildCast();
            BuildChests();
            BuildSpawners();
            HeroMirror.Create(actorsRoot, Ground(MirrorPos.x, MirrorPos.z));
            SetStage();
            Game.Quest.Changed += RefreshStory;
            RefreshStory();
        }

        /// <summary>
        /// いまの章に 出てくるものを そろえる（章の はじめ・つづきから・章えらび）。
        /// ボスは その章にだけ いるので、物語は かならず章の順に進む。竜だけは、はじめから 結界の中に見えている。
        /// </summary>
        public void SetStage()
        {
            if (Stage != null) Destroy(Stage.gameObject);
            Stage = new GameObject("Stage").transform;
            Stage.SetParent(actorsRoot, false);
            Ogre = Golem = null;
            Boss = null;
            Spider = Sorcerer = King = null;
            ReachedEmperor = false;
            GroundMark.ClearAll();

            var q = Game.Quest;
            if (q.Step <= QuestStep.Drake) SpawnBoss();
            switch (q.Step)
            {
                case QuestStep.DrawSword: SwordInStone.Create(Stage, Ground(ShrineCenter.x, ShrineCenter.z)); break;
                case QuestStep.Ogre: Ogre = SpawnMidBoss(EnemyKind.Ogre, Ground(ForestCenter.x + 4f, ForestCenter.z + 1f), -90f); break;
                case QuestStep.Golem: Golem = SpawnMidBoss(EnemyKind.Golem, Ground(RuinsCenter.x - 4f, RuinsCenter.z), 90f); break;
                case QuestStep.Crystal: SpawnCrystalPickup(); break;
                case QuestStep.Spider: Spider = SpawnKeeper(EnemyKind.SpiderQueen, MoonCenter + new Vector3(4f, 0f, 2f), MoonCenter); break;
                case QuestStep.Sorcerer: Sorcerer = SpawnKeeper(EnemyKind.Sorcerer, SunCenter + new Vector3(-4f, 0f, 3f), SunCenter); break;
                case QuestStep.King: NightGate.Create(Stage, Ground(GatePos.x, GatePos.z)); break;
                case QuestStep.Done: PlaceVillageCrystal(); break;
            }
            NightComing = false;
            night = q.Night ? 1f : 0f; // 暗転しているので、空は すぐに切りかえる
            gloom = 0f;
        }

        /// <summary>みんなに もういちど 話しかけられるようにする。</summary>
        public void ForgetTalks()
        {
            foreach (var n in actorsRoot.GetComponentsInChildren<NPC>(true)) n.Forget();
        }

        /// <summary>章の はじめに 話してくれた人には、「…」を出さない。</summary>
        public void MarkHeard(string name)
        {
            foreach (var n in villagers)
                if (n.DisplayName == name) n.MarkHeard();
        }

        void BuildLighting()
        {
            sun = new GameObject("Sun").AddComponent<Light>();
            sun.transform.SetParent(transform, false);
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.86f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.None; // Quest の負荷を抑えるため影はブロブシャドウで代用
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.72f, 0.86f);
            RenderSettings.ambientEquatorColor = new Color(0.5f, 0.55f, 0.5f);
            RenderSettings.ambientGroundColor = new Color(0.28f, 0.25f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = SkyColor;
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 170f;
            RenderSettings.skybox = null;
        }

        void BuildWater()
        {
            var go = Effects.Simple("Water", Prims.Cube, MaterialLibrary.Glow(ModelFactory.H("3A7BD5"), 0.35f), new Vector3(0f, WaterLevel - 0.05f, 0f), 1f);
            go.transform.SetParent(transform, true);
            go.transform.localScale = new Vector3(Size, 0.1f, Size);
        }

        // --- 村 ---

        void BuildVillage(ChunkBuilder cb, Transform col)
        {
            // 家：やどや・どうぐや・民家
            House(cb, col, -11f, 5f, ModelFactory.H("E8D8B0"), ModelFactory.H("B5452E"), 5.5f, 4.5f, 2.8f);
            House(cb, col, 11f, 5f, ModelFactory.H("DCE6EC"), ModelFactory.H("3D6BA8"), 5.5f, 4.5f, 2.8f);
            House(cb, col, -12f, -9f, ModelFactory.H("EDE0C8"), ModelFactory.H("8C5A2E"), 4.5f, 4f, 2.5f);
            House(cb, col, 12f, -9f, ModelFactory.H("F0E6D2"), ModelFactory.H("5E8C3A"), 4.5f, 4f, 2.5f);
            House(cb, col, -5f, -17f, ModelFactory.H("E0D4BC"), ModelFactory.H("A0412D"), 4f, 4f, 2.4f);
            House(cb, col, 6f, -17f, ModelFactory.H("E6DCC8"), ModelFactory.H("6B4E8C"), 4f, 4f, 2.4f);

            // 井戸・台座・街灯
            ModelFactory.Well(cb.At(Vector3.zero), Ground(-5f, 1f));
            CapCol(col, Ground(-5f, 1f), 0.9f, 2f);
            ModelFactory.Pedestal(cb.At(Vector3.zero), Ground(PedestalPos.x, PedestalPos.z), 1f);
            BoxCol(col, Ground(PedestalPos.x, PedestalPos.z) + Vector3.up * 0.55f, new Vector3(1.2f, 1.1f, 1.2f), 0f);
            foreach (var p in new[] { new Vector2(-7f, -6f), new Vector2(7f, -6f), new Vector2(-4f, 17f), new Vector2(4f, 17f) })
            {
                ModelFactory.Lamp(cb.At(Vector3.zero), Ground(p.x, p.y));
                CapCol(col, Ground(p.x, p.y), 0.2f, 2.8f);
            }
            ModelFactory.Banner(cb.At(Vector3.zero), Ground(-3f, 23.5f), 0f, ModelFactory.H("C0392B"));
            ModelFactory.Banner(cb.At(Vector3.zero), Ground(3f, 23.5f), 0f, ModelFactory.H("C0392B"));

            // 花
            var rnd = new System.Random(77);
            for (int i = 0; i < 30; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                float r = 9f + (float)rnd.NextDouble() * 12f;
                float x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r;
                if (Mathf.Abs(x) < 3f || Mathf.Abs(z) < 2.4f) continue; // 道
                if (Mathf.Abs(x - MirrorPos.x) < 2.6f && z > 8f && z < 17f) continue; // かがみのほこら
                ModelFactory.Flowers(cb.At(Vector3.zero), Ground(x, z), i);
            }

            // 柵（東西南北に出入口）
            Vector3 prev = Vector3.zero;
            bool hasPrev = false;
            for (int deg = 0; deg <= 360; deg += 7)
            {
                float a = deg * Mathf.Deg2Rad;
                bool gap = false;
                foreach (int g in new[] { 0, 90, 180, 270, 360 })
                    if (Mathf.Abs(deg - g) < 9) gap = true;
                Vector3 p = Ground(Mathf.Cos(a) * VillageRadius, Mathf.Sin(a) * VillageRadius);
                if (gap)
                {
                    hasPrev = false;
                    continue;
                }
                ModelFactory.FencePost(cb.At(p), p);
                if (hasPrev)
                {
                    ModelFactory.FenceRail(cb.At(p), prev, p);
                    Vector3 mid = (prev + p) * 0.5f;
                    BoxCol(col, mid + Vector3.up * 0.6f, new Vector3(0.2f, 1.2f, Vector3.Distance(prev, p)), Quaternion.LookRotation(p - prev).eulerAngles.y);
                }
                prev = p;
                hasPrev = true;
            }
        }

        void House(ChunkBuilder cb, Transform col, float x, float z, Color wall, Color roof, float w, float d, float h)
        {
            Vector3 pos = Ground(x, z);
            float yaw = Quaternion.LookRotation(Game.Flat(-pos)).eulerAngles.y; // 正面を村の中心へ
            ModelFactory.House(cb.At(pos), pos, yaw, wall, roof, w, d, h);
            BoxCol(col, pos + Vector3.up * (h * 0.5f + 0.3f), new Vector3(w + 0.3f, h + 0.6f, d + 0.3f), yaw);
        }

        // --- 木・岩 ---

        void BuildScenery(ChunkBuilder cb, Transform col)
        {
            var rnd = new System.Random(1234);
            int placed = 0;
            for (int tries = 0; tries < 4000 && placed < 230; tries++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 102f;
                float z = (float)(rnd.NextDouble() * 2 - 1) * 102f;
                float r = Mathf.Sqrt(x * x + z * z);
                if (r < VillageRadius + 4f || r > 104f) continue;
                if (Occupied(x, z, 4f)) continue;
                float h = HeightAt(x, z);
                if (h < WaterLevel + 0.4f) continue;
                float forest = Mathf.PerlinNoise(x * 0.03f + 200f, z * 0.03f + 200f) + (x > 35f ? 0.35f : 0f) - 0.15f;
                if (rnd.NextDouble() > forest) continue;
                float scale = 0.8f + (float)rnd.NextDouble() * 0.6f;
                int variant = (h > 3f || x > 45f) ? 1 + 2 * rnd.Next(2) : 2 * rnd.Next(2);
                var p = new Vector3(x, h - 0.1f, z);
                ModelFactory.Tree(cb.At(p), p, (float)rnd.NextDouble() * 360f, scale, variant);
                CapCol(col, p, 0.25f * scale, 4f * scale);
                placed++;
            }

            for (int i = 0, tries = 0; i < 55 && tries < 2000; tries++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 104f;
                float z = (float)(rnd.NextDouble() * 2 - 1) * 104f;
                float r = Mathf.Sqrt(x * x + z * z);
                if (r < VillageRadius + 3f || r > 106f || Occupied(x, z, 3f)) continue;
                float h = HeightAt(x, z);
                if (h < WaterLevel - 0.5f) continue;
                float scale = 0.6f + (float)rnd.NextDouble() * 1.6f;
                var p = new Vector3(x, h - 0.2f * scale, z);
                ModelFactory.Rock(cb.At(p), p, (float)rnd.NextDouble() * 360f, scale, i);
                var sc = new GameObject("RockCol").AddComponent<SphereCollider>();
                sc.transform.SetParent(col, false);
                sc.transform.position = p + Vector3.up * 0.3f * scale;
                sc.radius = 0.5f * scale;
                i++;
            }

            for (int i = 0, tries = 0; i < 90 && tries < 2000; tries++)
            {
                float x = (float)(rnd.NextDouble() * 2 - 1) * 100f;
                float z = (float)(rnd.NextDouble() * 2 - 1) * 100f;
                float r = Mathf.Sqrt(x * x + z * z);
                if (r < VillageRadius + 2f || r > 100f || Occupied(x, z, 3f)) continue;
                float h = HeightAt(x, z);
                if (h < WaterLevel + 0.3f) continue;
                var p = new Vector3(x, h, z);
                if (rnd.NextDouble() < 0.5) ModelFactory.Bush(cb.At(p), p, 0.6f + (float)rnd.NextDouble() * 0.6f, i);
                else ModelFactory.Flowers(cb.At(p), p, i);
                i++;
            }
        }

        // --- いのりのほこら（物語の始まり） ---

        void BuildShrine(ChunkBuilder cb, Transform col)
        {
            Vector3 c = Ground(ShrineCenter.x, ShrineCenter.z);
            var altar = ModelFactory.SwordAltar();
            altar.transform.SetParent(transform, false);
            altar.transform.position = c;
            BoxCol(col, c + Vector3.up * 0.08f, new Vector3(1.75f, 0.16f, 1.75f), 0f);
            BoxCol(col, c + Vector3.up * 0.15f, new Vector3(1.2f, 0.3f, 1.2f), 0f);
            BoxCol(col, c + Vector3.up * 0.4f, new Vector3(0.6f, 0.6f, 0.5f), 0f);

            var gems = new ModelBuilder();
            for (int i = 0; i < 8; i++)
            {
                if (i == 0) continue; // 北は村への出口
                float a = i * 45f * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(a) * 6f, c.z + Mathf.Cos(a) * 6f);
                bool broken = i == 3 || i == 6;
                float h = broken ? 1.3f : 3.4f;
                ModelFactory.Pillar(cb.At(p), p, i * 31f, h, broken);
                CapCol(col, p, 0.5f, h + 0.5f);
                if (!broken) gems.Gem(ModelFactory.H("8FE3FF"), p + Vector3.up * (h + 1f), new Vector3(0.3f, 0.55f, 0.3f), default, true);
            }
            gems.Build("ShrineCrystals", transform);
            var rnd = new System.Random(9);
            for (int i = 0; i < 16; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 6.6f + (float)rnd.NextDouble() * 2f;
                Vector3 p = Ground(c.x + Mathf.Cos(a) * r, c.z + Mathf.Sin(a) * r);
                if (Mathf.Abs(p.x) > 2.5f) ModelFactory.Flowers(cb.At(p), p, i);
            }
        }

        // --- かげの森の奥：オーガのねぐら ---

        void BuildForestDen(ChunkBuilder cb, Transform col)
        {
            Vector3 c = ForestCenter;
            for (int i = 0; i < 16; i++)
            {
                float a = i * 22.5f;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 245f)) < 24f) continue; // 西がわの入口
                float rad = a * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(rad) * (ArenaRadius + 1f), c.z + Mathf.Cos(rad) * (ArenaRadius + 1f));
                float s = 1.3f + 0.25f * (i % 3);
                ModelFactory.Tree(cb.At(p), p, i * 77f, s, 1);
                CapCol(col, p, 0.4f * s, 5f);
            }
            var bone = ModelFactory.H("DDD3B8");
            var rnd = new System.Random(21);
            for (int i = 0; i < 22; i++) // ちらばった骨
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 3f + (float)rnd.NextDouble() * 9f;
                Vector3 p = Ground(c.x + Mathf.Cos(a) * r, c.z + Mathf.Sin(a) * r) + Vector3.up * 0.06f;
                float yaw = (float)rnd.NextDouble() * Mathf.PI;
                Vector3 d = new Vector3(Mathf.Cos(yaw), 0f, Mathf.Sin(yaw)) * 0.3f;
                var mb = cb.At(p);
                mb.Limb(bone, p - d, p + d, 0.045f, 0.045f, 5);
                mb.Soft(bone, p - d, 0.14f).Soft(bone, p + d, 0.14f);
            }
            // 大きなあばら骨のアーチ
            for (int i = 0; i < 4; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 p = Ground(c.x + 8.5f + i * 0.9f, c.z + 1f);
                    float k = 1f - i * 0.12f;
                    cb.At(p).Tube(bone, new[] { p + new Vector3(0f, -0.2f, 1.9f * s * k), p + new Vector3(0f, 1.6f * k, 2.1f * s * k), p + new Vector3(0f, 2.9f * k, 1.0f * s * k), p + new Vector3(0f, 3.1f * k, 0.1f * s) },
                        new[] { 0.09f, 0.14f, 0.11f, 0.03f }, 6);
                }
        }

        // --- わすれられた遺跡：ゴーレムの広場 ---

        void BuildRuins(ChunkBuilder cb, Transform col)
        {
            Vector3 c = RuinsCenter;
            for (int i = 0; i < 14; i++)
            {
                float a = i * 360f / 14f;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 105f)) < 15f) continue; // 東がわの入口
                float rad = a * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(rad) * (ArenaRadius - 1f), c.z + Mathf.Cos(rad) * (ArenaRadius - 1f));
                bool broken = i % 3 != 0;
                float h = broken ? 0.9f + (i * 7 % 5) * 0.5f : 4.6f;
                ModelFactory.Pillar(cb.At(p), p, i * 47f, h, broken);
                CapCol(col, p, 0.5f, h + 0.4f);
            }
            var stone = ModelFactory.H("8E8E86");
            var moss = ModelFactory.H("6C8A4A");
            for (int i = 0; i < 9; i++) // くずれた壁
            {
                float a = (i * 40f + 12f) * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(a) * (ArenaRadius + 2.5f), c.z + Mathf.Cos(a) * (ArenaRadius + 2.5f));
                if (PathDistance(p.x, p.z) < 4f) continue;
                float h = 0.8f + (i % 3) * 0.7f, yaw = i * 40f + 12f;
                cb.At(p).Box(stone, p + Vector3.up * h * 0.5f, new Vector3(3.2f, h, 0.6f), new Vector3(0f, yaw, 0f));
                cb.At(p).Add(Prims.Lumpy(i), moss, p + Vector3.up * h, new Vector3(2.2f, 0.25f, 0.8f), new Vector3(0f, yaw, 0f));
                BoxCol(col, p + Vector3.up * h * 0.5f, new Vector3(3.2f, h, 0.6f), yaw);
            }
        }

        // --- 竜のすみか ---

        void BuildLair(ChunkBuilder cb, Transform col)
        {
            var gemBuilder = new ModelBuilder();
            for (int i = 0; i < 12; i++)
            {
                float a = (i * 30f + 15f) * Mathf.Deg2Rad;
                Vector3 p = Ground(LairCenter.x + Mathf.Cos(a) * LairRadius, LairCenter.z + Mathf.Sin(a) * LairRadius);
                bool broken = i % 4 == 1;
                float h = broken ? 1.6f : 4.2f;
                ModelFactory.Pillar(cb.At(p), p, i * 23f, h, broken);
                CapCol(col, p, 0.5f, h + 0.5f);
                if (!broken) gemBuilder.Gem(Color.white, p + Vector3.up * (h + 1.2f), new Vector3(0.5f, 0.9f, 0.5f));
            }
            var gems = gemBuilder.Build("BarrierCrystals", transform);
            barrierRenderer = gems.GetComponent<MeshRenderer>();

            // 奥の祭壇
            Vector3 altar = Ground(LairCenter.x, LairCenter.z + 13f);
            ModelFactory.Pedestal(cb.At(altar), altar, 1.6f);
            BoxCol(col, altar + Vector3.up * 0.9f, new Vector3(1.9f, 1.8f, 1.9f), 0f);

            // まわりの岩
            var rnd = new System.Random(5);
            for (int i = 0; i < 14; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f;
                float r = 4f + (float)rnd.NextDouble() * 12f;
                Vector3 p = Ground(LairCenter.x + Mathf.Cos(a) * r, LairCenter.z + Mathf.Sin(a) * r);
                if (Mathf.Abs(p.x) < 4f && p.z < LairCenter.z + 8f) continue; // 竜の場所はあける
                ModelFactory.Rock(cb.At(p), p, (float)rnd.NextDouble() * 360f, 0.4f + (float)rnd.NextDouble() * 0.5f, i);
            }
        }

        /// <summary>結界の色：紫＝通れない、水色＝通れる。</summary>
        public void SetBarrierOpen(bool open)
        {
            int s = open ? 1 : 0;
            if (s == barrierState || barrierRenderer == null) return;
            barrierState = s;
            barrierRenderer.sharedMaterial = open
                ? MaterialLibrary.Glow(new Color(0.5f, 0.95f, 1f), 1.4f)
                : MaterialLibrary.Glow(new Color(0.75f, 0.3f, 1f), 2.2f);
        }

        // --- キャラクター ---

        void BuildNPCs()
        {
            Villager("ガルド村長", VillagerStyle.Elder, ElderPos, 180f, Story.Elder);
            Villager("マーサ", VillagerStyle.Innkeeper, DoorFront(-11f, 5f, 4.5f), FacingCenter(-11f, 5f), Story.Inn);
            Villager("トム", VillagerStyle.Shopkeeper, DoorFront(11f, 5f, 4.5f), FacingCenter(11f, 5f), Story.Shop);
            Villager("リナ", VillagerStyle.Girl, new Vector3(-7f, 0f, -3f), 90f, Story.Lina);
            Villager("ボブ", VillagerStyle.Man, new Vector3(8f, 0f, -3f), -90f, Story.Bob);
            Villager("もんばん", VillagerStyle.Guard, new Vector3(3.5f, 0f, 21.5f), 180f, Story.Guard);

            // 北門の立て札
            var sign = ModelFactory.Signpost(out var board);
            sign.transform.SetParent(actorsRoot, false);
            sign.transform.position = Ground(-3.5f, 21.5f);
            var sp = sign.AddComponent<Signpost>();
            sp.PromptText = "よむ";
            sp.PromptHeight = 2.2f;
            sp.Lines = new[] { "【たてふだ】 北： とりでと 竜の すみか ／ 東： かげの森 ／ 西： わすれられた遺跡 ／ 南： そうげんと いのりの ほこら",
                "（だれかの おとしがき） 『とおくへ いくほど こわいやつが いる！ せかいの はしには ぜったい いくな！』" };
            SignText(board, "SignText", board.position, sign.transform.rotation, "↑ 竜のすみか\n→ 森　← 遺跡", 1.2f, 0.52f, 74, Ink);
        }

        static Vector3 DoorFront(float x, float z, float depth)
        {
            Vector3 pos = new Vector3(x, 0f, z);
            Vector3 fwd = Game.Flat(-pos).normalized;
            return pos + fwd * (depth * 0.5f + 1.3f);
        }

        static float FacingCenter(float x, float z) => Mathf.Atan2(-x, -z) * Mathf.Rad2Deg;

        void Villager(string name, VillagerStyle style, Vector3 pos, float yaw, System.Func<NPC, System.Collections.IEnumerator> script) =>
            villagers.Add(MakeNPC(name, ModelFactory.Villager(style), Ground(pos.x, pos.z), yaw, script));

        NPC MakeNPC(string name, GameObject model, Vector3 pos, float yaw, System.Func<NPC, System.Collections.IEnumerator> script)
        {
            model.name = name;
            model.transform.SetParent(actorsRoot, false);
            var cc = model.AddComponent<CapsuleCollider>();
            cc.radius = 0.3f;
            cc.height = 1.75f;
            cc.center = new Vector3(0f, 0.87f, 0f);
            var npc = model.AddComponent<NPC>();
            npc.DisplayName = name;
            npc.Script = script;
            npc.StandAt(pos, yaw);
            npc.FitLabels();
            return npc;
        }

        void BuildChests()
        {
            MakeChest(0, -48f, 34f, "やくそうを 3こ てにいれた！", () => Game.Stats.Potions = Mathf.Min(9, Game.Stats.Potions + 3));
            MakeChest(1, 62f, -28f, "120ゴールドを てにいれた！", () => Game.Stats.AddGold(120));
            MakeChest(2, -62f, -44f, "はがねのつるぎを てにいれた！ さっそく そうびした！", () =>
            {
                if (Game.Stats.WeaponTier < 1)
                {
                    Game.Stats.SetWeapon(1);
                    Game.Rig.Sword.SetTier(1);
                }
            });
        }

        void MakeChest(int id, float x, float z, string text, System.Action reward)
        {
            // 水の中なら近くの陸地を探す
            for (int i = 0; i < 20 && HeightAt(x, z) < WaterLevel + 0.4f; i++) { x += 3f; z += 2f; }
            var go = ModelFactory.Chest(out var lid);
            go.transform.SetParent(actorsRoot, false);
            go.transform.SetPositionAndRotation(Ground(x, z), Quaternion.LookRotation(Game.Flat(-new Vector3(x, 0, z))));
            var bc = go.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, 0.35f, 0f);
            bc.size = new Vector3(0.9f, 0.7f, 0.6f);
            var chest = go.AddComponent<TreasureChest>();
            chest.Id = id;
            chest.Lid = lid;
            chest.RewardText = text;
            chest.Reward = reward;
            chest.PromptText = "あける";
            chest.PromptHeight = 1.3f;
            chest.Range = 2.2f;
            chest.Restore(Game.Manager.ChestMask);
            chests.Add(chest);
        }

        readonly List<TreasureChest> chests = new List<TreasureChest>();

        /// <summary>はじめから：たからばこを ぜんぶ しめる。</summary>
        public void RestoreChests()
        {
            foreach (var c in chests) c.Restore(Game.Manager.ChestMask);
        }

        void BuildSpawners()
        {
            void Area(float x, float z, float r, int n, params EnemyKind[] kinds) =>
                Spawners.Add(EnemySpawner.Create(actorsRoot, new Vector3(x, 0f, z), r, n, kinds));

            // かわいい（村の南）
            Area(CuteFields[0].x, CuteFields[0].z, 14f, 5, EnemyKind.MochiRabbit, EnemyKind.Sheep, EnemyKind.Chick, EnemyKind.Mushroom);
            Area(CuteFields[1].x, CuteFields[1].z, 14f, 5, EnemyKind.Penguin, EnemyKind.StarJelly, EnemyKind.Chick, EnemyKind.MochiRabbit);
            // よわそう（村の東西の門を出てすぐ・ほこらの南）
            Area(35f, 17f, 7f, 3, EnemyKind.Acorn, EnemyKind.Snail);
            Area(-35f, 18f, 7f, 3, EnemyKind.Scarecrow, EnemyKind.Acorn);
            Area(0f, -64f, 10f, 4, EnemyKind.Snail, EnemyKind.Scarecrow, EnemyKind.Acorn, EnemyKind.StarJelly);
            // ちょっと こわい（東西の入口・北の道）
            Area(42f, -2f, 11f, 4, EnemyKind.FangBat, EnemyKind.Goblin, EnemyKind.Mushroom);
            Area(-42f, -3f, 10f, 4, EnemyKind.FangBat, EnemyKind.Goblin, EnemyKind.Mushroom);
            Area(-14f, 46f, 12f, 4, EnemyKind.Ghost, EnemyKind.Goblin, EnemyKind.FangBat);
            Area(-52f, 36f, 13f, 4, EnemyKind.Ghost, EnemyKind.FangBat);
            // こわい（かげの森・遺跡）
            Area(62f, -18f, 13f, 3, EnemyKind.ShadowWolf, EnemyKind.ShadowWolf, EnemyKind.Goblin);
            Area(58f, 38f, 13f, 3, EnemyKind.ShadowWolf, EnemyKind.Ghost);
            Area(-70f, -20f, 11f, 3, EnemyKind.Skeleton, EnemyKind.Ghost);
            Area(-66f, 30f, 9f, 2, EnemyKind.Skeleton);
            Area(22f, 58f, 9f, 3, EnemyKind.ShadowWolf, EnemyKind.Skeleton);
            // つよそう（世界のはし）
            Area(84f, 44f, 8f, 2, EnemyKind.CursedTree, EnemyKind.DarkArmor);
            Area(-84f, 48f, 8f, 2, EnemyKind.Scorpion, EnemyKind.DarkArmor);
            Area(-34f, 78f, 8f, 2, EnemyKind.Minotaur, EnemyKind.Scorpion);
            Area(34f, 80f, 8f, 2, EnemyKind.Minotaur, EnemyKind.CursedTree);
            Area(62f, -66f, 9f, 2, EnemyKind.CursedTree, EnemyKind.Minotaur);
            Area(-52f, -74f, 9f, 2, EnemyKind.DarkArmor, EnemyKind.Scorpion);
        }

        Enemy SpawnMidBoss(EnemyKind kind, Vector3 pos, float yaw)
        {
            var e = Enemy.Spawn(kind, pos, null);
            e.transform.SetParent(Stage, true);
            e.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            return e;
        }

        // --- 場所ごとの空気（霧と明るさ） ---

        /// <summary>怖い場所に近づくほど、霧が濃く暗くなる。</summary>
        public void UpdateAtmosphere(Vector3 p, float dt)
        {
            if (p.z > FinalZone)
            {
                FinalAtmosphere();
                return;
            }
            night = Mathf.MoveTowards(night, Game.Quest.Night || NightComing ? 1f : 0f, dt * 0.2f);
            float forest = Mathf.InverseLerp(40f, 72f, p.x);
            float ruins = Mathf.InverseLerp(40f, 70f, -p.x);
            float lair = 1f - Mathf.InverseLerp(LairRadius, LairRadius + 22f, LairDistance(p.x, p.z));
            float moon = 1f - Mathf.InverseLerp(ArenaRadius, ArenaRadius + 18f, Dist(p.x, p.z, MoonCenter));
            float temple = 1f - Mathf.InverseLerp(ArenaRadius, ArenaRadius + 18f, Dist(p.x, p.z, SunCenter));
            float target = Mathf.Max(Mathf.Max(forest, ruins), Mathf.Max(lair, Mathf.Max(moon, temple)));
            if (Game.Quest.Finished) target *= 0.35f; // 平和がもどった世界
            if (target > 0.01f)
            {
                Color c = moon > 0f && moon >= forest ? new Color(0.16f, 0.13f, 0.27f)
                        : temple > 0f && temple >= ruins ? new Color(0.36f, 0.24f, 0.14f)
                        : lair >= forest && lair >= ruins ? new Color(0.27f, 0.12f, 0.12f)
                        : forest >= ruins ? new Color(0.13f, 0.21f, 0.2f)
                        : new Color(0.38f, 0.33f, 0.36f);
                gloomColor = Color.Lerp(gloomColor, c, 1f - Mathf.Exp(-1.5f * dt));
            }
            gloom = Mathf.MoveTowards(gloom, target, dt * 0.35f);

            Color fog = Color.Lerp(Color.Lerp(SkyColor, NightSky, night), Color.Lerp(gloomColor, gloomColor * 0.6f, night), gloom);
            fog.a = 1f;
            RenderSettings.fogColor = fog;
            RenderSettings.fogStartDistance = Mathf.Lerp(45f, 10f, gloom);
            RenderSettings.fogEndDistance = Mathf.Lerp(Mathf.Lerp(170f, 125f, night), 62f, gloom);
            RenderSettings.ambientSkyColor = Color.Lerp(Color.Lerp(new Color(0.62f, 0.72f, 0.86f), new Color(0.36f, 0.4f, 0.68f), night), new Color(0.34f, 0.37f, 0.48f), gloom);
            RenderSettings.ambientEquatorColor = Color.Lerp(Color.Lerp(new Color(0.5f, 0.55f, 0.5f), new Color(0.3f, 0.32f, 0.5f), night), new Color(0.28f, 0.29f, 0.32f), gloom);
            sun.color = Color.Lerp(new Color(1f, 0.95f, 0.86f), new Color(0.62f, 0.72f, 1f), night); // 夜は月あかり
            sun.intensity = Mathf.Lerp(Mathf.Lerp(1.25f, 0.7f, night), 0.6f, gloom);
            if (Game.Rig != null) Game.Rig.Cam.backgroundColor = fog;
        }

        void SpawnBoss()
        {
            Boss = (DrakeBoss)Enemy.Spawn(EnemyKind.EmberDrake, Ground(LairCenter.x, LairCenter.z + 6f), null);
            Boss.transform.SetParent(Stage, true);
            Boss.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Boss.SetArena(LairCenter, LairRadius);
        }

        public void SpawnCrystalPickup()
        {
            Vector3 altarTop = Ground(LairCenter.x, LairCenter.z + 13f) + Vector3.up * 2.4f;
            var go = ModelFactory.StarCrystal();
            go.transform.SetParent(Stage, false);
            go.transform.position = altarTop;
            var p = go.AddComponent<CrystalPickup>();
            p.PromptText = "クリスタルを とる";
            p.PromptHeight = 1.1f;
            p.Range = 3.2f;
        }

        void PlaceVillageCrystal()
        {
            var go = ModelFactory.StarCrystal();
            go.transform.SetParent(Stage, false);
            go.transform.position = Ground(PedestalPos.x, PedestalPos.z) + Vector3.up * 1.7f;
            go.transform.localScale = Vector3.one * 1.3f;
        }

        // --- 当たり判定 ---

        void BoxCol(Transform root, Vector3 center, Vector3 size, float yaw)
        {
            var go = new GameObject("BoxCol");
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(center, Quaternion.Euler(0f, yaw, 0f));
            go.AddComponent<BoxCollider>().size = size;
        }

        void CapCol(Transform root, Vector3 basePos, float radius, float height)
        {
            var go = new GameObject("CapCol");
            go.transform.SetParent(root, false);
            go.transform.position = basePos + Vector3.up * (height * 0.5f);
            var c = go.AddComponent<CapsuleCollider>();
            c.radius = radius;
            c.height = height;
        }

        /// <summary>背景オブジェクトを 60m 四方ごとにまとめて 1 メッシュにする（描画を軽くする）。</summary>
        class ChunkBuilder
        {
            const float ChunkSize = 60f;
            readonly Dictionary<Vector2Int, ModelBuilder> map = new Dictionary<Vector2Int, ModelBuilder>();

            public ModelBuilder At(Vector3 p)
            {
                var k = new Vector2Int(Mathf.FloorToInt(p.x / ChunkSize), Mathf.FloorToInt(p.z / ChunkSize));
                if (!map.TryGetValue(k, out var mb))
                {
                    mb = new ModelBuilder();
                    map[k] = mb;
                }
                return mb;
            }

            public void Build(Transform parent, string prefix)
            {
                foreach (var kv in map)
                    kv.Value.Build($"{prefix}_{kv.Key.x}_{kv.Key.y}", parent);
            }
        }
    }
}
