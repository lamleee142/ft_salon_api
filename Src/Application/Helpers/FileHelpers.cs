namespace Core.Application.Helpers
{
    public static class FileHelpers
    {
        public static IFormFile ConvertWorkbookToFormFile(XLWorkbook workbook, string fileName = "report.xlsx")
        {
            var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            IFormFile formFile = new FormFile(stream, 0, stream.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            };

            return formFile;
        }

        public static IFormFile Base64ToIFormFile(string base64String, string fileName)
        {
            // Nếu base64 có prefix kiểu "data:image/png;base64,...", cắt bỏ phần đó
            var base64Parts = base64String.Split(',');
            var pureBase64 = base64Parts.Length > 1 ? base64Parts[1] : base64Parts[0];

            // Chuyển chuỗi base64 thành mảng byte
            byte[] bytes = Convert.FromBase64String(pureBase64);

            // Tạo stream từ byte[]
            var stream = new MemoryStream(bytes);

            // Tạo IFormFile từ stream
            var file = new FormFile(stream, 0, bytes.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = GetContentType(fileName)
            };

            return file;
        }

        private static string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };
        }
    }
}
