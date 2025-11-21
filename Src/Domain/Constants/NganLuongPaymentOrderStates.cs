namespace Core.Domain.Constants
{
    public enum NganLuongPaymentOrderStates
    {
        [Description("Chưa thanh toán")]
        Unpaid = 1,

        [Description("Đang xử lý")]
        Processing = 2,

        [Description("Đã thanh toán")]
        Paid = 3,

        [Description("Đã hủy")]
        Cancelled = 4,

        [Description("Đang chờ duyệt hoàn tiền")]
        UnderReview = 5,

        [Description("Đang hoàn tiền")]
        Refunding = 6,

        [Description("Đã hoàn tiền")]
        Refunded = 7,

        [Description("Đang rút tiền")]
        Withdrawing = 8,

        [Description("Đã rút tiền")]
        Withdrawn = 9,

        [Description("Đang chờ phê duyệt trả góp")]
        AwaitingInstallmentApproval = 10,

        [Description("Giao dịch thất bại")]
        Failed = 12
    }
}
