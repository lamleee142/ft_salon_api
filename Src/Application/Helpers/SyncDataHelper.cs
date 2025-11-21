namespace Core.Application.Helpers
{
    public static class SyncDataHelper
    {
        public static string? FormatPhone(string? input)
        {
            if (input.IsNullOrEmpty()) return null;

            input = input.Replace(" ", string.Empty);
            input = input.Replace(".", string.Empty);
            if (input.StartsWith("+84")) input = "0" + input[3..];

            if (input.IsNullOrEmpty() || input.Any(x => !char.IsDigit(x))) return null;
            return input;
        }

        public static string? FormatEmail(string? input)
        {
            if (input.IsNullOrEmpty()) return null;
            return input;
        }
    }
}
