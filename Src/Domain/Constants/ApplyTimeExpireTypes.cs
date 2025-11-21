namespace Core.Domain.Constants
{
    public enum ApplyTimeExpireTypes
    {
        [Description("Số ngày")]
        [CodeValue("Day")]
        Day = 1,

        [Description("Số tháng")]
        [CodeValue("Month")]
        Month = 2,
    }
}
