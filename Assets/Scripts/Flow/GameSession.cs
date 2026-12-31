using System;
using System.Collections;
using System.IO;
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
        public string DisplayName => Account == LocalStore.Guest ? "Khách" : Account;
        public Farm Farm { get; private set; }
        public FarmState State => Farm?.State;
        public bool Loading { get; private set; }
        public string Notice { get; set; }
        Image curtain;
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
            Application.targetFrameRate = 60;
            string folder = Path.Combine(Application.persistentDataPath, "Profiles");
#if CELESTIAL_CAPTURE || UNITY_EDITOR
            if (!string.IsNullOrEmpty(TestDirectory)) folder = TestDirectory;
#endif
            Store = new LocalStore(folder);
            gameObject.AddComponent<SoundBus>();
            var events = new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            events.transform.SetParent(transform);
            var overlay = Ui.Layer("Transition", 1000);
            overlay.parent.SetParent(transform, false);
            curtain = Ui.Image(overlay, "Fade", null, 0, 0, 1600, 900, Ui.Alpha(Ui.Deep, 0));
        }

#if CELESTIAL_CAPTURE || UNITY_EDITOR
        public static string TestDirectory { get; set; }
#endif

        public void Open(string name)
        {
            var data = Store.Load(name, Now, out bool recovered);
            Store.Save(name, data, Now);
            Account = name;
            Farm = new Farm(data);
            Notice = recovered ? "Đã khôi phục vườn từ bản sao lưu." : null;
        }

        public void Enter() => Travel(State.IsPlaying ? "Garden" : "Result");

        public bool Save(out string error)
        {
            error = null;
            if (Farm == null) return true;
            try
            {
                Store.Save(Account, State, Now);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ProfileException)
            {
                error = ex is ProfileException ? ex.Message : "Chưa lưu được vườn. Hãy kiểm tra quyền ghi và dung lượng đĩa.";
                Debug.LogWarning("Save failed: " + ex.GetType().Name);
                return false;
            }
        }

        public bool Restart(out string error)
        {
            var previous = Farm;
            Farm = new Farm(FarmState.NewGame(State));
            if (!Save(out error)) { Farm = previous; return false; }
            Travel("Garden");
            return true;
        }

        public void LogOut()
        {
            Farm = null;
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
            for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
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
