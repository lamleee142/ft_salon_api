namespace Core.Domain.Constants
{
  public enum AuditLogActions
  {
    [Description("Tạo mới")]
    Create = 1,

    [Description("Cập nhật")]
    Update = 2,

    [Description("Xóa")]
    Delete = 3,

    [Description("Xuất")]
    Export = 4,

    [Description("Nhập")]
    Import = 5,

    [Description("In")]
    Print = 6,

    [Description("Đăng nhập")]
    Login = 7,

    [Description("Đăng xuất")]
    Logout = 8,
  }
}
