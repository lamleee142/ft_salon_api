namespace Core.Domain.Constants
{
    public enum PaymentOrderTargetTypes
    {
        [Description("Khác")]
        [CodeValue("Others")]
        Others = -1,

        [Description("Khách hàng")]
        [CodeValue("Customer")]
        Customer = 1,

        [Description("Nhà cung cấp")]
        [CodeValue("Supplier")]
        Supplier = 2,

        [Description("Nhân viên")]
        [CodeValue("Staff")]
        Staff = 3,
    }
}
