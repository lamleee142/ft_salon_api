using Core.Domain.AppsettingTypes;

namespace Core.Application.RequestClients
{
    public partial class ZNSRequestClient : BaseService, IZNSRequestClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ZNSRequestClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public ServiceAppsetting ServiceAppsetting { get; set; }

        public string Host { get; set; }

        protected HttpClient PrepareClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ServiceAppsetting.ZNS.AccessToken}");
            Host = ServiceAppsetting.ZNS.Host;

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
                    errorMessage = JToken.Parse(responseContent)["responseStatus"]?["message"]?.ToString()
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
    }
}
