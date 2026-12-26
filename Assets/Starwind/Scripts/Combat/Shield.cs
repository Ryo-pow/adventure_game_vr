using UnityEngine;

namespace StarwindVR
{
    /// <summary>左手の盾。こぶしを敵に向けて構えると攻撃をふせぐ。</summary>
    public class Shield : MonoBehaviour
    {
        GameObject model;

        public Vector3 Center => transform.TransformPoint(0f, 0.11f, 0f);
        public Vector3 Normal => transform.up;

        public static Shield Create(Transform hand, int tier)
        {
            var go = new GameObject("Shield");
            go.transform.SetParent(hand, false);
            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.center = new Vector3(0f, 0.11f, 0f);
            col.size = new Vector3(0.58f, 0.1f, 0.58f);
            var s = go.AddComponent<Shield>();
            s.SetTier(tier);
            return s;
        }

        public void SetTier(int tier)
        {
            if (model != null) Destroy(model);
            model = ModelFactory.Shield(tier);
            model.transform.SetParent(transform, false);
        }

        public void OnBlock(Vector3 point)
        {
            Effects.Burst(point, new Color(0.7f, 0.85f, 1f), 0.4f, 0.2f);
            Game.Audio.Play("block", point, 1f);
            XRUtil.Haptic(true, 0.9f, 0.15f);
        }
    }
}
