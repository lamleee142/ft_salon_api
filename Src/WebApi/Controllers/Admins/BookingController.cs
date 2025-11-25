namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Đặt lịch")]
    public class BookingController : AdminController
    {
        public IBookingService BookingService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<BookingDataAdminDto>> GetPage([FromBody] BookingFilterAdminDto filter)
        {
            var result = await BookingService.GetPage<BookingDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<BookingDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await BookingService.GetDetail<BookingDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] BookingCreateDataAdminDto input)
        {
            var result = await BookingService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] BookingUpdateDataAdminDto input)
        {
            var result = await BookingService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpPost("CheckIn")]
        [SwaggerOperation("Check-in [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> CheckIn([FromBody] BookingCheckInDataAdminDto input)
        {
            var result = await BookingService.CheckIn(input);
            return DataResult(result.Id);
        }

        [HttpPost("Cancel")]
        [SwaggerOperation("Hủy [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Cancel([FromBody] BookingCancelDataAdminDto input)
        {
            var result = await BookingService.Cancel(input);
            return DataResult(result.Id);
        }

        [HttpPost("Complete")]
        [SwaggerOperation("Hoàn thành [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Complete([FromBody] BookingCompleteDataAdminDto input)
        {
            var result = await BookingService.Complete(input);
            return DataResult(result.Id);
        }

        [HttpPost("AddService")]
        [SwaggerOperation("Thêm dịch vụ vào [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> AddService([FromBody] BookingAddServiceDataAdminDto input)
        {
            var result = await BookingService.AddService(input);
            return DataResult(result.Id);
        }

        [HttpPost("ApplyDiscount")]
        [SwaggerOperation("Áp dụng giảm giá cho [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> ApplyDiscount([FromBody] BookingApplyDiscountDataAdminDto input)
        {
            var result = await BookingService.ApplyDiscount(input);
            return DataResult(result.Id);
        }
    }
}



