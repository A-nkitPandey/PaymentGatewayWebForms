using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PaymentGatewayDemo.Helpers
{
    public static class PaytmChecksum
    {
        private const string Iv = "@@@@&&&&####$$$$";

        public static string GenerateSignature(string body, string merchantKey)
        {
            string salt = GenerateRandomString(4);
            string finalString = body + "|" + salt;
            string hashString = GetSha256(finalString) + salt;
            return Encrypt(hashString, merchantKey);
        }

        public static bool VerifySignature(string body, string merchantKey, string signature)
        {
            if (string.IsNullOrWhiteSpace(signature))
            {
                return false;
            }

            string paytmHash = Decrypt(signature, merchantKey);
            string salt = paytmHash.Substring(paytmHash.Length - 4);
            string calculatedHash = GetSha256(body + "|" + salt) + salt;

            return string.Equals(paytmHash, calculatedHash, StringComparison.Ordinal);
        }

        private static string GenerateRandomString(int size)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder builder = new StringBuilder(size);

            using (RNGCryptoServiceProvider provider = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[4];

                for (int i = 0; i < size; i++)
                {
                    provider.GetBytes(data);
                    uint value = BitConverter.ToUInt32(data, 0);
                    builder.Append(chars[(int)(value % (uint)chars.Length)]);
                }
            }

            return builder.ToString();
        }

        private static string GetSha256(string input)
        {
            using (SHA256Managed sha256 = new SHA256Managed())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        private static string Encrypt(string clearText, string key)
        {
            byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(Iv);
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream memoryStream = new MemoryStream())
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cryptoStream.Write(clearBytes, 0, clearBytes.Length);
                    cryptoStream.FlushFinalBlock();
                    return Convert.ToBase64String(memoryStream.ToArray());
                }
            }
        }

        private static string Decrypt(string cipherText, string key)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(Iv);
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream memoryStream = new MemoryStream(cipherBytes))
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (StreamReader reader = new StreamReader(cryptoStream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
