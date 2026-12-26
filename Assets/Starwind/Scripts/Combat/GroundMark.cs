using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 地面に出る攻撃の予告。内側の円が広がりきると、光の柱がふきだす。
    /// 盾ではふせげないので、歩いて円の外へ出てよける。
    /// </summary>
    public class GroundMark : MonoBehaviour
    {
        static readonly List<GroundMark> all = new List<GroundMark>();

        float radius, delay, t;
        int damage;
        string source;
        Color color;
        Transform inner, pillar;

        public static GroundMark Create(Vector3 ground, float radius, float delay, int damage, string source, Color color)
        {
            var g = new GameObject("GroundMark").AddComponent<GroundMark>();
            g.transform.position = World.Ground(ground.x, ground.z);
            g.radius = radius;
            g.delay = delay;
            g.damage = damage;
            g.source = source;
            g.color = color;
            g.Disc("Outer", color * 0.45f, 0.6f, 0.02f, radius);
            g.inner = g.Disc("Inner", color, 1.6f, 0.035f, 0.05f);
            return g;
        }

        Transform Disc(string name, Color c, float glow, float y, float r)
        {
            c.a = 1f;
            var go = Effects.Simple(name, Prims.Cylinder, MaterialLibrary.Glow(c, glow), Vector3.zero, 1f);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            go.transform.localScale = new Vector3(r * 2f, 0.02f, r * 2f);
            return go.transform;
        }

        void OnEnable() => all.Add(this);
        void OnDisable() => all.Remove(this);

        /// <summary>ボスが倒れた・やりなおしになったときに、残っている予告を消す。</summary>
        public static void ClearAll()
        {
            for (int i = all.Count - 1; i >= 0; i--)
                if (all[i] != null) Destroy(all[i].gameObject);
        }

        void Update()
        {
            t += Time.deltaTime;
            if (pillar == null)
            {
                float r = Mathf.Lerp(0.05f, radius * 0.96f, t / delay);
                inner.localScale = new Vector3(r * 2f, 0.02f, r * 2f);
                if (t < delay) return;

                pillar = Disc("Pillar", Color.Lerp(color, Color.white, 0.35f), 2f, 0f, radius * 0.85f);
                t = 0f;
                Game.Audio.Play("explode", transform.position, 0.8f);
                if (Game.Rig != null && Game.FlatDistance(Game.Rig.Head.position, transform.position) < radius)
                    Game.Manager.DamagePlayer(damage, source, false, transform.position);
                return;
            }
            float k = t / 0.32f;
            if (k >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            float w = radius * 1.7f * (1f - k), h = 4.5f * Mathf.Sin(Mathf.Min(1f, k * 1.6f) * Mathf.PI * 0.5f);
            pillar.localScale = new Vector3(w, h, w);
            pillar.localPosition = new Vector3(0f, h * 0.5f, 0f);
        }
    }
}
