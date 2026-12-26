using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 左手首のステータス表示（腕時計のように手の甲側を見る）。
    /// デスクトップモードでは視界の左下に表示。
    /// 位置や向きが合わないときは下の定数を調整する。
    /// </summary>
    public class WristHUD : MonoBehaviour
    {
        public static Vector3 WristPosition = new Vector3(0.07f, -0.1f, 0f);
        public static Vector3 WristForward = Vector3.left;   // キャンバスの奥方向（手のローカル）
        public static Vector3 WristUp = Vector3.forward;     // 文字の上方向（手のローカル）
        const float WristScale = 0.00042f;

        Text title, hpText, mpText, info, quest, compass, arrow;
        RectTransform hpFill, mpFill;
        int mode = -1;
        float nextCompass;

        public static WristHUD Create()
        {
            var c = UIFactory.WorldCanvas("WristHUD", new Vector2(440, 360), WristScale);
            var h = c.gameObject.AddComponent<WristHUD>();
            var win = UIFactory.Window(c.transform, Vector2.zero, Vector2.one);

            var gold = new Color(1f, 0.9f, 0.5f);
            var pad = new Vector2(18, 0);
            h.title = UIFactory.Text(win, "", 32, gold, TextAnchor.MiddleLeft, new Vector2(0, 0.86f), Vector2.one, pad, new Vector2(-12, -4));
            h.hpText = UIFactory.Text(win, "", 30, Color.white, TextAnchor.MiddleLeft, new Vector2(0, 0.735f), new Vector2(1, 0.86f), pad, new Vector2(-12, 0));
            h.hpFill = Bar(win, new Vector2(0.55f, 0.758f), new Vector2(0.96f, 0.838f), new Color(0.3f, 0.9f, 0.4f));
            h.mpText = UIFactory.Text(win, "", 30, Color.white, TextAnchor.MiddleLeft, new Vector2(0, 0.61f), new Vector2(1, 0.735f), pad, new Vector2(-12, 0));
            h.mpFill = Bar(win, new Vector2(0.55f, 0.633f), new Vector2(0.96f, 0.713f), new Color(0.35f, 0.6f, 1f));
            h.info = UIFactory.Text(win, "", 24, new Color(0.85f, 0.85f, 0.85f), TextAnchor.UpperLeft, new Vector2(0, 0.41f), new Vector2(1, 0.6f), pad, new Vector2(-12, 0));
            UIFactory.Image(win, new Color(1f, 1f, 1f, 0.35f), new Vector2(0.03f, 0.4f), new Vector2(0.97f, 0.405f), Vector2.zero, Vector2.zero);
            // 章と段階・つぎの もくてき・つぎに会う人、右がわに 矢じるしと 距離
            h.quest = UIFactory.Text(win, "", 23, gold, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(0.78f, 0.395f), pad, Vector2.zero);
            h.compass = UIFactory.Text(win, "", 26, gold, TextAnchor.MiddleCenter, new Vector2(0.77f, 0.02f), new Vector2(1f, 0.14f), Vector2.zero, new Vector2(-6, 0));
            h.arrow = UIFactory.Text(win, "▲", 50, gold, TextAnchor.MiddleCenter, new Vector2(0.77f, 0.15f), new Vector2(1f, 0.36f), Vector2.zero, new Vector2(-6, 0));

            Game.Stats.Changed += h.Refresh;
            Game.Quest.Changed += h.Refresh;
            h.Refresh();
            return h;
        }

        static RectTransform Bar(Transform parent, Vector2 aMin, Vector2 aMax, Color fill)
        {
            var bg = UIFactory.Image(parent, new Color(0.2f, 0.2f, 0.25f), aMin, aMax, Vector2.zero, Vector2.zero);
            var f = UIFactory.Image(bg.transform, fill, Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-2, -2));
            return f.rectTransform;
        }

        void OnDestroy()
        {
            if (Game.Stats != null) Game.Stats.Changed -= Refresh;
            if (Game.Quest != null) Game.Quest.Changed -= Refresh;
        }

        void Refresh()
        {
            var s = Game.Stats;
            title.text = $"勇者 あなた　Lv {s.Level}";
            float hpRate = (float)s.HP / s.MaxHP;
            hpText.color = hpRate < 0.15f ? new Color(1f, 0.3f, 0.3f) : hpRate < 0.3f ? new Color(1f, 0.7f, 0.2f) : Color.white;
            hpText.text = $"HP {s.HP,3}/{s.MaxHP}";
            mpText.text = $"MP {s.MP,3}/{s.MaxMP}";
            SetFill(hpFill, hpRate);
            SetFill(mpFill, (float)s.MP / s.MaxMP);
            string next = s.Level >= s.MaxLevel ? "MAX" : s.ExpToNext.ToString();
            info.text = $"G {s.Gold}　やくそう×{s.Potions}\nつぎのLvまで {next}";
            ShowGoal();
        }

        string goalName = "";

        void ShowGoal()
        {
            var q = Game.Quest;
            string to = goalName == "" ? "" : $"\n<size=21><color=#9FE8FF>→ {goalName}</color></size>";
            quest.text = $"<size=21><color=#F2F2F2>{q.Chapter.label}　{q.Progress}</color></size>\n{q.Objective}{to}";
        }

        /// <summary>目的地の方向（見ている向きが基準）と距離</summary>
        void UpdateCompass()
        {
            var head = Game.Rig.Head;
            bool has = Game.Quest.TryGetTarget(head.position, out Goal goal);
            string name = has ? goal.name : "";
            if (name != goalName)
            {
                goalName = name;
                ShowGoal();
            }
            if (!has)
            {
                compass.text = "";
                arrow.enabled = false;
                return;
            }
            Vector3 to = Game.Flat(goal.pos - head.position);
            float a = Vector3.SignedAngle(Game.Flat(head.forward), to, Vector3.up);
            arrow.enabled = true;
            arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -a);
            compass.text = $"{Mathf.RoundToInt(to.magnitude)}m";
        }

        static void SetFill(RectTransform rt, float v)
        {
            rt.anchorMax = new Vector2(Mathf.Clamp01(v), 1f);
        }

        void LateUpdate()
        {
            var rig = Game.Rig;
            if (rig == null) return;
            if (Time.time > nextCompass)
            {
                nextCompass = Time.time + 0.1f;
                UpdateCompass();
            }
            int m = rig.XRActive ? 1 : 0;
            if (m == mode) return;
            mode = m;
            if (m == 1)
            {
                transform.SetParent(rig.LeftHand, false);
                transform.localPosition = WristPosition;
                transform.localRotation = Quaternion.LookRotation(WristForward, WristUp);
                transform.localScale = Vector3.one * WristScale;
            }
            else
            {
                transform.SetParent(rig.Head, false);
                transform.localPosition = new Vector3(-0.45f, -0.25f, 0.8f);
                transform.localRotation = Quaternion.identity;
                transform.localScale = Vector3.one * 0.0007f;
            }
        }
    }
}
