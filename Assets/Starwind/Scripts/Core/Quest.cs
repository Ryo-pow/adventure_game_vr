using UnityEngine;

namespace StarwindVR
{
    /// <summary>物語の進みぐあい。上から順に進む（章の区切りは Chapters.cs）。</summary>
    public enum QuestStep
    {
        // 第1章　はじまりの 剣
        DrawSword,   // ほこらで 剣をぬく
        TalkElder,   // 村長に あう（盾をもらう）
        // 第2章　もふもふ そうげんの なぞ
        CalmCute,    // いたずらモンスターを なだめる
        ReportElder, // 村長に ほうこく
        // 第3章　かげの森の きょじん
        Ogre,        // オーガを しずめて 森のオーブを とりもどす
        ReportGantz, // ガンツに しらせる
        // 第4章　めざめた 石の ばんにん
        Golem,       // ゴーレムを しずめて 岩のオーブを とりもどす
        ReportOlga,  // オルガに しらせる
        // 第5章　ふういんの 竜
        Drake,       // 竜を たおす
        Crystal,     // クリスタルを とる（世界が夜になる）
        // 第6章　きえた うたびと
        Spider,      // よるぐもの女王を たおして 月のカギを とる
        ReportSig,   // シグの ぶじを たしかめる
        // 第7章　うばわれた 太陽
        Sorcerer,    // ゼルグを たおして 太陽のカギを とる
        ReportHelio, // ヘリオに しらせる（星風の剣）
        // 最終章　とこよの おう
        King,        // 夜の門の先で ラスボスと たたかう
        // エピローグ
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

    /// <summary>章の おわりのページに見せる記録</summary>
    public struct ChapterRecord
    {
        public int startLevel; // 章を はじめたときの レベル
        public int beaten;     // あいてを した モンスターの数
        public float seconds;  // かかった時間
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
        public Guides Met { get; private set; }
        /// <summary>いちばん先まで進んだ章の番号（ここまでの章は、いつでも やりなおせる）</summary>
        public int Opened { get; private set; } = 1;
        /// <summary>この章の記録</summary>
        public ChapterRecord Record;

        // --- ここから下は 記録に のこさない、その場だけの状態 ---

        /// <summary>この章のボスを たおして、落とした宝を まだ ひろっていない</summary>
        public bool BossDown { get; private set; }
        /// <summary>ボスが 宝を落とした場所</summary>
        public Vector3 PrizePos { get; private set; }
        /// <summary>案内役に会わずに 先へ進んだ（その段階は とばす）</summary>
        public bool PassedGuide { get; private set; }
        /// <summary>最後の戦い：0 まだ門の外 ／ 1 常夜の王 ／ 2 ノクターン・ゼロ</summary>
        public int FinalForm { get; private set; }
        bool shieldTaken;

        public event System.Action Changed;

        public Chapter Chapter => Chapters.Of(Step);
        public bool HasSword => Step > QuestStep.DrawSword;
        public bool HasShield => Step > QuestStep.TalkElder || shieldTaken;
        public bool ForestOrb => Step > QuestStep.Ogre;
        public bool StoneOrb => Step > QuestStep.Golem;
        public bool MoonKey => Step > QuestStep.Spider;
        public bool SunKey => Step > QuestStep.Sorcerer;
        /// <summary>北の結界が開いているか</summary>
        public bool LairOpen => Step >= QuestStep.Drake;
        public bool BossDefeated => Step >= QuestStep.Crystal;
        public bool Finished => Step == QuestStep.Done;
        /// <summary>常夜の王が 空をおおっている間</summary>
        public bool Night => Step >= QuestStep.Spider && Step <= QuestStep.King;
        /// <summary>宝を手に入れて、案内役に しらせに行くところ</summary>
        public bool Reporting => Step == QuestStep.ReportGantz || Step == QuestStep.ReportOlga || Step == QuestStep.ReportSig || Step == QuestStep.ReportHelio;
        /// <summary>物語の場面番号。変わると、村人たちが 新しい話をしてくれる。</summary>
        public int Stage => (int)Step;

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
            Met = (Guides)d.met;
            Opened = Mathf.Clamp(Mathf.Max(d.opened, Chapter.number), 1, Chapters.All.Length);
            Record = new ChapterRecord { startLevel = Mathf.Max(1, d.startLevel), beaten = Mathf.Max(0, d.beaten), seconds = Mathf.Max(0f, d.seconds) };
            ClearMoment();
            Changed?.Invoke();
        }

