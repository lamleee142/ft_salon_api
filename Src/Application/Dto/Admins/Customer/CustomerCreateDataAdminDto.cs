using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Customer>(
        nameof(Domain.Entities.Customer.Code),
        nameof(Domain.Entities.Customer.TotalSpent))]
    public class CustomerCreateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã khách hàng")]
        public string? Code { get; set; }

        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên khách hàng")]
        public string Name { get; set; }

        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [DisplayName("Email")]
        public string? Email { get; set; }

        [MaxLength(500)]
        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [DisplayName("Ngày sinh")]
        public DateTime? DateOfBirth { get; set; }

        [DisplayName("Giới tính")]
        public Genders? Gender { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }

        [MaxLength(100)]
        [DisplayName("Tên đăng nhập (tự động tạo Account)")]
        public string? Username { get; set; }

        [MaxLength(500)]
        [DisplayName("Mật khẩu (tự động tạo Account)")]
        public string? Password { get; set; }
    }
}