namespace Core.Domain.Constants
{
    public enum ObjectTypes
    {
        [Description("Admin đơn đặt hàng")]
        [CodeValue("AdminOrder")]
        AdminOrder = -2,

        [Description("Liên hệ")]
        [CodeValue("Contact")]
        Contact = -1,

        [Description("Phiếu thanh toán")]
        [CodeValue("PaymentOrder")]
        PaymentOrder = 1,

        [Description("Đơn đặt hàng")]
        [CodeValue("Order")]
        Order = 2,

        [Description("Phiếu bảo hành")]
        [CodeValue("Warranty")]
        Warranty = 3,

        [Description("Đơn trả hàng")]
        [CodeValue("ReturnOrder")]
        ReturnOrder = 4,

        [Description("Giao dịch nạp tiền")]
        [CodeValue("MainWalletDeposit")]
        MainWalletDeposit = 5,

        [Description("Giao dịch rút tiền")]
        [CodeValue("MainWalleWithdraw")]
        MainWalletWithdraw = 6,

        [Description("Chỉnh sử Ví tiền ")]
        [CodeValue("MainWalleWithdraw")]
        MainWalletAdjustment = 7,

        [Description("Lịch sử giao dịch")]
        [CodeValue("MembershipHistory")]
        MembershipHistory = 8,

        [Description("Chỉnh sửa ví khuyến mãi")]
        [CodeValue("BonusWalletAdjustment")]
        BonusWalletAdjustment = 9,

        [Description("Ví khuyến mãi")]
        [CodeValue("PromotionWalletItem")]
        PromotionWalletItem = 10,

        [Description("Lịch sử giao dịch")]
        [CodeValue("BonusWalletHistory")]
        BonusWalletHistory = 11,

        [Description("Khách hàng")]
        [CodeValue("Customer")]
        Customer = 12,

        [Description("Yêu cầu đổi/trả hàng")]
        [CodeValue("ReturnOrderRequest")]
        ReturnOrderRequest = 13,

        [Description("Công nợ")]
        [CodeValue("CustomerDebtPeriod")]
        CustomerDebtPeriod = 14,

        [Description("Đơn giao hàng")]
        [CodeValue("DeliveryOrder")]
        DeliveryOrder = 15,

        [Description("Phiên thanh toán")]
        [CodeValue("PaymentSession")]
        PaymentSession = 16,
    }
}
