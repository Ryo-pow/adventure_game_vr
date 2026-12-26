using UnityEngine;

namespace StarwindVR
{
    /// <summary>ゲーム全体から参照する主要オブジェクトへのショートカット。</summary>
    public static class Game
    {
        public static GameManager Manager;
        public static PlayerStats Stats;
        public static Quest Quest;
        public static VRRig Rig;
        public static MessageWindow Msg;
        public static AudioFX Audio;
        public static ScreenFX Fx;
        public static World World;
        public static StarGuide Guide;
        public static QuestToast Toast;

        public static void Kill(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o);
            else Object.DestroyImmediate(o);
        }

        public static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v;
        }

        public static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }

    /// <summary>シーンに何も置かなくても、再生するとゲームが自動で組み立てられる。</summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Game.Manager = null;
            Game.Stats = null;
            Game.Rig = null;
            Game.Msg = null;
            Game.Audio = null;
            Game.Fx = null;
            Game.World = null;
            Game.Guide = null;
            Game.Toast = null;
            Interactable.All.Clear();
            Enemy.All.Clear();
            GameInput.Shutdown();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoStart()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null) return;
            // 自動起動させたくないシーンには "StarwindDisableAutoStart" という名前の GameObject を置く
            if (GameObject.Find("StarwindDisableAutoStart") != null) return;
            new GameObject("StarwindGame").AddComponent<GameManager>();
        }
    }
}
