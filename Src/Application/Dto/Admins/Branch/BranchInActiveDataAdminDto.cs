namespace Core.Application.Dto.Admins
{
    public class BranchInActiveDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }
    }
}