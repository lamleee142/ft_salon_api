using Core.Application.Helpers;
using Core.Domain.Types.NganLuong;
using Core.Domain.Types.NganLuong.Vietcombank.Order;

namespace Core.Application.RequestClients
{
    public partial class NganLuongRequestClient : BaseService, INganLuongRequestClient
    {
        public async Task<NganLuongVietcombankOrderResponseDataDto> VietcombankCreateOrder(NganLuongVietcombankOrderCreateDataDto input)
        {
            var client = PrepareClient();
            var formData = FormDataHelper.ToFormData(input);
            var body = new FormUrlEncodedContent(formData);
            var response = await client.PostAsync($"{Host}/checkout/version_1_0", body);

            return await ParseDataResult<NganLuongVietcombankOrderResponseDataDto>(response);
        }

        public async Task<NganLuongVietcombankPaymentRepsonseDataDto> VietcombankPaymentGetQrCode(string checkoutUrl)
        {
            var client = PrepareClient();
            var response = await client.GetAsync(checkoutUrl);

            return await ParseDataResult<NganLuongVietcombankPaymentRepsonseDataDto>(response);
        }

        public async Task<NganLuongVietcombankCheckOrderResponseDataDto> VietcombankCheckOrder(NganLuongVietcombankCheckOrderInputDataDto input)
        {
            var client = PrepareClient();
            var formData = FormDataHelper.ToFormData(input);
            var body = new FormUrlEncodedContent(formData);
            var response = await client.PostAsync($"{Host}/checkout/version_1_0", body);

            return await ParseDataResult<NganLuongVietcombankCheckOrderResponseDataDto>(response);
        }

        public async Task<NganLuongVietcombankCancelOrderResponseDataDto> VietcombankCancelOrder(NganLuongVietcombankCancelOrderInputDataDto input)
        {
            var client = PrepareClient();
            var formData = FormDataHelper.ToFormData(input);
            var body = new FormUrlEncodedContent(formData);
            var response = await client.PostAsync($"{Host}/cancel-payment/index", body);

            return await ParseDataResult<NganLuongVietcombankCancelOrderResponseDataDto>(response);
        }
    }
}
