using System.Security.Cryptography;
using System.Text;

namespace PaymentGatewayDemo.Helpers
{
    public static class EasebuzzHashHelper
    {
        public static string GenerateRequestHash(string key, string txnId, string amount, string productInfo, string firstName, string email, string salt)
        {
            string raw = key + "|" + txnId + "|" + amount + "|" + productInfo + "|" + firstName + "|" + email + "|||||||||||" + salt;
            return ToSha512(raw);
        }

        public static string GenerateResponseHash(string status, string additionalCharges, string salt, string key, string txnId, string amount, string productInfo, string firstName, string email)
        {
            string baseSequence = status + "|||||||||||" + email + "|" + firstName + "|" + productInfo + "|" + amount + "|" + txnId + "|" + key;
            string raw = string.IsNullOrWhiteSpace(additionalCharges)
                ? salt + "|" + baseSequence
                : additionalCharges + "|" + salt + "|" + baseSequence;

            return ToSha512(raw);
        }

        private static string ToSha512(string raw)
        {
            using (SHA512Managed sha = new SHA512Managed())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                StringBuilder builder = new StringBuilder(bytes.Length * 2);

                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