        void ClearMoment()
        {
            BossDown = false;
            PassedGuide = false;
            shieldTaken = false;
            FinalForm = 0;
        }

        /// <summary>次の段階へ進める（後戻りはしない）。</summary>
        public void Advance(QuestStep to)
        {
            if (to <= Step) return;
            bool chapter = Chapters.Of(to) != Chapter;
            Step = to;
            BossDown = false;
            if (chapter)
            {
                ClearMoment();
                Opened = Mathf.Max(Opened, Chapter.number);
            }
            Changed?.Invoke();
        }

        /// <summary>章の いちばん はじめに もどる（章えらび・はじめから）。</summary>
        public void JumpTo(Chapter c)
        {
            Step = c.first;
            CuteCount = 0;
            foreach (var x in Chapters.All)
                if (x.number >= c.number) Met &= ~x.who; // 案内役の はなしを もういちど 聞けるように
            ClearMoment();
            Opened = Mathf.Max(Opened, c.number);
            Changed?.Invoke();
        }

        /// <summary>章を はじめたばかりで、まだ何もしていないか</summary>
        public bool AtChapterStart => Step == Chapter.first && !Finished && !Knows(Chapter.who) && (Step != QuestStep.CalmCute || CuteCount == 0);

        public void TakeShield()
        {
            shieldTaken = true;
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

        /// <summary>章のボスが 宝を落とした。</summary>
        public void BossFell(Vector3 prize)
        {
            PrizePos = prize;
            BossDown = true;
            Changed?.Invoke();
        }

        /// <summary>最後の戦いの いまの相手（0 なら 戦っていない）</summary>
        public void SetFinalForm(int form)
        {
            if (FinalForm == form) return;
            FinalForm = form;
            Changed?.Invoke();
        }

        /// <summary>案内役に会わないまま、その先の目的地へ ずっと近づいたら、その段階を とばす。</summary>
        public void NoticePassing(Vector3 p)
        {
            var c = Chapter;
            if (PassedGuide || c.who == Guides.None || !HasSword || Knows(c.who)) return;
            if (Game.FlatDistance(p, c.goalPos) > Game.FlatDistance(c.guidePos, c.goalPos) - 4f) return;
            PassedGuide = true;
            Changed?.Invoke();
        }

        // =====================================================================
        // プレイヤーに見せる 物語の指針
        // =====================================================================

        /// <summary>章の中の いまの段階（0 から）。さきの段階が終わっていれば、手前は とばしたことにする。</summary>
        public int BeatIndex
        {
            get
            {
                var b = Chapter.beats;
                for (int i = b.Length - 1; i >= 0; i--)
                    if (b[i].done(this)) return Mathf.Min(i + 1, b.Length - 1);
                return 0;
            }
        }

        public Beat Beat => Chapter.beats[BeatIndex];
        /// <summary>章と段階の番号。変わったら、つぎの もくてきを 知らせる。</summary>
        public int BeatKey => Chapter.number * 10 + BeatIndex;
        /// <summary>「2/4」のような、章の中の進みぐあい（エピローグでは空）</summary>
        public string Progress => Finished ? "" : $"{BeatIndex + 1}/{Chapter.beats.Length}";

        /// <summary>つぎの もくてき</summary>
        public string Objective => Beat.text(this);

        /// <summary>どこへ行けばいいかの ひとこと</summary>
        public string Hint => Beat.hint;

        /// <summary>すいしょうレベル（0 なら とくに無し）</summary>
        public int AdvisedLevel => Chapter.level;

        /// <summary>いまの目的地（2 つあるときは、どちらから行ってもよい）。</summary>
        public Goal[] Goals() => Beat.goals(this);

        /// <summary>いまいる場所から見た 次の目的地。無いときは false。</summary>
        public bool TryGetTarget(Vector3 from, out Goal goal)
        {
            goal = default;
            if (from.z > World.FinalZone) return false;
            float best = float.MaxValue;
            foreach (var g in Goals())
            {
                float d = Game.FlatDistance(from, g.pos);
                if (d >= best) continue;
                best = d;
                goal = g;
            }
            return best < float.MaxValue;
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
