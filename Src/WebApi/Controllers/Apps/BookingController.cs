using Core.Application.Dto.Apps;
using TripleSix.Core.Exceptions;

namespace Core.WebApi.Controllers.Apps
{
    [SwaggerTag("Đặt lịch")]
    public class BookingController : AppController
    {
        public IBookingService BookingAppService { get; set; }

        public IdentityContext IdentityContext { get; set; }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<BookingDataAppDto>> Create([FromBody] BookingCreateDataAppDto input)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await BookingAppService.Create(IdentityContext.CustomerId.Value, input);
            return DataResult(result);
        }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<BookingDataAppDto>> GetPage([FromBody] BookingFilterAppDto filter)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await BookingAppService.GetPage(IdentityContext.CustomerId.Value, filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<BookingDetailDataAppDto>> GetDetail(RouteId route)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await BookingAppService.GetDetail(IdentityContext.CustomerId.Value, route.Id);
            return DataResult(result);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation("Hủy [controller]")]
        [Transactional]
        public async Task<SuccessResult> Cancel(RouteId route)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            await BookingAppService.Cancel(IdentityContext.CustomerId.Value, route.Id);
            return SuccessResult();
        }
    }
}