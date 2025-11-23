using System.Text.Json;
using Core.Application.Helpers;
using Core.Domain.AppsettingTypes;
using Core.Domain.Types.MPos.Input;

namespace Core.Application.RequestClients.MPos
{
    public partial class MPosRequestClient : BaseService, IMPosRequestClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MPosRequestClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public ServiceAppsetting ServiceAppsetting { get; set; }

        public IdentityAppsetting IdentityAppsetting { get; set; }

        public string Host { get; set; }

        protected HttpClient PrepareClient()
        {
            var client = _httpClientFactory.CreateClient();
            Host = ServiceAppsetting.MPos.Host;

            return client;
        }

        protected MPosBaseQrOrderInputDataDto PrepareEncryptData<T>(T input)
        {
            var jsonData = JsonSerializer.Serialize(
                input,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                });

            var reqData = AES128ECBHelper.EncryptAES128ECB(jsonData, ServiceAppsetting.MPos.SecretKey);
            var result = new MPosBaseQrOrderInputDataDto
            {
                ReqData = reqData
            };
            return result;
        }

        protected async Task<string> GetResponseContent(HttpResponseMessage response)
        {
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                string? errorMessage;
                try
                {
                    errorMessage = JToken.Parse(responseContent)["message"]?.ToString()
                        ?? response.ReasonPhrase;
                }
                catch
                {
                    errorMessage = response.ReasonPhrase;
                }

                throw new RequestFailedException(errorMessage ?? "Request failed", (int)response.StatusCode);
            }

            return responseContent;
        }

        protected async Task<T> ParseResult<T>(HttpResponseMessage response)
        {
            var responseContent = await GetResponseContent(response);
            return responseContent.ToObject<T>() ?? throw new RequestFailedException();
        }

        protected async Task<T> ParseDataResult<T>(HttpResponseMessage response)
        {
            var responseToken = JToken.Parse(await GetResponseContent(response));
            var resCode = responseToken["resCode"]?.ToString();
            var message = responseToken["message"]?.ToString() ?? string.Empty;
            if (resCode == null || resCode != "200") throw new RequestFailedException(message);
            var dataToken = responseToken["resData"];
            if (dataToken == null) throw new RequestFailedException("Không có resData trả về");
            var data = AES128ECBHelper.DecryptAES128ECB(dataToken.ToString(), ServiceAppsetting.MPos.SecretKey);
            return data.ToObject<T>() ?? throw new RequestFailedException();
        }
    }
}
