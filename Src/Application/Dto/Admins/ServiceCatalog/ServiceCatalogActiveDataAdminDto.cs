namespace Core.Application.Dto.Admins
{
    public class ServiceCatalogActiveDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }
    }
}