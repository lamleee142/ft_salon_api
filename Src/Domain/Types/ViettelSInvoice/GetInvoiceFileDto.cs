namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetInvoiceFileDto : BaseDto
    {
        public string SupplierTaxCode { get; set; } //Mã số thuế của Core Test tên đăng nhập 0100109106-507

        public string InvoiceNo { get; set; }

        public string TemplateCode { get; set; }

        public string? TransactionUuid { get; set; }

        public string FileType { get; set; }

        public string? InvoiceType { get; set; }

        public string? InvoiceSeries { get; set; }
    }
}
