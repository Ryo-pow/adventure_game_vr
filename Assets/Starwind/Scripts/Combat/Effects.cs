using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR
{
    /// <summary>光る玉・きらきらなどの簡単なエフェクト（パーティクル不要）。</summary>
    public static class Effects
    {
        public static GameObject Simple(string name, Mesh mesh, Material mat, Vector3 pos, float scale)
        {
            var go = new GameObject(name);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }

        public static void Burst(Vector3 pos, Color color, float size, float duration = 0.3f)
        {
            var go = Simple("Burst", Prims.Spark, MaterialLibrary.Glow(color, 2f), pos, size * 0.3f);
            go.AddComponent<BurstFx>().Init(size, duration);
        }

        public static void Sparkle(Vector3 pos, Color color, int count, float spread)
        {
            var mat = MaterialLibrary.Glow(color, 2f);
            for (int i = 0; i < count; i++)
            {
                Vector3 p = pos + new Vector3(Random.Range(-spread, spread), Random.Range(-0.2f, 0.3f), Random.Range(-spread, spread));
                var go = Simple("Sparkle", Prims.Gem, mat, p, Random.Range(0.04f, 0.08f));
                var f = go.AddComponent<FloatFx>();
                f.vel = new Vector3(0f, Random.Range(0.6f, 1.4f), 0f);
                f.life = Random.Range(0.7f, 1.2f);
            }
        }

        public static void LevelUpRing(Vector3 groundPos)
        {
            var mat = MaterialLibrary.Glow(new Color(1f, 0.9f, 0.4f), 2.2f);
            for (int i = 0; i < 18; i++)
            {
                float a = i * Mathf.PI * 2f / 18f;
                Vector3 p = groundPos + new Vector3(Mathf.Cos(a) * 0.8f, 0.1f, Mathf.Sin(a) * 0.8f);
                var go = Simple("LvUp", Prims.Gem, mat, p, 0.1f);
                var f = go.AddComponent<FloatFx>();
                f.vel = new Vector3(0f, 1.6f, 0f);
                f.life = 1.4f;
            }
        }
    }

    public class BurstFx : MonoBehaviour
    {
        float size, dur, t;

        public void Init(float s, float d)
        {
            size = s;
            dur = d;
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = t / dur;
            if (k >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            float s = k < 0.6f ? Mathf.Lerp(0.3f, 1f, k / 0.6f) : Mathf.Lerp(1f, 0f, (k - 0.6f) / 0.4f);
            transform.localScale = Vector3.one * size * s;
            transform.Rotate(0f, 400f * Time.deltaTime, 0f);
        }
    }

    public class FloatFx : MonoBehaviour
    {
        public Vector3 vel;
        public float life = 1f;
        float t;
        Vector3 baseScale;

        void Start() => baseScale = transform.localScale;

        void Update()
        {
            t += Time.deltaTime;
            transform.position += vel * Time.deltaTime;
            transform.Rotate(0f, 360f * Time.deltaTime, 0f);
            transform.localScale = baseScale * Mathf.Max(0f, 1f - t / life);
            if (t >= life) Destroy(gameObject);
        }
    }
}
