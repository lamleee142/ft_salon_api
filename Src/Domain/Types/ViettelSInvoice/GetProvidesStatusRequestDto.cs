namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetProvidesStatusRequestDto : BaseDto
    {
        public string SupplierTaxCode { get; set; }

        public string TemplateCode { get; set; }

        public string Serial { get; set; }
    }
}
