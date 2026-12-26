using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 案内役の ミル（ほうき星の こぎつね）。勇者の ななめ前を とび、いつも目的地のほうを向いている。
    ///  ・足もとの 金の矢じるしが、行き先をさす
    ///  ・まよったとき、HP が減ったとき、はじめての敵に出会ったときなどに、短い ふきだしで助言する
    ///  ・B ボタン（X キー）で よぶと「なにを・なぜ・どこで」を話してくれる（Story.AskMil）
    /// </summary>
    public class StarGuide : MonoBehaviour
    {
        const float ViewCone = 33f, SideStep = 17f; // 視界のはしに収め、まんなかは ふさがない

        Transform fox, arrow;
        CreatureRig rig;
        GameObject bubble;
        Text bubbleText;
        bool here, front, hasGoal, snap = true;
        Goal goal;
        float side = 1f, yaw, bubbleUntil, nextThink, quietUntil, idleTime, lostTime, twirl;
        Vector3 lastHead, local;
        int lastCute;
        readonly HashSet<string> told = new HashSet<string>();
        readonly Dictionary<string, float> again = new Dictionary<string, float>();

        public static StarGuide Create()
        {
            var g = new GameObject("StarGuide").AddComponent<StarGuide>();
            g.fox = ModelFactory.CometFox().transform;
            g.fox.SetParent(g.transform, false);
            g.fox.localScale = Vector3.one * 0.82f;
            g.rig = g.fox.GetComponent<CreatureRig>();
            g.arrow = ModelFactory.GuideArrow().transform;
            g.arrow.SetParent(g.transform, false);

            var c = UIFactory.WorldCanvas("MilBubble", new Vector2(660, 132), 0.00095f, g.transform);
            g.bubble = c.gameObject;
            var inner = UIFactory.Window(c.transform, Vector2.zero, Vector2.one);
            g.bubbleText = UIFactory.Text(inner, "", 38, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, new Vector2(16, 6), new Vector2(-16, -6));
            g.bubble.SetActive(false);
            g.arrow.gameObject.SetActive(false);
            g.here = Game.Quest.HasSword;
            g.fox.gameObject.SetActive(g.here);
            g.lastCute = Game.Quest.CuteCount;
            return g;
        }

        /// <summary>剣をぬいたあと、光の中から 現れる。</summary>
        public void Appear()
        {
            if (here) return;
            here = true;
            snap = true;
            front = true;
            fox.gameObject.SetActive(true);
            LateUpdate();
            Effects.Burst(fox.position, new Color(0.7f, 0.93f, 1f), 1.4f, 0.5f);
            Effects.Sparkle(fox.position, new Color(1f, 0.92f, 0.55f), 16, 0.35f);
            Game.Audio.Play("chirp", fox.position, 1f);
            twirl = 1f;
        }

        /// <summary>章が変わったとき：剣をぬく前なら いなくなり、ぬいたあとなら となりに来る。</summary>
        public void Sync()
        {
            here = Game.Quest.HasSword;
            fox.gameObject.SetActive(here);
            if (!here) arrow.gameObject.SetActive(false);
            bubble.SetActive(false);
            bubbleUntil = 0f;
            idleTime = lostTime = 0f;
            lastCute = Game.Quest.CuteCount;
            snap = true;
        }

        /// <summary>会話の 1 行ごとに呼ばれる。ミルのセリフなら 前に出てくる。</summary>
        public void OnLine(string text)
        {
            int i = text.IndexOf('「');
            if (i > 0) front = text.StartsWith("ミル");
        }

        /// <summary>短い ふきだし。会話中や、ほかの助言が出ている間は 出さない。</summary>
        public bool Talk(string text, float seconds = 4.5f, bool force = false)
        {
            if (!here || Game.Msg.InDialogue || !force && Time.time < quietUntil) return false;
            bubbleText.text = text;
            bubbleUntil = Time.time + seconds;
            quietUntil = Time.time + seconds + 5f;
            bubble.SetActive(true);
            twirl = 1f;
            Game.Audio.Play("chirp", fox.position, 0.6f);
            return true;
        }

        /// <summary>はじめて出会った てきへの助言（同じ助言は 1 回だけ）。</summary>
        public void OnEncounter(Enemy e)
        {
            string key = null, text = null;
            if (e.Def.tier == MonsterTier.Boss)
            {
                key = "boss" + e.Def.kind;
                again.Remove(key); // ボスは 再戦のたびに 言う
                told.Remove(key);
                switch (e.Def.kind)
                {
                    case EnemyKind.Ogre: text = "こんぼうを ふりあげたら、 うしろへ さがって！"; break;
                    case EnemyKind.Golem: text = "とんでくる 岩は、 たてか 剣で ふせいで！"; break;
                    case EnemyKind.EmberDrake: text = "ひのたまは たてで！ あたまが さがったら チャンス！"; break;
                    case EnemyKind.SpiderQueen: text = "じめんの ひかる えんから、 すぐ にげて！"; break;
                    case EnemyKind.Sorcerer: text = "おおきな 太陽は、 剣で うちかえして！"; break;
                    case EnemyKind.NightKing: text = "おおきな やみの星は、 剣で うちかえして！"; break;
                    case EnemyKind.NightEmperor: text = "とまらないで！ やみの星は 剣で うちかえそう！"; break;
                }
            }
            else if (!told.Contains("first"))
            {
                key = "first";
                text = "あかく ひかったら こうげき！ たてか、 うしろへ！";
            }
            else if (e.Def.shot != ShotStyle.None && !told.Contains("shot"))
            {
                key = "shot";
                text = "とんでくる たまは、 剣で きりはらえるよ！";
            }
            else if (e.Def.tier == MonsterTier.Strong && !told.Contains("strong"))
            {
                key = "strong";
                text = "うわっ、 すごく つよい まものだ！ あぶなくなったら にげよう！";
            }
            if (text != null && Talk(text, 5f, true)) told.Add(key);
        }

        // =====================================================================
        // 飛ぶ・さす
        // =====================================================================

        void LateUpdate()
        {
            var r = Game.Rig;
            if (r == null || !here) return;
            float dt = Time.deltaTime;
            Vector3 head = r.Head.position, fwd = Game.Flat(r.Head.forward);
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            float headYaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;
            bool talk = Game.Msg.InDialogue;
            if (!talk) front = false;
            Enemy foe = Enemy.NearestFoe(head, 14f);

            hasGoal = Game.Quest.TryGetTarget(head, out goal);
            Vector3 to = Game.Flat(goal.pos - head);
            float goalYaw = hasGoal ? Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg : yaw - SideStep * side;

            // どこを飛ぶか：ふだんは「目的地の すこし横」。視界から出そうなら、視界のはしへ
            float want, dist, high;
            if (front) { want = headYaw + 15f * side; dist = 1.3f; high = -0.06f; }
            else if (talk) { want = headYaw + 40f * side; dist = 1.9f; high = 0.12f; }
            else if (foe != null) { want = headYaw + 46f * side; dist = 2.1f; high = 0.4f; }
            else
            {
                float rel = Mathf.DeltaAngle(headYaw, goalYaw);
                if (Mathf.Abs(rel) > ViewCone) side = Mathf.Sign(rel);
                want = headYaw + Mathf.Clamp(rel + SideStep * (Mathf.Abs(rel) > ViewCone ? 0f : side), -ViewCone, ViewCone);
                dist = 2.4f;
                high = -0.14f;
            }
            yaw = snap ? want : Mathf.LerpAngle(yaw, want, 1f - Mathf.Exp(-3.5f * dt));
            Vector3 dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 target = head + dir * dist + Vector3.up * (high + 0.05f * Mathf.Sin(Time.time * 1.7f));
            fox.position = UIFactory.Follow(ref local, target, snap ? 1f : 1f - Mathf.Exp(-5f * dt));
            snap = false;

            // どちらを向くか：話すときは勇者、戦いでは敵、ふだんは目的地
            Vector3 look = front || Time.time < bubbleUntil || !hasGoal ? head - fox.position : talk ? dir : foe != null ? foe.transform.position - fox.position : to;
            look = Game.Flat(look);
            if (look.sqrMagnitude > 0.01f)
            {
                twirl = Mathf.MoveTowards(twirl, 0f, dt * 1.6f); // うれしいときの ひとまわり
                Quaternion q = Quaternion.LookRotation(look) * Quaternion.Euler(0f, 360f * Mathf.SmoothStep(0f, 1f, 1f - twirl), 0f);
                fox.rotation = twirl > 0f ? q : Quaternion.Slerp(fox.rotation, q, 1f - Mathf.Exp(-5f * dt));
            }
            if (rig) rig.moveAmount = Mathf.Clamp01((head - lastHead).magnitude / Mathf.Max(0.001f, dt) / 2f);

            PlaceArrow(head, to, hasGoal && !talk && foe == null && to.magnitude > 7f);
            PlaceBubble(head, talk);
            Think(head, to, foe, talk, dt);
            lastHead = head;
        }

        /// <summary>ミルの下に うかぶ矢じるし。見やすいように 手前へかたむける。</summary>
        void PlaceArrow(Vector3 head, Vector3 to, bool on)
        {
            if (arrow.gameObject.activeSelf != on) arrow.gameObject.SetActive(on);
            if (!on) return;
            Vector3 view = Game.Flat(fox.position - head).normalized;
            Vector3 normal = (Vector3.up * 0.77f - view * 0.64f).normalized;
            Vector3 aim = Vector3.ProjectOnPlane(to.normalized, normal).normalized;
            arrow.position = fox.position + Vector3.down * 0.3f + aim * (0.03f * Mathf.Sin(Time.time * 5f));
            if (aim.sqrMagnitude > 0.5f) arrow.rotation = Quaternion.LookRotation(aim, normal);
        }

        void PlaceBubble(Vector3 head, bool talk)
        {
            if (!bubble.activeSelf) return;
            if (talk || Time.time > bubbleUntil)
            {
                bubble.SetActive(false);
                return;
            }
            bubble.transform.position = fox.position + Vector3.up * 0.4f;
            Vector3 d = bubble.transform.position - head;
            if (d.sqrMagnitude > 1e-4f) bubble.transform.rotation = Quaternion.LookRotation(d);
        }

        // =====================================================================
        // 助言
        // =====================================================================

        void Think(Vector3 head, Vector3 to, Enemy foe, bool talk, float dt)
        {
            float speed = Game.Flat(head - lastHead).magnitude / Mathf.Max(0.001f, dt);
            if (speed > 40f) speed = 0f; // ワープした
            if (talk || foe != null || Game.Manager.Busy || Game.Manager.PlayerDown)
            {
                idleTime = lostTime = 0f;
                if (foe != null) LowHp();
                return;
            }
            idleTime = speed < 0.3f ? idleTime + dt : 0f;
            bool away = hasGoal && to.magnitude > 16f && speed > 1f && Vector3.Dot(Game.Flat(head - lastHead).normalized, to.normalized) < -0.35f;
            lostTime = away ? lostTime + dt : Mathf.Max(0f, lostTime - dt * 0.5f);
            if (Time.time < nextThink) return;
            nextThink = Time.time + 0.5f;

            var q = Game.Quest;
            if (q.CuteCount != lastCute)
            {
                lastCute = q.CuteCount;
                if (q.Step == QuestStep.CalmCute) Talk(q.CuteCount == Quest.CuteGoal - 1 ? "やったね！ あと 1ぴき！" : $"いいこ いいこ！ あと {Quest.CuteGoal - q.CuteCount}ひきだよ！", 3.5f);
            }
            LowHp();
            if (!hasGoal) return;
            string who = "near" + goal.name;
            if (to.magnitude < 14f && goal.name.Contains("の ") && !told.Contains(who) && !World.InSafeArea(head, -8f))
            {
                // 「農夫の ハンス」のように、人が目的地のとき
                foreach (var it in Interactable.All)
                    if (it is NPC n && goal.name.EndsWith(n.DisplayName) && Talk($"{goal.name}が いるよ！ はなしを きいてみよう。"))
                    {
                        told.Add(who);
                        return;
                    }
            }
            if (lostTime > 7f && Again("lost", 45f, $"そっちは はんたいだよ！ 『{goal.name}』は こっち！")) lostTime = 0f;
            else if (idleTime > 30f) Again("idle", 90f, Game.Rig.XRActive ? "まよったら Bボタンで ぼくに きいてね！" : "まよったら Xキーで ぼくに きいてね！");
        }

        void LowHp()
        {
            var s = Game.Stats;
            if (s.HP <= 0 || s.HP > s.MaxHP * 0.35f) return;
            if (s.Potions > 0) Again("hp", 25f, Game.Rig.XRActive ? "HPが すくないよ！ Yボタンで やくそう！" : "HPが すくないよ！ Rキーで やくそう！", true);
            else Again("hp", 25f, "HPが すくないよ！ いったん にげて やすもう！", true);
        }

        /// <summary>同じ助言は、間をあけて くりかえす。</summary>
        bool Again(string key, float interval, string text, bool force = false)
        {
            if (again.TryGetValue(key, out float until) && Time.time < until) return false;
            if (!Talk(text, 4.5f, force)) return false;
            again[key] = Time.time + interval;
            return true;
        }
    }
}
