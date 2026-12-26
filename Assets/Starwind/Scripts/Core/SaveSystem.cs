using UnityEngine;

namespace StarwindVR
{
    [System.Serializable]
    public class SaveData
    {
        public int level = 1, exp, gold = 30, potions = 2, weaponTier, shieldTier, chestMask;
        public int step, cuteCount, met;
        public bool forestOrb, stoneOrb, moonKey, sunKey;
    }

    /// <summary>冒険の記録（PlayerPrefs に JSON で保存）。</summary>
    public static class SaveSystem
    {
        const string Key = "starwind_save_v3";

        public static bool HasSave => PlayerPrefs.HasKey(Key);

        public static void Save()
        {
            var s = Game.Stats;
            var m = Game.Manager;
            var q = Game.Quest;
            if (s == null || m == null || q == null) return;
            var d = new SaveData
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
                forestOrb = q.ForestOrb,
                stoneOrb = q.StoneOrb,
                moonKey = q.MoonKey,
                sunKey = q.SunKey,
                met = (int)q.Met,
            };
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(d));
            PlayerPrefs.Save();
        }

        public static SaveData Load()
        {
            if (!HasSave) return null;
            try
            {
                return JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
            }
            catch
            {
                return null;
            }
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
