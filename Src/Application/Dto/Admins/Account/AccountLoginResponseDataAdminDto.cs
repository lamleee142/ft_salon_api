namespace Core.Application.Dto.Admins
{
    public class AccountLoginResponseDataAdminDto : BaseDto
    {
        [DisplayName("Access Token")]
        public string AccessToken { get; set; }

        [DisplayName("Tên đăng nhập")]
        public string Username { get; set; }

        [DisplayName("Vai trò")]
        public string Role { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Id nhân viên")]
        public Guid? StaffId { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid? CustomerId { get; set; }
    }
}