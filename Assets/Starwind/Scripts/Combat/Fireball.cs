using UnityEngine;

namespace StarwindVR
{
    /// <summary>飛び道具の見た目</summary>
    public enum ShotStyle { None, Flame, Spirit, Rock, Web, DarkStar, SunStar }

    /// <summary>
    /// 飛び道具。プレイヤーのフレア、竜の炎、ゆらりびの青い火、ゴーレムの岩に使う。
    /// 敵のものは盾でふせぐか、剣で切り払える。owner を設定した「大きな星」は、剣ではね返して敵に当てられる。
    /// </summary>
    public class Fireball : MonoBehaviour
    {
        bool fromPlayer, done;
        int damage;
        Vector3 velocity;
        float life = 4f;
        string source;
        Transform visual;
        float size;
        ShotStyle style;
        bool reflected;

        /// <summary>はね返したときに飛んでいく相手（null なら はね返せない）</summary>
        public Enemy Owner;
        /// <summary>プレイヤーを追いかける強さ（度/秒）</summary>
        public float Homing;

        public static Fireball Spawn(Vector3 pos, Vector3 dir, float speed, bool fromPlayer, int damage, float size, string source, ShotStyle style = ShotStyle.Flame)
        {
            var go = new GameObject(fromPlayer ? "PlayerFire" : "EnemyFire");
            go.transform.position = pos;
            var vis = style == ShotStyle.Spirit ? ModelFactory.SpiritOrb(size)
                    : style == ShotStyle.Rock ? ModelFactory.Boulder(size)
                    : style == ShotStyle.Web ? ModelFactory.WebBall(size)
                    : style == ShotStyle.DarkStar || style == ShotStyle.SunStar ? ModelFactory.DarkStar(size, style == ShotStyle.SunStar)
                    : ModelFactory.FireOrb(size, fromPlayer);
            vis.transform.SetParent(go.transform, false);
            var col = go.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = size * 0.5f;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var f = go.AddComponent<Fireball>();
            f.fromPlayer = fromPlayer;
            f.damage = damage;
            f.velocity = dir.normalized * speed;
            f.source = source;
            f.visual = vis.transform;
            f.size = size;
            f.style = style;
            return f;
        }

        void Update()
        {
            if (done) return;
            float dt = Time.deltaTime;
            if (reflected && Owner != null) // はね返した星は かならず持ち主へ
                velocity = (Owner.Center - transform.position).normalized * velocity.magnitude;
            else if (Homing > 0f && !fromPlayer && Game.Rig != null)
                velocity = Vector3.RotateTowards(velocity, Game.Rig.Head.position - transform.position, Homing * Mathf.Deg2Rad * dt, 0f);
            transform.position += velocity * dt;
            visual.Rotate(300f * dt, 200f * dt, 0f);
            life -= dt;
            Vector3 p = transform.position;
            if (life <= 0f) Explode(false);
            else if (p.y < World.SurfaceAt(p.x, p.z)) Explode(true);
        }

        void OnTriggerEnter(Collider other)
        {
            if (done) return;
            if (fromPlayer)
            {
                if (other.GetComponentInParent<VRRig>() != null) return;
                var e = other.GetComponentInParent<Enemy>();
                if (e != null)
                {
                    if (e.IsDead) { }
                    else if (reflected) e.OnReflected(damage, transform.position, velocity);
                    else e.OnPlayerHit(damage, transform.position, velocity, false);
                    Explode(true);
                    return;
                }
                if (other.isTrigger) return;
                Explode(true);
            }
            else
            {
                var rig = Game.Rig;
                if (other.GetComponent<Shield>() != null)
                {
                    rig.Shield.OnBlock(transform.position);
                    Game.Msg.Log($"{source}の こうげきを たてで ふせいだ！");
                    Explode(true);
                    return;
                }
                if (other.GetComponent<Sword>() != null && rig.Sword.Speed > (Owner != null ? 1.6f : 2.5f))
                {
                    if (Owner != null && !Owner.IsDead)
                    {
                        Reflect();
                        return;
                    }
                    Game.Msg.Log(style == ShotStyle.Rock ? "けんで いわを くだいた！" : style == ShotStyle.Web ? "けんで くもの いとを きりさいた！" : style == ShotStyle.Flame ? "けんで ほのおを きりはらった！" : "けんで やみを きりはらった！");
                    Game.Audio.Play("hit", transform.position, 0.8f);
                    XRUtil.Haptic(false, 0.8f, 0.1f);
                    Explode(true);
                    return;
                }
                if (other.GetComponent<PlayerHurtbox>() != null)
                {
                    Game.Manager.DamagePlayer(damage, source, false, transform.position);
                    if (style == ShotStyle.Web && !Game.Manager.PlayerDown)
                    {
                        rig.Slow(3f);
                        Game.Msg.Log("くもの いとが からみついて うごきが にぶい！");
                    }
                    Explode(true);
                    return;
                }
                if (other.isTrigger || other.GetComponentInParent<Enemy>() != null || other.GetComponentInParent<VRRig>() != null) return;
                Explode(true);
            }
        }

        Color BurstColor => fromPlayer ? new Color(1f, 0.6f, 0.15f)
            : style == ShotStyle.Spirit ? new Color(0.35f, 0.75f, 1f)
            : style == ShotStyle.Rock ? new Color(0.75f, 0.68f, 0.6f)
            : style == ShotStyle.Web ? new Color(0.9f, 0.92f, 1f)
            : style == ShotStyle.DarkStar ? new Color(0.65f, 0.4f, 1f)
            : style == ShotStyle.SunStar ? new Color(1f, 0.8f, 0.3f)
            : new Color(1f, 0.3f, 0.1f);

        /// <summary>剣で打ちかえす。</summary>
        void Reflect()
        {
            reflected = true;
            fromPlayer = true;
            life = 4f;
            damage = Mathf.RoundToInt(Game.Stats.Atk * 1.6f);
            velocity = (Owner.Center - transform.position).normalized * 15f;
            Effects.Burst(transform.position, Color.white, size * 1.6f, 0.2f);
            Game.Msg.Log("おおきな 星を はねかえした！");
            Game.Audio.Play("crit", transform.position, 1f);
            XRUtil.Haptic(false, 1f, 0.2f);
        }

        void Explode(bool fx)
        {
            done = true;
            if (fx)
            {
                Effects.Burst(transform.position, BurstColor, size * 2.5f, 0.3f);
                Game.Audio.Play("explode", transform.position, 0.8f);
            }
            Destroy(gameObject);
        }
    }
}
