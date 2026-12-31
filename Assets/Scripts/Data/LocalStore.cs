using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using UnityEngine;

namespace CelestialFarm
{
    public class ProfileException : Exception
    {
        public ProfileException(string message) : base(message) { }
    }

    // Local accounts are a convenient separation of saves on a shared computer.
    // Never treat an editable local save as a trusted authority for online gameplay.
    public sealed class LocalStore
    {
        public const string Guest = "$guest";
        public const long MaxAbsence = 60L * 86400;
        const int Iterations = 600000;
        const string WrongLogin = "Tên tài khoản hoặc mật khẩu chưa đúng.";
        readonly string folder;
        readonly object disk = new object();
        int lastSave;
        static readonly Regex AccountName = new Regex("^[a-zA-Z0-9_]{3,20}$");

        [Serializable]
        class Credentials
        {
            public string name;
            public string salt;
            public string verifier;
            public int iterations;
        }

        public LocalStore(string folder)
        {
            this.folder = folder;
        }

        public static string Normalize(string name)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name) || !AccountName.IsMatch(name))
                throw new ProfileException("Tên cần 3–20 ký tự, gồm chữ không dấu, số hoặc gạch dưới.");
            return name.ToLowerInvariant();
        }

        string AccountPath(string name) => Path.Combine(folder, "account-" + Normalize(name) + ".json");

        public string SavePath(string name) => Path.Combine(folder, name == Guest ? "guest.json" :
            "garden-" + Normalize(name) + ".json");

        static byte[] Derive(string password, byte[] salt) => PasswordHash.Derive(password, salt, Iterations);

        // Called on a worker. JsonUtility's plain serializable objects do not use the scene API.
        public string Authenticate(string name, string password, bool register)
        {
            string path = AccountPath(name);
            if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 64 ||
                string.IsNullOrWhiteSpace(password))
                throw new ProfileException("Mật khẩu cần từ 8 đến 64 ký tự.");
            if (register)
            {
                Directory.CreateDirectory(folder);
                if (File.Exists(path)) throw new ProfileException("Tên này đã được dùng. Hãy đăng nhập.");
                var salt = new byte[16];
                using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
                var record = new Credentials
                {
                    name = name.Trim(), salt = Convert.ToBase64String(salt), iterations = Iterations,
                    verifier = Convert.ToBase64String(Derive(password, salt))
                };
                WriteJson(path, JsonUtility.ToJson(record, true), true);
                return record.name;
            }

            if (!File.Exists(path)) throw new ProfileException(WrongLogin);
            try
            {
                var record = JsonUtility.FromJson<Credentials>(ReadSmallFile(path));
                if (record == null || !string.Equals(name.Trim(), record.name, StringComparison.OrdinalIgnoreCase) ||
                    record.iterations != Iterations || record.salt == null || record.verifier == null)
                    throw new FormatException();
                var salt = Convert.FromBase64String(record.salt);
                var expected = Convert.FromBase64String(record.verifier);
                if (salt.Length != 16 || expected.Length != 32) throw new FormatException();
                if (!CryptographicOperations.FixedTimeEquals(Derive(password, salt), expected))
                    throw new ProfileException(WrongLogin);
                return record.name;
            }
            catch (Exception error) when (error is FormatException || error is ArgumentException)
            {
                throw new ProfileException("Hồ sơ đăng nhập bị lỗi. Dữ liệu vườn vẫn được giữ lại.");
            }
        }

        public static uint Seed(long now) => (uint)now | 1;

        static string ReadSmallFile(string path)
        {
            if (new FileInfo(path).Length > 128 * 1024) throw new FormatException();
            return File.ReadAllText(path, Encoding.UTF8);
        }

        static FarmState TryRead(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                var state = JsonUtility.FromJson<FarmState>(ReadSmallFile(path));
                return state != null && state.Upgrade() && state.Valid() ? state : null;
            }
            catch (Exception error) when (error is ArgumentException || error is FormatException)
            {
                return null;
            }
        }

        static void WriteJson(string path, string json, bool createOnly = false)
        {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(json);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                // Keep the last good backup even when recovering from a damaged primary.
                if (!createOnly && File.Exists(path))
                    File.Replace(temp, path, TryRead(path) == null ? null : path + ".bak");
                else
                    File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp)) File.Delete(temp);
            }
        }

        static string Pack(FarmState state, long now)
        {
            if (!state.Valid()) throw new ProfileException("Dữ liệu vườn không hợp lệ. Đã giữ bản lưu trước.");
            state.savedUtc = now;
            return JsonUtility.ToJson(state, true);
        }

        public void Save(string name, FarmState state, long now)
        {
            string json = Pack(state, now);
            Interlocked.Increment(ref lastSave);
            lock (disk) Write(name, json);
        }

        void Write(string name, string json)
        {
            Directory.CreateDirectory(folder);
            WriteJson(SavePath(name), json);
        }

        // The regular saves during play wait for the disk on a worker, so no frame is late.
        // Once a newer save has started, an older one that is still waiting is dropped.
        public Task SaveAside(string name, FarmState state, long now)
        {
            string json = Pack(state, now);
            int number = Interlocked.Increment(ref lastSave);
            return Task.Run(() =>
            {
                lock (disk)
                    if (number == Volatile.Read(ref lastSave)) Write(name, json);
            });
        }

        // Watered plants keep growing by the real clock while the game is closed, for two months at most.
        // A clock that was set back adds nothing.
        public static void CatchUp(FarmState state, long now)
        {
            if (state.savedUtc > 0 && now > state.savedUtc)
                new Farm(state).Field.Rest(Math.Min(MaxAbsence, now - state.savedUtc));
            state.savedUtc = now;
        }

        public FarmState Load(string name, long now, out bool recovered)
        {
            string path = SavePath(name);
            recovered = false;
            var state = TryRead(path);
            if (state == null)
            {
                if (!File.Exists(path) && !File.Exists(path + ".bak")) return FarmState.NewGame(null, Seed(now));
                state = TryRead(path + ".bak");
                if (state == null)
                    throw new ProfileException("Cả hai bản lưu đều lỗi. Đã giữ nguyên tệp để khôi phục.");
                recovered = true;
            }
            CatchUp(state, now);
            return state;
        }
    }
}
