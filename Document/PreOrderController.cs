using PosFnB.Application.Dto.Apps;
using PosFnB.Application.Dto.Headers;
using PosFnB.Application.Interfaces;

namespace PosFnB.WebApi.Controllers.Apps
{
    [SwaggerTag("Đơn đặt hàng")]
    public class PreOrderController : AppController
    {
        public IPreOrderService PreOrderService { get; set; }

        public IServiceProvider ServiceProvider { get; set; }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        //FcmTokenHeaderDto fcmTokenHeaderDto
        public async Task<DataResult<PreOrderResponseDataAppDto>> Create([FromBody] PreOrderRequestInputDataAppDto input)
        {
            //using (var scope = ServiceProvider.CreateScope())
            //{
            //    var dblog = scope.ResolveDataContext<IApplicationDbContext>();
            //    dblog.ApiRequestLog.Add(new ApiRequestLog
            //    {
            //        Data = input.ToJson(),
            //        Method = HttpMethodTypes.POST,
            //        ObjectType = ObjectTypes.PreOrder,
            //        Header = fcmTokenHeaderDto.ToJson(),
            //    });
            //    await dblog.SaveChangesAsync();
            //}

            var result = await PreOrderService.CreateByCustomer(input, null); //fcmTokenHeaderDto.FcmToken
            return DataResult(result);
        }

        [HttpPost("GetAll")]
        [SwaggerOperation("Lấy tất cả [controller]")]
        public async Task<DataResult<List<PreOrderDataAppDto>>> GetAll([FromBody] PreOrderFilterAppDto filter)
        {
            var result = await PreOrderService.GetAll<PreOrderDataAppDto>(filter);
            return DataResult(result);
        }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<PreOrderDataAppDto>> GetPage([FromBody] PreOrderFilterAppDto filter)
        {
            var result = await PreOrderService.GetPage<PreOrderDataAppDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<PreOrderDetailDataAppDto>> GetDetail(RouteId route)
        {
            var result = await PreOrderService.AppGetDetail(route.Id);
            return DataResult(result);
        }

        //[HttpPut("{id}/Cancel")]
        //[SwaggerOperation("Hủy [controller]")]
        //[Transactional]
        //public async Task<SuccessResult> CancelByCustomer(RouteId route, [FromBody] OrderCancelInputDataAppDto? input)
        //{
        //    input ??= new OrderCancelInputDataAppDto();
        //    await OrderService.CancelByCustomer(route.Id, input);
        //    return SuccessResult();
        //}
    }
}
