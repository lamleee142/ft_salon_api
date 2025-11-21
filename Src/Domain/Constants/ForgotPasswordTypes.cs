namespace Core.Domain.Constants
{
    public enum ForgotPasswordTypes
    {
        [Description("Nhân viên")]
        [CodeValue("Staff")]
        Staff = 1,

        [Description("Khách hàng")]
        [CodeValue("Customer")]
        Customer = 2,
    }
}
