namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleSetPermissionDataAdmin : BaseDto
    {
        [DisplayName("Danh sách quyền chức năng")]
        public List<AppRolePermissionSetItemAdminDto> Permissions { get; set; }
    }

    public class AppRolePermissionSetItemAdminDto : BaseDto
    {
        [DisplayName("Mã quyền chức năng")]
        [Required]
        [MustWordNumber]
        [MustLowerCase]
        public string Code { get; set; }
    }
}
