using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 物語のセリフ（章の はじまりと おわり・村の人たち・お店・最後の戦い）。シナリオを変えたいときはここを編集する。
    /// 主人公は「あなた」自身なので、セリフを勝手にしゃべらせない。村人たちが あなたに 話しかける形で書いている。
    /// 旅先の人たち・ミル・石碑などのセリフは StoryTalk.cs、章の名前と段階は Chapters.cs。
    /// </summary>
    public static partial class Story
    {
        static MessageWindow M => Game.Msg;
        static Quest Q => Game.Quest;
        /// <summary>いまの章の番号（最終章は 8、エピローグは 9）</summary>
        static int Ch => Q.Chapter.number;

        static IEnumerator SayAll(params string[] lines)
        {
            foreach (var l in lines) yield return M.Say(l);
        }

        // =====================================================================
        // 章の はじまり（章のページのあと、明るくなって すぐの会話）
        // =====================================================================

        public static IEnumerator Opening(Chapter c)
        {
            switch (c.number)
            {
                case 1:
                    yield return Prologue();
                    yield break;
                case 2:
                    yield return M.Say("ガルド村長「さて、 まずは うでならしじゃ。 南の そうげんで いたずらモンスターが あばれて、 農夫の ハンスが こまっておる。」");
                    yield return M.Say($"「なあに、 こわがることはない。 もともとは きの いい やつらじゃ。 {Quest.CuteGoal}ひき なだめて やってくれんか。」");
                    yield return M.Say("「南の 門を でて、 わかれみちを みぎへ いけば ハンスの はたけじゃ。 東と 西の 門は、 あぶないので いまは しめてある。」");
                    yield return M.Say("「それから、 そこの 『かがみの ほこら』の まえに たってみい。 りっぱな すがたじゃぞ。」");
                    yield return Tutorial();
                    break;
                case 3:
                    yield return SayAll("ガルド村長「勇者よ、 たいへんじゃ！ ゆうべ、 東の かげの森に ヒトツメの きょじんが でたそうじゃ！」",
                        "「森の ぬしの オーガじゃ。 むかしの 勇者が のこした 『森のオーブ』に ふれて、 くるってしまったらしい。」",
                        "「じつは、 竜のすみかは けっかいで まもられておる。 とくには 『森のオーブ』と 『岩のオーブ』が いるのじゃ。 まずは 森じゃな。」",
                        "「東の 門を あけさせた。 森の てまえに、 きこりの ガンツが キャンプを はっておる。 はなしを きくのじゃ。」",
                        "「とおくへ いくほど、 モンスターは おそろしくなる。 かならず いきて かえってくるのじゃぞ。」");
                    break;
                case 4:
                    yield return SayAll("ガルド村長「みごとじゃ！ 森のオーブが もどって、 森の いかりも しずまった。」",
                        "「ところが きのうの じひびき……。 西の 遺跡で、 石の ばんにん ゴーレムが うごきだしたのじゃ。」",
                        "「その ゴーレムが まもっておるのが、 もうひとつの 『岩のオーブ』。 西の 門も あけさせた。 まっすぐ いって、 学者の オルガを たずねるのじゃ。」",
                        "「なんでも、 岩を なげてくる そうじゃ。 たてを わすれるでないぞ。」");
                    break;
                case 5:
                    yield return SayAll("ガルド村長「ふたつの オーブが かがやいておる……！ みよ、 北の けっかいが きえたぞ！」",
                        "「いよいよ 竜との たたかいじゃ。 北の 門を でて まっすぐ。 とちゅうの とりでで、 騎士の レオンに 竜の はなしを きくのじゃ。」",
                        "「どうぐやの トムが、 ぎんのつるぎを しいれたそうじゃ。 やくそうも わすれるでないぞ。」");
                    break;
                case 6:
                    yield return SayAll("ガルド村長「おお、 ぶじじゃったか！ …… じゃが、 そらを みてくれ。 ひるだというのに、 太陽が でてこんのじゃ。」",
                        "星の声「……きこえますか、 勇者よ。 ノクターンは 『星のはざま』に います。 そこへの 門を ひらくには、 月と 太陽、 ふたつの カギが いります。」",
                        "「まずは 月のカギ。 北東の 月の谷へ むかってください。 おそろしい ばんにんが、 カギを まもっています。」",
                        "ガルド村長「月の谷じゃと！？ …… うたびとの シグが、 うたの たねを さがしに いったきり もどらんのじゃ。 どうか さがして やってくれ。」",
                        "「北の わかれみちを みぎじゃ。 やくそうを たっぷり もって いくのじゃぞ。」");
                    break;
                case 7:
                    yield return SayAll("シグ「ただいま、 みんな！ 勇者さんが たすけて くれたんだ！」",
                        "ガルド村長「シグ！ よくぞ もどった！ …… そして 勇者よ、 それが 月のカギじゃな。」",
                        "星の声「月のカギの ひかりが、 太陽の神殿に ひそむ かげを てらしだしました。 まどうしゼルグ。 太陽のカギを うばった、 王の しもべです。」",
                        "ガルド村長「北の わかれみちを、 こんどは ひだりじゃ。 神殿の てまえで、 神官の ヘリオが まっておる。」",
                        "「あと ひとつ。 あと ひとつで、 王の もとへ とどくぞ！」");
                    break;
                case 8:
                    yield return SayAll("ガルド村長「その 剣の かがやき……！ でんせつの 『星風の剣』じゃ！」",
                        "「夜の門は、 竜のすみかに ひらいた。 ガンツも、 オルガも、 レオンも…… みんな さきに いって、 おぬしを まっておる。」",
                        "リナ「勇者さま、 あさに なったら いっしょに あそぼうね。 やくそくだよ！」",
                        "ガルド村長「さあ、 いくのじゃ。 この せかいの あさを、 とりもどしてくれ！」");
                    break;
            }
            Game.World.MarkHeard("ガルド村長");
        }

        // =====================================================================
        // 第1章　はじまりの 剣
        // =====================================================================

        static IEnumerator Prologue()
        {
            yield return M.Say("？？？「……め を さまして。 星の風に はこばれてきた ひと……」");
            yield return M.Say("「わたしは この ちを みまもる 星の声。 いま、 せかいの ひかりが きえかけています。」");
            yield return M.Say("「北の 竜が 星のクリスタルを うばい、 おだやかだった いきものたちまで くるいはじめました。」");
            yield return M.Say("「あなたの てに、 のこされた さいごの ひかりを たくします。」");
            yield return M.Say("「さあ、 めのまえの 剣を ごじぶんの てで ひきぬいて。 その ときから あなたが―― 勇者です。」");
            if (Game.Rig.XRActive)
                yield return M.Say("【剣の ぬきかた】 剣の つかに みぎてを のばし、 グリップを にぎったまま うえへ もちあげよう！（Aボタンでも ぬけます）");
            else
                yield return M.Say("【剣の ぬきかた】 剣に ちかづいて Eキーを おそう！（WASDで いどう、 マウスで むきをかえる）");
        }

        public static IEnumerator SwordDrawn()
        {
            TitleCard.Show("あなたは 勇者に なった！", 3.5f);
            yield return new WaitForSeconds(3f);
            yield return M.Say("星の声「……みごとです、 勇者よ。 からだに あついちからが めぐるのを かんじますか？」");
            yield return M.Say("「それは 星の じゅもん フレア。 "
                + (Game.Rig.XRActive ? "ひだりの こぶしを むけて トリガーを ひけば、 ほのおが とびだします。」" : "みぎクリックで、 みている ほうへ ほのおが とびだします。」"));
            yield return M.Say("「たびの みちづれに、 この こを。 …… おいでなさい、 ミル。」");
            Game.Guide.Appear();
            yield return new WaitForSeconds(1.2f);
            yield return M.Say("ミル「やっほー！ ぼくは ミル、 ほうき星の こぎつねさ。 きみの みちあんないを するよ！」");
            yield return M.Say($"「ぼくの むいている ほうが いきさきだよ。 まよったら {Btn("Bボタン", "Xキー")}で よんでね！ つぎに することを おしえるから。」");
            yield return M.Say("「ほら、 でぐちに 巫女さんが いる！ あたまの うえに 『！』の ある ひとは、 物語を すすめて くれる ひとだよ。」");
            if (Game.Rig.XRActive) yield return M.Say("（ひだりてくびにも つぎの もくてきが でます。 したを むくと、 勇者になった じぶんの すがたも みえます）");
        }

        /// <summary>村長との 出会い → 第1章の おわり</summary>
        static IEnumerator ElderFirstMeeting()
        {
            yield return M.Say("ガルド村長「そ、 その 剣は…！ ほこらの 剣を ぬいて きたのか！」");
            yield return M.Say("「では おぬしが 星の声の いっていた 勇者……。 わしは この ほしかぜの村の 村長、 ガルドじゃ。」");
            yield return M.Say("「村を まもる 星のクリスタルは、 北の 竜 エンバードレイクに うばわれてしまった。 とりもどせるのは、 おぬしだけじゃ。」");
            yield return M.Say("「これを もっていくがよい。 わしが わかいころに つかっていた たてじゃ。」");

            Q.TakeShield();
            Game.Manager.ApplyEquipment();
            Effects.Sparkle(Game.Rig.LeftHand.position, new Color(1f, 0.9f, 0.5f), 12, 0.25f);
            XRUtil.Haptic(true, 0.8f, 0.3f);
            Game.Audio.Play("chest");
            yield return M.Say("あなたは 村長から きのたて を うけとり、 ひだりてに そうびした！");
            yield return M.Say("ミル「剣と たて、 そろったね！ きみの ぼうけんが、 いよいよ はじまるよ！」");
            yield return Game.Manager.FinishChapter();
        }

        // =====================================================================
        // 第2章　もふもふ そうげんの なぞ
        // =====================================================================

        /// <summary>村長に ほうこく → 第2章の おわり</summary>
        static IEnumerator ElderReport()
        {
            yield return M.Say("ガルド村長「みておったぞ！ あの いたずらものたちが、 うれしそうに かえっていきおった。」");
            Game.Stats.AddGold(50);
            Game.Stats.Potions = Mathf.Min(9, Game.Stats.Potions + 2);
            Game.Stats.Notify();
            Game.Audio.Play("coin");
            yield return M.Say("おれいに 50ゴールドと やくそう 2こを もらった！");
            yield return M.Say("ガルド村長「そうげんに しずけさが もどった。 ハンスも よろこんで おったぞ。 こんやは ゆっくり やすむがよい。」");
            yield return Game.Manager.FinishChapter();
        }

        // =====================================================================
        // 村長
        // =====================================================================

        public static IEnumerator Elder(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                    yield return M.Say("ガルド村長「南の ほこらに ある 剣は、 えらばれた ものにしか ぬけぬそうじゃ。」");
                    break;
                case QuestStep.TalkElder:
                    yield return ElderFirstMeeting();
                    yield break;
                case QuestStep.CalmCute:
                    yield return M.Say($"ガルド村長「いたずらモンスターは 南の そうげんに おる。 あと {Quest.CuteGoal - Q.CuteCount}ひき なだめて やってくれ。」");
                    yield return AskTutorial();
                    break;
                case QuestStep.ReportElder:
                    yield return ElderReport();
                    yield break;
                case QuestStep.Ogre:
                    yield return M.Say("ガルド村長「東の 門を でて まっすぐ、 かげの森じゃ。 てまえの キャンプで、 きこりの ガンツが まっておる。」");
                    yield return AskTutorial();
                    break;
                case QuestStep.Golem:
                    yield return M.Say("ガルド村長「西の 門を でて まっすぐ、 わすれられた遺跡じゃ。 てまえの キャンプで、 学者の オルガが まっておる。」");
                    yield return AskTutorial();
                    break;
                case QuestStep.Drake:
                    yield return M.Say("ガルド村長「北の 門を でて まっすぐ。 とちゅうの とりでで、 騎士の レオンに 竜の はなしを きくのじゃ。 やくそうも わすれるでないぞ。」");
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("ガルド村長「なんと！ ほんとうに 竜を たおしたのか！」");
                    yield return M.Say("「竜のすみかの さいだんに クリスタルが あるはずじゃ。 どうか とりもどしておくれ！」");
                    break;
                case QuestStep.Spider:
                    yield return M.Say("ガルド村長「月の谷は、 北の わかれみちを みぎじゃ。 うたびとの シグが でかけたきり もどらぬ……。 さがして やってくれ。」");
                    yield return M.Say("「やくそうを たっぷり もって、 やどで やすんでから いくのじゃぞ。」");
                    break;
                case QuestStep.Sorcerer:
                    yield return M.Say("ガルド村長「太陽の神殿は、 北の わかれみちを ひだりじゃ。 てまえで、 神官の ヘリオが まっておる。」");
                    break;
                case QuestStep.King:
                    yield return M.Say("ガルド村長「夜の門は 竜のすみかに ひらいておる。 みんなが まっておるぞ。 この せかいの あさを、 とりもどしてくれ！」");
                    break;
                case QuestStep.Done:
                    yield return M.Say("ガルド村長「おお、 勇者よ！ 村には また 星の風が ふいておる。 すべて おぬしの おかげじゃ。」");
                    break;
                default: // 宝を手に入れて、案内役のところへ もどる とちゅう
                    yield return Cheer("ガルド村長");
                    break;
            }
            yield return AskSave();
        }

        static IEnumerator AskTutorial(string question = "「たたかいかたを もういちど きくかね？」")
        {
            bool again = false;
            yield return M.Ask(question, r => again = r);
            if (again) yield return Tutorial();
        }

        static IEnumerator AskSave()
        {
            bool save = false;
            yield return M.Ask("「ぼうけんの きろくを つけるかね？」", r => save = r);
            if (!save) yield break;
            SaveSystem.Save();
            Game.Audio.Play("save");
            yield return M.Say("ぼうけんの きろくを つけた！");
        }

        static IEnumerator Tutorial()
        {
            if (Game.Rig.XRActive)
            {
                yield return M.Say("【こうげき】 みぎてで 剣を おもいきり ふろう！ はやく ふるほど ダメージが おおきい！");
                yield return M.Say("【ぼうぎょ】 てきが あかく ひかったら こうげきの あいず。 ひだりての たてを てきに むけて ふせごう！ うしろに さがって よけても いい。");
                yield return M.Say("【じゅもん】 ひだりトリガー： フレア（MP3） ／ Xボタン： ヒール（レベル3で おぼえる）");
                yield return M.Say("【どうぐ】 Yボタン： やくそう ／ Aボタン： はなす・しらべる ／ Bボタン： ミルに きく ／ ひだりてくび： ステータスと もくてきち");
            }
            else
            {
                yield return M.Say("【こうげき】 ひだりクリックで 剣を ふる。");
                yield return M.Say("【ぼうぎょ】 てきが あかく ひかったら こうげきの あいず。 ひだりShiftで たてを かまえよう！ うしろに さがって よけても いい。");
                yield return M.Say("【じゅもん・どうぐ】 みぎクリック： フレア（MP3） ／ Q： ヒール（レベル3で おぼえる） ／ R： やくそう ／ X： ミルに きく");
            }
        }

        // =====================================================================
        // 宝を手に入れたとき（このあと 案内役に しらせて、章が おわる）
        // =====================================================================

        public static IEnumerator OrbObtained(bool forest)
        {
            yield return M.Say(forest ? "あなたは 森のオーブを てにいれた！" : "あなたは 岩のオーブを てにいれた！");
            yield return M.Say(forest ? "やわらかな ひかりが ひろがり、 あれはてた ねぐらに 花が さいていく……。" : "ひろばに しずけさが もどった。 ゴーレムは、 だいざへ かえって いったようだ……。");
            yield return M.Say(forest ? "ミル「森が よろこんでる！ ガンツさんに しらせに いこう！」" : "ミル「おつかれさま、 ばんにんさん。 …… さあ、 オルガさんに しらせに いこう！」");
            SaveSystem.Save();
        }

        public static IEnumerator KeyObtained(bool moon)
        {
            yield return M.Say(moon ? "あなたは 月のカギを てにいれた！" : "あなたは 太陽のカギを てにいれた！");
            yield return M.Say(moon ? "女王の 糸が、 月の ひかりに とけていく……。" : "神殿の かがりびが、 ひとつ、 また ひとつと ともっていく……！");
            yield return M.Say(moon ? "ミル「これで シグさんも うごけるはず！ いりぐちまで もどってみよう！」" : "ミル「あかるくなった！ ヘリオさんに しらせに いこう！」");
            SaveSystem.Save();
        }

        /// <summary>案内役のところへ もどる とちゅうで、ほかの人に 話しかけたとき</summary>
        static IEnumerator Cheer(string name)
        {
            string who = Q.Chapter.guideName;
            switch (name)
            {
                case "ガルド村長": return M.Say($"ガルド村長「おお、 やってくれたか！ {who}が しんぱいして おるじゃろう。 はやく しらせてやるのじゃ。」");
                case "リナ": return M.Say($"リナ「やったね、 勇者さま！ {who}さんが まってるよ。 はやく しらせてあげて！」");
                case "ボブ": return M.Say($"ボブ「さすがだぜ！ {who}の やつにも、 かおを みせて やんな！」");
                case "もんばん": return M.Say($"もんばん「おみごとです、 勇者どの！ {who}どのが、 くびを ながくして おまちですよ！」");
                case "セラ": return M.Say($"セラ「ひかりが ひとつ もどりましたね。 …… {who}さんにも、 しらせてあげてください。」");
                case "ハンス": return M.Say($"ハンス「おお、 やっただな！ {who}さんも きっと しんぱいしてるだ。 しらせてやってくれ。」");
                case "ガンツ": return M.Say($"ガンツ「やったな。 …… {who}が まってるぞ。 はやく いってやれ。」");
                case "オルガ": return M.Say($"オルガ「すごいです！ {who}さんも、 きっと まっていますよ。」");
                case "レオン": return M.Say($"レオン「みごとだ、 勇者よ。 {who}にも、 ぶじな すがたを みせてやってくれ。」");
                case "シグ": return M.Say($"シグ「きみの うた、 また 1ばん ふえたね！ {who}さんが まっているよ。」");
                case "ヘリオ": return M.Say($"ヘリオ「おお、 ひかりが……！ {who}どのにも、 しらせてやってくだされ。」");
                default: return M.Say($"{name}「この 章も、 もう すぐ おしまいだね。 {who}に しらせておやり。」");
            }
        }

        // =====================================================================
        // 村人（章ごとに セリフが変わる）
        // =====================================================================

        public static IEnumerator Lina(NPC npc)
        {
            if (Q.Reporting) return Cheer("リナ");
            switch (Ch)
            {
                case 1: return SayAll("リナ「その 剣…！ もしかして あなたが 勇者さま？ 村長さんに あいにいって！」");
                case 2: return SayAll("リナ「ハンスおじさんの はたけ、 もちうさに たべられちゃったんだって。 でもね、 ほんとうは とっても いいこなの。」", "「まけると まんぞくして おうちに かえるから、 しんぱいしないでね！」", "「剣は おおきく すばやく ふると つよいわよ！」");
                case 3: return SayAll("リナ「森の オオカミは とっても はやいの…。 とびかかってくる まえに、 あかく ひかるから よくみてね。」", "「勇者さま、 ぜったい かえってきてね。」");
                case 4: return SayAll("リナ「遺跡の 石像さん、 わたし だいすきだったの。 おこってるのかな……。 また ねむらせて あげてね。」", "「岩が とんできたら、 たてで ガンッ！ だよ！」");
                case 5: return Q.Step == QuestStep.Crystal ? SayAll("リナ「竜を たおしたの！？ すごい すごい！ はやく クリスタルも とってきて！」")
                    : SayAll("リナ「竜って ひを ふくんでしょう？ たてを しっかり もってね。」", "「勇者さま、 ぜったい かえってきてね。」");
                case 6: return SayAll("リナ「まっくらで こわい……。 でもね、 勇者さまの 剣は ちゃんと ひかってる。」", "「だから わたし、 なかないよ。 あさが くるの、 まってるね。」");
                case 7: return SayAll("リナ「シグさんが かえってきた！ 勇者さまって、 ほんとうに すごい！」", "「つぎは 太陽さんを たすけてあげてね。」");
                case 8: return SayAll("リナ「さいごの たたかい なんでしょ……？ わたし、 ここから おおきな こえで おうえんするね！」", "「ぜったい、 ぜったい とどくから！」");
                default: return SayAll("リナ「勇者さま！ おおきくなったら わたしも あなたみたいに なるんだ！」");
            }
        }

        public static IEnumerator Bob(NPC npc)
        {
            if (Q.Reporting) return Cheer("ボブ");
            switch (Ch)
            {
                case 1:
                case 2: return SayAll("ボブ「村の ちかくは かわいいやつばかりだが、 とおくへ いくほど ほんものの ばけものが でるぜ。」", "「HPが へったら、 マーサの やどやで やすむと いい。」");
                case 3: return SayAll("ボブ「ヒトツメオーガの こんぼうは、 ふりあげたら おもいっきり さがれ！ からぶりの あとが チャンスだ。」", "「森の おくほど てきは つよい。 HPが へったら、 キャンプの たきびで やすみな。」");
                case 4: return SayAll("ボブ「ゴーレムの 岩は、 たてで うけるか 剣で くだけるって うわさだぜ！」", "「りょううでを たたきつけた あとは、 しばらく うごけねえ。 そこを ねらえ！」");
                case 5: return Q.Step == QuestStep.Crystal ? SayAll("ボブ「竜を たおしたって！？ たいした やつだ！ さいだんの クリスタルを わすれるなよ！」")
                    : SayAll("ボブ「北の 竜は くちから ひのたまを はく。 たてで うけとめるか、 剣で きりはらうんだ！」", "「かみつきの あとは あたまが さがる。 そこを ねらえ！」");
                case 6: return SayAll("ボブ「よるぐもの女王は そらへ とびあがるらしいぜ。 じめんの ひかる えんから、 すぐ はなれろ！」", "「せかいの はしには やみよろいや あばれミノスが うろついてる。 つよいが、 けいけんちは たんまりだ。」");
                case 7: return SayAll("ボブ「ゼルグの おおきな 太陽を 剣で うちかえせたら、 しばらく うごけなくなるらしいぜ！」", "「すがたを けしたら、 あわてずに まわりを みろ。 かならず めの まえの どこかに でてくる。」");
                case 8: return SayAll("ボブ「わるい 王さまってのは、 たおしたと おもってからが ほんばんだぜ。 ゆだんするなよ！」", "「おいかけてくる おおきな 星は、 剣で うちかえせ！」");
                default: return SayAll("ボブ「夜の王を たおした 勇者と はなしたって、 まごの だいまで じまんするぜ！」");
            }
        }

        public static IEnumerator Guard(NPC npc)
        {
            if (Q.Reporting) return Cheer("もんばん");
            switch (Ch)
            {
                case 1:
                case 2: return SayAll("もんばん「この さきは つよい モンスターが でます。 まずは 南の そうげんで うでを みがいてください！」");
                case 3: return SayAll($"もんばん「東の 門を あけました！ かげの森へ いくなら、 レベル{Q.AdvisedLevel}は ほしいところです。」", "「みちの とちゅうの キャンプには、 モンスターも よってきません。 たきびで やすんでください、 勇者どの！」");
                case 4: return SayAll($"もんばん「こんどは 西の 門を あけました！ 遺跡へ いくなら、 レベル{Q.AdvisedLevel}は ほしいところです。」", "「岩が とんでくるそうです。 たての じゅんびを、 勇者どの！」");
                case 5: return Q.Step == QuestStep.Crystal ? SayAll("もんばん「竜の こえが きこえなくなりました！ さいだんの クリスタルを おねがいします、 勇者どの！」")
                    : SayAll("もんばん「この みちの さきが 竜の すみか……。 まずは とりでの レオンどのを たずねてください。」", "「ごぶうんを いのります、 勇者どの！」");
                case 6: return SayAll("もんばん「北の みちの とちゅうに わかれみちが あります。 みぎへ いけば 月の谷です。」", "「シグどのを、 どうか おねがいします。 村の まもりは おまかせを！」");
                case 7: return SayAll("もんばん「北の わかれみちを、 こんどは ひだりへ。 太陽の神殿です。」", "「村の まもりは おまかせください、 勇者どの！」");
                case 8: return SayAll("もんばん「夜の門は、 この みちを まっすぐ 北へ。 みなさん、 もう おまちです！」", "「ごぶうんを いのります、 勇者どの！」");
                default: return SayAll("もんばん「勇者どの！ おかげで きょうも 村は へいわで あります！」");
            }
        }

        // =====================================================================
        // お店
        // =====================================================================

        public static IEnumerator Inn(NPC npc)
        {
            var s = Game.Stats;
            int price = 6 + s.Level * 2;
            bool yes = false;
            yield return M.Ask($"やどやの マーサ「いらっしゃいませ、 勇者さま。 ひとばん {price}ゴールドですが、 おとまりに なりますか？」", r => yes = r);
            if (!yes)
            {
                yield return M.Say("「またの おこしを おまちしております。」");
                yield break;
            }
            if (!s.SpendGold(price))
            {
                yield return M.Say("「あら、 おかねが たりないようですね…」");
                yield break;
            }
            yield return Game.Fx.Fade(1f, 1f);
            Game.Audio.Play("inn");
            yield return new WaitForSeconds(2.4f);
            s.FullRestore();
            yield return Game.Fx.Fade(0f, 1f);
            yield return M.Say("「おはようございます！ HPと MPが ぜんぶ かいふくしましたよ。 いってらっしゃい、 勇者さま！」");
        }

        public static IEnumerator Shop(NPC npc)
        {
            var s = Game.Stats;
            yield return M.Say($"どうぐやの トム「いらっしゃい！ ぶきと どうぐの みせだよ。」（もちきん {s.Gold}G）");

            bool yes = false;
            yield return M.Ask("「やくそう（HPを 40 かいふく）は 1こ 10ゴールド。 かうかい？」", r => yes = r);
            if (yes)
            {
                if (s.Potions >= 9) yield return M.Say("「おっと、 もう もちきれないよ！」");
                else yield return Buy(10, () => s.Potions++, "やくそうを てにいれた！");
            }

            if (Q.HasShield && s.ShieldTier < 1)
            {
                yes = false;
                yield return M.Ask("「てつのたて（しゅびりょく +6）は 90ゴールド。 かうかい？」", r => yes = r);
                if (yes) yield return Buy(90, () => { s.SetShield(1); Game.Rig.Shield.SetTier(1); }, "てつのたてを そうびした！");
            }

            if (Q.HasSword && s.WeaponTier < 2)
            {
                yes = false;
                yield return M.Ask("「ぎんのつるぎ（こうげきりょく +16）は 220ゴールド。 かうかい？」", r => yes = r);
                if (yes) yield return Buy(220, () => { s.SetWeapon(2); Game.Rig.Sword.SetTier(2); }, "ぎんのつるぎを そうびした！");
            }

            yield return M.Say("「まいど ありがとう！ かがみの ほこらで すがたを みていきな！」");
        }

        static IEnumerator Buy(int price, System.Action give, string msg)
        {
            if (!Game.Stats.SpendGold(price))
            {
                yield return M.Say("「おかねが たりないみたいだね。」");
                yield break;
            }
            give();
            Game.Stats.Notify();
            Game.Audio.Play("coin");
            yield return M.Say(msg);
        }

        // =====================================================================
        // 第5章の おわり：夜の はじまり
        // =====================================================================

        public static IEnumerator KingAppears()
        {
            yield return M.Say("？？？「……よくぞ 竜を かたづけてくれた。 れいを いおう、 ちいさな 勇者よ。」");
            yield return M.Say("「わが なは ノクターン。 常夜の王。 あの 竜は、 わたしの ばんけんに すぎぬ。」");
            yield return M.Say("「その ひかりは いただいていく。 これより せかいは とこしえの よるに ねむるのだ……」");
        }

        public static IEnumerator NightFell()
        {
            yield return M.Say("そらから 太陽が きえ、 せかいは よるに つつまれた……。");
            yield return M.Say("ミル「クリスタルが…… まっくらだ……！ ねえ、 いったん 村へ もどろう！ みんなが しんぱいだよ！」");
        }

        // =====================================================================
        // 最終章　とこよの おう
        // =====================================================================

        public static IEnumerator KingGreeting(bool again)
        {
            if (again)
            {
                yield return M.Say("ノクターン・ゼロ「また きたか……。 なんど たちあがろうと、 よるは おわらぬ！」");
                yield break;
            }
            yield return M.Say("ノクターン「ここまで きたか、 ちいさな 勇者よ。 ……なぜ よるを おそれぬ？」");
            yield return M.Say("「ひかりが あるから、 ひとは うしなうことを おそれる。 すべてが よるに なれば、 だれも なにも うしなわぬのだ。」");
            yield return M.Say("「それでも すすむと いうのなら…… その 剣で しめしてみせよ！」");
        }

        public static IEnumerator KingFalls()
        {
            yield return M.Say("ノクターン「みごと……。 だが、 よるに おわりは ない。」");
            yield return M.Say("「すべての ほしぼしよ…… わが からだと なれ！！」");
        }

        public static IEnumerator VoicesReach()
        {
            yield return M.Say("あまりの おおきさに、 足が すくむ……。 そのとき、 とおくから こえが きこえた。");
            yield return M.Say("リナ「勇者さまーー！ まけないでーー！！」");
            yield return M.Say("ガンツ「まえだけ みろ！」 オルガ「いまです！」 レオン「きみは ひとりじゃない！」 シグの うたも きこえる……！");
            yield return M.Say("ミル「みんなの こえだ……！ いこう！ ぼくたちで あさを とりもどすんだ！」");
            yield return M.Say("旅で であった みんなの こえが、 星の風に のって あなたの からだを つつみこむ！");
        }

        public static IEnumerator LightReturns()
        {
            yield return M.Say("ノクターン「……ああ……。 これが あさの ひかりか……。 わすれて いた…… あたたかい…… ものだな……」");
            yield return M.Say("よるが ほどけ、 あなたの てのひらに 星のクリスタルが もどってきた！");
            yield return M.Say("星の声「ありがとう、 勇者よ。 ……さあ、 かえりましょう。 みんなの ところへ。」");
        }

        // =====================================================================
        // エピローグ　ほしかぜの 勇者
        // =====================================================================

        public static IEnumerator VillageThanks()
        {
            yield return M.Say("ガルド村長「みよ……！ よるが あけていく……。 星のクリスタルも もどったのじゃな！」");
            yield return M.Say("リナ「おかえりなさい、 勇者さま！ ほら、 おひさまだよ！」");
            yield return M.Say("ボブ「おれは さいしょから しんじてたぜ！」");
            yield return M.Say("レオン「みごとだった、 勇者よ。」 オルガ「ほんの さいごの ページが できました！」 シグ「さあ、 うたおう！」");
            yield return M.Say("ミル「やったね！ …… ねえ、 これからも いっしょに ぼうけん してくれる？」");
            yield return M.Say("ガルド村長「おぬしは おのれの てで 剣を ぬき、 おのれの あしで ここまで あるいてきた。」");
            yield return M.Say("「おぬしこそ、 まことの 勇者じゃ。 ほんとうに ありがとう！」");
        }
    }
}
