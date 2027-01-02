using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CelestialFarm
{
    // Lives across the three scenes. Credentials are never retained here.
    public sealed class GameSession : MonoBehaviour
    {
        public static GameSession Current { get; private set; }
        public LocalStore Store { get; private set; }
        public string Account { get; private set; }
        int practiceLevel;
        public bool Practice => practiceLevel != 0;
        public string DisplayName => Practice ? "Vườn mẫu" : Account == LocalStore.Guest ? "Khách" : Account;
        public Farm Farm { get; private set; }
        public FarmState State => Farm?.State;
        public bool Loading { get; private set; }
        public string Notice { get; set; }
        // The hero was killed and wakes up at the altar in the next garden.
        public bool Revived { get; set; }
        Image curtain;
        Task aside = Task.CompletedTask;
        public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static GameSession Ensure()
        {
            if (Current) return Current;
            return new GameObject("Game Session").AddComponent<GameSession>();
        }

        void Awake()
        {
            if (Current && Current != this) { Destroy(gameObject); return; }
            Current = this;
            DontDestroyOnLoad(gameObject);
            // Sixty pictures a second are plenty for a garden. Faster screens show every second or third refresh.
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = Mathf.Clamp((int)(Screen.currentResolution.refreshRateRatio.value / 59), 1, 4);
            string folder = Path.Combine(Application.persistentDataPath, "Profiles");
#if CELESTIAL_CAPTURE || UNITY_EDITOR
            if (!string.IsNullOrEmpty(TestDirectory)) folder = TestDirectory;
#endif
            Store = new LocalStore(folder);
            gameObject.AddComponent<SoundBus>();
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !CELESTIAL_CAPTURE
            gameObject.AddComponent<WindowGuard>();
#endif
            var events = new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            events.transform.SetParent(transform);
            var overlay = Ui.Layer("Transition", 1000);
            overlay.parent.SetParent(transform, false);
            curtain = Ui.Cover(overlay, "Fade", Ui.Alpha(Ui.Deep, 0));
        }

#if CELESTIAL_CAPTURE || UNITY_EDITOR
        public static string TestDirectory { get; set; }
#endif

        public void Open(string name)
        {
            var data = Store.Load(name, Now, out bool recovered);
            Store.Save(name, data, Now);
            practiceLevel = 0;
            Account = name;
            Farm = new Farm(data);
            Notice = recovered ? "Đã khôi phục vườn từ bản sao lưu." : null;
        }

        public void TryGarden(int level)
        {
            var garden = PracticeGarden.Create(level);
            practiceLevel = level;
            Farm = new Farm(garden);
            Account = null;
            Notice = level == 20 ? "Vườn mẫu không lưu  ·  Bước vào Cổng Độ Kiếp phía bắc để độ kiếp." :
                level == 61 ? "Vườn mẫu không lưu  ·  Nhấn I gọi trấn thủ hoặc J chọn đạo." :
                "Vườn mẫu không lưu  ·  Nhấn J để khai tông và giao việc.";
            Enter();
        }

        public void Enter() => Travel(State.IsPlaying ? "Garden" : "Result");

        public bool Save(out string error)
        {
            error = null;
            if (Farm == null || Practice) return true;
            try
            {
                Store.Save(Account, State, Now);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ProfileException)
            {
                error = Explain(ex);
                return false;
            }
        }

        static string Explain(Exception ex)
        {
            Debug.LogWarning("Save failed: " + ex.GetType().Name);
            return ex is ProfileException ? ex.Message : "Chưa lưu được vườn. Hãy kiểm tra quyền ghi và dung lượng đĩa.";
        }

        // The regular save while playing. The disk is slow, so the answer comes later through SaveTrouble.
        public void SaveAside()
        {
            if (Farm == null || Practice || !aside.IsCompleted) return;
            try { aside = Store.SaveAside(Account, State, Now); }
            catch (ProfileException ex) { aside = Task.FromException(ex); }
        }

        public bool SaveTrouble(out string error)
        {
            error = null;
            if (!aside.IsFaulted) return false;
            error = Explain(aside.Exception.InnerException);
            aside = Task.CompletedTask;
            return true;
        }

        public bool Restart(out string error)
        {
            var previous = Farm;
            Farm = new Farm(Practice ? PracticeGarden.Create(practiceLevel) : FarmState.NewGame(State, LocalStore.Seed(Now)));
            if (!Save(out error)) { Farm = previous; return false; }
            Travel("Garden");
            return true;
        }

        // Changes a finished round and goes back to the garden, or leaves everything as it was when saving fails.
        public bool Resume(Action<FarmState> change, out string error)
        {
            string before = JsonUtility.ToJson(State);
            change(State);
            if (Save(out error)) { Travel("Garden"); return true; }
            Farm = new Farm(JsonUtility.FromJson<FarmState>(before));
            return false;
        }

        public void LogOut()
        {
            Farm = null;
            practiceLevel = 0;
            Account = null;
            Notice = null;
            Travel("MainMenu");
        }

        public void Travel(string scene)
        {
            if (!Loading) StartCoroutine(Change(scene));
        }

        IEnumerator Change(string scene)
        {
            Loading = true;
            curtain.raycastTarget = true;
            yield return Fade(0, 1, .18f);
            yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            yield return Fade(1, 0, .28f);
            curtain.raycastTarget = false;
            Loading = false;
        }

        IEnumerator Fade(float start, float end, float duration)
        {
            for (float t = 0; t < duration; t += Time.deltaTime)
            {
                curtain.color = Ui.Alpha(Ui.Deep, Mathf.SmoothStep(start, end, t / duration));
                yield return null;
            }
            curtain.color = Ui.Alpha(Ui.Deep, end);
        }

        void OnApplicationQuit() => Save(out _);
        void OnDestroy() { if (Current == this) Current = null; }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
