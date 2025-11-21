namespace Core.Domain.Constants
{
    public enum PeriodTypes
    {
        [Description("Ngày")]
        [CodeValue("Date")]
        Date = 1,

        [Description("Tháng")]
        [CodeValue("Month")]
        Month = 2,

        [Description("Năm")]
        [CodeValue("Year")]
        Year = 3
    }
}
