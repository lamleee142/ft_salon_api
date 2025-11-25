using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.ServiceCatalog>]
    public class ServiceCatalogDataAppDto : BaseDataAppDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; }

        [DisplayName("Giá")]
        public decimal Price { get; set; }

        [DisplayName("Thời gian thực hiện (phút)")]
        public int? DurationMinutes { get; set; }

        [DisplayName("Chi nhánh")]
        public BranchItemAppDto? Branch { get; set; }
    }
}