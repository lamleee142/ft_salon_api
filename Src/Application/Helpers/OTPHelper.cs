using System.Text;
using OtpNet;

namespace Core.Application.Helpers
{
    public static class OTPHelper
    {
        public static string GenerateTotp(string secretKey, int timeStep = 60 * 5, int totpSize = 6)
        {
            var totp = new Totp(Encoding.UTF8.GetBytes(secretKey), step: timeStep, mode: OtpHashMode.Sha1, totpSize: totpSize);

            return totp.ComputeTotp(DateTime.UtcNow);
        }

        public static bool ValidateTotp(string totpCode, string secretKey, int timeStep = 60 * 5, int totpSize = 6)
        {
            var totp = new Totp(Encoding.UTF8.GetBytes(secretKey), step: timeStep, mode: OtpHashMode.Sha1, totpSize: totpSize);
            long timeStepMatched;

            return totp.VerifyTotp(totpCode, out timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);
        }
    }
}
