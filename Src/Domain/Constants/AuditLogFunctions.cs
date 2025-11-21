namespace Core.Domain.Constants
{
    public enum AuditLogFunctions
    {
        [Description("Khách hàng")]
        Customer = 1,

        [Description("Đơn đặt hàng")]
        Order = 2,

        [Description("Đơn trả hàng")]
        ReturnOrder = 3,

        [Description("Yêu cầu đổi/trả hàng")]
        ReturnOrderRequest = 4,

        [Description("Phiếu bảo hành")]
        Warranty = 5,

        [Description("Giao dịch rút tiền")]
        MainWalletWithdraw = 6,

        [Description("Hàng hóa")]
        Product = 7,

        [Description("Nhân viên")]
        Staff = 8,

        [Description("Thông báo")]
        Notification = 9,

        [Description("Sale thị trường")]
        Marketting = 10,

        [Description("Tài khoản")]
        Account = 11,
    }
}
