namespace PosFnB.WebApi.Controllers.Admins
{
    [SwaggerTag("Sản phẩm")]
    public class ProductController : AdminController
    {
        public IProductService ProductService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<ProductDataAdminDto>> GetPage([FromBody] ProductFilterAdminDto filter)
        {
            var result = await ProductService.GetPage<ProductDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<ProductDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await ProductService.GetDetail<ProductDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost("Bundle")]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> BundleCreate([FromBody] ProductBundleCreateDataAdminDto input)
        {
            var result = await ProductService.BundleCreate(input);
            return DataResult(result.Id);
        }

        [HttpPut("Bundle/{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> BundleUpdate(RouteId route, [FromBody] ProductBundleUpdateDataAdminDto input)
        {
            var result = await ProductService.BundleUpdate(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpPost("Delete")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete([FromBody] ProductDeleteDataAdminDto input)
        {
            var result = await ProductService.Delete(input);
            return DataResult(result.Id);
        }

        [HttpPost("Active")]
        [SwaggerOperation("Kích hoạt [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Active([FromBody] ProductActiveDataAdminDto input)
        {
            var result = await ProductService.Active(input);
            return DataResult(result.Id);
        }

        [HttpPost("Inactive")]
        [SwaggerOperation("Không kích hoạt [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Inactive([FromBody] ProductInActiveDataAdminDto input)
        {
            var result = await ProductService.Inactive(input);
            return DataResult(result.Id);
        }
    }
}
