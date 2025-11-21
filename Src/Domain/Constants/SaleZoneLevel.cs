namespace Core.Domain.Constants
{
    public enum SaleZoneLevel
    {
        [Description("Toàn quốc")]
        [CodeValue("Nationwide")]
        Nationwide = 1,

        [Description("Miền")]
        [CodeValue("Zone")]
        Zone = 2,

        [Description("Tỉnh/Tp")]
        [CodeValue("Province")]
        Province = 3,

        [Description("Quận/Huyện")]
        [CodeValue("District")]
        District = 4,
    }
}
