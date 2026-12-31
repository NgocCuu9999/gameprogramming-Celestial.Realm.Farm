using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

namespace CelestialFarm.Editor
{
    public static class ProjectTools
    {
        static readonly string[] Scenes =
        {
            "Assets/Scenes/MainMenu.unity", "Assets/Scenes/Garden.unity", "Assets/Scenes/Result.unity"
        };

        // Initial authoring tool. Normal builds consume the saved scenes and never regenerate them.
        public static void Prepare()
        {
            foreach (string dir in new[] { "Scenes", "Tiles", "Prefabs" })
                if (!AssetDatabase.IsValidFolder("Assets/" + dir)) AssetDatabase.CreateFolder("Assets", dir);
            foreach (string png in new[] { "Dawn", "Garden" })
                AssetDatabase.ImportAsset("Assets/Resources/Art/" + png + ".png", ImportAssetOptions.ForceUpdate);
            EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.celestialrealm.farm");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Standalone, ManagedStrippingLevel.Minimal);
            PlayerSettings.companyName = "CelestialRealm";
            PlayerSettings.productName = "Celestial Realm Farm";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = false;
            PlayerSettings.forceSingleInstance = true;
            PlayerSettings.SplashScreen.show = false;
            PlayerSettings.bundleVersion = "1.0.0";
            IncludeRuntimeShaders();
            AppIcon.Install();
            CreateScene(0, "Dawn");
            CreateScene(1, "Garden");
            CreateScene(2, "Dawn");
            EditorBuildSettings.scenes = Scenes.Select(path => new EditorBuildSettingsScene(path, true)).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Scenes[0]);
        }

