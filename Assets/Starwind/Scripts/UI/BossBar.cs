using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>中ボス・ボスの頭上に出る 名前と体力バー。</summary>
    public class BossBar : MonoBehaviour
    {
        static BossBar current;
        Enemy target;
        RectTransform fill;

        public static void Show(Enemy e)
        {
            if (current != null)
            {
                if (current.target == e) return;
                Destroy(current.gameObject);
            }
            var c = UIFactory.WorldCanvas("BossBar", new Vector2(700, 110), 0.0035f);
            var b = c.gameObject.AddComponent<BossBar>();
            b.target = e;
            var name = UIFactory.Text(c.transform, e.Def.name, 52, new Color(1f, 0.85f, 0.6f), TextAnchor.MiddleCenter, new Vector2(0f, 0.4f), Vector2.one, Vector2.zero, Vector2.zero);
            name.fontStyle = FontStyle.Bold;
            var o = name.gameObject.AddComponent<Outline>();
            o.effectColor = Color.black;
            o.effectDistance = new Vector2(3, -3);
            var bg = UIFactory.Image(c.transform, new Color(0.08f, 0.04f, 0.05f), new Vector2(0f, 0.05f), new Vector2(1f, 0.32f), Vector2.zero, Vector2.zero);
            b.fill = UIFactory.Image(bg.transform, new Color(0.9f, 0.2f, 0.15f), Vector2.zero, Vector2.one, new Vector2(4, 4), new Vector2(-4, -4)).rectTransform;
            current = b;
            b.LateUpdate();
        }

        void LateUpdate()
        {
            if (target == null || target.IsDead || !target.IsEngaged)
            {
                Destroy(gameObject);
                return;
            }
            fill.anchorMax = new Vector2(Mathf.Clamp01((float)target.HP / target.Def.hp), 1f);
            float h = target.BarHeight;
            transform.position = target.transform.position + Vector3.up * h;
            if (Game.Rig != null) UIFactory.Billboard(transform, Game.Rig.Head);
        }
    }
}
