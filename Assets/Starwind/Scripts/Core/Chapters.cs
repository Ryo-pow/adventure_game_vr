using UnityEngine;

namespace StarwindVR
{
    /// <summary>章の中の 1 つの段階。「つぎの もくてき」として表示される。</summary>
    public class Beat
    {
        public readonly System.Func<Quest, string> text; // もくてき
        public readonly string hint;                     // どこへ行けばいいかの ひとこと
        public readonly System.Func<Quest, bool> done;   // この段階が終わったか
        public readonly System.Func<Quest, Goal[]> goals; // 行き先（2 つ以上なら どれでもよい）

        public Beat(System.Func<Quest, string> text, string hint, System.Func<Quest, bool> done, System.Func<Quest, Goal[]> goals)
        {
            this.text = text;
            this.hint = hint;
            this.done = done;
            this.goals = goals;
        }

        public Beat(string text, string hint, System.Func<Quest, bool> done, params Goal[] goals)
            : this(q => text, hint, done, q => goals) { }
    }

    /// <summary>物語の 1 つの章。「1 つの場所・1 人の案内役・1 体のボス（第3章から）」で できている。</summary>
    public class Chapter
    {
        public int number;       // 1 からの番号
        public string label;     // 「第1章」など
        public string title;     // 章の名前
        public QuestStep first;  // この章の はじまり
        public int level;        // おすすめレベル（0 なら とくに無し）
        public string place;     // ぶたいになる場所
        public string guide;     // 案内役の よび名（「きこりの ガンツ」）
        public string guideName; // 案内役の 名前（NPC の DisplayName）
        public Guides who;
        public string foe;       // あいて
        public string prize;     // 章の おわりのページに出る「てに いれた もの」
        public string[] story;   // 章の はじまりのページで 語られる文
        public Beat[] beats;     // 章の中の段階
        public Vector3 guidePos, goalPos; // 案内役の場所と、その先の目的地（会わずに通りすぎたかを しらべる）

        public string FullName => $"{label}　{title}";
    }

    /// <summary>
    /// 物語の章立て。章の名前・語り・段階・行き先・おすすめレベルは、すべてここで決まる。
    ///  章の はじまり → 案内役に会う → ボスを しずめる → 宝を手に入れる → 案内役に しらせる → 章の おわり
    /// セリフは Story.cs / StoryTalk.cs、章の切りかわりは ChapterFlow.cs、章のページは StoryBook.cs。
    /// </summary>
    public static class Chapters
    {
        static Goal At(Vector3 pos, string name, Place place) => new Goal(pos, name, place);

        /// <summary>ボスが落とした宝を ひろう段階</summary>
        static Beat Prize(string text, string hint, QuestStep boss, string name, Place place) =>
            new Beat(q => text, hint, q => q.Step > boss, q => new[] { At(q.PrizePos, name, place) });

