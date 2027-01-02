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
        string output, part = "";
        GardenController garden;
        GameSession Session => GameSession.Current;
        bool recording, finished, fighting, wide;
        int frames;
        Texture2D image;
        RenderTexture target;
        Camera sceneCamera, uiCamera;
        FileStream audio;
        readonly ConcurrentBag<byte[]> buffers = new ConcurrentBag<byte[]>();
        readonly List<Task> writes = new List<Task>();
        readonly SemaphoreSlim slots = new SemaphoreSlim(6);
        RectTransform cursor;
        RectTransform caption;
        Text captionText;
        float highlight, elapsed, captionLeft;
        const int Fps = 30, UiLayer = 5;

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
            Controls.TestPointer = new Vector2(-200, -200);
            driver.recording = args.Contains("-tour");
            int only = Array.IndexOf(args, "-part");
            if (only > 0) driver.part = args[only + 1];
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
            QualitySettings.vSyncCount = 0;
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
                caption = Ui.Frame(layer, "Caption", 374, 640, 852, 54);
                captionText = Ui.Center(caption, "", 20, 0, 812, 52, 23, Ui.LightGold, true);
                Ui.Fit(captionText, 15);
                caption.gameObject.SetActive(false);
                // Pictures of a longer recording must not end up in this one.
                string stills = Path.Combine(output, "Frames");
                if (Directory.Exists(stills)) Directory.Delete(stills, true);
                Directory.CreateDirectory(stills);
                audio = File.Create(Path.Combine(output, "mix.f32"));
                bool enabled = AudioRenderer.Start();
                Debug.Log("Capturing audio: " + enabled + ", rate: " + AudioSettings.outputSampleRate);
                StartCoroutine(Record());
            }

            yield return new WaitForSeconds(.24f);
            // Several processes can each play one part. Without a choice, one process plays them all.
            if (Plays("start"))
            {
                yield return Opening();
                yield return Beginner();
            }
            if (Plays("master")) yield return Master();
            if (Plays("journey")) yield return NewMechanics();
            if (Plays("wonders")) yield return Wonders();
            if (Plays("demons")) yield return Demons();
            if (!recording && Plays("hud")) yield return GardenInterface();
            if (!recording && part == "idle") yield return IdleGarden();
            if (Plays("end"))
            {
                if (recording) yield return Finish();
                else yield return Endings();
            }
            finished = true;
            yield return null;
            yield return null;
            if (audio != null) { AudioRenderer.Stop(); audio.Dispose(); }
            Task.WaitAll(writes.ToArray());
            if (Directory.Exists(GameSession.TestDirectory)) Directory.Delete(GameSession.TestDirectory, true);
            // One part ends in the menu, where no garden is open.
            var last = Session.State;
            string report = "PASS | " + Screen.width + "x" + Screen.height + " | Frames " + frames +
                " | Audio " + AudioSettings.outputSampleRate + (last == null ? "" : " | Level " + last.level + " | Best " + last.best);
            File.WriteAllText(Path.Combine(output, "result" + (part.Length > 0 ? "-" + part : "") + ".txt"), report);
            Debug.Log(report);
            Application.Quit();
        }

        bool Plays(string name) => part.Length == 0 || part == name;

        IEnumerator Opening()
        {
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
                yield return Hold(.5f);
                yield return SignIn();
                yield break;
            }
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

        // The first minutes of a new account, played with the same buttons and clicks as a person uses.
        IEnumerator Beginner()
        {
            Say("Vườn mới: 9 ô đất, 3 loài linh dược, 550 sinh lực", 4);
            yield return Photo("05-Garden");
            yield return Hold(3);
            Click("More");
            yield return Hold(.8f);
            Click("Objectives");
            yield return Photo("06-Orders");
            yield return Hold(2.6f);
            Click("Close");
            Say("Hái cây chín, gieo hạt rồi tưới nước", 4);
            yield return Plot(8);
            yield return Hold(.5f);
            yield return Plot(4);
            yield return Plant(7, 0);
            yield return Plant(6, 1);
            yield return Plant(8, 0);
            yield return Photo("07-Planted");
            Say("Dược Các: mua hạt, bán dược liệu, mở ruộng", 4);
            Click("Shop");
            yield return Hold(1.6f);
            yield return Photo("08-Shop");
            Click("Buy 1");
            yield return Hold(1);
            Click("Shelf 1");
            yield return Hold(1);
            Click("Sell 0");
            yield return Hold(1.2f);
            Click("Return");
            yield return Plant(0, 1);
            yield return Plant(1, 0);
            Say("Đình Tọa Thiền: ngồi thiền đến tối, vườn lớn nhanh", 4.5f);
            yield return Visit(Place.Pavilion);
            yield return Hold(1.6f);
            garden.ActionAtPlayer();
            yield return Hold(2.6f);
            yield return Photo("09-Night");
            Say("Hái cây chín để nhận tu vi và điểm thưởng", 4);
            fighting = true;
            while (garden.State.level < 2)
            {
                int ripe = Array.FindIndex(garden.State.plots, p => p.Stage == Stage.Ripe);
                if (ripe >= 0) yield return Plot(ripe);
                yield return null;
                Require(garden.State.played < 400, "Second level");
            }
            yield return new WaitForSeconds(.7f);
            yield return Photo("10-Level");
            yield return Hold(3);
            Say("Lên cấp: mở thêm một loài và nhận 3 điểm thuộc tính", 4);
            Click("Attributes");
            yield return Hold(1.2f);
            Click("Raise 1");
            yield return Hold(.7f);
            Click("Raise 1");
            yield return Hold(.7f);
            Click("Raise 0");
            yield return Hold(1.2f);
            Click("Return");
            yield return Hold(.4f);
            Say("Loài vừa mở: chọn trong Dược Phổ rồi gieo", 4);
            Click("More");
            yield return Hold(.6f);
            Click("Herbal");
            yield return Hold(.9f);
            Click("Herb 3");
            yield return Hold(1.3f);
            Click("Plant this");
            for (int i = 0; i < 2; i++)
                yield return Plant(Array.FindIndex(garden.State.plots, p => p.Stage == Stage.Empty), 3);
            float until = garden.State.played + 70;
            while (!garden.State.HasFoes && garden.State.repelled == 0 && garden.State.played < until) yield return null;
            Say("Yêu quái xuất hiện: đến gần rồi nhấn Space để trấn", 4.5f);
            yield return Hold(1);
            yield return Hunt(until);
            Require(garden.State.repelled > 0, "First monster");
            yield return Hold(1.4f);
            Click("Pause");
            Click("Save");
            yield return Hold(1);
            Click("Logout");
            yield return Scene("MainMenu");
            Require(!File.ReadAllText(Session.Store.SavePath(recording ? "ThanhVan" : LocalStore.Guest)).Contains("NaN"), "Clean save");
        }

        // A garden that somebody has played for weeks, prepared here because plants take real days.
        static FarmState Grown(Season season, float part, Weather weather)
        {
            var s = FarmState.NewGame(null, 77);
            var farm = new Farm(s);
            s.level = 64;
            s.traitPoints = 63 * Cultivator.PointsPerLevel;
            for (int i = 2; i <= s.level; i++) s.seeds[Herbs.OpenedAt(i)] = 2;
            s.exp = Cultivator.Need(64) / 3;
            int[] spend = { 40, 45, 26, 24, 18, 24 };
            for (int i = 0; i < 6; i++) farm.Hero.Raise((Trait)i, spend[i]);
            s.health = farm.Hero.MaxHealth;
            s.expansions = Beds.Expansions;
            s.stones = 48250;
            s.score = s.best = 128400;
            s.harvests = 940;
            s.repelled = 216;
            s.order = 9;
            s.pills = 14;
            int[] kinds = { 65, 12, 30, 41, 58, 24, 9, 52, 17, 62, 63, 64, 46, 47, 48, 33, 34, 35, 20, 21, 22, 55, 56, 57, 27, 28, 29, 38, 39, 60 };
            float[] ages = { 1, .62f, 1, .8f, 1, .2f, .9f, 1, .5f };
            for (int i = 0; i < kinds.Length; i++) s.plots[i].Plant(kinds[i], true, Herbs.All[kinds[i]].Seconds * (double)ages[i % ages.Length]);
            s.plots[4].Plant(58);
            s.plots[13].Plant(-1);
            for (int i = 0; i < 66; i += 3) { s.stock[i] = 1 + i * 7 % 23; s.grown[i] = 40 + i; s.seeds[i] = 2 + i % 9; s.sold[i] = i % 2; }
            foreach (int kind in new[] { 65, 58, 41, 30, 12 }) { s.seeds[kind] = 9; farm.Market.Pick(kind); }
            s.quick = new[] { 65, 58, 41, 30, 12 };
            s.clock = ((int)season * Almanac.SeasonDays + part) * Almanac.DaySeconds;
            s.weather = (int)weather;
            s.weatherLeft = 100;
            s.threatIn = 60;
            return s;
        }

        IEnumerator Load(FarmState state)
        {
            Session.Store.Save("VuonMau", state, GameSession.Now);
            Session.Open("VuonMau");
            Session.Travel("Garden");
            yield return null;
            yield return Scene("Garden");
            yield return new WaitForSeconds(.5f);
        }

        IEnumerator Master()
        {
            fighting = false;
            yield return Load(Grown(Season.Spring, .25f, Weather.Clear));
            Say("Vườn mẫu ở cấp 64, chuẩn bị sẵn để giới thiệu nhanh", 4.5f);
            yield return Hold(1.5f);
            yield return Photo("11-Master");
            yield return Hold(2.6f);
            Say("Toàn cảnh dược cốc: 8 khu đất, 30 ô trồng, 11 nơi sử dụng", 4);
            yield return Overview();
            yield return Tour(new Vector2(-9.2f, -2.6f), "12-West");
            Click("Wind");
            yield return new WaitForSeconds(.2f);
            yield return Photo("13-Wind");
            yield return Hold(2);
            yield return Tour(new Vector2(3.4f, -2.7f), "14-Plaza");
            yield return Tour(new Vector2(8.7f, 2.7f), "15-East");
            Say("Dược Phổ: 227 loài, trong đó có 12 dị chủng", 4);
            Click("More");
            yield return Hold(.6f);
            Click("Herbal");
            yield return Hold(1.4f);
            yield return Photo("16-Herbal");
            Click("Page next");
            yield return Hold(1);
            Click("Herb 41");
            yield return Hold(1.8f);
            Click("Close");
            Click("Attributes");
            yield return Photo("17-Stats");
            yield return Hold(2.2f);
            Click("Close");
            Click("Inventory");
            yield return Photo("18-Bag");
            yield return Hold(2);
            Click("Close");
            Click("Weather");
            yield return Photo("19-Sky");
            yield return Hold(2.4f);
            Click("Close");
            Say("Lò Luyện Đan: pha thuốc từ dược liệu", 3.5f);
            yield return Visit(Place.Furnace);
            yield return Hold(1);
            garden.ActionAtPlayer();
            yield return Hold(1.2f);
            Click("Brew 1");
            yield return Hold(1);
            Click("Brew 2");
            yield return Photo("20-Furnace");
            yield return Hold(1.2f);
            Click("Return");
            if (!recording)
            {
                Click("Shop");
                yield return Photo("21-Seeds");
                Click("Shelf 1");
                yield return Photo("22-Crops");
                Click("Shelf 2");
                yield return Photo("23-Land");
                Click("Close");
            }
            yield return Fight();

            Say("Mùa hạ, trời mưa tự tưới cả vườn", 4);
            yield return Load(Grown(Season.Summer, .3f, Weather.Rain));
            yield return new WaitForSeconds(1.4f);
            yield return Photo("25-Summer");
            yield return Hold(3);
            Say("Mùa thu, gió lớn", 4);
            yield return Load(Grown(Season.Autumn, .3f, Weather.Gale));
            yield return new WaitForSeconds(1.4f);
            yield return Photo("26-Autumn");
            yield return Hold(3);
            Say("Mùa đông, tuyết rơi", 4);
            yield return Load(Grown(Season.Winter, .3f, Weather.Snow));
            yield return new WaitForSeconds(1.4f);
            yield return Photo("27-Winter");
            yield return Hold(3);
            Say("Ban đêm, đèn lồng và cây linh phẩm phát sáng", 4);
            yield return Load(Grown(Season.Spring, .8f, Weather.Clear));
            yield return new WaitForSeconds(1.4f);
            yield return Photo("28-Night");
            yield return Hold(3);
        }

        IEnumerator NewMechanics()
        {
            fighting = false;
            var demo = PracticeGarden.Create(20);
            demo.journey.eventIn = 150;
            demo.playerX = -5.8f;
            demo.playerY = -2.55f;
            yield return Load(demo);
            Say("Vườn mẫu  ·  Ba cây đúng vị trí tạo thành trận pháp", 3);
            yield return Hold(1.8f);
            yield return Photo("34-Arrays");
            garden.Journal(JourneyTab.Formations);
            yield return Photo("35-Formations");
            yield return Hold(2.7f);
            Click("Tab 2");
            yield return Photo("36-Laboratory");
            yield return Hold(1.7f);
            Say("Giữ kim trong khoảng xanh để luyện đan", 4);
            Controls.FireAssist = true;
            Click("Catalyst");
            yield return Photo("51-Ingredients");
            yield return Hold(1.2f);
            Click("Ingredient 203");
            Click("Manual batch");
            yield return new WaitForSeconds(2.1f);
            yield return Photo("37-Heat");
            yield return new WaitForSeconds(5.3f);
            Controls.FireAssist = false;
            Require(garden.Farm.Alchemy.Result == Batch.Perfect, "Heated the furnace by hand");
            yield return Hold(1);
            Click("Tab 5");
            yield return Photo("38-Realm");
            yield return Hold(2);
            Click("Return to garden");
            yield return Ascend();

            yield return Load(PracticeGarden.Create(61));
            Click("More");
            yield return Hold(.6f);
            Click("Ask keeper");
            yield return Photo("52-Keeper");
            yield return Hold(1.4f);
            Click("Visit service");
            yield return Photo("40-Journal");
            Click("Tab 6");
            Click("Path 1");
            Click("Choose path");
            for (int k = 0; k < 4; k++) Click("Learn " + k);
            Say("Bốn đạo tu với kỹ năng riêng", 2);
            yield return Photo("41-Paths");
            yield return Hold(2);
            Click("Tab 3");
            Click("Forge 0");
            Click("Forge 1");
            Click("Forge 2");
            yield return Photo("43-Forge");
            yield return Hold(2.1f);
            Click("Tab 7");
            yield return Photo("44-Awards");
            Click("Tab 4");
            yield return Photo("45-Events");
            yield return Hold(1.3f);
            Click("Challenge");
            Require(garden.Farm.Battle.BossActive, "Season boss");
            Say("Trấn thủ mùa xuân  ·  Kích hoạt trận pháp để phản công", 3.8f);
            yield return new WaitForSeconds(1);
            yield return Photo("46-Boss");
            garden.Discharge();
            yield return new WaitForSeconds(.08f);
            yield return Photo("56-Discharge");
            fighting = true;
            yield return Hunt(garden.State.played + 45);
            Require(!garden.Farm.Battle.BossActive, "Boss defeated");
            fighting = false;
            yield return Hold(1);
            garden.Farm.Events.Begin(Festival.Trader);
            garden.Journal(JourneyTab.Events);
            yield return Photo("47-Trader");
            Click("Event offer 0");
            Click("Event offer 3");
            Require(garden.State.journey.enchanted != 0, "Bought the merchant's relic");
            Click("Close");
            Click("More");
            yield return Hold(.6f);
            Click("Herbal");
            Click("Filter 9");
            Click("Herb 218");
            yield return Photo("48-Hybrids");
            yield return Hold(1.6f);
            Click("Close");
            yield return Load(PracticeGarden.Create(201));
            garden.Journal(JourneyTab.Sect);
            Say("Tiên Đế  ·  Lập tông môn, giao việc cho đệ tử", 3);
            Click("Found sect");
            for (int n = 0; n < 3; n++) { Click("Recruit " + n); Click("Duty " + n + " " + (n+1)); }
            yield return Photo("49-Sect");
            yield return Hold(2.5f);
            Click("Tab 0");
            Click("Advance story");
            yield return Photo("50-Epilogue");
            yield return Hold(2.2f);
            Click("Close");
        }

        // Through the gate to the altar. Every bolt falls on the hero, who only chooses the moment to raise the guard.
        IEnumerator Ascend()
        {
            var trial = garden.Farm.Tribulation;
            var j = garden.State.journey;
            Say("Viên mãn và đã có Trúc Cơ Đan: Cổng Độ Kiếp mở ra", 4);
            yield return Visit(Place.Gate);
            yield return Photo("39-Gate");
            yield return Hold(1.7f);
            garden.ActionAtPlayer();
            while (garden.Crossing || !garden.Away) yield return null;
            // Up there the game explains everything itself, in the place where the captions would be.
            captionLeft = 0;
            yield return new WaitForSeconds(.75f);
            yield return Photo("53-Altar");
            yield return Hold(1.7f);
            garden.WalkToTrial();
            while (!j.Trial) yield return null;
            for (int n = 1; n <= trial.Bolts; n++)
            {
                // The first two are held, the last one is met in the very last moment.
                float raise = n < trial.Bolts ? .52f : .2f;
                while (j.trialTimer > 1.25f) yield return null;
                if (n == 1) yield return Photo("54-Gathering");
                while (j.trialTimer > raise) yield return null;
                Click("Ward");
                Require(j.guard > 0, "The guard is up");
                yield return new WaitForSeconds(.12f);
                if (n == 2) yield return Photo("55-Guard");
                while (j.Trial && !j.trialHit) yield return null;
                if (n == 2) yield return Photo("94-Blocked");
                while (j.trialHit) yield return null;
            }
            Require(garden.State.level == 21 && j.blocked == trial.Bolts, "Withstood the tribulation");
            yield return new WaitForSeconds(.5f);
            yield return Photo("95-Breakthrough");
            while (garden.Away) yield return null;
            yield return new WaitForSeconds(.8f);
            yield return Photo("96-Home");
            yield return Hold(1);
        }

        IEnumerator Walked()
        {
            yield return null;
            while (garden.player.WalkingTo) yield return null;
            yield return new WaitForSeconds(.3f);
        }

        // The event that runs ends now, and the next one starts only when it is called.
        IEnumerator Next(Festival kind)
        {
            garden.State.journey.eventLeft = garden.State.journey.festival == Festival.None ? 0 : .01f;
            yield return new WaitForSeconds(.1f);
            garden.State.journey.eventIn = 900;
            garden.State.threatIn = 60;
            Require(garden.Farm.Events.Begin(kind), "Event " + kind);
        }

        // Residents, powers and events, each where it happens in the garden.
        IEnumerator Wonders()
        {
            fighting = false;
            var sect = PracticeGarden.Create(201);
            var j = sect.journey;
            j.founded = true;
            j.students = 7;
            for (int i = 0; i < 3; i++) j.disciples[i] = i + 1;
            j.path = PathKind.Sword;
            j.skills = 15;
            j.eventIn = 900;
            sect.threatIn = 60;
            sect.playerX = 2.6f;
            sect.playerY = -.3f;
            yield return Load(sect);
            Say("Cư dân trong cốc  ·  Đến gần rồi nhấn E để trò chuyện", 3);
            yield return new WaitForSeconds(.6f);
            yield return Photo("57-Residents");
            yield return Hold(1.2f);
            garden.ClickWorld(garden.People.Feet(1) + Vector2.up * .6f);
            yield return Walked();
            yield return Photo("58-Talk");
            yield return Hold(2);
            Click("Goodbye");
            yield return new WaitForSeconds(.4f);
            yield return Photo("59-Name");
            Say("Mỗi cảnh giới mở một thần thông, dùng ngay bằng một phím", 4);
            foreach (var rite in new[] { Rite.Flight, Rite.Blades, Rite.Clone, Rite.Union, Rite.Time })
            {
                garden.QuickCast(rite);
                yield return Hold(.5f);
            }
            garden.CastTechnique();
            garden.State.journey.snare = 6;
            garden.State.buffs[0] = garden.State.buffs[1] = 120;
            yield return new WaitForSeconds(.5f);
            Click("Spells");
            yield return Photo("60-Powers");
            yield return Hold(1);
            Click("Spells");
            garden.WalkTo(new Vector2(-3.2f, -2.55f));
            yield return Walked();
            yield return Next(Festival.Meteor);
            Say("Kỳ ngộ  ·  Thiên thạch rơi xuống vườn", 3);
            yield return new WaitForSeconds(.84f);
            yield return Photo("61-Falling");
            yield return new WaitForSeconds(.6f);
            yield return Photo("62-Landed");
            garden.WalkToMeteor();
            yield return Walked();
            Require(!garden.Farm.Events.Meteor, "Picked up the stone");
            yield return Hold(1);
            yield return Next(Festival.BloodMoon);
            Say("Kỳ ngộ  ·  Huyết Nguyệt nhuộm đỏ dược cốc", 3);
            yield return new WaitForSeconds(2);
            yield return Photo("63-BloodMoon");
            yield return Hold(1);
            yield return Next(Festival.Bloom);
            Say("Kỳ ngộ  ·  Linh khí bạo phát, cây lớn nhanh", 3);
            yield return new WaitForSeconds(2);
            yield return Photo("64-Bloom");
            yield return Hold(1);
            yield return Next(Festival.Trader);
            garden.WalkTo(garden.People.Feet(0) + new Vector2(.5f, -.55f));
            yield return Walked();
            yield return new WaitForSeconds(.4f);
            yield return Photo("66-Trader");
            yield return Hold(1);
            yield return Next(Festival.Contest);
            Say("Đại hội luyện đan  ·  Chấm điểm mẻ luyện tay", 4);
            garden.Journal(JourneyTab.Events);
            yield return Photo("67-Contest");
            yield return Hold(1);
            Click("Contest");
            Click("Formula 2");
            Controls.FireAssist = true;
            Click("Catalyst");
            Click("Ingredient 203");
            Click("Manual batch");
            yield return new WaitForSeconds(7.3f);
            Controls.FireAssist = false;
            Require(garden.State.journey.contestBest > 0, "The batch was judged");
            yield return Photo("68-Judged");
            Click("Tab 4");
            yield return Photo("69-Ranking");
            yield return Hold(1.6f);
            Click("Return to garden");
            yield return Next(Festival.Invasion);
            Say("Ma khí xâm nhập  ·  Hạ ba yêu quái trước khi hết giờ", 4);
            // A picture shows two monsters at once. The video does not wait for the second one.
            float until = garden.State.played + 20;
            while (garden.State.foes.Count < (recording ? 1 : 2) && garden.State.played < until) yield return null;
            yield return new WaitForSeconds(1);
            yield return Photo("70-Invasion");
            fighting = true;
            until = garden.State.played + 45;
            while (garden.State.journey.killsInEvent < 3 && garden.State.played < until)
            {
                yield return Hunt(until);
                yield return null;
            }
            Require(garden.State.journey.killsInEvent >= 3, "Drove the monsters out");
            fighting = false;
            yield return Hold(1);
            garden.State.foes.Clear();
            Click("Shop");
            Click("Shelf 0");
            Click("Filter 6");
            yield return Photo("71-Filters");
            Click("Close");
            if (recording) yield break;
            // The lord of winter, with a low sun and snow.
            var winter = PracticeGarden.Create(61);
            winter.clock = 3 * Almanac.SeasonDays * Almanac.DaySeconds + 60;
            winter.weather = (int)Weather.Snow;
            winter.weatherLeft = 200;
            winter.journey.eventIn = 900;
            yield return Load(winter);
            garden.Challenge();
            yield return new WaitForSeconds(1.4f);
            yield return Photo("72-WinterLord");
        }

        // The next term of the raid starts now instead of after a minute or more.
        IEnumerator Phase(RaidPhase next)
        {
            garden.State.journey.raidLeft = .01f;
            float until = Time.time + 3;
            while (garden.State.journey.raid != next && Time.time < until) yield return null;
            Require(garden.State.journey.raid == next, "Raid phase " + next);
        }

        // Two raids: the first one is lost and costs a few things, the second one is won. Then a death and the altar.
        IEnumerator Demons()
        {
            fighting = false;
            var start = Grown(Season.Spring, .25f, Weather.Clear);
            start.journey.eventIn = 900;
            start.journey.raidIn = .3f;
            start.playerX = 2.4f;
            start.playerY = -2.7f;
            yield return Load(start);
            var s = garden.State;
            var j = s.journey;
            yield return new WaitForSeconds(.5f);
            Require(j.raid == RaidPhase.Warning, "The demons announce themselves");
            Say("Đại yêu: 4–5 con cao cấp hơn bạn, hạ được sẽ rơi linh tinh", 4.5f);
            yield return Photo("79-Warning");
            yield return Hold(2.6f);
            yield return Phase(RaidPhase.Assault);
            garden.WalkTo(new Vector2(4.2f, 1.1f));
            yield return new WaitForSeconds(2.3f);
            yield return Photo("80-Assault");
            yield return Hold(1);
            s.health = garden.Farm.Hero.MaxHealth;
            Say("Hết giờ mà chưa hạ được: chúng phá vườn, phá lò và mạnh thêm", 4.5f);
            garden.WalkTo(new Vector2(-.3f, -2.7f));
            yield return Walked();
            yield return Phase(RaidPhase.Fury);
            yield return new WaitForSeconds(.45f);
            yield return Photo("81-Ruins");
            yield return Hold(2.4f);
            s.health = garden.Farm.Hero.MaxHealth;
            garden.Journal(JourneyTab.Events);
            yield return Photo("82-Raid page");
            yield return Hold(1.6f);
            Click("Close");
            // Let them finish their sentences first.
            for (float until = Time.time + 5.6f; Time.time < until;)
            {
                s.health = garden.Farm.Hero.MaxHealth;
                yield return null;
            }
            Say("Vẫn không hạ nổi thì chúng bỏ đi kèm vài câu chế giễu", 4.5f);
            yield return Phase(RaidPhase.None);
            yield return new WaitForSeconds(.6f);
            yield return Photo("83-Taunt");
            yield return new WaitForSeconds(2.9f);
            yield return Photo("84-Second taunt");
            yield return new WaitForSeconds(2.9f);
            s.health = garden.Farm.Hero.MaxHealth;
            Say("Dựng lại lò và sửa đất bằng nguyên thạch", 4);
            int plot = Array.FindIndex(s.plots, p => p.broken);
            Require(plot >= 0 && j.furnaceDown, "Something is broken");
            yield return Plot(plot);
            yield return Photo("85-Mended");
            yield return Visit(Place.Furnace);
            yield return Photo("86-Broken furnace");
            garden.ActionAtPlayer();
            yield return Photo("87-Furnace");
            yield return Hold(1);
            Click("Rebuild furnace");
            yield return Hold(1);
            Click("Return");
            garden.Journal(JourneyTab.Events);
            if (Raid.Bill(s) > 0) Click("Mend all");
            Require(Raid.Bill(s) == 0, "Everything is whole again");
            yield return Hold(1);

            Say("Khi đủ sức, tự khiêu chiến để săn linh tinh", 4);
            j.raidIn = 100;
            garden.Journal(JourneyTab.Events);
            Click("Call raid");
            yield return Hold(1);
            yield return Phase(RaidPhase.Assault);
            fighting = true;
            float began = s.played;
            yield return new WaitForSeconds(3);
            yield return Photo("88-Fight");
            yield return Hunt(s.played + Raid.Length(RaidPhase.Assault));
            fighting = false;
            Debug.Log("Raid cleared after " + (s.played - began) + " s with " + s.health + " health");
            Require(j.raidWins == 1 && j.crystals > Raid.CleanBonus, "The second raid is beaten in time");
            yield return new WaitForSeconds(.4f);
            yield return Photo("89-Victory");
            yield return Hold(2);
            Say("Dược Các bán đan độ kiếp bằng nguyên thạch hoặc linh tinh", 4);
            garden.ShowMedicine();
            yield return Photo("90-Medicine");
            yield return Hold(1.4f);
            Click("Buy medicine 0");
            yield return Hold(1.4f);
            Click("Close");

            Say("Bị yêu quái hạ: hồi sinh ở tế đàn và tụt cấp theo cảnh giới", 4.5f);
            yield return Visit(Place.Altar);
            garden.ActionAtPlayer();
            yield return new WaitForSeconds(.3f);
            yield return Photo("91-Altar");
            yield return Hold(2);
            j.raidIn = 100;
            garden.CallRaid();
            yield return Phase(RaidPhase.Assault);
            int level = s.level;
            for (int i = 0; i < 400 && s.IsPlaying; i++)
            {
                s.health = Math.Min(s.health, 1);
                if (!garden.player.WalkingTo && s.HasFoes) garden.WalkTo(new Vector2(s.foes[0].x, s.foes[0].y));
                yield return null;
            }
            yield return Scene("Result");
            yield return Photo("92-Fallen");
            yield return Hold(3);
            Click("Again");
            yield return Scene("Garden");
            yield return new WaitForSeconds(.35f);
            yield return Photo("93-Awake");
            Require(garden.State.level == level - Cultivator.Toll(level), "The fall costs levels");
            yield return Hold(2.5f);
        }

        // Walks up to the monster with clicks on it, as a person would. The strikes come from Update.
        IEnumerator Hunt(float until)
        {
            while (garden.State.HasFoes && garden.State.played < until)
            {
                var monster = garden.Battlefield.Bodies.FirstOrDefault(m => m && !m.Beaten);
                if (garden.Battlefield.InReach) garden.player.Stop();
                else if (monster)
                {
                    var point = monster.Position + Vector2.up * .4f;
                    if (cursor && garden.landscape.Sees(point, 0)) { cursor.localPosition = (point - garden.landscape.Center) * 100; highlight = .38f; }
                    garden.ClickWorld(point);
                }
                yield return new WaitForSeconds(.35f);
            }
        }

        IEnumerator GardenInterface()
        {
            fighting = false;
            yield return Load(Grown(Season.Spring, .25f, Weather.Clear));
            var hud = garden.GetComponent<GardenHud>();
            yield return Photo("73-Compact");
            Click("More");
            yield return Photo("74-Menu");
            Click("Show map");
            yield return Photo("75-Map");
            Click("Close map");
            Controls.TestPointer = garden.landscape.View.WorldToScreenPoint(garden.map.Center(10));
            yield return new WaitForSeconds(.25f);
            Require(garden.Hovered == 10, "Inspect the growing plant on the lower row");
            yield return Photo("76-Plot");
            Controls.TestPointer = new Vector2(-200, -200);
            Click("Hide interface");
            // The HUD fades in real time, even with the fixed step used to record a tour.
            yield return new WaitForSecondsRealtime(.35f);
            Require(hud.Hidden, "Manual view stays on");
            Require(!GameObject.Find("Garden HUD"), "The entire garden interface is hidden");
            yield return Photo("77-Scenery");
            Controls.TestKey = KeyCode.F9;
            yield return null;
            Controls.TestKey = KeyCode.None;
            yield return new WaitForSecondsRealtime(.35f);
            Require(!hud.Hidden && GameObject.Find("Garden HUD"), "Bring the interface back");
            yield return Photo("78-Returned");
        }

        // Optional -part idle runs for a real minute, before the first harvest can attract monsters.
        IEnumerator IdleGarden()
        {
            Time.captureFramerate = 0;
            Application.targetFrameRate = 30;
            yield return Load(FarmState.NewGame());
            var hud = garden.GetComponent<GardenHud>();
            Require(hud.AutoHide, "Automatic hiding is enabled for the capture player");
            Controls.TestPointer = new Vector2(150, 150);
            yield return null;
            var start = Time.realtimeSinceStartup;
            double age = garden.State.plots[5].elapsed;
            while (!hud.Hidden && Time.realtimeSinceStartup - start < 63) yield return null;
            float seconds = Time.realtimeSinceStartup - start;
            Debug.Log("Idle threshold reached at " + seconds + " real seconds");
            Require(hud.Hidden && seconds >= 59.7f && seconds < 62, "One minute of inactivity");
            yield return new WaitForSecondsRealtime(.35f);
            Require(!GameObject.Find("Garden HUD"), "No UI remains after the fade");
            Require(garden.State.plots[5].elapsed > age, "The garden continues while idle");
            yield return Photo("Idle");
            Controls.TestPointer = new Vector2(151, 150);
            yield return new WaitForSecondsRealtime(.35f);
            Require(!hud.Hidden && GameObject.Find("Garden HUD"), "Moving the mouse wakes the garden");
            yield return Photo("Awake");
        }

        // The whole valley in one picture, without the interface.
        IEnumerator Overview()
        {
            var layers = FindObjectsByType<Canvas>(FindObjectsSortMode.None)
                .Where(c => c.isRootCanvas && c.enabled && !c.transform.IsChildOf(transform)).ToArray();
            foreach (var layer in layers) layer.enabled = false;
            wide = true;
            yield return Photo("33-Valley");
            yield return Hold(4);
            wide = false;
            foreach (var layer in layers) layer.enabled = true;
        }

        IEnumerator Fight()
        {
            Say("Khe Yêu Khí: dụ yêu quái mạnh để lấy tu vi và điểm thưởng", 4.5f);
            yield return Visit(Place.Rift);
            yield return Hold(.8f);
            garden.ActionAtPlayer();
            Require(garden.State.HasFoes, "The rift answers");
            yield return null;
            garden.player.WalkTo(garden.player.Position + Vector2.left * 1.4f);
            yield return new WaitForSeconds(.55f);
            yield return Photo("24-Battle");
            fighting = true;
            yield return Hunt(garden.State.played + 60);
            Require(!garden.State.HasFoes, "The lured monster is beaten");
            yield return Hold(2);
            fighting = false;
        }

        // Delivering the last herbs of an order.
        IEnumerator Finish()
        {
            var s = Grown(Season.Spring, .3f, Weather.Clear);
            for (int i = 0; i < 12; i++) s.sold[i] = 5;
            s.sold[0] = 4;
            yield return Load(s);
            Say("Giao đủ đơn hàng là hoàn thành vụ", 4);
            Click("Shop");
            yield return Hold(1.4f);
            Click("Sell all");
            yield return Scene("Result");
            Require(Session.State.result == SeasonResult.Won, "Win not reached");
            yield return Photo("29-Win");
            yield return Hold(3);
        }

        IEnumerator Endings()
        {
            yield return Finish();
            Click("Next order");
            yield return Scene("Garden");
            Require(garden.State.order == 10 && garden.State.TotalSold == 0, "Next order");
            Click("Pause");
            yield return Photo("30-Pause");
            Click("Start over");
            yield return Photo("31-Confirm");
            int best = garden.State.best;
            Click("Confirm");
            yield return Scene("Garden");
            Require(garden.State.level == 1 && best > 128400 && garden.State.best == best, "New game keeps the record");
            // Damage comes from real contact with a monster. Only the waiting is shortened.
            garden.State.harvests = 1;
            garden.State.health = 90;
            garden.State.threatIn = 0;
            Time.timeScale = 4;
            float until = Time.time + 300;
            while (SceneManager.GetActiveScene().name == "Garden" && Time.time < until) yield return null;
            Time.timeScale = 1;
            yield return Scene("Result");
            Require(Session.State.result == SeasonResult.Lost, "Loss not reached");
            yield return Photo("32-Loss");
            Click("Again");
            yield return Scene("Garden");
            Require(garden.State.health == 550 && garden.State.level == 1, "Second chance");
        }

        IEnumerator Tour(Vector2 point, string photo)
        {
            garden.WalkTo(point);
            yield return null;
            while (garden.player.WalkingTo) yield return null;
            yield return new WaitForSeconds(.7f);
            yield return Photo(photo);
            yield return Hold(1);
        }

        IEnumerator Visit(Place place)
        {
            var station = garden.Stations.First(s => s.place == place);
            garden.WalkTo(station.Spot);
            yield return null;
            while (garden.player.WalkingTo) yield return null;
            yield return new WaitForSeconds(.3f);
            Require(garden.NearStation == station, "Standing at " + place);
        }

        void Say(string text, float seconds)
        {
            if (!caption) return;
            captionText.text = text;
            captionLeft = seconds;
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
            yield return new WaitForSeconds(.24f);
        }

        void Update()
        {
            elapsed += Time.unscaledDeltaTime;
            if (elapsed > 600) { Debug.LogError("Showcase watchdog timeout"); return; }
            if (fighting && garden && !garden.Paused)
            {
                var hero = garden.State;
                if (garden.Battlefield.InReach && hero.wardCooldown <= 0) Click("Ward");
                if (hero.pills > 0 && hero.health < garden.Farm.Hero.MaxHealth / 2) Click("Pill");
            }
            if (!cursor) return;
            highlight = Mathf.Max(0, highlight - Time.deltaTime);
            cursor.gameObject.SetActive(highlight > 0);
            cursor.localScale = Vector3.one * Mathf.Lerp(.58f, 1.13f, highlight / .38f);
            captionLeft = Mathf.Max(0, captionLeft - Time.deltaTime);
            caption.gameObject.SetActive(captionLeft > 0);
            if (captionLeft <= 0) return;
            // Below an open window, or just above the tool bar and the row of powers.
            bool covered = !garden || garden.Panel != Window.None || wide;
            caption.anchoredPosition = new Vector2(374, covered ? -842 : GameObject.Find("Powers") ? -596 : -640);
        }

        void Flash(RectTransform item)
        {
            if (!cursor) return;
            var center = RectTransformUtility.WorldToScreenPoint(uiCamera, item.TransformPoint(item.rect.center));
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)cursor.parent, center, uiCamera, out var local);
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
            if (cursor) { cursor.localPosition = (pos - garden.landscape.Center) * 100; highlight = .38f; }
            garden.ClickWorld(pos);
            yield return null;
            while (garden.player.WalkingTo) yield return null;
            yield return new WaitForSeconds(.3f);
        }

        IEnumerator Plant(int i, int kind)
        {
            if (garden.State.selected != kind)
            {
                Click("Seed " + (Array.IndexOf(garden.State.quick, kind) + 1));
                yield return Hold(.28f);
            }
            if (garden.State.plots[i].Stage == Stage.Ripe) yield return Plot(i);
            yield return Plot(i);
            Require(garden.State.plots[i].kind == kind, "Plant at " + i);
            if (garden.State.plots[i].Stage == Stage.Dry) yield return Plot(i);
            Require(garden.State.plots[i].Stage == Stage.Growing, "Water at " + i);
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
            if (!uiCamera)
            {
                uiCamera = new GameObject("Interface camera").AddComponent<Camera>();
                uiCamera.transform.SetParent(transform, false);
                uiCamera.clearFlags = CameraClearFlags.Depth;
                uiCamera.cullingMask = 1 << UiLayer;
                uiCamera.orthographic = true;
                uiCamera.depth = 50;
                uiCamera.targetTexture = target;
            }
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
            {
                canvas.gameObject.layer = UiLayer;
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = uiCamera;
                canvas.planeDistance = 1;
            }
            Canvas.ForceUpdateCanvases();
        }

        void Grab()
        {
            BindOutput();
            if (!sceneCamera) return;
            var place = sceneCamera.transform.position;
            float size = sceneCamera.orthographicSize;
            if (wide)
            {
                sceneCamera.transform.position = new Vector3(0, 0, -10);
                sceneCamera.orthographicSize = Mathf.Min(Landscape.Height / 2, Landscape.Width / 2 / sceneCamera.aspect);
            }
            sceneCamera.Render();
            sceneCamera.transform.position = place;
            sceneCamera.orthographicSize = size;
            uiCamera.Render();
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
