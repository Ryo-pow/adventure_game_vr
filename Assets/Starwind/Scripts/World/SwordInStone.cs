using System.Collections;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 物語の始まり：台座に刺さった剣を、自分の手で引き抜く。
    /// VR … 柄に右手をのばしてグリップ（かトリガー）を握り、上へ持ち上げる。
    /// うまく握れないときやデスクトップでは A ボタン／E キーでも抜ける。
    /// </summary>
    public class SwordInStone : Interactable
    {
        const float GripHeight = 1.35f, PullHeight = 0.35f, GrabRadius = 0.22f;

        Transform sword, rays;
        bool grabbed, drawn;
        float handStart, lift, nextBuzz;

        public override string Label => Game.Rig != null && Game.Rig.XRActive ? "つかを にぎって ひきぬく" : "[E] 剣を ひきぬく";

        public static SwordInStone Create(Transform parent, Vector3 groundPos)
        {
            var go = new GameObject("SwordInStone");
            go.transform.SetParent(parent, false);
            go.transform.position = groundPos;
            var s = go.AddComponent<SwordInStone>();
            s.PromptHeight = 1.85f;
            s.Range = 2.4f;
            s.sword = ModelFactory.Sword(Game.Stats.WeaponTier).transform; // 章えらびで もどってきたときは、いまの剣
            s.sword.SetParent(go.transform, false);
            s.sword.localRotation = Quaternion.Euler(90f, 90f, 0f); // 刃を真下に、平らな面を正面（南）に
            s.rays = Rays(go.transform);
            s.Place(0f);
            return s;
        }

        public override bool CanInteract => !drawn && !grabbed;

        /// <summary>剣のうしろで かがやく光の線（まわりの石碑に ほられた絵と同じ形。「この剣だ」と ひと目で分かるように）</summary>
        static Transform Rays(Transform parent)
        {
            var m = new ModelBuilder();
            for (int i = 0; i < 8; i++) // 真上は「ひきぬく」の文字のために あけておく
            {
                float a = (28f + i / 2 * 26f) * (i % 2 == 0 ? 1f : -1f) * Mathf.Deg2Rad;
                Vector3 d = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f);
                m.Tube(ModelFactory.H("FFC53A"), new[] { d * 0.28f, d * 0.36f, d * (i / 2 % 2 == 0 ? 0.58f : 0.48f) }, new[] { 0.004f, 0.018f, 0.003f }, 5, true);
            }
            var go = m.Build("SwordRays", parent);
            go.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return go.transform;
        }

        void LateUpdate()
        {
            bool on = sword.gameObject.activeSelf && Game.Rig != null;
            if (rays.gameObject.activeSelf != on) rays.gameObject.SetActive(on);
            if (!on) return;
            Vector3 away = Game.Flat(sword.position - Game.Rig.Head.position);
            if (away.sqrMagnitude > 0.01f) rays.rotation = Quaternion.LookRotation(away); // いつも見ている人のほうを向く
            rays.position = sword.position + away.normalized * 0.08f;
            rays.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(Time.time * 2.4f) + lift / PullHeight * 0.5f); // 引き抜くほど 大きく かがやく
        }

        void Place(float y)
        {
            lift = y;
            sword.localPosition = new Vector3(0f, GripHeight + y, 0f);
        }

        void Update()
        {
            var rig = Game.Rig;
            if (drawn || rig == null || !rig.XRActive || rig.InputLocked) return;
            Vector3 hand = rig.RightHand.position;

            if (!grabbed)
            {
                if (lift > 0f) Place(Mathf.MoveTowards(lift, 0f, 1.5f * Time.deltaTime)); // 手を離すと戻る
                Vector3 d = hand - sword.position;
                bool near = Game.Flat(d).magnitude < GrabRadius && Mathf.Abs(d.y) < 0.28f;
                if (near && GameInput.Grab.IsPressed())
                {
                    grabbed = true;
                    handStart = hand.y - lift;
                    XRUtil.Haptic(false, 0.6f, 0.1f);
                    Game.Audio.Play("block", sword.position, 0.5f);
                }
                return;
            }

            if (!GameInput.Grab.IsPressed() || Game.Flat(hand - sword.position).magnitude > 0.6f)
            {
                grabbed = false;
                return;
            }
            Place(Mathf.Clamp(hand.y - handStart, 0f, PullHeight));
            if (Time.time > nextBuzz && lift > 0.01f)
            {
                nextBuzz = Time.time + 0.08f;
                XRUtil.Haptic(false, 0.25f + 0.75f * lift / PullHeight, 0.06f); // 抜けるほど強く震える
            }
            if (lift >= PullHeight - 0.005f)
            {
                drawn = true;
                Game.Manager.PlayScene(Drawn());
            }
        }

        public override IEnumerator Interact()
        {
            drawn = true;
            float t = 0f, from = lift;
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                Place(Mathf.Lerp(from, PullHeight, Mathf.SmoothStep(0f, 1f, t / 1.2f)));
                XRUtil.Haptic(false, 0.3f + 0.6f * t / 1.2f, 0.05f);
                yield return null;
            }
            yield return Drawn();
        }

        IEnumerator Drawn()
        {
            Vector3 p = sword.position;
            sword.gameObject.SetActive(false);
            Game.Quest.Advance(QuestStep.TalkElder);
            Game.Manager.ApplyEquipment();
            Effects.Burst(p, new Color(0.75f, 0.92f, 1f), 2.2f, 0.6f);
            Effects.Sparkle(p, new Color(1f, 0.95f, 0.6f), 24, 0.7f);
            Effects.LevelUpRing(transform.position);
            Game.Fx.Flash(new Color(0.85f, 0.95f, 1f, 0.7f), 0.8f);
            Game.Audio.Play("fanfare");
            XRUtil.Haptic(false, 1f, 0.5f);
            XRUtil.Haptic(true, 1f, 0.5f);
            yield return new WaitForSeconds(1.2f);
            yield return Story.SwordDrawn();
        }
    }

    /// <summary>第3章・第4章のボスが落とすオーブ。</summary>
    public class OrbPickup : Interactable
    {
        public bool Forest;

        public static void Create(Transform parent, Vector3 ground, bool forest)
        {
            var go = ModelFactory.Orb(OrbColor(forest));
            go.transform.SetParent(parent, false);
            go.transform.position = ground + Vector3.up * 1.2f;
            go.transform.localScale = Vector3.one * 1.3f;
            var s = go.AddComponent<Spinner>();
            s.bob = 0.08f;
            var o = go.AddComponent<OrbPickup>();
            o.Forest = forest;
            o.PromptText = "オーブを とる";
            o.PromptHeight = 0.55f;
            o.Range = 3f;
        }

        public static Color OrbColor(bool forest) => forest ? ModelFactory.H("4FE08A") : ModelFactory.H("FFA23F");

        public override IEnumerator Interact()
        {
            Effects.Burst(transform.position, OrbColor(Forest), 1.5f, 0.5f);
            foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = false;
            Game.Audio.Play("fanfare");
            Game.Quest.Advance(Forest ? QuestStep.ReportGantz : QuestStep.ReportOlga);
            yield return Story.OrbObtained(Forest);
            Destroy(gameObject);
        }
    }
}
