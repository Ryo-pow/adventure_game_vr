namespace StarwindVR
{
    /// <summary>モンスターの こわさ の段階。出会い方・倒し方の演出が変わる。</summary>
    public enum MonsterTier
    {
        Cute,   // かわいい：倒すのではなく、なだめて帰ってもらう
        Weak,   // よわそう：すぐに にげ帰る
        Spooky, // ちょっと こわい
        Scary,  // こわい
        Strong, // つよそう：世界のはしに いる強敵
        Boss,   // 中ボス・ボス・ラスボス
    }

    public class EnemyDef
    {
        public EnemyKind kind;
        public MonsterTier tier;
        public string name;
        public int hp, atk, def, exp, gold;
        public float speed, aggro, attackRange, windup, recover, lunge;
        public float hover, radius, height, leash = 24f;
        public bool flying, staggerable = true;
        /// <summary>倒すのではなく、おうちに帰ってもらう相手か</summary>
        public bool Gentle => tier == MonsterTier.Cute || tier == MonsterTier.Weak;

        // --- 遠距離攻撃（shot が None なら使わない） ---
        public ShotStyle shot;
        public float shotRange, shotInterval = 3f, shotSpeed = 7f, shotSize = 0.3f;
        public float keepDistance; // これより近づかない
    }

    /// <summary>モンスターのステータス表。バランス調整はここ。</summary>
    public static class EnemyDefs
    {
        public static EnemyDef Get(EnemyKind k)
        {
            switch (k)
            {
                // ---------- かわいい ----------
                case EnemyKind.MochiRabbit:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "もちうさ", hp = 10, atk = 5, def = 0, exp = 3, gold = 2,
                        speed = 1.6f, aggro = 7f, attackRange = 1.2f, windup = 1.1f, recover = 1.4f, lunge = 1.3f,
                        radius = 0.36f, height = 0.75f,
                    };
                case EnemyKind.Chick:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "ひよまる", hp = 8, atk = 5, def = 0, exp = 3, gold = 3,
                        speed = 1.7f, aggro = 7f, attackRange = 1.1f, windup = 1.0f, recover = 1.3f, lunge = 1.1f,
                        radius = 0.32f, height = 0.7f,
                    };
                case EnemyKind.Mushroom:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "マッシュボウ", hp = 14, atk = 7, def = 2, exp = 4, gold = 3,
                        speed = 1.3f, aggro = 8f, attackRange = 1.3f, windup = 0.9f, recover = 1.2f, lunge = 1.2f,
                        radius = 0.36f, height = 0.85f,
                    };

                case EnemyKind.Sheep:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "もこひつじ", hp = 16, atk = 6, def = 1, exp = 4, gold = 4,
                        speed = 1.2f, aggro = 6f, attackRange = 1.3f, windup = 1.2f, recover = 1.6f, lunge = 1.5f,
                        radius = 0.42f, height = 0.85f,
                    };
                case EnemyKind.Penguin:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "ゆきペン", hp = 12, atk = 6, def = 1, exp = 4, gold = 3,
                        speed = 1.5f, aggro = 7f, attackRange = 1.2f, windup = 1.0f, recover = 1.4f, lunge = 1.8f, // おなかで すべってくる
                        radius = 0.32f, height = 0.85f,
                    };
                case EnemyKind.StarJelly:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Cute, name = "ほしくらげ", hp = 12, atk = 6, def = 0, exp = 5, gold = 4,
                        speed = 1.1f, aggro = 7f, attackRange = 1.2f, windup = 1.1f, recover = 1.4f, lunge = 1.0f,
                        hover = 0.45f, radius = 0.34f, height = 1.0f, flying = true,
                    };

                // ---------- よわそう ----------
                case EnemyKind.Acorn:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Weak, name = "どんぐりん", hp = 6, atk = 5, def = 0, exp = 2, gold = 2,
                        speed = 1.8f, aggro = 5f, attackRange = 1.1f, windup = 1.2f, recover = 1.8f, lunge = 0.8f,
                        radius = 0.3f, height = 0.75f,
                    };
                case EnemyKind.Snail:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Weak, name = "のろかたつ", hp = 9, atk = 5, def = 4, exp = 3, gold = 3,
                        speed = 0.45f, aggro = 5f, attackRange = 1.1f, windup = 1.5f, recover = 2.0f, lunge = 0.4f,
                        radius = 0.38f, height = 0.7f,
                    };
                case EnemyKind.Scarecrow:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Weak, name = "ぼろかかし", hp = 11, atk = 6, def = 0, exp = 4, gold = 4,
                        speed = 1.0f, aggro = 6f, attackRange = 1.4f, windup = 1.3f, recover = 1.9f, lunge = 0.5f,
                        radius = 0.28f, height = 1.5f,
                    };

                // ---------- ちょっと こわい ----------
                case EnemyKind.FangBat:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Spooky, name = "キバコウモリ", hp = 16, atk = 9, def = 1, exp = 6, gold = 5,
                        speed = 2.2f, aggro = 11f, attackRange = 1.4f, windup = 0.7f, recover = 1.0f, lunge = 1.6f,
                        hover = 1.3f, radius = 0.3f, height = 0.5f, flying = true,
                    };
                case EnemyKind.Ghost:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Spooky, name = "ゆらりび", hp = 22, atk = 11, def = 3, exp = 10, gold = 9,
                        speed = 1.4f, aggro = 13f, attackRange = 1.2f, windup = 1.0f, recover = 1.2f, lunge = 0.4f,
                        hover = 0.25f, radius = 0.34f, height = 1.25f, flying = true,
                        shot = ShotStyle.Spirit, shotRange = 9f, shotInterval = 3.2f, shotSpeed = 5.5f, shotSize = 0.3f, keepDistance = 4.5f,
                    };
                case EnemyKind.Goblin:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Spooky, name = "ゴブリン", hp = 30, atk = 13, def = 5, exp = 13, gold = 11,
                        speed = 1.8f, aggro = 11f, attackRange = 1.6f, windup = 0.85f, recover = 1.1f, lunge = 0.8f,
                        radius = 0.35f, height = 1.4f,
                    };

                // ---------- こわい ----------
                case EnemyKind.ShadowWolf:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Scary, name = "かげオオカミ", hp = 42, atk = 17, def = 7, exp = 22, gold = 16,
                        speed = 3.0f, aggro = 14f, attackRange = 1.9f, windup = 0.6f, recover = 1.0f, lunge = 2.2f,
                        radius = 0.45f, height = 1.2f,
                    };
                case EnemyKind.Skeleton:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Scary, name = "ほねのけんし", hp = 52, atk = 19, def = 8, exp = 28, gold = 22,
                        speed = 1.5f, aggro = 12f, attackRange = 2.0f, windup = 0.75f, recover = 1.1f, lunge = 1.0f,
                        radius = 0.35f, height = 1.8f,
                    };

                // ---------- つよそう ----------
                case EnemyKind.DarkArmor:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Strong, name = "やみよろい", hp = 130, atk = 31, def = 18, exp = 62, gold = 46,
                        speed = 1.5f, aggro = 12f, attackRange = 2.5f, windup = 0.85f, recover = 1.2f, lunge = 1.2f,
                        radius = 0.45f, height = 2.3f, staggerable = false,
                    };
                case EnemyKind.Scorpion:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Strong, name = "ようがんサソリ", hp = 110, atk = 29, def = 15, exp = 55, gold = 38,
                        speed = 2.4f, aggro = 12f, attackRange = 2.6f, windup = 0.75f, recover = 1.2f, lunge = 1.4f,
                        radius = 0.75f, height = 1.2f,
                        shot = ShotStyle.Flame, shotRange = 10f, shotInterval = 5f, shotSpeed = 8f, shotSize = 0.35f,
                    };
                case EnemyKind.Minotaur:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Strong, name = "あばれミノス", hp = 150, atk = 34, def = 11, exp = 68, gold = 50,
                        speed = 2.7f, aggro = 13f, attackRange = 2.7f, windup = 1.0f, recover = 1.6f, lunge = 2.6f, // とっしんしながら 斧をふる
                        radius = 0.6f, height = 2.5f, staggerable = false,
                    };
                case EnemyKind.CursedTree:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Strong, name = "のろいのき", hp = 160, atk = 30, def = 12, exp = 58, gold = 36,
                        speed = 0.8f, aggro = 9f, attackRange = 2.6f, windup = 1.1f, recover = 1.5f, lunge = 0.3f,
                        radius = 0.55f, height = 2.8f, staggerable = false,
                        shot = ShotStyle.Spirit, shotRange = 9f, shotInterval = 4f, shotSpeed = 6f, shotSize = 0.35f,
                    };

                // ---------- 中ボス ----------
                case EnemyKind.Ogre:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "ヒトツメオーガ", hp = 230, atk = 21, def = 7, exp = 70, gold = 90,
                        speed = 1.5f, aggro = 12f, attackRange = 3.0f, windup = 1.2f, recover = 1.7f, lunge = 1.0f,
                        radius = 0.8f, height = 2.9f, staggerable = false, leash = 18f,
                    };
                case EnemyKind.Golem:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "いわゴーレム", hp = 290, atk = 23, def = 9, exp = 80, gold = 100,
                        speed = 1.0f, aggro = 12f, attackRange = 2.9f, windup = 1.35f, recover = 1.9f, lunge = 0.6f,
                        radius = 1.0f, height = 3.2f, staggerable = false, leash = 18f,
                        shot = ShotStyle.Rock, shotRange = 13f, shotInterval = 5f, shotSpeed = 8f, shotSize = 0.7f,
                    };

                case EnemyKind.SpiderQueen:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "よるぐもの女王", hp = 820, atk = 33, def = 14, exp = 420, gold = 220,
                        speed = 2.6f, aggro = 14f, attackRange = 3.4f, windup = 1.0f, recover = 1.4f, lunge = 1.6f,
                        radius = 1.0f, height = 2.4f, staggerable = false, leash = 40f,
                    };
                case EnemyKind.Spiderling:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Scary, name = "こぐも", hp = 30, atk = 20, def = 4, exp = 8, gold = 4,
                        speed = 2.0f, aggro = 30f, attackRange = 1.3f, windup = 0.8f, recover = 1.4f, lunge = 1.2f, leash = 40f,
                        radius = 0.35f, height = 0.7f,
                    };
                case EnemyKind.Sorcerer:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "まどうしゼルグ", hp = 880, atk = 36, def = 11, exp = 420, gold = 220,
                        speed = 1.4f, aggro = 14f, attackRange = 2.6f, windup = 1.0f, recover = 1.7f, lunge = 0.5f,
                        hover = 0.2f, radius = 0.55f, height = 2.5f, flying = true, staggerable = false, leash = 40f,
                    };

                // ---------- ラスボス ----------
                case EnemyKind.NightKing:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "常夜の王 ノクターン", hp = 1250, atk = 38, def = 16, exp = 0, gold = 0,
                        speed = 2.2f, aggro = 40f, attackRange = 3.2f, windup = 0.95f, recover = 1.2f, lunge = 1.5f,
                        hover = 0.1f, radius = 0.6f, height = 3.4f, flying = true, staggerable = false, leash = 60f,
                    };
                case EnemyKind.NightEmperor:
                    return new EnemyDef
                    {
                        kind = k, tier = MonsterTier.Boss, name = "終夜竜皇 ノクターン・ゼロ", hp = 2000, atk = 42, def = 18, exp = 1500, gold = 999,
                        speed = 1.1f, aggro = 40f, attackRange = 5.5f, windup = 1.15f, recover = 1.4f, lunge = 0f,
                        radius = 1.8f, height = 5.4f, staggerable = false, leash = 60f,
                    };

                // ---------- 竜 ----------
                default:
                    return new EnemyDef
                    {
                        kind = EnemyKind.EmberDrake, tier = MonsterTier.Boss, name = "エンバードレイク", hp = 520, atk = 24, def = 10, exp = 600, gold = 300,
                        speed = 1.4f, aggro = 22f, attackRange = 6f, windup = 1.1f, recover = 1.3f, lunge = 1.5f,
                        radius = 1.1f, height = 3.6f, staggerable = false, leash = 40f,
                    };
            }
        }
    }
}
