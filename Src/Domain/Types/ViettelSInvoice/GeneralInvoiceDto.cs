namespace Core.Domain.Types.ViettelSInvoice
{
    public class GeneralInvoiceDto : BaseDto
    {
        [DisplayName("Ký hiệu mẫu hóa đơn")]
        public string TemplateCode { get; set; }

        [DisplayName("Ký hiệu hóa đơn")]
        public string InvoiceSeries { get; set; }

        [DisplayName("Ngày lập hóa đơn")]
        public DateTime? InvoiceIssuedDate { get; set; }

        [DisplayName("Mã tiền tệ")]
        [MinLength(3)]
        [MaxLength(3)]
        public string CurrencyCode { get; set; }

        [DisplayName("Tỷ giá ngoại tệ tại thời điểm lập hóa đơn quy đổi ra VND")]
        public decimal? ExchangeRate { get; set; }

        [DisplayName("Trạng thái điều chỉnh hóa đơn")]
        public string? AdjustmentType { get; set; }

        [DisplayName("Trạng thái thanh toán của hóa đơn")]
        public bool PaymentStatus { get; set; }

        public string Validation { get; set; }

        [DisplayName("Mã loại hóa đơn")]
        public string? InvoiceType { get; set; }

        [DisplayName("Lý do sai sót")]
        public string? AdjustedNote { get; set; }

        [DisplayName("Ghi chú hiện thị trên hóa đơn")]
        public string? InvoiceNote { get; set; }

        [DisplayName("Loại điều chỉnh đối với hóa đơn điều chỉnh")]
        public string? AdjustmentInvoiceType { get; set; }

        [DisplayName("Số hóa đơn của hóa đơn gốc")]
        public string? OriginalInvoiceId { get; set; }

        [DisplayName("Thời gian lập hóa đơn gốc")]
        public DateTime? OriginalInvoiceIssueDate { get; set; }

        [DisplayName("Thông tin tham khảo nếu có kèm theo của hóa đơn")]
        public string? AdditionalReferenceDesc { get; set; }

        [DisplayName("Thời gian phát sinh văn bản thỏa thuận giữa bên mua và bên bán")]
        public DateTime? AdditionalReferenceDate { get; set; }

        [DisplayName("Cho phép người dùng tra cứu hóa đơn hay không")]
        public bool? CusGetInvoiceRight { get; set; }

        [DisplayName("Loại hóa đơn gốc")]
        public string? OriginalInvoiceType { get; set; }

        public Guid? TransactionUuid { get; set; }
    }

    public class BuyerInfoDto : BaseDto
    {
        [DisplayName("Tên người mua hàng")]
        public string? BuyerName { get; set; }

        [DisplayName("Tên đơn vị")]
        public string? BuyerLegalName { get; set; }

        [DisplayName("Mã số thuế")]
        public string? BuyerTaxCode { get; set; }

        public string? BuyerAddressLine { get; set; }

        public string? BuyerEmail { get; set; }

        public string? BuyerBankName { get; set; }

        public string? BuyerBankAccount { get; set; }

        public string? BuyerPhoneNumber { get; set; }
    }

    public class SellerInfoDto : BaseDto
    {
        [DisplayName("Tên người bán hàng")]
        public string? SellerLegalName { get; set; }

        [DisplayName("Mã số thuế người mua")]
        public string? SellerTaxCode { get; set; }

        public string? SellerAddressLine { get; set; }

        public string? SellerEmail { get; set; }

        public string? SellerPhoneNumber { get; set; }

        public string? SellerBankName { get; set; }

        public string? SellerBankAccount { get; set; }

        public string? StoreName { get; set; }

        public string? StoreAddressLine { get; set; }

        public string? StoreCode { get; set; }
    }

    public class SellerInfo : BaseDto
    {
        [DisplayName("Tên người bán hàng")]
        public string? SellerLegalName { get; set; }

        [DisplayName("Mã số thuế người mua")]
        public string? SellerTaxCode { get; set; }

        public string? SellerAddressLine { get; set; }

        public string? SellerEmail { get; set; }

        public string? SellerBankName { get; set; }

        public string? SellerBankAccount { get; set; }
    }

    public class ItemInfoDto : BaseDto
    {
        public string? ItemCode { get; set; }

        public string ItemName { get; set; }

        public string UnitName { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Quantity { get; set; }

        [DisplayName("tổng tiền chưa bao gồm VAT")]
        public decimal ItemTotalAmountWithoutTax { get; set; }

        //-2 (Không thuế), -1 (Không kê khai tính/nộp thuế), 0 (0%), 5(5%), 8 (8%), 10 (10%), 12.34
        public decimal TaxPercentage { get; set; }

        //Hóa đơn bình thường: có giá trị là null, Hóa đơn điều chỉnh: true (tăng) hoặc false (giảm)
        public bool? IsIncreaseItem { get; set; }

        public decimal TaxAmount { get; set; }

        [DisplayName("tổng tiền sau khi trừ chiết khấu, giảm giá")]
        //Hệ thống ViettelSInvoice có thể tự tính
        public decimal ItemTotalAmountWithTax { get; set; }

        public decimal ItemTotalAmountAfterDiscount { get; set; }

        public decimal? Discount { get; set; }

        public string? ItemNote { get; set; }

        public int? Selection { get; set; }
    }

    public class TaxBreakdownDto : BaseDto
    {
        [JsonProperty("taxPercentage")]
        public decimal TaxPercentage { get; set; }

        [JsonProperty("taxableAmount")]
        public decimal TaxableAmount { get; set; }

        [JsonProperty("taxAmount")]
        public decimal TaxAmount { get; set; }
    }

    public class SummarizeInfoDto : BaseDto
    {
        public decimal TotalAmountWithoutTax { get; set; }

        public decimal? TotalTaxAmount { get; set; }

        public decimal? TotalAmountWithTax { get; set; }

        public string? TotalAmountWithTaxInWords { get; set; }

        public decimal? SumOfTotalLineAmountWithoutTax { get; set; }

        public decimal? TotalAmountAfterDiscount { get; set; }

        public decimal? DiscountAmount { get; set; }

        public decimal? SettlementDiscountAmount { get; set; }
    }

    public class MetadataDto : BaseDto
    {
        public string KeyTag { get; set; }

        public string StringValue { get; set; }

        public string ValueType { get; set; }

        public string KeyLabel { get; set; }

        public bool IsRequired { get; set; }

        public bool IsSeller { get; set; }
    }

    public class CreateInvoiceDto : BaseDto
    {
        public GeneralInvoiceDto GeneralInvoiceInfo { get; set; }

        public List<PaymentDto> Payments { get; set; }

        public BuyerInfoDto? BuyerInfo { get; set; }

        public SellerInfoDto? SellerInfo { get; set; }

        public List<ItemInfoDto>? ItemInfo { get; set; }

        public List<TaxBreakdownDto>? TaxBreakdowns { get; set; }

        public SummarizeInfoDto? SummarizeInfo { get; set; }

        public List<MetadataDto>? Metadata { get; set; }
    }

    public class ItemDiscountInfo : BaseDto
    {
        public decimal ItemTotalAmountWithoutTax { get; set; }

        public decimal ItemTotalAmountWithTax { get; set; }

        public decimal TaxPercent { get; set; }

        public decimal TaxAmount { get; set; }
    }
}
