using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// ラスボス第一形態「常夜の王 ノクターン」。
    /// 二連斬り／姿を消して目の前に現れる斬撃／星の雨／追ってくる「やみの星」（はね返せる）。
    /// </summary>
    public class NightKingBoss : BossEnemy
    {
        static readonly Color Violet = new Color(0.55f, 0.35f, 1f);

        public override float BarHeight => 5f;
        protected override float RageSpeed => 1.3f;
        protected override Vector3 Muzzle => transform.position + Vector3.up * 2.4f + transform.forward * 1.3f;

        protected override void OnInterrupted() => SetVisible(true);
        protected override void OnEnraged() => Game.Msg.Log("ノクターン「……よい。 すこし ほんきを みせてやろう。」");

        protected override IEnumerator Intro()
        {
            Game.Audio.Play("laugh", transform.position, 1f);
            yield return Anim(1.4f, k => rig.armAngle = -90f * Mathf.Sin(k * Mathf.PI), true, 3f);
            rig.armAngle = 0f;
        }

        protected override IEnumerator BattleLoop()
        {
            int n = Random.Range(0, 2);
            while (!IsDead)
            {
                yield return WaitWhileDown();
                yield return TurnTo(PlayerPos, 0.35f / SpeedMul);
                switch (n++ % 5)
                {
                    case 0:
                        yield return Approach(2.2f, 2.8f, 1.3f);
                        yield return Combo(enraged ? 3 : 2);
                        break;
                    case 1:
                        yield return StarFan();
                        break;
                    case 2:
                        yield return Blink(3.2f, Violet);
                        yield return Combo(1);
                        break;
                    case 3:
                        yield return BigStar(ShotStyle.DarkStar, 0.7f);
                        break;
                    default:
                        yield return StarRain(enraged ? 8 : 5);
                        break;
                }
                yield return Rest(Def.recover);
            }
        }

        IEnumerator Combo(int count)
        {
            for (int i = 0; i < count; i++) yield return Strike(i == 0 ? Def.windup : 0.65f, Def.attackRange, i == count - 1 ? 1f : 0.8f, Def.lunge);
            yield return EaseBack();
            yield return Anim(0.6f, k => { }); // 剣をふりきった すき
        }

        IEnumerator StarFan()
        {
            Game.Audio.Play("cast", transform.position, 1f);
            telegraph = true;
            yield return Anim(0.85f / SpeedMul, k => rig.armAngle = -110f * k, true, 6f);
            telegraph = false;
            for (int i = 0; i < 2; i++)
            {
                Fan(ShotStyle.Spirit, enraged ? 5 : 3, enraged ? 26f : 16f, 8.5f, 0.32f, 0.6f);
                yield return Anim(0.5f / SpeedMul, k => rig.armAngle = Mathf.Lerp(-50f, -110f, k), true, 6f);
            }
            rig.armAngle = 0f;
        }

        IEnumerator StarRain(int count)
        {
            Game.Msg.Log("そらから 星が ふりそそぐ！ ひかる えんから はなれろ！");
            Game.Audio.Play("cast", transform.position, 1f);
            for (int i = 0; i < count; i++)
            {
                Vector2 r = i % 2 == 0 ? Vector2.zero : Random.insideUnitCircle * 4f;
                Mark(PlayerPos + new Vector3(r.x, 0f, r.y), 1.5f, 1.3f, 0.8f, Violet);
                yield return Anim(0.4f / SpeedMul, k => rig.armAngle = -160f, true, 4f);
            }
            yield return Anim(0.8f, k => rig.armAngle = Mathf.Lerp(-160f, 0f, k));
        }

        // たおれても 消えない。最終形態へ つづく
        protected override void OnDefeated() => Game.Manager.OnNightKingDefeated();

        protected override IEnumerator DeathRoutine()
        {
            Game.Audio.Play("roar", transform.position, 1f);
            yield return Anim(1.6f, k =>
            {
                rig.lean = 30f * k;
                rig.neckPitch = 35f * k;
                if (Random.value < 0.15f) Effects.Burst(Center + Random.insideUnitSphere, Violet, 1f, 0.3f);
            });
        }
    }

    /// <summary>
    /// ラスボス最終形態「終夜竜皇 ノクターン・ゼロ」。
    /// 巨大なつめ／星の息／星のあらし／二つの「やみの星」。はね返した星が当たると、体をたおして動けなくなる。
    /// </summary>
    public class NightEmperorBoss : BossEnemy
    {
        static readonly Color Magenta = new Color(1f, 0.3f, 0.75f);

        public override float BarHeight => 7.4f;
        protected override float RageSpeed => 1.3f;
        protected override Vector3 Muzzle => rig.head.TransformPoint(new Vector3(0f, -0.15f, 1.2f));

        protected override void OnEnraged() => Game.Msg.Log("ノクターン・ゼロ「きえよ…… 星も、 ゆめも、 あすも！」");
        protected override IEnumerator Intro() => Roar(2.2f);

        protected override IEnumerator BattleLoop()
        {
            int n = 0;
            while (!IsDead)
            {
                yield return WaitWhileDown();
                yield return TurnTo(PlayerPos, 0.6f / SpeedMul);
                if (Game.FlatDistance(transform.position, PlayerPos) < 5.4f && n % 2 == 0)
                {
                    n++;
                    yield return Claw();
                }
                else
                {
                    switch (n++ % 4)
                    {
                        case 0: yield return StarBreath(); break;
                        case 1: yield return StarStorm(); break;
                        case 2:
                            yield return BigStar(ShotStyle.DarkStar, 0.95f);
                            if (enraged)
                            {
                                yield return new WaitForSeconds(0.7f);
                                yield return BigStar(ShotStyle.DarkStar, 0.95f);
                            }
                            break;
                        default:
                            yield return Approach(2.4f, 4.4f);
                            yield return Claw();
                            break;
                    }
                }
                yield return Rest(Def.recover);
            }
        }

        IEnumerator Claw()
        {
            Game.Msg.Log("きょだいな つめが ふりあげられた！");
            yield return Strike(Def.windup, 4.2f, 1.1f, 0f);
            // つめが地面にささる：頭も下がるので 大きなすき
            Vector3 p = transform.position + transform.forward * 2.6f;
            Effects.Burst(World.Ground(p.x, p.z) + Vector3.up * 0.3f, Magenta, 2.4f, 0.35f);
            XRUtil.Haptic(true, 0.8f, 0.2f);
            XRUtil.Haptic(false, 0.8f, 0.2f);
            yield return new WaitForSeconds(1.3f / SpeedMul);
            yield return EaseBack();
        }

        IEnumerator StarBreath()
        {
            Game.Msg.Log("ノクターン・ゼロは 星の いきを はいた！");
            telegraph = true;
            Game.Audio.Play("windup", transform.position, 1f);
            yield return Anim(Def.windup / SpeedMul, k => { rig.neckPitch = -28f * k; rig.jawOpen = 36f * k; }, true, 5f);
            telegraph = false;
            int count = enraged ? 9 : 6;
            for (int i = 0; i < count; i++) // 左右に首をふりながら 連射
            {
                Vector3 from = Muzzle;
                float a = Mathf.Sin(i * 1.3f) * 14f;
                Vector3 dir = Quaternion.Euler(0f, i % 3 == 0 ? 0f : a, 0f) * (PlayerPos - from);
                Fireball.Spawn(from, dir, 9.5f, false, Mathf.RoundToInt(Def.atk * 0.6f), 0.42f, Def.name, ShotStyle.Spirit);
                Game.Audio.Play("fire", from, 0.9f);
                yield return Anim(0.28f / SpeedMul, k => { rig.neckPitch = -5f; rig.jawOpen = 36f; }, true, 4f);
            }
            yield return Anim(0.4f, k => { rig.neckPitch = Mathf.Lerp(-5f, 0f, k); rig.jawOpen = Mathf.Lerp(36f, 0f, k); });
        }

        IEnumerator StarStorm()
        {
            Game.Msg.Log("星の あらしが ふきあれる！ とまらずに あるきつづけろ！");
            Game.Audio.Play("roar", transform.position, 0.8f);
            int count = enraged ? 14 : 9;
            for (int i = 0; i < count; i++)
            {
                Vector2 r = i % 3 == 0 ? Vector2.zero : Random.insideUnitCircle * 6f;
                Mark(PlayerPos + new Vector3(r.x, 0f, r.y), 1.7f, 1.35f, 0.75f, Magenta);
                yield return Anim(0.32f / SpeedMul, k => { rig.armAngle = -140f; rig.lean = -8f; }, true, 3f);
            }
            yield return Anim(0.9f, k => { rig.armAngle = Mathf.Lerp(-140f, 0f, k); rig.lean = Mathf.Lerp(-8f, 0f, k); });
        }

        /// <summary>地の底から せりあがってくる登場。</summary>
        public IEnumerator Rise()
        {
            airborne = true;
            Vector3 to = transform.position;
            Game.Audio.Play("roar", to, 1f);
            yield return Anim(3f, k =>
            {
                float e = Mathf.SmoothStep(0f, 1f, k);
                transform.position = to + new Vector3(Random.Range(-0.05f, 0.05f), -7f * (1f - e), Random.Range(-0.05f, 0.05f));
                if (Random.value < 0.2f) Effects.Burst(to + new Vector3(Random.Range(-3f, 3f), 0.3f, Random.Range(-3f, 3f)), Magenta, 1.5f, 0.35f);
                XRUtil.Haptic(true, 0.3f, 0.05f);
                XRUtil.Haptic(false, 0.3f, 0.05f);
            });
            transform.position = to;
            airborne = false;
        }

        protected override void OnDefeated() => Game.Manager.OnNightEmperorDefeated();

        protected override IEnumerator DeathRoutine()
        {
            Vector3 p = transform.position;
            Game.Audio.Play("roar", p, 1f);
            rig.flapAngle = 0f;
            float next = 0f;
            yield return Anim(4.5f, k =>
            {
                rig.neckPitch = -35f * Mathf.Sin(k * Mathf.PI) + 40f * k * k;
                rig.jawOpen = 40f * (1f - k);
                rig.lean = 18f * k;
                transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.75f, k * k);
                if (k > next)
                {
                    next = k + 0.05f;
                    Effects.Burst(p + Vector3.up * Random.Range(0.5f, 5f) + Random.insideUnitSphere * 2f, Color.Lerp(Magenta, Color.white, k), 1.5f + 2f * k, 0.4f);
                    XRUtil.Haptic(false, 0.3f + 0.6f * k, 0.08f);
                }
            });
            Effects.Burst(p + Vector3.up * 2.5f, Color.white, 9f, 0.8f);
            Game.Audio.Play("explode", p, 1f);
            Game.Fx.Flash(new Color(1f, 1f, 1f, 0.9f), 1.2f);
            Destroy(gameObject);
        }
    }
}
