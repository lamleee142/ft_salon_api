namespace Core.Domain.Constants
{
    public enum PaymentOrderDocumentTypes
    {
        [Description("Tất cả")]
        [CodeValue("All")]
        All = 0,

        [Description("Thu")]
        [CodeValue("Receive")]
        Receive = 1,

        [Description("Chi")]
        [CodeValue("Payment")]
        Payment = 2,
    }
}
