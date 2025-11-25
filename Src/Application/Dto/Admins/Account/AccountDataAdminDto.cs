using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Account>]
    public class AccountDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Tên đăng nhập")]
        public string Username { get; set; }

        [DisplayName("Vai trò")]
        public string Role { get; set; }

        [DisplayName("Id nhân viên")]
        public Guid? StaffId { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [DisplayName("Trạng thái")]
        public AccountStates State { get; set; }
    }
}