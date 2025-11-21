namespace Core.Domain.Constants
{
    public enum AmisOrderDeliveryStates
    {
        [Description("Chưa giao hàng")]
        NotDelivered = 1,

        [Description("Đã giao hàng một phần")]
        PartiallyDelivered = 2,

        [Description("Đã giao hàng")]
        Delivered = 3,
    }
}
