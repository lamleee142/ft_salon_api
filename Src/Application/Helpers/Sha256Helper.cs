using System.Security.Cryptography;
using System.Text;

namespace Core.Application.Helpers
{
    public static class Sha256Helper
    {
        public static string Hash(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (var sha256 = SHA256.Create())
            {
                var inputBytes = Encoding.UTF8.GetBytes(input);
                var hashBytes = sha256.ComputeHash(inputBytes);

                var sb = new StringBuilder();
                foreach (var b in hashBytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }

        public static string BuildPlainText(params string[] parts) => string.Join(' ', parts);
    }
}
