namespace Core.Domain.Types.NganLuong.Vietcombank.Order
{
    public class NganLuongVietcombankOrderCreateDataDto : BaseDto
    {
        [DisplayName("Tên hàm (Create Order)")]
        [MaxLength(255)]
        [JsonProperty("function")]
        public string Function { get; set; } = "CreateOrder";

        [DisplayName("Mã đăng ký của merchant với cổng kết nối (Mã kết nối)")]
        [Required]
        [MaxLength(10)]
        [JsonProperty("merchant_site_code")]
        public string MerchantSiteCode { get; set; }

        [Required]
        [DisplayName("Mã đơn hàng được tạo bởi Merchant. Đây là trường duy nhất đối với mỗi đơn hàng merchant gửi lên")]
        [MaxLength(150)]
        [JsonProperty("order_code")]
        public string OrderCode { get; set; }

        [DisplayName("Mô tả đơn hàng (có thể để trống). Không dấu và không bao gồm các ký tự đặc biệt. Chú ý: Do một số ví điện tử/ bank quy định dữ liệu gửi sang yêu cầu")]
        [MaxLength(255)]
        [JsonProperty("order_description")]
        public string? OrderDescription { get; set; }

        [DisplayName("Tổng số tiền của đơn hàng (>= 5000)")]
        [Required]
        [MinValue(5000)]
        [JsonProperty("amount")]
        public float Amount { get; set; }

        [DisplayName("Loại tiền tệ (VND)")]
        [JsonProperty("currency")]
        public string Currency { get; set; } = "VND";

        [Required]
        [DisplayName("Họ tên người mua")]
        [MaxLength(255)]
        [JsonProperty("buyer_fullname")]
        public string BuyerFullname { get; set; }

        [Required]
        [DisplayName("Email người mua")]
        [MaxLength(255)]
        [JsonProperty("buyer_email")]
        public string BuyerEmail { get; set; }

        [Required]
        [DisplayName("Số điện thoại người mua")]
        [MaxLength(11)]
        [JsonProperty("buyer_mobile")]
        public string BuyerMobile { get; set; }

        [Required]
        [DisplayName("Địa chỉ người mua")]
        [MaxLength(500)]
        [JsonProperty("buyer_address")]
        public string BuyerAddress { get; set; }

        [Required]
        [DisplayName("Đường link thanh toán thành công. Khi giao dịch thành công sẽ điều hướng về link này")]
        [MaxLength(500)]
        [JsonProperty("return_url")]
        public string ReturnUrl { get; set; }

        [Required]
        [DisplayName("Link hủy thanh toán, khi người dùng bấm vào nút hủy thanh toán")]
        [MaxLength(500)]
        [JsonProperty("cancel_url")]
        public string CancelUrl { get; set; }

        [Required]
        [DisplayName("Link nhận kết quả trả về (server to server), sau khi thanh toán thành công")]
        [MaxLength(500)]
        [JsonProperty("notify_url")]
        public string NotifyUrl { get; set; }

        [Required]
        [DisplayName("Ngôn ngữ hiển thị trên trang thanh toán của Cổng thanh toán Vietcombank Cổng thanh toán Vietcombank nhận 1 trong hai giá trị vi và en (mặc định là vi)")]
        [MaxLength(3)]
        [JsonProperty("language")]
        public string Language { get; set; } = "vi";

        [DisplayName("2.0")]
        [JsonProperty("version")]
        public string Version { get; set; } = "2.0";

        [Required]
        [DisplayName("Phương thức thanh toán nhận các giá trị sau: QRCODE: Thanh toán bằng việc quét mã VNQR")]
        [JsonProperty("payment_method_code")]
        public string PaymentMethodCode { get; set; }

        [Required]
        [DisplayName("Mã ngân hàng cho phép user thực hiện thanh toán bằng QRCODE (data có được sau khi gọi api): POST/ getlistbanks")]
        [JsonProperty("bank_code")]
        public string BankCode { get; set; }

        [Required]
        [DisplayName("checksum = MD5(merchant_site_code + '|' + order_code + '|' + order_description + '|' + amount + '|' + currency + '|' + buyer_fullname + '|' + buyer_email + '|' + buyer_mobile + '|' + buyer_address + '|' + return_url + '|' + cancel_url + '|' + notify_url + '|' + language + '|' + merchant_passcode) merchant_passcode: Mật khẩu kết nối của merchant_site_code")]
        [MaxLength(100)]
        [JsonProperty("checksum")]
        public string Checksum { get; set; }
    }
}
