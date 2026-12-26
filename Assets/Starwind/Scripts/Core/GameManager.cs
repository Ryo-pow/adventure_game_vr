using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// ゲーム全体の進行：起動時の組み立て、会話、戦闘結果、レベルアップ、やられたときの復活、エンディング。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public int ChestMask;
        public bool PlayerDown { get; private set; }

        InteractPrompt prompt;
        bool busy;
        /// <summary>会話やイベントの最中か</summary>
        public bool Busy => busy;
        float lastEncounter = -99f, nextBarrierMsg, nextBoundsMsg;

        void Awake()
        {
            if (Game.Manager != null && Game.Manager != this)
            {
                Destroy(gameObject);
                return;
            }
            Game.Manager = this;
            Time.fixedDeltaTime = 1f / 72f;
            CleanupScene();

            GameInput.Init();
            Game.Stats = new PlayerStats();
            Game.Quest = new Quest();
            var save = SaveSystem.Load();
            if (save != null)
            {
                Game.Stats.LoadFrom(save);
                Game.Quest.LoadFrom(save);
                ChestMask = save.chestMask;
            }

            Game.Audio = AudioFX.Create();
            var world = new GameObject("World").AddComponent<World>();
            Game.World = world;
            world.Build();

            // はじめての冒険は ほこらから、つづきは 村から
            Game.Rig = VRRig.Create(Game.Quest.HasSword ? world.SpawnPoint : world.ShrineSpawn, 0f);
            Game.Rig.Sword.SetTier(Game.Stats.WeaponTier);
            Game.Rig.Shield.SetTier(Game.Stats.ShieldTier);
            ApplyEquipment();
            Game.Fx = ScreenFX.Create(Game.Rig.Cam);
            Game.Msg = MessageWindow.Create();
            WristHUD.Create();
            QuestBeacon.Create();
            prompt = InteractPrompt.Create();
            Game.Guide = StarGuide.Create();
            Game.Toast = QuestToast.Create();

            world.BuildActors();
            StartCoroutine(Intro(save != null));
        }

        /// <summary>テンプレートのシーンに最初からあるカメラやライトを消す。</summary>
        static void CleanupScene()
        {
            foreach (var cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
                Destroy(cam.gameObject);
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) Destroy(l.gameObject);
        }

        IEnumerator Intro(bool loaded)
        {
            bool prologue = !Game.Quest.HasSword;
            if (prologue)
            {
                busy = true; // 声が語り終わるまで動けない
                Game.Rig.InputLocked = true;
            }
            Game.Fx.SetBlack(1f);
            yield return new WaitForSeconds(0.6f);
            StartCoroutine(Game.Fx.Fade(0f, 2f));
            TitleCard.Show("星風の勇者\n<size=46>～ Starwind Quest VR ～</size>", 5f);
            yield return new WaitForSeconds(5.2f);
            if (prologue)
            {
                busy = false;
                PlayScene(Story.Prologue());
                Game.Toast.Begin(true);
            }
            else if (loaded)
            {
                Game.Msg.Log("ぼうけんの きろくを よみこんだ。 おかえりなさい、 勇者よ。");
                Game.Toast.Begin(true); // つづきから：章と もくてきを 思い出せるように
                yield return new WaitForSeconds(8f);
                Game.Guide.Talk($"おかえり！ まよったら {(Game.Rig.XRActive ? "Bボタン" : "Xキー")}で ぼくに きいてね！", 5f);
            }
        }

        /// <summary>物語の進みぐあいに合わせて、剣と盾を持たせる。</summary>
        public void ApplyEquipment()
        {
            Game.Rig.Sword.gameObject.SetActive(Game.Quest.HasSword);
            Game.Rig.Shield.gameObject.SetActive(Game.Quest.HasShield);
        }

        void Update()
        {
            if (Game.Rig == null) return;
            UpdateInteraction();
            UpdateZones();
            Game.World.UpdateAtmosphere(Game.Rig.Head.position, Time.deltaTime);
            Game.World.UpdateRoads(Time.deltaTime);
        }

        // =====================================================================
        // 会話・調べる
        // =====================================================================

        void UpdateInteraction()
        {
            if (busy || PlayerDown)
            {
                prompt.Hide();
                return;
            }
            var head = Game.Rig.Head;
            Vector3 fwd = Game.Flat(head.forward).normalized;
            Interactable best = null;
            float bestD = 999f;
            foreach (var it in Interactable.All)
            {
                if (it == null || !it.CanInteract) continue;
                Vector3 to = Game.Flat(it.transform.position - head.position);
                float d = to.magnitude;
                if (d > it.Range || d >= bestD) continue;
                if (d > 0.8f && Vector3.Dot(fwd, to / d) < 0.2f) continue;
                best = it;
                bestD = d;
            }
            // まよったら いつでも ミルに聞ける（戦っている間は できない）
            if (GameInput.Cancel.WasPressedThisFrame() && Game.Quest.HasSword)
            {
                if (Enemy.NearestFoe(head.position, 14f) == null) PlayScene(Story.AskMil());
                else Game.Guide.Talk("いまは たたかいに しゅうちゅう！", 2.5f, true);
                return;
            }
            if (best == null)
            {
                prompt.Hide();
                return;
            }
            if (Game.Toast.ShowingQuest) prompt.Hide(); // もくてきの お知らせを 先に読ませる（話すことは できる）
            else prompt.Show(best);
            if (GameInput.Interact.WasPressedThisFrame())
            {
                Game.Audio.Play("blip", null, 0.6f);
                PlayScene(best.Interact());
            }
        }

        /// <summary>会話やイベントを流す。その間は移動・攻撃を止める。</summary>
        public void PlayScene(IEnumerator scene)
        {
            if (!busy) StartCoroutine(RunScene(scene));
        }

        IEnumerator RunScene(IEnumerator scene)
        {
            busy = true;
            prompt.Hide();
            Game.Rig.InputLocked = true;
            yield return scene;
            Game.Msg.EndDialogue();
            Game.Rig.InputLocked = false;
            busy = false;
        }

        // =====================================================================
        // エリア判定（結界・世界の端・BGM・ボス戦開始）
        // =====================================================================

        public bool IsSafeZone(Vector3 p) => busy || World.InSafeArea(p, 0f); // 会話中もおそわれない

        void UpdateZones()
        {
            var rig = Game.Rig;
            Vector3 head = rig.Head.position;
            float r = Game.Flat(head).magnitude;
            float lairDist = Game.FlatDistance(head, World.LairCenter);

            if (head.z > World.FinalZone) // 星のはざま：足場から落ちない
            {
                Vector3 off = Game.Flat(head - World.FinalCenter);
                if (off.magnitude > World.FinalRadius - 1f) rig.Push(-off.normalized * (off.magnitude - World.FinalRadius + 1.1f));
                Game.Audio.PlayMusic(PlayerDown || !Fighting(Game.World.King) ? null : "final");
                return;
            }

            if (r > World.WorldRadius && lairDist > World.LairRadius)
            {
                rig.Push(-Game.Flat(head).normalized * (r - World.WorldRadius + 0.1f));
                if (Time.time > nextBoundsMsg)
                {
                    nextBoundsMsg = Time.time + 5f;
                    Game.Msg.Log("けわしい やまに はばまれて すすめない。");
                }
            }

            bool canEnter = Game.Quest.LairOpen;
            Game.World.SetBarrierOpen(canEnter);
            if (!canEnter && lairDist < World.LairRadius + 1f)
            {
                Vector3 dir = Game.Flat(head - World.LairCenter).normalized;
                rig.Push(dir * (World.LairRadius + 1.5f - lairDist));
                if (Time.time > nextBarrierMsg)
                {
                    nextBarrierMsg = Time.time + 4f;
                    Game.Msg.Log("けっかいに おしかえされた！（森のオーブと 岩のオーブが ひつようだ）");
                    Game.Audio.Play("block");
                    Game.Fx.Flash(new Color(0.6f, 0.2f, 1f, 0.5f));
                }
            }

            bool bossDefeated = Game.Quest.BossDefeated;
            string track;
            if (PlayerDown) track = null;
            else if (!bossDefeated && canEnter && lairDist < World.LairRadius + 6f) track = "boss";
            else if (AnyBossFight()) track = "boss";
            else if (!Game.Quest.Finished && !World.InCamp(head, 0f) && (Near(head, World.MoonCenter) || Near(head, World.SunCenter) || head.x > 48f || head.x < -48f || lairDist < World.LairRadius + 14f)) track = "danger";
            else if ((r < World.VillageRadius + 3f || World.InCamp(head, 0f)) && !Game.Quest.Night) track = "village";
            else track = Game.Quest.Night ? "night" : "field";
            Game.Audio.PlayMusic(track);
        }

        static bool Near(Vector3 p, Vector3 c) => Game.FlatDistance(p, c) < World.ArenaRadius + 12f;

        static bool AnyBossFight()
        {
            foreach (var b in Game.World.AllBosses())
                if (Fighting(b)) return true;
            return false;
        }

        static bool Fighting(Enemy e) => e != null && e.IsEngaged && !e.IsDead;

        // =====================================================================
        // 戦闘
        // =====================================================================

        public void AnnounceEncounter(Enemy e)
        {
            Game.Guide.OnEncounter(e);
            if (e.Def.tier == MonsterTier.Boss)
            {
                Game.Msg.Log(e == Game.World.King ? $"{e.Def.name}が せかいの うんめいを かけて いどんでくる！" : $"だいちが ふるえる……！ {e.Def.name}が たちはだかった！");
                Game.Audio.Play("roar", e.transform.position, 1f);
                XRUtil.Haptic(true, 0.7f, 0.4f);
                XRUtil.Haptic(false, 0.7f, 0.4f);
                BossBar.Show(e);
            }
            else if (Time.time - lastEncounter > 2.5f)
            {
                switch (e.Def.tier)
                {
                    case MonsterTier.Cute:
                        Game.Msg.Log($"{e.Def.name}が ぴょこんと とびだしてきた！");
                        Game.Audio.Play("cute", e.transform.position, 0.8f);
                        break;
                    case MonsterTier.Weak:
                        Game.Msg.Log($"{e.Def.name}が おそるおそる たちむかってきた！");
                        Game.Audio.Play("cute", e.transform.position, 0.6f);
                        break;
                    case MonsterTier.Strong:
                        Game.Msg.Log($"ただならぬ けはい……！ {e.Def.name}が あらわれた！");
                        Game.Audio.Play("roar", e.transform.position, 0.9f);
                        break;
                    case MonsterTier.Scary:
                        Game.Msg.Log($"やみの なかから {e.Def.name}が おそいかかってきた！");
                        Game.Audio.Play("roar", e.transform.position, 0.6f);
                        break;
                    default:
                        Game.Msg.Log($"{e.Def.name}が あらわれた！");
                        Game.Audio.Play("encounter");
                        break;
                }
            }
            lastEncounter = Time.time;
        }

        public void DamagePlayer(int atk, string source, bool blocked, Vector3 from)
        {
            if (PlayerDown || busy) return;
            int dmg = Combat.EnemyDamage(atk);
            if (blocked)
            {
                dmg = Mathf.RoundToInt(dmg * 0.2f);
                Game.Rig.Shield.OnBlock(Game.Rig.Shield.Center);
                Game.Msg.Log(dmg > 0 ? $"{source}の こうげき！ たてで うけとめた！ {dmg}の ダメージ。" : $"{source}の こうげき！ たてで ふせいだ！");
            }
            else
            {
                Game.Msg.Log($"{source}の こうげき！ あなたは {dmg}の ダメージを うけた！");
                Game.Fx.Flash(new Color(1f, 0f, 0f, 0.45f));
                Game.Audio.Play("hurt");
                XRUtil.Haptic(true, 1f, 0.25f);
                XRUtil.Haptic(false, 1f, 0.25f);
            }
            if (dmg > 0) Game.Stats.TakeDamage(dmg);
            if (Game.Stats.HP <= 0) StartCoroutine(PlayerDeath());
        }

        IEnumerator PlayerDeath()
        {
            PlayerDown = true;
            Game.Rig.InputLocked = true;
            Game.Msg.Log("あなたは ちからつきた…");
            Game.Audio.Play("death");
            Game.Audio.PlayMusic(null);
            yield return Game.Fx.Fade(1f, 2f);

            bool final = Game.Rig.Head.position.z > World.FinalZone;
            int lost = final ? 0 : Game.Stats.Gold / 2;
            Game.Stats.SpendGold(lost);
            Game.Stats.FullRestore();
            Game.Rig.ClearSlow();
            GroundMark.ClearAll();
            foreach (var s in Game.World.Spawners) s.ResetAll();
            if (final) Game.World.LeaveFinalBattle();
            foreach (var b in Game.World.AllBosses())
            {
                if (b == null || b.IsDead) continue;
                if (b is BossEnemy boss) boss.ResetBoss();
                else b.ResetToHome();
            }
            Game.Rig.TeleportTo(final ? Game.World.GateFront : Game.World.SpawnPoint, 0f);
            yield return new WaitForSeconds(0.8f);

            PlayerDown = false;
            yield return Game.Fx.Fade(0f, 1.5f);
            Game.Rig.InputLocked = false;
            if (final)
            {
                Game.Msg.Log("星の声「まだ おわりでは ありません。 なんどでも たちあがって、 勇者よ。」");
                yield break;
            }
            Game.Msg.Log("ガルド村長「きがついたか、 勇者よ。 なんどでも たちあがれば よいのじゃ。」");
            Game.Msg.Log($"（もちきんが はんぶんに なった： -{lost}G）");
            yield return new WaitForSeconds(6f);
            Game.Guide.Talk("レベルを あげるか、 やくそうを ふやして もういちど！");
        }

        public void OnEnemyDefeated(Enemy e)
        {
            if (e.Def.kind == EnemyKind.NightKing) return; // まだ おわっていない
            bool gentle = e.Def.Gentle;
            Game.Msg.Log(e.Def.tier == MonsterTier.Cute ? $"{e.Def.name}は まんぞくして おうちへ かえっていった！"
                : gentle ? $"{e.Def.name}は あわてて おうちへ にげていった！" : $"{e.Def.name}を たおした！");
            Game.Msg.Log($"{e.Def.exp}ポイントの けいけんちと {e.Def.gold}ゴールドを かくとく！");
            if (gentle && Game.Quest.CountCute())
            {
                Game.Msg.Log("いたずらモンスターたちが おとなしくなった！ 村長に ほうこくしよう。");
                Game.Audio.Play("save");
            }
            if (e.Def.kind == EnemyKind.Ogre || e.Def.kind == EnemyKind.Golem) StartCoroutine(DropOrb(e));
            if (e.Def.kind == EnemyKind.SpiderQueen || e.Def.kind == EnemyKind.Sorcerer) StartCoroutine(DropKey(e));
            Game.Stats.AddGold(e.Def.gold);
            int before = Game.Stats.Level;
            if (Game.Stats.AddExp(e.Def.exp) > 0) StartCoroutine(LevelUp(before));
        }

        IEnumerator DropOrb(Enemy e)
        {
            bool forest = e.Def.kind == EnemyKind.Ogre;
            Vector3 p = e.transform.position;
            yield return new WaitForSeconds(3f);
            Game.Audio.Play("fanfare");
            Effects.Burst(World.Ground(p.x, p.z) + Vector3.up * 1.2f, OrbPickup.OrbColor(forest), 1.6f, 0.5f);
            OrbPickup.Create(Game.World.transform, World.Ground(p.x, p.z), forest);
            Game.Msg.Log(forest ? "森のオーブが あらわれた！" : "岩のオーブが あらわれた！");
        }

        IEnumerator DropKey(Enemy e)
        {
            bool moon = e.Def.kind == EnemyKind.SpiderQueen;
            Vector3 p = e.transform.position;
            yield return new WaitForSeconds(3f);
            Game.Audio.Play("fanfare");
            Effects.Burst(World.Ground(p.x, p.z) + Vector3.up * 1.2f, ModelFactory.KeyColor(moon), 1.6f, 0.5f);
            KeyPickup.Create(Game.World.transform, World.Ground(p.x, p.z), moon);
            Game.Msg.Log(moon ? "月のカギが あらわれた！" : "太陽のカギが あらわれた！");
        }

        IEnumerator LevelUp(int before)
        {
            yield return new WaitForSeconds(0.6f);
            var s = Game.Stats;
            Game.Audio.Play("levelup");
            Effects.LevelUpRing(Game.Rig.transform.position + Game.Flat(Game.Rig.Head.position - Game.Rig.transform.position));
            XRUtil.Haptic(true, 0.5f, 0.3f);
            XRUtil.Haptic(false, 0.5f, 0.3f);
            Game.Msg.Log($"あなたの レベルが {s.Level}に あがった！");
            Game.Msg.Log($"さいだいHP {s.MaxHP} ／ こうげき {s.Atk} ／ しゅび {s.Def}");
            if (before < 3 && s.Level >= 3)
            {
                yield return new WaitForSeconds(1.5f);
                Game.Msg.Log($"ヒールの じゅもんを おぼえた！（{(Game.Rig.XRActive ? "Xボタン" : "Qキー")}）");
            }
            if (before < 6 && s.Level >= 6)
            {
                yield return new WaitForSeconds(1.5f);
                Game.Msg.Log("フレアが メガフレアに パワーアップした！");
            }
        }

        public void OnBossDefeated()
        {
            Game.Quest.Advance(QuestStep.Crystal);
            Game.Audio.PlayMusic(null);
            StartCoroutine(BossDefeatedSequence());
        }

        IEnumerator BossDefeatedSequence()
        {
            yield return new WaitForSeconds(3f);
            Game.Audio.Play("fanfare");
            Game.Msg.Log("エンバードレイクを うちたおした！");
            yield return new WaitForSeconds(2f);
            Game.World.SpawnCrystalPickup();
            Game.Msg.Log("おくの さいだんに 星のクリスタルが あらわれた！");
            SaveSystem.Save();
        }

        // =====================================================================
        // 夜の章
        // =====================================================================

        /// <summary>クリスタルを手にした瞬間、常夜の王が現れて 世界が夜になる。</summary>
        public IEnumerator NightFallsSequence(CrystalPickup pickup)
        {
            Game.Audio.Play("fanfare");
            yield return Game.Msg.Say("あなたは 星のクリスタルを とりもどした！");
            Game.Audio.PlayMusic(null);
            Game.Audio.Play("laugh");
            Game.Fx.Flash(new Color(0.15f, 0.05f, 0.35f, 0.9f), 1.5f);
            XRUtil.Haptic(true, 1f, 0.6f);
            XRUtil.Haptic(false, 1f, 0.6f);

            // 祭壇のうしろの空に うかぶ姿（まだ戦えない まぼろし）
            var king = ModelFactory.Creature(EnemyKind.NightKing);
            Vector3 p = World.Ground(World.LairCenter.x, World.LairCenter.z + 16.5f) + Vector3.up * 2.6f;
            king.transform.position = p;
            king.transform.rotation = Quaternion.LookRotation(Game.Flat(Game.Rig.Head.position - p));
            Effects.Burst(p + Vector3.up * 1.7f, new Color(0.55f, 0.35f, 1f), 5f, 0.5f);
            yield return Story.KingAppears();

            Effects.Burst(pickup.transform.position, new Color(0.55f, 0.35f, 1f), 2f, 0.5f);
            Destroy(pickup.gameObject);
            Game.Quest.Advance(QuestStep.Keys); // ここから空が夜に変わっていく
            Game.Audio.Play("warp");
            Effects.Burst(p + Vector3.up * 1.7f, new Color(0.55f, 0.35f, 1f), 6f, 0.6f);
            Destroy(king);
            Game.World.SpawnKeepers();
            yield return new WaitForSeconds(2.5f);
            yield return Story.NightFell();
            SaveSystem.Save();
        }

        /// <summary>夜の門をくぐって、星のはざまへ。</summary>
        public IEnumerator EnterFinalBattle()
        {
            Game.Audio.Play("warp");
            yield return Game.Fx.Fade(1f, 1.2f);
            Game.World.PrepareFinalBattle();
            Game.Rig.TeleportTo(Game.World.FinalEntrance, 0f);
            yield return new WaitForSeconds(0.6f);
            yield return Game.Fx.Fade(0f, 2f);
            yield return Story.KingGreeting(Game.World.ReachedEmperor);
        }

        /// <summary>第一形態をたおした → みんなの声で回復して、最終形態へ。</summary>
        public void OnNightKingDefeated() => StartCoroutine(FinalFormSequence());

        IEnumerator FinalFormSequence()
        {
            yield return WaitUntilFree();
            yield return RunScene(FinalFormScene());
        }

        IEnumerator WaitUntilFree()
        {
            while (busy) yield return null;
        }

        IEnumerator FinalFormScene()
        {
            yield return new WaitForSeconds(2f);
            yield return Story.KingFalls();
            Game.Audio.Play("explode");
            yield return Game.Fx.Fade(1f, 0.5f);
            Game.World.SpawnKing(EnemyKind.NightEmperor);
            Game.Rig.TeleportTo(Game.World.FinalEntrance, 0f); // 足もとから出てくるので、離れた場所へ
            StartCoroutine(Game.Fx.Fade(0f, 1.2f));
            if (Game.World.King is NightEmperorBoss boss) yield return boss.Rise();
            TitleCard.Show("終夜竜皇\n<size=80>ノクターン・ゼロ</size>", 3f);
            yield return new WaitForSeconds(3f);
            yield return Story.VoicesReach();
            Game.Stats.FullRestore();
            Effects.LevelUpRing(World.Ground(Game.Rig.Head.position.x, Game.Rig.Head.position.z));
            Game.Audio.Play("heal");
            yield return Game.Msg.Say("HPと MPが ぜんぶ かいふくした！ さあ、 さいごの たたかいだ！");
        }

        public void OnNightEmperorDefeated()
        {
            Game.Audio.PlayMusic(null);
            StartCoroutine(FinalVictory());
        }

        IEnumerator FinalVictory()
        {
            yield return WaitUntilFree();
            yield return RunScene(EndingScene());
        }

        IEnumerator EndingScene()
        {
            yield return new WaitForSeconds(6f);
            Game.Audio.Play("fanfare");
            yield return Story.LightReturns();
            yield return Game.Fx.Fade(1f, 2.5f);
            Game.World.LeaveFinalBattle();
            Game.World.CloseNightGate();

            Game.Quest.Advance(QuestStep.Done);
            SaveSystem.Save();
            Game.World.PlaceVillageCrystal();
            Game.World.GatherVillagers();
            Game.Rig.TeleportTo(Game.World.ElderFront, 0f);
            yield return new WaitForSeconds(1f);
            yield return Game.Fx.Fade(0f, 2f); // ゆっくり 朝がくる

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
            yield return Game.Msg.Say("（このあとも じゆうに ぼうけんを つづけられます）");
        }
    }
}
