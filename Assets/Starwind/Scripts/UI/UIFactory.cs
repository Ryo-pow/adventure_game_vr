using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// UI をコードで作るためのヘルパー。
    /// 日本語が表示されない場合は、日本語フォント（例: Noto Sans JP）を
    /// Assets/Starwind/Resources/Fonts/JPFont.ttf として置くと自動で使われる。
    /// </summary>
    public static class UIFactory
    {
        static Font font;

        public static Font Font
        {
            get
            {
                if (font == null) font = Resources.Load<Font>("Fonts/JPFont");
                if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        public static Canvas WorldCanvas(string name, Vector2 size, float scale, Transform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;
            rt.localScale = Vector3.one * scale;
            var cs = go.AddComponent<CanvasScaler>();
            cs.dynamicPixelsPerUnit = 3f;
            return c;
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = oMin;
            rt.offsetMax = oMax;
            return rt;
        }

        public static Image Image(Transform parent, Color color, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var rt = Rect("Image", parent, aMin, aMax, oMin, oMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        public static Text Text(Transform parent, string s, int size, Color color, TextAnchor anchor, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var rt = Rect("Text", parent, aMin, aMax, oMin, oMax);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = s;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.15f;
            t.supportRichText = true;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>白枠に黒地のクラシックな RPG 風ウィンドウ。</summary>
        public static RectTransform Window(Transform parent, Vector2 aMin, Vector2 aMax)
        {
            var border = Image(parent, new Color(0.95f, 0.95f, 0.95f, 1f), aMin, aMax, Vector2.zero, Vector2.zero);
            border.name = "Window";
            var inner = Image(border.transform, new Color(0.02f, 0.02f, 0.08f, 0.92f), Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
            inner.name = "Inner";
            return (RectTransform)inner.transform;
        }

        /// <summary>はじめから用意されている「UI」レイヤー。暗転中は この レイヤーだけを描く。</summary>
        public const int UILayer = 5;

        public static void SetLayer(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = UILayer;
        }

        static Material onTop;

        /// <summary>
        /// 暗転した画面（ScreenFX、順番 1000）よりも手前に、どんな物にも かくれずに描く。
        /// 手に持った剣や盾の形に、文字が欠けないようにするため。
        /// </summary>
        public static void DrawOnTop(Canvas c)
        {
            c.sortingOrder = 1001;
            if (onTop == null)
            {
                onTop = new Material(Graphic.defaultGraphicMaterial) { name = "StarwindUIOnTop" };
                onTop.SetFloat("unity_GUIZTestMode", (float)UnityEngine.Rendering.CompareFunction.Always);
            }
            foreach (var g in c.GetComponentsInChildren<Graphic>(true)) g.material = onTop;
            SetLayer(c.gameObject);
        }

        /// <summary>
        /// 頭についてくる表示を、なめらかに動かす。k = 1 なら すぐに合わせる。
        /// 歩いたり ワープしたりしても 顔に近づかないよう、プレイヤーの台座（リグ）を基準に追いかける。
        /// </summary>
        public static Vector3 Follow(ref Vector3 local, Vector3 target, float k)
        {
            var rig = Game.Rig.transform;
            local = Vector3.Lerp(local, rig.InverseTransformPoint(target), k);
            return rig.TransformPoint(local);
        }

        /// <summary>1 行に入る全角の文字数から、表示したときの おおよその行数を求める。</summary>
        public static int Rows(string s, float fullWidthPerLine)
        {
            int rows = 1;
            float x = 0f;
            foreach (var word in s.Split(' '))
            {
                float w = 0f;
                foreach (char c in word) w += c < 0x7f ? 0.6f : 1f;
                if (x > 0f && x + 0.3f + w > fullWidthPerLine)
                {
                    rows++;
                    x = 0f;
                }
                x += (x > 0f ? 0.3f : 0f) + w;
            }
            return rows;
        }

        public static void Billboard(Transform t, Transform head)
        {
            Vector3 d = t.position - head.position;
            if (d.sqrMagnitude > 1e-6f) t.rotation = Quaternion.LookRotation(d);
        }
    }
}
