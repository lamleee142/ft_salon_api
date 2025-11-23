namespace Core.Domain.Types.ViettelSInvoice
{
    public class InvoiceDataDto
    {
        public long InvoiceId { get; set; }

        public string InvoiceType { get; set; }

        public string AdjustmentType { get; set; }

        public string TemplateCode { get; set; }

        public string InvoiceSeri { get; set; }

        public string InvoiceNumber { get; set; }

        public string InvoiceNo { get; set; }

        public string Currency { get; set; }

        public decimal Total { get; set; }

        public DateTime? IssueDate { get; set; }

        public string IssueDateStr { get; set; }

        public int State { get; set; }

        public DateTime? RequestDate { get; set; }

        public string Description { get; set; }

        public string BuyerIdNo { get; set; }

        public int StateCode { get; set; }

        public string SubscriberNumber { get; set; }

        public int PaymentStatus { get; set; }

        public string ViewStatus { get; set; }

        public string DownloadStatus { get; set; }

        public int ExchangeStatus { get; set; }

        public int? NumOfExchange { get; set; }

        public DateTime? CreateTime { get; set; }

        public string ContractId { get; set; }

        public string ContractNo { get; set; }

        public string SupplierTaxCode { get; set; }

        public string BuyerTaxCode { get; set; }

        public decimal TotalBeforeTax { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal? TaxRate { get; set; }

        public string PaymentMethod { get; set; }

        public DateTime? PaymentTime { get; set; }

        public string CustomerId { get; set; }

        public string No { get; set; }

        public string PaymentStatusName { get; set; }

        public string BuyerName { get; set; }

        public string TransactionUuid { get; set; }

        public string? OriginalInvoiceId { get; set; }
    }
}
