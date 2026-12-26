using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 道しるべ：
    ///  ・道ばたの「星のともしび」… いま行くべき道だけが、目的地のほうへ 流れるように光る
    ///  ・門と わかれ道の 矢じるし看板　・村の大きな地図（章の番号と、つぎの もくてきの ピンが立つ）
    ///  ・道ぞいの景色と 警告の立てふだ … その先に 何があるかを 予感させる
    /// </summary>
    public partial class World
    {
        enum Road { South, Shrine, Farm, Orchard, East, West, North, Lair, Moon, Sun }

        class RoadLights
        {
            public readonly MeshRenderer[] groups = new MeshRenderer[3]; // 1 つおきに光らせるための 3 組
            public int dir; // 1：村から外へ　-1：村のほうへ　0：光は流れない
        }

        readonly Dictionary<Road, RoadLights> roads = new Dictionary<Road, RoadLights>();
        readonly List<GameObject> mapPins = new List<GameObject>();
        static readonly Color MapInk = new Color(0.16f, 0.09f, 0.03f);
        readonly List<UnityEngine.UI.Text> mapLabels = new List<UnityEngine.UI.Text>();
        float roadTimer;
        int roadPhase;

        // =====================================================================
        // 配置
        // =====================================================================

        void BuildRoads(ChunkBuilder cb, Transform col)
        {
            AddRoad(cb, Road.South, 2, k => new Vector2(0f, Mathf.Lerp(-25f, -28.5f, k)));
            AddRoad(cb, Road.Shrine, 2, k => new Vector2(0f, Mathf.Lerp(-31.5f, -34.5f, k)));
            AddRoad(cb, Road.Farm, 4, k => new Vector2(Mathf.Lerp(-4.5f, -18f, k), -29f));
            AddRoad(cb, Road.Orchard, 5, k => new Vector2(Mathf.Lerp(4.5f, 25f, k), Mathf.Lerp(-29.3f, -30.9f, k)));
            AddRoad(cb, Road.East, 8, k => new Vector2(Mathf.Lerp(26f, 66f, k), EastRoad(Mathf.Lerp(26f, 66f, k))));
            AddRoad(cb, Road.West, 7, k => new Vector2(Mathf.Lerp(-26f, -63f, k), WestRoad(Mathf.Lerp(-26f, -63f, k))));
            AddRoad(cb, Road.North, 5, k => new Vector2(NorthRoad(Mathf.Lerp(26f, 44f, k)), Mathf.Lerp(26f, 44f, k)));
            AddRoad(cb, Road.Lair, 3, k => new Vector2(NorthRoad(Mathf.Lerp(51f, 60f, k)), Mathf.Lerp(51f, 60f, k)));
            AddRoad(cb, Road.Moon, 7, k => Vector2.Lerp(new Vector2(9f, 48.9f), new Vector2(45f, 62.3f), k));
            AddRoad(cb, Road.Sun, 8, k => Vector2.Lerp(new Vector2(-1.5f, 48.7f), new Vector2(-45f, 62.4f), k));

            BuildArrowSigns(cb, col);
            BuildMapBoard(col);
            BuildRoadsides(cb, col);
        }

        void AddRoad(ChunkBuilder cb, Road id, int count, System.Func<float, Vector2> at)
        {
            var gems = new[] { new ModelBuilder(), new ModelBuilder(), new ModelBuilder() };
            for (int i = 0; i < count; i++)
            {
                float k = count == 1 ? 0f : i / (count - 1f);
                Vector2 c = at(k), d = (at(Mathf.Min(1f, k + 0.02f)) - at(Mathf.Max(0f, k - 0.02f))).normalized;
                float side = i % 2 == 0 ? 2.8f : -2.8f;
                Vector3 p = Ground(c.x + d.y * side, c.y - d.x * side);
                if (PathDistance(p.x, p.z) < 1.9f || p.y < WaterLevel + 0.3f) // ほかの道や 水の上は さけて、反対がわへ
                    p = Ground(c.x - d.y * side, c.y + d.x * side);
                ModelFactory.GuideStone(cb.At(p), gems[i % 3], p, i + (int)id * 3);
            }
            var r = new RoadLights();
            for (int g = 0; g < 3; g++)
                if (!gems[g].IsEmpty) r.groups[g] = gems[g].Build("Road" + id + g, transform).GetComponent<MeshRenderer>();
            roads[id] = r;
        }

        void BuildArrowSigns(ChunkBuilder cb, Transform col)
        {
            // 南の わかれ道
            ArrowSign(cb, col, 2.5f, -25.6f, (Place.Village, "ほしかぜの村", 0f, 0f), (Place.Field, "ハンスの はたけ", -24f, -29f), (Place.Field, "りんごの おか", 28f, -31f), (Place.Shrine, "いのりの ほこら", 0f, -40f));
            // 東と西の門
            ArrowSign(cb, col, 26.2f, 4.4f, (Place.Forest, "かげの森", 60f, EastRoad(60f)), (Place.Village, "ほしかぜの村", 0f, 0f));
            ArrowSign(cb, col, -26.2f, 4.4f, (Place.Ruins, "わすれられた遺跡", -62f, WestRoad(-62f)), (Place.Village, "ほしかぜの村", 0f, 0f));
            // 北の門と わかれ道
            ArrowSign(cb, col, 4.4f, 26.6f, (Place.Outpost, "北の とりで", 9f, 42f), (Place.Lair, "竜の すみか", NorthRoad(40f), 40f), (Place.Village, "ほしかぜの村", 0f, 0f));
            ArrowSign(cb, col, 0.3f, 50.8f, (Place.Lair, "竜の すみか", 1f, 64f), (Place.Moon, "月の谷", 47f, 63f), (Place.Sun, "太陽の神殿", -47f, 63f), (Place.Village, "ほしかぜの村", 4.2f, 38f));
        }

        // --- 村の大きな地図 ---

        class Badge
        {
            public int chapter;
            public UnityEngine.UI.Image back;
            public UnityEngine.UI.Text text;
        }

        readonly List<Badge> badges = new List<Badge>();

        /// <summary>地図の上の 章の番号。緑：おわった章　金：いまの章　灰色：まだ先の章</summary>
        void RefreshBadges(Quest q)
        {
            foreach (var b in badges)
            {
                bool now = b.chapter == q.Chapter.number, done = b.chapter < q.Chapter.number;
                b.back.color = now ? ModelFactory.H("FFC93A") : done ? ModelFactory.H("5DAE5A") : ModelFactory.H("8C8272");
                b.text.color = now ? MapInk : Color.white;
            }
        }

        void BuildMapBoard(Transform col)
        {
            var go = ModelFactory.MapBoard();
            go.transform.SetParent(transform, false);
            go.transform.position = Ground(MapBoardPos.x, MapBoardPos.z);
            BoxCol(col, go.transform.position + Vector3.up * 1.4f, new Vector3(2.7f, 2.8f, 0.3f), 0f);

            const float scale = 0.002f, w = 2.24f, h = 1.94f;
            var c = UIFactory.WorldCanvas("MapText", new Vector2(w / scale, h / scale), scale, go.transform);
            c.transform.localPosition = new Vector3(0f, 1.55f, -0.07f);
            void Label(string text, float x, float z, int size, float dy, string color = null)
            {
                Vector2 at = new Vector2(0.5f + x * ModelFactory.MapScale / w, 0.5f + (z * ModelFactory.MapScale + dy) / h), half = new Vector2(150f, 26f);
                var t = UIFactory.Text(c.transform, text, size, color == null ? MapInk : ModelFactory.H(color), TextAnchor.MiddleCenter, at, at, -half, half);
                t.fontStyle = FontStyle.Bold;
                if (color == null) mapLabels.Add(t);
            }
            Label("ほしかぜの村", 0f, -4f, 36, -0.075f);
            Label("いのりの ほこら", 0f, -43f, 30, -0.1f);
            Label("もふもふ そうげん", -44f, -31f, 28, -0.085f);
            Label("もふもふ そうげん", 44f, -31f, 28, -0.085f);
            Label("かげの森", 78f, 14f, 34, -0.1f);
            Label("わすれられた遺跡", -74f, 5f, 30, -0.1f);
            Label("竜の すみか", 0f, 80f, 34, -0.13f);
            Label("月の谷", 58f, 68f, 34, -0.115f);
            Label("太陽の神殿", -58f, 68f, 32, -0.12f);
            Label("★ いまは ここ", 0f, 0f, 28, 0.152f, "D8432F");
            void Number(int chapter, string text, float x, float z) // どの章の ぶたいか
            {
                Vector2 at = new Vector2(0.5f + x * ModelFactory.MapScale / w, 0.5f + z * ModelFactory.MapScale / h);
                var back = UIFactory.Image(c.transform, Color.white, at, at, new Vector2(-21f, -21f), new Vector2(21f, 21f));
                back.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                var t = UIFactory.Text(c.transform, text, 34, Color.white, TextAnchor.MiddleCenter, at, at, new Vector2(-30f, -26f), new Vector2(30f, 26f));
                t.fontStyle = FontStyle.Bold;
                badges.Add(new Badge { chapter = chapter, back = back, text = t });
            }
            Number(1, "1", -29f, -54.5f);
            Number(2, "2", -48f, -27f);
            Number(3, "3", 61f, 26f);
            Number(4, "4", -62f, 18f);
            Number(5, "5", -17f, 82f);
            Number(6, "6", 42f, 77f);
            Number(7, "7", -42f, 77f);
            Number(8, "終", 17f, 82f);

            Vector3 ex = go.transform.position + Vector3.back * 0.3f;
            Examine(ex, 2.95f, Story.MapLines, null, 2.5f, "ちずを みる");
            for (int k = 0; k < 2; k++)
            {
                var pin = ModelFactory.MapPin(ModelFactory.H("FFC93A"));
                pin.transform.SetParent(go.transform, false);
                pin.transform.localScale = Vector3.one * 1.5f;
                pin.AddComponent<Spinner>().speed = Vector3.zero;
                pin.GetComponent<Spinner>().bob = 0.018f;
                mapPins.Add(pin);
            }
        }

        // --- 道ぞいの景色 ---

        void BuildRoadsides(ChunkBuilder cb, Transform col)
        {
            var rnd = new System.Random(515);
            float R(float a, float b) => Mathf.Lerp(a, b, (float)rnd.NextDouble());

            // 遺跡への道：むかしは大きな都だった（折れた柱と 石だたみ）
            Color slab = ModelFactory.H("9A9A92"), moss = ModelFactory.H("6C8A4A");
            for (int i = 0; i < 7; i++)
            {
                float x = -34f - i * 4.4f, s = i % 2 == 0 ? 1f : -1f;
                Vector3 p = Ground(x, WestRoad(x) + s * R(4.2f, 5.4f));
                if (p.y < WaterLevel + 0.4f || InCamp(p, -2f) || x < -56f) continue; // その先は ゴーレム像の ばしょ
                float h = R(0.7f, 2.6f);
                ModelFactory.Pillar(cb.At(p), p, i * 37f, h, true);
                CapCol(col, p, 0.45f, h);
                for (int k = 0; k < 3; k++)
                {
                    Vector3 q = Ground(x + R(-1.6f, 1.6f), WestRoad(x) + R(-1.5f, 1.5f));
                    cb.At(q).Box(slab, q + Vector3.up * 0.01f, new Vector3(R(0.7f, 1.2f), 0.06f, R(0.6f, 1f)), new Vector3(0f, R(0f, 90f), 0f));
                }
                cb.At(p).Add(Prims.Lumpy(i), moss, p + new Vector3(0.4f, 0.05f, 0.2f), new Vector3(1.1f, 0.25f, 0.9f));
            }

            // 森への道：だんだん うす暗く。しめった きのこと、オオカミの つめあと
            for (int i = 0; i < 9; i++)
            {
                float x = 40f + i * 3.2f, s = i % 2 == 0 ? 1f : -1f;
                Vector3 p = Ground(x, EastRoad(x) + s * R(3.6f, 4.8f));
                if (InCamp(p, -2f)) continue;
                ModelFactory.GlowShroom(cb.At(p), p, i, x < 56f ? 0.7f : 1.1f);
            }
            foreach (var t in new[] { new Vector3(55.4f, -10.6f, 215f), new Vector3(63f, -8.4f, 200f), new Vector3(52f, 30f, 200f) })
            {
                Vector3 p = Ground(t.x, t.y);
                ModelFactory.Tree(cb.At(p), p, t.x * 9f, 1.2f, 1);
                CapCol(col, p, 0.4f, 5f);
                Vector3 f = Quaternion.Euler(0f, t.z, 0f) * Vector3.forward;
                ModelFactory.ClawMarks(cb.At(p), p + Vector3.up * 1.15f + f * 0.3f, t.z, 1f);
                DangerSign(cb, t.x + f.x * 1.2f + f.z * 1.5f, t.y + f.z * 1.2f - f.x * 1.5f, t.z, "オオカミ！");
            }

            // 月の谷への道：糸と まゆが ふえていく
            Color bark = ModelFactory.H("4B4458"), web = ModelFactory.H("DDE2F2"), sack = ModelFactory.H("C9CDE0");
            for (int i = 0; i < 4; i++)
            {
                float k = 0.42f + i * 0.13f, s = i % 2 == 0 ? 1f : -1f;
                Vector2 c = Vector2.Lerp(new Vector2(4f, 47f), new Vector2(47f, 63f), k) + new Vector2(-0.35f, 0.94f) * (s * 4.4f);
                Vector3 p = Ground(c.x, c.y);
                if (InCamp(p, 0f) || p.y < WaterLevel + 0.4f) continue;
                var mb = cb.At(p);
                float h = 2.8f + i * 0.5f;
                Vector3 inw = new Vector3(0.35f, 0f, -0.94f) * s, top = p + Vector3.up * h + inw * 1.5f;
                mb.Tube(bark, new[] { p - Vector3.up * 0.3f, p + Vector3.up * h * 0.5f - inw * 0.4f, p + Vector3.up * h * 0.85f, top }, new[] { 0.32f, 0.23f, 0.15f, 0.03f }, 7);
                CapCol(col, p, 0.35f, 4f);
                for (int q = 0; q < 2 + i; q++) mb.Limb(web, p + Vector3.up * (0.5f + q * 0.35f) - inw * 0.2f, top - Vector3.up * (0.1f + q * 0.12f), 0.014f, 0.014f, 4);
                if (i == 0) continue;
                mb.Limb(web, top, top - Vector3.up * 0.6f, 0.014f, 0.014f, 4);
                mb.Soft(sack, top - Vector3.up * 0.95f, new Vector3(0.4f, 0.75f, 0.4f));
            }

            // 太陽の神殿への道：門柱のように ならぶ 小さなオベリスク
            Color sun = ModelFactory.H("C9A66B"), gold = ModelFactory.H("E8B23C"), dark = ModelFactory.H("8E6E42");
            for (int i = 0; i < 4; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector2 c = Vector2.Lerp(new Vector2(4f, 47f), new Vector2(-47f, 63f), 0.46f + i * 0.14f) + new Vector2(0.3f, 0.954f) * (s * 3.7f);
                    Vector3 p = Ground(c.x, c.y);
                    if (InCamp(p, 0.5f) || p.y < WaterLevel + 0.4f) continue; // ヘリオの 立つ場所は あけておく
                    var mb = cb.At(p);
                    mb.Box(dark, p + Vector3.up * 0.12f, new Vector3(0.75f, 0.5f, 0.75f), new Vector3(0f, 17f, 0f));
                    mb.Tube(sun, new[] { p + Vector3.up * 0.3f, p + Vector3.up * 1.7f }, new[] { 0.3f, 0.19f }, 4);
                    mb.Add(Prims.Gem, gold, p + Vector3.up * 1.75f, new Vector3(0.38f, 0.45f, 0.38f), new Vector3(0f, 45f, 0f));
                    CapCol(col, p, 0.4f, 1.8f);
                }

            // つよい魔物の なわばりの 手前には 警告を立てる（村のほうから来た人に 見える向き）
            foreach (var t in new[] { new Vector3(84f, 44f, 8f), new Vector3(-84f, 48f, 8f), new Vector3(-34f, 78f, 8f), new Vector3(34f, 80f, 8f), new Vector3(62f, -66f, 9f), new Vector3(-52f, -74f, 9f) })
            {
                Vector2 c = new Vector2(t.x, t.y), toVillage = -c.normalized, side = new Vector2(-toVillage.y, toVillage.x);
                Vector2 a = c + toVillage * (t.z + 4.5f);
                float yaw = Mathf.Atan2(toVillage.x, toVillage.y) * Mathf.Rad2Deg;
                if (HeightAt(a.x, a.y) < WaterLevel + 0.3f) continue;
                DangerSign(cb, a.x, a.y, yaw, "きけん！");
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 p = Ground(a.x + side.x * 1.9f * s, a.y + side.y * 1.9f * s);
                    ModelFactory.SkullTotem(cb.At(p), p, yaw, 0.85f);
                }
            }

            // 水べの あし
            for (int i = 0, tries = 0; i < 60 && tries < 4000; tries++)
            {
                float x = R(-100f, 100f), z = R(-100f, 100f), h = HeightAt(x, z);
                if (h > WaterLevel + 0.25f || h < WaterLevel - 0.45f || Occupied(x, z, 3f)) continue;
                Vector3 p = Ground(x, z);
                ModelFactory.Reeds(cb.At(p), p, i);
                i++;
            }
        }

        // =====================================================================
        // 光の流れと 地図のピン
        // =====================================================================

        void RefreshRoads()
        {
            var q = Game.Quest;
            roadTimer = 0f;
            LightRoads();

            Color ink = q.Night ? new Color(0.97f, 0.92f, 0.76f) : MapInk; // 夜は 明るい字にする
            foreach (var t in mapLabels) t.color = ink;
            RefreshBadges(q);
            var goals = q.Goals();
            for (int k = 0; k < mapPins.Count; k++)
            {
                bool on = k < goals.Length;
                mapPins[k].SetActive(on);
                if (!on) continue;
                Vector3 at = new Vector3(goals[k].pos.x * ModelFactory.MapScale, 1.55f + goals[k].pos.z * ModelFactory.MapScale + 0.02f, -0.075f);
                mapPins[k].GetComponent<Spinner>().SetBase(at);
            }
        }

        /// <summary>それぞれの道を、いま どちら向きに たどればよいか。at は いまいる場所。</summary>
        static int RoadDir(Road r, Quest q, Vector3 at)
        {
            bool south = r == Road.South || r == Road.Farm || r == Road.Orchard;
            switch (q.Step)
            {
                case QuestStep.TalkElder:
                    return r == Road.South || r == Road.Shrine ? -1 : 0;
                case QuestStep.CalmCute:
                    return south ? 1 : 0;
                case QuestStep.ReportElder:
                    return south ? -1 : 0;
                case QuestStep.Ogre:
                    if (r == Road.East) return 1;
                    return south || r == Road.West ? -1 : 0;
                case QuestStep.ReportGantz: // キャンプは 道のとちゅう。どちらがわに いるかで 向きが変わる
                    if (r == Road.East) return at.x < ForestCampPos.x ? 1 : -1;
                    return south || r == Road.West ? -1 : 0;
                case QuestStep.Golem:
                    if (r == Road.West) return 1;
                    return south || r == Road.East ? -1 : 0;
                case QuestStep.ReportOlga:
                    if (r == Road.West) return at.x > RuinsCampPos.x ? 1 : -1;
                    return south || r == Road.East ? -1 : 0;
                case QuestStep.Drake:
                case QuestStep.Crystal:
                    if (r == Road.North || r == Road.Lair) return 1;
                    return r == Road.East || r == Road.West ? -1 : 0;
                case QuestStep.Spider:
                case QuestStep.ReportSig:
                    if (r == Road.North) return 1;
                    if (r == Road.Moon) return q.Step == QuestStep.Spider || at.x < MoonPost.x ? 1 : -1;
                    return r == Road.Lair || r == Road.Sun ? -1 : 0;
                case QuestStep.Sorcerer:
                case QuestStep.ReportHelio:
                    if (r == Road.North) return 1;
                    if (r == Road.Sun) return q.Step == QuestStep.Sorcerer || at.x > SunPost.x ? 1 : -1;
                    return r == Road.Lair || r == Road.Moon ? -1 : 0;
                case QuestStep.King:
                    if (r == Road.North || r == Road.Lair) return 1;
                    return r == Road.Moon || r == Road.Sun ? -1 : 0;
                default:
                    return 0;
            }
        }

        static readonly Color RoadGem = ModelFactory.H("8FE3FF"), RoadGold = ModelFactory.H("FFE08A");

        /// <summary>星のともしびを、目的地のほうへ 1 つずつ 流す。</summary>
        public void UpdateRoads(float dt)
        {
            roadTimer += dt;
            if (roadTimer < 0.3f) return;
            roadTimer = 0f;
            roadPhase = (roadPhase + 1) % 3;
            LightRoads();
        }

        void LightRoads()
        {
            Vector3 at = Game.Rig != null ? Game.Rig.Head.position : Vector3.zero;
            foreach (var kv in roads)
            {
                var r = kv.Value;
                r.dir = RoadDir(kv.Key, Game.Quest, at);
                int lit = r.dir >= 0 ? roadPhase : 2 - roadPhase;
                for (int g = 0; g < 3; g++)
                {
                    if (r.groups[g] == null) continue;
                    r.groups[g].sharedMaterial = r.dir == 0 ? MaterialLibrary.Glow(Game.Quest.Finished ? RoadGem : RoadGem * 0.5f, Game.Quest.Finished ? 1f : 0.25f)
                        : g == lit ? MaterialLibrary.Glow(RoadGold, 2.4f) : MaterialLibrary.Glow(RoadGem, 0.8f);
                }
            }
        }
    }
}
