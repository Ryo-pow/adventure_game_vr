using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace StarwindVR.EditorTools
{
    /// <summary>
    /// メニュー「Starwind」からプロジェクトの準備を行う。
    ///  1. Meta Quest 向けのビルド設定 + マテリアル + シーン作成（まとめて実行）
    ///  2. マテリアルだけ作成
    ///  3. シーンだけ作成
    ///  4. コードで作ったモデルを Prefab / メッシュアセットとして書き出す
    ///  章をためす：えらんだ章の はじめから再生できるように、セーブデータを置きかえる
    /// </summary>
    public static class StarwindSetup
    {
        const string Root = "Assets/Starwind";
        const string ScenePath = Root + "/Scenes/Main.unity";

        [MenuItem("Starwind/1. Meta Quest 向けにまとめてセットアップ", priority = 1)]
        public static void SetupAll()
        {
            ConfigurePlayerSettings();
            CreateMaterials();
            CreateScene();
            EditorUtility.DisplayDialog("Starwind",
                "セットアップが完了しました。\n\n" +
                "残りの手順（README 参照）:\n" +
                "・Project Settings > XR Plug-in Management の Android タブで OpenXR をオン\n" +
                "・OpenXR > Feature Groups で Meta Quest Support をオン\n" +
                "・Interaction Profiles に Oculus Touch Controller Profile（と Meta Quest Touch Plus）を追加\n\n" +
                "▶ 再生ボタンでエディタ上でも遊べます（WASD + マウス）。", "OK");
        }

        [MenuItem("Starwind/ビルド設定だけ適用（Android / Quest）", priority = 20)]
        public static void ConfigurePlayerSettings()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);

            PlayerSettings.companyName = "StarwindDev";
            PlayerSettings.productName = "Starwind Quest VR";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.starwinddev.starwindquestvr");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel32;
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.Vulkan });
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
            Debug.Log("[Starwind] Android / Quest 向けのプレイヤー設定を適用しました。");
        }

        [MenuItem("Starwind/2. マテリアルを作成", priority = 2)]
        public static void CreateMaterials()
        {
            EnsureFolder(Root + "/Resources/Materials");
            EnsureFolder(Root + "/Resources/Fonts");
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null)
            {
                Debug.LogError("[Starwind] URP の Lit シェーダーが見つかりません。Universal 3D テンプレートでプロジェクトを作成してください。");
                return;
            }
            MakeMat("StarwindLit", lit, false);
            MakeMat("StarwindGlow", lit, true);
            AssetDatabase.SaveAssets();
            Debug.Log("[Starwind] マテリアルを作成しました。");
        }

        static void MakeMat(string name, Shader sh, bool glow)
        {
            string path = $"{Root}/Resources/Materials/{name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(sh);
                AssetDatabase.CreateAsset(m, path);
            }
            m.shader = sh;
            m.SetFloat("_Smoothness", 0.15f);
            if (glow)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", Color.white);
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            EditorUtility.SetDirty(m);
        }

        [MenuItem("Starwind/3. ゲームシーンを作成", priority = 3)]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureFolder(Root + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("StarwindGame").AddComponent<GameManager>();

            // フォグなどをシーンに保存しておくと、ビルド時に必要なシェーダーが残る
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = World.SkyColor;
            RenderSettings.fogStartDistance = 45f;
            RenderSettings.fogEndDistance = 170f;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.skybox = null;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("[Starwind] シーンを作成しました: " + ScenePath);
        }

        [MenuItem("Starwind/4. モデルをPrefabとして書き出す", priority = 4)]
        public static void BakeModels()
        {
            string dir = Root + "/Models";
            EnsureFolder(dir + "/Meshes");
            EnsureFolder(dir + "/Materials");

            var list = new List<(string name, GameObject go)>();
            void Model(string name, GameObject go) => list.Add((name, go));
            void Prop(string name, System.Action<ModelBuilder> build) => Model("Prop_" + name, Props(build));
            Vector3 o = Vector3.zero;
            Color Hex(string c) => ModelFactory.H(c);

            // --- 主人公と装備 ---
            Model("Hero_Torso", ModelFactory.HeroTorso());
            Model("Hero_Head", ModelFactory.HeroHead());
            Model("Weapon_Sword_Copper", ModelFactory.Sword(0));
            Model("Weapon_Sword_Steel", ModelFactory.Sword(1));
            Model("Weapon_Sword_Silver", ModelFactory.Sword(2));
            Model("Weapon_Sword_Starwind", ModelFactory.Sword(3));
            Model("Shield_Wood", ModelFactory.Shield(0));
            Model("Shield_Iron", ModelFactory.Shield(1));

            // --- 人物と 案内役 ---
            Model("NPC_Elder", ModelFactory.Villager(VillagerStyle.Elder));
            Model("NPC_Innkeeper", ModelFactory.Villager(VillagerStyle.Innkeeper));
            Model("NPC_Shopkeeper", ModelFactory.Villager(VillagerStyle.Shopkeeper));
            Model("NPC_Girl", ModelFactory.Villager(VillagerStyle.Girl));
            Model("NPC_Man", ModelFactory.Villager(VillagerStyle.Man));
            Model("NPC_Guard", ModelFactory.Villager(VillagerStyle.Guard));
            Model("NPC_Storyteller", ModelFactory.Villager(VillagerStyle.Storyteller));
            Model("NPC_Priestess", ModelFactory.Villager(VillagerStyle.Priestess));
            Model("NPC_Farmer", ModelFactory.Villager(VillagerStyle.Farmer));
            Model("NPC_Lumberjack", ModelFactory.Villager(VillagerStyle.Lumberjack));
            Model("NPC_Scholar", ModelFactory.Villager(VillagerStyle.Scholar));
            Model("NPC_Knight", ModelFactory.Villager(VillagerStyle.Knight));
            Model("NPC_Bard", ModelFactory.Villager(VillagerStyle.Bard));
            Model("NPC_Bard_Cocoon", ModelFactory.CocoonBard());
            Model("NPC_SunPriest", ModelFactory.Villager(VillagerStyle.SunPriest));
            Model("Guide_CometFox", ModelFactory.CometFox());
            Model("Guide_Arrow", ModelFactory.GuideArrow());
            Model("Guide_MapPin", ModelFactory.MapPin(Hex("FFC93A")));
            Model("Guide_MarkMain", ModelFactory.NewsMark(true));
            Model("Guide_MarkTalk", ModelFactory.NewsMark(false));

            // --- モンスターは全種類（例：Monster_1_Cute_MochiRabbit） ---
            foreach (EnemyKind k in System.Enum.GetValues(typeof(EnemyKind)))
            {
                var tier = EnemyDefs.Get(k).tier;
                Model($"Monster_{(int)tier + 1}_{tier}_{k}", ModelFactory.Creature(k));
            }

            // --- 物語の品 ---
            Model("Prop_Chest", ModelFactory.Chest(out _));
            Model("Prop_SwordAltar", ModelFactory.SwordAltar());
            Model("Prop_Mirror", ModelFactory.MirrorFrame(1.6f, 2.25f, 2.7f));
            Model("Prop_StarCrystal", ModelFactory.StarCrystal());
            Model("Prop_MoonKey", ModelFactory.KeyModel(true));
            Model("Prop_SunKey", ModelFactory.KeyModel(false));
            Model("Prop_NightGate", ModelFactory.NightGate());

            // --- 道案内 ---
            Model("Prop_MapBoard", ModelFactory.MapBoard());
            Model("Prop_Signpost", ModelFactory.Signpost(out _));
            Prop("ArrowSign", m =>
            {
                ModelFactory.ArrowPost(m, o, 2f);
                ModelFactory.ArrowBoard(m, Vector3.up * 1.75f, 20f, ModelFactory.PlaceColor(Place.Forest));
                ModelFactory.ArrowBoard(m, Vector3.up * 1.35f, 200f, ModelFactory.PlaceColor(Place.Village));
            });
            Prop("DangerSign", m => ModelFactory.DangerSign(m, o, 0f));
            Prop("GuideStone", m => ModelFactory.GuideStone(m, m, o, 0));
            for (int i = 0; i < 5; i++)
            {
                int motif = i;
                Prop("StoryTablet_" + (i + 1), m => ModelFactory.StoryTablet(m, o, 0f, motif));
            }

            // --- 村 ---
            Prop("House", m => ModelFactory.House(m, o, 0f, Hex("E8D8B0"), Hex("B5452E"), 5.5f, 4.5f, 2.8f));
            Prop("Well", m => ModelFactory.Well(m, o));
            Prop("Lamp", m => ModelFactory.Lamp(m, o));
            Prop("Crate", m => ModelFactory.Crate(m, o, 0f));
            Prop("Barrel", m => ModelFactory.Barrel(m, o));
            Prop("Sack", m => ModelFactory.Sack(m, o));
            Prop("Cart", m => ModelFactory.Cart(m, o, 0f, false));
            Prop("Cart_Broken", m => ModelFactory.Cart(m, o, 0f, true));
            Prop("Bench", m => ModelFactory.Bench(m, o, 0f));
            Prop("RockingChair", m => ModelFactory.RockingChair(m, o, 0f));
            Prop("Ladder", m => ModelFactory.Ladder(m, o, 0f, 2.6f, 15f));
            Prop("Stall_1", m => ModelFactory.Stall(m, o, 0f, Hex("C0504D"), 0));
            Prop("Stall_2", m => ModelFactory.Stall(m, o, 0f, Hex("3D6BA8"), 1));
            Prop("Sign_Inn", m => ModelFactory.ShopSign(m, o, 0f, true));
            Prop("Sign_Shop", m => ModelFactory.ShopSign(m, o, 0f, false));
            Prop("Laundry", m => ModelFactory.Laundry(m, new Vector3(-1.6f, 0f, 0f), new Vector3(1.6f, 0f, 0f)));
            Prop("FlowerBed", m => ModelFactory.FlowerBed(m, o, 1f, 0));
            Prop("Garland", m => ModelFactory.Garland(m, new Vector3(-3f, 2.6f, 0f), new Vector3(3f, 2.6f, 0f)));
            Prop("FeastTable", m => ModelFactory.FeastTable(m, o, 0f));

            // --- はたけと りんごの おか ---
            for (int i = 0; i < 3; i++)
            {
                int kind = i;
                Prop("Crops_" + (i + 1), m => ModelFactory.CropRow(m, new Vector3(-2f, 0f, 0f), new Vector3(2f, 0f, 0f), kind, false));
            }
            Prop("Crops_Raided", m => ModelFactory.CropRow(m, new Vector3(-2f, 0f, 0f), new Vector3(2f, 0f, 0f), 0, true));
            Prop("Carrot", m => ModelFactory.Carrot(m, o, 0f, true));
            Prop("ScarecrowPole", m => ModelFactory.EmptyScarecrowPole(m, o, 0f));
            Prop("HayBale", m => ModelFactory.HayBale(m, o, 0f));
            Prop("AppleTree", m => ModelFactory.AppleTree(m, o, 0f, 1f));
            Prop("AppleBasket", m => ModelFactory.AppleBasket(m, o, true));
            Prop("Burrow", m => ModelFactory.Burrow(m, o, 0f, 1f));

            // --- 旅先 ---
            Prop("Campfire", m => ModelFactory.Campfire(m, o));
            Model("Prop_Flame", ModelFactory.Flame(1f, Hex("FF8A2B"), Hex("FFE08A")));
            Prop("Tent", m => ModelFactory.Tent(m, o, 0f, Hex("7A4A2E")));
            Prop("LogPile", m => ModelFactory.LogPile(m, o, 0f));
            Prop("Stump", m => ModelFactory.Stump(m, o, 0f, true));
            Prop("SnappedTree", m => ModelFactory.SnappedTree(m, o, 0f));
            Prop("Footprint", m => ModelFactory.Footprint(m, o, 0f, true, 1f));
            Prop("ClawMarks", m => ModelFactory.ClawMarks(m, o, 0f, 1f));
            Prop("SkullTotem", m => ModelFactory.SkullTotem(m, o, 0f, 1f));
            Prop("GlowShroom", m => ModelFactory.GlowShroom(m, o, 0, 1f));
            Prop("Reeds", m => ModelFactory.Reeds(m, o, 0));
            Prop("GoblinCamp", m => ModelFactory.GoblinCamp(m, o, 0f));
            Prop("GolemStatue", m => ModelFactory.GolemStatue(m, o, 0f, true));
            Prop("GolemStatue_Empty", m => ModelFactory.GolemStatue(m, o, 0f, false));
            Prop("RuinArch", m => ModelFactory.RuinArch(m, o, 0f, 5f, Hex("9A9A92"), Hex("74746E")));
            Prop("DigSite", m => ModelFactory.DigSite(m, o, 0f));
            Prop("ScholarDesk", m => ModelFactory.ScholarDesk(m, o, 0f));
            Prop("Barricade", m => ModelFactory.Barricade(m, o, 0f, 3f));
            Prop("WeaponRack", m => ModelFactory.WeaponRack(m, o, 0f));
            Prop("WatchTower", m => ModelFactory.WatchTower(m, o, 0f, Hex("2C5FA8")));
            Prop("TorchStand", m => ModelFactory.TorchStand(m, o));
            Prop("Brazier", m => ModelFactory.Brazier(m, o, Hex("9C8458")));
            Prop("StuckSword", m => ModelFactory.StuckSword(m, o, 0f, 12f));
            Prop("LostShield", m => ModelFactory.LostShield(m, o, 0f));
            Prop("LostHelmet", m => ModelFactory.LostHelmet(m, o, 0f));
            Prop("Cairn", m => ModelFactory.Cairn(m, o, 0f));
            Prop("CharredTree", m => ModelFactory.CharredTree(m, o, 0f, 1f));
            Prop("ScorchMark", m => ModelFactory.ScorchMark(m, o, 0f, 1f, true));
            Prop("TreasureHoard", m => ModelFactory.TreasureHoard(m, o, 0f, 1f));
            Prop("SunStatue", m => ModelFactory.SunStatue(m, o, 0f));

            // --- 自然 ---
            Prop("Tree", m => ModelFactory.Tree(m, o, 0f, 1f, 0));
            Prop("Pine", m => ModelFactory.Tree(m, o, 0f, 1f, 1));
            Prop("Rock", m => ModelFactory.Rock(m, o, 0f, 1f, 0));
            Prop("Bush", m => ModelFactory.Bush(m, o, 1f, 0));
            Prop("Pillar", m => ModelFactory.Pillar(m, o, 0f, 4.2f, false));

            try
            {
                // 色見本は、モデルを全部 組み立てて 使う色が出そろってから保存する
                var palette = SavePalette(dir + "/Materials");
                for (int i = 0; i < list.Count; i++)
                {
                    var (name, go) = list[i];
                    EditorUtility.DisplayProgressBar("Starwind", $"{name} を 書き出しています…", i / (float)list.Count);
                    SaveAssets(go, name, dir, palette);
                    PrefabUtility.SaveAsPrefabAsset(go, $"{dir}/{name}.prefab");
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                foreach (var m in list) Object.DestroyImmediate(m.go);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Starwind", $"{list.Count} 個のモデルを {dir} に書き出しました。", "OK");
        }

        static GameObject Props(System.Action<ModelBuilder> build)
        {
            var mb = new ModelBuilder();
            build(mb);
            return mb.Build("Prop");
        }

        /// <summary>色見本（絵 2 枚と マテリアル）を保存する。</summary>
        static Material SavePalette(string dir)
        {
            var src = MaterialLibrary.Palette;
            var asset = SaveCopy(src, $"{dir}/{src.name}.mat");
            foreach (string slot in new[] { "_BaseMap", "_MainTex", "_EmissionMap" })
                if (src.HasProperty(slot) && src.GetTexture(slot) is Texture2D tex)
                    asset.SetTexture(slot, SaveCopy(tex, $"{dir}/{tex.name}.asset"));
            EditorUtility.SetDirty(asset);
            return asset;
        }

        static void SaveAssets(GameObject go, string name, string dir, Material palette)
        {
            int i = 0;
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = mf.sharedMesh;
                if (mesh == null || AssetDatabase.Contains(mesh)) continue;
                mf.sharedMesh = SaveCopy(mesh, $"{dir}/Meshes/{name}_{i++}_{mf.gameObject.name}.asset");
            }
            foreach (var mr in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = mr.sharedMaterials;
                for (int k = 0; k < mats.Length; k++)
                {
                    var m = mats[k];
                    if (m == null || AssetDatabase.Contains(m)) continue;
                    mats[k] = m == MaterialLibrary.Palette ? palette : SaveCopy(m, $"{dir}/Materials/{m.name}.mat");
                }
                mr.sharedMaterials = mats;
            }
        }

        /// <summary>写しをアセットにする。もう あれば 中身だけ 入れかえるので、使っている場所の参照は切れない。</summary>
        static T SaveCopy<T>(T src, string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = Object.Instantiate(src);
                AssetDatabase.CreateAsset(asset, path);
            }
            else EditorUtility.CopySerialized(src, asset);
            asset.name = System.IO.Path.GetFileNameWithoutExtension(path);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        // =====================================================================
        // 章をためす（えらんだあと 再生して「つづきから」）
        // =====================================================================

        const string TryMenu = "Starwind/章をためす/";

        [MenuItem(TryMenu + "第1章　はじまりの 剣", priority = 30)] static void Try1() => TryChapter(1);
        [MenuItem(TryMenu + "第2章　もふもふ そうげんの なぞ", priority = 31)] static void Try2() => TryChapter(2);
        [MenuItem(TryMenu + "第3章　かげの森の きょじん", priority = 32)] static void Try3() => TryChapter(3);
        [MenuItem(TryMenu + "第4章　めざめた 石の ばんにん", priority = 33)] static void Try4() => TryChapter(4);
        [MenuItem(TryMenu + "第5章　ふういんの 竜", priority = 34)] static void Try5() => TryChapter(5);
        [MenuItem(TryMenu + "第6章　きえた うたびと", priority = 35)] static void Try6() => TryChapter(6);
        [MenuItem(TryMenu + "第7章　うばわれた 太陽", priority = 36)] static void Try7() => TryChapter(7);
        [MenuItem(TryMenu + "最終章　とこよの おう", priority = 37)] static void Try8() => TryChapter(8);

        /// <summary>その章に ちょうどよい強さで、章の はじまりのセーブデータを作る。</summary>
        public static void TryChapter(int number)
        {
            var c = Chapters.Get(number);
            if (Application.isPlaying)
            {
                EditorUtility.DisplayDialog("Starwind", "再生を止めてから えらんでください。", "OK");
                return;
            }
            int level = Mathf.Max(1, c.level);
            if (!EditorUtility.DisplayDialog("Starwind", $"いまのセーブデータを、{c.FullName} の はじめ（レベル{level}）に 置きかえます。", "置きかえる", "やめる")) return;
            SaveSystem.Write(new SaveData
            {
                level = level,
                exp = PlayerStats.ExpFor(level),
                gold = 40 * number,
                potions = 5,
                weaponTier = number >= 8 ? 3 : number >= 5 ? 2 : 0,
                shieldTier = number >= 4 ? 1 : 0,
                step = (int)c.first,
                opened = Chapters.All.Length, // ゲームの中の「章を えらぶ」でも、すべての章を えらべるようにする
                startLevel = level,
            });
            Debug.Log($"[Starwind] {c.FullName} から遊べます。再生して「つづきから」を えらんでください。");
        }

        [MenuItem("Starwind/セーブデータを消去", priority = 50)]
        public static void DeleteSave()
        {
            SaveSystem.Delete();
            Debug.Log("[Starwind] セーブデータを消去しました。");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
        }
    }
}
