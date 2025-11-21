namespace Core.Domain.Constants
{
    public enum HierarchyFilters
    {
        [Description("Lấy tất cả các mục")]
        All = 0,

        [Description("Chỉ lấy các mục cha")]
        ParentOnly = 1,

        [Description("Chỉ lấy các mục con")]
        ChildrenOnly = -1,
    }
}
