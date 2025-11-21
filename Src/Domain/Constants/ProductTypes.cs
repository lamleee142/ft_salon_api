namespace Core.Domain.Constants
{
    public enum ProductTypes
    {
        [Description("Đơn tròng")]
        [CodeValue("SingleVisionLense")]
        SingleVisionLense = 1,

        [Description("Hai tròng")]
        [CodeValue("BifocalLense")]
        BifocalLense = 2,

        [Description("Đa tròng")]
        [CodeValue("ProgressiveLense")]
        ProgressiveLense = 3,

        [Description("Khác")]
        [CodeValue("Others")]
        Others = -1,
    }
}
