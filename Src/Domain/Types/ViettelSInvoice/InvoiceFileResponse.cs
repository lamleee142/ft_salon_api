namespace Core.Domain.Types.ViettelSInvoice
{
    public class InvoiceFileResponse : BaseDto
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public string FileToBytes { get; set; }

        public string FileName { get; set; }

        public bool PaymentStatus { get; set; }
    }
}
