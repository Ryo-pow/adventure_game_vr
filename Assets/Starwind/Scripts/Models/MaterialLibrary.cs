using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 色ごとにマテリアルを使い回す。組み立てたモデルは 色見本（Palette）1 つで描く。
    /// ビルド時にシェーダーが削除されないよう、メニュー「Starwind/2. マテリアルを作成」で
    /// Resources/Materials に元マテリアルを作っておく（無い場合は Shader.Find で代用）。
    /// </summary>
    public static class MaterialLibrary
    {
        static Material litBase, glowBase;
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();

        static Material LitBase => litBase != null ? litBase : (litBase = Load("Materials/StarwindLit", false));
        static Material GlowBase => glowBase != null ? glowBase : (glowBase = Load("Materials/StarwindGlow", true));

        static Material Load(string path, bool glow)
        {
            var m = Resources.Load<Material>(path);
            if (m != null) return m;

            var sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Standard");
            m = new Material(sh);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.15f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.15f);
            if (glow)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return m;
        }

        public static Material Get(Color c)
        {
            string key = "L" + ColorUtility.ToHtmlStringRGB(c);
            if (!cache.TryGetValue(key, out var m) || m == null)
            {
                m = new Material(LitBase) { name = "Starwind_" + ColorUtility.ToHtmlStringRGB(c) };
                SetColor(m, c);
                cache[key] = m;
            }
            return m;
        }

        public static Material Glow(Color c, float intensity = 1.6f)
        {
            string key = "G" + ColorUtility.ToHtmlStringRGB(c) + intensity.ToString("0.0");
            if (!cache.TryGetValue(key, out var m) || m == null)
            {
                m = new Material(GlowBase) { name = "StarwindGlow_" + ColorUtility.ToHtmlStringRGB(c) };
                SetColor(m, c);
                m.EnableKeyword("_EMISSION");
                if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * intensity);
                cache[key] = m;
            }
            return m;
        }

        // =====================================================================
        // 色見本（パレット）
        //   モデルの色を 1 枚の小さな絵にまとめ、頂点の UV で 自分の色のマスを指す。
        //   色が何色あっても モデル 1 つを 1 回で描けるので、Quest でも たくさんの小物を置ける。
        // =====================================================================

        const int PaletteSize = 64;
        const float PaletteGlow = 1.6f;
        static Material palette;
        static Texture2D paletteColor, paletteLight;
        static readonly Dictionary<long, Vector2> cells = new Dictionary<long, Vector2>();
        static bool paletteDirty;

        /// <summary>UV で色をえらぶ マテリアル（光る色も いっしょに入っている）</summary>
        public static Material Palette
        {
            get
            {
                PreparePalette();
                if (paletteDirty)
                {
                    paletteDirty = false;
                    paletteColor.Apply(false, false);
                    paletteLight.Apply(false, false);
                }
                return palette;
            }
        }

        static void PreparePalette()
        {
            if (palette != null && paletteColor != null && paletteLight != null) return;
            cells.Clear();
            paletteColor = NewPalette("StarwindPalette");
            paletteLight = NewPalette("StarwindPaletteGlow");
            palette = new Material(GlowBase) { name = "StarwindPalette" };
            SetColor(palette, Color.white);
            if (palette.HasProperty("_BaseMap")) palette.SetTexture("_BaseMap", paletteColor);
            if (palette.HasProperty("_MainTex")) palette.SetTexture("_MainTex", paletteColor);
            palette.EnableKeyword("_EMISSION");
            if (palette.HasProperty("_EmissionMap")) palette.SetTexture("_EmissionMap", paletteLight);
            if (palette.HasProperty("_EmissionColor")) palette.SetColor("_EmissionColor", Color.white * PaletteGlow);
            paletteDirty = true;
        }

        static Texture2D NewPalette(string name)
        {
            var t = new Texture2D(PaletteSize, PaletteSize, TextureFormat.RGBA32, false)
            {
                name = name,
                filterMode = FilterMode.Point, // となりの色と まざらないように
                wrapMode = TextureWrapMode.Clamp,
                anisoLevel = 0,
            };
            var black = new Color32[PaletteSize * PaletteSize];
            for (int i = 0; i < black.Length; i++) black[i] = new Color32(0, 0, 0, 255);
            t.SetPixels32(black);
            return t;
        }

        /// <summary>その色のマスの まんなかを指す UV。はじめての色なら マスを 1 つ使って ぬる。</summary>
        public static Vector2 PaletteUV(Color c, bool glow)
        {
            PreparePalette();
            Color32 c32 = c;
            long key = c32.r | (long)c32.g << 8 | (long)c32.b << 16 | (glow ? 1L << 24 : 0L);
            if (cells.TryGetValue(key, out Vector2 uv)) return uv;
            int n = cells.Count;
            if (n >= PaletteSize * PaletteSize) return Vector2.zero; // 4096 色を こえることは ない
            int x = n % PaletteSize, y = n / PaletteSize;
            c32.a = 255;
            paletteColor.SetPixel(x, y, c32);
            if (glow) paletteLight.SetPixel(x, y, c32);
            paletteDirty = true;
            uv = new Vector2((x + 0.5f) / PaletteSize, (y + 0.5f) / PaletteSize);
            cells[key] = uv;
            return uv;
        }

        public static void SetColor(Material m, Color c)
        {
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        public static Material FlashRed => Glow(new Color(1f, 0.15f, 0.1f), 2f);
        public static Material FlashWhite => Glow(Color.white, 1.5f);
    }
}
