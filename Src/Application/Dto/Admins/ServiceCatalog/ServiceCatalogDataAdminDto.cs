using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.ServiceCatalog>]
    public class ServiceCatalogDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; }

        [DisplayName("Giá")]
        public decimal Price { get; set; }

        [DisplayName("Ngày hiệu lực giá")]
        public DateTime? PriceEffectiveDate { get; set; }

        [DisplayName("Thời gian thực hiện (phút)")]
        public int? DurationMinutes { get; set; }

        [DisplayName("Trạng thái")]
        public ServiceCatalogStates State { get; set; }

        [DisplayName("Chi nhánh")]
        public BranchItemAdminDto? Branch { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}