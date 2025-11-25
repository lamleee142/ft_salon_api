//namespace Core.WebApi.Controllers.Admins
//{
//    [SwaggerTag("Thanh toán")]
//    public class PaymentController : AdminController
//    {
//        public IPaymentService PaymentService { get; set; }

//        [HttpPost("Complete")]
//        [SwaggerOperation("Hoàn tất thanh toán")]
//        [Transactional]
//        public async Task<DataResult<Guid>> Complete([FromBody] PaymentCompleteDataAdminDto input)
//        {
//            var result = await PaymentService.CompletePayment(input);
//            return DataResult(result.Id);
//        }

//        [HttpPost("CreateForBooking/{bookingId}")]
//        [SwaggerOperation("Tạo thanh toán cho đặt lịch")]
//        [Transactional]
//        public async Task<DataResult<Guid>> CreateForBooking(RouteId route)
//        {
//            var result = await PaymentService.CreatePaymentForBooking(route.Id);
//            return DataResult(result.Id);
//        }
//    }
//}