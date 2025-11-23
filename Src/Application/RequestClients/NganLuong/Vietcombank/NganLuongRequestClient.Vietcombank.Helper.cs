using Core.Domain.AppsettingTypes;

namespace Core.Application.RequestClients
{
    public partial class NganLuongRequestClient : BaseService, INganLuongRequestClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NganLuongRequestClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public ServiceAppsetting ServiceAppsetting { get; set; }

        public IdentityAppsetting IdentityAppsetting { get; set; }

        public string Host { get; set; }

        protected HttpClient PrepareClient()
        {
            var client = _httpClientFactory.CreateClient();
            Host = ServiceAppsetting.NganLuong.Vietcombank.Host;

            return client;
        }

        protected async Task<string> GetResponseContent(HttpResponseMessage response)
        {
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                string? errorMessage;
                try
                {
                    errorMessage = JToken.Parse(responseContent)["error"]?["message"]?.ToString()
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
            var dataToken = responseToken["result_data"];

            if (dataToken == null) throw new RequestFailedException();
            return dataToken.ToObject<T>() ?? throw new RequestFailedException();
        }
    }
}
