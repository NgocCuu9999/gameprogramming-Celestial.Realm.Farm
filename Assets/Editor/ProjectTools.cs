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
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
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
            PlayerSettings.bundleVersion = "3.0.0";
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
            if (index == 1) GardenScene.Build(landscape, bg);
            else if (index == 0) new GameObject("Main Menu", typeof(MainMenu));
            else new GameObject("Result Screen", typeof(ResultScreen));
            if (!EditorSceneManager.SaveScene(scene, Scenes[index]))
                throw new BuildFailedException("Cannot save scene " + Scenes[index]);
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
                // Unity keeps scenes from the last build, even broken ones. A player is always made from scratch.
                options = BuildOptions.StrictMode | BuildOptions.CleanBuildCache,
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
            // Unity only warns about a scene that has lost its scripts. The player would then start with an empty menu.
            if (report.steps.SelectMany(step => step.messages).Any(m => m.content.Contains("no valid script is attached")))
                throw new BuildFailedException("A scene has lost a script. Let Unity import the project again, then repeat the build.");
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
