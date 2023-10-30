
namespace TEO.Modules
{
    public class DocumentDataLayer
    {
        private readonly IDbContextFactory<TEOContext> _contextFactory;
        private readonly EmployeeRepository _employeeRepository;
        private readonly ApproverRepository _approverRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;

        public DocumentDataLayer(IDbContextFactory<TEOContext> contextFactory, EmployeeRepository employeeRepository, ApproverRepository approverRepository, IHttpContextAccessor httpContextAccessor, IConfiguration config, ILogger logger)
        {
            _contextFactory = contextFactory;
            _employeeRepository = employeeRepository;
            _approverRepository = approverRepository;
            _httpContextAccessor = httpContextAccessor;
            _config = config;
            _logger = logger;
        }


        public async Task<TEOForm> Approve(TEOForm document)
        {
            ElsaDocument elsaDocument = new(document);

            switch(elsaDocument.Status)
            {
                case Statuses.NEW:
                    elsaDocument.Status = Statuses.SUBMITTED;
                    elsaDocument.EngineeingEmails = await GetApproverEmails("Engineering");
                    break;
                case Statuses.PENDING_ENGINEERING:
                    elsaDocument.Status = Statuses.APPROVED_ENGINEERING;
                    elsaDocument.ProductionEmails = await GetApproverEmails("Production");
                    break;
                case Statuses.PENDING_PRODUCTION:
                    elsaDocument.Status = Statuses.APPROVED_PRODUCTION;
                    //if (R & D is needed)
                    elsaDocument.RAndDEmails = await GetApproverEmails("R&D");
                    break;
                case Statuses.PENDING_R_AND_D:
                    elsaDocument.Status = Statuses.APPROVED_R_AND_D;
                    elsaDocument.QualityEmails = await GetApproverEmails("Quality");
                    break;
                case Statuses.PENDING_QUALITY:
                    elsaDocument.Status = Statuses.APPROVED_QUALITY;
                    elsaDocument.CreatedByEmail = await GetCreatedByEmail(elsaDocument.CreatedBy);
                    break;
            }

            TEOForm result = await UpdateObjectStatus(elsaDocument);
            return result;
        }

        public async Task<string>GetApproverEmails(string step)
        {
            List<int> ApproverIds = ApproverIds = (await _approverRepository.GetListBy(x => x.ApprovalStep == step)).Select(y => y.EmployeeId).ToList();
            List<string?> ApproverEmails = ApproverEmails = (await _employeeRepository.GetListBy(x => ApproverIds.Contains(x.Id))).Select(y => y.Email).ToList();

            return String.Join(',', ApproverEmails).ToString();
        }

        public async Task<string> GetCreatedByEmail(int createdById)
        {
            string? createdByEmail = (await _employeeRepository.GetBy(x => x.Id == createdById)).Email;
            return createdByEmail ?? throw new Exception("Created by not found");
        }

        public async Task<TEOForm> UpdateObjectStatus(ElsaDocument elsaDocument)
        {
            HttpContent content;

            elsaDocument.AppLocation = _config["AppLocation"] ?? "";
            elsaDocument.EmailAPI = _config["APIs:EmailAPI"] ?? "";
            content = await GetWorkflowEngineResponseAsync(elsaDocument);
            elsaDocument = await ParseWorkflowEngineResponseAsync<ElsaDocument>(content);

            TEOForm updatedDocument = new(elsaDocument);
            updatedDocument = await SaveProject(updatedDocument);

            return updatedDocument;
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

        public async Task<TEOForm>SaveProject(TEOForm document)
        {
            return new TEOForm();
        }


    }
}

