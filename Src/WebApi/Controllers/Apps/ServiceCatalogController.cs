using Core.Application.Dto.Apps;

namespace Core.WebApi.Controllers.Apps
{
    [SwaggerTag("Dịch vụ")]
    public class ServiceCatalogController : AppController
    {
        public IServiceCatalogService ServiceCatalogAppService { get; set; }

        [HttpPost("GetPage")]
        [SwaggerOperation("Lấy danh sách [controller]")]
        [AllowAnonymous]
        public async Task<PagingResult<ServiceCatalogDataAppDto>> GetPage([FromBody] ServiceCatalogFilterAppDto filter)
        {
            var result = await ServiceCatalogAppService.GetPage(filter);
            return PagingResult(result);
        }
    }
}