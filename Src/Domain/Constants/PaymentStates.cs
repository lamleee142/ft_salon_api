namespace Core.Domain.Constants
{
    public enum PaymentStates
    {
        [Description("Chưa thanh toán")]
        [CodeValue("Unpaid")]
        Unpaid = 1,

        [Description("Thanh toán một phần")]
        [CodeValue("PartiallyPaid")]
        PartiallyPaid = 2,

        [Description("Đã thanh toán")]
        [CodeValue("Paid")]
        Paid = 3,
    }
}
