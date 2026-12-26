using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 自分の体。下を見ると、勇者の胸当て・ベルト・ブーツ・マントが見える。
    /// 頭の位置から首もとを推定し、体の向きは頭より少し遅れてついてくる。
    /// </summary>
    public class HeroBody : MonoBehaviour
    {
        /// <summary>胸で足元が隠れないよう、本来より少し後ろに置く量</summary>
        public const float Setback = 0.08f;

        float yaw, yawVel;

        public static HeroBody Create(VRRig rig)
        {
            var go = ModelFactory.HeroTorso();
            go.name = "HeroBody";
            go.transform.SetParent(rig.transform, true);
            var b = go.AddComponent<HeroBody>();
            b.yaw = HeadYaw(rig.Head);
            return b;
        }

        /// <summary>真下や真上を見ていても安定する、頭の水平方向の向き。</summary>
        static float HeadYaw(Transform head)
        {
            Vector3 f = head.forward;
            Vector3 flat = Game.Flat(f) - Game.Flat(head.up) * f.y;
            return Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
        }

        void LateUpdate()
        {
            var rig = Game.Rig;
            if (rig == null) return;
            var head = rig.Head;

            float target = HeadYaw(head);
            float diff = Mathf.Abs(Mathf.DeltaAngle(yaw, target));
            // ちょっと横を見るだけなら体は動かさない。大きく向いたら体もついていく。
            yaw = Mathf.SmoothDampAngle(yaw, target, ref yawVel, diff > 60f ? 0.08f : diff > 25f ? 0.25f : 0.9f);

            var rot = Quaternion.Euler(0f, yaw, 0f);
            // 目の位置 → 首の付け根（うつむくと目は前に出るので、頭の回転ごと戻す）
            Vector3 neck = head.TransformPoint(new Vector3(0f, -0.08f, -0.1f)) + Vector3.down * 0.1f + rot * new Vector3(0f, 0f, -Setback);
            float floor = rig.transform.position.y;
            float h = Mathf.Max(0.5f, neck.y - floor);
            transform.SetPositionAndRotation(neck, rot);
            transform.localScale = new Vector3(1f, h / ModelFactory.HeroNeckHeight, 1f); // 身長・しゃがみに合わせる
        }
    }

    /// <summary>
    /// かがみのほこら。前に立つと、勇者になった自分が映る。
    /// 頭・両手・体の動きをそのまま反転して写すので、カメラを 2 つ使う本物の鏡よりずっと軽い。
    /// </summary>
    public class HeroMirror : MonoBehaviour
    {
        const float Width = 1.6f, Height = 2.25f, Depth = 2.7f, ShowDistance = 2.2f;

        Transform avatar, torso, head, armL, armR, handL, handR;
        GameObject sword, shield;
        int swordTier = -1, shieldTier = -1;

        /// <summary>groundPos は鏡面の中央の足元。-Z 側（南）から見る。</summary>
        public static HeroMirror Create(Transform parent, Vector3 groundPos)
        {
            var go = new GameObject("HeroMirror");
            go.transform.SetParent(parent, false);
            go.transform.position = groundPos;
            var frame = ModelFactory.MirrorFrame(Width, Height, Depth);
            frame.transform.SetParent(go.transform, false);
            var col = go.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.4f, Depth * 0.5f);
            col.size = new Vector3(Width + 1.5f, 2.8f, Depth + 0.1f);
            var m = go.AddComponent<HeroMirror>();
            m.Build();
            return m;
        }

        void Build()
        {
            // Z を反転した親の下に「鏡の座標での自分」をそのまま置けば、正しい鏡像になる
            avatar = new GameObject("Avatar").transform;
            avatar.SetParent(transform, false);
            avatar.localScale = new Vector3(1f, 1f, -1f);
            torso = Child(ModelFactory.HeroTorso());
            head = Child(ModelFactory.HeroHead());
            armL = Child(ModelFactory.HeroArm());
            armR = Child(ModelFactory.HeroArm());
            handL = Child(ModelFactory.Gauntlet(true));
            handR = Child(ModelFactory.Gauntlet(false));
            avatar.gameObject.SetActive(false);
        }

        Transform Child(GameObject go)
        {
            go.transform.SetParent(avatar, false);
            return go.transform;
        }

        void LateUpdate()
        {
            var rig = Game.Rig;
            if (rig == null || rig.HeroBody == null || Game.Quest == null) return;
            Vector3 p = transform.InverseTransformPoint(rig.Head.position);
            bool show = p.z < 0.1f && p.z > -ShowDistance && Mathf.Abs(p.x) < 1.6f;
            if (avatar.gameObject.activeSelf != show)
            {
                avatar.gameObject.SetActive(show);
                if (show) Effects.Sparkle(transform.position + new Vector3(0f, 1.4f, -0.1f), new Color(0.6f, 0.85f, 1f), 8, 0.7f);
            }
            if (!show) return;

            RefreshGear(rig);
            Copy(rig.HeroBody.transform, torso);
            torso.localPosition += torso.localRotation * new Vector3(0f, 0f, HeroBody.Setback);
            torso.localScale = rig.HeroBody.transform.localScale;
            Copy(rig.Head, head);
            Copy(rig.LeftHand, handL);
            Copy(rig.RightHand, handR);
            Arm(armL, -0.2f, handL.localPosition);
            Arm(armR, 0.2f, handR.localPosition);
        }

        void Copy(Transform from, Transform to)
        {
            to.localPosition = transform.InverseTransformPoint(from.position);
            to.localRotation = Quaternion.Inverse(transform.rotation) * from.rotation;
        }

        void Arm(Transform arm, float side, Vector3 hand)
        {
            Vector3 shoulder = torso.localPosition + torso.localRotation * new Vector3(side, -0.1f, 0f);
            Vector3 d = hand - shoulder;
            float len = Mathf.Max(0.05f, d.magnitude);
            arm.localPosition = shoulder;
            arm.localRotation = Quaternion.LookRotation(d / len);
            arm.localScale = new Vector3(1f, 1f, len);
        }

        void RefreshGear(VRRig rig)
        {
            int st = Game.Quest.HasSword ? Game.Stats.WeaponTier : -1;
            if (st != swordTier)
            {
                swordTier = st;
                if (sword != null) Destroy(sword);
                sword = st < 0 ? null : ModelFactory.Sword(st);
                if (sword != null) sword.transform.SetParent(handR, false);
            }
            int sh = Game.Quest.HasShield ? Game.Stats.ShieldTier : -1;
            if (sh != shieldTier)
            {
                shieldTier = sh;
                if (shield != null) Destroy(shield);
                shield = sh < 0 ? null : ModelFactory.Shield(sh);
                if (shield != null) shield.transform.SetParent(handL, false);
            }
        }
    }
}
