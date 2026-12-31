#if CELESTIAL_CAPTURE
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Included only in the separate capture build. Runs the same controls and simulation as the player.
    // No user credentials, production profiles, or test hooks are included in the release build.
    public sealed class Showcase : MonoBehaviour
    {
        string output;
        GardenController garden;
        GameSession Session => GameSession.Current;
        bool recording, finished, active, posing, spiritShown;
        int frames;
        Texture2D image;
        RenderTexture target;
        Camera sceneCamera;
        FileStream audio;
        readonly ConcurrentBag<byte[]> buffers = new ConcurrentBag<byte[]>();
        readonly List<Task> writes = new List<Task>();
        readonly SemaphoreSlim slots = new SemaphoreSlim(6);
        RectTransform cursor;
        float highlight;
        float elapsed;
        const int Fps = 30;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            string[] args = Environment.GetCommandLineArgs();
            if (!args.Contains("-gallery") && !args.Contains("-tour")) return;
            int folder = Array.IndexOf(args, "-folder");
            string dest = Path.Combine(Application.dataPath, "..",
                folder > 0 ? args[folder + 1] : args.Contains("-tour") ? "Tour" : "Gallery");
            Directory.CreateDirectory(dest);
            GameSession.TestDirectory = Path.Combine(Path.GetTempPath(), "LDC-Capture-" + Guid.NewGuid().ToString("N"));
            var driver = new GameObject("Capture controls").AddComponent<Showcase>();
            DontDestroyOnLoad(driver);
            driver.output = dest;
            driver.recording = args.Contains("-tour");
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.logMessageReceived += driver.HandleError;
        }

        void HandleError(string condition, string trace, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
            {
                File.AppendAllText(Path.Combine(output, "failure.log"), condition + "\n" + trace);
                Application.Quit(1);
            }
        }

        void OnDestroy() => Application.logMessageReceived -= HandleError;

        IEnumerator Start()
        {
            yield return null;
            // Game time advances by a fixed step, so waiting for crops does not take real seconds.
            Application.targetFrameRate = -1;
            Time.captureFramerate = Fps;
            if (!recording) AudioListener.volume = 0;
            yield return new WaitForSeconds(.45f);
            image = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
            target = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
            target.Create();
            BindOutput();
            Debug.Log("Showcase resolution " + Screen.width + "x" + Screen.height);
            // Unused library code is left out of the built player. Both ways of hashing must have survived.
            byte[] salt = System.Text.Encoding.ASCII.GetBytes("capture check");
            Require(PasswordHash.Managed("Linh Dược", salt, 1000).SequenceEqual(
                PasswordHash.Native("Linh Dược", salt, 1000)), "Password hashing in the player");
            if (recording)
            {
                var layer = Ui.Layer("Click indicator", 600);
                layer.parent.SetParent(transform, false);
                cursor = Ui.Rect(layer, "Pointer", 0, 0, 54, 54);
                Ui.CenterPivot(cursor);
                Ui.Image(cursor, "Outer", Art.Ring, 0, 0, 54, 54, Ui.Cream);
                Ui.Image(cursor, "Focus", Art.Ring, 3, 3, 48, 48, Ui.Teal);
                Ui.Image(cursor, "Dot", Art.Circle, 20, 20, 14, 14, Ui.Gold);
                cursor.gameObject.SetActive(false);
                Directory.CreateDirectory(Path.Combine(output, "Frames"));
                audio = File.Create(Path.Combine(output, "mix.f32"));
                bool enabled = AudioRenderer.Start();
                Debug.Log("Capturing audio: " + enabled + ", rate: " + AudioSettings.outputSampleRate);
                StartCoroutine(Record());
            }

            yield return new WaitForSeconds(.24f);
            yield return Photo("01-Menu");
            yield return Hold(2.2f);
            Click("Register");
            yield return Hold(.55f);
            yield return Photo("02-Register");
            if (recording)
            {
                string secret = Guid.NewGuid().ToString("N").Substring(0, 10);
                yield return Type("Username", "ThanhVan");
                yield return Type("Password", secret);
                yield return Type("Confirm", secret);
                yield return Hold(.6f);
                yield return SignIn();
            }
            else
            {
                Click("Back");
                Click("Login");
                yield return Photo("03-Login");
                Click("Back");
                Click("Guide");
                yield return Photo("04-Guide");
                Click("Close");
                Click("Guest");
                yield return Scene("Garden");
            }

            yield return Photo("05-Garden");
            yield return Hold(2.2f);
            Click("Objectives");
            yield return Photo("06-Goals");
            yield return Hold(2.5f);
            Click("Close");
            yield return Plot(12);
            yield return Hold(.65f);
            yield return Plot(6);
            yield return Plant(1, 0);
            yield return Plant(2, 1);
            yield return Plant(3, 2);
            yield return Plant(7, 0);
            yield return Plant(11, 2);
            yield return Plant(12, 1);
            yield return Plant(13, 0);
            yield return Hold(.85f);
            yield return Photo("07-Planted");
            Click("Inventory");
            yield return Photo("08-Inventory");
            yield return Hold(2.4f);
            Click("Open shop");
            yield return Photo("09-Shop");
            yield return Hold(2);
            Click("Buy 0");
            yield return Hold(.72f);
            Click("Sell seed 0");
            yield return Hold(1.3f);
            Click("Buy 0");
            yield return Hold(.8f);
            Click("Return");

            yield return Ready(8);
            yield return Plot(8);
            yield return Ready(1);
            yield return Plot(1);
            Require(garden.State.Level >= 2, "Second level unlock");
            yield return Hold(1.5f);
            yield return Photo("10-Level");
            yield return Plant(1, 0);
            yield return Plant(8, 1);
            yield return Ready(7);
            yield return Hold(1.3f);
            Click("Wind");
            yield return new WaitForSeconds(.16f);
            yield return Photo("11-Wind");
            yield return Hold(1.4f);
            Click("Shop");
            yield return Hold(1.5f);
            Click("Sell all");
            yield return Hold(1.4f);
            Click("Expand");
            yield return Photo("12-Expanded");
            yield return Hold(1.4f);
            Click("Return");
            yield return Hold(.8f);

            while (garden.State.Level < 3 || garden.State.TotalSold + garden.State.StockCount < 12)
            {
                if (garden.State.windCooldown == 0 && garden.State.plots.Any(p => p.Stage == Stage.Ripe))
                    Click("Wind");
                if (garden.State.played > 100) throw new Exception("Timed out before completing order");
                yield return new WaitForSeconds(.22f);
            }
            yield return Hold(1.3f);
            Click("Seed 1");
            yield return Plot(0);
            yield return Plot(5);
            yield return Plot(10);
            yield return Hold(.45f);
            Click("Rain");
            yield return new WaitForSeconds(.18f);
            yield return Photo("13-Rain");
            yield return Hold(1.2f);
            yield return Photo("14-Skills");
            Click("Pause");
            yield return Photo("15-Pause");
            yield return Hold(1.3f);
            Click("Save");
            yield return Hold(.9f);
            Click("Logout");
            yield return Scene("MainMenu");
            if (recording) Click("Login");
            else Click("Guest");
            if (recording)
            {
                yield return Type("Username", "ThanhVan");
                yield return Type("Password", demoPassword);
                yield return Hold(.6f);
                yield return SignIn();
            }
            yield return Scene("Garden");
            Require(garden.State.Level == 3 && garden.State.expansions == 1, "Profile persistence");
            yield return Hold(1.8f);
            Click("Shop");
            yield return Hold(1.4f);
            Click("Sell all");
            yield return Scene("Result");
            Require(Session.State.result == SeasonResult.Won, "Win not reached");
            yield return Photo("16-Win");
            yield return Hold(3);
            if (!recording)
            {
                Click("Again");
                yield return Scene("Garden");
                Click("Pause");
                Click("New season");
                yield return Photo("17-Confirm");
                Click("Confirm");
                yield return Scene("Garden");
                Require(garden.State.season == 2 && garden.State.health == 5, "New run");
                // Accelerate the wait only for the defeat screenshot. Damage still comes from real contact.
                active = false;
                yield return Plot(12);
                Time.timeScale = 10f;
                while (SceneManager.GetActiveScene().name == "Garden")
                {
                    if (Session.State.played > 300) throw new Exception("No contact");
                    yield return null;
                }
                Time.timeScale = 1;
                yield return Scene("Result");
                Require(Session.State.result == SeasonResult.Lost, "Loss not reached");
                yield return Photo("18-Loss");
                Click("Again");
                yield return Scene("Garden");
                Require(garden.State.health == 5 && garden.State.season == 3, "Restart after loss");
            }
            finished = true;
            yield return null;
            yield return null;
            if (audio != null) { AudioRenderer.Stop(); audio.Dispose(); }
            Task.WaitAll(writes.ToArray());
            if (Directory.Exists(GameSession.TestDirectory)) Directory.Delete(GameSession.TestDirectory, true);
            string report = "PASS | " + Screen.width + "x" + Screen.height + " | Frames " + frames +
                " | Audio " + AudioSettings.outputSampleRate + " | Rank " + Session.State.Level + " | Best " + Session.State.best;
            File.WriteAllText(Path.Combine(output, "result.txt"), report);
            Debug.Log(report);
            Application.Quit();
        }

        // Password hashing runs on a worker in real time. Match that pace, or the video stretches the wait.
        IEnumerator SignIn()
        {
            Application.targetFrameRate = Fps;
            float start = Time.realtimeSinceStartup;
            Click("Submit");
            while (!Session.Loading) yield return null;
            Debug.Log("Sign-in took " + (Time.realtimeSinceStartup - start).ToString("F2") + " s");
            yield return Scene("Garden");
            Application.targetFrameRate = -1;
        }

        string demoPassword;
        IEnumerator Type(string id, string value)
        {
            if (id == "Password") demoPassword = value;
            var field = GameObject.Find(id).GetComponent<InputField>();
            Flash(field.GetComponent<RectTransform>());
            field.ActivateInputField();
            field.text = "";
            yield return Hold(.18f);
            foreach (char c in value)
            {
                field.text += c;
                field.caretPosition = field.text.Length;
                yield return new WaitForSeconds(.071f);
            }
            field.DeactivateInputField();
        }

        IEnumerator Scene(string name)
        {
            float until = Time.realtimeSinceStartup + 40;
            while (Session.Loading || SceneManager.GetActiveScene().name != name)
            {
                if (Time.realtimeSinceStartup > until) throw new Exception("Scene failed to open " + name);
                yield return null;
            }
            garden = FindFirstObjectByType<GardenController>();
            active = garden;
            yield return new WaitForSeconds(.24f);
        }

        void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            if (elapsed > 450) { Debug.LogError("Showcase watchdog timeout"); return; }
            if (active && !posing && garden && !garden.Paused && garden.ThreatInRange && garden.State.wardCooldown <= 0)
            {
                if (!recording && !spiritShown) { StartCoroutine(SpiritPortrait()); return; }
                Click("Ward");
                Debug.Log("Ward cast during tour");
            }
            if (!cursor) return;
            highlight = Mathf.Max(0, highlight - Time.deltaTime);
            cursor.gameObject.SetActive(highlight > 0);
            cursor.localScale = Vector3.one * Mathf.Lerp(.58f, 1.13f, highlight / .38f);
        }

        IEnumerator SpiritPortrait()
        {
            posing = spiritShown = true;
            yield return Photo("19-Spirit");
            posing = false;
        }

        void Flash(RectTransform item)
        {
            if (!cursor) return;
            var center = RectTransformUtility.WorldToScreenPoint(sceneCamera, item.TransformPoint(item.rect.center));
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)cursor.parent, center, sceneCamera, out var local);
            cursor.localPosition = local;
            highlight = .38f;
        }

        void Click(string name)
        {
            var button = FindObjectsByType<Button>(FindObjectsSortMode.None).FirstOrDefault(b => b.name == name);
            Require(button && button.interactable, "Missing/disabled button " + name);
            Flash((RectTransform)button.transform);
            button.onClick.Invoke();
        }

        static void Require(bool check, string message)
        {
            if (!check) throw new InvalidOperationException(message);
        }

        IEnumerator Plot(int index)
        {
            var pos = garden.map.Center(index);
            if (cursor) { cursor.localPosition = pos * 100; highlight = .38f; }
            garden.ClickWorld(pos);
            yield return null;
            while (garden.player.WalkingTo) yield return null;
            yield return new WaitForSeconds(.34f);
        }

        IEnumerator Plant(int i, int kind)
        {
            if (garden.State.selected != kind)
            {
                Click("Seed " + (kind + 1));
                yield return Hold(.28f);
            }
            yield return Plot(i);
            Require(garden.State.plots[i].Stage == Stage.Dry, "Plant at " + i);
            yield return Plot(i);
            Require(garden.State.plots[i].Stage == Stage.Growing, "Water at " + i);
        }

        IEnumerator Ready(int i)
        {
            float t = garden.State.played;
            while (garden.State.plots[i].Stage != Stage.Ripe)
            {
                if (garden.State.played > t + 32) throw new Exception("Crop never became ripe");
                yield return null;
            }
        }

        WaitForSeconds Hold(float seconds) => new WaitForSeconds(recording ? seconds : .13f);

        IEnumerator Photo(string id)
        {
            if (recording) yield break;
            yield return null;
            yield return new WaitForEndOfFrame();
            Grab();
            File.WriteAllBytes(Path.Combine(output, id + ".png"), image.EncodeToPNG());
            Debug.Log("Photo " + id + " at " + Time.time);
        }

        // Hidden Windows players may have no swap chain. Render the same scene and HUD offscreen.
        void BindOutput()
        {
            sceneCamera = Camera.main;
            if (!sceneCamera) return;
            sceneCamera.targetTexture = target;
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    int order = canvas.sortingOrder;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.sortingOrder = 1000 + order;
                    canvas.planeDistance = 1;
                }
                canvas.worldCamera = sceneCamera;
            }
            Canvas.ForceUpdateCanvases();
        }

        void Grab()
        {
            BindOutput();
            if (!sceneCamera) return;
            sceneCamera.Render();
            var previous = RenderTexture.active;
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, image.width, image.height), 0, 0, false);
            RenderTexture.active = previous;
        }

        // Encoding is the slowest step, so it runs beside the game with a bounded number of frames in memory.
        void WriteFrame(string file)
        {
            var raw = image.GetRawTextureData<byte>();
            if (!buffers.TryTake(out byte[] pixels)) pixels = new byte[raw.Length];
            raw.CopyTo(pixels);
            var format = image.graphicsFormat;
            uint width = (uint)image.width, height = (uint)image.height;
            slots.Wait();
            writes.Add(Task.Run(() =>
            {
                try { File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(pixels, format, width, height, 0, 94)); }
                finally { buffers.Add(pixels); slots.Release(); }
            }));
        }

        IEnumerator Record()
        {
            var end = new WaitForEndOfFrame();
            while (!finished)
            {
                yield return end;
                Grab();
                WriteFrame(Path.Combine(output, "Frames", frames.ToString("D5") + ".jpg"));
                int samples = AudioRenderer.GetSampleCountForCaptureFrame() * 2;
                if (samples > 0)
                {
                    using (var buffer = new NativeArray<float>(samples, Allocator.Temp))
                    {
                        AudioRenderer.Render(buffer);
                        var bytes = new byte[samples * sizeof(float)];
                        Buffer.BlockCopy(buffer.ToArray(), 0, bytes, 0, bytes.Length);
                        audio.Write(bytes, 0, bytes.Length);
                    }
                }
                frames++;
            }
        }
    }
}
#endif
