using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Shift>(
        nameof(Domain.Entities.Shift.Code))]
    public class ShiftCreateDataAdminDto : BaseDto
    {
        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên ca")]
        public string Name { get; set; }

        [Required]
        [DisplayName("Thời gian bắt đầu")]
        public TimeOnly StartTime { get; set; }

        [Required]
        [DisplayName("Thời gian kết thúc")]
        public TimeOnly EndTime { get; set; }

        [Required]
        [DisplayName("Ngày làm việc")]
        public DateOnly WorkDate { get; set; }

        [DisplayName("Trạng thái")]
        public ShiftStates State { get; set; } = ShiftStates.Upcoming;

        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [Required]
        [DisplayName("Id nhân viên")]
        public Guid StaffId { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}