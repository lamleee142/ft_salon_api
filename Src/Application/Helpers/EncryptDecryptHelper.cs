using System.Security.Cryptography;
using System.Text;

namespace Core.Application.Helpers
{
    public static class EncryptDecryptHelper
    {
        public static string Encrypt(string key, string plainText, int length = 32)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Chuỗi cần mã hóa không được để trống hoặc null.", nameof(plainText));

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key.PadRight(length, ' '));
                aes.GenerateIV();

                using (MemoryStream ms = new MemoryStream())
                {
                    ms.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(plainText);
                        }
                    }

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string Decrypt(string key, string cipherText, int length = 32)
        {
            if (string.IsNullOrEmpty(cipherText))
                throw new ArgumentException("Chuỗi mã hóa không được để trống hoặc null.", nameof(cipherText));

            try
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(key.PadRight(length, ' '));

                    using (MemoryStream ms = new MemoryStream(cipherBytes))
                    {
                        byte[] iv = new byte[16];
                        ms.Read(iv, 0, iv.Length);
                        aes.IV = iv;

                        using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                        {
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();
                            }
                        }
                    }
                }
            }
            catch
            {
                throw new UnauthorizedException();
            }
        }
    }
}
