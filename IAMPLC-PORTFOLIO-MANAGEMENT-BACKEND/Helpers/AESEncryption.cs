using System.Security.Cryptography;
using System.Text;

namespace PortfolioManagement.Helpers
{
    /// <summary>
    /// Same algorithm as the User Management System (AES, Rfc2898 key derivation, same salt),
    /// so passwords stored in UNIT.USER_INFO.USER_PASS can be verified here.
    /// The key is read from appsettings.json (Encryption:Key) instead of being hard-coded;
    /// it must be the same value as in User Management's AESEncryption.cs.
    /// </summary>
    public static class AESEncryption
    {
        private static string? _encryptionKey;

        private static readonly byte[] Salt =
            { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };

        public static void Init(string encryptionKey)
        {
            if (string.IsNullOrWhiteSpace(encryptionKey))
                throw new ArgumentException("Encryption key is required.", nameof(encryptionKey));
            _encryptionKey = encryptionKey;
        }

        private static string Key =>
            _encryptionKey ?? throw new InvalidOperationException("AESEncryption.Init was not called.");

        public static string Encrypt(string clearText)
        {
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using Aes encryptor = Aes.Create();
#pragma warning disable SYSLIB0041 // keep identical derivation to User Management
            using var pdb = new Rfc2898DeriveBytes(Key, Salt);
#pragma warning restore SYSLIB0041
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);

            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cs.Write(clearBytes, 0, clearBytes.Length);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using Aes encryptor = Aes.Create();
#pragma warning disable SYSLIB0041
            using var pdb = new Rfc2898DeriveBytes(Key, Salt);
#pragma warning restore SYSLIB0041
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);

            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cs.Write(cipherBytes, 0, cipherBytes.Length);
            }
            return Encoding.Unicode.GetString(ms.ToArray());
        }
    }
}
