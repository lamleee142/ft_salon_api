namespace Core.Domain.Types.Notification.Admin
{
    public class BaseFilterAdminDto : BaseDto
    {
        [DisplayName("Lọc theo tình trạng hoạt động")]
        public StatusFilters Status { get; set; } = StatusFilters.All;

        [DisplayName("số trang")]
        public virtual int Page { get; set; } = 1;

        [DisplayName("kích thước trang")]
        public virtual int Size { get; set; } = 10;
    }
}
