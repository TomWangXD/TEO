using Indium.Components.ActionItems.DataTransferObjects;
using Indium.Components.ActionItems.Models;
using Indium.Components.ActionItems.Modules;
using Stateless;

namespace TEO.Workflow;

public class TEOStateMachine
{
    public TEOStateMachine(User user, TEORepository teoRepository, EmployeeRepository employeeRepository, IDbContextFactory<CommonContext> commonDBFactory, TEOFormElsaLong elsaReminders, ApiActionItems actionItemService, IConfiguration configuration, ILogger<TEOStateMachine> logger)
    {
        _user = user;
        _teoRepository = teoRepository;
        _employeeRepository = employeeRepository;
        _elsaReminders = elsaReminders;
        _commonDBFactory = commonDBFactory;
        _actionItemService = actionItemService;
        _configuration = configuration;
        _logger = logger;

        Configure();
    }

    #region Properties
    public StateMachine<string, Triggers> StateMachine = new(Statuses.NEW);
    public TEOForm? FormData;
    #endregion

    #region Fields
    private readonly User _user;
    private readonly TEORepository _teoRepository;
    private readonly EmployeeRepository _employeeRepository;
    private readonly TEOFormElsaLong _elsaReminders;
    private readonly IDbContextFactory<CommonContext> _commonDBFactory;
    private readonly ApiActionItems _actionItemService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TEOStateMachine> _logger;
    #endregion

    #region Methods
    public void InitializeWorkflowState(string initialState)
    {
        StateMachine = new(initialState);
        Configure();
    }

    public async Task HandleWorkflow(TEOForm currentForm, Triggers trigger)
    {
        FormData = currentForm;

        if (StateMachine.CanFire(trigger))
        {
            await StateMachine.FireAsync(trigger);
        }
        else
        {
            throw new ArgumentNullException($"No workflow is configured for a status of: {StateMachine.State} and a trigger of: {trigger}");
        }
    }
    #endregion

    #region PrivateMethods
    /// <summary>
    /// The brains of the state machine.
    /// Any Permit under a Configure are directions the logic can head
    /// Any OnEntry will be triggered when the state is changed
    /// </summary>
    private void Configure()
    {
        StateMachine.Configure(Statuses.NEW)
            .PermitReentry(Triggers.Submit)
            .Permit(Triggers.Approve, Statuses.ACTIVE)
            .Permit(Triggers.Reject, Statuses.REJECTED)
            .OnEntryAsync(HandleUpdate)
            .OnEntryFromAsync(Triggers.Reopen, HandleReopen)
            .OnEntryFromAsync(Triggers.Submit, HandleNewSubmission);

        StateMachine.Configure(Statuses.IN_PROGRESS)
            .PermitReentry(Triggers.Submit)
            .PermitReentry(Triggers.Approve)
            .Permit(Triggers.Reject, Statuses.REJECTED)
            .Permit(Triggers.Close, Statuses.CLOSED)
            .OnEntryAsync(HandleApprovalInProgress);

        StateMachine.Configure(Statuses.ACTIVE)
            .Permit(Triggers.Close, Statuses.CLOSED)
            .OnEntryAsync(HandleActive);

        StateMachine.Configure(Statuses.CLOSED)
            .Permit(Triggers.Reopen, Statuses.NEW)
            .OnEntryAsync(HandleClosed);

        StateMachine.Configure(Statuses.REJECTED)
            .PermitReentry(Triggers.Reject)
            .Permit(Triggers.Approve, Statuses.IN_PROGRESS)
            .Permit(Triggers.Close, Statuses.CLOSED)
            .Permit(Triggers.Reopen, Statuses.NEW)
            .OnEntryAsync(HandleRejected);

        StateMachine.Configure(Statuses.EXPIRED)
            .Permit(Triggers.Approve, Statuses.IN_PROGRESS)
            .Permit(Triggers.Close, Statuses.CLOSED)
            .Permit(Triggers.Reopen, Statuses.NEW)
            .OnEntryAsync(HandleExpired);
    }

