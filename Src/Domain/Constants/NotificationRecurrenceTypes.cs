namespace Core.Domain.Constants
{
    public enum NotificationRecurrenceTypes
    {
        [Description("Không lặp lại")]
        [CodeValue("None")]
        None = 0,

        [Description("Hàng ngày")]
        [CodeValue("Daily")]
        Daily = 1,

        [Description("Hàng tuần")]
        [CodeValue("Weekly")]
        Weekly = 2,

        [Description("Hàng tháng")]
        [CodeValue("Monthly")]
        Monthly = 3,

        [Description("Hàng năm")]
        [CodeValue("Yearly")]
        Yearly = 4,
    }
}