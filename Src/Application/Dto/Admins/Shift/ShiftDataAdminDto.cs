using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Shift>]
    public class ShiftDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên ca")]
        public string Name { get; set; }

        [DisplayName("Thời gian bắt đầu")]
        public TimeOnly StartTime { get; set; }

        [DisplayName("Thời gian kết thúc")]
        public TimeOnly EndTime { get; set; }

        [DisplayName("Ngày làm việc")]
        public DateOnly WorkDate { get; set; }

        [DisplayName("Trạng thái")]
        public ShiftStates State { get; set; }

        [DisplayName("Chi nhánh")]
        public BranchItemAdminDto? Branch { get; set; }

        [DisplayName("Nhân viên")]
        public StaffItemAdminDto? Staff { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}