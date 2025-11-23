namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetInvoiceStatusRequestDto : BaseDto
    {
        public string TransactionUuid { get; set; }

        public string SupplierTaxCode { get; set; }
    }
}
