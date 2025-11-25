using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Customer>]
    public class CustomerDataAdminDto : CustomerItemAdminDto
    {
        [DisplayName("Email")]
        public string? Email { get; set; }

        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [DisplayName("Ngày sinh")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Giới tính")]
        public Genders? Gender { get; set; }

        [DisplayName("Tổng chi tiêu")]
        public decimal TotalSpent { get; set; }

        [DisplayName("Hạng thành viên")]
        public LoyaltyTierItemAdminDto? CurrentLoyaltyTier { get; set; }
    }

    [MapFromEntity<Domain.Entities.Customer>]
    public class CustomerItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }
    }
}