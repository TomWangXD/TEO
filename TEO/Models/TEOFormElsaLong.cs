using Indium.Common.Models.SDRequestResponse;
using Indium.Common.Models.SDTemplateResponse;
using Indium.Components.Form;
using NPOI.SS.Formula.Functions;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using TEO.Modules;

namespace TEO.Models
{
    public class TEOFormElsaLong : TEOForm
    {
        private readonly ILogger _logger;
        private readonly IDbContextFactory<CommonContext> _commonDBFactory;
        private readonly IConfiguration _config;
        public TEOFormElsaLong(ILogger<TEOFormElsaLong> logger, IDbContextFactory<CommonContext> commonDBFactory, IConfiguration config)
        {
            _logger = logger;
            _commonDBFactory = commonDBFactory;
            _config = config;
        }
        public string Site { get; set; } = string.Empty;
        public string PreparerEmail { get; set; } = string.Empty;
        public DateTime SevenDaysBefore => ExpirationDate.AddDays(-7);
        public DateTime TwoDaysAfter => ExpirationDate.AddDays(2);
        public DateTime FourDaysAfter => ExpirationDate.AddDays(4);
        public DateTime SixDaysAfter => ExpirationDate.AddDays(6);
        public string FullTeoNum => $"{Site}-{TeoNumber}";
        public string AppLocation => _config["AppLocation"] ?? string.Empty;
        public string EmailApi => _config["APIs:EmailAPI"] ?? string.Empty;
        public string ExpirationDateString => ExpirationDate.ToString("dd MMM yyyy  hh:mm tt (K) ");


        public TEOFormElsaLong Init(TEOForm form)
        {
            Id = form.Id;
            Gkey = form.Gkey;
            CreatedBy = form.CreatedBy;
            CreatedDate = form.CreatedDate;
            ModifiedBy = form.ModifiedBy;
            ModifiedDate = form.ModifiedDate;
            Status = form.Status;
            PreparedBy = form.PreparedBy;
            SiteId = form.SiteId;
            TeoNumber = form.TeoNumber;
            StartDate = form.StartDate;
            StopDate = form.StopDate;
            MachineId = form.MachineId;
            Title = form.Title;
            OrderDescription = form.OrderDescription;
            EvaluationProtocol = form.EvaluationProtocol;
            PassFailCriteria = form.PassFailCriteria;
            ResultantMaterialHandlingInstructions = form.ResultantMaterialHandlingInstructions;
            IPNRef = form.IPNRef;
            JobRef = form.JobRef;
            MRBNumber = form.MRBNumber;
            Comments = form.Comments;
            RAndDSignatureNeeded = form.RAndDSignatureNeeded;
            FinalDispositionNotes = form.FinalDispositionNotes;
            Attachments = form.Attachments;
            Approvals = form.Approvals;
            try
            {
                CommonContext context = _commonDBFactory.CreateDbContext();
                Site = context.CmSiteMasters.Where(x => x.Id == form.Id).Select(x => x.SiteCode).FirstOrDefault() ?? string.Empty;
                PreparerEmail = context.CmEmployeeMasters.Where(x => x.Id == PreparedBy).Select(x => x.Email).FirstOrDefault() ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());
            }
            return this;
        }
        public TEOForm ToForm()
        {
            return new TEOForm() 
            {
                Id = this.Id,
                Gkey = this.Gkey,
                CreatedBy = this.CreatedBy,
                CreatedDate = this.CreatedDate,
                ModifiedBy = this.ModifiedBy,
                ModifiedDate = this.ModifiedDate,
                Status = this.Status,
                PreparedBy = this.PreparedBy,
                SiteId = this.SiteId,
                TeoNumber = this.TeoNumber,
                StartDate = this.StartDate,
                StopDate = this.StopDate,
                MachineId = this.MachineId,
                Title = this.Title,
                OrderDescription = this.OrderDescription,
                EvaluationProtocol = this.EvaluationProtocol,
                PassFailCriteria = this.PassFailCriteria,
                ResultantMaterialHandlingInstructions = this.ResultantMaterialHandlingInstructions,
                IPNRef = this.IPNRef,
                JobRef = this.JobRef,
                MRBNumber = this.MRBNumber,
                Comments = this.Comments,
                RAndDSignatureNeeded = this.RAndDSignatureNeeded,
                FinalDispositionNotes = this.FinalDispositionNotes,
                Attachments = this.Attachments,
                Approvals = this.Approvals
            };
         
        }
        public async Task<TEOForm> SendToElsa()
        {
            TEOForm Retort = this.ToForm();
            HttpContent response = await GetWorkflowEngineResponseAsync<TEOFormElsaLong>(this);
            TEOFormElsaLong? ResponseForm = await ParseWorkflowEngineResponseAsync<TEOFormElsaLong>(response);
            if (ResponseForm is not null)
            {
                Retort = ResponseForm.ToForm();
            }
            return Retort;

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

        public async Task<TEOFormElsaLong?> ParseWorkflowEngineResponseAsync<T>(HttpContent content)
        {
            String stringContent = await content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<TEOFormElsaLong>(stringContent);
        }

    }
}
