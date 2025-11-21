namespace Core.Domain.Constants
{
   public enum AttachmentTypes
    {
        [Description("Ảnh CCCD mặt trước")]
        [CodeValue("CCCDFront")]
        CCCDFront = 1,

        [Description("Ảnh CCCD mặt sau")]
        [CodeValue("CCCDBack")]
        CCCDBack = 2,

        [Description("Giấy phép kinh doanh")]
        [CodeValue("BusinessLicense")]
        BusinessLicense = 3,

        [Description("Khác")]
        [CodeValue("Other")]
        Other = 4,
    }
}
