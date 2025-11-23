using Core.Domain.Types.ZNS;

namespace Core.Application.RequestClients
{
    public interface IZNSRequestClient : IService
    {
        Task SendOtp(ZNSSendOtpDataDto input);

        Task<ZNSCheckStatusDataDto> CheckStatus(string trackingId);
    }
}
