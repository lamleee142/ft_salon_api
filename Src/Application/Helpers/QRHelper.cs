using QRCoder;

namespace Core.Application.Helpers
{
    public static class QRHelper
    {
        public static string GenerateQRCode(string text, int moduleSize = 5)
        {
            using (var qrGenerator = new QRCodeGenerator())
            {
                using (var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q))
                {
                    using (var qrCode = new Base64QRCode(qrCodeData))
                    {
                        var qrCodeImageAsBase64 = qrCode.GetGraphic(moduleSize);

                        return qrCodeImageAsBase64;
                    }
                }
            }
        }

        public static string GetQRCodeFromMPos(string input)
        {
            return Regex.Replace(input, @" Thanh toan cho don.*$", string.Empty);
        }

        public static IFormFile GenerateQrAsFormFile(string text, string fileName = "qrcode.png")
        {
            using var qrGen = new QRCodeGenerator();
            var data = qrGen.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);

            var png = new PngByteQRCode(data);
            var bytes = png.GetGraphic(20);

            var ms = new MemoryStream(bytes);
            return new FormFile(ms, 0, ms.Length, "qr", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        public static string ConvertToBase64(IFormFile file)
        {
            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                var fileBytes = ms.ToArray();
                return Convert.ToBase64String(fileBytes);
            }
        }
    }
}
