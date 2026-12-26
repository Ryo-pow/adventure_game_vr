using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 旅先で出会う人たち・案内役のミル・調べられる場所のセリフ。
    /// 章の案内役（1 章に 1 人）は「何が起きているか → どう戦えばいいか」を話し、宝を手に入れて もどると「章の おわり」の会話をする。
    /// それいがいの人も、章ごとに つぎの行き先が分かる話をしてくれる。
    /// </summary>
    public static partial class Story
    {
        /// <summary>いま物語を進めてくれる人か（頭の上に 金の「！」が出る）</summary>
        public static bool Leads(string name)
        {
            var c = Q.Chapter;
            switch (Q.Step)
            {
                case QuestStep.TalkElder: return name == "ガルド村長" || name == c.guideName && !Q.Knows(c.who);
                case QuestStep.ReportElder: return name == "ガルド村長";
                case QuestStep.CalmCute:
                case QuestStep.Ogre:
                case QuestStep.Golem:
                case QuestStep.Drake:
                case QuestStep.Spider:
                case QuestStep.Sorcerer: return name == c.guideName && !Q.Knows(c.who);
                default: return Q.Reporting && name == c.guideName;
            }
        }

        static string Btn(string xr, string desk) => Game.Rig != null && Game.Rig.XRActive ? xr : desk;

        static void GivePotions(int n)
        {
            Game.Stats.Potions = Mathf.Min(9, Game.Stats.Potions + n);
            Game.Stats.Notify();
            Game.Audio.Play("chest");
        }

        // =====================================================================
        // セラ：ほこらを まもる 巫女（第1章の案内役。むかしの物語と、勇者の役目を教えてくれる）
        // =====================================================================

        public static IEnumerator Sera(NPC npc)
        {
            if (Q.Reporting)
            {
                yield return Cheer("セラ");
                yield return SeraPrayer();
                yield break;
            }
            switch (Ch)
            {
                case 1:
                    if (!Q.HasSword)
                    {
                        yield return SayAll("セラ「わたしは セラ。 この ほこらを まもる 巫女です。 星の声が あなたを ここへ よんだのです。」", "「だいざの 剣が、 あなたの てを まっています。 さあ、 ひきぬいてください。」");
                        yield break;
                    }
                    if (Q.Knows(Guides.Sera))
                    {
                        yield return M.Say("セラ「北の 村で、 ガルド村長が まっています。 みちばたの ひかる 石を たどってくださいね。」");
                        break;
                    }
                    yield return M.Say("セラ「剣が…… ほんとうに ぬけた……！ この日を ずっと まっていました、 勇者さま。」");
                    yield return M.Say("「わたしは セラ。 ほこらの 巫女です。 いま、 この せかいで おきていることを おはなしします。」");
                    yield return M.Say("「村を てらしていた 星のクリスタルが、 北の 竜に うばわれました。 ひかりが よわまり、 おとなしい いきものまで あばれはじめたのです。」");
                    yield return M.Say("「あなたの つとめは、 クリスタルを とりもどすこと。 まずは 北の 村へ。 ガルド村長が ちからに なってくれます。」");
                    yield return M.Say("「みちばたの 『星の ともしび』が ながれるほうへ すすめば、 まよいません。 うしろの 石碑には、 むかしの 勇者の 物語も きざまれていますよ。」");
                    Q.Meet(Guides.Sera);
                    yield break;
                case 2:
                    if (Q.Step == QuestStep.ReportElder) yield return M.Say("セラ「いきものたちの こえが おだやかに なりました。 村長さんにも しらせてあげてください。」");
                    else yield return SayAll("セラ「そうげんの いきものたちは、 ひかりを うしなって おびえているだけ。 たたかって まんぞくすると、 おちつきを とりもどします。」", "「この さきの わかれみちに、 農夫の ハンスさんが います。 こまっているようですから、 はなしを きいてあげてください。」");
                    break;
                case 3:
                    yield return SayAll("セラ「森の オーガは、 もとは 森を まもる やさしい ぬしでした。 『森のオーブ』の ちからに ふれて、 くるって しまったのです。」", "「オーブは、 むかしの 勇者が 竜の けっかいを とくために のこしたもの。 どうか、 オーガを しずめて とりもどしてください。」");
                    break;
                case 4:
                    yield return SayAll("セラ「ゴーレムは、 みやこが ほろびても ずっと めいれいを まもりつづけています。 …… 千年も、 ひとりで。」", "「もう おやすみ、 と つたえてあげてください。 それが できるのは、 あなたの 剣だけです。」");
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal) yield return M.Say("セラ「竜の こえが きえました……。 さいだんの クリスタルを、 どうか とりもどしてください。」");
                    else yield return SayAll("セラ「けっかいが とけたのですね。 …… でも、 きを つけて。 あの 竜は、 なにかに おびえているように みえるのです。」", "「まるで、 もっと おそろしい ものに しばられているような……。」");
                    break;
                case 6:
                    yield return SayAll("セラ「石碑に きざまれた 『よるの王』…… ノクターンが めざめて しまいました。」", "「むかしの 勇者は、 月と 太陽の カギで 王を 『星のはざま』に とじこめました。 その カギで、 こんどは こちらから 門を ひらくのです。」",
                        "「まずは 月のカギ。 北の わかれみちを みぎへ、 月の谷です。」");
                    break;
                case 7:
                    yield return SayAll("セラ「月のカギが、 あなたの そばで やさしく ひかっていますね。」", "「のこるは 太陽のカギ。 北の わかれみちを ひだりへ、 太陽の神殿です。 まどうしゼルグの まやかしに、 きを つけて。」");
                    break;
                case 8:
                    yield return SayAll("セラ「ノクターンも むかしは ひとりの にんげんだったと、 つたえられています。 たいせつな ひとを うしない、 あさを にくむように なったのだと。」", "「かれの ながい よるを、 おわらせてあげてください。 あなたなら できます。」");
                    break;
                default:
                    yield return SayAll("セラ「ほこらの 石碑に、 あたらしい 物語が きざまれていましたよ。」", "「あとで みにいってみてください。 …… あなたの 物語ですから。」");
                    yield break;
            }
            yield return SeraPrayer();
        }

        /// <summary>巫女のいのり：HP と MP を回復してくれる。</summary>
        static IEnumerator SeraPrayer()
        {
            var s = Game.Stats;
            if (s.HP >= s.MaxHP && s.MP >= s.MaxMP) yield break;
            bool yes = false;
            yield return M.Ask("セラ「おけがを していますね。 いのりで いやしましょうか？」", r => yes = r);
            if (!yes) yield break;
            s.FullRestore();
            Game.Audio.Play("heal");
            Effects.Sparkle(Game.Rig.Head.position + Vector3.down * 0.5f, new Color(0.6f, 0.9f, 1f), 18, 0.5f);
            yield return M.Say("あたたかい ひかりが あなたを つつみこむ。 HPと MPが ぜんぶ かいふくした！");
        }

        // =====================================================================
        // ハンス：はたけを あらされた 農夫（第2章の案内役）
        // =====================================================================

        public static IEnumerator Hans(NPC npc)
        {
            if (Q.Reporting)
            {
                yield return Cheer("ハンス");
                yield break;
            }
            switch (Ch)
            {
                case 1:
                    yield return SayAll("ハンス「ひゃあ！ …… なんだ、 ひとか。 おらは 農夫の ハンス。 はたけを あらされて まいってるだよ。」", "「たてが ないと あぶねえだ。 さきに 北の 村の 村長さんに あってきな。」");
                    break;
                case 2:
                    if (Q.Step == QuestStep.ReportElder)
                    {
                        yield return SayAll("ハンス「みんな おとなしく なったなあ！ ありがとうよ、 勇者さま！」", "「さあ、 北の 村の 村長さんにも しらせてやってくれ。 きっと よろこぶだよ。」");
                        break;
                    }
                    if (Q.Knows(Guides.Hans))
                    {
                        yield return SayAll($"ハンス「あと {Quest.CuteGoal - Q.CuteCount}ひきだ。 はたけの むこうの 巣あなの まわりに いるだよ。」", "「みちの はんたいがわ、 りんごの おかにも いるはずだ。 たのんだだよ、 勇者さま。」");
                        break;
                    }
                    yield return M.Say("ハンス「ああ、 勇者さま！ おらは 農夫の ハンス。 みてくれ、 この はたけを。 もちうさたちに かじられちまっただよ。」");
                    yield return M.Say("「まえは にんじんを わけてやると、 ぴょんぴょん よろこぶ いいやつらだった。 クリスタルの ひかりが きえてから、 おびえて あばれるように なっちまって……。」");
                    yield return M.Say($"「剣で ちょいと あいてを してやれば、 まんぞくして おうちに かえるだ。 あと {Quest.CuteGoal - Q.CuteCount}ひき、 なだめてやって くれねえか。」");
                    yield return M.Say("「みんな、 この はたけの むこうの 巣あなの まわりに いるだよ。 みちの はんたいがわ、 りんごの おかにもな。」");
                    Q.Meet(Guides.Hans);
                    break;
                case 3:
                case 4:
                case 5:
                    if (Q.Meet(Guides.HansGift))
                    {
                        yield return M.Say("ハンス「ほれ、 みてくれ！ はたけが もとどおりに なっただ。 もちうさたちが てつだって くれたんだよ。」");
                        GivePotions(2);
                        yield return M.Say("「これは おれいだ。 はたけの すみで とれた やくそう、 もっていきな。」（やくそうを 2こ もらった！）");
                    }
                    if (Ch == 3) yield return M.Say("ハンス「東の 森なら、 きこりの ガンツに はなしを きくと いいだよ。 くちは わるいが、 いいやつだ。」");
                    else if (Ch == 4) yield return M.Say("ハンス「ゆうべは 西の ほうから ズシン、 ズシンと おとが してなあ。 学者の オルガさんが しんぱいだ。 みてきて やってくれねえか。」");
                    else if (Q.Step == QuestStep.Crystal) yield return M.Say("ハンス「竜を たおしただか！ さいだんの クリスタルが もどれば、 ぜんぶ もとどおりだ！」");
                    else yield return M.Say("ハンス「竜に いどむだか……。 しんぱいで、 くわが てに つかねえだ。 むりだけは すんなよ。」");
                    break;
                case 6:
                    yield return SayAll("ハンス「おひさまが ねえと、 やさいが そだたねえ……。 もちうさたちも 巣あなの なかで ふるえてるだ。」", "「あさを とりもどせるのは、 勇者さま、 あんただけだ。 たのんだだよ。」");
                    break;
                case 7:
                    yield return SayAll("ハンス「太陽の神殿に いくだか。 あそこの 神官さまは、 まいとし はたけに おいのりを してくれる ひとだ。」", "「おひさまが もどったら、 いちばんに にんじんを とどけるって、 つたえてくれ。」");
                    break;
                case 8:
                    yield return SayAll("ハンス「みんな 北の 夜の門へ いっただ。 おらは ここで、 かえってくる みんなの ごはんを つくって まってるだよ。」", "「だから 勇者さま、 おなかを すかせて かえってきな！」");
                    break;
                default:
                    yield return M.Say("ハンス「きょうは おまつりだ！ おらの やさいの スープ、 いっぱい くってくれよ、 勇者さま！」");
                    break;
            }
        }

        // =====================================================================
        // ガンツ：かげの森の きこり（第3章の案内役）
        // =====================================================================

        public static IEnumerator Gantz(NPC npc)
        {
            if (Q.Reporting && Q.Step != QuestStep.ReportGantz)
            {
                yield return Cheer("ガンツ");
                yield break;
            }
            switch (Ch)
            {
                case 1:
                case 2:
                    yield return SayAll("ガンツ「ここは かげの森の いりぐち。 おまえには まだ はやい。」", "「村長の はなしを きいて、 うでを みがいてから こい。 いのちは ひとつだぞ。」");
                    break;
                case 3:
                    if (Q.Step == QuestStep.ReportGantz)
                    {
                        yield return GantzThanks();
                        yield break;
                    }
                    if (Q.BossDown)
                    {
                        yield return M.Say("ガンツ「オーガの こえが やんだ……！ まて、 オーブは どうした？ ねぐらで ひかってるはずだ。 わすれるなよ！」");
                        break;
                    }
                    if (Q.Knows(Guides.Gantz))
                    {
                        yield return M.Say("ガンツ「足あとを たどっていけ。 ドクロの くいの さきが オーガの ねぐらだ。 つかれたら ここの たきびで やすんでいけ。」");
                        break;
                    }
                    yield return M.Say("ガンツ「…… おまえが 勇者か。 おれは きこりの ガンツ。 この ざまを みてくれ。」");
                    yield return M.Say("「ゆうべ、 ヒトツメオーガが でた。 荷車も 木も、 こんぼうの ひとふりで こなごなだ。 おれも うでを やられちまった。」");
                    yield return M.Say("「やつは もともと、 森の ぬしみたいな おとなしい やつだった。 『森のオーブ』を ひろってから、 くるっちまったんだ。」");
                    yield return M.Say("「じめんの おおきな 足あとを たどれば、 ねぐらに つく。 ドクロの くいが なわばりの めじるしだ。」");
                    yield return M.Say("「こんぼうを ふりあげたら、 おもいっきり さがれ。 からぶりした あとが チャンスだ。 …… 森を たのむぜ。」");
                    Q.Meet(Guides.Gantz);
                    break;
                case 4:
                    yield return SayAll("ガンツ「森は もう だいじょうぶだ。 あの じひびきは 西の 遺跡からだ。 いってやってくれ。」", "「石が あいてなら、 ちからまかせに ふるな。 うでが じめんに ついた ときを ねらうんだ。」");
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal) yield return M.Say("ガンツ「北の そらが しずかに なった。 …… やったんだな。 さあ、 さいだんの クリスタルを とってこい。」");
                    else yield return SayAll("ガンツ「オーブが ふたつ そろったか！ なら、 つぎは 北の 竜だな。」", "「北の とりでに レオンって 騎士が いる。 竜の ことなら、 あいつが いちばん くわしい。」");
                    break;
                case 6:
                    yield return SayAll("ガンツ「まっくらで、 木も きれやしねえ。 おれの オノは 森の ため。 おまえの 剣は、 みんなの あさの ためだろ。」", "「シグの やつ、 ひとりで 月の谷へ いったらしいな。 北の わかれみちを みぎだ。 …… たのむ。」");
                    break;
                case 7:
                    yield return SayAll("ガンツ「シグが かえってきたってな。 よくやった！」", "「つぎは 北の わかれみちを ひだり、 太陽の神殿だ。 あかりが もどったら、 でっかい たきびで いわおうぜ。」");
                    break;
                case 8:
                    yield return M.Say("ガンツ「この門の まえは おれたちが まもる。 うしろは きにするな。 まえだけ みて いってこい！」");
                    break;
                default:
                    yield return M.Say("ガンツ「しごとの あとの スープは かくべつだな。 …… おまえの おかげだ、 勇者。」");
                    break;
            }
        }

        /// <summary>第3章の おわり</summary>
        static IEnumerator GantzThanks()
        {
            yield return M.Say("ガンツ「やりやがったな……！ 森の くうきが かるくなった。 みろ、 荷車も このとおり なおったぜ。」");
            yield return M.Say("「あいつも やっと、 ゆっくり ねむれるだろう。 もとは 森を まもる やさしい ぬしだったんだ。 …… ありがとよ、 勇者。」");
            GivePotions(2);
            yield return M.Say("「れいだ、 もっていけ。 この森で とれる いちばんの やくそうだ。」（やくそうを 2こ もらった！）");
            Rumble();
            yield return M.Say("…… ゴゴゴゴゴ ……。 そのとき、 西の ほうから ひくい じひびきが きこえた！");
            yield return M.Say("ガンツ「いまのは…… 遺跡の ほうだ。 どうやら、 のんびり やすんでる ひまは なさそうだな。」");
            yield return Game.Manager.FinishChapter();
        }

        static void Rumble()
        {
            Game.Audio.Play("rumble");
            XRUtil.Haptic(true, 0.5f, 1.2f);
            XRUtil.Haptic(false, 0.5f, 1.2f);
        }

        // =====================================================================
        // オルガ：遺跡を しらべる 学者（第4章の案内役）
        // =====================================================================

        public static IEnumerator Olga(NPC npc)
        {
            if (Q.Reporting && Q.Step != QuestStep.ReportOlga)
            {
                yield return Cheer("オルガ");
                yield break;
            }
            switch (Ch)
            {
                case 1:
                case 2:
                    yield return SayAll("オルガ「わあっ、 おどろいた！ わたしは 学者の オルガ。 千年まえの みやこを しらべている ところです。」", "「この さきの 石像は、 みやこの ばんにん 『ゴーレム』。 いまは ねむっているだけ…… だと いいんですけど。」");
                    break;
                case 3:
                    yield return SayAll("オルガ「森の ほうが さわがしいですね……。 わたしは いま、 とっても だいじな ものを ほりだしている ところなんです。」", "「むかしの 勇者が のこした 『岩のオーブ』！ もう すこしで みつかりそうなんですよ。」");
                    break;
                case 4:
                    if (Q.Step == QuestStep.ReportOlga)
                    {
                        yield return OlgaThanks();
                        yield break;
                    }
                    if (Q.BossDown)
                    {
                        yield return M.Say("オルガ「あしおとが とまりました……！ 『岩のオーブ』は ひろばに のこっているはずです。 わすれずに てに とってくださいね。」");
                        break;
                    }
                    if (Q.Knows(Guides.Olga))
                    {
                        yield return M.Say("オルガ「アーチを くぐって まっすぐ すすむと、 ゴーレムの ひろばです。 つかれたら ここの たきびで やすんでくださいね。」");
                        break;
                    }
                    yield return M.Say("オルガ「あなたが 勇者さんですね！ わたしは 学者の オルガ。 この 遺跡を しらべています。」");
                    yield return M.Say("「ここは 千年まえの みやこの あと。 この さきの みちに たつ 石像は、 みやこの ばんにん 『ゴーレム』だったんです。」");
                    yield return M.Say("「ところが きのう、 『岩のオーブ』を ほりだした とたん、 かたほうが うごきだして……。 いまは だいざだけが のこっています。」");
                    yield return M.Say("「ゴーレムは オーブを まもろうと しているだけ。 でも めいれいが こわれて、 ちかづく ものを みんな てきだと おもっているんです。」");
                    yield return M.Say("「とおくから 岩を なげてきます。 たてで うけるか、 剣で くだいて！ りょううでを たたきつけた あとが チャンスですよ。」");
                    Q.Meet(Guides.Olga);
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal) yield return M.Say("オルガ「竜を たおしたんですね！ さいだんの クリスタルも、 はやく とりもどしましょう！」");
                    else yield return SayAll("オルガ「ふたつの オーブが ひびきあって、 けっかいを うちけしたんです。 りろんどおり！」", "「竜のことは、 北の とりでの レオンさんに きいてください。 ずっと 竜を 見はっているかたです。」");
                    break;
                case 6:
                    yield return SayAll("オルガ「太陽が でてこないなんて……。 でも、 ふるい ほんに てがかりが ありました！」", "「むかしの 勇者は、 月と 太陽、 ふたつの カギを つかったそうです。 月のカギは、 北東の 月の谷に あるはずです。」");
                    break;
                case 7:
                    yield return SayAll("オルガ「ふるい ほんに ありました。 太陽の神殿は、 まるごと おおきな 『日時計』。 ひかりを はねかえす ちからが あるそうです。」", "「だから、 ゼルグの おおきな 太陽も…… 剣で はねかえせるはずです！」");
                    break;
                case 8:
                    yield return SayAll("オルガ「『星のはざまでは、 おもいの つよさが ちからに なる』と、 ほんに かいてありました。」", "「だから わたしたち、 ここから おもいきり おうえんしますね！」");
                    break;
                default:
                    yield return M.Say("オルガ「この ぼうけんを ほんに まとめているんです。 だいめいは もちろん、 『星風の 勇者』！」");
                    break;
            }
        }

        /// <summary>第4章の おわり</summary>
        static IEnumerator OlgaThanks()
        {
            yield return M.Say("オルガ「みてください！ ゴーレムが だいざに もどって、 また ねむりました。 …… なんだか、 うれしそうに みえませんか？」");
            yield return M.Say("「千年も ずっと ひとりで、 みやこを まもっていたんですね。 …… おつかれさまでした、 ばんにんさん。」");
            Game.Stats.AddGold(60);
            Game.Audio.Play("coin");
            yield return M.Say("「これ、 しらべものを てつだって くれた おれいです！」（60ゴールドを もらった！）");
            Game.Fx.Flash(new Color(0.6f, 0.9f, 1f, 0.6f), 0.8f);
            Game.Audio.Play("levelup");
            yield return M.Say("そのとき ふたつの オーブが ひびきあい、 まばゆく かがやいた！");
            yield return M.Say("星の声「北の けっかいが とけました。 いきましょう、 勇者よ。 竜のもとへ――」");
            yield return M.Say("オルガ「りろんどおり…… いいえ、 それいじょうです！ とりでの レオンさんに、 はなしを きいてみてください！」");
            yield return Game.Manager.FinishChapter();
        }

        // =====================================================================
        // レオン：北のとりでの 騎士（第5章の案内役）
        // =====================================================================

        public static IEnumerator Leon(NPC npc)
        {
            if (Q.Reporting)
            {
                yield return Cheer("レオン");
                yield break;
            }
            switch (Ch)
            {
                case 1:
                case 2:
                    yield return SayAll("レオン「とまれ。 この さきは 竜の すみか。 むらさきの けっかいに とざされて、 だれも とおれない。」", "「いまは 村へ もどって、 ガルド村長の ちからに なってやってくれ。」");
                    break;
                case 3:
                    yield return SayAll("レオン「けっかいを とくには、 東の かげの森の 『森のオーブ』と、 西の 遺跡の 『岩のオーブ』が いる。」", "「まずは 東の 森だ。 きこりの ガンツが、 ちからに なってくれるだろう。」");
                    break;
                case 4:
                    yield return SayAll("レオン「もう 森のオーブを てに いれたのか！ のこるは 西の 岩のオーブだな。」", "「けっかいが とけたら、 また ここへ よってくれ。 竜との たたかいかたを おしえよう。」");
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal)
                    {
                        yield return M.Say("レオン「やったのか……！ なかまたちも、 これで やすらかに ねむれる。 さいだんの クリスタルを たのむ！」");
                        break;
                    }
                    if (Q.Knows(Guides.Leon))
                    {
                        yield return M.Say("レオン「竜は この みちを まっすぐ 北だ。 たきびで やすんで、 じゅんびを ととのえてから いくと いい。」");
                        break;
                    }
                    yield return M.Say("レオン「その オーブの ひかり……！ きみが 勇者か。 わたしは 騎士の レオン。 ここで 竜を 見はっている。」");
                    yield return M.Say("「みろ、 けっかいが きえた。 …… この さきの みちに ささった 剣や たては、 竜に やぶれた なかまたちの ものだ。」");
                    yield return M.Say("「エンバードレイクは ひのたまを つづけて はく。 たてで ふせぎながら ちかづくんだ。 かみつきの あと、 あたまが さがった ときを ねらえ。」");
                    yield return M.Say("「しっぽを ひいたら うしろへ さがれ。 HPが はんぶんを きると、 おこって はやくなるぞ。」");
                    yield return M.Say("「ここの たきびで ととのえていくと いい。 …… なかまたちの おもいも、 きみに あずける。」");
                    Q.Meet(Guides.Leon);
                    break;
                case 6:
                    yield return SayAll("レオン「竜の うしろに、 ほんとうの てきが いたとは……。」", "「月の谷へは、 うたびとの シグが ひとりで むかった。 …… もどってこない。 この さきの わかれみちを みぎだ。 たすけてやってくれ。」");
                    break;
                case 7:
                    yield return SayAll("レオン「シグを たすけて くれたそうだな。 れいを いう。」", "「太陽の神殿は、 この さきの わかれみちを ひだり。 てまえで、 神官の ヘリオが まっている。」");
                    break;
                case 8:
                    yield return M.Say("レオン「騎士の なに かけて、 この門は わたしたちが まもる。 …… かならず かえってこい、 勇者よ。」");
                    break;
                default:
                    yield return M.Say("レオン「なかまの 剣を ほこらに おさめてきた。 …… きみと ともに たたかえたことを、 ほこりに おもう。」");
                    break;
            }
        }

        // =====================================================================
        // シグ：うたの たねを さがす 吟遊詩人（第6章の案内役）
        // =====================================================================

        public static IEnumerator Sig(NPC npc)
        {
            Game.Audio.Play("lute", npc.transform.position, 0.8f);
            if (Q.Reporting && Q.Step != QuestStep.ReportSig)
            {
                yield return Cheer("シグ");
                yield break;
            }
            switch (Ch)
            {
                case 1:
                    yield return SayAll("シグ「やあ！ ぼくは シグ、 うたびとさ。 その 剣…… もしかして、 うたに なる ひと かな？」", "「村長さんが そこで まっているよ。 つえを もった、 しろい ひげの ひとさ。」");
                    break;
                case 2:
                    yield return SayAll("シグ「♪ ひかり なくした そうげんに、 ちいさな なみだが ころがった～」", "「あの こたちは クリスタルの ひかりが だいすきだったんだ。 だから さびしくて あばれるのさ。 やさしく してあげてね。」");
                    break;
                case 3:
                    yield return SayAll("シグ「♪ 森の みどりと 岩の きん、 ふたつ そろえば かべは きえ～」", "「ふるい うたの もんくさ。 ふたつの オーブの ことだね。 まずは みどりの、 森のオーブだ。」");
                    break;
                case 4:
                    yield return SayAll("シグ「♪ 石の ばんにん ゆめを みる、 まもる 人も もう いないのに～」", "「かなしい うただろう？ …… オーブは きん色だよ。 西の 門から、 まっすぐ いっておいで。」");
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal)
                    {
                        yield return M.Say("シグ「♪ 竜は ねむり、 かぜは まつ～ …… さあ、 さいだんの クリスタルを むかえに いっておいで！」");
                        break;
                    }
                    yield return SayAll("シグ「♪ 竜の めには なみだが ひとつ、 よるを みはる ばんけんよ～」", "「ふしぎな うただろう？ あの 竜も、 だれかに つかわれているのかも しれないね。」",
                        "「ぼくは こんや、 月の谷へ うたの たねを さがしに いくつもり。 あそこの 月は とびきり きれいなんだ。」");
                    break;
                case 6:
                    yield return SigThanks();
                    break;
                case 7:
                    yield return SayAll("シグ「きみの うた、 もう はんぶん できたよ！ つづきは、 太陽を とりもどしてからだね。」", "「♪ 日ばしら のぼる 神殿に、 太陽 かえす 剣ひとつ～ …… おおきな 太陽は うちかえせ、 ってことさ！」");
                    break;
                case 8:
                    yield return M.Say("シグ「うたは 星のはざままで とどくんだ。 だから ぼくは、 ここで うたいつづけるよ。 きみが かえってくるまで！」");
                    break;
                default:
                    yield return SayAll("シグ「♪ よるを こえて あさが くる、 その 手に 剣を にぎった ひとよ～」", "「…… これが きみの うたさ。 せかいじゅうで うたってくるよ！」");
                    break;
            }
        }

        /// <summary>月の谷の手前で、糸に つかまっている シグ</summary>
        public static IEnumerator SigBound(NPC npc)
        {
            if (Q.BossDown)
            {
                yield return M.Say("シグ「あっ、 糸が ゆるんできた！ 女王の いた ところに 月のカギが あるはず。 それを とれば ほどけそうだよ！」");
                yield break;
            }
            if (Q.Knows(Guides.Sig))
            {
                yield return M.Say("シグ「女王は この みちの おくだよ。 じめんが ひかったら、 すぐ えんの そとへ！ …… はやく たすけてね～！」");
                yield break;
            }
            yield return M.Say("シグ「た、 たすけて……！ …… ああ、 勇者さん！ うたの たねを さがしにきたら、 このざまさ。」");
            yield return M.Say("「ここは もう 『よるぐもの女王』の 巣なんだ。 月のカギは 女王が もっている。 たおせば、 この 糸も ほどけるはず！」");
            yield return M.Say("「きを つけて。 女王は そらから ふってくる。 じめんに ひかる えんが でたら、 すぐ そとへ にげるんだ！」");
            yield return M.Say("「糸に あたると あしが おそくなる。 たてで ふせぐか、 剣で きりはらって！ …… たのんだよ、 勇者さん！」");
            Q.Meet(Guides.Sig);
        }

        /// <summary>第6章の おわり</summary>
        static IEnumerator SigThanks()
        {
            yield return M.Say("シグ「じゆうだー！ ありがとう、 勇者さん！ あやうく くもの ばんごはんに なる ところだったよ。」");
            yield return M.Say("「おれいに、 きみの うたを つくらなくちゃ。 『♪ 月の谷に ひかる 剣～』 …… どうかな？」");
            Game.Audio.Play("chirp");
            yield return M.Say("月のカギが あわく ひかり、 ひとすじの ひかりが 西の そらへ のびていく……。");
            yield return M.Say("シグ「太陽の神殿の ほうだ……！ きっと、 もうひとつの カギが よんでるんだね。」");
            yield return M.Say("「いったん 村へ もどろう。 ぼくも、 みんなに ぶじを しらせなくちゃ！」");
            yield return Game.Manager.FinishChapter();
        }

        // =====================================================================
        // ヘリオ：太陽の神官（第7章の案内役）
        // =====================================================================

        public static IEnumerator Helio(NPC npc)
        {
            if (Q.Reporting && Q.Step != QuestStep.ReportHelio)
            {
                yield return Cheer("ヘリオ");
                yield break;
            }
            switch (Ch)
            {
                case 6:
                    yield return SayAll("ヘリオ「勇者どの……！ わたしは ヘリオ。 太陽の神殿を まもる 神官だ。」", "「よるが きてから、 かがりびが みな きえてしまった。 なかは まっくらで、 だれかの わらいごえだけが きこえるのだ。」",
                        "「月の ひかりさえ あれば、 ひそむ ものの すがたも みえよう。 さきに、 わかれみちを みぎ、 月の谷へ いってくだされ。」");
                    break;
                case 7:
                    if (Q.Step == QuestStep.ReportHelio)
                    {
                        yield return HelioThanks();
                        yield break;
                    }
                    if (Q.BossDown)
                    {
                        yield return M.Say("ヘリオ「ゼルグの けはいが きえた……！ 太陽のカギは、 まだ ひろばに あるはず。 どうか てに とってくだされ。」");
                        break;
                    }
                    if (Q.Knows(Guides.Helio))
                    {
                        yield return M.Say("ヘリオ「ゼルグの おおきな 太陽は、 剣で うちかえせる。 ひかりを、 ひかりで かえすのだ。 …… たのみます、 勇者どの。」");
                        break;
                    }
                    yield return M.Say("ヘリオ「おお、 勇者どの！ わたしは ヘリオ。 太陽の神殿を まもる 神官だ。」");
                    yield return M.Say("「月のカギの ひかりで、 ようやく みえた。 神殿を のっとったのは、 まどうしゼルグ。 常夜の王の しもべだ。」");
                    yield return M.Say("「かがりびは みな けされ、 『太陽のカギ』も うばわれてしまった。」");
                    yield return M.Say("「ゼルグは すがたを けして、 べつの ばしょに あらわれる。 あしもとが ひかったら うごきつづけること。 日ばしらが たつ。」");
                    yield return M.Say("「そして おおきな 太陽を つくりだしたら…… 剣で おもいきり うちかえすのだ！ それが ただひとつの すきになる。」");
                    Q.Meet(Guides.Helio);
                    break;
                case 8:
                    yield return M.Say("ヘリオ「月と 太陽の カギが かさなり、 剣は 星の風を まとった。 その ひかりなら、 王の 『やみの星』も うちかえせよう！」");
                    break;
                case 9:
                    yield return M.Say("ヘリオ「みなさい、 この 太陽を。 …… あたたかい。 ただ それだけの ことが、 こんなにも うれしいとは。」");
                    break;
                default:
                    yield return SayAll("ヘリオ「ここは 太陽の神殿へ つづく みち。 わたしは 神官の ヘリオ。」", "「ちかごろ、 太陽の ひかりが ひごとに よわまっている。 わるい ことの まえぶれで なければ よいのだが……。」");
                    if (Q.Step == QuestStep.Drake) yield return M.Say("「竜の すみかなら、 わかれみちを 北へ まっすぐだ。」");
                    break;
            }
        }

        /// <summary>第7章の おわり：剣が 生まれかわり、夜の門が ひらく</summary>
        static IEnumerator HelioThanks()
        {
            yield return M.Say("ヘリオ「神殿に かがりびが もどった……！ ありがとう、 勇者どの。」");
            yield return M.Say("「さあ、 ふたつの カギを かさねてみてくだされ。 月と 太陽が であうとき、 ほんとうの ひかりが うまれる。」");
            yield return M.Say("月と 太陽の カギが かさなり、 あなたの 剣に ひかりが ながれこむ……！");
            Game.Stats.SetWeapon(3);
            Game.Rig.Sword.SetTier(3);
            Game.Fx.Flash(new Color(1f, 0.95f, 0.7f, 0.8f), 1f);
            Effects.Sparkle(Game.Rig.RightHand.position, new Color(1f, 0.95f, 0.6f), 24, 0.4f);
            XRUtil.Haptic(false, 1f, 0.6f);
            Game.Audio.Play("levelup");
            yield return M.Say("剣は 『星風の剣』に うまれかわった！（こうげきりょく +26）");
            yield return M.Say("星の声「竜のすみかに、 夜の門が ひらきました。 さいごの たたかいです、 勇者よ。」");
            yield return M.Say("ヘリオ「旅で であった みなにも、 こえを かけておこう。 …… 門の まえで まっておりますぞ。」");
            yield return Game.Manager.FinishChapter();
        }

        // =====================================================================
        // ヨナばあさん：物語を かたりつぐ 語り部（これまでの おさらい・つぎに すること・物語の 本）
        // =====================================================================

        public static IEnumerator Yona(NPC npc)
        {
            if (Q.Reporting) yield return Cheer("ヨナばあさん");
            else switch (Ch)
            {
                case 1:
                    yield return SayAll("ヨナばあさん「よくきたね。 わたしは ヨナ。 この村の 物語を かたりつぐ ばあさんさ。」", "「ほこらの 剣が ぬけたんだねえ。 さあ、 物語の はじまりだ。 まずは 村長の ガルドに はなしかけておいで。」");
                    break;
                case 2:
                    if (Q.Step == QuestStep.ReportElder) yield return M.Say("ヨナばあさん「もちうさたちが おとなしく なったねえ。 ガルドに しらせておやり。 きっと つぎの ページが めくれるよ。」");
                    else yield return SayAll("ヨナばあさん「クリスタルを 竜に うばわれてから、 南の いきものたちが おびえて あばれているんだよ。」", "「南の 門を でて、 わかれみちを みぎへ。 農夫の ハンスが こまっているから、 はなしを きいておあげ。」");
                    break;
                case 3:
                    yield return SayAll("ヨナばあさん「竜は けっかいの なかに いる。 それを とく ふたつの オーブを、 むかしの 勇者は 森と 遺跡に のこしたのさ。」", "「まずは 東の 森だね。 くるった オーガも、 もとは やさしい ぬしだった。 …… しずめておやり。」");
                    break;
                case 4:
                    yield return SayAll("ヨナばあさん「森が しずまったと おもったら、 こんどは 遺跡の ゴーレムかい。 オーブは おたがいに よびあうんだねえ。」", "「西の 門から まっすぐ、 わすれられた遺跡だよ。 学者の オルガが まっている。」");
                    break;
                case 5:
                    if (Q.Step == QuestStep.Crystal) yield return M.Say("ヨナばあさん「竜を たおしたんだね。 さいだんの クリスタルを、 むかえに いっておいで。」");
                    else yield return SayAll("ヨナばあさん「ふたつの オーブが そろって、 けっかいは とけた。 いよいよ クリスタルを うばった 竜との たいけつだねえ。」", "「北の とりでに いる レオンに あってから おいき。 竜の くせを よく しっているよ。」");
                    break;
                case 6:
                    yield return SayAll("ヨナばあさん「竜を たおしたのに、 よるが きた……。 『よるの王』ノクターンが、 クリスタルを さらって いったんだね。」", "「王の いる 『星のはざま』への 門は、 月と 太陽の カギで ひらく。 むかし 王を とじこめた カギさ。」", "「月の谷は、 北の わかれみちを みぎ。 シグの こえが きこえたら、 たすけておやり。」");
                    break;
                case 7:
                    yield return SayAll("ヨナばあさん「月のカギが くらやみを てらして、 かくれていた ゼルグが みえたんだね。」", "「太陽の神殿は、 北の わかれみちを ひだり。 てまえの ヘリオに、 はなしを きくんだよ。」");
                    break;
                case 8:
                    yield return SayAll("ヨナばあさん「いよいよ さいごの 章だね。 夜の門は 竜の すみかに ひらいたよ。」", "「どんな けつまつに するかは、 あんたが きめるのさ。 …… いっておいで、 勇者。」");
                    break;
                default:
                    yield return SayAll("ヨナばあさん「めでたし、 めでたし……。 いいや、 あんたの 物語は これからさ。」", "「せかいの はしには まだ つよい まものが いる。 たからばこも 3つ あったはずだよ。 すきなところへ いっておいで。」");
                    break;
            }
            if (Q.Opened < 2) yield break;
            bool open = false;
            yield return M.Ask("「『物語の 本』を ひらくかい？ よんだ ことのある 章を、 はじめから あそびなおせるよ。」", r => open = r);
            if (open) yield return Game.Manager.ReadBook();
        }

        // =====================================================================
        // ミル：ほうき星の こぎつね（いつでも よべる 案内役）
        // =====================================================================

        /// <summary>B ボタンで よぶと、「いま 何章で、なにを・なぜ・どこで」を教えてくれる。</summary>
        public static IEnumerator AskMil()
        {
            var s = Game.Stats;
            if (Q.Finished)
            {
                yield return SayAll("ミル「せかいに あさが もどったね！ もう いそぐ ことは ないよ。」", "「村の おまつりを たのしんだら、 せかいの はしの つよい まものにも いどんでみよう！ ぼくは ずっと いっしょだよ。」");
                yield break;
            }
            yield return M.Say($"ミル「いまは {Q.Chapter.label} 『{Q.Chapter.title}』の、 {Q.Chapter.beats.Length}つの うち {Q.BeatIndex + 1}つめ！ もくてきは 『{Q.Objective}』だよ。」");
            yield return M.Say(MilReason());
            if (Q.TryGetTarget(Game.Rig.Head.position, out Goal goal))
            {
                Vector3 to = Game.Flat(goal.pos - Game.Rig.Head.position);
                yield return M.Say(to.magnitude < 9f ? $"「『{goal.name}』は すぐ そこ！ ぼくの むいている ほうを みてね。」"
                    : $"「『{goal.name}』は ここから {Compass(to)}へ {Mathf.RoundToInt(to.magnitude)}メートル。 ひかる 石が ながれる ほうへ すすもう！」");
            }
            int need = Q.AdvisedLevel;
            if (need > 0 && !Q.Reporting)
                yield return M.Say(s.Level >= need ? $"「おすすめは レベル{need}。 いまは レベル{s.Level}だから、 だいじょうぶ！ やくそうも わすれずにね。」"
                    : $"「おすすめは レベル{need}。 いまは レベル{s.Level}だから、 もうすこし モンスターと たたかって つよくなろう！」");
            yield return AskTutorial("ミル「たたかいかたも おさらいする？」");
        }

        static string MilReason()
        {
            if (Q.BossDown) return "「やったね！ おおきな ひかりが みえるでしょ？ わすれずに てに とろう！」";
            if (Q.Reporting) return $"「やったね！ {Q.Chapter.guideName}さんが しんぱいしてるよ。 はやく しらせて あげよう！」";
            switch (Q.Step)
            {
                case QuestStep.TalkElder: return "「村を まもる クリスタルが、 竜に うばわれちゃったんだ。 村長さんなら、 どうすれば いいか しってるはず！」";
                case QuestStep.CalmCute: return "「クリスタルが なくなって、 もちうさたちが おびえて あばれているんだ。 かるく あいてを して、 おちつかせて あげよう。」";
                case QuestStep.ReportElder: return "「みんな おちついたね！ 村長さんにも しらせて、 よろこばせて あげよう。」";
                case QuestStep.Ogre: return "「オーガは 『森のオーブ』の ちからで くるっちゃったんだ。 しずめて オーブを とりもどせば、 竜の けっかいを とく ちからに なるよ。」";
                case QuestStep.Golem: return "「ゴーレムの まもる 『岩のオーブ』も あわせて ふたつ そろえば、 竜の すみかの けっかいが きえるんだ。」";
                case QuestStep.Drake: return "「けっかいが きえた いまなら、 竜から クリスタルを とりもどせる！ ひのたまは たてで ふせいでね。」";
                case QuestStep.Crystal: return "「竜を たおしたね！ おくの さいだんで クリスタルが ひかってるよ。」";
                case QuestStep.Spider: return "「あさを うばった 王の ところへ いくには、 月と 太陽の カギが いるんだ。 まずは 月の谷。 シグさんも そこに いるはず！」";
                case QuestStep.Sorcerer: return "「あとは 太陽のカギだけ！ 月のカギが てらしてくれるから、 ゼルグは もう かくれられないよ。」";
                case QuestStep.King: return "「みんなの あさを とりもどす、 さいごの たたかいだよ。 こわくないって いったら うそだけど…… ぼくも いっしょに いく！」";
                default: return "「だいざの 剣を ぬけば、 物語が はじまるよ。」";
            }
        }

        static readonly string[] Winds = { "北", "北東", "東", "南東", "南", "南西", "西", "北西" };

        static string Compass(Vector3 to) => Winds[(Mathf.RoundToInt(Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg / 45f) + 8) % 8];

        // =====================================================================
        // しらべられる場所
        // =====================================================================

        public static string[] TabletLines(int i)
        {
            switch (i)
            {
                case 0: return new[] { "【石碑・いち】 むかし、 星の風が ひとつの クリスタルを はこんできた。 その ひかりの もとに ひとびとが あつまり、 村が うまれた。" };
                case 1: return new[] { "【石碑・に】 あるとき 『よるの王』が あらわれ、 せかいから あさを うばった。 ひとりの 勇者が 剣を とり、 王を 星のはざまへ とじこめた。" };
                case 2: return new[] { "【石碑・さん】 勇者は 剣を この 石に さし、 いいのこした。 『ひかりが きえかけるとき、 剣は つぎの 手を まつだろう』 と。" };
                case 3: return new[] { "【石碑・よん】 『竜が クリスタルを うばうとき、 よるの とびらが ひらきはじめる。 森と 岩の オーブで、 竜の けっかいを とけ』" };
                default:
                    return Q.Finished
                        ? new[] { "【石碑・ご】 あたらしい ほりものだ。 『星の風に はこばれてきた 勇者が、 よるの王から あさを とりもどした』", "…… これは、 あなたの 物語だ。" }
                        : new[] { "【石碑・ご】 なにも ほられていない。 …… つぎの 物語を まっている ようだ。" };
            }
        }

        public static string[] PedestalLines()
        {
            if (Q.Finished) return new[] { "星のクリスタルが、 やわらかな ひかりで 村を てらしている。" };
            return Q.Night
                ? new[] { "からっぽの 台座。 ろうそくの あかりだけが ゆれている。", "（村の みんなが、 あなたの ぶじを いのってくれている）" }
                : new[] { "星のクリスタルが おかれていた 台座だ。 つめあとが のこり、 おおきく ひびわれている。", "ろうそくと はなが そなえてある。 …… 北の 竜から クリスタルを とりもどそう。" };
        }

        public static string[] GateLines(bool east) => new[] { "門が バリケードで ふさがれている。 そとには つよい モンスターが いるようだ。",
            !Q.HasShield ? "（まずは 村長の はなしを きこう）" : east || Ch < 3 ? "（南の そうげんの じけんを かいけつすれば、 あけてもらえそうだ）" : "（東の 森の じけんを かいけつすれば、 あけてもらえそうだ）" };

        public static string[] FarmLines() => Q.Step < QuestStep.Ogre
            ? new[] { "さくが たおされ、 やさいが かじられている。 ちいさな まるい 足あとが、 西の 巣あなの ほうへ つづいている……。" }
            : new[] { "やさいが りっぱに みのっている！ さくの そばに、 ちいさな 足あとと にんじんの おすそわけが おいてある。" };

        public static string[] OrchardLines() => Q.Step < QuestStep.Ogre
            ? new[] { "りんごの かごが ひっくりかえっている。 ちいさな はがたが いっぱいだ。 いたずらモンスターが ちかくに いる！" }
            : new[] { "まっかな りんごが みのっている。 あまい かおりが する。" };

        public static string[] CartLines() => Q.Step < QuestStep.Ogre ? new[] { "きこりの ガンツの 荷車だ。 きりだした 木が つんである。" }
            : Q.Step > QuestStep.Ogre ? new[] { "ガンツの 荷車だ。 きれいに なおっている。" }
            : new[] { "こなごなに なった 荷車。 ものすごい ちからで たたきつぶされている。", "おおきな 足あとが、 森の おくへ つづいている……。" };

        public static string[] DigLines() => Q.Step < QuestStep.Golem
            ? new[] { "学者の オルガが しらべている 発掘げんば。 つちの なかで、 なにかが ほのかに ひかっている……。" }
            : new[] { "遺跡の 発掘げんば。 『岩のオーブ』が うまっていた あなが、 ぽっかり あいている。" };

        public static string[] GolemBaseLines() => Q.Step < QuestStep.Golem ? new[] { "ゴーレムの 石像だ。 ねむっているように みえる。", "…… いま、 すこし うごいた？" }
            : Q.Step > QuestStep.Golem ? new[] { "ゴーレムの 石像が、 しずかに ねむっている。 …… おつかれさま。" }
            : new[] { "石像が たっていた だいざ。 うえには だれも いない。", "四角い 足あとが、 アーチの むこうへ つづいている……。" };

        public static string[] GoblinCampLines() => new[] { "ゴブリンたちの かくれがだ。 村から ぬすまれた 荷物が つんである。", "（あしあとが あたらしい……。 ちかくに いるようだ！）" };

        /// <summary>村の地図：いまの章と 目的地</summary>
        public static string[] MapLines()
        {
            var l = new List<string>();
            var names = new List<string>();
            foreach (var g in Q.Goals())
                if (!names.Contains(g.name)) names.Add(g.name);
            l.Add($"せかいの ちずだ。 ばんごうは 章の ぶたいを しめしている。 いまは {Q.Chapter.label} 『{Q.Chapter.title}』。");
            l.Add((names.Count > 0 ? $"金の ピンは 「{string.Join("」 と 「", names)}」 を さしている。" : "") + $"（{Q.Hint}）");
            return l.ToArray();
        }

        // =====================================================================
        // たき火で やすむ
        // =====================================================================

        public static IEnumerator CampRest()
        {
            var s = Game.Stats;
            if (s.HP >= s.MaxHP && s.MP >= s.MaxMP)
            {
                SaveSystem.Save();
                yield return M.Say("ぱちぱちと 火が はぜる。 …… もう げんき いっぱいだ！（ぼうけんの きろくを つけた）");
                yield break;
            }
            yield return Game.Fx.Fade(1f, 0.8f);
            Game.Audio.Play("inn");
            yield return new WaitForSeconds(1.8f);
            s.Rest(0.6f);
            SaveSystem.Save();
            yield return Game.Fx.Fade(0f, 0.8f);
            yield return M.Say("たきびの そばで ひとやすみした。 HPと MPが かいふくした！（ぼうけんの きろくを つけた）");
        }
    }
}
