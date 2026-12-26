using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 決まったエリアにモンスターを出現させ、倒されたらしばらくして補充する。
    /// Quest の負荷を抑えるため、プレイヤーが近くにいるエリアだけに出す。
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        public EnemyKind[] kinds;
        public float radius = 15f;
        public int maxCount = 4;
        public float respawnDelay = 14f;
        const float ActiveDistance = 34f, SleepDistance = 50f;

        readonly List<Enemy> alive = new List<Enemy>();
        float timer;
        bool active;

        public static EnemySpawner Create(Transform parent, Vector3 center, float radius, int max, params EnemyKind[] kinds)
        {
            var go = new GameObject("Spawner_" + kinds[0]);
            go.transform.SetParent(parent, false);
            go.transform.position = center;
            var s = go.AddComponent<EnemySpawner>();
            s.radius = radius;
            s.maxCount = max;
            s.kinds = kinds;
            return s;
        }

        void Update()
        {
            if (Game.Rig == null) return;
            float d = Game.FlatDistance(transform.position, Game.Rig.Head.position) - radius;
            if (!active)
            {
                if (d > ActiveDistance) return;
                active = true;
                timer = respawnDelay;
                while (alive.Count < maxCount && SpawnOne(true)) { }
            }
            else if (d > SleepDistance)
            {
                active = false;
                foreach (var e in alive)
                    if (e != null && !e.IsDead) Destroy(e.gameObject);
                alive.Clear();
                return;
            }

            alive.RemoveAll(e => e == null || e.IsDead);
            if (alive.Count >= maxCount) return;
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = respawnDelay;
                SpawnOne(true);
            }
        }

        bool SpawnOne(bool avoidPlayer)
        {
            for (int tries = 0; tries < 12; tries++)
            {
                Vector2 r = Random.insideUnitCircle * radius;
                Vector3 p = transform.position + new Vector3(r.x, 0f, r.y);
                p.y = World.SurfaceAt(p.x, p.z);
                if (p.y < World.WaterLevel + 0.3f) continue;
                if (World.InSafeArea(p, 3f)) continue;
                if (avoidPlayer && Game.Rig != null && Game.FlatDistance(p, Game.Rig.Head.position) < 14f) continue;
                var kind = kinds[Random.Range(0, kinds.Length)];
                alive.Add(Enemy.Spawn(kind, p, this));
                return true;
            }
            return false;
        }

        public void ResetAll()
        {
            foreach (var e in alive)
                if (e != null) e.ForceReturn();
        }
    }
}
