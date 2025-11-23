using Core.Domain.Types.NganLuong;
using Core.Domain.Types.NganLuong.Vietcombank.Order;

namespace Core.Application.RequestClients
{
    public interface INganLuongRequestClient : IService
    {
        Task<NganLuongVietcombankOrderResponseDataDto> VietcombankCreateOrder(NganLuongVietcombankOrderCreateDataDto input);

        Task<NganLuongVietcombankPaymentRepsonseDataDto> VietcombankPaymentGetQrCode(string checkoutUrl);

        Task<NganLuongVietcombankCheckOrderResponseDataDto> VietcombankCheckOrder(NganLuongVietcombankCheckOrderInputDataDto input);

        Task<NganLuongVietcombankCancelOrderResponseDataDto> VietcombankCancelOrder(NganLuongVietcombankCancelOrderInputDataDto input);
    }
}
