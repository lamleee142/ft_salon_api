namespace Core.Domain.Constants
{
    public enum Workflows
    {
        [Description("Luồng phiếu thanh toán")]
        [CodeValue("PAYMENT_ORDER_WORKFLOW")]
        PAYMENT_ORDER_WORKFLOW = 1,

        [Description("Luồng đơn đặt hàng")]
        [CodeValue("ORDER_WORKFLOW")]
        ORDER_WORKFLOW = 2,

        [Description("Luồng phiếu bảo hành")]
        [CodeValue("WARRANTY_WORKFLOW")]
        WARRANTY_WORKFLOW = 3,

        [Description("Luồng đơn trả hàng")]
        [CodeValue("RETURN_ORDER_WORKFLOW")]
        RETURN_ORDER_WORKFLOW = 4,

        [Description("Luồng nạp tiền")]
        [CodeValue("MAINWALLETDEPOSIT_WORKFLOW")]
        MAINWALLETDEPOSIT_WORKFLOW = 5,

        [Description("Luồng rút tiền")]
        [CodeValue("MAINWALLETWITHDRAW_WORKFLOW")]
        MAINWALLETWITHDRAW_WORKFLOW = 6,

        [Description("Luồng xử lý ví chính")]
        [CodeValue("MAINWALLETADJUSTMENT_WORKFLOW")]
        MAINWALLETADJUSTMENT_WORKFLOW = 7,

        [Description("Lịch sử số tiền")]
        [CodeValue("PROMOTIONWALLETITEM_WORKFLOW")]
        PROMOTIONWALLETITEM_WORKFLOW = 8,

        [Description("Luồng xử lý rút tiền")]
        [CodeValue("BONUSWALLETHISTORY_WORKFLOW")]
        BONUSWALLETHISTORY_WORKFLOW = 9,

        [Description("Luồng xử lý Ví khuyến mãi ")]
        [CodeValue("BONUSWALLETADJUSTMENT_WORKFLOW")]
        BONUSWALLETADJUSTMENT_WORKFLOW = 10,

        [Description("Luồng kỳ công nợ")]
        [CodeValue("CUSTOMER_DEBT_PERIOD_WORKFLOW")]
        CUSTOMER_DEBT_PERIOD_WORKFLOW = 11,

        [Description("Luồng yêu cầu đổi/trả hàng")]
        [CodeValue("RETURN_ORDER_REQUEST_WORKFLOW")]
        RETURN_ORDER_REQUEST_WORKFLOW = 12,

        [Description("Công nợ")]
        [CodeValue("CUSTOMER_DEBT_WORKFLOW")]
        CUSTOMER_DEBT_WORKFLOW = 13,

        [Description("Đơn giao hàng")]
        [CodeValue("DELIVERY_ORDER_WORKFLOW")]
        DELIVERY_ORDER_WORKFLOW = 14,

        [Description("Phiên thanh toán")]
        [CodeValue("PAYMENT_SESSION_WORKFLOW")]
        PAYMENT_SESSION_WORKFLOW = 15,

        [Description("Luồng đơn đặt hàng Admin")]
        [CodeValue("ADMIN_ORDER_WORKFLOW")]
        ADMIN_ORDER_WORKFLOW = 16,

        [Description("Luồng đơn hàng khách đến lấy")]
        [CodeValue("CUSTOMER_PICKUP_ORDER_WORKFLOW")]
        CUSTOMER_PICKUP_ORDER_WORKFLOW = 17,
    }
}
