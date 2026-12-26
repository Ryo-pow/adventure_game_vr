using UnityEngine;

namespace StarwindVR
{
    /// <summary>勇者のステータス（レベル・HP・MP・所持金・装備）。</summary>
    public class PlayerStats
    {
        // index = レベル。そのレベルになるのに必要な累計経験値
        static readonly int[] ExpTable = { 0, 0, 12, 34, 70, 125, 200, 300, 430, 600, 820, 1120, 1500, 1960, 2520, 3200 };

        /// <summary>そのレベルになったばかりの 経験値</summary>
        public static int ExpFor(int level) => ExpTable[Mathf.Clamp(level, 1, ExpTable.Length - 1)];

        public static readonly string[] WeaponNames = { "どうのつるぎ", "はがねのつるぎ", "ぎんのつるぎ", "星風の剣" };
        static readonly int[] WeaponAtk = { 0, 8, 16, 26 };
        public static readonly string[] ShieldNames = { "きのたて", "てつのたて" };
        static readonly int[] ShieldDef = { 0, 6 };

        public int Level { get; private set; } = 1;
        public int Exp { get; private set; }
        public int Gold { get; private set; } = 30;
        public int HP { get; private set; }
        public int MP { get; private set; }
        public int Potions { get; set; } = 2;
        public int WeaponTier { get; private set; }
        public int ShieldTier { get; private set; }

        public int MaxHP => 30 + (Level - 1) * 9;
        public int MaxMP => 10 + (Level - 1) * 4;
        public int Atk => 8 + (Level - 1) * 3 + WeaponAtk[WeaponTier];
        public int Def => 4 + (Level - 1) * 2 + ShieldDef[ShieldTier];
        public int MaxLevel => ExpTable.Length - 1;
        public int ExpToNext => Level >= MaxLevel ? 0 : ExpTable[Level + 1] - Exp;
        public bool KnowsHeal => Level >= 3;
        public bool KnowsMegaFlare => Level >= 6;

        public event System.Action Changed;

        public PlayerStats()
        {
            HP = MaxHP;
            MP = MaxMP;
        }

        public void Notify() => Changed?.Invoke();

        /// <returns>上がったレベル数</returns>
        public int AddExp(int amount)
        {
            if (Level >= MaxLevel) return 0;
            Exp += amount;
            int gained = 0;
            while (Level < MaxLevel && Exp >= ExpTable[Level + 1])
            {
                int oldHP = MaxHP, oldMP = MaxMP;
                Level++;
                gained++;
                HP += MaxHP - oldHP;
                MP += MaxMP - oldMP;
            }
            Notify();
            return gained;
        }

        public void AddGold(int g)
        {
            Gold = Mathf.Clamp(Gold + g, 0, 99999);
            Notify();
        }

        public bool SpendGold(int g)
        {
            if (Gold < g) return false;
            Gold -= g;
            Notify();
            return true;
        }

        public int TakeDamage(int d)
        {
            d = Mathf.Max(0, d);
            HP = Mathf.Max(0, HP - d);
            Notify();
            return d;
        }

        public int Heal(int amount)
        {
            int before = HP;
            HP = Mathf.Min(MaxHP, HP + amount);
            Notify();
            return HP - before;
        }

        public bool UseMP(int cost)
        {
            if (MP < cost) return false;
            MP -= cost;
            Notify();
            return true;
        }

        public void FullRestore()
        {
            HP = MaxHP;
            MP = MaxMP;
            Notify();
        }

        /// <summary>ひと休み：最大値の rate ぶんだけ HP と MP が回復する。</summary>
        public void Rest(float rate)
        {
            HP = Mathf.Min(MaxHP, HP + Mathf.CeilToInt(MaxHP * rate));
            MP = Mathf.Min(MaxMP, MP + Mathf.CeilToInt(MaxMP * rate));
            Notify();
        }

        public void SetWeapon(int tier)
        {
            WeaponTier = Mathf.Clamp(tier, 0, WeaponNames.Length - 1);
            Notify();
        }

        public void SetShield(int tier)
        {
            ShieldTier = Mathf.Clamp(tier, 0, ShieldNames.Length - 1);
            Notify();
        }

        public void LoadFrom(SaveData d)
        {
            Level = Mathf.Clamp(d.level, 1, MaxLevel);
            Exp = Mathf.Max(0, d.exp);
            Gold = Mathf.Max(0, d.gold);
            Potions = Mathf.Clamp(d.potions, 0, 9);
            WeaponTier = Mathf.Clamp(d.weaponTier, 0, WeaponNames.Length - 1);
            ShieldTier = Mathf.Clamp(d.shieldTier, 0, ShieldNames.Length - 1);
            HP = MaxHP;
            MP = MaxMP;
            Notify();
        }
    }
}
