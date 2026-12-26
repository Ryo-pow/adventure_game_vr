using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 通常モンスターの AI：うろつく → 見つけたら追う → 赤く光って溜める → 飛びかかる → すき。
    /// 溜め中に剣を当てるとひるむ。飛びかかりは盾でふせげる／後ろに下がってよけられる。
    /// EnemyDef.shot を設定したモンスターは、離れていると飛び道具も使う。
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        /// <summary>いま出ているモンスター全員</summary>
        public static readonly System.Collections.Generic.List<Enemy> All = new System.Collections.Generic.List<Enemy>();

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>戦っている相手のうち、いちばん近いもの（いなければ null）</summary>
        public static Enemy NearestFoe(Vector3 p, float range)
        {
            Enemy best = null;
            foreach (var e in All)
            {
                if (e == null || !e.engaged || e.IsDead) continue;
                float d = Game.FlatDistance(p, e.transform.position);
                if (d > range + (e.Def.tier == MonsterTier.Boss ? 14f : 0f)) continue;
                range = d;
                best = e;
            }
            return best;
        }

        public EnemyDef Def { get; private set; }
        public int HP { get; protected set; }
        public bool IsDead { get; protected set; }
        public bool IsEngaged => engaged;
        public EnemySpawner Spawner;
        /// <summary>体のまんなか（はね返した星の ねらい先）</summary>
        public Vector3 Center => transform.position + Vector3.up * Def.height * 0.5f;
        /// <summary>体力バーを出す高さ</summary>
        public virtual float BarHeight => Def.height + 0.9f;

        protected enum State { Wander, Chase, Windup, Attack, Recover, Stagger, Return }

        protected CreatureRig rig;
        protected State state;
        protected float stateTime;
        protected Vector3 home;
        protected bool engaged;
        protected bool telegraph; // 赤く点滅させる（攻撃の予告）

        Vector3 wanderTarget;
        bool attackDone, shooting;
        float nextShot;
        Vector3 knockDir;
        float whiteTimer;
        int flashMode = -1;
        MeshRenderer[] rends;
        Material[][] origMats, redMats, whiteMats;

        const float MinHitHeight = 0.95f, MinHitRadius = 0.32f;

        public static Enemy Spawn(EnemyKind kind, Vector3 groundPos, EnemySpawner spawner)
        {
            var def = EnemyDefs.Get(kind);
            var go = ModelFactory.Creature(kind);
            go.transform.SetPositionAndRotation(groundPos + Vector3.up * def.hover, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

            // 小さなモンスターは、床までかがまなくても剣がとどくように 当たり判定を高めにする
            float hitHeight = def.flying ? def.height : Mathf.Max(def.height, MinHitHeight);
            var col = go.AddComponent<CapsuleCollider>();
            col.radius = Mathf.Max(def.radius, MinHitRadius);
            col.height = Mathf.Max(hitHeight, col.radius * 2f);
            col.center = new Vector3(0f, hitHeight * 0.5f, 0f);

            var shadow = ModelFactory.BlobShadow(def.radius * 1.3f);
            shadow.transform.SetParent(go.transform, false);
            shadow.transform.localPosition = new Vector3(0f, 0.02f - def.hover, 0f);

            Enemy e;
            if (kind == EnemyKind.EmberDrake)
            {
                col.direction = 2; // Z 方向に長い
                col.radius = 1.0f;
                col.height = 3.6f;
                col.center = new Vector3(0f, 1.9f, 0f);
                var r = go.GetComponent<CreatureRig>();
                var hc = r.head.gameObject.AddComponent<BoxCollider>();
                hc.center = new Vector3(0f, 0f, 0.5f);
                hc.size = new Vector3(1.0f, 0.9f, 1.8f);
                var nc = r.neck.gameObject.AddComponent<CapsuleCollider>();
                nc.center = new Vector3(0f, 0.7f, 0.5f);
                nc.radius = 0.45f;
                nc.height = 1.8f;
                e = go.AddComponent<DrakeBoss>();
            }
            else if (kind == EnemyKind.SpiderQueen)
            {
                var hc = go.GetComponent<CreatureRig>().head.gameObject.AddComponent<SphereCollider>();
                hc.radius = 0.5f;
                e = go.AddComponent<SpiderQueenBoss>();
            }
            else if (kind == EnemyKind.Sorcerer) e = go.AddComponent<SorcererBoss>();
            else if (kind == EnemyKind.NightKing) e = go.AddComponent<NightKingBoss>();
            else if (kind == EnemyKind.NightEmperor) e = go.AddComponent<NightEmperorBoss>();
            else e = go.AddComponent<Enemy>();
            e.Init(def, spawner);
            return e;
        }

        public virtual void Init(EnemyDef def, EnemySpawner spawner)
        {
            Def = def;
            HP = def.hp;
            Spawner = spawner;
            home = transform.position;
            wanderTarget = home;
            rig = GetComponent<CreatureRig>();

            var all = GetComponentsInChildren<MeshRenderer>();
            var list = new System.Collections.Generic.List<MeshRenderer>();
            foreach (var r in all)
                if (r.gameObject.name != "BlobShadow") list.Add(r);
            rends = list.ToArray();
            origMats = new Material[rends.Length][];
            redMats = new Material[rends.Length][];
            whiteMats = new Material[rends.Length][];
            for (int i = 0; i < rends.Length; i++)
            {
                origMats[i] = rends[i].sharedMaterials;
                int n = origMats[i].Length;
                redMats[i] = new Material[n];
                whiteMats[i] = new Material[n];
                for (int k = 0; k < n; k++)
                {
                    redMats[i][k] = MaterialLibrary.FlashRed;
                    whiteMats[i][k] = MaterialLibrary.FlashWhite;
                }
            }
        }

        protected Vector3 PlayerPos => Game.Rig.Head.position;

        protected void Enter(State s)
        {
            state = s;
            stateTime = 0f;
            attackDone = false;
        }

        protected virtual void Update()
        {
            if (IsDead || Def == null || Game.Rig == null || Game.Manager == null) return;
            float dt = Time.deltaTime;
            stateTime += dt;

            Vector3 p = PlayerPos;
            float dist = Game.FlatDistance(transform.position, p);
            if (HideWhenFar(dist)) return;
            bool canFight = !Game.Manager.PlayerDown && !Game.Manager.IsSafeZone(p);
            if (rig) rig.moveAmount = 0f;
            telegraph = false;

            switch (state)
            {
                case State.Wander:
                    if (canFight && dist < Def.aggro)
                    {
                        Engage();
                        Enter(State.Chase);
                        break;
                    }
                    if (Game.FlatDistance(transform.position, wanderTarget) < 0.4f || stateTime > 5f)
                    {
                        Vector2 r = Random.insideUnitCircle * 5f;
                        wanderTarget = home + new Vector3(r.x, 0f, r.y);
                        stateTime = 0f;
                    }
                    MoveTo(wanderTarget, Def.speed * 0.35f, dt);
                    break;

                case State.Chase:
                    if (!canFight || dist > Def.aggro * 2f || Game.FlatDistance(transform.position, home) > Def.leash)
                    {
                        Enter(State.Return);
                        break;
                    }
                    bool canShoot = Def.shot != ShotStyle.None && dist <= Def.shotRange && Time.time >= nextShot;
                    if (dist <= Def.attackRange || canShoot)
                    {
                        shooting = dist > Def.attackRange;
                        if (shooting) nextShot = Time.time + Def.shotInterval;
                        Enter(State.Windup);
                        Game.Audio.Play("windup", transform.position, 0.6f);
                        break;
                    }
                    if (dist > Def.keepDistance) MoveTo(p, Def.speed, dt);
                    else Face(p, 6f, dt); // 飛び道具の相手は、間合いをとってようすを見る
                    break;

                case State.Windup:
                    telegraph = true;
                    Face(p, 10f, dt);
                    WindupPose(Mathf.Clamp01(stateTime / Def.windup));
                    if (stateTime >= Def.windup) Enter(State.Attack);
                    break;

                case State.Attack:
                {
                    float k = Mathf.Clamp01(stateTime / 0.25f);
                    AttackPose(k);
                    if (!shooting && k < 1f && dist > 0.7f + Def.radius) transform.position += transform.forward * (Def.lunge / 0.25f) * dt;
                    if (!attackDone && stateTime >= 0.15f)
                    {
                        attackDone = true;
                        if (shooting)
                        {
                            Shoot();
                            break;
                        }
                        Vector3 origin = transform.position + Vector3.up * Def.height * 0.6f + transform.forward * Def.radius;
                        ResolveMelee(Def.atk, Def.attackRange + 0.6f, origin);
                    }
                    if (stateTime >= 0.3f) Enter(State.Recover);
                    break;
                }

                case State.Recover:
                    RecoverPose(Mathf.Clamp01(stateTime / 0.4f));
                    Face(p, 3f, dt);
                    if (stateTime >= Def.recover) Enter(canFight ? State.Chase : State.Return);
                    break;

                case State.Stagger:
                    transform.position += knockDir * Mathf.Lerp(4f, 0f, stateTime / 0.35f) * dt;
                    if (stateTime >= 0.35f) Enter(State.Chase);
                    break;

                case State.Return:
                    if (canFight && dist < Def.aggro * 0.6f && Game.FlatDistance(home, p) < Def.leash)
                    {
                        Enter(State.Chase);
                        break;
                    }
                    MoveTo(home, Def.speed, dt);
                    if (Game.FlatDistance(transform.position, home) < 1f)
                    {
                        HP = Def.tier == MonsterTier.Boss ? Def.hp : Mathf.Min(Def.hp, HP + Def.hp / 2);
                        engaged = false;
                        Enter(State.Wander);
                    }
                    break;
            }

            UpdateFlash(dt);
            SnapToGround();
        }

        // --- ポーズ（腕・体・首） ---
        protected virtual void WindupPose(float k)
        {
            if (!rig) return;
            rig.armAngle = Mathf.Lerp(0f, -200f, k);
            rig.lean = Mathf.Lerp(0f, -15f, k);
            rig.neckPitch = Mathf.Lerp(0f, -20f, k);
            rig.jawOpen = Mathf.Lerp(0f, 32f, k);
        }

        protected virtual void AttackPose(float k)
        {
            if (!rig) return;
            rig.armAngle = Mathf.Lerp(-200f, -40f, k);
            rig.lean = Mathf.Lerp(-15f, 20f, k);
            rig.neckPitch = Mathf.Lerp(-20f, 25f, k);
            rig.jawOpen = Mathf.Lerp(32f, 0f, k);
        }

        protected virtual void RecoverPose(float k)
        {
            if (!rig) return;
            rig.armAngle = Mathf.Lerp(-40f, 0f, k);
            rig.lean = Mathf.Lerp(20f, 0f, k);
            rig.neckPitch = Mathf.Lerp(25f, 0f, k);
        }

        // --- 移動 ---
        protected void MoveTo(Vector3 target, float speed, float dt)
        {
            Vector3 dir = Game.Flat(target - transform.position);
            if (dir.sqrMagnitude < 0.01f) return;
            Face(target, 6f, dt);
            Vector3 next = transform.position + dir.normalized * speed * dt;
            // 村・ほこら・水の中には入らない
            if (World.InSafeArea(next, 1f)) return;
            if (World.HeightAt(next.x, next.z) < World.WaterLevel + 0.2f) return;
            transform.position = next;
            if (rig) rig.moveAmount = Mathf.Clamp01(speed / Mathf.Max(0.1f, Def.speed));
        }

        protected void Face(Vector3 target, float turnSpeed, float dt)
        {
            Vector3 dir = Game.Flat(target - transform.position);
            if (dir.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-turnSpeed * dt));
        }

        protected void SnapToGround()
        {
            Vector3 pos = transform.position;
            float g = World.SurfaceAt(pos.x, pos.z);
            float hover = Def.flying ? Def.hover + Mathf.Sin(Time.time * 3f + GetInstanceID()) * 0.12f : 0f;
            pos.y = g + hover;
            transform.position = pos;
        }

        // --- 攻撃 ---
        void Shoot()
        {
            Vector3 from = transform.position + Vector3.up * (Def.height * 0.75f) + transform.forward * (Def.radius + 0.4f);
            Vector3 to = PlayerPos + Vector3.down * 0.15f;
            Fireball.Spawn(from, to - from, Def.shotSpeed, false, Mathf.RoundToInt(Def.atk * 0.9f), Def.shotSize, Def.name, Def.shot);
            Game.Audio.Play(Def.shot == ShotStyle.Rock ? "swing" : "fire", from, 0.8f);
        }

        protected void ResolveMelee(int atk, float reach, Vector3 origin)
        {
            Vector3 head = PlayerPos;
            if (Game.FlatDistance(origin, head) > reach || Mathf.Abs(origin.y - head.y) > 3f)
            {
                Game.Msg.Log($"{Def.name}の こうげき！ しかし ひらりと かわした！");
                return;
            }
            bool blocked = Combat.IsBlocked(origin, head);
            Game.Manager.DamagePlayer(atk, Def.name, blocked, origin);
        }

        // --- 被ダメージ ---
        public virtual void OnPlayerHit(int dmg, Vector3 point, Vector3 dir, bool crit)
        {
            if (IsDead || Game.Manager.PlayerDown) return; // 相打ちで話が二重に進まないように
            HP -= dmg;
            DamagePopup.Show(point, dmg, crit ? new Color(1f, 0.85f, 0.2f) : Color.white, crit ? 1.4f : 1f);
            whiteTimer = 0.12f;
            Game.Msg.Log(crit ? $"クリティカル！ {Def.name}に {dmg}の ダメージ！" : $"{Def.name}に {dmg}の ダメージ！");
            if (!engaged) Engage();
            if (HP <= 0)
            {
                Die();
                return;
            }
            if (Def.staggerable && state != State.Attack)
            {
                knockDir = Game.Flat(dir).normalized;
                if (knockDir == Vector3.zero) knockDir = -transform.forward;
                if (rig) rig.ResetPose();
                Enter(State.Stagger);
            }
            else if (state == State.Wander || state == State.Return)
            {
                Enter(State.Chase);
            }
        }

        /// <summary>はね返した星が当たったとき。</summary>
        public virtual void OnReflected(int dmg, Vector3 point, Vector3 dir) => OnPlayerHit(dmg, point, dir, true);

        protected void Engage()
        {
            if (engaged) return;
            engaged = true;
            Game.Manager.AnnounceEncounter(this);
        }

        protected virtual void Die()
        {
            IsDead = true;
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            ApplyFlash(0);
            Game.Manager.OnEnemyDefeated(this);
            StartCoroutine(DeathRoutine());
        }

        protected virtual IEnumerator DeathRoutine()
        {
            if (Def.Gentle) return GoHomeRoutine();
            if (Def.tier == MonsterTier.Boss) return CollapseRoutine();
            return VanishRoutine();
        }

        /// <summary>可愛い・弱いモンスター：満足して（あわてて）、ぴょんぴょん はねながら帰っていく。</summary>
        IEnumerator GoHomeRoutine()
        {
            var pink = new Color(1f, 0.55f, 0.7f);
            Game.Audio.Play("cute", transform.position, 1f);
            Effects.Sparkle(transform.position + Vector3.up * (Def.height + 0.1f), pink, 8, 0.3f);
            if (rig) rig.ResetPose();
            Vector3 away = Game.Flat(transform.position - PlayerPos).normalized;
            if (away == Vector3.zero) away = -transform.forward;
            Vector3 s0 = transform.localScale;
            float t = 0f;
            while (t < 2.6f)
            {
                float dt = Time.deltaTime;
                t += dt;
                // まず その場で 2 回はねてよろこび、それから背を向けて走っていく
                bool leaving = t > 0.9f;
                Vector3 pos = transform.position;
                if (leaving)
                {
                    Vector3 next = pos + away * 3f * dt;
                    if (!World.InSafeArea(next, 0f)) pos = next;
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(away), 1f - Mathf.Exp(-10f * dt));
                }
                else
                {
                    Face(PlayerPos, 8f, dt);
                }
                pos.y = World.SurfaceAt(pos.x, pos.z) + Mathf.Abs(Mathf.Sin(t * Mathf.PI / 0.45f)) * 0.35f;
                transform.position = pos;
                transform.localScale = s0 * Mathf.Clamp01((2.6f - t) / 0.4f);
                yield return null;
            }
            Destroy(gameObject);
        }

        /// <summary>中ボス：うめき声をあげて、地面にくずれおちる。</summary>
        IEnumerator CollapseRoutine()
        {
            Game.Audio.Play("roar", transform.position, 1f);
            if (rig) rig.ResetPose();
            Vector3 start = transform.position;
            float t = 0f, nextBurst = 0f;
            while (t < 2.4f)
            {
                t += Time.deltaTime;
                float k = t / 2.4f;
                if (rig)
                {
                    rig.lean = Mathf.Lerp(0f, 35f, k);
                    rig.neckPitch = Mathf.Lerp(0f, 30f, k);
                }
                transform.position = start + new Vector3(Random.Range(-0.04f, 0.04f), -k * k * Def.height, Random.Range(-0.04f, 0.04f));
                if (t > nextBurst)
                {
                    nextBurst = t + 0.25f;
                    Effects.Burst(start + Random.insideUnitSphere * Def.radius + Vector3.up * Def.height * 0.4f, new Color(1f, 0.85f, 0.6f), 1.2f, 0.4f);
                    XRUtil.Haptic(false, 0.4f, 0.08f);
                }
                yield return null;
            }
            Effects.Burst(start + Vector3.up, new Color(1f, 0.95f, 0.8f), 4f, 0.6f);
            Game.Audio.Play("explode", start, 1f);
            Destroy(gameObject);
        }

        IEnumerator VanishRoutine()
        {
            Game.Audio.Play("defeat", transform.position, 1f);
            Effects.Burst(transform.position + Vector3.up * Def.height * 0.5f, new Color(1f, 0.95f, 0.7f), Def.radius * 3f, 0.4f);
            Vector3 s0 = transform.localScale;
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                transform.localScale = s0 * Mathf.Max(0.01f, 1f - t / 0.5f);
                transform.Rotate(0f, 720f * Time.deltaTime, 0f);
                yield return null;
            }
            Destroy(gameObject);
        }

        /// <summary>プレイヤーがやられたときなどに、すみかへ帰らせる。</summary>
        public virtual void ForceReturn()
        {
            if (IsDead) return;
            engaged = false;
            if (rig) rig.ResetPose();
            Enter(State.Return);
        }

        /// <summary>体力も位置も最初の状態にもどす（中ボス用）。</summary>
        public void ResetToHome()
        {
            if (IsDead) return;
            HP = Def.hp;
            engaged = false;
            telegraph = false;
            transform.position = home;
            if (rig) rig.ResetPose();
            Enter(State.Wander);
        }

        // --- 点滅 ---
        protected void UpdateFlash(float dt)
        {
            whiteTimer -= dt;
            int mode = 0;
            if (whiteTimer > 0f) mode = 2;
            else if (telegraph && ((int)(Time.time * 10f)) % 2 == 0) mode = 1;
            ApplyFlash(mode);
        }

        bool hidden;

        /// <summary>遠くのボスは描画も思考も止める（霧で見えない距離なので影響なし）。</summary>
        protected bool HideWhenFar(float dist)
        {
            bool far = !engaged && dist > (hidden ? 66f : 72f);
            if (far != hidden)
            {
                hidden = far;
                foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = !far;
            }
            return far;
        }

        void ApplyFlash(int mode)
        {
            if (mode == flashMode || rends == null) return;
            flashMode = mode;
            for (int i = 0; i < rends.Length; i++)
            {
                if (!rends[i]) continue;
                rends[i].sharedMaterials = mode == 1 ? redMats[i] : mode == 2 ? whiteMats[i] : origMats[i];
            }
        }
    }
}
