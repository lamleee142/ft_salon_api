using Core.Domain.Types.MPos.Input;
using Core.Domain.Types.MPos.Response;

namespace Core.Application.RequestClients.MPos
{
    public interface IMPosRequestClient : IService
    {
        Task<MPosCreateQrOrderResponseDataDto> CreateQrOrder(MPosCreateQrOrderInputDataDto input);

        Task<MPosCancelQrOrderResponseDataDto> CancelQrOrder(MPosCancelQrOrderInputDataDto input);

        Task<MPosTransactionStatusQrOrderResponseDataDto> GetTransactionStatusQrOrder(MPosGetTracsactionStatusQrOrderInputDataDto input);

        Task<string> GetQrCode(string qrCode);
    }
}
