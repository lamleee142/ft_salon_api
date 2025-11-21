namespace Core.Domain.Constants
{
    public enum DeliveryWorkflowStates
    {
        [Description("Chưa giao hàng")]
        [CodeValue("Pending")]
        DELIVERY_PENDING = 1,

        [Description("Đang giao hàng")]
        [CodeValue("InProgress")]
        DELIVERY_INPROGRESS = 2,

        [Description("Giao thành công")]
        [CodeValue("Completed")]
        DELIVERY_COMPLETED = 3,
    }
}
