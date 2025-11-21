namespace Core.Domain.Constants
{
    public enum PaymentOrderObjectTypes
    {
        [Description("Không rõ")]
        [CodeValue("Unknown")]
        Unknown = -1,

        [Description("Đặt hàng")]
        [CodeValue("Order")]
        Order = 1,

        [Description("Trả hàng")]
        [CodeValue("ReturnOrder")]
        ReturnOrder = 2,

        [Description("Công nợ khách hàng")]
        [CodeValue("CustomerDebt")]
        CustomerDebt = 3,

        [Description("Thu hàng loạt")]
        [CodeValue("Multiple")]
        Multiple = 4,
    }
}
