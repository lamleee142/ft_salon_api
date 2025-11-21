using Core.Domain.AppsettingTypes;

namespace Core.Application.RequestClients
{
    public partial class StorageRequestClient : BaseService, IStorageRequestClient
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StorageRequestClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public ServiceAppsetting ServiceAppsetting { get; set; }

        public string Host { get; set; }

        protected HttpClient PrepareClient(string accessToken)
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
            Host = ServiceAppsetting.Upload.Host;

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
