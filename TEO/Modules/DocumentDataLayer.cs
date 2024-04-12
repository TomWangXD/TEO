using System.Data;

namespace TEO.Modules
{
    public class DocumentDataLayer
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly TEORepository _teoRepository;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;

        public DocumentDataLayer(TEORepository teoRepository, EmployeeRepository employeeRepository, IConfiguration config, ILogger logger)
        {
            _teoRepository = teoRepository;
            _employeeRepository = employeeRepository;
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
            HttpResponseMessage response = await client.PostAsync(_config["APIs:WorkflowEngine"] + "/TEOWorkflow", content);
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

        public async Task<TEOForm> SaveProject(TEOForm document)
        {
            return await _teoRepository.Update(document);
        }

        public List<Approval> UpdateApproval(List<Approval> approvals, User user, string reaction)
        {
            Approval? currentApproval = approvals.Where(x => x.Approver == user.Employee?.Id && x.Reaction == "").FirstOrDefault();

            if (currentApproval is not null)
            {
                currentApproval.Reaction = reaction;
                currentApproval.ReactionDate = DateTime.UtcNow;
            }
            return approvals;
        }

        public Approval SetNewApproval(int approver, int teoId, string step)
        {
            return new Approval()
            {
                Id = 0,
                TEOId = teoId,
                Approver = approver,
                Step = step,
                Reaction = string.Empty,
                ReactionDate = null
            };
        }

        public async Task<List<Approval>> SetNewApprovals(TEOForm dataset)
        {
            List<Approval> approvals = new List<Approval>
            {
                SetNewApproval(dataset.EngineeringApprover ?? 0, dataset.Id, ApprovalSteps.ENGINEERING),
                SetNewApproval(dataset.ProductionApprover ?? 0, dataset.Id, ApprovalSteps.PRODUCTION),
                SetNewApproval(dataset.QualityApprover ?? 0, dataset.Id, ApprovalSteps.QUALITY)
            };

            if (dataset.RAndDSignatureNeeded)
            {
                approvals.Add(SetNewApproval(dataset.RAndDApprover ?? 0, dataset.Id, ApprovalSteps.R_AND_D));
            }
            return approvals;
        }
    }
}

