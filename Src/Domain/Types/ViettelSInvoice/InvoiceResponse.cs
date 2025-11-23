namespace Core.Domain.Types.ViettelSInvoice
{
    public class InvoiceResponse : BaseDto
    {
        public string ErrorCode { get; set; }

        public string Description { get; set; }

        public InvoiceResult Result { get; set; }
    }

    public class InvoiceResult : BaseDto
    {
        public string SupplierTaxCode { get; set; }

        public string InvoiceNo { get; set; }

        public string TransactionID { get; set; }

        public string ReservationCode { get; set; }

        public string CodeOfTax { get; set; }
    }
}
