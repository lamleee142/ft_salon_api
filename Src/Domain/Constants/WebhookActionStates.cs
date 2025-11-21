namespace Core.Domain.Constants
{
    public enum WebhookActionStates
    {
        //Return Order States
        [Description("Duyệt bởi Sale Admin")]
        [CodeValue("return-order.sale-admin.approved")]
        WHK_RETURN_ORDER_SALE_ADMIN_APPROVED = 1,

        [Description("Từ chối bởi Sale Admin")]
        [CodeValue("return-order.sale-admin.rejected")]
        WHK_RETURN_ORDER_SALE_ADMIN_REJECTED = 2,

        [Description("Duyệt bởi Kho")]
        [CodeValue("return-order.warehouse.approved")]
        WHK_RETURN_ORDER_WAREHOUSE_APPROVED = 3,

        [Description("Từ chối bởi Kho")]
        [CodeValue("return-order.warehouse.rejected")]
        WHK_RETURN_ORDER_WAREHOUSE_REJECTED = 4,

        [Description("Duyệt bởi Sale Manager")]
        [CodeValue("return-order.sale-manager.approved")]
        WHK_RETURN_ORDER_SALE_MANAGER_APPROVED = 5,

        [Description("Từ chối bởi Sale Manager")]
        [CodeValue("return-order.sale-manager.rejected")]
        WHK_RETURN_ORDER_SALE_MANAGER_REJECTED = 6,

        [Description("Duyệt bảo hành")]
        [CodeValue("warranty.approved")]
        WHK_RETURN_WARRANTY_APPROVED = 7,

        [Description("Từ chối bảo hành")]
        [CodeValue("warranty.rejected")]
        WHK_RETURN_WARRANTY_REJECTED = 8,
    }
}
