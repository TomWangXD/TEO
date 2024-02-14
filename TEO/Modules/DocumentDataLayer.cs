using System.Data;
using TEO.DataTransferObjects;

namespace TEO.Modules
{
    public class DocumentDataLayer
    {
        private readonly EmployeeRepository _employeeRepository;
        private readonly TEORepository _teoRepository;
        private readonly ApproverRepository _approverRepository;
        private readonly ApprovalRepository _approvalRepository;
        private readonly SiteRepository _siteRepository;
        private readonly IConfiguration _config;
        public readonly ILogger _logger;
        private readonly TEOFormElsaLong _elsaReminders;

        public DocumentDataLayer(TEORepository teoRepository, EmployeeRepository employeeRepository, ApproverRepository approverRepository, ApprovalRepository approvalRepository, SiteRepository siteRepository, IConfiguration config, ILogger logger, TEOFormElsaLong elsaReminders)
        {
            _teoRepository = teoRepository;
            _employeeRepository = employeeRepository;
            _approverRepository = approverRepository;
            _approvalRepository = approvalRepository;
            _siteRepository = siteRepository;
            _config = config;
            _logger = logger;
            _elsaReminders = elsaReminders;
        }

        public async Task<TEOForm> Approve(TEOForm document, User user, string reaction)
        {
            document = await SaveProject(document);

            document.Approvals = document.Approvals.Count == 0 ? await SetNewApprovals(document) : document.Approvals;

            ElsaDocument elsaDocument = new(document, _siteRepository);
            
            if (reaction == Statuses.APPROVED)
            {
                switch (elsaDocument.Status)
                {
                    case Statuses.NEW:
                        elsaDocument.Status = Statuses.SUBMITTED;
                        elsaDocument.ApproverEmails = await GetEmailList(document);

                        break;
                    case Statuses.IN_PROGRESS:
                        UpdateApproval(elsaDocument.Approvals, user, Statuses.APPROVED);
                        break;
                    case Statuses.REJECTED:
                        UpdateApproval(elsaDocument.Approvals, user, Statuses.APPROVED);
                        break;
                }
            }
            else
            {
                elsaDocument.Status = Statuses.REJECTED; 
                elsaDocument.CreatedByEmail = await GetIndividualEmail(elsaDocument.CreatedBy);
                UpdateApproval(elsaDocument.Approvals, user, Statuses.REJECTED);
            }

            TEOForm result = await UpdateObjectStatus(elsaDocument);
            if(result is not null && result.Status == Statuses.ACTIVE)
            {
                _elsaReminders.Init(result);
                result = await _elsaReminders.SendToElsa();
            }
            return result;
        }

        public async Task<string?> GetEmailList(TEOForm document)
        {
            List<int> approverIds = document.Approvals.Select(approval => approval.Approver).ToList();
            List<CmEmployeeMaster> Employees = await _employeeRepository.GetListBy(x => approverIds.Contains(x.Id));

            return string.Join(',', Employees.Select(x => x.Email).ToList());
        }
        public async Task<string?>GetIndividualEmail(int employeeId)
        {
            return (await _employeeRepository.GetBy(x => x.Id == employeeId) ?? throw new Exception("Employee not found")).Email;
        }

