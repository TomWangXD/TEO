

namespace TEO.Modules
{
    public class DocumentDataLayer
    {
        private readonly IDbContextFactory<DocumentContext> _contextFactory;
        private readonly IDbContextFactory<CommonContext> _commonContextFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;

        public DocumentDataLayer(IDbContextFactory<DocumentContext> contextFactory, IDbContextFactory<CommonContext> commonContextFactory, IHttpContextAccessor httpContextAccessor, IConfiguration config, ILogger logger)
        {
            _contextFactory = contextFactory;
            _commonContextFactory = commonContextFactory;
            _httpContextAccessor = httpContextAccessor;
            _config = config;
            _logger = logger;
        }


        public async Task<HttpContent> GetWorkflowEngineResponseAsync<T>(T item)
        {
            HttpClient client = new(new HttpClientHandler() { UseDefaultCredentials = true });
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            StringContent content = new(
                System.Text.Json.JsonSerializer.Serialize(item),
                System.Text.Encoding.UTF8,
                "application/json"
            );
            HttpResponseMessage response = await client.PostAsync(_config["APIs:WorkflowEngine"] + _config["WorkflowEndpoints:Default"], content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Invalid response from workflow engine");
            }
            return response.Content;
        }

        public async Task<T> ParseWorkflowEngineResponseAsync<T>(HttpContent content)
        {
            String stringContent = await content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<T>(stringContent);
        }


    }
}

