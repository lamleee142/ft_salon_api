namespace Core.Domain.Constants
{
    public enum LedgerTypes
    {
        [Description("Tùy chỉnh")]
        Custom = 0,

        [Description("Sổ quỹ chi nhánh")]
        SiteCashBook = 1,

        [Description("Sổ bán hàng tiền mặt chi nhánh")]
        SiteSalePhysicBook = 2,

        [Description("Sổ bán hàng điện tử chi nhánh")]
        SiteSaleDigitalBook = 3,
    }
}
