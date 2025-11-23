namespace Core.Domain.Types.ViettelSInvoice
{
    public class InvoicesDataResponseDto : BaseDto
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public int TotalRows { get; set; }

        public List<InvoiceDataDto> Invoices { get; set; }
    }
}
