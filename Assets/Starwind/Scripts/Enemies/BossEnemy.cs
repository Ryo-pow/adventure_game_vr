using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// ボス共通の土台：戦いの開始・やりなおし・怒り・ひるみと、攻撃の部品（向く・近づく・ふりおろす・撃つ・消えて現れる）。
    /// 新しいボスは、これを継承して BattleLoop に攻撃の順番を書けば作れる。
    /// </summary>
    public abstract class BossEnemy : Enemy
    {
        public bool Engaged { get; private set; }

        protected Vector3 arena;
        protected float arenaRadius = 14f;
        protected bool enraged, airborne, stunned;
        Vector3 spawnPos;
        Quaternion spawnRot;

        protected virtual float RageSpeed => 1.4f;
        protected float SpeedMul => enraged ? RageSpeed : 1f;
        protected virtual bool CanStart => true;
        /// <summary>飛び道具を撃ちだす位置</summary>
        protected virtual Vector3 Muzzle => transform.position + Vector3.up * Def.height * 0.8f + transform.forward * (Def.radius + 0.6f);

        protected abstract IEnumerator BattleLoop();
        protected virtual IEnumerator Intro() { yield return Roar(1.4f); }
        protected virtual void OnEnraged() { }
        protected virtual void OnReset() { }
        /// <summary>技のとちゅうで止められたとき（見えない・空中などの後しまつ）</summary>
        protected virtual void OnInterrupted() { }
        protected virtual void OnDefeated() { }

        /// <summary>いまの位置と向きを、戦いのはじまりの場所として覚える。</summary>
        public void SetArena(Vector3 center, float radius)
        {
            arena = center;
            arenaRadius = radius;
            spawnPos = transform.position;
            spawnRot = transform.rotation;
        }

        protected override void Update()
        {
            if (IsDead || Def == null || Game.Rig == null || Game.Manager == null) return;
            Vector3 p = PlayerPos;
            if (HideWhenFar(Game.FlatDistance(transform.position, p))) return;
            UpdateFlash(Time.deltaTime);
            if (!airborne) SnapToGround();

            float d = Game.FlatDistance(p, arena);
            if (!Engaged)
            {
                if (d < arenaRadius - 2f && CanStart && !Game.Manager.PlayerDown && !Game.Manager.IsSafeZone(p)) StartBattle();
            }
            else if (d > arenaRadius + 14f && !Game.Manager.PlayerDown)
            {
                Game.Msg.Log($"{Def.name}は もとの ばしょへ もどっていった。");
                ResetBoss();
            }
        }

        public void StartBattle()
        {
            if (Engaged || IsDead) return;
            Engaged = true;
            engaged = true;
            Game.Manager.AnnounceEncounter(this);
            StartCoroutine(Fight(true));
        }

        IEnumerator Fight(bool intro)
        {
            if (intro) yield return Intro();
            yield return BattleLoop();
        }

        /// <summary>体力も位置も最初にもどす（プレイヤーがやられた・遠くへ離れたとき）。</summary>
        public void ResetBoss()
        {
            if (IsDead) return;
            Interrupt();
            GroundMark.ClearAll();
            Engaged = false;
            engaged = false;
            enraged = false;
            HP = Def.hp;
            transform.SetPositionAndRotation(spawnPos, spawnRot);
            OnReset();
        }

        public override void ForceReturn() => ResetBoss();

        void Interrupt()
        {
            StopAllCoroutines();
            telegraph = false;
            airborne = false;
            stunned = false;
            if (rig) rig.ResetPose();
            OnInterrupted();
        }

        public override void OnPlayerHit(int dmg, Vector3 point, Vector3 dir, bool crit)
        {
            if (IsDead) return;
            if (!Engaged) StartBattle();
            if (stunned && !crit) dmg = Mathf.RoundToInt(dmg * 1.5f); // ひるんでいる間は大ダメージ
            base.OnPlayerHit(dmg, point, dir, crit);
            if (!IsDead && !enraged && HP < Def.hp / 2)
            {
                enraged = true;
                Game.Audio.Play("roar", transform.position, 1f);
                OnEnraged();
            }
        }

        public override void OnReflected(int dmg, Vector3 point, Vector3 dir)
        {
            if (IsDead) return;
            base.OnReflected(dmg, point, dir);
            if (IsDead) return;
            Interrupt();
            StartCoroutine(Stunned());
        }

        /// <summary>はね返した星が当たって、ひざをつく。攻めるチャンス。</summary>
        IEnumerator Stunned()
        {
            stunned = true;
            Game.Msg.Log($"{Def.name}は ひるんで うごけない！ いまが チャンスだ！");
            yield return Anim(0.4f, k =>
            {
                rig.lean = 24f * k;
                rig.neckPitch = 28f * k;
            });
            yield return new WaitForSeconds(3.2f);
            yield return Anim(0.5f, k =>
            {
                rig.lean = 24f * (1f - k);
                rig.neckPitch = 28f * (1f - k);
            });
            stunned = false;
            yield return Fight(false);
        }

        protected override void Die()
        {
            Interrupt();
            GroundMark.ClearAll();
            base.Die();
            OnDefeated();
        }

        // =====================================================================
        // 攻撃の部品
        // =====================================================================

        /// <summary>k = 0→1 で動きをつける。face なら動きながらプレイヤーのほうを向く。</summary>
        protected IEnumerator Anim(float duration, System.Action<float> pose, bool face = false, float turn = 5f)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                pose(Mathf.Clamp01(t / duration));
                if (face) Face(PlayerPos, turn, Time.deltaTime);
                yield return null;
            }
        }

        protected IEnumerator Rest(float seconds) => Anim(seconds / SpeedMul, k => { }, true, 2f);

        protected IEnumerator WaitWhileDown()
        {
            while (Game.Manager.PlayerDown) yield return null;
        }

        protected IEnumerator Roar(float duration)
        {
            Game.Audio.Play("roar", transform.position, 1f);
            XRUtil.Haptic(true, 0.5f, 0.4f);
            XRUtil.Haptic(false, 0.5f, 0.4f);
            yield return Anim(duration, k =>
            {
                float s = Mathf.Sin(Mathf.Clamp01(k * 1.2f) * Mathf.PI);
                rig.neckPitch = -28f * s;
                rig.jawOpen = 38f * s;
                rig.lean = -10f * s;
                rig.armAngle = -70f * s;
            }, true, 3f);
            rig.ResetPose();
        }

        protected IEnumerator TurnTo(Vector3 target, float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                Face(target, 4f, Time.deltaTime);
                yield return null;
            }
        }

        /// <summary>プレイヤーに近づく。stop より近くなるか、時間がきたら終わり。</summary>
        protected IEnumerator Approach(float duration, float stop, float speed = 1f)
        {
            float t = 0f;
            while (t < duration && Game.FlatDistance(transform.position, PlayerPos) > stop)
            {
                t += Time.deltaTime;
                StepForward(Def.speed * speed * SpeedMul * Time.deltaTime);
                Face(PlayerPos, 4f, Time.deltaTime);
                rig.moveAmount = 1f;
                yield return null;
            }
            rig.moveAmount = 0f;
        }

        protected void StepForward(float dist)
        {
            Vector3 next = transform.position + transform.forward * dist;
            if (Game.FlatDistance(next, arena) < arenaRadius - 2f) transform.position = next;
        }

        /// <summary>予告 → ふりおろし。mul は攻撃力の倍率。</summary>
        protected IEnumerator Strike(float windup, float reach, float mul, float lunge)
        {
            telegraph = true;
            Game.Audio.Play("windup", transform.position, 1f);
            yield return Anim(windup / SpeedMul, WindupPose, true, 6f);
            telegraph = false;
            float t = 0f;
            bool hit = false;
            while (t < 0.26f)
            {
                float dt = Time.deltaTime;
                t += dt;
                AttackPose(Mathf.Clamp01(t / 0.26f));
                if (Game.FlatDistance(transform.position, PlayerPos) > Def.radius + 0.9f) StepForward(lunge / 0.26f * dt);
                if (!hit && t > 0.14f)
                {
                    hit = true;
                    Game.Audio.Play("swing", transform.position, 1f);
                    Vector3 o = transform.position + transform.forward * Def.radius;
                    o.y = PlayerPos.y + 0.2f; // 大きな敵でも、胸の高さへの攻撃として盾でふせげるように
                    ResolveMelee(Mathf.RoundToInt(Def.atk * mul), reach, o);
                }
                yield return null;
            }
        }

        protected IEnumerator EaseBack() => Anim(0.35f, RecoverPose);

        /// <summary>おうぎ形に飛び道具をばらまく。</summary>
        protected void Fan(ShotStyle style, int count, float spread, float speed, float size, float mul)
        {
            Vector3 from = Muzzle, dir = PlayerPos + Vector3.down * 0.15f - from;
            for (int i = 0; i < count; i++)
            {
                float a = count == 1 ? 0f : Mathf.Lerp(-spread, spread, i / (count - 1f));
                Fireball.Spawn(from, Quaternion.Euler(0f, a, 0f) * dir, speed, false, Mathf.RoundToInt(Def.atk * mul), size, Def.name, style);
            }
            Game.Audio.Play("fire", from, 1f);
        }

        /// <summary>剣ではね返せる、ゆっくり追ってくる大きな星。</summary>
        protected IEnumerator BigStar(ShotStyle style, float size)
        {
            Game.Msg.Log($"{Def.name}は おおきな 星を よびだした！（剣で はねかえせる！）");
            Game.Audio.Play("cast", transform.position, 1f);
            telegraph = true;
            yield return Anim(Def.windup / SpeedMul, k =>
            {
                rig.armAngle = -165f * k;
                rig.neckPitch = -15f * k;
            }, true, 6f);
            telegraph = false;
            Vector3 from = Muzzle;
            var f = Fireball.Spawn(from, PlayerPos - from, enraged ? 5.5f : 4.5f, false, Mathf.RoundToInt(Def.atk * 1.1f), size, Def.name, style);
            f.Owner = this;
            f.Homing = 60f;
            Game.Audio.Play("fire", from, 1f);
            yield return Anim(0.4f, k => { rig.armAngle = Mathf.Lerp(-165f, 0f, k); rig.neckPitch = Mathf.Lerp(-15f, 0f, k); });
        }

        /// <summary>姿を消して、プレイヤーの前がわの別の場所に現れる（真後ろには出ない）。</summary>
        protected IEnumerator Blink(float dist, Color color)
        {
            Game.Audio.Play("warp", transform.position, 1f);
            Effects.Burst(Center, color, Def.height, 0.35f);
            SetVisible(false);
            yield return new WaitForSeconds(0.55f / SpeedMul);
            Vector3 fwd = Game.Flat(Game.Rig.Head.forward).normalized;
            if (fwd == Vector3.zero) fwd = Vector3.forward;
            Vector3 best = transform.position;
            for (int i = 0; i < 10; i++)
            {
                Vector3 c = PlayerPos + Quaternion.Euler(0f, Random.Range(-65f, 65f), 0f) * fwd * dist;
                if (Game.FlatDistance(c, arena) > arenaRadius - 2.5f)
                {
                    fwd = Game.Flat(arena - PlayerPos).normalized; // 壁ぎわを向いているときは、広場のまんなかがわに出る
                    if (fwd == Vector3.zero) fwd = Vector3.forward;
                    continue;
                }
                best = c;
                break;
            }
            transform.position = best;
            SnapToGround();
            Vector3 look = Game.Flat(PlayerPos - transform.position);
            if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(look);
            Effects.Burst(Center, color, Def.height, 0.35f);
            Game.Audio.Play("warp", transform.position, 1f);
            SetVisible(true);
        }

        protected void SetVisible(bool on)
        {
            foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = on;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = on;
        }

        protected GroundMark Mark(Vector3 pos, float radius, float delay, float mul, Color color) =>
            GroundMark.Create(pos, radius, delay / Mathf.Lerp(1f, SpeedMul, 0.5f), Mathf.RoundToInt(Def.atk * mul), Def.name, color);
    }
}
