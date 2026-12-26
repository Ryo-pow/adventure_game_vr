using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 物語のセリフ。シナリオを変えたいときはここを編集する。
    /// 主人公は「あなた」自身なので、セリフを勝手にしゃべらせない。村人たちが あなたに 話しかける形で書いている。
    /// （旅先の人たち・ミル・石碑などのセリフは StoryTalk.cs）
    /// </summary>
    public static partial class Story
    {
        static MessageWindow M => Game.Msg;
        static Quest Q => Game.Quest;

        // =====================================================================
        // プロローグ
        // =====================================================================

        public static IEnumerator Prologue()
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
                    break;
                case QuestStep.CalmCute:
                    yield return M.Say($"ガルド村長「いたずらモンスターは 南の そうげんに おる。 あと {Quest.CuteGoal - Q.CuteCount}ひき なだめて やってくれ。」");
                    yield return AskTutorial();
                    break;
                case QuestStep.ReportElder:
                    yield return ElderReport();
                    break;
                case QuestStep.Orbs:
                    if (!Q.ForestOrb) yield return M.Say("ガルド村長「森のオーブは 東の 門を でて まっすぐ、 かげの森じゃ。 てまえに きこりの ガンツが キャンプを はっておる。」");
                    if (!Q.StoneOrb) yield return M.Say("ガルド村長「岩のオーブは 西の 門を でて まっすぐ、 わすれられた遺跡じゃ。 学者の オルガを たずねるとよい。」");
                    yield return AskTutorial();
                    break;
                case QuestStep.Drake:
                    yield return M.Say("ガルド村長「ふたつの オーブが かがやいておる！ 北の けっかいは もう おぬしを こばむまい。」");
                    yield return M.Say("「北の 門を でて まっすぐ。 とちゅうの とりでで、 騎士の レオンに 竜の はなしを きくのじゃ。 やくそうも わすれるでないぞ。」");
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("ガルド村長「なんと！ ほんとうに 竜を たおしたのか！」");
                    yield return M.Say("「竜のすみかの さいだんに クリスタルが あるはずじゃ。 どうか もちかえっておくれ！」");
                    break;
                case QuestStep.Keys:
                    yield return M.Say("ガルド村長「おお、 ぶじじゃったか！ この よるは…… 常夜の王の しわざじゃな。」");
                    if (!Q.MoonKey) yield return M.Say("「月のカギは 北の わかれみちを みぎ、 月の谷じゃ。 うたびとの シグが でかけたきり もどらぬ……。 さがして やってくれ。」");
                    if (!Q.SunKey) yield return M.Say("「太陽のカギは 北の わかれみちを ひだり、 太陽の神殿じゃ。 神官の ヘリオが くわしいはずじゃ。」");
                    yield return M.Say("「やくそうを たっぷり もって、 やどで やすんでから いくのじゃぞ。」");
                    break;
                case QuestStep.King:
                    yield return M.Say("ガルド村長「その 剣の かがやき……！ でんせつの 『星風の剣』じゃ！」");
                    yield return M.Say("「夜の門は 竜のすみかに ひらいておる。 この せかいの あさを、 とりもどしてくれ！」");
                    break;
                default:
                    yield return M.Say("ガルド村長「おお、 勇者よ！ 村には また 星の風が ふいておる。 すべて おぬしの おかげじゃ。」");
                    break;
            }
            yield return AskSave();
        }

        static IEnumerator ElderFirstMeeting()
        {
            yield return M.Say("ガルド村長「そ、 その 剣は…！ ほこらの 剣を ぬいて きたのか！」");
            yield return M.Say("「では おぬしが 星の声の いっていた 勇者……。 わしは この ほしかぜの村の 村長、 ガルドじゃ。」");
            yield return M.Say("「村を まもる 星のクリスタルは、 北の 竜 エンバードレイクに うばわれてしまった。」");
            yield return M.Say("「これを もっていくがよい。 わしが わかいころに つかっていた たてじゃ。」");

            Q.Advance(QuestStep.CalmCute);
            Game.Manager.ApplyEquipment();
            Effects.Sparkle(Game.Rig.LeftHand.position, new Color(1f, 0.9f, 0.5f), 12, 0.25f);
            XRUtil.Haptic(true, 0.8f, 0.3f);
            Game.Audio.Play("chest");
            yield return M.Say("あなたは 村長から きのたて を うけとり、 ひだりてに そうびした！");

            yield return M.Say("ガルド村長「まずは うでならしじゃ。 南の そうげんで いたずらモンスターが あばれて、 農夫の ハンスが こまっておる。」");
            yield return M.Say($"「なあに、 こわがることはない。 もともとは きの いい やつらじゃ。 {Quest.CuteGoal}ひき なだめて やってくれんか。」");
            yield return M.Say("「南の 門を でて、 わかれみちを みぎへ いけば ハンスの はたけじゃ。 東と 西の 門は、 あぶないので いまは しめてある。」");
            yield return M.Say("「それから、 そこの 『かがみの ほこら』の まえに たってみい。 りっぱな すがたじゃぞ。」");
            yield return Tutorial();
        }

        static IEnumerator ElderReport()
        {
            yield return M.Say("ガルド村長「みておったぞ！ あの いたずらものたちが、 うれしそうに かえっていきおった。」");
            Q.Advance(QuestStep.Orbs);
            Game.Stats.AddGold(50);
            Game.Stats.Potions = Mathf.Min(9, Game.Stats.Potions + 2);
            Game.Stats.Notify();
            Game.Audio.Play("coin");
            yield return M.Say("おれいに 50ゴールドと やくそう 2こを もらった！");
            yield return M.Say("ガルド村長「じゃが、 ここからが ほんとうの たたかいじゃ。 竜のすみかは けっかいで まもられておる。」");
            yield return M.Say("「けっかいを とくには 『森のオーブ』と 『岩のオーブ』が いる。」");
            yield return M.Say("「東の かげの森には ひとつめの きょじんが…… 西の 遺跡には うごく いわの かいぶつが おる。 いま、 両方の 門を あけさせた。」");
            yield return M.Say("「それぞれの てまえに キャンプが ある。 森は きこりの ガンツ、 遺跡は 学者の オルガを たずねるのじゃ。」");
            yield return M.Say("「とおくへ いくほど、 モンスターは おそろしくなる。 かならず いきて かえってくるのじゃぞ。」");
            if (Q.ForestOrb && Q.StoneOrb)
            {
                Q.Advance(QuestStep.Drake);
                yield return M.Say("「……なんと！ もう オーブを ふたつとも てに いれておるのか！ ならば けっかいは とけておる！」");
            }
        }

        public static IEnumerator OrbObtained(bool forest, bool both)
        {
            yield return M.Say(forest ? "あなたは 森のオーブを てにいれた！" : "あなたは 岩のオーブを てにいれた！");
            if (both)
            {
                Game.Fx.Flash(new Color(0.6f, 0.9f, 1f, 0.6f), 0.8f);
                Game.Audio.Play("levelup");
                yield return M.Say("ふたつの オーブが ひびきあい、 まばゆく かがやいた！");
                yield return M.Say("星の声「北の けっかいが とけました。 いきましょう、 勇者よ。 竜のもとへ――」");
            }
            else if (Q.Step == QuestStep.Orbs)
            {
                yield return M.Say(forest ? "のこるは 岩のオーブ。 西の 遺跡へ むかおう！" : "のこるは 森のオーブ。 東の かげの森へ むかおう！");
            }
            SaveSystem.Save();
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
        // 村人（物語の進みぐあいで セリフが変わる）
        // =====================================================================

        static IEnumerator SayAll(params string[] lines)
        {
            foreach (var l in lines) yield return M.Say(l);
        }

        public static IEnumerator Lina(NPC npc)
        {
            if (Q.Finished) return SayAll("リナ「勇者さま！ おおきくなったら わたしも あなたみたいに なるんだ！」");
            if (Q.Night) return SayAll("リナ「まっくらで こわい……。 でもね、 勇者さまの 剣は ちゃんと ひかってる。」", "「だから わたし、 なかないよ。 あさが くるの、 まってるね。」");
            if (Q.Step <= QuestStep.TalkElder) return SayAll("リナ「その 剣…！ もしかして あなたが 勇者さま？ 村長さんに あいにいって！」");
            if (Q.Step <= QuestStep.ReportElder)
                return SayAll("リナ「ハンスおじさんの はたけ、 もちうさに たべられちゃったんだって。 でもね、 ほんとうは とっても いいこなの。」", "「まけると まんぞくして おうちに かえるから、 しんぱいしないでね！」", "「剣は おおきく すばやく ふると つよいわよ！」");
            if (Q.Step == QuestStep.Crystal) return SayAll("リナ「竜を たおしたの！？ すごい すごい！ はやく クリスタルも とってきて！」");
            if (Q.Step == QuestStep.Drake) return SayAll("リナ「竜って ひを ふくんでしょう？ たてを しっかり もってね。」", "「勇者さま、 ぜったい かえってきてね。」");
            return SayAll("リナ「森の オオカミは とっても はやいの…。 とびかかってくる まえに、 あかく ひかるから よくみてね。」", "「勇者さま、 ぜったい かえってきてね。」");
        }

        public static IEnumerator Bob(NPC npc)
        {
            if (Q.Finished) return SayAll("ボブ「夜の王を たおした 勇者と はなしたって、 まごの だいまで じまんするぜ！」");
            if (Q.Step == QuestStep.King) return SayAll("ボブ「わるい 王さまってのは、 たおしたと おもってからが ほんばんだぜ。 ゆだんするなよ！」", "「おいかけてくる おおきな 星は、 剣で うちかえせ！」");
            if (Q.Step == QuestStep.Keys) return SayAll("ボブ「せかいの はしには やみよろいや あばれミノスが うろついてる。 つよいが、 けいけんちは たんまりだ。」", "「ゼルグの 太陽を うちかえせたら、 しばらく うごけなくなるらしいぜ！」");
            if (Q.Step <= QuestStep.ReportElder)
                return SayAll("ボブ「村の ちかくは かわいいやつばかりだが、 とおくへ いくほど ほんものの ばけものが でるぜ。」", "「HPが へったら、 マーサの やどやで やすむと いい。」");
            if (Q.Step == QuestStep.Orbs)
                return SayAll("ボブ「ヒトツメオーガの こんぼうは、 ふりあげたら おもいっきり さがれ！ からぶりの あとが チャンスだ。」", "「ゴーレムの 岩は、 たてで うけるか 剣で くだけるって うわさだぜ！」");
            if (Q.Step == QuestStep.Crystal) return SayAll("ボブ「竜を たおしたって！？ たいした やつだ！ さいだんの クリスタルを わすれるなよ！」");
            return SayAll("ボブ「北の 竜は くちから ひのたまを はく。 たてで うけとめるか、 剣で きりはらうんだ！」", "「かみつきの あとは あたまが さがる。 そこを ねらえ！」");
        }

        public static IEnumerator Guard(NPC npc)
        {
            if (Q.Finished) return SayAll("もんばん「勇者どの！ おかげで きょうも 村は へいわで あります！」");
            if (Q.Night) return SayAll("もんばん「北の みちの とちゅうに わかれみちが あります。 みぎが 月の谷、 ひだりが 太陽の神殿です。」", "「村の まもりは おまかせください、 勇者どの！」");
            if (Q.Step < QuestStep.Orbs) return SayAll("もんばん「この さきは つよい モンスターが でます。 まずは 南の そうげんで うでを みがいてください！」");
            if (Q.Step == QuestStep.Orbs) return SayAll("もんばん「東は かげの森、 西は 遺跡。 どちらも レベル3は ほしいところです。」", "「みちの とちゅうの キャンプには、 モンスターも よってきません。 たきびで やすんでください、 勇者どの！」");
            if (Q.Step == QuestStep.Crystal) return SayAll("もんばん「竜の こえが きこえなくなりました！ さいだんの クリスタルを おねがいします、 勇者どの！」");
            return SayAll("もんばん「この みちの さきが 竜の すみか……。 まずは とりでの レオンどのを たずねてください。」", "「ごぶうんを いのります、 勇者どの！」");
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
        // 夜の章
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
            yield return M.Say("星の声「……きこえますか、 勇者よ。 王は 『星のはざま』に います。 そこへの 門を ひらくには、 ふたつの カギが いります。」");
            yield return M.Say("「北東の 月の谷に 『月のカギ』、 北西の 太陽の神殿に 『太陽のカギ』。 どちらも おそろしい ばんにんが います。」");
            yield return M.Say("「いちど 村で したくを ととのえて。 ……あなたなら、 きっと よるを こえられます。」");
        }

        public static IEnumerator KeyObtained(bool moon, bool both)
        {
            yield return M.Say(moon ? "あなたは 月のカギを てにいれた！" : "あなたは 太陽のカギを てにいれた！");
            if (both)
            {
                yield return M.Say("月と 太陽の カギが かさなり、 あなたの 剣に ひかりが ながれこむ……！");
                Game.Stats.SetWeapon(3);
                Game.Rig.Sword.SetTier(3);
                Game.Fx.Flash(new Color(1f, 0.95f, 0.7f, 0.8f), 1f);
                Effects.Sparkle(Game.Rig.RightHand.position, new Color(1f, 0.95f, 0.6f), 24, 0.4f);
                XRUtil.Haptic(false, 1f, 0.6f);
                Game.Audio.Play("levelup");
                yield return M.Say("剣は 『星風の剣』に うまれかわった！（こうげきりょく +26）");
                yield return M.Say("星の声「竜のすみかに 夜の門が ひらきました。 さいごの たたかいです、 勇者よ。」");
            }
            else
            {
                yield return M.Say(moon ? "のこるは 太陽のカギ。 北西の 太陽の神殿へ むかおう！" : "のこるは 月のカギ。 北東の 月の谷へ むかおう！");
            }
            SaveSystem.Save();
        }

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
        // エンディング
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
