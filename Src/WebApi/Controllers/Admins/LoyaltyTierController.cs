namespace Core.WebApi.Controllers.Admins
{
    [SwaggerTag("Hạng thành viên")]
    public class LoyaltyTierController : AdminController
    {
        public ILoyaltyTierService LoyaltyTierService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        public async Task<PagingResult<LoyaltyTierDataAdminDto>> GetPage([FromBody] BaseFilterAdminDto<LoyaltyTier> filter)
        {
            var result = await LoyaltyTierService.GetPage<LoyaltyTierDataAdminDto>(filter);
            return PagingResult(result);
        }

        [HttpGet("{id}")]
        [SwaggerOperation("Lấy chi tiết [controller]")]
        public async Task<DataResult<LoyaltyTierDataAdminDto>> GetDetail(RouteId route)
        {
            var result = await LoyaltyTierService.GetDetail<LoyaltyTierDataAdminDto>(route.Id);
            return DataResult(result);
        }

        [HttpPost]
        [SwaggerOperation("Tạo [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Create([FromBody] LoyaltyTierCreateDataAdminDto input)
        {
            var result = await LoyaltyTierService.Create(input);
            return DataResult(result.Id);
        }

        [HttpPut("{id}")]
        [SwaggerOperation("Sửa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Update(RouteId route, [FromBody] LoyaltyTierUpdateDataAdminDto input)
        {
            var result = await LoyaltyTierService.Update(route.Id, input);
            return DataResult(result.Id);
        }

        [HttpDelete("{id}")]
        [SwaggerOperation("Xóa [controller]")]
        [Transactional]
        public async Task<DataResult<Guid>> Delete(RouteId route)
        {
            var result = await LoyaltyTierService.Delete(route.Id);
            return DataResult(result.Id);
        }
    }
}



