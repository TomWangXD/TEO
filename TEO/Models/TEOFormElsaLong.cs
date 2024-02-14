using DevExpress.ClipboardSource.SpreadsheetML;
using Indium.Common.Models.SDRequestResponse;
using Indium.Common.Models.SDTemplateResponse;
using Indium.Components.Form;
using Microsoft.AspNetCore.Components;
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
        private readonly NavigationManager _navMan;
        public TEOFormElsaLong(ILogger<TEOFormElsaLong> logger, IDbContextFactory<CommonContext> commonDBFactory, IConfiguration config, NavigationManager navMan)
        {
            _logger = logger;
            _commonDBFactory = commonDBFactory;
            _config = config;
            _navMan = navMan;
        }
        [JsonConstructor]
        public TEOFormElsaLong(object thing)
        {

        }
        public string Site { get; set; } = string.Empty;
        public string PreparerEmail { get; set; } = string.Empty;
        public string SevenDaysBefore => ExpirationDate.AddDays(-7).ToString("u").Replace(" ", "T");
        public string DayOf => ExpirationDate.ToString("u").Replace(" ", "T");
        public string TwoDaysAfter => ExpirationDate.AddDays(2).ToString("u").Replace(" ", "T");
        public string FourDaysAfter => ExpirationDate.AddDays(4).ToString("u").Replace(" ", "T");
        public string SixDaysAfter => ExpirationDate.AddDays(6).ToString("u").Replace(" ", "T");
        public string FullTeoNum => $"{Site}-{TeoNumber.ToString().PadLeft(4, '0')}";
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
            MachineId = form.MachineId;
            Title = form.Title;
            OrderDescription = form.OrderDescription;
            EvaluationProtocol = form.EvaluationProtocol;
            ExpirationDate = form.ExpirationDate;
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
                Site = context.CmSiteMasters.Where(x => x.Id == form.SiteId).Select(x => x.SiteCode).FirstOrDefault() ?? string.Empty;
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
                ExpirationDate = this.ExpirationDate,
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
            TEOFormElsaLong? ResponseForm = await ParseWorkflowEngineResponseAsync(response);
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
            HttpResponseMessage response = await client.PostAsync(_config["APIs:WorkflowEngine"] + _config["WorkflowEndpoints:Reminders"], content);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Unable to set long running TEO reminders for TEO {Gkey}");
            }
            return response.Content;
        }

        public async Task<TEOFormElsaLong?> ParseWorkflowEngineResponseAsync(HttpContent content)
        {
            TEOFormElsaLong tempObject = this;
            try
            {
                String stringContent = await content.ReadAsStringAsync();
                bool? Success = System.Text.Json.JsonSerializer.Deserialize<bool>(stringContent);
                if (Success != true)
                {
                    _logger.LogError($"Error in triggering Elsa Long Workflow for {this.Site + "-" + this.TeoNumber.ToString()}{Environment.NewLine}Received null or false in response from triggering.");
                }
            }
            catch (Exception ex )
            {
                _logger.LogError(ex.ToString());
            }
            return tempObject;
        }
        public async Task<bool> CancelReminderEmails(Guid? key = null)
        {
            bool RemindersCanceled = false;

            string keyPass = key?.ToString() ?? Gkey.ToString();

            HttpClient client = new(new HttpClientHandler() { UseDefaultCredentials = true });
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            string route = $"{_config["APIs:WorkflowEngine"]}{_config["WorkflowEndpoints:Reminders"]}/{keyPass}";
            HttpResponseMessage response = await client.GetAsync(route);
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    string content = await response.Content.ReadAsStringAsync();
                    bool result = System.Text.Json.JsonSerializer.Deserialize<bool>(content);
                    if (result)
                    {
                        RemindersCanceled = result;
                    }
                }
                catch (JsonException ex)
                {
                    //Makes it fail silently if we get invalid error. Which is fine, Its expected and doesn't have a huge impact on usability. 
                    _logger.LogError(ex.ToString());
                }
            }
            return RemindersCanceled;

        }
        public async Task<bool> SendClosedEmail()
        {
            bool result = false; 
            String body = "";
            body += "<h3>" + FullTeoNum + " Has Been Closed.</h3> <br/>";
            body += "<a href=\"https://" + AppLocation + "/TEO/Form/" + Gkey + "\">Click Here To View Details</a><br/>";
            body += "<b>TEO Number: </b>" + FullTeoNum + "<br/>";
            body += "<b>Expiration Date: </b>" + ExpirationDateString + "<br/>";
            RegularEmailRequest email = new()
            {
                Recipients = PreparerEmail,
                Subject = $"{FullTeoNum} Has Been Closed",
                Body = body,
                IsBodyHtml = true
            };
            try
            {
                HttpResponseMessage response = Indium.Common.Modules.APIs.SendRegularEmail(email, _logger, _config);
                if (response.IsSuccessStatusCode)
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                //This notification shouldn't halt the application based on sending the email. So it fails silently if it is unable to send email.
                _logger.LogError(ex.ToString());
                
            }
            return result;
        }

    }
}
