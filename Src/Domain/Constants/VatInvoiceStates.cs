namespace Core.Domain.Constants
{
    public enum VatInvoiceStates
    {
        [Description("Hóa Đơn tạm")]
        [CodeValue("VAT_INVOICE_DRAFT")]
        VAT_INVOICE_DRAFT = 0,

        [Description("Hóa Đơn hoàn thành")]
        [CodeValue("VAT_INVOICE_COMPLETED")]
        VAT_INVOICE_COMPLETED = 1,

        [Description("Hóa đơn đang chờ duyệt")]
        [CodeValue("VAT_INVOICE_WAITING")]
        VAT_INVOICE_WAITING = 2,

        [Description("Hóa đơn bị từ chối")]
        [CodeValue("VAT_INVOICE_DECLINED")]
        VAT_INVOICE_DECLINED = 3,

        [Description("Hóa đơn hủy")]
        [CodeValue("VAT_INVOICE_CANCELLED")]
        VAT_INVOICE_CANCELLED = 4,
    }
}
