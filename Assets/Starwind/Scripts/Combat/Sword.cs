using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 右手の剣。剣先の速さを測り、一定以上の速さで敵に当たるとダメージ。速いほど強い。
    /// </summary>
    public class Sword : MonoBehaviour
    {
        public const float MinSpeed = 1.6f;

        public float Speed { get; private set; }

        Transform tip, mid;
        GameObject model;
        Vector3 lastTipLocal;
        float lastWhoosh;
        readonly Dictionary<Enemy, float> lastHit = new Dictionary<Enemy, float>();

        public static Sword Create(Transform hand, int tier)
        {
            var go = new GameObject("Sword");
            go.transform.SetParent(hand, false);
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0f, 0.65f);
            col.size = new Vector3(0.05f, 0.09f, 1.1f);
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var s = go.AddComponent<Sword>();
            s.tip = new GameObject("Tip").transform;
            s.tip.SetParent(go.transform, false);
            s.tip.localPosition = new Vector3(0f, 0f, 1.15f);
            s.mid = new GameObject("Mid").transform;
            s.mid.SetParent(go.transform, false);
            s.mid.localPosition = new Vector3(0f, 0f, 0.7f);
            s.SetTier(tier);
            return s;
        }

        public void SetTier(int tier)
        {
            if (model != null) Destroy(model);
            model = ModelFactory.Sword(tier);
            model.transform.SetParent(transform, false);
        }

        void Update()
        {
            var rig = Game.Rig;
            if (rig == null) return;
            // プレイヤーの移動・回転の影響を除くため、リグ基準で測る
            Vector3 tl = rig.transform.InverseTransformPoint(tip.position);
            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            float v = (tl - lastTipLocal).magnitude / dt;
            lastTipLocal = tl;
            if (v > 30f) v = 0f; // ワープ直後など
            Speed = Mathf.Lerp(Speed, v, 0.6f);

            if (Speed > 4.5f && Time.time - lastWhoosh > 0.35f)
            {
                lastWhoosh = Time.time;
                Game.Audio.Play("swing", tip.position, 0.45f);
            }
        }

        void OnTriggerEnter(Collider other) => TryHit(other);
        void OnTriggerStay(Collider other) => TryHit(other);

        void TryHit(Collider other)
        {
            if (Speed < MinSpeed || other.isTrigger) return;
            var e = other.GetComponentInParent<Enemy>();
            if (e == null || e.IsDead) return;
            if (lastHit.TryGetValue(e, out float t) && Time.time - t < 0.45f) return;
            if (lastHit.Count > 40) lastHit.Clear();
            lastHit[e] = Time.time;

            float power = Mathf.Clamp(Speed / 4f, 0.6f, 1.5f);
            int dmg = Combat.PlayerMelee(power, e.Def.def, out bool crit);
            Vector3 point = other.ClosestPoint(mid.position);
            if (e.Def.tier != MonsterTier.Boss) point.y = Mathf.Min(point.y, e.transform.position.y + e.Def.height); // 火花は 見えている体の上に出す
            Vector3 dir = Game.Flat(point - Game.Rig.Head.position);
            e.OnPlayerHit(dmg, point, dir, crit);

            Effects.Burst(point, crit ? new Color(1f, 0.85f, 0.2f) : Color.white, crit ? 0.55f : 0.3f, 0.2f);
            Game.Audio.Play(crit ? "crit" : "hit", point, 1f);
            XRUtil.Haptic(false, crit ? 1f : 0.7f, 0.12f);
        }
    }
}
