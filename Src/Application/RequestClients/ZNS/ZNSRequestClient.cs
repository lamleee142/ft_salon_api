using Core.Domain.Types.ZNS;

namespace Core.Application.RequestClients
{
    public partial class ZNSRequestClient : BaseService, IZNSRequestClient
    {
        public async Task SendOtp(ZNSSendOtpDataDto input)
        {
            var client = PrepareClient();
            var body = JsonContent.Create(input);
            var response = await client.PostAsync($"{Host}/api/Core/otp", body);
            await GetResponseContent(response);
        }

        public async Task<ZNSCheckStatusDataDto> CheckStatus(string trackingId)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"{Host}/api/Core/otp?tracking_id={trackingId}");
            return await ParseResult<ZNSCheckStatusDataDto>(response);
        }
    }
}
