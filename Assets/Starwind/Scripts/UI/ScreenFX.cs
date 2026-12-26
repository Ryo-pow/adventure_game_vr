using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>画面全体のフェード（暗転）と、ダメージ時の赤いフラッシュ。VRでも両目に表示される。</summary>
    public class ScreenFX : MonoBehaviour
    {
        Image fade, flash;
        Camera cam;
        float flashT, flashDur;
        Color flashColor;

        public static ScreenFX Create(Camera cam)
        {
            var go = new GameObject("ScreenFX", typeof(RectTransform));
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 0.12f;
            c.sortingOrder = 1000;
            var fx = go.AddComponent<ScreenFX>();
            fx.flash = UIFactory.Image(go.transform, Color.clear, Vector2.zero, Vector2.one, new Vector2(-200, -200), new Vector2(200, 200));
            fx.fade = UIFactory.Image(go.transform, new Color(0, 0, 0, 0), Vector2.zero, Vector2.one, new Vector2(-200, -200), new Vector2(200, 200));
            fx.cam = cam;
            UIFactory.SetLayer(go);
            return fx;
        }

        public void SetBlack(float alpha)
        {
            fade.color = new Color(0f, 0f, 0f, alpha);
            // まっくらな間は 世界を描かない（章のページが 剣や手の形に欠けず、描画も軽い）
            cam.cullingMask = alpha >= 1f ? 1 << UIFactory.UILayer : ~0;
        }

        public IEnumerator Fade(float to, float duration)
        {
            float from = fade.color.a;
            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                SetBlack(Mathf.Lerp(from, to, t / duration));
                yield return null;
            }
            SetBlack(to);
        }

        public void Flash(Color c, float duration = 0.35f)
        {
            flashColor = c;
            flashT = duration;
            flashDur = duration;
        }

        void Update()
        {
            if (flashT > 0f)
            {
                flashT -= Time.deltaTime;
                var col = flashColor;
                col.a *= Mathf.Clamp01(flashT / flashDur);
                flash.color = col;
            }
            else if (flash.color.a != 0f)
            {
                flash.color = Color.clear;
            }
        }
    }
}
