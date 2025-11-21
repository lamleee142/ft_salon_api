using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Core.Application.Helpers
{
    public static class WordHelper
    {
        private static readonly Regex PlaceholderRegex = new Regex("##(.*?)##", RegexOptions.Compiled);

        public static void ReplacePlaceholders(OpenXmlCompositeElement element, Dictionary<string, string> replacements)
        {
            string text = element.InnerText;
            if (!text.Contains("##")) return;

            // Lấy tất cả các đoạn văn bản trong element
            var paragraphs = element.Descendants<Paragraph>();

            foreach (var paragraph in paragraphs)
            {
                if (!PlaceholderRegex.IsMatch(paragraph.InnerText)) continue;

                // Lấy tất cả các Text element trong các Run của paragraph
                var texts = paragraph.Descendants<Text>().ToList();
                if (texts.Count == 0) continue;

                // Nối tất cả text lại để xử lý các placeholder bị ngắt quãng
                var fullText = string.Concat(texts.Select(t => t.Text));

                // Thay thế tất cả placeholder tìm thấy trong chuỗi đã nối
                string replacedText = PlaceholderRegex.Replace(fullText, match =>
                {
                    string key = match.Value; // Ví dụ: "##Đơn hàng.Khách hàng##"
                    return replacements.TryGetValue(key, out var value) ? value : key;
                });

                var firstText = texts[0];
                firstText.Text = replacedText;

                // Xóa các Text element thừa
                for (int i = 1; i < texts.Count; i++)
                {
                    texts[i].Text = string.Empty;
                }
            }
        }

        public static void ReplaceTextInRow(TableRow row, Dictionary<string, string> replacements)
        {
            if (row == null || replacements == null) return;

            var texts = row.Descendants<Text>().ToList();
            if (!texts.Any()) return;

            foreach (var text in texts)
            {
                foreach (var replacement in replacements)
                {
                    if (text.Text.Contains(replacement.Key))
                    {
                        text.Text = text.Text.Replace(replacement.Key, replacement.Value);
                    }
                }
            }
        }

        internal static void ReplaceTextInRow(DocumentFormat.OpenXml.Drawing.TableRow tableRow, Dictionary<string, string> rowReplacements)
        {
            throw new NotImplementedException();
        }
    }
}