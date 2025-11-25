namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Ca làm việc")]
    public class ShiftController : AdminController
    {
        public IShiftService ShiftService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<ShiftDataAdminDto>> GetPage([FromBody] ShiftFilterAdminDto filter)
        {
            var result = await ShiftService.GetPage<ShiftDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<ShiftDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await ShiftService.GetDetail<ShiftDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] ShiftCreateDataAdminDto input)
        {
            var result = await ShiftService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] ShiftUpdateDataAdminDto input)
        {
            var result = await ShiftService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete(RouteId route)
        {
            var result = await ShiftService.Delete(route.Id);
            return DataResult(result.Id);
        }
    }
}



