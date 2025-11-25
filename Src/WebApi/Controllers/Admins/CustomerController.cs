namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Khách hàng")]
    public class CustomerController : AdminController
    {
        public ICustomerService CustomerService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<CustomerDataAdminDto>> GetPage([FromBody] CustomerFilterAdminDto filter)
        {
            var result = await CustomerService.GetPage<CustomerDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<CustomerDetailDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await CustomerService.GetDetail<CustomerDetailDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] CustomerCreateDataAdminDto input)
        {
            var result = await CustomerService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] CustomerUpdateDataAdminDto input)
        {
            var result = await CustomerService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete(RouteId route)
        {
            var result = await CustomerService.Delete(route.Id);
            return DataResult(result.Id);
        }
    }
}



