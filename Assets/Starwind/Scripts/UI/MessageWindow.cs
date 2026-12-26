using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 視界の下のほうに浮かぶメッセージウィンドウ。
    /// 戦闘ログ（Log）と、A ボタンで進める会話（Say / Ask）の両方を表示する。
    /// </summary>
    public class MessageWindow : MonoBehaviour
    {
        GameObject panel;
        Text body, arrow;
        readonly List<string> lines = new List<string>();
        float hideAt;
        bool dialogue, waiting, snap = true;
        Vector3 local;

        public bool InDialogue => dialogue;

        public static MessageWindow Create()
        {
            var canvas = UIFactory.WorldCanvas("MessageWindow", new Vector2(1000, 270), 0.0008f);
            var mw = canvas.gameObject.AddComponent<MessageWindow>();
            var inner = UIFactory.Window(canvas.transform, Vector2.zero, Vector2.one);
            mw.panel = inner.parent.gameObject;
            mw.body = UIFactory.Text(inner, "", 40, Color.white, TextAnchor.UpperLeft, Vector2.zero, Vector2.one, new Vector2(30, 24), new Vector2(-30, -20));
            mw.arrow = UIFactory.Text(inner, "▼", 30, Color.white, TextAnchor.LowerCenter, Vector2.zero, Vector2.one, new Vector2(0, 6), new Vector2(0, 0));
            mw.arrow.enabled = false;
            mw.panel.SetActive(false);
            return mw;
        }

        void LateUpdate()
        {
            var rig = Game.Rig;
            if (rig == null) return;
            var head = rig.Head;

            if (!dialogue && panel.activeSelf && Time.time > hideAt) panel.SetActive(false);

            Vector3 fwd = Game.Flat(head.forward);
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 target = head.position + fwd * 1.4f + Vector3.down * 0.38f;
            transform.position = UIFactory.Follow(ref local, target, snap ? 1f : 1f - Mathf.Exp(-3f * Time.deltaTime));
            snap = false;
            UIFactory.Billboard(transform, head);

            arrow.enabled = waiting && (Time.time % 0.6f) < 0.4f;
        }

        void ShowFor(float seconds)
        {
            if (!panel.activeSelf) snap = true;
            panel.SetActive(true);
            hideAt = Time.time + seconds;
        }

        /// <summary>戦闘などのメッセージ（自動で消える）。</summary>
        public void Log(string s)
        {
            lines.Add(s);
            int rows = 0;
            foreach (var l in lines) rows += UIFactory.Rows(l, 23f);
            while (rows > 4 && lines.Count > 1) // 4 行に おさまるだけ残す
            {
                rows -= UIFactory.Rows(lines[0], 23f);
                lines.RemoveAt(0);
            }
            if (!dialogue)
            {
                body.text = string.Join("\n", lines);
                ShowFor(5f);
            }
        }

        /// <summary>会話：文字を表示して A ボタンを待つ。</summary>
        public IEnumerator Say(string text)
        {
            dialogue = true;
            if (Game.Guide != null) Game.Guide.OnLine(text);
            ShowFor(999f);
            yield return TypeText(text);
            waiting = true;
            while (!GameInput.Interact.WasPressedThisFrame()) yield return null;
            waiting = false;
            Game.Audio.Play("blip", null, 0.5f);
            yield return null;
        }

        /// <summary>はい（A）／いいえ（B）の質問。</summary>
        public IEnumerator Ask(string question, System.Action<bool> answer)
        {
            dialogue = true;
            if (Game.Guide != null) Game.Guide.OnLine(question);
            ShowFor(999f);
            yield return TypeText(question + "\n　▶ はい（A）　　いいえ（B）");
            while (true)
            {
                if (GameInput.Interact.WasPressedThisFrame())
                {
                    answer(true);
                    break;
                }
                if (GameInput.Cancel.WasPressedThisFrame())
                {
                    answer(false);
                    break;
                }
                yield return null;
            }
            Game.Audio.Play("blip", null, 0.5f);
            yield return null;
        }

        IEnumerator TypeText(string text)
        {
            body.text = "";
            yield return null; // 会話を始めた A ボタンで飛ばさない
            float shown = 0f;
            int lastBlip = 0;
            while (shown < text.Length)
            {
                if (GameInput.Interact.WasPressedThisFrame()) break;
                shown += Time.deltaTime * 40f;
                int n = Mathf.Min(text.Length, (int)shown);
                body.text = text.Substring(0, n);
                if (n - lastBlip >= 3)
                {
                    lastBlip = n;
                    Game.Audio.Play("blip", null, 0.2f);
                }
                yield return null;
            }
            body.text = text;
            yield return null;
        }

        public void EndDialogue()
        {
            dialogue = false;
            waiting = false;
            lines.Clear();
            body.text = "";
            panel.SetActive(false);
        }
    }
}
