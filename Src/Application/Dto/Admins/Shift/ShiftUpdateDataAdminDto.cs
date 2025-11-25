using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Shift>(true)]
    public class ShiftUpdateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã ca")]
        public string? Code { get; set; }

        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên ca")]
        public string? Name { get; set; }

        [DisplayName("Thời gian bắt đầu")]
        public TimeOnly? StartTime { get; set; }

        [DisplayName("Thời gian kết thúc")]
        public TimeOnly? EndTime { get; set; }

        [DisplayName("Ngày làm việc")]
        public DateOnly? WorkDate { get; set; }

        [DisplayName("Trạng thái")]
        public ShiftStates? State { get; set; }

        [DisplayName("Id chi nhánh")]
        public Guid? BranchId { get; set; }

        [DisplayName("Id nhân viên")]
        public Guid? StaffId { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}