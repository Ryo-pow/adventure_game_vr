using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 目の上のほうに しばらく出る お知らせ。
    ///  ・章の中の段階が進んだとき：章の名前と「つぎの もくてき」、行き先のひとこと
    ///  ・新しい場所に入ったとき：場所の名前と、そこが どんなところか
    /// 会話やタイトル表示の間は待って、終わってから出す。
    /// </summary>
    public class QuestToast : MonoBehaviour
    {
        struct Card
        {
            public string small, main, sub;
            public Color color;
            public float seconds;
            public bool quest;
            public Area area;
        }

        class Area
        {
            public Vector3 center;
            public float radius;
            public Place place;
            public string name;
            public System.Func<Quest, string> state;
            public int level;                    // すいしょうレベル（0 なら出さない）
            public System.Func<Quest, bool> danger; // まだ 危険か
            public float again;
        }

        readonly List<Card> queue = new List<Card>();
        readonly List<Area> areas = new List<Area>();
        CanvasGroup group;
        GameObject panel;
        Text small, main, sub;
        Image bar;
        float t, life, nextArea;
        int beat;
        Area current;
        bool ready, showQuest;
        Vector3 local;

        /// <summary>もくてきの お知らせが出ているか（その間は「はなす」の案内を重ねない）</summary>
        public bool ShowingQuest => panel.activeSelf && showQuest;

        public static QuestToast Create()
        {
            var c = UIFactory.WorldCanvas("QuestToast", new Vector2(1000, 270), 0.00135f);
            var q = c.gameObject.AddComponent<QuestToast>();
            q.group = c.gameObject.AddComponent<CanvasGroup>();
            var inner = UIFactory.Window(c.transform, Vector2.zero, Vector2.one);
            q.panel = inner.parent.gameObject;
            q.bar = UIFactory.Image(inner, Color.white, Vector2.zero, new Vector2(0f, 1f), Vector2.zero, new Vector2(12f, 0f));
            q.small = UIFactory.Text(inner, "", 34, new Color(1f, 0.88f, 0.5f), TextAnchor.MiddleCenter, new Vector2(0f, 0.7f), Vector2.one, new Vector2(20f, 0f), new Vector2(-20f, -8f));
            q.main = UIFactory.Text(inner, "", 52, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 0.32f), new Vector2(1f, 0.72f), new Vector2(20f, 0f), new Vector2(-20f, 0f));
            q.main.fontStyle = FontStyle.Bold;
            q.sub = UIFactory.Text(inner, "", 34, new Color(0.86f, 0.9f, 1f), TextAnchor.MiddleCenter, Vector2.zero, new Vector2(1f, 0.34f), new Vector2(20f, 8f), new Vector2(-20f, 0f));
            q.panel.SetActive(false);
            q.beat = Game.Quest.BeatKey;
            q.SetupAreas();
            Game.Quest.Changed += q.OnQuest;
            return q;
        }

        void OnDestroy()
        {
            if (Game.Quest != null) Game.Quest.Changed -= OnQuest;
        }

        /// <summary>章が始まって 動けるようになってから、お知らせを始める。</summary>
        public void Begin(bool announce)
        {
            ready = true;
            nextArea = Time.time + 1f;
            beat = Game.Quest.BeatKey;
            if (announce) Announce();
        }

        void OnQuest()
        {
            if (Game.Quest.BeatKey == beat) return;
            beat = Game.Quest.BeatKey;
            Announce();
        }

        /// <summary>いまの章と、その中の いまの段階を 知らせる。</summary>
        void Announce()
        {
            var q = Game.Quest;
            queue.RemoveAll(c => c.quest); // 古い もくてきは もう出さない
            queue.Insert(0, new Card { small = q.Chapter.FullName + (q.Finished ? "" : $"　（{q.Progress}）"), main = q.Objective, sub = q.Hint, color = ModelFactory.H("FFD23E"), seconds = 7f, quest = true });
        }

        // =====================================================================
        // 場所の名前
        // =====================================================================

        void SetupAreas()
        {
            void Add(Vector3 c, float r, Place place, string name, System.Func<Quest, string> state, int level = 0, System.Func<Quest, bool> danger = null) =>
                areas.Add(new Area { center = c, radius = r, place = place, name = name, state = state, level = level, danger = danger, again = -1f });

            // せまい場所を先に
            Add(World.FarmPos + new Vector3(-6f, 0f, 0f), 10f, Place.Field, "ハンスの はたけ", q => q.Step < QuestStep.Ogre ? "いたずらモンスターに あらされている" : "やさいが みのっている");
            Add(World.OrchardPos, 9f, Place.Field, "りんごの おか", q => q.Step < QuestStep.Ogre ? "いたずらモンスターが あつまっている" : "あまい かおりの する おか");
            Add(World.ForestCampPos, 7f, Place.Village, "きこりの キャンプ", q => "モンスターの こない ばしょ。 たきびで やすめる");
            Add(World.RuinsCampPos, 7f, Place.Village, "学者の キャンプ", q => "モンスターの こない ばしょ。 たきびで やすめる");
            Add(World.OutpostPos, 7f, Place.Village, "北の とりで", q => "竜を 見はる 騎士の とりで。 たきびで やすめる");
            Add(World.ForestCenter, 18f, Place.Forest, "かげの森の おく", q => q.Step < QuestStep.Ogre ? "森の ぬしが すむという ひろば" : q.Step == QuestStep.Ogre ? "ヒトツメオーガの なわばり" : "しずけさが もどった 森", Chapters.Get(3).level, q => q.Step == QuestStep.Ogre);
            Add(World.RuinsCenter, 18f, Place.Ruins, "わすれられた遺跡", q => q.Step < QuestStep.Golem ? "石像の ねむる 千年まえの みやこ" : q.Step == QuestStep.Golem ? "うごきだした いわゴーレムの ひろば" : "また ねむりに ついた みやこ", Chapters.Get(4).level, q => q.Step == QuestStep.Golem);
            Add(World.MoonCenter, 19f, Place.Moon, "月の谷", q => q.Step == QuestStep.Spider ? "よるぐもの女王の 巣" : "月の石が しずかに ひかる 谷", Chapters.Get(6).level, q => q.Step == QuestStep.Spider);
            Add(World.SunCenter, 19f, Place.Sun, "太陽の神殿", q => q.Step == QuestStep.Sorcerer ? "まどうしゼルグに のっとられた 神殿" : q.Night && !q.SunKey ? "かがりびが きえて、 なにも みえない……" : "おおきな 日時計の 神殿", Chapters.Get(7).level, q => q.Step == QuestStep.Sorcerer);
            Add(World.LairCenter, 25f, Place.Lair, "竜の すみか", q => !q.LairOpen ? "むらさきの けっかいに とざされている" : q.Step == QuestStep.Drake ? "エンバードレイクが まちうける" : q.Step == QuestStep.King ? "夜の門が ひらいている" : "竜の いなくなった しずかな ばしょ", Chapters.Get(5).level, q => q.Step == QuestStep.Drake);
            Add(new Vector3(44f, 0f, -6f), 9f, Place.None, "ゴブリンの かくれが", q => "村から ぬすまれた 荷物が つまれている", 2, q => true);
            Add(new Vector3(-42f, 0f, -7f), 9f, Place.None, "ゴブリンの かくれが", q => "村から ぬすまれた 荷物が つまれている", 2, q => true);
            Add(new Vector3(-70f, 0f, -20f), 11f, Place.None, "ふるい 戦場", q => "ほねの 剣士が いまも さまよう", 4, q => true);
            Add(new Vector3(-66f, 0f, 30f), 10f, Place.None, "ふるい 戦場", q => "ほねの 剣士が いまも さまよう", 4, q => true);
            Add(World.ShrineCenter, 9f, Place.Shrine, "いのりの ほこら", q => "むかしの 勇者の 剣が ねむっていた ばしょ");
            Add(Vector3.zero, World.VillageRadius, Place.Village, "ほしかぜの村", q => q.Finished ? "星の風が かえってきた 村" : q.Night ? "あさを まちつづける 村" : "星のクリスタルを うばわれた 村");
        }

        void CheckArea()
        {
            if (!ready || Time.time < nextArea || Game.Rig == null) return;
            nextArea = Time.time + 0.4f;
            Vector3 p = Game.Rig.Head.position;
            Area at = null;
            if (p.z < World.FinalZone)
                foreach (var a in areas)
                    if (Game.FlatDistance(p, a.center) < a.radius)
                    {
                        at = a;
                        break;
                    }
            if (at == current) return;
            current = at;
            if (at == null || Time.time < at.again) return;
            at.again = Time.time + 120f;
            var q = Game.Quest;
            bool danger = at.danger != null && at.danger(q);
            queue.RemoveAll(c => !c.quest);
            queue.Add(new Card
            {
                small = danger && at.level > 0 ? $"きけんな ばしょ　すいしょう レベル{at.level}" : "",
                main = at.name,
                sub = at.state(q),
                color = ModelFactory.PlaceColor(at.place),
                seconds = 4.5f,
                area = at,
            });
        }

        // =====================================================================
        // 表示
        // =====================================================================

        void LateUpdate()
        {
            CheckArea();
            var rig = Game.Rig;
            if (rig == null) return;
            if (!panel.activeSelf)
            {
                if (!ready || queue.Count == 0 || Game.Msg.InDialogue || Game.Manager.Busy || Game.Manager.PlayerDown || TitleCard.Active) return;
                bool fighting = Enemy.NearestFoe(rig.Head.position, 18f) != null;
                if (!queue[0].quest && (fighting || queue[0].area != current)) // 戦いのとちゅうや、もう 通りすぎた場所
                {
                    queue[0].area.again = -1f;
                    queue.RemoveAt(0);
                    return;
                }
                if (!queue[0].quest && InteractPrompt.Visible) return; // 場所の名前は、人や物の案内と重ねない
                Show(queue[0]);
                queue.RemoveAt(0);
                Follow(1f);
            }
            t += Time.deltaTime;
            if (!showQuest && (InteractPrompt.Visible || Enemy.NearestFoe(rig.Head.position, 18f) != null)) life = Mathf.Min(life, t + 0.5f);
            if (t >= life || Game.Msg.InDialogue)
            {
                panel.SetActive(false);
                return;
            }
            group.alpha = Mathf.Clamp01(Mathf.Min(t / 0.4f, (life - t) / 0.6f));
            Follow(1f - Mathf.Exp(-2.5f * Time.deltaTime));
        }

        void Show(Card c)
        {
            small.text = c.small;
            main.text = c.main;
            sub.text = c.sub;
            main.color = Color.Lerp(c.color, Color.white, c.quest ? 1f : 0.45f);
            bar.color = c.color;
            t = 0f;
            life = c.seconds;
            showQuest = c.quest;
            panel.SetActive(true);
            if (c.quest) Game.Audio.Play("quest");
        }

        void Follow(float k)
        {
            var head = Game.Rig.Head;
            Vector3 fwd = Game.Flat(head.forward);
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            Vector3 target = head.position + fwd.normalized * 2.3f + Vector3.up * 0.5f;
            transform.position = UIFactory.Follow(ref local, target, k);
            UIFactory.Billboard(transform, head);
        }
    }
}
