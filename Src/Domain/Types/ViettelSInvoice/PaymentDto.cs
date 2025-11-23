namespace Core.Domain.Types.ViettelSInvoice
{
    public class PaymentDto : BaseDto
    {
        public string? PaymentMethod { get; set; }

        [DisplayName("Hình thức thanh toán")]
        /*
         TM, CK, TM/CK, DTCN, KHAC, Tiền mặt, Chuyển khoản, Tiền mặt/Chuyển khoản
        */
        public string PaymentMethodName { get; set; }
    }
}