        public static readonly Chapter[] All =
        {
            new Chapter
            {
                number = 1, label = "第1章", title = "はじまりの 剣", first = QuestStep.DrawSword,
                place = "いのりの ほこら", guide = "巫女の セラ", guideName = "セラ", who = Guides.Sera, foe = "―", prize = "ほこらの 剣 と きのたて",
                guidePos = World.SeraPos, goalPos = World.ElderPos,
                story = new[] { "星の風が ふく、 ちいさな せかい。", "村を まもる 星のクリスタルが 竜に うばわれ、", "せかいの ひかりは きえようと していた。" },
                beats = new[]
                {
                    new Beat("めのまえの 剣を ひきぬく", "つかを にぎって、 うえへ もちあげよう", q => q.HasSword, At(World.ShrineCenter, "だいざの 剣", Place.Shrine)),
                    new Beat("巫女の セラに はなしを きく", "ほこらの でぐちに いる。 頭の うえの 「！」が めじるし", q => q.Knows(Guides.Sera) || q.PassedGuide, At(World.SeraPos, "巫女の セラ", Place.Shrine)),
                    new Beat("北の 村へ いき 村長に あう", "みちばたの ひかる 石を たどって 北へ", q => q.Step > QuestStep.TalkElder, At(World.ElderPos, "ガルド村長", Place.Village)),
                },
            },
            new Chapter
            {
                number = 2, label = "第2章", title = "もふもふ そうげんの なぞ", first = QuestStep.CalmCute,
                place = "南の もふもふ そうげん", guide = "農夫の ハンス", guideName = "ハンス", who = Guides.Hans, foe = "いたずらモンスター", prize = "50ゴールド と やくそう 2こ",
                guidePos = World.FarmPos, goalPos = World.CuteFields[0],
                story = new[] { "クリスタルの ひかりを うしなった そうげんで、", "おとなしい いきものたちが あばれはじめた。", "はたけを あらされた 農夫が、 たすけを まっている。" },
                beats = new[]
                {
                    new Beat("農夫の ハンスに はなしを きく", "南の 門を でて わかれみちを みぎ。 あらされた はたけに いる", q => q.Knows(Guides.Hans) || q.CuteCount > 0 || q.PassedGuide, At(World.FarmPos, "農夫の ハンス", Place.Field)),
                    new Beat(q => $"いたずらモンスターを なだめる {q.CuteCount}/{Quest.CuteGoal}", "はたけの おくの 巣あなと、 りんごの おかに いる", q => q.Step > QuestStep.CalmCute,
                        q => new[] { At(World.CuteFields[0], "もふもふ そうげん", Place.Field), At(World.CuteFields[1], "もふもふ そうげん", Place.Field) }),
                    new Beat("村長に ほうこくする", "村の まんなかに いる ガルド村長の ところへ", q => q.Step > QuestStep.ReportElder, At(World.ElderPos, "ガルド村長", Place.Village)),
                },
            },
            new Chapter
            {
                number = 3, label = "第3章", title = "かげの森の きょじん", first = QuestStep.Ogre, level = 3,
                place = "東の かげの森", guide = "きこりの ガンツ", guideName = "ガンツ", who = Guides.Gantz, foe = "ヒトツメオーガ", prize = "森のオーブ と やくそう 2こ",
                guidePos = World.ForestCampPos, goalPos = World.ForestCenter,
                story = new[] { "そうげんに しずけさが もどった、 その よる。", "東の 森に、 おおきな 足おとが ひびきわたった。", "森の ぬしが、 オーブの ちからに くるわされたのだ。" },
                beats = new[]
                {
                    new Beat("きこりの ガンツに はなしを きく", "東の 門を でて まっすぐ。 森の てまえの キャンプに いる", q => q.Knows(Guides.Gantz) || q.PassedGuide, At(World.ForestCampPos, "きこりの ガンツ", Place.Forest)),
                    new Beat("ヒトツメオーガを しずめる", "おおきな 足あとを たどって、 森の おくへ", q => q.BossDown, At(World.ForestCenter, "オーガの ねぐら", Place.Forest)),
                    Prize("森のオーブを てに とる", "オーガの いた ばしょで ひかっている", QuestStep.Ogre, "森のオーブ", Place.Forest),
                    new Beat("ガンツに しらせる", "森の てまえの キャンプへ もどろう", q => q.Step > QuestStep.ReportGantz, At(World.ForestCampPos, "きこりの ガンツ", Place.Forest)),
                },
            },
            new Chapter
            {
                number = 4, label = "第4章", title = "めざめた 石の ばんにん", first = QuestStep.Golem, level = 4,
                place = "西の わすれられた遺跡", guide = "学者の オルガ", guideName = "オルガ", who = Guides.Olga, foe = "いわゴーレム", prize = "岩のオーブ と 60ゴールド",
                guidePos = World.RuinsCampPos, goalPos = World.RuinsCenter,
                story = new[] { "森のオーブが ひかりを とりもどした とき、", "西の 遺跡で、 ひとつの 石像が 目を ひらいた。", "千年まえの めいれいを、 まだ わすれずに。" },
                beats = new[]
                {
                    new Beat("学者の オルガに はなしを きく", "西の 門を でて まっすぐ。 遺跡の てまえの キャンプに いる", q => q.Knows(Guides.Olga) || q.PassedGuide, At(World.RuinsCampPos, "学者の オルガ", Place.Ruins)),
                    new Beat("いわゴーレムを しずめる", "アーチを くぐって、 遺跡の ひろばへ", q => q.BossDown, At(World.RuinsCenter, "ゴーレムの ひろば", Place.Ruins)),
                    Prize("岩のオーブを てに とる", "ゴーレムの いた ばしょで ひかっている", QuestStep.Golem, "岩のオーブ", Place.Ruins),
                    new Beat("オルガに しらせる", "遺跡の てまえの キャンプへ もどろう", q => q.Step > QuestStep.ReportOlga, At(World.RuinsCampPos, "学者の オルガ", Place.Ruins)),
                },
            },
            new Chapter
            {
                number = 5, label = "第5章", title = "ふういんの 竜", first = QuestStep.Drake, level = 6,
                place = "北の 竜の すみか", guide = "騎士の レオン", guideName = "レオン", who = Guides.Leon, foe = "エンバードレイク", prize = "（クリスタルは うばわれた…）",
                guidePos = World.OutpostPos, goalPos = World.LairCenter,
                story = new[] { "ふたつの オーブが そろい、 北の けっかいは きえた。", "うばわれた クリスタルの まえで、", "ほのおの 竜 エンバードレイクが まっている。" },
                beats = new[]
                {
                    new Beat("騎士の レオンに はなしを きく", "北の 門を でて まっすぐ。 みちの とちゅうの とりでに いる", q => q.Knows(Guides.Leon) || q.PassedGuide, At(World.OutpostPos, "騎士の レオン", Place.Outpost)),
                    new Beat("竜 エンバードレイクを たおす", "とりでから さらに 北。 けっかいの きえた 竜の すみかへ", q => q.Step > QuestStep.Drake, At(World.LairCenter, "竜の すみか", Place.Lair)),
                    new Beat("さいだんの クリスタルを とる", "竜の すみかの いちばん おく", q => q.Step > QuestStep.Crystal, At(World.LairCenter + new Vector3(0f, 0f, 13f), "さいだんの クリスタル", Place.Lair)),
                },
            },
            new Chapter
            {
                number = 6, label = "第6章", title = "きえた うたびと", first = QuestStep.Spider, level = 9,
                place = "北東の 月の谷", guide = "うたびとの シグ", guideName = "シグ", who = Guides.Sig, foe = "よるぐもの女王", prize = "月のカギ",
                guidePos = World.MoonPost, goalPos = World.MoonCenter,
                story = new[] { "竜は たおれた。 けれど、 あさは こなかった。", "常夜の王 ノクターンが、 せかいを よるで つつんだのだ。", "その よる、 月の谷へ むかった うたびとが きえた。" },
                beats = new[]
                {
                    new Beat("うたびとの シグを さがす", "北の わかれみちを みぎへ。 月の谷の いりぐちで こえが する", q => q.Knows(Guides.Sig) || q.PassedGuide, At(World.MoonPost, "うたびとの シグ", Place.Moon)),
                    new Beat("よるぐもの女王を たおす", "月の谷の おく。 くもの糸の ひろばに いる", q => q.BossDown, At(World.MoonCenter, "月の谷の おく", Place.Moon)),
                    Prize("月のカギを てに とる", "女王の いた ばしょで ひかっている", QuestStep.Spider, "月のカギ", Place.Moon),
                    new Beat("シグの ぶじを たしかめる", "月の谷の いりぐちへ もどろう", q => q.Step > QuestStep.ReportSig, At(World.MoonPost, "うたびとの シグ", Place.Moon)),
                },
            },
            new Chapter
            {
                number = 7, label = "第7章", title = "うばわれた 太陽", first = QuestStep.Sorcerer, level = 10,
                place = "北西の 太陽の神殿", guide = "神官の ヘリオ", guideName = "ヘリオ", who = Guides.Helio, foe = "まどうしゼルグ", prize = "太陽のカギ と 星風の剣",
                guidePos = World.SunPost, goalPos = World.SunCenter,
                story = new[] { "月のカギの ひかりが、 くらやみを てらしだす。", "太陽の神殿に ひそんでいたのは、", "王に つかえる まどうし、 ゼルグだった。" },
                beats = new[]
                {
                    new Beat("神官の ヘリオに はなしを きく", "北の わかれみちを ひだりへ。 太陽の神殿の てまえに いる", q => q.Knows(Guides.Helio) || q.PassedGuide, At(World.SunPost, "神官の ヘリオ", Place.Sun)),
                    new Beat("まどうしゼルグを たおす", "かがりびの きえた 神殿の ひろばへ", q => q.BossDown, At(World.SunCenter, "太陽の神殿", Place.Sun)),
                    Prize("太陽のカギを てに とる", "ゼルグの いた ばしょで ひかっている", QuestStep.Sorcerer, "太陽のカギ", Place.Sun),
                    new Beat("ヘリオに しらせる", "神殿の てまえの、 たきびの ところへ もどろう", q => q.Step > QuestStep.ReportHelio, At(World.SunPost, "神官の ヘリオ", Place.Sun)),
                },
            },
            new Chapter
            {
                number = 8, label = "最終章", title = "とこよの おう", first = QuestStep.King, level = 11,
                place = "夜の門と 星のはざま", guide = "旅の なかまたち", guideName = "", who = Guides.None, foe = "常夜の王 ノクターン", prize = "せかいの あさ",
                story = new[] { "月と 太陽が かさなり、 夜の門が ひらいた。", "その さきで、 あさを うばった 王が まっている。", "でも、 あなたは もう ひとりでは ない。" },
                beats = new[]
                {
                    new Beat("夜の門を くぐる", "竜の すみかに ひらいた 門へ。 みんなが まっている", q => q.FinalForm >= 1, At(World.GatePos, "夜の門", Place.Lair)),
                    new Beat("常夜の王 ノクターンを たおす", "おおきな やみの星は、 剣で うちかえそう", q => q.FinalForm >= 2),
                    new Beat("ノクターン・ゼロを たおす", "とまらずに うごいて、 やみの星を うちかえそう", q => q.Step > QuestStep.King),
                },
            },
            new Chapter
            {
                number = 9, label = "エピローグ", title = "ほしかぜの 勇者", first = QuestStep.Done,
                place = "ほしかぜの村", guide = "", guideName = "", foe = "―", prize = "",
                story = new[] { "よるは あけ、 星の風が かえってきた。", "これは、 ひとりの 勇者の 物語。", "―― そして、 あなたの 物語。" },
                beats = new[] { new Beat("じゆうに ぼうけんする", "村の おまつりを たのしもう", q => false) },
            },
        };

        /// <summary>たたかいのある章の数（第1章～最終章）</summary>
        public static int Count => All.Length - 1;

        public static Chapter Get(int number) => All[Mathf.Clamp(number, 1, All.Length) - 1];

        /// <summary>その場面が入っている章</summary>
        public static Chapter Of(QuestStep step)
        {
            for (int i = All.Length - 1; i > 0; i--)
                if (step >= All[i].first) return All[i];
            return All[0];
        }

        public static Chapter After(Chapter c) => Get(c.number + 1);
    }
}
