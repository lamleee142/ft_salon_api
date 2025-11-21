namespace Core.Application.Helpers
{
    public static class DateTimeHelper
    {
        private const string FullDateTimeOffsetFormat = "yyyy-MM-ddTHH:mm:ss.fffffffzzz";

        public static DateTime EndOfDayAtFivePM(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 16, 59, 59);
        }

        public static DateTime StartOfDayAtFivePM(DateTime date)
        {
            return new DateTime(date.Year, date.Month, date.Day, 17, 00, 00);
        }

        public static string ToFullString(this DateTimeOffset dateTime)
        {
            return dateTime.ToString(FullDateTimeOffsetFormat);
        }
    }
}
