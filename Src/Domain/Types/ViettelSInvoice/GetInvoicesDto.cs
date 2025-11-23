namespace Core.Domain.Types.ViettelSInvoice
{
    public class GetInvoicesDto
    {
        //"2019-05-12"
        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string InvoiceNo { get; set; }

        public int RowPerPage { get; set; }

        public int PageNum { get; set; }

        public string? TemplateCode { get; set; }

        public string? InvoiceSeri { get; set; }
    }
}
