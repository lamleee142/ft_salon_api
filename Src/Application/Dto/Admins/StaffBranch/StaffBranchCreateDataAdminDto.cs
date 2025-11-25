namespace Core.Application.Dto.Admins
{
    public class StaffBranchCreateDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id nhân viên")]
        public Guid StaffId { get; set; }

        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [MinValue(0)]
        [MaxValue(100)]
        [DisplayName("Tỷ lệ hoa hồng tại chi nhánh này (%)")]
        public decimal? CommissionRate { get; set; }
    }
}