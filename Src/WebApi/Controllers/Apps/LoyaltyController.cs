using Core.Application.Dto.Apps;
using TripleSix.Core.Exceptions;

namespace Core.WebApi.Controllers.Apps
{
    [SwaggerTag("Hạng thành viên")]
    public class LoyaltyController : AppController
    {
        public ILoyaltyAppService LoyaltyAppService { get; set; }

        public IdentityContext IdentityContext { get; set; }

        [HttpGet]
        [SwaggerOperation("Lấy thông tin hạng thành viên")]
        public async Task<DataResult<LoyaltyDataAppDto>> GetLoyaltyInfo()
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await LoyaltyAppService.GetLoyaltyInfo(IdentityContext.CustomerId.Value);
            return DataResult(result);
        }

        [HttpPost("GetTransactionHistory")]
        [SwaggerOperation("Lấy lịch sử giao dịch")]
        public async Task<PagingResult<LoyaltyTransactionDataAppDto>> GetTransactionHistory([FromBody] BaseFilterAppDto<PrepaidTransaction> filter)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await LoyaltyAppService.GetTransactionHistory(IdentityContext.CustomerId.Value, filter);
            return PagingResult(result);
        }
    }
}