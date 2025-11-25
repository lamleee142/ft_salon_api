namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Dịch vụ")]
    public class ServiceCatalogController : AdminController
    {
        public IServiceCatalogService ServiceCatalogService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<ServiceCatalogDataAdminDto>> GetPage([FromBody] ServiceCatalogFilterAdminDto filter)
        {
            var result = await ServiceCatalogService.GetPage<ServiceCatalogDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<ServiceCatalogDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await ServiceCatalogService.GetDetail<ServiceCatalogDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] ServiceCatalogCreateDataAdminDto input)
        {
            var result = await ServiceCatalogService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] ServiceCatalogUpdateDataAdminDto input)
        {
            var result = await ServiceCatalogService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpPost("Delete")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete([FromBody] ServiceCatalogDeleteDataAdminDto input)
        {
            var result = await ServiceCatalogService.Delete(input);
            return DataResult(result.Id);
        }
    }
}



