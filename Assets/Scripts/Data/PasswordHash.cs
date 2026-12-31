using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace CelestialFarm
{
    // PBKDF2-HMAC-SHA256. Unity's Mono needs over two seconds for a safe number of rounds, so Windows
    // computes it with its own library in a fraction of that. Both ways give exactly the same bytes.
    public static class PasswordHash
    {
        const int Size = 32;

        public static byte[] Derive(string password, byte[] salt, int rounds) =>
            Native(password, salt, rounds) ?? Managed(password, salt, rounds);

        public static byte[] Managed(string password, byte[] salt, int rounds)
        {
            using (var pbkdf = new Rfc2898DeriveBytes(password, salt, rounds, HashAlgorithmName.SHA256))
                return pbkdf.GetBytes(Size);
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        const uint Hmac = 8;

        [DllImport("bcrypt.dll", CharSet = CharSet.Unicode)]
        static extern int BCryptOpenAlgorithmProvider(out IntPtr algorithm, string id, string provider, uint flags);

        [DllImport("bcrypt.dll")]
        static extern int BCryptDeriveKeyPBKDF2(IntPtr algorithm, byte[] password, int passwordSize,
            byte[] salt, int saltSize, ulong rounds, byte[] key, int keySize, uint flags);

        [DllImport("bcrypt.dll")]
        static extern int BCryptCloseAlgorithmProvider(IntPtr algorithm, uint flags);

        // Null means the library refused, and the caller falls back to the managed version.
        public static byte[] Native(string password, byte[] salt, int rounds)
        {
            if (BCryptOpenAlgorithmProvider(out IntPtr algorithm, "SHA256", null, Hmac) != 0) return null;
            try
            {
                var secret = Encoding.UTF8.GetBytes(password);
                var key = new byte[Size];
                int status = BCryptDeriveKeyPBKDF2(algorithm, secret, secret.Length, salt, salt.Length,
                    (ulong)rounds, key, Size, 0);
                return status == 0 ? key : null;
            }
            finally { BCryptCloseAlgorithmProvider(algorithm, 0); }
        }
#else
        public static byte[] Native(string password, byte[] salt, int rounds) => null;
#endif
    }
}
