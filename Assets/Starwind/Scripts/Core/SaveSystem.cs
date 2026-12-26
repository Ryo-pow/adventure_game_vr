using UnityEngine;

namespace StarwindVR
{
    [System.Serializable]
    public class SaveData
    {
        public int level = 1, exp, gold = 30, potions = 2, weaponTier, shieldTier, chestMask;
        public int step, cuteCount, met;
        public int opened = 1;              // いちばん先まで進んだ章
        public int startLevel = 1, beaten;  // この章の記録
        public float seconds;
    }

    /// <summary>冒険の記録（PlayerPrefs に JSON で保存）。</summary>
    public static class SaveSystem
    {
        const string Key = "starwind_save_v4";
        const string OldKey = "starwind_save_v3"; // 章を組みなおす前の記録

        public static bool HasSave => PlayerPrefs.HasKey(Key) || PlayerPrefs.HasKey(OldKey);

        public static void Save()
        {
            var s = Game.Stats;
            var m = Game.Manager;
            var q = Game.Quest;
            if (s == null || m == null || q == null) return;
            Write(new SaveData
            {
                level = s.Level,
                exp = s.Exp,
                gold = s.Gold,
                potions = s.Potions,
                weaponTier = s.WeaponTier,
                shieldTier = s.ShieldTier,
                chestMask = m.ChestMask,
                step = (int)q.Step,
                cuteCount = q.CuteCount,
                met = (int)q.Met,
                opened = q.Opened,
                startLevel = q.Record.startLevel,
                beaten = q.Record.beaten,
                seconds = q.Record.seconds,
            });
        }

        public static void Write(SaveData d)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(d));
            PlayerPrefs.Save();
        }

        public static SaveData Load()
        {
            try
            {
                if (PlayerPrefs.HasKey(Key)) return JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
                if (PlayerPrefs.HasKey(OldKey)) return Convert(JsonUtility.FromJson<OldSave>(PlayerPrefs.GetString(OldKey)));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[Starwind] ぼうけんの きろくを よみこめませんでした: " + e.Message);
            }
            return null;
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.DeleteKey(OldKey);
            PlayerPrefs.Save();
        }

        // =====================================================================
        // むかしの記録の 引きつぎ
        // =====================================================================

        [System.Serializable]
        class OldSave
        {
            public int level = 1, exp, gold = 30, potions = 2, weaponTier, shieldTier, chestMask;
            public int step, cuteCount, met;
            public bool forestOrb, stoneOrb, moonKey, sunKey;
        }

        /// <summary>2 つのオーブ・2 つのカギが 1 つの章だったころの記録を、いまの章の はじまりに 置きかえる。</summary>
        static SaveData Convert(OldSave o)
        {
            QuestStep step;
            switch (o.step)
            {
                case 0: step = QuestStep.DrawSword; break;
                case 1: step = QuestStep.TalkElder; break;
                case 2: step = QuestStep.CalmCute; break;
                case 3: step = QuestStep.ReportElder; break;
                case 4: step = o.forestOrb ? QuestStep.Golem : QuestStep.Ogre; break;
                case 5: step = QuestStep.Drake; break;
                case 6: step = QuestStep.Crystal; break;
                case 7: step = o.moonKey ? QuestStep.Sorcerer : QuestStep.Spider; break;
                case 8: step = QuestStep.King; break;
                default: step = QuestStep.Done; break;
            }
            return new SaveData
            {
                level = o.level,
                exp = o.exp,
                gold = o.gold,
                potions = o.potions,
                weaponTier = o.weaponTier,
                shieldTier = o.shieldTier,
                chestMask = o.chestMask,
                step = (int)step,
                cuteCount = o.cuteCount,
                met = o.met,
                opened = Chapters.Of(step).number,
                startLevel = o.level,
            };
        }
    }
}
