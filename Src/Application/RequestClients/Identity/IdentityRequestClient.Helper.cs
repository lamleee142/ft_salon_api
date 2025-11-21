using Core.Domain.AppsettingTypes;

namespace Core.Application.RequestClients
{
    public partial class IdentityRequestClient : BaseService, IIdentityRequestClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IdentityRequestClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public ServiceAppsetting ServiceAppsetting { get; set; }

        public IdentityAppsetting IdentityAppsetting { get; set; }

        public string Host { get; set; }

        public string AppCode { get; set; }

        public string AccessToken { get; set; }

        protected HttpClient PrepareClient()
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {ServiceAppsetting.Identity.AccessToken}");
            Host = ServiceAppsetting.Identity.Host;
            AppCode = IdentityAppsetting.IssuerSigningKey.First().Issuer;
            AccessToken = ServiceAppsetting.Identity.AccessToken;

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
            var dataToken = responseToken["data"];

            if (dataToken == null) throw new RequestFailedException();
            return dataToken.ToObject<T>() ?? throw new RequestFailedException();
        }

        protected async Task<T?> ParseDataOrDefaultResult<T>(HttpResponseMessage response)
        {
            var responseToken = JToken.Parse(await GetResponseContent(response));
            var dataToken = responseToken["data"];

            if (dataToken == null) return default;
            return dataToken.ToObject<T?>() ?? default;
        }

        protected async Task<IPaging<T>> ParsePagingResult<T>(HttpResponseMessage response, int page, int size)
        {
            var responseToken = JToken.Parse(await GetResponseContent(response));
            var total = responseToken["meta"]?["total"]?.Value<int>() ?? 0;
            var items = responseToken["data"]?.ToObject<List<T>>();

            var result = new Paging<T>(page, size) { Total = total };
            if (items.IsNotNullOrEmpty()) result.Items = items;

            return result;
        }
    }
}
