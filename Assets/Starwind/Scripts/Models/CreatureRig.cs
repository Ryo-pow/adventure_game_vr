using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// コードで組んだモデルを手続き的にアニメーションさせる（上下のゆれ・足・翼・腕・首など）。
    /// AI 側から moveAmount / armAngle / neckPitch / jawOpen / lean を設定して動かす。
    /// </summary>
    public class CreatureRig : MonoBehaviour
    {
        public Transform body, head, neck, jaw, tail, leftArm, rightArm, leftWing, rightWing;
        public Transform[] legs = new Transform[0];
        public Transform eyes;          // まばたきさせる目（可愛いモンスター用）
        public bool bothArms;           // 両腕でたたきつける（ゴーレム用）
        public float armScale = 1f;     // 腕の振りの大きさ（サソリのはさみなどは小さく）
        public float hop;               // 歩くときにはねる高さ

        public float bobAmp = 0.02f, bobSpeed = 6f;
        public float legSwing = 30f, legSpeed = 9f;
        public float flapAngle = 0f, flapSpeed = 14f;
        public float tailSwing = 10f;

        [HideInInspector] public float moveAmount, armAngle, neckPitch, jawOpen, lean;

        float t, nextBlink;
        bool ready;
        Vector3 bodyPos;
        Quaternion bodyRot, headRot, neckRot, jawRot, tailRot, lArmRot, rArmRot, lWingRot, rWingRot;
        Quaternion[] legRots;

        public void Init()
        {
            if (body) { bodyPos = body.localPosition; bodyRot = body.localRotation; }
            if (head) headRot = head.localRotation;
            if (neck) neckRot = neck.localRotation;
            if (jaw) jawRot = jaw.localRotation;
            if (tail) tailRot = tail.localRotation;
            if (leftArm) lArmRot = leftArm.localRotation;
            if (rightArm) rArmRot = rightArm.localRotation;
            if (leftWing) lWingRot = leftWing.localRotation;
            if (rightWing) rWingRot = rightWing.localRotation;
            legRots = new Quaternion[legs.Length];
            for (int i = 0; i < legs.Length; i++) legRots[i] = legs[i] ? legs[i].localRotation : Quaternion.identity;
            t = Random.value * 10f;
            ready = true;
        }

        void Start()
        {
            if (!ready) Init();
        }

        public void ResetPose()
        {
            moveAmount = armAngle = neckPitch = jawOpen = lean = 0f;
        }

        void Update()
        {
            if (!ready) return;
            float dt = Time.deltaTime;
            t += dt * (1f + moveAmount);

            if (body)
            {
                body.localPosition = bodyPos + Vector3.up * (Mathf.Sin(t * bobSpeed) * bobAmp * (1f + moveAmount)
                                     + Mathf.Abs(Mathf.Sin(t * 5f)) * hop * moveAmount);
                body.localRotation = bodyRot * Quaternion.Euler(lean, 0f, 0f);
            }

            for (int i = 0; i < legs.Length; i++)
            {
                if (!legs[i]) continue;
                // 4 本足（8 本足）は対角線の足が同時に動く (0,3) / (1,2)
                float phase = (i % 4 == 0 || i % 4 == 3) ? 0f : Mathf.PI;
                float a = Mathf.Sin(t * legSpeed + phase) * legSwing * moveAmount;
                legs[i].localRotation = legRots[i] * Quaternion.Euler(a, 0f, 0f);
            }

            float swing = armAngle * armScale;
            float flap = Mathf.Sin(t * flapSpeed) * flapAngle;
            if (leftWing) leftWing.localRotation = lWingRot * Quaternion.Euler(0f, 0f, flap);
            if (rightWing) rightWing.localRotation = rWingRot * Quaternion.Euler(0f, 0f, -flap);

            if (rightArm) rightArm.localRotation = rArmRot * Quaternion.Euler(swing, 0f, 0f);
            if (leftArm) leftArm.localRotation = lArmRot * Quaternion.Euler(bothArms ? swing : Mathf.Sin(t * legSpeed) * 20f * moveAmount, 0f, 0f);

            if (eyes)
            {
                nextBlink -= dt;
                if (nextBlink < -0.12f) nextBlink = Random.Range(2f, 5f);
                eyes.localScale = new Vector3(1f, nextBlink < 0f ? 0.12f : 1f, 1f);
            }

            if (neck) neck.localRotation = neckRot * Quaternion.Euler(neckPitch, 0f, 0f);
            else if (head) head.localRotation = headRot * Quaternion.Euler(neckPitch, 0f, 0f);

            if (jaw) jaw.localRotation = jawRot * Quaternion.Euler(jawOpen, 0f, 0f);
            if (tail) tail.localRotation = tailRot * Quaternion.Euler(0f, Mathf.Sin(t * 2f) * tailSwing, 0f);
        }
    }

    /// <summary>ゆっくり回転させるだけ。</summary>
    public class Spinner : MonoBehaviour
    {
        public Vector3 speed = new Vector3(0, 60, 0);
        public float bob = 0f;
        Vector3 basePos;

        void Start() => basePos = transform.localPosition;

        /// <summary>動かす中心を変える。</summary>
        public void SetBase(Vector3 localPos)
        {
            basePos = localPos;
            transform.localPosition = localPos;
        }

        void Update()
        {
            transform.Rotate(speed * Time.deltaTime, Space.Self);
            if (bob > 0f) transform.localPosition = basePos + Vector3.up * (Mathf.Sin(Time.time * 2f) * bob);
        }
    }
}
