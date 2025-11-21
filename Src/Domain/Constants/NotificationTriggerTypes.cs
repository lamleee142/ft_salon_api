namespace Core.Domain.Constants
{
    public enum NotificationTargetTypes
    {
        [Description("Tất cả khách hàng")]
        [CodeValue("All")]
        All = 1,

        [Description("Nhóm khách hàng")]
        [CodeValue("Group")]
        Group = 2,

        [Description("Khách hàng cụ thể")]
        [CodeValue("Customer")]
        Customer = 3,
    }
}
