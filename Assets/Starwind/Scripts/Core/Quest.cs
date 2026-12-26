using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>物語の進みぐあい。上から順に進む。</summary>
    public enum QuestStep
    {
        DrawSword,   // ほこらで 剣をぬく
        TalkElder,   // 村長に あう（盾をもらう）
        CalmCute,    // いたずらモンスターを なだめる
        ReportElder, // 村長に ほうこく
        Orbs,        // 森のオーブと 岩のオーブを あつめる
        Drake,       // 竜を たおす
        Crystal,     // クリスタルを とりもどす
        Keys,        // 世界が夜になる。月のカギと 太陽のカギを あつめる
        King,        // 夜の門の先で ラスボスと たたかう
        Done,        // クリア後
    }

    /// <summary>旅先で道を教えてくれる人たち（話を聞いたかどうかを おぼえておく）</summary>
    [System.Flags]
    public enum Guides
    {
        None = 0, Sera = 1, Hans = 2, Gantz = 4, Olga = 8, Leon = 16, Sig = 32, Helio = 64,
        HansGift = 128, // ハンスの おれいを もらった
    }

    /// <summary>いま向かう場所。</summary>
    public struct Goal
    {
        public Vector3 pos;
        public string name;
        public Place place;

        public Goal(Vector3 pos, string name, Place place)
        {
            this.pos = pos;
            this.name = name;
            this.place = place;
        }
    }

    /// <summary>
    /// クエストの状態と「いま何をすればいいか」。
    /// 手首の表示・光の柱・道の ともしび・地図のピン・ミルの案内・村人のセリフは、すべてこれを見て変わる。
    /// </summary>
    public class Quest
    {
        public const int CuteGoal = 5;

        public QuestStep Step { get; private set; } = QuestStep.DrawSword;
        public int CuteCount { get; private set; }
        public bool ForestOrb { get; private set; }
        public bool StoneOrb { get; private set; }
        public bool MoonKey { get; private set; }
        public bool SunKey { get; private set; }
        public Guides Met { get; private set; }

        public event System.Action Changed;

        public bool HasSword => Step > QuestStep.DrawSword;
        public bool HasShield => Step > QuestStep.TalkElder;
        /// <summary>北の結界が開いているか</summary>
        public bool LairOpen => Step >= QuestStep.Drake;
        public bool BossDefeated => Step >= QuestStep.Crystal;
        public bool Finished => Step == QuestStep.Done;
        /// <summary>常夜の王が 空をおおっている間</summary>
        public bool Night => Step == QuestStep.Keys || Step == QuestStep.King;
        /// <summary>物語の場面番号。変わると、村人たちが 新しい話をしてくれる。</summary>
        public int Stage => (int)Step * 16 + (ForestOrb ? 1 : 0) + (StoneOrb ? 2 : 0) + (MoonKey ? 4 : 0) + (SunKey ? 8 : 0);

        public bool Knows(Guides g) => (Met & g) != 0;

        /// <returns>はじめて会った（話を聞いた）なら true</returns>
        public bool Meet(Guides g)
        {
            if (Knows(g)) return false;
            Met |= g;
            Changed?.Invoke();
            return true;
        }

        public void LoadFrom(SaveData d)
        {
            Step = (QuestStep)Mathf.Clamp(d.step, 0, (int)QuestStep.Done);
            CuteCount = Mathf.Clamp(d.cuteCount, 0, CuteGoal);
            ForestOrb = d.forestOrb;
            StoneOrb = d.stoneOrb;
            MoonKey = d.moonKey;
            SunKey = d.sunKey;
            Met = (Guides)d.met;
        }

        /// <summary>次の段階へ進める（後戻りはしない）。</summary>
        public void Advance(QuestStep to)
        {
            if (to <= Step) return;
            Step = to;
            Changed?.Invoke();
        }

        /// <returns>目標の数に達したら true</returns>
        public bool CountCute()
        {
            if (Step != QuestStep.CalmCute) return false;
            CuteCount++;
            if (CuteCount >= CuteGoal)
            {
                Advance(QuestStep.ReportElder);
                return true;
            }
            Changed?.Invoke();
            return false;
        }

        /// <returns>2 つそろったら true</returns>
        public bool ObtainOrb(bool forest)
        {
            if (forest) ForestOrb = true;
            else StoneOrb = true;
            // 報告より先にオーブを手に入れていても、報告が済むまでは話を進めない
            if (ForestOrb && StoneOrb && Step == QuestStep.Orbs)
            {
                Advance(QuestStep.Drake);
                return true;
            }
            Changed?.Invoke();
            return false;
        }

        /// <returns>2 つそろったら true</returns>
        public bool ObtainKey(bool moon)
        {
            if (moon) MoonKey = true;
            else SunKey = true;
            if (MoonKey && SunKey && Step == QuestStep.Keys)
            {
                Advance(QuestStep.King);
                return true;
            }
            Changed?.Invoke();
            return false;
        }

        // =====================================================================
        // プレイヤーに見せる 物語の指針
        // =====================================================================

        /// <summary>章の名前</summary>
        public string Chapter
        {
            get
            {
                switch (Step)
                {
                    case QuestStep.DrawSword:
                    case QuestStep.TalkElder: return "序章　はじまりの ほこら";
                    case QuestStep.CalmCute:
                    case QuestStep.ReportElder: return "第1章　もふもふ そうげんの なぞ";
                    case QuestStep.Orbs: return "第2章　ふたつの オーブ";
                    case QuestStep.Drake:
                    case QuestStep.Crystal: return "第3章　ふういんの 竜";
                    case QuestStep.Keys: return "第4章　あさの こない よる";
                    case QuestStep.King: return "最終章　とこよの おう";
                    default: return "終章　ほしかぜの 勇者";
                }
            }
        }

        /// <summary>つぎの もくてき</summary>
        public string Objective
        {
            get
            {
                switch (Step)
                {
                    case QuestStep.DrawSword: return "めのまえの 剣を ひきぬく";
                    case QuestStep.TalkElder: return "北の 村へ いき 村長に あう";
                    case QuestStep.CalmCute: return $"いたずらモンスターを なだめる {CuteCount}/{CuteGoal}";
                    case QuestStep.ReportElder: return "村長に ほうこくする";
                    case QuestStep.Orbs: return $"オーブを あつめる　森{(ForestOrb ? "○" : "－")} 岩{(StoneOrb ? "○" : "－")}";
                    case QuestStep.Drake: return "北の 竜 エンバードレイクを たおす";
                    case QuestStep.Crystal: return "さいだんの クリスタルを とる";
                    case QuestStep.Keys: return $"カギを あつめる　月{(MoonKey ? "○" : "－")} 太陽{(SunKey ? "○" : "－")}";
                    case QuestStep.King: return "夜の門を くぐり 常夜の王を たおす";
                    default: return "じゆうに ぼうけんする";
                }
            }
        }

        /// <summary>どこへ行けばいいかの ひとこと</summary>
        public string Hint
        {
            get
            {
                switch (Step)
                {
                    case QuestStep.DrawSword: return "つかを にぎって、 うえへ もちあげよう";
                    case QuestStep.TalkElder: return "みちばたの ひかる 石を たどって 北へ";
                    case QuestStep.CalmCute: return "南の わかれみちの さき。 農夫の ハンスに はなしを きこう";
                    case QuestStep.ReportElder: return "村の まんなかに いる ガルド村長の ところへ";
                    case QuestStep.Orbs:
                        return ForestOrb ? "西の 門から わすれられた遺跡へ。 学者の オルガが まっている"
                            : StoneOrb ? "東の 門から かげの森へ。 きこりの ガンツが まっている"
                            : "東の かげの森と、 西の わすれられた遺跡へ";
                    case QuestStep.Drake: return "北の とりでで 騎士の レオンに はなしを きこう";
                    case QuestStep.Crystal: return "竜の すみかの いちばん おく";
                    case QuestStep.Keys:
                        return MoonKey ? "北の わかれみちを ひだり、 太陽の神殿へ"
                            : SunKey ? "北の わかれみちを みぎ、 月の谷へ"
                            : "北の わかれみち。 みぎは 月の谷、 ひだりは 太陽の神殿";
                    case QuestStep.King: return "竜の すみかに ひらいた 夜の門へ。 みんなが まっている";
                    default: return "村の おまつりを たのしもう";
                }
            }
        }

        /// <summary>すいしょうレベル（0 なら とくに無し）</summary>
        public int AdvisedLevel
        {
            get
            {
                switch (Step)
                {
                    case QuestStep.Orbs: return 3;
                    case QuestStep.Drake: return 6;
                    case QuestStep.Keys: return 9;
                    case QuestStep.King: return 11;
                    default: return 0;
                }
            }
        }

        static readonly Goal Forest = new Goal(World.ForestCenter, "オーガの ねぐら", Place.Forest), Ruins = new Goal(World.RuinsCenter, "ゴーレムの ひろば", Place.Ruins);
        static readonly Goal MoonGoal = new Goal(World.MoonCenter, "月の谷の おく", Place.Moon), SunGoal = new Goal(World.SunCenter, "太陽の神殿", Place.Sun);

        /// <summary>いまの目的地（2 つあるときは、どちらから行ってもよい）。</summary>
        public List<Goal> Goals()
        {
            var list = new List<Goal>();
            switch (Step)
            {
                case QuestStep.DrawSword:
                    list.Add(new Goal(World.ShrineCenter, "だいざの 剣", Place.Shrine));
                    break;
                case QuestStep.TalkElder:
                case QuestStep.ReportElder:
                    list.Add(new Goal(World.ElderPos, "ガルド村長", Place.Village));
                    break;
                case QuestStep.CalmCute:
                    foreach (var f in World.CuteFields) list.Add(new Goal(f, "もふもふ そうげん", Place.Field));
                    break;
                case QuestStep.Orbs:
                    if (!ForestOrb) list.Add(Forest);
                    if (!StoneOrb) list.Add(Ruins);
                    break;
                case QuestStep.Drake:
                    list.Add(new Goal(World.LairCenter, "竜の すみか", Place.Lair));
                    break;
                case QuestStep.Crystal:
                    list.Add(new Goal(World.LairCenter + new Vector3(0f, 0f, 13f), "さいだんの クリスタル", Place.Lair));
                    break;
                case QuestStep.Keys:
                    if (!MoonKey) list.Add(MoonGoal);
                    if (!SunKey) list.Add(SunGoal);
                    break;
                case QuestStep.King:
                    list.Add(new Goal(World.GatePos, "夜の門", Place.Lair));
                    break;
            }
            return list;
        }

        /// <summary>
        /// いまいる場所から見た 次の目的地。無いときは false。
        /// 旅先で待っている人に まだ会っていなければ、とちゅうの その人のところへ 先に案内する。
        /// </summary>
        public bool TryGetTarget(Vector3 from, out Goal goal)
        {
            goal = default;
            if (from.z > World.FinalZone) return false;
            float best = float.MaxValue;
            foreach (var g in Goals())
            {
                float d = Game.FlatDistance(from, g.pos);
                if (g.place == Place.Ruins || g.place == Place.Sun) d += 14f; // まよったら 森・月から すすめる
                if (d >= best) continue;
                best = d;
                goal = g;
            }
            if (best == float.MaxValue) return false;

            if (Step == QuestStep.TalkElder) Via(from, Guides.Sera, World.SeraPos, "巫女の セラ", ref goal);
            else if (Step == QuestStep.CalmCute && goal.pos.x < 0f) Via(from, Guides.Hans, World.FarmPos, "農夫の ハンス", ref goal);
            else if (goal.place == Place.Forest) Via(from, Guides.Gantz, World.ForestCampPos, "きこりの ガンツ", ref goal);
            else if (goal.place == Place.Ruins) Via(from, Guides.Olga, World.RuinsCampPos, "学者の オルガ", ref goal);
            else if (Step == QuestStep.Drake) Via(from, Guides.Leon, World.OutpostPos, "騎士の レオン", ref goal);
            else if (goal.place == Place.Moon) Via(from, Guides.Sig, World.MoonPost, "うたびとの シグ", ref goal);
            else if (goal.place == Place.Sun) Via(from, Guides.Helio, World.SunPost, "神官の ヘリオ", ref goal);
            return true;
        }

        /// <summary>まだ会っていない案内人が 目的地の手前にいるなら、そちらを先にする。</summary>
        void Via(Vector3 from, Guides who, Vector3 at, string name, ref Goal goal)
        {
            if (Knows(who) || Game.FlatDistance(from, goal.pos) < Game.FlatDistance(at, goal.pos) - 4f) return;
            goal = new Goal(at, name, goal.place);
        }
    }

    /// <summary>目的地に立つ細い光の柱。近づくと消える。</summary>
    public class QuestBeacon : MonoBehaviour
    {
        Transform beam;

        public static void Create()
        {
            var b = new GameObject("QuestBeacon").AddComponent<QuestBeacon>();
            var go = Effects.Simple("Beam", Prims.Cylinder, MaterialLibrary.Glow(new Color(1f, 0.92f, 0.55f), 1.2f), Vector3.zero, 1f);
            go.transform.SetParent(b.transform, false);
            b.beam = go.transform;
        }

        void Update()
        {
            if (Game.Rig == null || Game.Quest == null) return;
            Vector3 head = Game.Rig.Head.position;
            bool on = Game.Quest.TryGetTarget(head, out Goal goal);
            Vector3 t = goal.pos;
            float d = on ? Game.FlatDistance(head, t) : 0f;
            on = on && d > 12f;
            if (beam.gameObject.activeSelf != on) beam.gameObject.SetActive(on);
            if (!on) return;
            float w = Mathf.Clamp(d * 0.006f, 0.12f, 0.5f) * (1f + 0.15f * Mathf.Sin(Time.time * 2f));
            beam.position = World.Ground(t.x, t.z) + Vector3.up * 26f; // 頭より上から空へ
            beam.localScale = new Vector3(w, 44f, w);
        }
    }
}
