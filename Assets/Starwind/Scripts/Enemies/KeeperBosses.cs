using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 中ボス「よるぐもの女王」（月のカギの番人）。
    /// かみつき／糸玉（あたると足がおそくなる）／地面からの足づき／大ジャンプ／こぐもを よぶ。
    /// </summary>
    public class SpiderQueenBoss : BossEnemy
    {
        static readonly Color Pink = new Color(1f, 0.25f, 0.5f);
        readonly List<Enemy> brood = new List<Enemy>();
        int summoned;

        public override float BarHeight => 4.1f;
        protected override Vector3 Muzzle => transform.position + Vector3.up * 1.4f + transform.forward * 1.9f;

        protected override void OnEnraged() => Game.Msg.Log("よるぐもの女王は あしを ふみならして いかりくるった！");

        protected override void OnReset()
        {
            summoned = 0;
            ClearBrood();
        }

        void ClearBrood()
        {
            foreach (var e in brood)
                if (e != null && !e.IsDead)
                {
                    Effects.Burst(e.transform.position + Vector3.up * 0.4f, Pink, 1f, 0.3f);
                    Destroy(e.gameObject);
                }
            brood.Clear();
        }

        protected override void OnDefeated() => ClearBrood();

        protected override IEnumerator BattleLoop()
        {
            int last = -1;
            while (!IsDead)
            {
                yield return WaitWhileDown();
                yield return TurnTo(PlayerPos, 0.4f / SpeedMul);
                if (summoned < (HP < Def.hp * 0.3f ? 2 : HP < Def.hp * 0.65f ? 1 : 0))
                {
                    yield return Summon();
                    continue;
                }
                float dist = Game.FlatDistance(transform.position, PlayerPos);
                int move = dist < 4.6f && last != 0 ? 0 : Random.Range(1, 4);
                if (move == last) move = move == 3 ? 1 : move + 1;
                last = move;
                switch (move)
                {
                    case 0: yield return Strike(Def.windup, Def.attackRange, 1f, Def.lunge); yield return EaseBack(); break;
                    case 1: yield return WebShot(); break;
                    case 2: yield return LegStabs(); break;
                    default: yield return Leap(); break;
                }
                yield return Rest(Def.recover);
                if (Game.FlatDistance(transform.position, PlayerPos) > 5f) yield return Approach(1.4f, 3.6f);
            }
        }

        IEnumerator WebShot()
        {
            Game.Msg.Log("よるぐもの女王は いとを はきだした！");
            telegraph = true;
            yield return Anim(0.8f / SpeedMul, k => rig.neckPitch = -25f * k, true, 6f);
            telegraph = false;
            for (int i = 0; i < (enraged ? 3 : 2); i++)
            {
                Fan(ShotStyle.Web, 3, 16f, 8.5f, 0.4f, 0.35f);
                yield return Anim(0.35f, k => rig.neckPitch = Mathf.Lerp(15f, -10f, k), true, 6f);
            }
            rig.neckPitch = 0f;
        }

        IEnumerator LegStabs()
        {
            Game.Msg.Log("じめんの したから するどい あしが つきだしてくる！");
            Game.Audio.Play("windup", transform.position, 1f);
            for (int i = 0; i < (enraged ? 5 : 3); i++)
            {
                Mark(PlayerPos, 1.3f, 1.15f, 0.8f, Pink);
                yield return Anim(0.55f / SpeedMul, k => rig.lean = -12f * Mathf.Sin(k * Mathf.PI), true, 4f);
            }
            yield return new WaitForSeconds(0.7f);
        }

        IEnumerator Leap()
        {
            Game.Msg.Log("よるぐもの女王が そらへ とびあがった！ あしもとの かげに ちゅうい！");
            telegraph = true;
            yield return Anim(0.6f / SpeedMul, k => rig.lean = 14f * k, true, 6f);
            telegraph = false;
            airborne = true;
            Vector3 a = transform.position;
            Game.Audio.Play("swing", a, 1f);
            yield return Anim(0.55f, k => { rig.lean = -20f; transform.position = a + Vector3.up * 13f * k * k; });

            Vector3 to = PlayerPos;
            if (Game.FlatDistance(to, arena) > arenaRadius - 2.5f) to = arena + Game.Flat(to - arena).normalized * (arenaRadius - 2.5f);
            to = World.Ground(to.x, to.z);
            GroundMark.Create(to, 3.1f, 1.45f, Mathf.RoundToInt(Def.atk * 1.2f), Def.name, Pink);
            transform.position = to + Vector3.up * 13f;
            yield return new WaitForSeconds(1.2f);
            yield return Anim(0.25f, k => { rig.lean = 0f; transform.position = to + Vector3.up * 13f * (1f - k * k); });
            airborne = false;
            XRUtil.Haptic(true, 0.8f, 0.2f);
            XRUtil.Haptic(false, 0.8f, 0.2f);
            yield return new WaitForSeconds(1.1f); // 着地の すき
        }

        IEnumerator Summon()
        {
            summoned++;
            Game.Msg.Log("よるぐもの女王は こぐもたちを よびよせた！");
            yield return Roar(1f);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 p = transform.position + transform.right * 2.8f * s;
                var e = Spawn(EnemyKind.Spiderling, World.Ground(p.x, p.z), null);
                e.transform.SetParent(transform.parent, true);
                Effects.Burst(e.transform.position + Vector3.up * 0.4f, Pink, 1f, 0.3f);
                brood.Add(e);
            }
        }
    }

    /// <summary>
    /// 中ボス「まどうしゼルグ」（太陽のカギの番人）。
    /// 火の連射／日ばしらの包囲／はねかえせる太陽／姿を消して移動。近づかれると杖でなぐる。
    /// </summary>
    public class SorcererBoss : BossEnemy
    {
        static readonly Color Gold = new Color(1f, 0.65f, 0.15f);

        public override float BarHeight => 3.9f;
        protected override Vector3 Muzzle => transform.position + Vector3.up * 2.2f + transform.forward * 1.1f + transform.right * 0.5f;

        protected override void OnInterrupted() => SetVisible(true);
        protected override void OnEnraged() => Game.Msg.Log("ゼルグ「わが 太陽よ…… すべてを やきつくせ！」");

        protected override IEnumerator Intro()
        {
            Game.Msg.Log("ゼルグ「太陽のカギは わたさぬ。 この せかいに あさは いらぬ……」");
            Game.Audio.Play("laugh", transform.position, 1f);
            yield return Anim(1.8f, k => rig.armAngle = -120f * Mathf.Sin(k * Mathf.PI), true, 4f);
            rig.armAngle = 0f;
        }

        protected override IEnumerator BattleLoop()
        {
            int n = 0;
            while (!IsDead)
            {
                yield return WaitWhileDown();
                yield return TurnTo(PlayerPos, 0.35f / SpeedMul);
                float dist = Game.FlatDistance(transform.position, PlayerPos);
                if (dist < 3.2f && Random.value < 0.65f)
                {
                    yield return Strike(0.8f, Def.attackRange, 0.9f, Def.lunge);
                    yield return EaseBack();
                }
                else
                {
                    switch (n++ % 3)
                    {
                        case 0: yield return Volley(); break;
                        case 1: yield return Pillars(); break;
                        default: yield return BigStar(ShotStyle.SunStar, 0.75f); break;
                    }
                }
                yield return Rest(Def.recover); // 近づいて斬る チャンス
                if (n % 2 == 0) yield return Blink(Random.Range(5.5f, 8f), Gold);
            }
        }

        IEnumerator Volley()
        {
            telegraph = true;
            Game.Audio.Play("cast", transform.position, 1f);
            yield return Anim(0.8f / SpeedMul, k => rig.armAngle = -120f * k, true, 6f);
            telegraph = false;
            for (int i = 0; i < (enraged ? 4 : 3); i++)
            {
                Fan(ShotStyle.Flame, i % 2 == 0 ? 1 : 3, 13f, 9f, 0.38f, 0.65f);
                yield return Anim(0.42f / SpeedMul, k => rig.armAngle = Mathf.Lerp(-70f, -110f, k), true, 7f);
            }
            rig.armAngle = 0f;
        }

        IEnumerator Pillars()
        {
            Game.Msg.Log("ゼルグは 日ばしらを よびだした！ えんの そとへ にげろ！");
            Game.Audio.Play("cast", transform.position, 1f);
            Vector3 c = PlayerPos;
            float off = Random.Range(0f, 360f);
            Mark(c, 1.6f, 1.4f, 0.9f, Gold);
            for (int i = 0; i < (enraged ? 5 : 3); i++) // すきまを 1 か所あける
            {
                float a = (off + i * 60f) * Mathf.Deg2Rad;
                Mark(c + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 3.2f, 1.5f, 1.4f, 0.9f, Gold);
            }
            yield return Anim(1.5f / SpeedMul, k => rig.armAngle = -170f * Mathf.Sin(k * Mathf.PI), true, 4f);
            rig.armAngle = 0f;
        }
    }
}
