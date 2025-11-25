namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Chi nhánh")]
    public class BranchController : AdminController
    {
        public IBranchService BranchService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<BranchDataAdminDto>> GetPage([FromBody] BranchFilterAdminDto filter)
        {
            var result = await BranchService.GetPage<BranchDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<BranchDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await BranchService.GetDetail<BranchDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] BranchCreateDataAdminDto input)
        {
            var result = await BranchService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] BranchUpdateDataAdminDto input)
        {
            var result = await BranchService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpPost("Delete")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete([FromBody] BranchDeleteDataAdminDto input)
        {
            var result = await BranchService.Delete(input);
            return DataResult(result.Id);
        }

        [HttpPost("Active")]
        [SwaggerOperation("Kích hoạt [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Active([FromBody] BranchActiveDataAdminDto input)
        {
            var result = await BranchService.Active(input);
            return DataResult(result.Id);
        }

        [HttpPost("Inactive")]
        [SwaggerOperation("Không kích hoạt [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Inactive([FromBody] BranchInActiveDataAdminDto input)
        {
            var result = await BranchService.Inactive(input);
            return DataResult(result.Id);
        }
    }
}