using System.Text.Json;
using Core.Application.Helpers;
using Core.Domain.Types.MPos.Input;
using Core.Domain.Types.MPos.Response;

namespace Core.Application.RequestClients.MPos
{
    public partial class MPosRequestClient : BaseService, IMPosRequestClient
    {
        public async Task<MPosCancelQrOrderResponseDataDto> CancelQrOrder(MPosCancelQrOrderInputDataDto input)
        {
            var client = PrepareClient();
            var jsonData = JsonSerializer.Serialize(
                input,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });

            var reqData = AES128ECBHelper.EncryptAES128ECB(jsonData.ToString(), ServiceAppsetting.MPos.SecretKey);
            var requestJson = new MPosBaseQrOrderInputDataDto()
            {
                ReqData = reqData
            };

            var body = JsonContent.Create(requestJson);
            var response = await client.PostAsync($"{Host}/orderQR", body);

            return await ParseDataResult<MPosCancelQrOrderResponseDataDto>(response);
        }

        public async Task<MPosCreateQrOrderResponseDataDto> CreateQrOrder(MPosCreateQrOrderInputDataDto input)
        {
            var client = PrepareClient();
            var requestJson = PrepareEncryptData<MPosCreateQrOrderInputDataDto>(input);

            var body = JsonContent.Create(requestJson);
            var response = await client.PostAsync($"{Host}/orderQR", body);
            return await ParseDataResult<MPosCreateQrOrderResponseDataDto>(response);
        }

        public async Task<MPosTransactionStatusQrOrderResponseDataDto> GetTransactionStatusQrOrder(MPosGetTracsactionStatusQrOrderInputDataDto input)
        {
            var client = PrepareClient();
            var requestJson = PrepareEncryptData<MPosGetTracsactionStatusQrOrderInputDataDto>(input);

            var body = JsonContent.Create(requestJson);
            var response = await client.PostAsync($"{Host}/orderQR", body);

            return await ParseDataResult<MPosTransactionStatusQrOrderResponseDataDto>(response);
        }

        public async Task<string> GetQrCode(string qrCode)
        {
            var client = PrepareClient();
            var response = await client.GetAsync($"https://api.qrserver.com/v1/create-qr-code/?size=500x500&data={qrCode}");
            response.EnsureSuccessStatusCode();

            byte[] imageBytes = await response.Content.ReadAsByteArrayAsync();
            string result = Convert.ToBase64String(imageBytes);
            return result;
        }
    }
}
