namespace Core.Domain.Constants
{
    public enum StatusFilters
    {
        [Description("Lấy tất cả các mục")]
        All = 0,

        [Description("Chỉ lấy các mục hoạt động")]
        ActiveOnly = 1,

        [Description("Chỉ lấy các mục bị xóa")]
        InactiveOnly = -1,
    }
}
