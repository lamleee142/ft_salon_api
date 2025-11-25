namespace Core.Application.Dto.Admins
{
    public class ServiceCatalogDeleteDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }
    }
}