    private async Task HandleUpdate()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        if (FormData.Id == 0)
        {
            FormData.CreatedBy = _user.Employee?.Id ?? 0;
            FormData.CreatedDate = DateTime.UtcNow.ToLocalTime();
            FormData.TeoNumber = await _teoRepository.GetNextTeoNum();
        }
        else
        {
            FormData.ModifiedBy = _user.Employee?.Id ?? 0;
            FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();
        }

        await _teoRepository.Update(FormData);
    }

    private async Task HandleNewSubmission()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        if (FormData.Approvals.Count <= 0)
        {
            FormData.Approvals = new()
            {
                new(FormData.Id,  ApprovalSteps.ENGINEERING, FormData.EngineeringApprover),
                new(FormData.Id,  ApprovalSteps.PRODUCTION, FormData.ProductionApprover),
                new(FormData.Id,  ApprovalSteps.QUALITY, FormData.QualityApprover)
            };

            if (FormData.RAndDSignatureNeeded)
            {
                FormData.Approvals.Add(new(FormData.Id, ApprovalSteps.R_AND_D, FormData.RAndDApprover));
            }

            CreateActionItems(FormData);
        }

        FormData.Status = Statuses.IN_PROGRESS;
        await _teoRepository.Update(FormData);
    }

    private async Task HandleApprovalInProgress()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        if (FormData.Status == Statuses.EXPIRED && DateTime.Now < FormData.ExpirationDate)
        {
            FormData.Status = Statuses.IN_PROGRESS;
        }

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();

        Approval? currentApproval = FormData.Approvals.Where(x => x.Approver == FormData.ModifiedBy && x.Reaction == null).FirstOrDefault();
        if (currentApproval is not null)
        {
            currentApproval.Reaction = Actions.APPROVED;
            currentApproval.ReactionDate = DateTime.UtcNow;

            RemoveActionItem(currentApproval);
        }

        if (!FormData.Approvals.Any(x => x.Reaction == null || x.Reaction == Statuses.REJECTED))
        {
            FormData.Status = Statuses.ACTIVE;
            await NotifyOriginator(Actions.APPROVED);

		}

        await _teoRepository.Update(FormData);
    }

    private async Task HandleActive()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();

        await _teoRepository.Update(FormData);
    }

    private async Task HandleClosed()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();
        FormData.Status = Statuses.CLOSED;

        await _teoRepository.Update(FormData);

        if (FormData.Gkey != Guid.Empty)
        {
            _elsaReminders.Init(FormData);
            await _elsaReminders.SendClosedEmail();
        }
    }

    private async Task HandleRejected()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();
        FormData.Status = Statuses.REJECTED;

        Approval? currentApproval = FormData.Approvals.Where(x => x.Approver == FormData.ModifiedBy && x.Reaction == null).FirstOrDefault();
        if (currentApproval is not null)
        {
            currentApproval.Reaction = Statuses.REJECTED;
            currentApproval.ReactionDate = DateTime.UtcNow;

            RemoveActionItem(currentApproval);
        }

        await _teoRepository.Update(FormData);
    }

    private async Task HandleExpired()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();

        await _teoRepository.Update(FormData);
    }

    private async Task HandleReopen()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        // This is creating a new form and leaving the old one untouched
        FormData.Id = 0;
        FormData.Gkey = Guid.Empty;
        FormData.Approvals = new();
        FormData.Status = Statuses.NEW;
        FormData.CreatedDate = DateTime.UtcNow.ToLocalTime();

        await _teoRepository.Create(FormData);

        await NotifyOriginator(Actions.REOPENED);
    }

    public async Task NotifyOriginator(string action)
    {
		string basePath = _configuration.GetValue<string>("AppLocation") ?? throw new ArgumentException("Cannot get base path");
		string relativePath = _configuration.GetValue<string>("NewFormURL") ?? throw new ArgumentException("Cannot get relative path");
		string body = "Hello,<br><br>";
		body += $"TEO #{FormData?.TeoNumber} has been {action}.<br>";
        if (action == Actions.REOPENED)
        {
            body += "Please make sure you select new approvers and resubmit it.<br><br>";
        }
		body += "The details can be viewed here: ";
		body += $"<a href={basePath}{relativePath}{FormData?.Gkey}>View Form</a>";

		CmEmployeeMaster? createdByEmployee = await _employeeRepository.GetBy(x => FormData != null && FormData.CreatedBy == x.Id);
		if (createdByEmployee?.Email != null)
		{
			RegularEmailRequest email = new()
			{
				Subject = $"TEO #{FormData?.TeoNumber} has been {action}",
				Body = body,
				Recipients = createdByEmployee.Email,
				IsBodyHtml = true
			};

			APIs.SendRegularEmail(email, _logger, _configuration);
		}
	}

    private void CreateActionItems(TEOForm formData)
    {
        try
        {
            string appName = _configuration.GetValue<string>("ApplicationTitle") ?? throw new ArgumentException("Cannot get application title");
            string basePath = _configuration.GetValue<string>("AppLocation") ?? throw new ArgumentException("Cannot get base path");
            string relativePath = _configuration.GetValue<string>("NewFormURL") ?? throw new ArgumentException("Cannot get relative path");

            CommonContext context = _commonDBFactory.CreateDbContext();
            string siteCode = context.CmSiteMasters.Where(x => x.Id == formData.SiteId).Select(x => x.SiteCode).FirstOrDefault() ?? string.Empty;

            foreach (Approval approval in formData.Approvals)
            {
                List<ActionItemModel> actionItems = new() {
                    new()
                    {
                        Application = appName,
                        CreatedBy = _user.Employee?.Id ?? 0,
                        Type = ActionItemTypes.Reoccurring,
                        ReminderInterval = 1,
                        ReminderIntervalUnit = IntervalUnits.Days,
                        IsEscalating = false,
                        StartDate = DateTime.UtcNow,
                        EndDate = null,
                        Title = $"TEO #{formData.TeoNumber} {approval.Step}",
                        Description = $"A new TEO is waiting for your approval.<br /> <br />" +
                                      $"TEO Number: {formData.TeoNumber}<br /> " +
                                      $"Start Date: {formData.StartDate.Date.ToShortDateString()}<br /> " +
                                      $"Site: {siteCode}<br /> " +
                                      $"Stop Date: {formData.ExpirationDate.Date.ToShortDateString()}<br /> " +
                                      $"Machine ID(if available): {formData.MachineId}<br /> " +
                                      $"Title: {formData.TitleText}<br /> " +
                                      $"Description of Order: {formData.OrderDescriptionText}",

                        URL = $"{basePath}{relativePath}{formData.Gkey}",
                        AssignedTo = new List<AssignedToModel>()
                        {
                            new()
                            {
                                UserAssigned = approval.Approver,
                                EscalationLevel = 0
                            }
                        }
                    }
                };
                
                // There currently seems to be a bug with creating multiple action items at once
                // Creating them individually for now
                IEnumerable<ActionItemModel> newlyCreatedActionItems = _actionItemService.Create(actionItems);

                approval.ActionItemId = newlyCreatedActionItems.First().Id;
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Unable to create Action Item! Error: {ex}");
        }
    }

    private async void RemoveActionItem(Approval approval)
    {
        try
        {
            if (approval.ActionItemId is not null)
            {
                // ApiActionItems seems to be broken for List<int> so we are using List<ActionItemModel>
                // This is not ideal and should be fixed once Action Items is corrected
                IEnumerable<ActionItemModel> actionItems = await _actionItemService.Get(new List<int>() { (int)approval.ActionItemId });
                List<Guid> guids = actionItems.Select(x => x.GKey).ToList();
                await _actionItemService.Delete(guids);
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Unable to delete Action Item #{approval.ActionItemId}! Error: {ex}");
        }
    }
    #endregion
}
