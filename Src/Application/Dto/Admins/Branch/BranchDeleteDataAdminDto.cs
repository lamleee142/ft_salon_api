namespace Core.Application.Dto.Admins
{
    public class BranchDeleteDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }
    }
}