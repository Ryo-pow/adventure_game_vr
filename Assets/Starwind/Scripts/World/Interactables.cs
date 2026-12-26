using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>A ボタンで話しかけたり調べたりできるもの。</summary>
    public abstract class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> All = new List<Interactable>();

        public string PromptText = "はなす";
        public float Range = 2.6f;
        public float PromptHeight = 2.15f;

        public virtual bool CanInteract => true;
        /// <summary>頭の上に出す案内</summary>
        public virtual string Label => (Game.Rig != null && Game.Rig.XRActive ? "[A] " : "[E] ") + PromptText;
        public Vector3 PromptPosition => transform.position + Vector3.up * PromptHeight;

        protected virtual void OnEnable() => All.Add(this);
        protected virtual void OnDisable() => All.Remove(this);

        public abstract IEnumerator Interact();
    }

    /// <summary>
    /// 話せる人物。近づくとこちらを向く。
    /// 頭の上の目じるし：金の「！」＝いま物語を進めてくれる人、「…」＝まだ聞いていない話がある人。
    /// </summary>
    public class NPC : Interactable
    {
        public string DisplayName;
        public System.Func<NPC, IEnumerator> Script;
        /// <summary>すわっている人・つり下がっている人は、向きを変えない</summary>
        public bool Fixed;
        /// <summary>「…」を出さない（お店の人）</summary>
        public bool Quiet;

        const float DrawDistance = 60f; // これより遠い人は描かない（描画を軽くする）
        Quaternion baseRot;
        Vector3 basePos;
        Renderer[] rends = new Renderer[0];
        GameObject bang, dots;
        bool drawn = true;
        float nextCheck;
        int heard = -1;

        /// <summary>立つ場所を決める（物語が進むと変わる）。</summary>
        public void StandAt(Vector3 pos, float yaw)
        {
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            if (basePos == pos && baseRot == rot) return;
            basePos = pos;
            baseRot = rot;
            transform.SetPositionAndRotation(pos, rot);
        }

        public void MoveTo(Vector3 pos) => transform.position = pos;
        public void GoBack() => transform.position = basePos;

        /// <summary>頭の高さに合わせて、「はなす」の案内を出す高さを決める。</summary>
        public void FitLabels()
        {
            rends = GetComponentsInChildren<Renderer>();
            var rig = GetComponent<CreatureRig>();
            if (rig == null || rig.head == null) return;
            float top = 0f;
            foreach (var r in rig.head.GetComponentsInChildren<Renderer>()) top = Mathf.Max(top, r.bounds.max.y - transform.position.y);
            PromptHeight = top + 0.16f;
        }

        void Update()
        {
            var rig = Game.Rig;
            if (rig == null) return;
            Vector3 to = Game.Flat(rig.Head.position - transform.position);
            float d = to.magnitude;
            if (Time.time >= nextCheck)
            {
                nextCheck = Time.time + 0.3f;
                Refresh(d);
            }
            if (!Fixed)
            {
                Quaternion target = d < 4f && d > 0.1f ? Quaternion.LookRotation(to) : baseRot;
                transform.rotation = Quaternion.Slerp(transform.rotation, target, 1f - Mathf.Exp(-4f * Time.deltaTime));
            }
            Float(bang, to);
            Float(dots, to);
        }

        void Refresh(float d)
        {
            bool near = d < (drawn ? DrawDistance + 4f : DrawDistance);
            if (near != drawn)
            {
                drawn = near;
                foreach (var r in rends) r.enabled = near;
            }
            bool news = near && heard != Game.Quest.Stage && !Game.Msg.InDialogue;
            bool lead = news && Story.Leads(DisplayName);
            Mark(ref bang, true, lead);
            Mark(ref dots, false, news && !lead && !Quiet && d < 24f);
        }

        void Mark(ref GameObject mark, bool main, bool on)
        {
            if (mark == null)
            {
                if (!on) return;
                mark = ModelFactory.NewsMark(main);
                mark.transform.SetParent(transform, false);
            }
            if (mark.activeSelf != on) mark.SetActive(on);
        }

        void Float(GameObject mark, Vector3 to)
        {
            if (mark == null || !mark.activeSelf) return;
            mark.transform.position = transform.position + Vector3.up * (PromptHeight + 0.14f + 0.04f * Mathf.Sin(Time.time * 3f));
            if (to.sqrMagnitude > 0.01f) mark.transform.rotation = Quaternion.LookRotation(to);
        }

        public override IEnumerator Interact()
        {
            int stage = Game.Quest.Stage; // 話しているうちに 章が変わったら、また 新しい話ができる
            if (Script != null) yield return Script(this);
            heard = stage;
            nextCheck = 0f;
        }

        public void Forget() => heard = -1;
        public void MarkHeard() => heard = Game.Quest.Stage;
    }

    /// <summary>調べると、そこで何が起きたのかが分かる場所。</summary>
    public class ExamineSpot : Interactable
    {
        public System.Func<string[]> Lines;
        public System.Func<bool> Active;

        public override bool CanInteract => Active == null || Active();

        public override IEnumerator Interact()
        {
            foreach (var l in Lines()) yield return Game.Msg.Say(l);
        }
    }

    /// <summary>キャンプの たき火。ひと休みすると、少し回復する。</summary>
    public class CampfireRest : Interactable
    {
        public override IEnumerator Interact()
        {
            yield return Story.CampRest();
        }
    }

    /// <summary>たからばこ。</summary>
    public class TreasureChest : Interactable
    {
        public int Id;
        public Transform Lid;
        public string RewardText;
        public System.Action Reward;
        bool opened;

        public override bool CanInteract => !opened;

        /// <summary>記録のとおりに、あいた（しまった）状態にする。</summary>
        public void Restore(int mask)
        {
            opened = (mask & (1 << Id)) != 0;
            if (Lid) Lid.localRotation = Quaternion.Euler(opened ? -110f : 0f, 0f, 0f);
        }

        public override IEnumerator Interact()
        {
            opened = true;
            Game.Manager.ChestMask |= 1 << Id;
            Game.Audio.Play("chest");
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.deltaTime;
                if (Lid) Lid.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -110f, t / 0.5f), 0f, 0f);
                yield return null;
            }
            Effects.Sparkle(transform.position + Vector3.up * 0.6f, new Color(1f, 0.9f, 0.4f), 12, 0.3f);
            Reward?.Invoke();
            yield return Game.Msg.Say("たからばこを あけた！ " + RewardText);
        }
    }

    /// <summary>立て札。</summary>
    public class Signpost : Interactable
    {
        public string[] Lines;

        public override IEnumerator Interact()
        {
            foreach (var l in Lines) yield return Game.Msg.Say(l);
        }
    }

    /// <summary>竜を倒すと現れる星のクリスタル。手に取ると、物語の後半が始まる。</summary>
    public class CrystalPickup : Interactable
    {
        public override IEnumerator Interact()
        {
            yield return Game.Manager.NightFallsSequence(this);
        }
    }

    /// <summary>第6章・第7章のボスが落とすカギ。</summary>
    public class KeyPickup : Interactable
    {
        public bool Moon;

        public static void Create(Transform parent, Vector3 ground, bool moon)
        {
            var go = ModelFactory.KeyModel(moon);
            go.transform.SetParent(parent, false);
            go.transform.position = ground + Vector3.up * 1.25f;
            go.transform.localScale = Vector3.one * 1.4f;
            go.AddComponent<Spinner>().bob = 0.08f;
            var k = go.AddComponent<KeyPickup>();
            k.Moon = moon;
            k.PromptText = "カギを とる";
            k.PromptHeight = 0.75f;
            k.Range = 3f;
        }

        public override IEnumerator Interact()
        {
            Effects.Burst(transform.position, ModelFactory.KeyColor(Moon), 1.5f, 0.5f);
            foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = false;
            Game.Audio.Play("fanfare");
            Game.Quest.Advance(Moon ? QuestStep.ReportSig : QuestStep.ReportHelio);
            yield return Story.KeyObtained(Moon);
            Destroy(gameObject);
        }
    }

    /// <summary>ラスボスの待つ「星のはざま」への入口。</summary>
    public class NightGate : Interactable
    {
        public static NightGate Create(Transform parent, Vector3 ground)
        {
            var go = ModelFactory.NightGate();
            go.transform.SetParent(parent, false);
            go.transform.position = ground;
            var g = go.AddComponent<NightGate>();
            g.PromptText = "夜の門を くぐる";
            g.PromptHeight = 3.6f;
            g.Range = 3.4f;
            return g;
        }

        public override IEnumerator Interact()
        {
            bool go = false;
            yield return Game.Msg.Ask("この さきに 常夜の王が いる。 すすみますか？（たたかいが おわるまで もどれません）", r => go = r);
            if (go) yield return Game.Manager.EnterFinalBattle();
        }
    }
}
