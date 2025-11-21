namespace Core.Domain.Types.Identity.Admin
{
    public class BaseFilterAdmin : BaseDto
    {
        [DisplayName("Lọc theo tình trạng hoạt động")]
        public StatusFilters Status { get; set; } = StatusFilters.All;

        [DisplayName("số trang")]
        public virtual int Page { get; set; } = 1;

        [DisplayName("kích thước trang")]
        public virtual int Size { get; set; } = 10;
    }
}
