using UnityEngine;

namespace StarwindVR
{
    /// <summary>ダメージ計算と防御判定。</summary>
    public static class Combat
    {
        /// <param name="power">剣をふる速さから求めた係数 (0.6〜1.5)</param>
        public static int PlayerMelee(float power, int enemyDef, out bool crit)
        {
            crit = Random.value < 1f / 16f;
            float atk = Game.Stats.Atk * power;
            float dmg = crit ? atk * 1.6f : atk - enemyDef * 0.5f;
            return Mathf.Max(1, Mathf.RoundToInt(dmg * Random.Range(0.85f, 1.1f)));
        }

        public static int PlayerMagic(bool mega)
        {
            int lv = Game.Stats.Level;
            float b = mega ? 26 + lv * 4 : 10 + lv * 2;
            return Mathf.RoundToInt(b * Random.Range(0.9f, 1.1f));
        }

        public static int EnemyDamage(int atk)
        {
            float d = atk - Game.Stats.Def * 0.5f;
            return Mathf.Max(1, Mathf.RoundToInt(d * Random.Range(0.85f, 1.1f)));
        }

        /// <summary>from（敵の攻撃位置）から to（プレイヤーの頭）への攻撃を盾で防げたか。</summary>
        public static bool IsBlocked(Vector3 from, Vector3 to)
        {
            var rig = Game.Rig;
            if (rig == null || rig.Shield == null || !rig.Shield.gameObject.activeInHierarchy) return false;
            var shield = rig.Shield;

            // 1) 盾が攻撃の通り道にある
            Vector3 d = to - from;
            float len = d.magnitude;
            if (len > 0.01f)
            {
                var hits = Physics.RaycastAll(from, d / len, len, ~0, QueryTriggerInteraction.Collide);
                foreach (var h in hits)
                    if (h.collider.GetComponent<Shield>() != null) return true;
            }

            // 2) 盾を顔の近くに構えて、敵のほうへ向けている
            Vector3 toEnemy = (from - shield.Center).normalized;
            bool facing = Vector3.Dot(shield.Normal, toEnemy) > 0.55f;
            bool raised = Vector3.Distance(shield.Center, rig.Head.position) < 0.7f;
            return facing && raised;
        }
    }
}
