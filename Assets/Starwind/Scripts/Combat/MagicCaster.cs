using UnityEngine;

namespace StarwindVR
{
    /// <summary>じゅもん（フレア／メガフレア／ヒール）と、やくそう。</summary>
    public class MagicCaster : MonoBehaviour
    {
        VRRig rig;
        float cooldown;

        void Start() => rig = GetComponent<VRRig>();

        void Update()
        {
            cooldown -= Time.deltaTime;
            if (rig == null || rig.InputLocked || Game.Manager == null || Game.Manager.PlayerDown) return;
            if (Game.Msg != null && Game.Msg.InDialogue) return;
            if (cooldown > 0f || !Game.Quest.HasSword) return; // 剣を抜いて力に目覚めるまでは使えない

            if (GameInput.CastFire.WasPressedThisFrame()) CastFire();
            else if (GameInput.CastHeal.WasPressedThisFrame()) CastHeal();
            else if (GameInput.UsePotion.WasPressedThisFrame()) UsePotion();
        }

        void CastFire()
        {
            var s = Game.Stats;
            bool mega = s.KnowsMegaFlare;
            int cost = mega ? 5 : 3;
            if (!s.UseMP(cost))
            {
                Game.Msg.Log("MPが たりない！");
                Game.Audio.Play("error");
                cooldown = 0.4f;
                return;
            }
            Vector3 origin, dir;
            if (rig.XRActive)
            {
                dir = rig.LeftHand.up; // こぶしの前方
                origin = rig.LeftHand.position + dir * 0.3f;
            }
            else
            {
                dir = rig.Head.forward;
                origin = rig.Head.position + dir * 0.6f + Vector3.down * 0.15f;
            }
            Fireball.Spawn(origin, dir, 13f, true, Combat.PlayerMagic(mega), mega ? 0.45f : 0.28f, "あなた");
            Game.Msg.Log(mega ? "あなたは メガフレアを となえた！" : "あなたは フレアを となえた！");
            Game.Audio.Play("cast", origin, 0.9f);
            XRUtil.Haptic(true, 0.5f, 0.1f);
            cooldown = 0.45f;
        }

        void CastHeal()
        {
            var s = Game.Stats;
            if (!s.KnowsHeal)
            {
                Game.Msg.Log("まだ かいふくの じゅもんを おぼえていない。（レベル3で おぼえる）");
                Game.Audio.Play("error");
                cooldown = 0.4f;
                return;
            }
            if (!s.UseMP(5))
            {
                Game.Msg.Log("MPが たりない！");
                Game.Audio.Play("error");
                cooldown = 0.4f;
                return;
            }
            int healed = s.Heal(35 + s.Level * 4);
            Game.Msg.Log($"あなたは ヒールを となえた！ HPが {healed} かいふくした！");
            Game.Audio.Play("heal");
            Effects.Sparkle(rig.Head.position + Vector3.down * 0.6f, new Color(0.5f, 1f, 0.7f), 14, 0.5f);
            cooldown = 0.6f;
        }

        void UsePotion()
        {
            var s = Game.Stats;
            if (s.Potions <= 0)
            {
                Game.Msg.Log("やくそうを もっていない！");
                Game.Audio.Play("error");
                cooldown = 0.4f;
                return;
            }
            s.Potions--;
            int healed = s.Heal(40);
            Game.Msg.Log($"やくそうを つかった！ HPが {healed} かいふくした！（のこり {s.Potions}こ）");
            Game.Audio.Play("potion");
            Effects.Sparkle(rig.Head.position + Vector3.down * 0.6f, new Color(0.6f, 1f, 0.4f), 10, 0.4f);
            cooldown = 0.6f;
        }
    }
}
