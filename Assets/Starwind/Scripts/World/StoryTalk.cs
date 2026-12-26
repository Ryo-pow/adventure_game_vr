using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 旅先で出会う人たち・案内役のミル・調べられる場所のセリフ。
    /// どの人も「ここで何が起きているか → つぎに何をすればいいか → どう戦えばいいか」を、物語の進みぐあいに合わせて話す。
    /// </summary>
    public static partial class Story
    {
        /// <summary>いま物語を進めてくれる人か（頭の上に 金の「！」が出る）</summary>
        public static bool Leads(string name)
        {
            switch (Q.Step)
            {
                case QuestStep.TalkElder: return name == "ガルド村長" || name == "セラ" && !Q.Knows(Guides.Sera);
                case QuestStep.CalmCute: return name == "ハンス" && !Q.Knows(Guides.Hans);
                case QuestStep.ReportElder: return name == "ガルド村長";
                case QuestStep.Orbs: return name == "ガンツ" && !Q.ForestOrb && !Q.Knows(Guides.Gantz) || name == "オルガ" && !Q.StoneOrb && !Q.Knows(Guides.Olga);
                case QuestStep.Drake: return name == "レオン" && !Q.Knows(Guides.Leon);
                case QuestStep.Keys: return name == "シグ" && !Q.MoonKey && !Q.Knows(Guides.Sig) || name == "ヘリオ" && !Q.SunKey && !Q.Knows(Guides.Helio);
                default: return false;
            }
        }

        static string Btn(string xr, string desk) => Game.Rig != null && Game.Rig.XRActive ? xr : desk;

        // =====================================================================
        // セラ：ほこらを まもる 巫女（むかしの物語と、勇者の役目を教えてくれる）
        // =====================================================================

        public static IEnumerator Sera(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                    yield return SayAll("セラ「わたしは セラ。 この ほこらを まもる 巫女です。 星の声が あなたを ここへ よんだのです。」", "「だいざの 剣が、 あなたの てを まっています。 さあ、 ひきぬいてください。」");
                    yield break;
                case QuestStep.TalkElder:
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
                case QuestStep.CalmCute:
                    yield return SayAll("セラ「そうげんの いきものたちは、 ひかりを うしなって おびえているだけ。 たたかって まんぞくすると、 おちつきを とりもどします。」", "「この さきの わかれみちに、 農夫の ハンスさんが います。 こまっているようですから、 はなしを きいてあげてください。」");
                    break;
                case QuestStep.ReportElder:
                    yield return M.Say("セラ「いきものたちの こえが おだやかに なりました。 村長さんにも しらせてあげてください。」");
                    break;
                case QuestStep.Orbs:
                    yield return SayAll("セラ「森のオーブと 岩のオーブは、 むかしの 勇者が 竜の けっかいを とくために のこしたもの。」", "「森の オーガも 遺跡の ゴーレムも、 その ちからに ふれて くるってしまいました。 どうか、 しずめてあげてください。」");
                    break;
                case QuestStep.Drake:
                    yield return SayAll("セラ「けっかいが とけたのですね。 …… でも、 きを つけて。 あの 竜は、 なにかに おびえているように みえるのです。」", "「まるで、 もっと おそろしい ものに しばられているような……。」");
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("セラ「竜の こえが きえました……。 さいだんの クリスタルを、 どうか とりもどしてください。」");
                    break;
                case QuestStep.Keys:
                    yield return SayAll("セラ「石碑に きざまれた 『よるの王』…… ノクターンが めざめて しまいました。」", "「むかしの 勇者は、 月と 太陽の カギで 王を 『星のはざま』に とじこめました。 その カギで、 こんどは こちらから 門を ひらくのです。」",
                        "「北の わかれみちを みぎへ いけば 月の谷、 ひだりへ いけば 太陽の神殿です。」");
                    break;
                case QuestStep.King:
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
        // ハンス：はたけを あらされた 農夫
        // =====================================================================

        public static IEnumerator Hans(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                    yield return SayAll("ハンス「ひゃあ！ …… なんだ、 ひとか。 おらは 農夫の ハンス。 はたけを あらされて まいってるだよ。」", "「たてが ないと あぶねえだ。 さきに 北の 村の 村長さんに あってきな。」");
                    break;
                case QuestStep.CalmCute:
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
                case QuestStep.ReportElder:
                    yield return SayAll("ハンス「みんな おとなしく なったなあ！ ありがとうよ、 勇者さま！」", "「さあ、 北の 村の 村長さんにも しらせてやってくれ。 きっと よろこぶだよ。」");
                    break;
                case QuestStep.Orbs:
                case QuestStep.Drake:
                case QuestStep.Crystal:
                    yield return M.Say("ハンス「ほれ、 みてくれ！ はたけが もとどおりに なっただ。 もちうさたちが てつだって くれたんだよ。」");
                    if (Q.Meet(Guides.HansGift))
                    {
                        Game.Stats.Potions = Mathf.Min(9, Game.Stats.Potions + 2);
                        Game.Stats.Notify();
                        Game.Audio.Play("chest");
                        yield return M.Say("「これは おれいだ。 はたけの すみで とれた やくそう、 もっていきな。」（やくそうを 2こ もらった！）");
                    }
                    if (Q.Step == QuestStep.Orbs) yield return M.Say("「オーブさがしなら、 東の 森の きこり ガンツか、 西の 遺跡の 学者 オルガに はなしを きくと いいだよ。」");
                    else if (Q.Step == QuestStep.Crystal) yield return M.Say("「竜を たおしただか！ さいだんの クリスタルが もどれば、 ぜんぶ もとどおりだ！」");
                    else yield return M.Say("「竜に いどむだか……。 しんぱいで、 くわが てに つかねえだ。 むりだけは すんなよ。」");
                    break;
                case QuestStep.Keys:
                    yield return SayAll("ハンス「おひさまが ねえと、 やさいが そだたねえ……。 もちうさたちも 巣あなの なかで ふるえてるだ。」", "「あさを とりもどせるのは、 勇者さま、 あんただけだ。 たのんだだよ。」");
                    break;
                case QuestStep.King:
                    yield return SayAll("ハンス「みんな 北の 夜の門へ いっただ。 おらは ここで、 かえってくる みんなの ごはんを つくって まってるだよ。」", "「だから 勇者さま、 おなかを すかせて かえってきな！」");
                    break;
                default:
                    yield return M.Say("ハンス「きょうは おまつりだ！ おらの やさいの スープ、 いっぱい くってくれよ、 勇者さま！」");
                    break;
            }
        }

        // =====================================================================
        // ガンツ：かげの森の きこり
        // =====================================================================

        public static IEnumerator Gantz(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                case QuestStep.CalmCute:
                case QuestStep.ReportElder:
                    yield return SayAll("ガンツ「ここは かげの森の いりぐち。 おまえには まだ はやい。」", "「村長の はなしを きいて、 うでを みがいてから こい。 いのちは ひとつだぞ。」");
                    break;
                case QuestStep.Orbs:
                    if (Q.ForestOrb)
                    {
                        yield return SayAll("ガンツ「やりやがったな……！ 森の くうきが かるくなった。 荷車も このとおり なおったぜ。」", "「のこるは 岩のオーブか。 村を ぬけて 西へ まっすぐ、 わすれられた遺跡だ。 学者の オルガを たずねな。」");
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
                case QuestStep.Crystal:
                    yield return M.Say("ガンツ「北の そらが しずかに なった。 …… やったんだな。 さあ、 さいだんの クリスタルを とってこい。」");
                    break;
                case QuestStep.Drake:
                    yield return SayAll("ガンツ「オーブが ふたつ そろったか！ なら、 つぎは 北の 竜だな。」", "「北の とりでに レオンって 騎士が いる。 竜の ことなら、 あいつが いちばん くわしい。」");
                    break;
                case QuestStep.Keys:
                    yield return SayAll("ガンツ「まっくらで、 木も きれやしねえ。 おれの オノは 森の ため。 おまえの 剣は、 みんなの あさの ためだろ。」", "「北の わかれみちを みぎで 月の谷、 ひだりで 太陽の神殿だ。 いってこい！」");
                    break;
                case QuestStep.King:
                    yield return M.Say("ガンツ「この門の まえは おれたちが まもる。 うしろは きにするな。 まえだけ みて いってこい！」");
                    break;
                default:
                    yield return M.Say("ガンツ「しごとの あとの スープは かくべつだな。 …… おまえの おかげだ、 勇者。」");
                    break;
            }
        }

        // =====================================================================
        // オルガ：遺跡を しらべる 学者
        // =====================================================================

        public static IEnumerator Olga(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                case QuestStep.CalmCute:
                case QuestStep.ReportElder:
                    yield return SayAll("オルガ「わあっ、 おどろいた！ この さきは あぶないですよ。 うごく いわの かいぶつが いるんです。」", "「まずは 村長さんの はなしを きいて、 じゅんびを してきてくださいね。」");
                    break;
                case QuestStep.Orbs:
                    if (Q.StoneOrb)
                    {
                        yield return SayAll("オルガ「ゴーレムが だいざに もどって、 また ねむりました。 …… なんだか、 うれしそうに みえませんか？」", "「のこるは 森のオーブですね。 村の 東、 かげの森へ。 きこりの ガンツさんが くわしいはずです。」");
                        break;
                    }
                    if (Q.Knows(Guides.Olga))
                    {
                        yield return M.Say("オルガ「アーチを くぐって まっすぐ すすむと、 ゴーレムの ひろばです。 つかれたら ここの たきびで やすんでくださいね。」");
                        break;
                    }
                    yield return M.Say("オルガ「あなたが 勇者さんですね！ わたしは 学者の オルガ。 この 遺跡を しらべています。」");
                    yield return M.Say("「ここは 千年まえの みやこの あと。 この さきの みちに たつ 石像は、 みやこの ばんにん 『ゴーレム』だったんです。」");
                    yield return M.Say("「ところが 『岩のオーブ』を ほりだした とたん、 かたほうが うごきだして……。 いまは だいざだけが のこっています。」");
                    yield return M.Say("「ゴーレムは オーブを まもろうと しているだけ。 でも めいれいが こわれて、 ちかづく ものを みんな てきだと おもっているんです。」");
                    yield return M.Say("「とおくから 岩を なげてきます。 たてで うけるか、 剣で くだいて！ りょううでを たたきつけた あとが チャンスですよ。」");
                    Q.Meet(Guides.Olga);
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("オルガ「竜を たおしたんですね！ さいだんの クリスタルも、 はやく とりもどしましょう！」");
                    break;
                case QuestStep.Drake:
                    yield return SayAll("オルガ「ふたつの オーブが ひびきあって、 けっかいを うちけしたんです。 りろんどおり！」", "「竜のことは、 北の とりでの レオンさんに きいてください。 ずっと 竜を 見はっているかたです。」");
                    break;
                case QuestStep.Keys:
                    yield return SayAll("オルガ「ふるい ほんに ありました。 太陽の神殿は、 まるごと おおきな 『日時計』。 ひかりを はねかえす ちからが あるそうです。」", "「だから、 ゼルグの おおきな 太陽も…… 剣で はねかえせるはずです！」");
                    break;
                case QuestStep.King:
                    yield return SayAll("オルガ「『星のはざまでは、 おもいの つよさが ちからに なる』と、 ほんに かいてありました。」", "「だから わたしたち、 ここから おもいきり おうえんしますね！」");
                    break;
                default:
                    yield return M.Say("オルガ「この ぼうけんを ほんに まとめているんです。 だいめいは もちろん、 『星風の 勇者』！」");
                    break;
            }
        }

        // =====================================================================
        // レオン：北のとりでの 騎士
        // =====================================================================

        public static IEnumerator Leon(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                case QuestStep.CalmCute:
                case QuestStep.ReportElder:
                    yield return SayAll("レオン「とまれ。 この さきは 竜の すみか。 むらさきの けっかいに とざされて、 だれも とおれない。」", "「いまは 村へ もどって、 ガルド村長の ちからに なってやってくれ。」");
                    break;
                case QuestStep.Orbs:
                    yield return M.Say("レオン「けっかいを とくには、 東の かげの森の 『森のオーブ』と、 西の 遺跡の 『岩のオーブ』が いる。」");
                    if (Q.ForestOrb || Q.StoneOrb) yield return M.Say(Q.ForestOrb ? "「もう 森のオーブを てに いれたのか！ のこるは 西の 岩のオーブだな。」" : "「もう 岩のオーブを てに いれたのか！ のこるは 東の 森のオーブだな。」");
                    else yield return M.Say("「けっかいが とけたら、 また ここへ よってくれ。 竜との たたかいかたを おしえよう。」");
                    break;
                case QuestStep.Drake:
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
                case QuestStep.Crystal:
                    yield return M.Say("レオン「やったのか……！ なかまたちも、 これで やすらかに ねむれる。 さいだんの クリスタルを たのむ！」");
                    break;
                case QuestStep.Keys:
                    yield return M.Say("レオン「竜の うしろに、 ほんとうの てきが いたとは……。 この さきの わかれみちを、 みぎが 月の谷、 ひだりが 太陽の神殿だ。」");
                    if (!Q.MoonKey) yield return M.Say("「月の谷へは、 うたびとの シグが ひとりで むかった。 …… もどってこない。 みつけたら たすけてやってくれ。」");
                    if (!Q.SunKey) yield return M.Say("「太陽の神殿の てまえでは、 神官の ヘリオが まっている。 はなしを きくと いい。」");
                    break;
                case QuestStep.King:
                    yield return M.Say("レオン「騎士の なに かけて、 この門は わたしたちが まもる。 …… かならず かえってこい、 勇者よ。」");
                    break;
                default:
                    yield return M.Say("レオン「なかまの 剣を ほこらに おさめてきた。 …… きみと ともに たたかえたことを、 ほこりに おもう。」");
                    break;
            }
        }

        // =====================================================================
        // シグ：うたの たねを さがす 吟遊詩人
        // =====================================================================

        public static IEnumerator Sig(NPC npc)
        {
            Game.Audio.Play("lute", npc.transform.position, 0.8f);
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                    yield return SayAll("シグ「やあ！ ぼくは シグ、 うたびとさ。 その 剣…… もしかして、 うたに なる ひと かな？」", "「村長さんが そこで まっているよ。 つえを もった、 しろい ひげの ひとさ。」");
                    break;
                case QuestStep.CalmCute:
                case QuestStep.ReportElder:
                    yield return SayAll("シグ「♪ ひかり なくした そうげんに、 ちいさな なみだが ころがった～」", "「あの こたちは クリスタルの ひかりが だいすきだったんだ。 だから さびしくて あばれるのさ。 やさしく してあげてね。」");
                    break;
                case QuestStep.Orbs:
                    yield return SayAll("シグ「♪ 森の みどりと 岩の きん、 ふたつ そろえば かべは きえ～」", "「ふるい うたの もんくさ。 東の 森と 西の 遺跡、 ふたつの オーブの ことだね。」", "「ぼくは ちかいうちに、 月の谷へ うたの たねを さがしに いくつもり。 あそこの 月は とびきり きれいなんだ。」");
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("シグ「♪ 竜は ねむり、 かぜは まつ～ …… さあ、 さいだんの クリスタルを むかえに いっておいで！」");
                    break;
                case QuestStep.Drake:
                    yield return SayAll("シグ「♪ 竜の めには なみだが ひとつ、 よるを みはる ばんけんよ～」", "「ふしぎな うただろう？ あの 竜も、 だれかに つかわれているのかも しれないね。」");
                    break;
                case QuestStep.Keys:
                    yield return M.Say("シグ「じゆうだー！ ありがとう、 勇者さん！ きみの うたを つくらなくちゃ！」");
                    if (!Q.SunKey) yield return M.Say("「のこるは 太陽のカギだね。 わかれみちまで もどって、 こんどは ひだり。 神官の ヘリオさんが いるはずさ。」");
                    break;
                case QuestStep.King:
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

        // =====================================================================
        // ヘリオ：太陽の神官
        // =====================================================================

        public static IEnumerator Helio(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.Keys:
                    if (Q.SunKey)
                    {
                        yield return M.Say("ヘリオ「神殿に かがりびが もどった……！ ありがとう、 勇者どの。」");
                        if (!Q.MoonKey) yield return M.Say("「のこるは 月のカギ。 わかれみちを こんどは みぎ、 月の谷へ。 うたびとが ひとり、 さきに むかったと きいている。」");
                        break;
                    }
                    if (Q.Knows(Guides.Helio))
                    {
                        yield return M.Say("ヘリオ「ゼルグの おおきな 太陽は、 剣で うちかえせる。 ひかりを、 ひかりで かえすのだ。 …… たのみます、 勇者どの。」");
                        break;
                    }
                    yield return M.Say("ヘリオ「おお、 勇者どの！ わたしは ヘリオ。 太陽の神殿を まもる 神官だ。」");
                    yield return M.Say("「よるが きた ばん、 まどうしゼルグが 神殿を のっとった。 常夜の王に つかえ、 太陽の ちからを よこどりしようと しているのだ。」");
                    yield return M.Say("「かがりびは みな けされ、 『太陽のカギ』も うばわれてしまった。」");
                    yield return M.Say("「ゼルグは すがたを けして うしろに まわる。 あしもとが ひかったら うごきつづけること。 日ばしらが たつ。」");
                    yield return M.Say("「そして おおきな 太陽を つくりだしたら…… 剣で おもいきり うちかえすのだ！ それが ただひとつの すきになる。」");
                    Q.Meet(Guides.Helio);
                    break;
                case QuestStep.King:
                    yield return M.Say("ヘリオ「月と 太陽の カギが かさなり、 剣は 星の風を まとった。 その ひかりなら、 王の 『やみの星』も うちかえせよう！」");
                    break;
                case QuestStep.Done:
                    yield return M.Say("ヘリオ「みなさい、 この 太陽を。 …… あたたかい。 ただ それだけの ことが、 こんなにも うれしいとは。」");
                    break;
                default:
                    yield return SayAll("ヘリオ「ここは 太陽の神殿へ つづく みち。 わたしは 神官の ヘリオ。」", "「ちかごろ、 太陽の ひかりが ひごとに よわまっている。 わるい ことの まえぶれで なければ よいのだが……。」");
                    if (Q.Step == QuestStep.Drake) yield return M.Say("「竜の すみかなら、 わかれみちを 北へ まっすぐだ。」");
                    break;
            }
        }

        // =====================================================================
        // ヨナばあさん：物語を かたりつぐ 語り部（これまでの おさらいと、つぎに すること）
        // =====================================================================

        public static IEnumerator Yona(NPC npc)
        {
            switch (Q.Step)
            {
                case QuestStep.DrawSword:
                case QuestStep.TalkElder:
                    yield return SayAll("ヨナばあさん「よくきたね。 わたしは ヨナ。 この村の 物語を かたりつぐ ばあさんさ。」", "「ほこらの 剣が ぬけたんだねえ。 さあ、 物語の はじまりだ。 まずは 村長の ガルドに はなしかけておいで。」");
                    break;
                case QuestStep.CalmCute:
                    yield return SayAll("ヨナばあさん「クリスタルを 竜に うばわれてから、 南の いきものたちが おびえて あばれているんだよ。」", "「南の 門を でて、 わかれみちを みぎへ。 農夫の ハンスが こまっているから、 はなしを きいておあげ。」");
                    break;
                case QuestStep.ReportElder:
                    yield return M.Say("ヨナばあさん「もちうさたちが おとなしく なったねえ。 ガルドに しらせておやり。 きっと つぎの ページが めくれるよ。」");
                    break;
                case QuestStep.Orbs:
                    yield return SayAll("ヨナばあさん「竜は けっかいの なかに いる。 それを とく ふたつの オーブを、 むかしの 勇者は 森と 遺跡に のこしたのさ。」",
                        Q.ForestOrb ? "「森のオーブは もう あるね。 のこりは 西の 門から まっすぐ、 わすれられた遺跡だよ。」"
                            : Q.StoneOrb ? "「岩のオーブは もう あるね。 のこりは 東の 門から まっすぐ、 かげの森だよ。」"
                            : "「東の 門から 森へ、 西の 門から 遺跡へ。 どちらからでも いいけれど、 わたしなら 森から いくね。」");
                    break;
                case QuestStep.Crystal:
                    yield return M.Say("ヨナばあさん「竜を たおしたんだね。 さいだんの クリスタルを、 もとの ばしょへ つれてかえっておいで。」");
                    break;
                case QuestStep.Drake:
                    yield return SayAll("ヨナばあさん「ふたつの オーブが そろって、 けっかいは とけた。 いよいよ クリスタルを うばった 竜との たいけつだねえ。」", "「北の とりでに いる レオンに あってから おいき。 竜の くせを よく しっているよ。」");
                    break;
                case QuestStep.Keys:
                    yield return SayAll("ヨナばあさん「竜を たおしたのに、 よるが きた……。 『よるの王』ノクターンが、 クリスタルを さらって いったんだね。」", "「王の いる 『星のはざま』への 門は、 月と 太陽の カギで ひらく。 むかし 王を とじこめた カギさ。」",
                        Q.MoonKey ? "「月のカギは もう あるね。 のこりは 北の わかれみちを ひだり、 太陽の神殿だよ。」"
                            : Q.SunKey ? "「太陽のカギは もう あるね。 のこりは 北の わかれみちを みぎ、 月の谷だよ。」"
                            : "「北の わかれみちを、 みぎで 月の谷、 ひだりで 太陽の神殿。 てまえに ひとが いるから、 はなしを きくんだよ。」");
                    break;
                case QuestStep.King:
                    yield return SayAll("ヨナばあさん「いよいよ さいごの ページだね。 夜の門は 竜の すみかに ひらいたよ。」", "「どんな けつまつに するかは、 あんたが きめるのさ。 …… いっておいで、 勇者。」");
                    break;
                default:
                    yield return SayAll("ヨナばあさん「めでたし、 めでたし……。 いいや、 あんたの 物語は これからさ。」", "「せかいの はしには まだ つよい まものが いる。 たからばこも 3つ あったはずだよ。 すきなところへ いっておいで。」");
                    break;
            }
        }

        // =====================================================================
        // ミル：ほうき星の こぎつね（いつでも よべる 案内役）
        // =====================================================================

        /// <summary>B ボタンで よぶと、「なにを・なぜ・どこで」を教えてくれる。</summary>
        public static IEnumerator AskMil()
        {
            var s = Game.Stats;
            if (Q.Finished)
            {
                yield return SayAll("ミル「せかいに あさが もどったね！ もう いそぐ ことは ないよ。」", "「村の おまつりを たのしんだら、 せかいの はしの つよい まものにも いどんでみよう！ ぼくは ずっと いっしょだよ。」");
                yield break;
            }
            yield return M.Say($"ミル「いまの もくてきは 『{Q.Objective.Split('　')[0]}』 だよ！」");
            yield return M.Say(MilReason());
            if (Q.TryGetTarget(Game.Rig.Head.position, out Goal goal))
            {
                Vector3 to = Game.Flat(goal.pos - Game.Rig.Head.position);
                yield return M.Say(to.magnitude < 9f ? $"「『{goal.name}』は すぐ そこ！ ぼくの むいている ほうを みてね。」"
                    : $"「『{goal.name}』は ここから {Compass(to)}へ {Mathf.RoundToInt(to.magnitude)}メートル。 ひかる 石が ながれる ほうへ すすもう！」");
            }
            int need = Q.AdvisedLevel;
            if (need > 0)
                yield return M.Say(s.Level >= need ? $"「おすすめは レベル{need}。 いまは レベル{s.Level}だから、 だいじょうぶ！ やくそうも わすれずにね。」"
                    : $"「おすすめは レベル{need}。 いまは レベル{s.Level}だから、 もうすこし モンスターと たたかって つよくなろう！」");
            yield return AskTutorial("ミル「たたかいかたも おさらいする？」");
        }

        static string MilReason()
        {
            switch (Q.Step)
            {
                case QuestStep.TalkElder: return "「村を まもる クリスタルが、 竜に うばわれちゃったんだ。 村長さんなら、 どうすれば いいか しってるはず！」";
                case QuestStep.CalmCute: return "「クリスタルが なくなって、 もちうさたちが おびえて あばれているんだ。 かるく あいてを して、 おちつかせて あげよう。」";
                case QuestStep.ReportElder: return "「みんな おちついたね！ 村長さんに しらせたら、 竜の ところへ いく ほうほうを おしえて くれるよ。」";
                case QuestStep.Orbs: return "「竜の すみかは けっかいで とおれないんだ。 森と 岩、 ふたつの オーブが あれば けっかいが きえるよ。」";
                case QuestStep.Drake: return "「けっかいが きえた いまなら、 竜から クリスタルを とりもどせる！ ひのたまは たてで ふせいでね。」";
                case QuestStep.Crystal: return "「竜を たおしたね！ おくの さいだんで クリスタルが ひかってるよ。」";
                case QuestStep.Keys: return "「常夜の王 ノクターンが、 せかいから あさを うばったんだ。 月と 太陽の カギが そろえば、 王の ところへ いけるよ。」";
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

        public static string[] GateLines() => new[] { "門が バリケードで ふさがれている。 そとには つよい モンスターが いるようだ。", Q.HasShield ? "（いたずらモンスターを なだめて、 村長に ほうこくすれば あけてもらえそうだ）" : "（まずは 村長の はなしを きこう）" };

        public static string[] FarmLines() => Q.Step < QuestStep.Orbs
            ? new[] { "さくが たおされ、 やさいが かじられている。 ちいさな まるい 足あとが、 西の 巣あなの ほうへ つづいている……。" }
            : new[] { "やさいが りっぱに みのっている！ さくの そばに、 ちいさな 足あとと にんじんの おすそわけが おいてある。" };

        public static string[] OrchardLines() => Q.Step < QuestStep.Orbs
            ? new[] { "りんごの かごが ひっくりかえっている。 ちいさな はがたが いっぱいだ。 いたずらモンスターが ちかくに いる！" }
            : new[] { "まっかな りんごが みのっている。 あまい かおりが する。" };

        public static string[] CartLines() => Q.ForestOrb
            ? new[] { "ガンツの 荷車だ。 きれいに なおっている。" }
            : new[] { "こなごなに なった 荷車。 ものすごい ちからで たたきつぶされている。", "おおきな 足あとが、 森の おくへ つづいている……。" };

        public static string[] DigLines() => new[] { "遺跡の 発掘げんば。 『岩のオーブ』が うまっていた あなが、 ぽっかり あいている。" };

        public static string[] GolemBaseLines() => Q.StoneOrb
            ? new[] { "ゴーレムの 石像が、 しずかに ねむっている。" }
            : new[] { "石像が たっていた だいざ。 うえには だれも いない。", "四角い 足あとが、 アーチの むこうへ つづいている……。" };

        public static string[] GoblinCampLines() => new[] { "ゴブリンたちの かくれがだ。 村から ぬすまれた 荷物が つんである。", "（あしあとが あたらしい……。 ちかくに いるようだ！）" };

        /// <summary>村の地図：いまの目的地と、各地のようす</summary>
        public static string[] MapLines()
        {
            var l = new List<string>();
            string goals = "";
            foreach (var g in Q.Goals()) goals += (goals == "" ? "" : "」 と 「") + g.name;
            l.Add(goals == "" || Q.Step == QuestStep.CalmCute ? $"せかいの ちずだ。 （つぎの もくてき： {Q.Objective}）" : $"せかいの ちずだ。 金の ピンは 「{goals}」 を さしている。");
            l.Add($"（{Q.Hint}）");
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
