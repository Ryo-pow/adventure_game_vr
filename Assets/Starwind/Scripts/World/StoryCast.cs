using System.Collections.Generic;
using UnityEngine;

namespace StarwindVR
{
    /// <summary>
    /// 旅先で勇者を待っている人たち。1 つの章に 1 人の案内役がいる。
    ///  第1章 セラ（ほこら）→ 第2章 ハンス（はたけ）→ 第3章 ガンツ（森）→ 第4章 オルガ（遺跡）→ 第5章 レオン（北のとりで）
    ///  → 第6章 シグ（月の谷）→ 第7章 ヘリオ（太陽の神殿）→ 最終章は 夜の門の前に みんなが集まる → 村の おまつり
    /// </summary>
    public partial class World
    {
        class Role
        {
            public NPC npc;
            public Vector3 home, gate, party; // x, z, 向き
            public Vector2 ending;            // エンディングで 勇者を囲む場所
        }

        readonly List<Role> cast = new List<Role>();
        NPC sig, sigBound;

        void BuildCast()
        {
            NPC Add(string name, VillagerStyle style, System.Func<NPC, System.Collections.IEnumerator> script, Vector3 home, Vector3 gate, Vector3 party, float ex, float ez)
            {
                var n = MakeNPC(name, ModelFactory.Villager(style), Ground(home.x, home.y), home.z, script);
                cast.Add(new Role { npc = n, home = home, gate = gate, party = party, ending = new Vector2(ex, ez) });
                return n;
            }

            Add("セラ", VillagerStyle.Priestess, Story.Sera, new Vector3(2.4f, -34f, 185f), new Vector3(-3.3f, 77.4f, 115f), new Vector3(6.6f, 2.7f, 235f), -2.7f, 6.3f);
            Add("ハンス", VillagerStyle.Farmer, Story.Hans, new Vector3(-19.3f, -27.2f, 100f), new Vector3(-19.3f, -27.2f, 100f), new Vector3(-5.6f, -6.4f, 45f), -4f, 5.1f);
            Add("ガンツ", VillagerStyle.Lumberjack, Story.Gantz, new Vector3(50f, 14.4f, 225f), new Vector3(3.3f, 83.4f, 235f), new Vector3(5.8f, -6.6f, -45f), 4f, 5.2f);
            Add("オルガ", VillagerStyle.Scholar, Story.Olga, new Vector3(-49.6f, 12f, 135f), new Vector3(-3.3f, 80.4f, 120f), new Vector3(2f, 11.4f, 160f), -1f, 6.6f);
            Add("レオン", VillagerStyle.Knight, Story.Leon, new Vector3(10.8f, 42.6f, 228f), new Vector3(-3.3f, 83.4f, 125f), new Vector3(-2.3f, 12.6f, 185f), 2.6f, 6.4f);
            Add("ヘリオ", VillagerStyle.SunPriest, Story.Helio, new Vector3(-33.2f, 62.4f, 115f), new Vector3(3.3f, 80.4f, 240f), new Vector3(3.4f, 2.8f, 200f), 1.7f, 7.6f);
            sig = Add("シグ", VillagerStyle.Bard, Story.Sig, new Vector3(-3.4f, -5.2f, 75f), new Vector3(3.3f, 77.4f, 245f), new Vector3(-2f, -2.9f, 165f), -0.1f, 7.9f);

            // 月の谷の手前で、糸に つかまっている シグ
            sigBound = MakeNPC("シグ", ModelFactory.CocoonBard(), CocoonPos, 245f, Story.SigBound);
            sigBound.Fixed = true;
            sigBound.PromptHeight = 1.02f;
            sigBound.GetComponent<CapsuleCollider>().center = Vector3.zero;

            // 村の 語り部（ゆりいすに すわっている）
            var yona = MakeNPC("ヨナばあさん", ModelFactory.Villager(VillagerStyle.Storyteller), Ground(YonaSeat.x, YonaSeat.y), YonaSeat.z, Story.Yona);
            yona.Fixed = true;

            foreach (var v in villagers)
                if (v.DisplayName == "マーサ" || v.DisplayName == "トム") v.Quiet = true;
        }

        void PlaceCast()
        {
            var q = Game.Quest;
            foreach (var r in cast)
            {
                Vector3 s = q.Finished ? r.party : q.Step == QuestStep.King ? r.gate : r.home;
                if (r.npc == sig && q.Step == QuestStep.ReportSig) s = new Vector3(38f, 61.8f, 240f); // 糸から 助けだされた ところ
                r.npc.StandAt(Ground(s.x, s.y), s.z);
            }
            bool bound = q.Step == QuestStep.Spider;
            if (sig == null) return;
            sig.gameObject.SetActive(!bound);
            sigBound.gameObject.SetActive(bound);
        }

        /// <summary>エンディングで、村の人と 旅で出会った人たちが 勇者を囲む。</summary>
        public void GatherVillagers()
        {
            Vector2[] spots = { new Vector2(0f, 5f), new Vector2(-1.8f, 5.2f), new Vector2(1.8f, 5.2f), new Vector2(-2.9f, 3.8f), new Vector2(2.9f, 3.8f), new Vector2(0.9f, 6.3f) };
            for (int i = 0; i < villagers.Count && i < spots.Length; i++) villagers[i].MoveTo(Ground(spots[i].x, spots[i].y));
            foreach (var r in cast) r.npc.MoveTo(Ground(r.ending.x, r.ending.y));
        }

        public void ReturnVillagers()
        {
            foreach (var v in villagers) v.GoBack();
            foreach (var r in cast) r.npc.GoBack();
        }
    }
}
