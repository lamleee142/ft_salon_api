namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Nhân viên")]
    public class StaffController : AdminController
    {
        public IStaffService StaffService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<StaffDataAdminDto>> GetPage([FromBody] StaffFilterAdminDto filter)
        {
            var result = await StaffService.GetPage<StaffDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<StaffDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await StaffService.GetDetail<StaffDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] StaffCreateDataAdminDto input)
        {
            var result = await StaffService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] StaffUpdateDataAdminDto input)
        {
            var result = await StaffService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete(RouteId route)
        {
            var result = await StaffService.Delete(route.Id);
            return DataResult(result.Id);
        }
    }
}



