using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.ServiceCatalog>(true)]
    public class ServiceCatalogUpdateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã dịch vụ")]
        public string? Code { get; set; }

        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên dịch vụ")]
        public string? Name { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; }

        [MinValue(0)]
        [DisplayName("Giá")]
        public decimal? Price { get; set; }

        [DisplayName("Ngày hiệu lực giá")]
        public DateTime? PriceEffectiveDate { get; set; }

        [MinValue(0)]
        [DisplayName("Thời gian thực hiện (phút)")]
        public int? DurationMinutes { get; set; }

        [DisplayName("Trạng thái")]
        public ServiceCatalogStates? State { get; set; }

        [DisplayName("Id chi nhánh")]
        public Guid? BranchId { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}