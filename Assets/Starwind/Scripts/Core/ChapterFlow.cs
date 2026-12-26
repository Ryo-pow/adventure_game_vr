using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 章の切りかわり：タイトル → 章の はじまりのページ → 冒険 → 章の おわりのページ → つぎの章。
    /// 案内役との会話の最後などから FinishChapter を呼ぶと、つぎの章へ進む。
    /// 章は いつも「暗転 → したく（ボスや景色を置きなおす・全回復・記録）→ ページ → はじめの会話」の順に始まる。
    /// </summary>
    public partial class GameManager
    {
        /// <summary>タイトルや 章のページを見ている間（時間をはからず、BGM は 物語の本の曲になる）</summary>
        public bool Reading { get; private set; }
        float hush; // この時刻まで BGM を鳴らさない（章の はじまりと おわりの 短い曲を きかせる）

        // =====================================================================
        // タイトル
        // =====================================================================

        IEnumerator TitleScene(bool loaded)
        {
            Reading = true;
            Game.Fx.SetBlack(1f);
            yield return new WaitForSeconds(0.6f);
            StartCoroutine(Game.Fx.Fade(0f, 2f));
            TitleCard.Show("星風の勇者\n<size=46>～ Starwind Quest VR ～</size>", loaded ? 3.4f : 5f);
            yield return new WaitForSeconds(loaded ? 3.5f : 5.1f);
            if (loaded)
            {
                yield return TitleMenu();
                yield break;
            }
            yield return Game.Fx.Fade(1f, 0.8f);
            yield return OpenChapter();
        }

        IEnumerator TitleMenu()
        {
            var q = Game.Quest;
            while (true)
            {
                int pick = 0;
                var rows = new List<StoryBook.Row>
                {
                    new StoryBook.Row { main = "つづきから", sub = $"{q.Chapter.label}　レベル{Game.Stats.Level}", detail = $"「{q.Chapter.title}」\nつぎの もくてき： {q.Objective}" },
                    new StoryBook.Row { main = "章を えらぶ", detail = "いちど ひらいた 章を、 はじめから あそべます\nレベルと もちものは そのまま です" },
                    new StoryBook.Row { main = "はじめから", detail = "あたらしい ぼうけんを はじめます\n（いまの きろくは きえます）" },
                };
                yield return StoryBook.Choose("星風の勇者", 104, "～ Starwind Quest VR ～", rows, 0, false, r => pick = r);
                if (pick == 0)
                {
                    yield return ContinueStory();
                    yield break;
                }
                if (pick == 1)
                {
                    Chapter c = null;
                    yield return StoryBook.ChooseChapter(r => c = r);
                    if (c == null) continue;
                    yield return StartFrom(c);
                    yield break;
                }
                bool sure = false;
                yield return StoryBook.Confirm("さいしょから はじめますか？", "いまの ぼうけんの きろくは きえます", "はじめから", r => sure = r);
                if (!sure) continue;
                yield return NewGame();
                yield break;
            }
        }

        /// <summary>つづきから。章を はじめたばかりなら、章のページから 読みなおす。</summary>
        IEnumerator ContinueStory()
        {
            if (Game.Quest.AtChapterStart)
            {
                yield return Game.Fx.Fade(1f, 0.8f);
                yield return OpenChapter();
                yield break;
            }
            Reading = false;
            Game.Msg.Log("ぼうけんの きろくを よみこんだ。 おかえりなさい、 勇者よ。");
            Game.Toast.Begin(true); // 章と もくてきを 思い出せるように
            StartCoroutine(WelcomeBack());
        }

        IEnumerator WelcomeBack()
        {
            yield return new WaitForSeconds(8f);
            Game.Guide.Talk($"おかえり！ まよったら {(Game.Rig.XRActive ? "Bボタン" : "Xキー")}で ぼくに きいてね！", 5f);
        }

        IEnumerator NewGame()
        {
            yield return Game.Fx.Fade(1f, 1f);
            SaveSystem.Delete();
            var d = new SaveData();
            Game.Stats.LoadFrom(d);
            Game.Quest.LoadFrom(d);
            ChestMask = 0;
            Game.World.RestoreChests();
            yield return OpenChapter();
        }

        // =====================================================================
        // 章の はじまりと おわり
        // =====================================================================

        /// <summary>語り部ヨナの「物語の本」。えらんだ章の はじめから やりなおせる。</summary>
        public IEnumerator ReadBook()
        {
            Game.Msg.EndDialogue();
            Chapter c = null;
            yield return StoryBook.ChooseChapter(r => c = r);
            if (c != null) yield return StartFrom(c);
        }

        /// <summary>その章の はじめから 遊ぶ（レベルと もちものは そのまま）。</summary>
        IEnumerator StartFrom(Chapter c)
        {
            Reading = true;
            yield return Game.Fx.Fade(1f, 1f);
            Game.Quest.JumpTo(c);
            yield return OpenChapter();
        }

        /// <summary>いまの章を おえて、つぎの章へ。</summary>
        public IEnumerator FinishChapter()
        {
            var q = Game.Quest;
            var c = q.Chapter;
            Game.Msg.EndDialogue();
            Reading = true;
            hush = Time.time + 4.5f;
            Game.Audio.Play("clear");
            yield return Game.Fx.Fade(1f, 1.6f);
            var record = q.Record;
            int level = Game.Stats.Level;
            q.Advance(Chapters.After(c).first);
            SetTheStage(); // 先に つぎの章の記録をつける。おわりのページで やめても、つづきは つぎの章から
            yield return StoryBook.Ending(c, record, level);
            yield return OpenChapter(true);
        }

        /// <summary>暗転している間に呼ぶ。章のページ → 明るくなって、はじめの会話。</summary>
        IEnumerator OpenChapter(bool ready = false)
        {
            var c = Game.Quest.Chapter;
            Reading = true;
            if (!ready) SetTheStage();
            yield return Resources.UnloadUnusedAssets(); // 前の章で使い終わったモデルを かたづける
            hush = Time.time + 5f;
            yield return StoryBook.Opening(c);
            Reading = false;
            if (Game.Quest.Finished) Game.World.GatherVillagers();
            yield return Game.Fx.Fade(0f, Game.Quest.Finished ? 2f : 1.4f);
            if (Game.Quest.Finished) yield return Epilogue();
            else yield return Story.Opening(c);
            Game.Toast.Begin(true);
        }

        /// <summary>いまの章に合わせて、ボスや景色・装備・立つ場所を ととのえて、記録する。</summary>
        void SetTheStage()
        {
            var q = Game.Quest;
            var rig = Game.Rig;
            q.Record = new ChapterRecord { startLevel = Game.Stats.Level };
            Game.World.SetStage();
            Game.World.ForgetTalks();
            foreach (var s in Game.World.Spawners) s.ResetAll();
            rig.Sword.SetTier(Game.Stats.WeaponTier);
            rig.Shield.SetTier(Game.Stats.ShieldTier);
            ApplyEquipment();
            Game.Stats.FullRestore();
            rig.ClearSlow();
            rig.TeleportTo(q.HasSword ? Game.World.ElderFront : Game.World.ShrineSpawn, 0f);
            Game.Guide.Sync();
            SaveSystem.Save();
        }

        // =====================================================================
        // エピローグ
        // =====================================================================

        IEnumerator Epilogue()
        {
            yield return Story.VillageThanks();
            Game.Msg.EndDialogue();
            Game.Audio.Play("levelup");
            TitleCard.Show("～ THE END ～\n<size=50>そして あなたは 伝説に なった</size>", 7f);
            for (int i = 0; i < 14; i++) // 花吹雪
            {
                Vector3 p = Game.Rig.Head.position + new Vector3(Random.Range(-3f, 3f), Random.Range(-0.3f, 1f), Random.Range(0.5f, 4f));
                Effects.Sparkle(p, i % 2 == 0 ? new Color(1f, 0.85f, 0.35f) : new Color(0.55f, 0.85f, 1f), 6, 0.5f);
                yield return new WaitForSeconds(0.5f);
            }
            yield return Game.Fx.Fade(1f, 1f);
            Game.World.ReturnVillagers();
            yield return Game.Fx.Fade(0f, 1f);
            yield return Game.Msg.Say("（このあとも じゆうに ぼうけんを つづけられます。 ヨナばあさんの 『物語の 本』で、 すきな 章を あそびなおすことも できます）");
        }
    }
}
