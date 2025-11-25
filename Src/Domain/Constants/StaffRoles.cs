namespace Core.Domain.Constants
{
    public enum StaffRoles
    {
        [Description("Quản trị viên")]
        [CodeValue("Admin")]
        Admin = 1,

        [Description("Quản lý")]
        [CodeValue("Manager")]
        Manager = 2,

        [Description("Thu ngân")]
        [CodeValue("Cashier")]
        Cashier = 3,

        [Description("Nhân viên")]
        [CodeValue("Staff")]
        Staff = 4,
    }
}