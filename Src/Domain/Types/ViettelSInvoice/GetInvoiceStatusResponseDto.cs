namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetInvoiceStatusResponseDto : BaseDto
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public string TransactionUuid { get; set; }

        public List<InvoiceStatusResult> Result { get; set; }
    }

    public class InvoiceStatusResult : BaseDto
    {
        public string SupplierTaxCode { get; set; }

        public string InvoiceNo { get; set; }

        public string ReservationCode { get; set; }

        public long IssueDate { get; set; }

        public string Status { get; set; }

        public string ExchangeStatus { get; set; }

        public string? ExchangeDes { get; set; }

        public string? CodeOfTax { get; set; }
    }
}
