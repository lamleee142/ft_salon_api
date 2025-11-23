namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankCheckOrderInputDataDto : BaseDto
    {
        [DisplayName("Tên hàm (Check Order)")]
        [MaxLength(255)]
        [JsonProperty("function")]
        public string Function { get; set; } = "CheckOrder";

        [DisplayName("Mã đăng ký của merchant với cổng kết nối (Mã kết nối)")]
        [Required]
        [MaxLength(10)]
        [JsonProperty("merchant_site_code")]
        public string MerchantSiteCode { get; set; }

        [Required]
        [DisplayName("Mã duy nhất của đơn hàng thanh toán trên Cổng thanh toán Vietcombank lấy từ API Create Order")]
        [MaxLength(50)]
        [JsonProperty("token_code")]
        public string TokenCode { get; set; }

        [Required]
        [DisplayName("checksum = MD5(merchant_site_code + '|' + token_code + '|' + merchant_passcode")]
        [MaxLength(100)]
        [JsonProperty("checksum")]
        public string Checksum { get; set; }
    }
}
