using System.Security.Cryptography;
using System.Text;

namespace Core.Application.Helpers
{
    public static class Md5Helper
    {
        public static string Hash(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            using (var md5 = MD5.Create())
            {
                var inputBytes = Encoding.UTF8.GetBytes(input);
                var hashBytes = md5.ComputeHash(inputBytes);

                var sb = new StringBuilder();
                foreach (var b in hashBytes)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }

        public static string BuildPlainText(params string[] parts) => string.Join("|", parts);
    }
}
