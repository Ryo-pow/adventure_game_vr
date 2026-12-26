using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>敵の上に浮かぶダメージの数字。</summary>
    public class DamagePopup : MonoBehaviour
    {
        Text text;
        Vector3 vel;
        float t;
        Color baseColor;

        public static void Show(Vector3 pos, int amount, Color color, float scale = 1f)
        {
            var c = UIFactory.WorldCanvas("DamagePopup", new Vector2(300, 120), 0.004f * scale);
            c.transform.position = pos + Vector3.up * 0.2f;
            var p = c.gameObject.AddComponent<DamagePopup>();
            p.text = UIFactory.Text(c.transform, amount.ToString(), 80, color, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            p.text.fontStyle = FontStyle.Bold;
            var o = p.text.gameObject.AddComponent<Outline>();
            o.effectColor = Color.black;
            o.effectDistance = new Vector2(3, -3);
            p.baseColor = color;
            p.vel = new Vector3(Random.Range(-0.3f, 0.3f), 1.4f, Random.Range(-0.3f, 0.3f));
        }

        void Update()
        {
            t += Time.deltaTime;
            vel.y -= 2.5f * Time.deltaTime;
            transform.position += vel * Time.deltaTime;
            if (Game.Rig != null) UIFactory.Billboard(transform, Game.Rig.Head);
            var c = baseColor;
            c.a = Mathf.Clamp01(1.2f - t);
            text.color = c;
            if (t > 1.1f) Destroy(gameObject);
        }
    }

    /// <summary>タイトルや「THE END」など大きな文字を目の前に表示する。</summary>
    public class TitleCard : MonoBehaviour
    {
        Text text;
        float t, life;
        Vector3 local;
        static int active;

        /// <summary>大きな文字が出ているか</summary>
        public static bool Active => active > 0;

        void OnEnable() => active++;
        void OnDisable() => active--;

        public static void Show(string s, float seconds)
        {
            var c = UIFactory.WorldCanvas("TitleCard", new Vector2(1600, 600), 0.0013f);
            var tc = c.gameObject.AddComponent<TitleCard>();
            tc.text = UIFactory.Text(c.transform, s, 110, new Color(1f, 0.88f, 0.45f), TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            tc.text.fontStyle = FontStyle.Bold;
            var o = tc.text.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.25f, 0.1f, 0f);
            o.effectDistance = new Vector2(4, -4);
            tc.life = seconds;
            tc.Place(true);
        }

        void Place(bool instant)
        {
            if (Game.Rig == null) return;
            var head = Game.Rig.Head;
            Vector3 fwd = Game.Flat(head.forward);
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            Vector3 target = head.position + fwd.normalized * 2.4f + Vector3.up * 0.15f;
            transform.position = UIFactory.Follow(ref local, target, instant ? 1f : 1f - Mathf.Exp(-2f * Time.deltaTime));
            UIFactory.Billboard(transform, head);
        }

        void LateUpdate()
        {
            t += Time.deltaTime;
            Place(false);
            var c = text.color;
            c.a = Mathf.Clamp01(Mathf.Min(t / 0.6f, (life - t) / 0.8f));
            text.color = c;
            if (t >= life) Destroy(gameObject);
        }
    }

    /// <summary>話しかけられる相手の上に出る「[A] はなす」などの案内。</summary>
    public class InteractPrompt : MonoBehaviour
    {
        Text text;

        public static bool Visible { get; private set; }

        void OnEnable() => Visible = true;
        void OnDisable() => Visible = false;

        public static InteractPrompt Create()
        {
            var c = UIFactory.WorldCanvas("InteractPrompt", new Vector2(560, 90), 0.0016f);
            var p = c.gameObject.AddComponent<InteractPrompt>();
            var inner = UIFactory.Window(c.transform, Vector2.zero, Vector2.one);
            p.text = UIFactory.Text(inner, "", 44, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            c.gameObject.SetActive(false);
            return p;
        }

        public void Show(Interactable target)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            text.text = target.Label;
            transform.position = target.PromptPosition + Vector3.up * Mathf.Sin(Time.time * 3f) * 0.03f;
            if (Game.Rig != null) UIFactory.Billboard(transform, Game.Rig.Head);
        }

        public void Hide()
        {
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }
    }
}
