namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankCancelOrderInputDataDto : BaseDto
    {
        [DisplayName("Tên hàm (CancelPayment)")]
        [MaxLength(255)]
        [JsonProperty("function")]
        public string Function { get; set; } = "CancelPayment";

        [DisplayName("Mã đăng ký của merchant với cổng kết nối (Mã kết nối)")]
        [Required]
        [MaxLength(10)]
        [JsonProperty("merchant_site_code")]
        public string MerchantSiteCode { get; set; }

        [Required]
        [DisplayName("Mã duy nhất của đơn hàng thanh toán trên Cổng thanh toán Vietcombank lấy từ API Create Order")]
        [MaxLength(255)]
        [JsonProperty("token_code")]
        public string TokenCode { get; set; }

        [Required]
        [DisplayName("Mã đơn hàng được tạo bởi Merchant. Đây là trường duy nhất đối với mỗi đơn hàng merchant gửi lên")]
        [MaxLength(150)]
        [JsonProperty("order_code")]
        public string OrderCode { get; set; }

        [Required]
        [DisplayName("checksum = sha256(merchant_site_code + '' + token_code + '' + order_code + '' + merchant_passcode)")]
        [MaxLength(50)]
        [JsonProperty("checksum")]
        public string Checksum { get; set; }
    }
}
