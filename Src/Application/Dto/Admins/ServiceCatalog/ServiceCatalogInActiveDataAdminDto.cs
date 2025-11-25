namespace Core.Application.Dto.Admins
{
    public class ServiceCatalogInActiveDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }
    }
}