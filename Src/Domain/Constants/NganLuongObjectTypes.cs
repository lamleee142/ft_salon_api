namespace Core.Domain.Constants
{
    public enum NganLuongObjectTypes
    {
        [Description("Phiếu thanh toán")]
        [CodeValue("PaymentOrder")]
        PaymentOrder = 1,

        [Description("Tiền gửi")]
        [CodeValue("Deposit")]
        Deposit = 2,
    }
}
