namespace Core.Domain.Constants
{
    public enum VatInvoiceTypes
    {
        [Description("Hóa đơn gốc")]
        [CodeValue("ORIGINAL_INVOICE")]
        ORIGINAL_INVOICE = 0,

        [Description("Hóa điều chỉnh")]
        [CodeValue("ADJUSTMENT_INVOICE")]
        ADJUSTMENT_INVOICE = 1,

        [Description("Hóa đơn thay thế")]
        [CodeValue("REPLACEMENT_INVOICE ")]
        REPLACEMENT_INVOICE = 2,

        [Description("Hóa đơn điều chỉnh tiền")]
        [CodeValue("ADJUSTMENT_MONEY_INVOICE ")]
        ADJUSTMENT_MONEY_INVOICE = 3,

        [Description("Hóa đơn điều chỉnh thông tin")]
        [CodeValue("ADJUSTMENT_INFO_INVOICE ")]
        ADJUSTMENT_INFO_INVOICE = 4,

        [Description("Hóa đơn xóa bỏ")]
        [CodeValue("DELETE_INVOICE")]
        DELETE_INVOICE = 5,

        [Description("Hóa đơn bị thay thế")]
        [CodeValue("REPLACED_INVOICE ")]
        REPLACED_INVOICE = 6,

        [Description("Hóa đơn bị điều chỉnh")]
        [CodeValue("ADJUTED_INVOICE ")]
        ADJUTED_INVOICE = 7,
    }
}
