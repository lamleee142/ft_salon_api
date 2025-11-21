namespace Core.Domain.Constants
{
    public enum PromotionWalletItemWorkflowStates
    {
        [Description("Còn hạn")]
        [CodeValue("PROMOTIONWWALLET_DRAFT")]
        PROMOTION_WALLET_ITEM_UNEXPIRED = 1,

        [Description("Sắp hết hạn")]
        [CodeValue("PROMOTION_WALLET_ITEM_EXPIRING_SOON")]
        PROMOTION_WALLET_ITEM_EXPIRING_SOON = 2,

        [Description("Đã sử dụng")]
        [CodeValue("PROMOTION_WALLET_ITEM_USED")]
        PROMOTION_WALLET_ITEM_USED = 3,

        [Description("Hết hạn")]
        [CodeValue("PROMOTIONWWALLET_CANCELLED")]
        PROMOTION_WALLET_ITEM_EXPIRED = -1,
    }
}
