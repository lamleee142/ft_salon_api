namespace Core.Domain.Constants
{
    public enum MPosPaymentOrderStates
    {
        [Description("Chưa thanh toán")]
        Unpaid = 1,

        [Description("Đang xử lý")]
        Processing = 2,

        [Description("Yêu cầu không thể thực hiện hoặc có lỗi ")]
        Pending = 90,

        [Description("Khách hàng có 2 phút để thực hiện thanh toán. Nếu quá thời gian này, hệ thống sẽ tự động cập nhật trạng thái từ 90 - PENDING sang REJECT")]
        Rejected = 91,

        [Description("Yêu cầu không thể thực hiện hoặc có lỗi ")]
        Fail = 97,

        [Description("Giao dịch/yêu cầu đã được xử lý HOÀN thành công.")]
        Refund = 99,

        [Description("Thành công")]
        Paid = 100,

        [Description("Kết toán")]
        Settled = 104,

        [Description("Đã có 1 giao dịch thanh toán được gửi đi, nhưng nó bị ĐẢO do một vài sự cố từ ngân hàng. " +
            "Bạn nên tạo một yêu cầu thanh toán mới và yêu cầu khách hàng thực hiện lại thanh toán. ")]
        Reversed = 101,

        [Description("Đã hủy")]
        Cancelled = 4,

        [Description("Đã hủy")]
        Voided = 102,

        [Description("Đã có một giao dịch thành công, nhưng chúng tôi cần lấy thêm chữ kí của chủ thẻ cho giao dịch này.")]
        PedingSignature = 103,

        [Description("Đang chờ duyệt hoàn tiền")]
        UnderReview = 5,
    }
}
