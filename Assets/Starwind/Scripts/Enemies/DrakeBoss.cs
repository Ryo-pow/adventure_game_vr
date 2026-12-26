using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// ボス「エンバードレイク」。
    /// かみつき（近距離）／しっぽ回転（近距離・範囲）／ひのたま連射（遠距離）。HPが半分を切ると怒って速くなる。
    /// </summary>
    public class DrakeBoss : BossEnemy
    {
        public override float BarHeight => 5.6f;
        protected override bool CanStart => Game.Quest.LairOpen;

        protected override void OnReset()
        {
            rig.flapAngle = 8f;
            rig.flapSpeed = 2.5f;
        }

        protected override IEnumerator Intro() => Roar();

        protected override IEnumerator BattleLoop()
        {
            while (!IsDead)
            {
                if (Game.Manager.PlayerDown)
                {
                    yield return null;
                    continue;
                }
                Vector3 p = PlayerPos;
                yield return TurnTo(p, 0.5f / SpeedMul);
                float dist = Game.FlatDistance(transform.position, p);
                if (dist < 7f)
                {
                    if (Random.value < 0.6f) yield return Bite();
                    else yield return TailSwipe();
                }
                else if (dist > 12f && Random.value < 0.5f)
                {
                    yield return Approach(1.6f, 6f);
                }
                else
                {
                    yield return FireVolley(enraged ? 5 : 3);
                }
                yield return new WaitForSeconds(Def.recover / SpeedMul);
            }
        }

        IEnumerator Roar()
        {
            Game.Msg.Log($"{Def.name}が ほえた！");
            Game.Audio.Play("roar", transform.position, 1f);
            rig.flapAngle = 30f;
            rig.flapSpeed = 6f;
            float t = 0f;
            while (t < 1.6f)
            {
                t += Time.deltaTime;
                rig.neckPitch = Mathf.Lerp(0f, -35f, Mathf.Clamp01(t / 0.4f));
                rig.jawOpen = Mathf.Lerp(0f, 35f, Mathf.Clamp01(t / 0.4f));
                Face(PlayerPos, 3f, Time.deltaTime);
                yield return null;
            }
            rig.neckPitch = 0f;
            rig.jawOpen = 0f;
            rig.flapAngle = 10f;
            rig.flapSpeed = 3f;
        }

        IEnumerator Bite()
        {
            float wind = Def.windup / SpeedMul;
            telegraph = true;
            Game.Audio.Play("windup", transform.position, 1f);
            float t = 0f;
            while (t < wind)
            {
                t += Time.deltaTime;
                float k = t / wind;
                rig.neckPitch = Mathf.Lerp(0f, -30f, k);
                rig.jawOpen = Mathf.Lerp(0f, 40f, k);
                Face(PlayerPos, 5f, Time.deltaTime);
                yield return null;
            }
            telegraph = false;
            t = 0f;
            bool hit = false;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float k = t / 0.3f;
                rig.neckPitch = Mathf.Lerp(-30f, 45f, k);
                rig.jawOpen = Mathf.Lerp(40f, 0f, k);
                if (!hit && t > 0.18f)
                {
                    hit = true;
                    Game.Audio.Play("bite", rig.head.position, 1f);
                    ResolveMelee(Def.atk, 3.4f, rig.head.position);
                }
                yield return null;
            }
            yield return new WaitForSeconds(0.5f); // すき（頭が下がっている＝チャンス）
            t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                rig.neckPitch = Mathf.Lerp(45f, 0f, t / 0.4f);
                yield return null;
            }
        }

        IEnumerator TailSwipe()
        {
            Game.Msg.Log($"{Def.name}は しっぽを ふりあげた！");
            float wind = Def.windup / SpeedMul;
            telegraph = true;
            Game.Audio.Play("windup", transform.position, 1f);
            yield return new WaitForSeconds(wind);
            telegraph = false;
            float t = 0f;
            bool hit = false;
            float startYaw = transform.eulerAngles.y;
            while (t < 0.7f)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / 0.7f);
                transform.rotation = Quaternion.Euler(0f, startYaw + 360f * k, 0f);
                if (!hit && t > 0.35f)
                {
                    hit = true;
                    Game.Audio.Play("swing", transform.position, 1f);
                    if (Game.FlatDistance(transform.position, PlayerPos) < 6.5f)
                        ResolveMelee(Mathf.RoundToInt(Def.atk * 0.8f), 99f, transform.position + Vector3.up * 1.5f);
                }
                yield return null;
            }
        }

        IEnumerator FireVolley(int count)
        {
            Game.Msg.Log($"{Def.name}は ひのたまを はいた！");
            float wind = Def.windup / SpeedMul;
            telegraph = true;
            float t = 0f;
            while (t < wind)
            {
                t += Time.deltaTime;
                float k = t / wind;
                rig.neckPitch = Mathf.Lerp(0f, -25f, k);
                rig.jawOpen = Mathf.Lerp(0f, 30f, k);
                Face(PlayerPos, 5f, Time.deltaTime);
                yield return null;
            }
            telegraph = false;
            for (int i = 0; i < count; i++)
            {
                if (IsDead) yield break;
                Vector3 mouth = rig.head.TransformPoint(new Vector3(0f, -0.2f, 1.3f));
                Vector3 target = PlayerPos + new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(-0.3f, 0.2f), Random.Range(-0.6f, 0.6f));
                Fireball.Spawn(mouth, target - mouth, enraged ? 11f : 9f, false, Mathf.RoundToInt(Def.atk * 0.75f), 0.5f, Def.name);
                Game.Audio.Play("fire", mouth, 1f);
                Face(PlayerPos, 8f, 0.1f);
                yield return new WaitForSeconds(0.45f / SpeedMul);
            }
            t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                rig.neckPitch = Mathf.Lerp(-25f, 0f, t / 0.3f);
                rig.jawOpen = Mathf.Lerp(30f, 0f, t / 0.3f);
                yield return null;
            }
        }

        protected override void OnEnraged() => Game.Msg.Log($"{Def.name}は はげしく いかりくるっている！");

        protected override void OnDefeated() => Game.Manager.OnBossDefeated();

        protected override IEnumerator DeathRoutine()
        {
            Game.Audio.Play("roar", transform.position, 1f);
            rig.ResetPose();
            rig.flapAngle = 0f;
            float t = 0f;
            Vector3 start = transform.position;
            while (t < 2.5f)
            {
                t += Time.deltaTime;
                rig.neckPitch = Mathf.Lerp(0f, 50f, t / 2.5f);
                transform.position = start + Vector3.down * (t / 2.5f) * 2.5f;
                if (Random.value < 0.15f)
                    Effects.Burst(transform.position + Random.insideUnitSphere * 2f + Vector3.up * 2f, new Color(1f, 0.5f, 0.2f), 1.2f, 0.4f);
                yield return null;
            }
            Effects.Burst(start + Vector3.up * 2f, new Color(1f, 0.9f, 0.6f), 5f, 0.6f);
            Game.Audio.Play("explode", start, 1f);
            Destroy(gameObject);
        }
    }
}
