namespace Core.Domain.Constants
{
    public enum CustomerTypes
    {
        [Description("Chuỗi")]
        [CodeValue("ChainStore")]
        Chain_Store = 1,

        [Description("Thông thường")]
        [CodeValue("Regular")]
        Regular = 2,

        [Description("Khác")]
        [CodeValue("Other")]
        Other = 3,
    }
}
