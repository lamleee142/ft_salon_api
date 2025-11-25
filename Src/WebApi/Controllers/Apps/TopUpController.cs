using Core.Application.Dto.Apps;
using TripleSix.Core.Exceptions;

namespace Core.WebApi.Controllers.Apps
{
    [SwaggerTag("Nạp tiền")]
    public class TopUpController : AppController
    {
        public ITopUpAppService TopUpAppService { get; set; }

        public IdentityContext IdentityContext { get; set; }

        [HttpPost("GenerateQr")]
        [SwaggerOperation("Tạo QR code nạp tiền")]
        [Transactional]
        public async Task<DataResult<TopUpResponseDataAppDto>> GenerateQr([FromBody] TopUpRequestDataAppDto input)
        {
            if (IdentityContext.CustomerId == null)
                throw new NotFoundException("Không tìm thấy thông tin khách hàng");

            var result = await TopUpAppService.GenerateQr(IdentityContext.CustomerId.Value, input);
            return DataResult(result);
        }

        [HttpPost("Confirm")]
        [SwaggerOperation("Xác nhận nạp tiền (Webhook)")]
        [AllowAnonymous]
        [Transactional]
        public async Task<SuccessResult> Confirm([FromBody] TopUpConfirmDataAppDto input)
        {
            await TopUpAppService.ConfirmTopUp(input.TransactionId, input.Amount, input.Content);
            return SuccessResult();
        }
    }
}