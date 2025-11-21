namespace Core.Domain.Constants
{
    public enum NotificationTenplateCodeTypes
    {
        [Description("Đơn hàng")]
        [CodeValue("ORDER_CREATED")]
        ORDER_CREATED = 1,

        [Description("Đơn hàng")]
        [CodeValue("ORDER_CONFIRMED")]
        ORDER_CONFIRMED = 2,

        [Description("Đơn hàng")]
        [CodeValue("ORDER_SHIPPED")]
        ORDER_SHIPPED = 3,

        [Description("Đơn hàng")]
        [CodeValue("ORDER_DELIVERED")]
        ORDER_DELIVERED = 4,

        [Description("Ví tiền")]
        [CodeValue("WALLET_TOPUP_SUCCESS")]
        WALLET_TOPUP_SUCCESS = 5,

        [Description("Ví tiền")]
        [CodeValue("WITHDRAWAL_REQUEST_ACCEPTED")]
        WITHDRAWAL_REQUEST_ACCEPTED = 6,

        [Description("Ví tiền")]
        [CodeValue("WITHDRAWAL_COMPLETED")]
        WITHDRAWAL_COMPLETED = 7,

        [Description("Ví tiền")]
        [CodeValue("WITHDRAWAL_REJECTED")]
        WITHDRAWAL_REJECTED = 8,

        [Description("Hệ thống")]
        [CodeValue("REGISTRATION_COMPLETE_LIMITED_ACCESS")]
        REGISTRATION_COMPLETE_LIMITED_ACCESS = 9,

        [Description("Hệ thống")]
        [CodeValue("REGISTRATION_WAITING_FOR_REVIEW")]
        REGISTRATION_WAITING_FOR_REVIEW = 10,

        [Description("Hệ thống")]
        [CodeValue("REGISTRATION_APPROVED")]
        REGISTRATION_APPROVED = 11,

        [Description("Hệ thống")]
        [CodeValue("REGISTRATION_REJECTED")]
        REGISTRATION_REJECTED = 12,

        [Description("Hệ thống")]
        [CodeValue("MEMBERSHIP_UPGRADE")]
        MEMBERSHIP_UPGRADE = 13,

        [Description("Hệ thống")]
        [CodeValue("MEMBERSHIP_LOST")]
        MEMBERSHIP_LOST = 14,

        [Description("Hệ thống")]
        [CodeValue("MEMBERSHIP_DOWNGRADE")]
        MEMBERSHIP_DOWNGRADE = 15,

        [Description("Công nợ")]
        [CodeValue("DEBT_DUE_REMINDER")]
        DEBT_DUE_REMINDER = 16,

        [Description("Công nợ")]
        [CodeValue("DEBT_PAYMENT_CONFIRMED")]
        DEBT_PAYMENT_CONFIRMED = 17,

        [Description("Khuyến mãi")]
        [CodeValue("PROMOTION_NEW")]
        PROMOTION_NEW = 18,

        [Description("Đổi/Trả hàng")]
        [CodeValue("EXCHANGE_RETURN_REQUEST_CREATED")]
        EXCHANGE_RETURN_REQUEST_CREATED = 19,

        [Description("Đổi/Trả hàng")]
        [CodeValue("EXCHANGE_RETURN_REQUEST_APPROVED")]
        EXCHANGE_RETURN_REQUEST_APPROVED = 20,

        [Description("Đổi/Trả hàng")]
        [CodeValue("EXCHANGE_RETURN_REQUEST_REJECTED")]
        EXCHANGE_RETURN_REQUEST_REJECTED = 21,

        [Description("Đổi/Trả hàng")]
        [CodeValue("EXCHANGE_RETURN_REQUEST_COMPLETED")]
        EXCHANGE_RETURN_REQUEST_COMPLETED = 22,

        [Description("Bảo hành")]
        [CodeValue("WARRANTY_REQUEST_CREATED")]
        WARRANTY_REQUEST_CREATED = 23,

        [Description("Bảo hành")]
        [CodeValue("WARRANTY_REQUEST_APPROVED")]
        WARRANTY_REQUEST_APPROVED = 24,

        [Description("Bảo hành")]
        [CodeValue("WARRANTY_REQUEST_REJECTED")]
        WARRANTY_REQUEST_REJECTED = 25,

        [Description("Bảo hành")]
        [CodeValue("WARRANTY_REQUEST_COMPLETED")]
        WARRANTY_REQUEST_COMPLETED = 26
    }
}