        public async Task<TEOForm> UpdateObjectStatus(ElsaDocument elsaDocument)
        {
            List<Attachment> Attachments = elsaDocument.Attachments;
            List<Approval> Approvals = elsaDocument.Approvals;

            if (elsaDocument.Status == Statuses.SUBMITTED /*NEW*/ || !elsaDocument.Approvals.Any(x => x.ReactionDate == null /*SIGNED BY ALL APPROVERS*/|| elsaDocument.Status == Statuses.REJECTED /*REJECTED*/))
            {
                HttpContent content;
                elsaDocument.AppLocation = _config["AppLocation"] ?? "";
                elsaDocument.EmailAPI = _config["APIs:EmailAPI"] ?? "";
                content = await GetWorkflowEngineResponseAsync(elsaDocument);
                elsaDocument = await ParseWorkflowEngineResponseAsync<ElsaDocument>(content);
            }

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

        public List<Approval> UpdateApproval(List<Approval> approvals, User user, string reaction)
        {
            Approval? currentApproval = approvals.Where(x => x.Approver == user.Employee?.Id && x.Reaction == "").FirstOrDefault();

            if(currentApproval is not null)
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

        public async Task SaveNewApproverAndNotify(TEOForm Value, string newApproverStep)
        {
            Approval? approval = Value.Approvals.Where(x => x.Step == newApproverStep).FirstOrDefault();
            if(approval is null)
            {
                approval = new()
                {
                    TEOId = Value.Id,
                    Step = newApproverStep,

                };
                Value.Approvals.Add(approval);
            }
            switch(newApproverStep)
            {
                case ApprovalSteps.ENGINEERING:
                    if(Value.EngineeringApprover is not null) 
                        approval.Approver = (int)Value.EngineeringApprover;
                    break;
                case ApprovalSteps.PRODUCTION:
                    if (Value.ProductionApprover is not null)
                        approval.Approver = (int)Value.ProductionApprover;
                    break;
                case ApprovalSteps.R_AND_D:
                    if (Value.RAndDApprover is not null)
                        approval.Approver = (int)Value.RAndDApprover;
                    break;
                case ApprovalSteps.QUALITY:
                    if (Value.QualityApprover is not null)
                        approval.Approver = (int)Value.QualityApprover;
                    break;
                default:
                    break;
            }
            await NotifyApprover(Value.Gkey, approval);
            await SaveProject(Value);
        }

        public async Task NotifyApprover(Guid gkey, Approval approval)
        {
            string newApproverEmail = await GetIndividualEmail(approval.Approver) ?? string.Empty;
            SendApproverChangeEmail(gkey, newApproverEmail);
        }

        public void SendApproverChangeEmail(Guid gkey, string? employeeEmail)
        {
            string basePath = _config["AppLocation"] ?? throw new ArgumentException("Cannot get base path");
            string relativePath = _config["NewFormURL"] ?? throw new ArgumentException("Cannot get relative path");
            Uri baseUri = new Uri(basePath);
            Uri fullUri = new Uri(baseUri, relativePath + gkey);

            string fullPath = fullUri.AbsoluteUri;

            RegularEmailRequest email = new RegularEmailRequest
            {
                Subject = "TEO Approval Changes",
                Body = BuildEmailBody(fullPath),
                Recipients = employeeEmail,
                IsBodyHtml = true
            };

            APIs.SendRegularEmail(email, _logger, _config);
        }

        public string BuildEmailBody(string url)
        {
            string body = "Hello,";
            body += "<br><br>";
            body += "You have been selected as an approver for an existing form within the TEO Application";
            body += "<br><br>";
            body += "The details can be viewed here: ";
            body += $"<a href={url}>View Form</a>";

            return body;
        }

        public async Task<TEOForm> ReOpenTeo(TEOForm document, User user)
        {
            TEOForm newDocument = document;
            newDocument.Id = 0;
            newDocument.Gkey = Guid.Empty;
            newDocument.Approvals = newDocument.Approvals.Select(x => { x.Approver = 0; x.Reaction = string.Empty; x.ReactionDate = null; x.Id = 0; return x; }).ToList(); // Clear reaction, reaction date, set Id to 0 for save
            newDocument.Attachments = newDocument.Attachments.Select(x => { x.Id = 0; return x; }).ToList(); // Set Id to 0 for save
            newDocument.Status = Statuses.SUBMITTED;
            newDocument.CreatedDate = DateTime.UtcNow;
            newDocument.ModifiedDate = DateTime.UtcNow;
            newDocument.ModifiedBy = user.Employee?.Id;
            //newDocument.RAndDApprover = null;
            //newDocument.QualityApprover = null;
            //newDocument.ProductionApprover = null;
            //newDocument.EngineeringApprover = null;

            newDocument = await _teoRepository.Create(newDocument);

            //ElsaDocument elsaDocument = new(newDocument, _siteRepository);
            //elsaDocument.ApproverEmails = await GetEmailList(document);
            //await UpdateObjectStatus(elsaDocument);

            return newDocument;
        }

    }
}

