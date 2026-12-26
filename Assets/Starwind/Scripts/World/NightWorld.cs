using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 物語の後半（常夜の章）の場所：
    ///  ・月の谷（北東）… よるぐもの女王　・太陽の神殿（北西）… まどうしゼルグ
    ///  ・夜の門（竜のすみかに開く）→ 星のはざま（世界の外に浮かぶ足場）… 常夜の王
    /// </summary>
    public partial class World
    {
        public static readonly Vector3 MoonCenter = new Vector3(58f, 0f, 68f);
        public static readonly Vector3 SunCenter = new Vector3(-58f, 0f, 68f);
        public static readonly Vector3 GatePos = new Vector3(0f, 0f, 87f);

        /// <summary>z がこれより大きい場所は「星のはざま」</summary>
        public const float FinalZone = 600f;
        public static readonly Vector3 FinalCenter = new Vector3(0f, 0f, 1000f);
        public const float FinalRadius = 24f;

        static readonly Color NightSky = new Color(0.12f, 0.13f, 0.3f);
        static readonly Color FinalSky = new Color(0.055f, 0.04f, 0.14f);

        /// <summary>後半の中ボス</summary>
        public BossEnemy Spider { get; private set; }
        public BossEnemy Sorcerer { get; private set; }
        /// <summary>ラスボス（いま戦っている形態）</summary>
        public BossEnemy King { get; private set; }
        /// <summary>最終形態まで追いつめたことがあるか（やられても 最終形態から再戦できる）</summary>
        public bool ReachedEmperor { get; private set; }

        float night;
        NightGate gate;
        GameObject finalArena;

        public Vector3 GateFront => Ground(GatePos.x, GatePos.z - 5f);
        public Vector3 FinalEntrance => new Vector3(FinalCenter.x, 0f, FinalCenter.z - 17f);

        /// <summary>物語に関わるボス全員（いなければ null が混じる）</summary>
        public IEnumerable<Enemy> AllBosses()
        {
            yield return Ogre;
            yield return Golem;
            yield return Boss;
            yield return Spider;
            yield return Sorcerer;
            yield return King;
        }

        // --- 月の谷：糸にうもれた 枯れ木の谷 ---

        void BuildMoonValley(ChunkBuilder cb, Transform col)
        {
            Vector3 c = MoonCenter;
            Color bark = ModelFactory.H("4B4458"), web = ModelFactory.H("DDE2F2"), sack = ModelFactory.H("C9CDE0"), glow = ModelFactory.H("9FB4FF");
            var tops = new List<Vector3>();
            for (int i = 0; i < 15; i++)
            {
                float a = i * 24f;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 247f)) < 20f) continue; // 西がわの入口
                float rad = a * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(rad) * (ArenaRadius + 0.5f), c.z + Mathf.Cos(rad) * (ArenaRadius + 0.5f));
                float h = 4.2f + (i * 7 % 5) * 0.55f;
                Vector3 inward = Game.Flat(c - p).normalized;
                var mb = cb.At(p);
                Vector3 top = p + Vector3.up * h + inward * 1.6f; // 広場に おおいかぶさるように曲がった木
                mb.Tube(bark, new[] { p - Vector3.up * 0.3f, p + Vector3.up * h * 0.45f - inward * 0.5f, p + Vector3.up * h * 0.85f, top }, new[] { 0.42f, 0.3f, 0.2f, 0.03f }, 7);
                for (int k = 0; k < 3; k++)
                {
                    Vector3 b = p + Vector3.up * h * (0.5f + k * 0.13f) - inward * 0.2f;
                    Vector3 side = Quaternion.Euler(0f, 60f + k * 115f, 0f) * inward;
                    mb.Limb(bark, b, b + side * 1.5f + Vector3.up * 0.9f, 0.1f, 0.01f, 5);
                }
                CapCol(col, p, 0.45f, 5f);
                tops.Add(p + Vector3.up * h * 0.8f);
                if (i % 3 == 0) // 糸につつまれた まゆ
                {
                    mb.Soft(sack, top - Vector3.up * 1.2f, new Vector3(0.55f, 0.95f, 0.55f));
                    mb.Limb(web, top, top - Vector3.up * 0.8f, 0.015f, 0.015f, 4);
                }
            }
            // 木と木の間に張られた糸
            for (int i = 0; i < tops.Count; i++)
            {
                Vector3 a = tops[i], b = tops[(i + 1) % tops.Count];
                if ((a - b).magnitude > 8f) continue;
                // まんなかから放射状にのびる糸と、それをつなぐ 3 重の輪
                Vector3 m = (a + b) * 0.5f - Vector3.up * 1.3f, across = (b - a) * 0.5f;
                var mb = cb.At(a);
                var spokes = new Vector3[8];
                for (int k = 0; k < 8; k++)
                {
                    float q = k * Mathf.PI / 4f;
                    spokes[k] = m + across * Mathf.Cos(q) * 0.97f + Vector3.up * Mathf.Sin(q) * 1.9f;
                    mb.Limb(web, m, spokes[k], 0.018f, 0.026f, 4);
                }
                for (int ring = 1; ring <= 3; ring++)
                    for (int k = 0; k < 8; k++)
                        mb.Limb(web, Vector3.Lerp(m, spokes[k], ring * 0.27f), Vector3.Lerp(m, spokes[(k + 1) % 8], ring * 0.27f), 0.016f, 0.016f, 4);
            }
            // 月の光をためた石
            var gems = new ModelBuilder();
            for (int i = 0; i < 10; i++)
            {
                float a = (i * 36f + 10f) * Mathf.Deg2Rad, r = ArenaRadius - 1.5f - (i % 3) * 0.6f;
                Vector3 p = Ground(c.x + Mathf.Sin(a) * r, c.z + Mathf.Cos(a) * r);
                if (PathDistance(p.x, p.z) < 3f) continue;
                for (int k = 0; k < 3; k++) gems.Gem(glow, p + new Vector3((k - 1) * 0.22f, 0.18f + 0.12f * (k % 2), 0.1f * k), new Vector3(0.2f, 0.7f + 0.25f * (k % 2), 0.2f), new Vector3(0f, k * 30f, (k - 1) * -22f), true);
            }
            gems.Build("MoonStones", transform);
        }

        // --- 太陽の神殿：大きな日時計 ---

        void BuildSunTemple(ChunkBuilder cb, Transform col)
        {
            Vector3 c = Ground(SunCenter.x, SunCenter.z);
            Color stone = ModelFactory.H("C9A66B"), dark = ModelFactory.H("8E6E42"), gold = ModelFactory.H("E8B23C");
            var glow = new ModelBuilder();
            for (int i = 0; i < 12; i++) // 12 本のオベリスク
            {
                float a = i * 30f;
                if (Mathf.Abs(Mathf.DeltaAngle(a, 113f)) < 17f) continue; // 東がわの入口
                float rad = a * Mathf.Deg2Rad;
                Vector3 p = Ground(c.x + Mathf.Sin(rad) * (ArenaRadius - 0.5f), c.z + Mathf.Cos(rad) * (ArenaRadius - 0.5f));
                bool tall = i % 3 == 0;
                float h = tall ? 5.6f : 3.2f + (i * 5 % 3) * 0.5f;
                var mb = cb.At(p);
                mb.Box(dark, p + Vector3.up * 0.2f, new Vector3(1.5f, 0.6f, 1.5f), new Vector3(0f, a, 0f));
                mb.Tube(stone, new[] { p + Vector3.up * 0.4f, p + Vector3.up * h }, new[] { 0.6f, 0.38f }, 4);
                mb.Add(Prims.Gem, gold, p + Vector3.up * (h + 0.1f), new Vector3(0.75f, 0.9f, 0.75f), new Vector3(0f, 45f, 0f));
                CapCol(col, p, 0.75f, h + 0.5f);
                if (tall) SunDisc(mb, glow, p + Vector3.up * (h + 1.5f), a, 0.8f, gold);
            }
            // 床の日時計のもよう
            for (int i = 0; i < 24; i++)
            {
                float a = i * 15f * Mathf.Deg2Rad;
                Vector3 d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                cb.At(c).Box(i % 2 == 0 ? gold : dark, c + d * (i % 2 == 0 ? 7.5f : 8.2f) + Vector3.up * 0.015f, new Vector3(0.28f, 0.05f, i % 2 == 0 ? 4.2f : 1.8f), new Vector3(0f, i * 15f, 0f));
            }
            // 奥の大きな日輪
            Vector3 back = Ground(c.x - 1f, c.z + ArenaRadius + 3f);
            cb.At(back).Box(dark, back + Vector3.up * 1.2f, new Vector3(6f, 2.8f, 1.6f));
            BoxCol(col, back + Vector3.up * 1.2f, new Vector3(6f, 2.8f, 1.6f), 0f);
            SunDisc(cb.At(back), glow, back + Vector3.up * 5.4f, 180f, 2.4f, gold);
            glow.Build("SunDiscs", transform);
        }

        static void SunDisc(ModelBuilder mb, ModelBuilder glow, Vector3 p, float yaw, float r, Color gold)
        {
            Quaternion q = Quaternion.Euler(0f, yaw, 0f);
            glow.Add(Prims.Cylinder, ModelFactory.H("FFC84A"), p, new Vector3(r * 1.3f, r * 0.12f, r * 1.3f), new Vector3(90f, yaw, 0f), true);
            for (int k = 0; k < 12; k++)
            {
                float a = k * 30f * Mathf.Deg2Rad;
                Vector3 d = q * new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f);
                mb.Limb(gold, p + d * r * 0.68f, p + d * r * (k % 2 == 0 ? 1.3f : 1.02f), r * 0.11f, 0.01f, 5);
            }
        }

        // --- 夜の章のボスたち ---

        public void SpawnKeepers()
        {
            if (!Game.Quest.MoonKey && Spider == null) Spider = SpawnKeeper(EnemyKind.SpiderQueen, MoonCenter + new Vector3(4f, 0f, 2f), MoonCenter);
            if (!Game.Quest.SunKey && Sorcerer == null) Sorcerer = SpawnKeeper(EnemyKind.Sorcerer, SunCenter + new Vector3(-4f, 0f, 3f), SunCenter);
        }

        BossEnemy SpawnKeeper(EnemyKind kind, Vector3 pos, Vector3 center)
        {
            var b = (BossEnemy)Enemy.Spawn(kind, Ground(pos.x, pos.z), null);
            b.transform.SetParent(actorsRoot, true);
            b.transform.rotation = Quaternion.Euler(0f, kind == EnemyKind.SpiderQueen ? -115f : 115f, 0f); // 入口のほうを向く
            b.SetArena(Ground(center.x, center.z), ArenaRadius);
            return b;
        }

        public void OpenNightGate()
        {
            if (gate == null) gate = NightGate.Create(actorsRoot, Ground(GatePos.x, GatePos.z));
        }

        public void CloseNightGate()
        {
            if (gate != null) Destroy(gate.gameObject);
            gate = null;
        }

        // --- 星のはざま ---

        /// <summary>ラスボスの足場を用意して、王を出す。</summary>
        public void PrepareFinalBattle()
        {
            if (finalArena == null) BuildFinalArena();
            SpawnKing(ReachedEmperor ? EnemyKind.NightEmperor : EnemyKind.NightKing);
        }

        public void SpawnKing(EnemyKind kind)
        {
            if (King != null) Destroy(King.gameObject);
            if (kind == EnemyKind.NightEmperor) ReachedEmperor = true;
            King = (BossEnemy)Enemy.Spawn(kind, FinalCenter + new Vector3(0f, 0f, kind == EnemyKind.NightEmperor ? 5f : 6f), null);
            King.transform.SetParent(actorsRoot, true);
            King.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            King.SetArena(FinalCenter, FinalRadius);
        }

        public void LeaveFinalBattle()
        {
            GroundMark.ClearAll();
            if (King != null) Destroy(King.gameObject);
            King = null;
        }

        void BuildFinalArena()
        {
            finalArena = new GameObject("FinalArena");
            finalArena.transform.SetParent(transform, false);
            Vector3 c = FinalCenter;
            finalArena.transform.position = c; // モデルは足場の中心を原点にして作る
            Color floor = ModelFactory.H("4A4678"), dark = ModelFactory.H("2A2750"), silver = ModelFactory.H("AEB6D8"), star = ModelFactory.H("BFE0FF"), violet = ModelFactory.H("8A5CFF");
            var m = new ModelBuilder();
            float d = (FinalRadius + 1f) * 2f;
            m.Cyl(floor, new Vector3(0f, -0.25f, 0f), new Vector3(d, 0.5f, d));
            m.Cone(dark, new Vector3(0f, -9.4f, 0f), new Vector3(d * 0.98f, 18f, d * 0.98f), new Vector3(180f, 0f, 0f)); // 裏がわの岩
            for (int i = 0; i < 16; i++) // 床の星もよう
            {
                float a = i * 22.5f * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                float len = i % 2 == 0 ? 15f : 8f;
                m.Box(i % 4 == 0 ? silver : dark, dir * (4f + len * 0.5f) + Vector3.up * 0.005f, new Vector3(0.22f, 0.03f, len), new Vector3(0f, i * 22.5f, 0f));
            }
            for (int i = 0; i < 48; i++) // ふち
            {
                float a = i * 7.5f * Mathf.Deg2Rad;
                m.Box(i % 4 == 0 ? silver : dark, new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * FinalRadius + Vector3.up * 0.15f, new Vector3(3.2f, 0.45f, 0.7f), new Vector3(0f, i * 7.5f, 0f));
            }
            for (int i = 0; i < 10; i++) // うかぶ岩と 折れた柱
            {
                float a = (i * 36f + 18f) * Mathf.Deg2Rad, r = 31f + (i * 7 % 4) * 5f;
                var p = new Vector3(Mathf.Sin(a) * r, -3f + (i * 5 % 7) * 2.2f, Mathf.Cos(a) * r);
                m.Add(Prims.Rock(i), dark, p, new Vector3(5f, 3.5f, 5f) * (0.7f + (i % 3) * 0.35f), new Vector3(i * 20f, i * 50f, 0f));
                ModelFactory.Pillar(m, p + Vector3.up * 1.2f, i * 40f, 2.5f + i % 3, i % 2 == 0);
            }
            m.Build("Platform", finalArena.transform);

            // 星空と、欠けた月
            var g = new ModelBuilder();
            var rnd = new System.Random(303);
            for (int i = 0; i < 320; i++)
            {
                float a = (float)rnd.NextDouble() * Mathf.PI * 2f, y = Mathf.Lerp(-0.35f, 0.98f, (float)rnd.NextDouble());
                float s = Mathf.Sqrt(1f - y * y), r = 85f + (float)rnd.NextDouble() * 20f, size = 0.35f + (float)rnd.NextDouble() * (float)rnd.NextDouble() * 1.4f;
                g.Gem(i % 5 == 0 ? violet : star, new Vector3(Mathf.Sin(a) * s, y, Mathf.Cos(a) * s) * r, Vector3.one * size, default, true);
            }
            var pts = new Vector3[15];
            var rad = new float[15];
            for (int k = 0; k < 15; k++)
            {
                float a = (k * 15f - 60f) * Mathf.Deg2Rad;
                pts[k] = new Vector3(-26f + Mathf.Sin(a) * 13f, 40f + Mathf.Cos(a) * 13f, 74f);
                rad[k] = 0.1f + 4f * Mathf.Sin(k * Mathf.PI / 14f);
            }
            g.Tube(ModelFactory.H("E6E9FF"), pts, rad, 10, true);
            g.Build("Stars", finalArena.transform);

            var col = new GameObject("Floor").AddComponent<BoxCollider>();
            col.transform.SetParent(finalArena.transform, false);
            col.center = new Vector3(0f, -0.5f, 0f);
            col.size = new Vector3(d, 1f, d);
        }

        void FinalAtmosphere()
        {
            night = 1f;
            RenderSettings.fogColor = FinalSky;
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 210f;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.52f, 0.85f);
            RenderSettings.ambientEquatorColor = new Color(0.42f, 0.38f, 0.62f);
            sun.color = new Color(0.8f, 0.8f, 1f);
            sun.intensity = 0.95f;
            if (Game.Rig != null) Game.Rig.Cam.backgroundColor = FinalSky;
        }
    }
}
