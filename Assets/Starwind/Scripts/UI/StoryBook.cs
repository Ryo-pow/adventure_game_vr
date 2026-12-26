using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StarwindVR
{
    /// <summary>
    /// 物語の本。暗転した画面の上に出る 見開きのページと、えらぶためのメニュー。
    ///  ・Opening … 章の はじまり（左：章の名前と さし絵　右：語り・場所・おすすめレベル）
    ///  ・Ending  … 章の おわり（左：「おわり」の判　右：手に入れたもの・レベル・時間）
    ///  ・ChooseChapter … 章の もくじ（左：章の一覧　右：えらんでいる章の さし絵と説明）
    ///  ・Choose / Confirm … ふつうのメニュー（タイトルなど）
    /// スティックの上下で えらび、A で決める（デスクトップは W・S と E）。
    /// </summary>
    public class StoryBook : MonoBehaviour
    {
        /// <summary>メニューの 1 行</summary>
        public class Row
        {
            public string main, sub = "", detail = "";
            public bool locked; // えらべない（まだ ひらいていない章）
        }

        const float Width = 1700f, Height = 1000f, Scale = 0.0012f, Distance = 2.2f;
        const float LeftMid = 0.2575f, TextLow = 0.54f, TextHigh = 0.952f; // 左ページの中心、右ページの本文のはば
        static readonly Color Paper = ModelFactory.H("F2E6C8"), PaperEdge = ModelFactory.H("CDB583"), Cover = ModelFactory.H("5E2F24"), Frame = ModelFactory.H("B8935A");
        static readonly Color Ink = ModelFactory.H("3A2A1F"), Wine = ModelFactory.H("8C2C2A"), Sepia = ModelFactory.H("80603C"), Leaf = ModelFactory.H("3F7A45"), Pale = ModelFactory.H("B9A682");
        static readonly Color Gold = ModelFactory.H("FFD76A"), Soft = ModelFactory.H("EDEBFF"), Sky = ModelFactory.H("9FD4FF");

        readonly List<CanvasGroup> blocks = new List<CanvasGroup>();
        CanvasGroup all;
        Text prompt;
        Vector3 local;
        bool snap = true, waiting;

        static bool Tap => GameInput.Interact.WasPressedThisFrame();
        static string A => Game.Rig != null && Game.Rig.XRActive ? "[A]" : "[E]";
        static string B => Game.Rig != null && Game.Rig.XRActive ? "[B]" : "[X]";
        static string UpDown => Game.Rig != null && Game.Rig.XRActive ? "スティックの 上下" : "W・S キー";

        static StoryBook Open(float w, float h)
        {
            var c = UIFactory.WorldCanvas("StoryBook", new Vector2(w, h), Scale);
            var b = c.gameObject.AddComponent<StoryBook>();
            b.all = c.gameObject.AddComponent<CanvasGroup>();
            return b;
        }

        /// <summary>組み立て終わったら呼ぶ：暗転よりも 手前に描く設定をして、目の前に置く。</summary>
        void Ready()
        {
            UIFactory.DrawOnTop(GetComponent<Canvas>());
            LateUpdate();
        }

        void LateUpdate()
        {
            if (Game.Rig == null) return;
            var head = Game.Rig.Head;
            Vector3 fwd = Game.Flat(head.forward);
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            Vector3 target = head.position + fwd.normalized * Distance + Vector3.up * 0.02f;
            transform.position = UIFactory.Follow(ref local, target, snap ? 1f : 1f - Mathf.Exp(-2f * Time.deltaTime));
            snap = false;
            UIFactory.Billboard(transform, head);
            if (prompt == null) return;
            var c = prompt.color;
            c.a = waiting ? 0.7f + 0.3f * Mathf.Sin(Time.time * 4f) : 0f;
            prompt.color = c;
        }

        // =====================================================================
        // ページの部品
        // =====================================================================

        static Image Fill(Transform parent, Color color, float x0, float y0, float x1, float y1) =>
            UIFactory.Image(parent, color, new Vector2(x0, y0), new Vector2(x1, y1), Vector2.zero, Vector2.zero);

        static Text Line(Transform parent, string text, int size, Color color, float yMin, float yMax, TextAnchor anchor = TextAnchor.MiddleCenter, float xMin = 0f, float xMax = 1f) =>
            UIFactory.Text(parent, text, size, color, anchor, new Vector2(xMin, yMin), new Vector2(xMax, yMax), Vector2.zero, Vector2.zero);

        static void Diamond(Transform parent, float x, float y, float half, Color color)
        {
            var at = new Vector2(x, y);
            UIFactory.Image(parent, color, at, at, -Vector2.one * half, Vector2.one * half).transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
        }

        /// <summary>細い線の 四角い わく</summary>
        static void Border(Transform parent, Color color, float x0, float y0, float x1, float y1, float thick)
        {
            Vector2 a = new Vector2(x0, y0), b = new Vector2(x1, y0), c = new Vector2(x1, y1), d = new Vector2(x0, y1);
            float t = thick * 0.5f;
            UIFactory.Image(parent, color, a, b, new Vector2(-t, -t), new Vector2(t, t));
            UIFactory.Image(parent, color, d, c, new Vector2(-t, -t), new Vector2(t, t));
            UIFactory.Image(parent, color, a, d, new Vector2(-t, -t), new Vector2(t, t));
            UIFactory.Image(parent, color, b, c, new Vector2(-t, -t), new Vector2(t, t));
        }

        /// <summary>まんなかに ひし形のある 区切り線</summary>
        static void Divider(Transform parent, float y, float x0, float x1)
        {
            float mid = (x0 + x1) * 0.5f;
            UIFactory.Image(parent, Frame, new Vector2(x0, y), new Vector2(mid - 0.014f, y), new Vector2(0f, -1.5f), new Vector2(0f, 1.5f));
            UIFactory.Image(parent, Frame, new Vector2(mid + 0.014f, y), new Vector2(x1, y), new Vector2(0f, -1.5f), new Vector2(0f, 1.5f));
            Diamond(parent, mid, y, 7f, Wine);
        }

        /// <summary>革の表紙と、見開き 2 ページの紙</summary>
        static StoryBook OpenBook()
        {
            var b = Open(Width, Height);
            var t = b.transform;
            Fill(t, Cover, 0f, 0f, 1f, 1f);
            Border(t, ModelFactory.H("C99A45"), 0.006f, 0.0105f, 0.994f, 0.9895f, 3f);
            for (int page = 0; page < 2; page++)
            {
                float x0 = page == 0 ? 0.016f : 0.5f, x1 = page == 0 ? 0.5f : 0.984f;
                for (int k = 2; k >= 0; k--) // 重なった紙の たば
                {
                    float e = k * 0.0028f;
                    Fill(t, k == 0 ? Paper : k == 1 ? PaperEdge : Frame, page == 0 ? x0 + 0.006f - e : x0, 0.034f - e * 1.6f, page == 0 ? x1 : x1 - 0.006f + e, 0.972f);
                }
                float f0 = page == 0 ? 0.042f : 0.519f, f1 = page == 0 ? 0.481f : 0.958f;
                Border(t, Frame, f0, 0.066f, f1, 0.942f, 2.5f);
                foreach (var c in new[] { new Vector2(f0, 0.066f), new Vector2(f1, 0.066f), new Vector2(f0, 0.942f), new Vector2(f1, 0.942f) })
                {
                    Diamond(t, c.x, c.y, 11f, Paper);
                    Diamond(t, c.x, c.y, 7f, Wine);
                }
            }
            for (int k = 0; k < 5; k++) // とじ目の かげ
            {
                float w = 0.004f + k * 0.0045f;
                Fill(t, new Color(0.24f, 0.14f, 0.07f, 0.13f), 0.5f - w, 0.03f, 0.5f + w, 0.972f);
            }
            return b;
        }

        /// <summary>いっしょに現れる ひとかたまり</summary>
        Transform Block()
        {
            var rt = UIFactory.Rect("Block", transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var g = rt.gameObject.AddComponent<CanvasGroup>();
            g.alpha = 0f;
            blocks.Add(g);
            return rt;
        }

        /// <summary>物語ぜんたいの どこまで来たか（ひし形 1 つが 1 章）</summary>
        static void Progress(Transform parent, float x, float y, int chapter, bool cleared)
        {
            const float step = 0.034f;
            int n = Chapters.Count;
            float x0 = x - (n - 1) * 0.5f * step;
            UIFactory.Image(parent, Pale, new Vector2(x0, y), new Vector2(x0 + (n - 1) * step, y), new Vector2(0f, -1.5f), new Vector2(0f, 1.5f));
            for (int i = 1; i <= n; i++)
            {
                bool now = i == chapter, done = i < chapter || now && cleared;
                float at = x0 + (i - 1) * step;
                if (now) Diamond(parent, at, y, 17f, Ink);
                Diamond(parent, at, y, now ? 13f : 10f, done ? ModelFactory.H("D89A2B") : now ? Wine : Pale);
            }
        }

        /// <summary>左のページ：章の番号・さし絵・章の名前</summary>
        static Emblem Cartouche(Transform parent, Chapter c)
        {
            Line(parent, c.label, 54, Wine, 0.845f, 0.925f, TextAnchor.MiddleCenter, 0.045f, 0.47f).fontStyle = FontStyle.Bold;
            var e = Emblem.Create(parent, c.number, new Vector2(LeftMid, 0.545f), 540f);
            Line(parent, c.title, 56, Ink, 0.115f, 0.24f, TextAnchor.MiddleCenter, 0.045f, 0.47f).fontStyle = FontStyle.Bold;
            return e;
        }

        IEnumerator FadeTo(float to, float seconds)
        {
            float from = all.alpha;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                all.alpha = Mathf.Lerp(from, to, t / seconds);
                yield return null;
            }
            all.alpha = to;
        }

        /// <summary>かたまりを 1 つずつ ゆっくり見せて、ボタンを待つ。とちゅうで押すと すぐに全部見える。</summary>
        IEnumerator Read(float each)
        {
            all.alpha = 0f;
            yield return null; // 会話を送ったボタンで 飛ばさない
            yield return FadeTo(1f, 0.5f);
            bool skip = false;
            foreach (var g in blocks)
            {
                for (float t = 0f; t < each && !skip; t += Time.deltaTime)
                {
                    if (Tap) skip = true;
                    g.alpha = t / each;
                    yield return null;
                }
                g.alpha = 1f;
            }
            yield return null;
            waiting = true;
            while (!Tap) yield return null;
            waiting = false;
            Game.Audio.Play("page");
            yield return FadeTo(0f, 0.35f);
            Destroy(gameObject);
        }

        // =====================================================================
        // 章のページ
        // =====================================================================

        /// <summary>章の はじまりのページ</summary>
        public static IEnumerator Opening(Chapter c)
        {
            var b = OpenBook();
            Cartouche(b.Block(), c);

            float y = 0.865f;
            foreach (var s in c.story)
            {
                float h = UIFactory.Rows(s, 17.4f) * 0.0545f;
                Line(b.Block(), s, 40, Ink, y - h, y, TextAnchor.UpperLeft, TextLow, TextHigh);
                y -= h + 0.028f;
            }
            var info = b.Block();
            if (c.number <= Chapters.Count)
            {
                Divider(info, 0.405f, TextLow, TextHigh);
                Fact(info, 0.33f, "ばしょ", c.place);
                Fact(info, 0.27f, "あんない", c.guide);
                if (c.level > 0) Fact(info, 0.21f, "おすすめ", $"レベル{c.level}");
            }
            Progress(info, (TextLow + TextHigh) * 0.5f, 0.16f, c.number, false);
            b.prompt = Line(b.transform, $"{A} つづける", 34, Wine, 0.074f, 0.128f, TextAnchor.MiddleRight, TextLow, TextHigh);
            b.Ready();
            Game.Audio.Play("chapter");
            yield return b.Read(0.8f);
        }

        static void Fact(Transform parent, float y, string name, string value)
        {
            Line(parent, name, 32, Sepia, y, y + 0.055f, TextAnchor.MiddleLeft, TextLow, TextLow + 0.1f);
            Line(parent, value, 36, Ink, y, y + 0.055f, TextAnchor.MiddleLeft, TextLow + 0.1f, TextHigh);
        }

        /// <summary>章の おわりのページ</summary>
        public static IEnumerator Ending(Chapter c, ChapterRecord r, int level)
        {
            var b = OpenBook();
            Cartouche(b.Block(), c);

            var stamp = b.Block(); // 「おわり」の判（さし絵の顔を かくさないように、右下へ）
            var spot = new Vector2(LeftMid + 0.085f, 0.345f);
            var s = UIFactory.Rect("Stamp", stamp, spot, spot, new Vector2(-165f, -68f), new Vector2(165f, 68f));
            s.localRotation = Quaternion.Euler(0f, 0f, 11f);
            Fill(s, new Color(Paper.r, Paper.g, Paper.b, 0.9f), 0f, 0f, 1f, 1f);
            Border(s, Wine, 0f, 0f, 1f, 1f, 7f);
            Border(s, Wine, 0.035f, 0.085f, 0.965f, 0.915f, 2.5f);
            Line(s, "おわり", 80, Wine, 0f, 1f).fontStyle = FontStyle.Bold;

            var right = b.Block();
            Line(right, "この 章の きろく", 42, Wine, 0.845f, 0.915f, TextAnchor.MiddleCenter, TextLow, TextHigh).fontStyle = FontStyle.Bold;
            Divider(right, 0.83f, TextLow, TextHigh);
            int k = 0, time = Mathf.RoundToInt(r.seconds);
            void Result(string name, string value)
            {
                float top = 0.805f - 0.121f * k++;
                Line(right, name, 28, Sepia, top - 0.045f, top, TextAnchor.MiddleLeft, TextLow, TextHigh);
                Line(right, value, 40, Ink, top - 0.103f, top - 0.045f, TextAnchor.MiddleLeft, TextLow + 0.02f, TextHigh);
            }
            Result("てに いれた もの", c.prize);
            Result("レベル", r.startLevel < level ? $"{r.startLevel}　→　{level}" : level.ToString());
            Result("あいてを した モンスター", Hiki(r.beaten));
            Result("かかった じかん", time < 3600 ? $"{time / 60}分 {time % 60}秒" : $"{time / 3600}時間 {time / 60 % 60}分");
            Line(right, "ぼうけんの きろくを つけました。\nここで やすんでも だいじょうぶ。", 28, Sepia, 0.2f, 0.295f, TextAnchor.MiddleCenter, TextLow, TextHigh);
            Progress(right, (TextLow + TextHigh) * 0.5f, 0.165f, c.number, true);
            b.prompt = Line(b.transform, c.number < Chapters.Count ? $"{A} つぎの 章へ" : $"{A} エピローグへ", 34, Wine, 0.074f, 0.128f, TextAnchor.MiddleRight, TextLow, TextHigh);
            b.Ready();
            yield return b.Read(0.6f);
        }

        /// <summary>1ぴき・2ひき・3びき…</summary>
        public static string Hiki(int n)
        {
            int d = n % 10;
            return n + (n == 0 ? "ひき" : d == 3 ? "びき" : d == 1 || d == 6 || d == 8 || d == 0 ? "ぴき" : "ひき");
        }

        // =====================================================================
        // えらぶ
        // =====================================================================

        /// <summary>上下で行を動かし、A で決める（B でやめると -1）。locked の行は とばす。</summary>
        IEnumerator Pick(List<Row> rows, Image[] marks, int start, bool canCancel, System.Action<int> show, System.Action<int> result)
        {
            int at = Mathf.Clamp(start, 0, rows.Count - 1);
            void Select()
            {
                for (int i = 0; i < marks.Length; i++) marks[i].gameObject.SetActive(i == at);
                show(at);
            }
            Select();
            Ready();
            all.alpha = 0f;
            yield return FadeTo(1f, 0.25f);

            int held = 0;
            float next = 0f;
            while (true)
            {
                int dir = StickDir();
                if (dir == 0) held = 0;
                else if (dir != held || Time.time >= next)
                {
                    next = Time.time + (dir == held ? 0.16f : 0.45f);
                    held = dir;
                    int to = at;
                    do to = (to + dir + rows.Count) % rows.Count; while (rows[to].locked && to != at);
                    if (to != at)
                    {
                        at = to;
                        Select();
                        Game.Audio.Play("blip", null, 0.5f);
                    }
                }
                if (Tap) break;
                if (canCancel && GameInput.Cancel.WasPressedThisFrame())
                {
                    at = -1;
                    break;
                }
                yield return null;
            }
            Game.Audio.Play(at < 0 ? "blip" : "page");
            yield return FadeTo(0f, 0.2f);
            Destroy(gameObject);
            result(at);
        }

        /// <summary>左右どちらのスティックでも えらべる。1：下へ　-1：上へ</summary>
        static int StickDir()
        {
            float y = GameInput.Move.ReadValue<Vector2>().y, t = GameInput.Turn.ReadValue<Vector2>().y;
            if (Mathf.Abs(t) > Mathf.Abs(y)) y = t;
            return y > 0.6f ? -1 : y < -0.6f ? 1 : 0;
        }

        /// <summary>ふつうのメニュー。result には 行の番号（やめたときは -1）。</summary>
        public static IEnumerator Choose(string heading, int headingSize, string note, List<Row> rows, int start, bool canCancel, System.Action<int> result)
        {
            bool details = false;
            foreach (var r in rows) details |= r.detail != "";
            float headH = headingSize * 1.6f, noteH = note == "" ? 10f : 56f, detailH = details ? 128f : 14f;
            const float rowH = 84f, footH = 62f, pad = 26f;
            float h = pad + headH + noteH + rows.Count * rowH + detailH + footH + 10f, y = h - pad;
            float Down(float px) => (y -= px) / h;

            var b = Open(1300f, h);
            var win = UIFactory.Window(b.transform, Vector2.zero, Vector2.one);
            float top = y / h;
            Line(win, heading, headingSize, Gold, Down(headH), top).fontStyle = FontStyle.Bold;
            top = y / h;
            Line(win, note, 34, Soft, Down(noteH), top);
            var marks = new Image[rows.Count];
            for (int i = 0; i < rows.Count; i++)
            {
                top = y / h;
                float low = Down(rowH);
                marks[i] = Fill(win, new Color(1f, 0.84f, 0.42f, 0.2f), 0.03f, low, 0.97f, top);
                Line(marks[i].transform, "▶", 38, Gold, 0f, 1f, TextAnchor.MiddleCenter, 0f, 0.06f);
                Line(win, rows[i].main, 46, rows[i].locked ? ModelFactory.H("5F5C78") : Color.white, low, top, TextAnchor.MiddleLeft, 0.1f, 0.66f);
                Line(win, rows[i].sub, 34, Sky, low, top, TextAnchor.MiddleRight, 0.6f, 0.95f);
            }
            top = y / h;
            float d = Down(detailH);
            if (details) Fill(win, new Color(1f, 1f, 1f, 0.3f), 0.03f, top - 0.01f, 0.97f, top - 0.007f);
            var detail = Line(win, "", 34, Soft, d, top - 0.015f);
            top = y / h;
            Line(win, $"{UpDown}で えらぶ　　{A} けってい" + (canCancel ? $"　　{B} もどる" : ""), 30, Sky, Down(footH), top);
            yield return b.Pick(rows, marks, start, canCancel, i => detail.text = rows[i].detail, result);
        }

        public static IEnumerator Confirm(string question, string note, string yes, System.Action<bool> result)
        {
            var rows = new List<Row> { new Row { main = "やめる" }, new Row { main = yes } };
            yield return Choose(question, 56, note, rows, 0, true, r => result(r == 1));
        }

        /// <summary>章の もくじ。まだ ひらいていない章は えらべない。やめたときは null。</summary>
        public static IEnumerator ChooseChapter(System.Action<Chapter> result)
        {
            while (true)
            {
                int pick = -1;
                yield return Contents(r => pick = r);
                if (pick < 0)
                {
                    result(null);
                    yield break;
                }
                bool sure = false;
                var to = Chapters.All[pick];
                yield return Confirm($"{to.label}を はじめから よみますか？", $"「{to.title}」　レベルと もちものは そのまま です", "はじめる", r => sure = r);
                if (!sure) continue;
                result(to);
                yield break;
            }
        }

        static IEnumerator Contents(System.Action<int> result)
        {
            var q = Game.Quest;
            var b = OpenBook();
            var t = b.transform;
            Line(t, "物語の 本", 50, Wine, 0.855f, 0.93f, TextAnchor.MiddleCenter, 0.045f, 0.47f).fontStyle = FontStyle.Bold;
            Divider(t, 0.845f, 0.06f, 0.455f);

            const float listTop = 0.825f, h = 0.082f;
            var rows = new List<Row>();
            var marks = new Image[Chapters.All.Length];
            for (int i = 0; i < Chapters.All.Length; i++)
            {
                var c = Chapters.All[i];
                bool open = c.number <= q.Opened, here = c == q.Chapter;
                rows.Add(new Row { main = open ? c.FullName : $"{c.label}　？？？", locked = !open });
                float top = listTop - h * i, low = top - h;
                marks[i] = Fill(t, new Color(Wine.r, Wine.g, Wine.b, 0.17f), 0.05f, low + 0.005f, 0.473f, top - 0.005f);
                Line(marks[i].transform, "▶", 28, Wine, 0f, 1f, TextAnchor.MiddleCenter, 0f, 0.06f);
                Line(t, rows[i].main, 34, open ? Ink : Pale, low, top, TextAnchor.MiddleLeft, 0.08f, 0.4f);
                Line(t, here ? "いま ここ" : c.number < q.Opened ? "クリア" : "", 27, here ? Wine : Leaf, low, top, TextAnchor.MiddleRight, 0.37f, 0.465f);
            }

            var art = Emblem.Create(t, q.Chapter.number, new Vector2((TextLow + TextHigh) * 0.5f, 0.705f), 390f);
            var title = Line(t, "", 46, Ink, 0.435f, 0.505f, TextAnchor.MiddleCenter, TextLow, TextHigh);
            title.fontStyle = FontStyle.Bold;
            Divider(t, 0.425f, TextLow, TextHigh);
            var names = Line(t, "ばしょ\nあいて\nあんない\nおすすめ", 32, Sepia, 0.165f, 0.41f, TextAnchor.UpperLeft, TextLow, TextLow + 0.1f);
            var values = Line(t, "", 32, Ink, 0.165f, 0.41f, TextAnchor.UpperLeft, TextLow + 0.1f, TextHigh);
            names.lineSpacing = values.lineSpacing = 1.45f;
            Line(t, $"{UpDown}で えらぶ　{A} よむ　{B} もどる", 28, Wine, 0.082f, 0.14f, TextAnchor.MiddleCenter, TextLow, TextHigh);

            yield return b.Pick(rows, marks, q.Chapter.number - 1, true, i =>
            {
                var c = Chapters.All[i];
                art.Show(c.number);
                title.text = c.title;
                bool fight = c.number <= Chapters.Count;
                names.text = fight ? "ばしょ\nあいて\nあんない\nおすすめ" : "ばしょ";
                values.text = fight ? $"{c.place}\n{c.foe}\n{c.guide}\nレベル{Mathf.Max(1, c.level)}" : c.place;
            }, result);
        }
    }
}
