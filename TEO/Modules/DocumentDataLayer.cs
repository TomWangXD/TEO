namespace TEO.Modules
{
    public class DocumentDataLayer
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly TEORepository _teoRepository;
        private readonly ApproverRepository _approverRepository;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;
        private readonly TEOFormElsaLong _elsaReminders;

        public DocumentDataLayer(TEORepository teoRepository, EmployeeRepository employeeRepository, ApproverRepository approverRepository, IConfiguration config, ILogger logger, TEOFormElsaLong elsaReminders)
        {
            _teoRepository = teoRepository;
            _employeeRepository = employeeRepository;
            _approverRepository = approverRepository;
            _config = config;
            _logger = logger;
            _elsaReminders = elsaReminders;
        }

        public async Task<TEOForm> Approve(TEOForm document, User user, string reaction)
        {

            ElsaDocument elsaDocument = new(document);
            
            if (reaction == Statuses.APPROVED)
            {
                switch (elsaDocument.Status)
                {
                    case Statuses.NEW:
                        elsaDocument.Status = Statuses.SUBMITTED;
                        elsaDocument.EngineeringEmails = await GetApproverEmails("Engineering");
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
            }
            else
            {
                elsaDocument.Status = Statuses.REJECTED;
                elsaDocument.CreatedByEmail = await GetCreatedByEmail(elsaDocument.CreatedBy);
            }


            if (document.Id != 0)
            {
                document.Approvals.Add(SetApproval(document, user, reaction));
            }

            TEOForm result = await UpdateObjectStatus(elsaDocument);
            result.Status = Statuses.ACTIVE;
            if(result is not null && result.Status == Statuses.ACTIVE)
            {
                _elsaReminders.Init(result);
                result = await _elsaReminders.SendToElsa();
            }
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
            List<Attachment> Attachments = elsaDocument.Attachments;
            List<Approval> Approvals = elsaDocument.Approvals;

            HttpContent content;

            elsaDocument.AppLocation = _config["AppLocation"] ?? "";
            elsaDocument.EmailAPI = _config["APIs:EmailAPI"] ?? "";

            //content = await GetWorkflowEngineResponseAsync(elsaDocument);
            //elsaDocument = await ParseWorkflowEngineResponseAsync<ElsaDocument>(content);

            TEOForm updatedDocument = new(elsaDocument);

            updatedDocument.Attachments = Attachments;
            updatedDocument.Approvals = Approvals;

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

        public Approval SetApproval(TEOForm document, User user, string reaction)
        {
            return new Approval()
            {
                Id = 0,
                TEOId = document.Id,
                Approver = user.Employee.Id,
                Title = document.Title.ToString(),
                Reaction = reaction == Statuses.APPROVED? Statuses.APPROVED : Statuses.REJECTED,
                ReactionDate = DateTime.UtcNow
            };
        }

        public async Task Reject(TEOForm document, User user, string reaction)
        {
            document.Status = Statuses.REJECTED;
            document.Approvals.Add(SetApproval(document, user, reaction));
            await _teoRepository.Update(document);
        }
        public async Task<bool> IsUserCurrentApprover(TEOForm dataset, User user)
        {
            List<int> CurrentApprovers = (await _approverRepository.GetListBy(x => dataset.Status.Contains(x.ApprovalStep) && x.SiteId == dataset.SiteId)).Select(y => y.EmployeeId).ToList();
            return CurrentApprovers.Any(x => x.Equals(user.Employee?.Id));
        }
    }
}