        static void CreateScene(int index, string art)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(Landscape));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0, -10);
            var view = camera.GetComponent<Camera>();
            view.orthographic = true;
            view.orthographicSize = 4.5f;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Ui.Deep;
            view.allowHDR = false;
            view.allowMSAA = false;
            var landscape = camera.GetComponent<Landscape>();
            landscape.Garden = index == 1;
            var bg = new GameObject(art + " background", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/" + art + ".png");
            if (!bg.sprite) throw new BuildFailedException("Backdrop import failed for " + art);
            bg.sortingOrder = -200;
            Art.Size(bg, new Vector2(16, 9));
            if (index == 1) Garden(landscape);
            else if (index == 0) new GameObject("Main Menu", typeof(MainMenu));
            else new GameObject("Result Screen", typeof(ResultScreen));
            if (!EditorSceneManager.SaveScene(scene, Scenes[index]))
                throw new BuildFailedException("Cannot save scene " + Scenes[index]);
        }

        static void Garden(Landscape landscape)
        {
            var grid = new GameObject("Garden Grid", typeof(Grid)).GetComponent<Grid>();
            grid.cellSize = new Vector3(1.6f, 1.32f, 0);
            grid.transform.position = new Vector3(-.8f, -.82f, 0);
            var tiles = new GameObject("Soil", typeof(Tilemap), typeof(TilemapRenderer));
            tiles.transform.SetParent(grid.transform, false);
            var manager = new GameObject("Garden", typeof(GardenMap), typeof(GardenController));
            var map = manager.GetComponent<GardenMap>();
            map.soil = tiles.GetComponent<Tilemap>();
            map.dry = new TileBase[3];
            map.watered = new TileBase[3];
            for (int i = 0; i < 3; i++)
            {
                map.dry[i] = SoilArt.Create(false, i);
                map.watered[i] = SoilArt.Create(true, i);
            }
            for (int i = 0; i < 15; i++)
                if (i % 5 != 0 && i % 5 != 4) map.soil.SetTile(GardenMap.Cell(i), map.dry[(i + i / 5) % 3]);

            var objects = new GameObject("Solid boundaries").transform;
            Boundary(objects, "Bamboo", -7.27f, 0, 1.83f, 10);
            Boundary(objects, "Pond", 6.92f, 0, 2.46f, 10);
            Boundary(objects, "North fence", 0, 3.58f, 17, 2.49f);
            Boundary(objects, "South fence", 0, -4.11f, 17, 1.6f);
            Boundary(objects, "Herbalist house", -6.40f, 2.22f, 2.82f, 1.44f);

            var player = Actor("Herbalist", false);
            var child = new GameObject("Appearance", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
            child.transform.SetParent(player.transform, false);
            string idlePath = "Assets/Prefabs/Idle.asset";
            var idle = AssetDatabase.LoadAssetAtPath<Sprite>(idlePath);
            if (!idle)
            {
                idle = Art.Hero(0, 0);
                AssetDatabase.CreateAsset(idle, idlePath);
            }
            child.sprite = idle;
            child.sortingOrder = 100;
            player.AddComponent<PlayerMotor>().bodyArt = child;
            var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(player, "Assets/Prefabs/Herbalist.prefab", InteractionMode.AutomatedAction);
            if (!prefab) throw new BuildFailedException("Player prefab failed");
            player.transform.position = new Vector3(0, -2.67f, 0);
            var spirit = Actor("Spirit", true);
            spirit.AddComponent<Spirit>();
            var enemy = PrefabUtility.SaveAsPrefabAsset(spirit, "Assets/Prefabs/Spirit.prefab");
            UnityEngine.Object.DestroyImmediate(spirit);

            var game = manager.GetComponent<GardenController>();
            game.map = map;
            game.player = player.GetComponent<PlayerMotor>();
            game.landscape = landscape;
            game.spiritPrefab = enemy.GetComponent<Spirit>();
        }

        static GameObject Actor(string name, bool enemy)
        {
            var obj = new GameObject(name, typeof(Rigidbody2D), typeof(CircleCollider2D));
            var body = obj.GetComponent<Rigidbody2D>();
            body.gravityScale = 0;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.bodyType = enemy ? RigidbodyType2D.Kinematic : RigidbodyType2D.Dynamic;
            var hitbox = obj.GetComponent<CircleCollider2D>();
            hitbox.radius = enemy ? .36f : .23f;
            hitbox.isTrigger = enemy;
            return obj;
        }

        static void Boundary(Transform parent, string label, float x, float y, float w, float h)
        {
            var box = new GameObject(label, typeof(BoxCollider2D)).GetComponent<BoxCollider2D>();
            box.transform.SetParent(parent);
            box.transform.position = new Vector3(x, y, 0);
            box.size = new Vector2(w, h);
        }

        // The HUD is created at runtime, so scene dependency analysis alone cannot retain its shader.
        public static void IncludeRuntimeShaders()
        {
            var graphics = new SerializedObject(GraphicsSettings.GetGraphicsSettings());
            var shaders = graphics.FindProperty("m_AlwaysIncludedShaders");
            foreach (string name in new[] { "UI/Default", "Sprites/Default" })
            {
                var shader = Shader.Find(name);
                if (!shader) throw new BuildFailedException("Missing shader " + name);
                bool found = false;
                for (int i = 0; i < shaders.arraySize; i++)
                    if (shaders.GetArrayElementAtIndex(i).objectReferenceValue == shader) found = true;
                if (found) continue;
                int index = shaders.arraySize++;
                shaders.GetArrayElementAtIndex(index).objectReferenceValue = shader;
            }
            graphics.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Celestial Realm/Build Windows")]
        public static void Build() => BuildStandalone(false);

        public static void Capture() => BuildStandalone(true);

        static void BuildStandalone(bool capture)
        {
            IncludeRuntimeShaders();
            AppIcon.Install();
            string path = capture ? "Builds/Capture" : "Builds/Windows";
            Directory.CreateDirectory(path);
            var options = new BuildPlayerOptions
            {
                scenes = Scenes,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                locationPathName = path + "/CelestialRealmFarm.exe",
                options = BuildOptions.StrictMode,
                extraScriptingDefines = capture ? new[] { "CELESTIAL_CAPTURE" } : Array.Empty<string>()
            };
            // Several capture modes and window sizes can run side by side. The release stays single instance.
            // The capture player has its own name, so it never touches the window and sound settings of the game.
            bool single = PlayerSettings.forceSingleInstance;
            string product = PlayerSettings.productName;
            BuildReport report;
            try
            {
                PlayerSettings.forceSingleInstance = single && !capture;
                if (capture) PlayerSettings.productName = product + " Capture";
                report = BuildPipeline.BuildPlayer(options);
            }
            finally
            {
                PlayerSettings.forceSingleInstance = single;
                PlayerSettings.productName = product;
            }
            if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException(report.summary.result.ToString());
            // Players do not need debug symbols, and Windows scans every new file before the first start.
            foreach (string symbols in Directory.GetFiles(path + "/CelestialRealmFarm_Data/Managed", "*.pdb"))
                File.Delete(symbols);
            Directory.CreateDirectory(path + "/Licenses");
            foreach (string license in Directory.GetFiles("Docs/Licenses", "*.txt"))
                File.Copy(license, path + "/Licenses/" + Path.GetFileName(license), true);
            if (File.Exists("Docs/Choi-game.txt")) File.Copy("Docs/Choi-game.txt", path + "/HUONG-DAN.txt", true);
            Debug.Log("Build complete: " + report.summary.totalSize + " bytes, " + report.summary.totalErrors + " errors");
        }
    }
}
