namespace Core.Domain.Constants
{
    public enum TemplateVatInvoiceTypes
    {
        [Description("Gốc")]
        [CodeValue("Base")]
        Base = 0,

        [Description("Điều chỉnh")]
        [CodeValue("Adjust")]
        Adjust = 1,

        [Description("Thay thế")]
        [CodeValue("Replace")]
        Replace = 2,
    }
}
