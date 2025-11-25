namespace Core.Application.Dto.Admins
{
    public class BranchActiveDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }
    }
}