namespace Core.Domain.Constants
{
    public enum PrepaidTransactionTypes
    {
        [Description("Nạp tiền")]
        [CodeValue("TopUp")]
        TopUp = 1,

        [Description("Sử dụng")]
        [CodeValue("Usage")]
        Usage = 2,

        [Description("Hoàn tiền")]
        [CodeValue("Refund")]
        Refund = 3,
    }
}