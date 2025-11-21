namespace Core.Application.Helpers
{
    public static class PhoneHelper
    {
        public static string NormalizePhoneNumber(string? phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return string.Empty;
            }

            return Regex.Replace(phoneNumber, @"\D", string.Empty);
        }
    }
}
