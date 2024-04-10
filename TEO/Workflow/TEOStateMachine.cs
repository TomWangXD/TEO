using Stateless;

namespace TEO.Workflow;

public class TEOStateMachine
{
    public TEOStateMachine(User user, TEORepository teoRepository, TEOFormElsaLong elsaReminders)
    {
        _user = user;
        _teoRepository = teoRepository;
        _elsaReminders = elsaReminders;

        Configure();
    }

    #region Properties
    public StateMachine<string, Triggers> StateMachine = new(Statuses.NEW);
    public TEOForm? FormData;
    #endregion

    #region Fields
    private readonly User _user;
    private readonly TEORepository _teoRepository;
    private readonly TEOFormElsaLong _elsaReminders;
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
            //TODO: Handle this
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
            .OnEntryFromAsync(Triggers.Reopen, HandleReopen)
            .OnEntryAsync(HandleNewSubmission);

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
            .Permit(Triggers.Close, Statuses.CLOSED)
            .Permit(Triggers.Reopen, Statuses.NEW)
            .OnEntryAsync(HandleExpired);
    }

    private async Task HandleNewSubmission()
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

            //TODO: Create Action Items
        }

        FormData.Status = Statuses.IN_PROGRESS;
        await _teoRepository.Update(FormData);
    }

    private async Task HandleApprovalInProgress()
    {
        ArgumentNullException.ThrowIfNull(FormData);

        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();

        Approval? currentApproval = FormData.Approvals.Where(x => x.Approver == FormData.ModifiedBy && x.Reaction == null).FirstOrDefault();
        if (currentApproval is not null)
        {
            currentApproval.Reaction = Statuses.APPROVED;
            currentApproval.ReactionDate = DateTime.UtcNow;
        }

        if (!FormData.Approvals.Any(x => x.Reaction == null || x.Reaction == Statuses.REJECTED))
        {
            FormData.Status = Statuses.ACTIVE;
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

        //TODO: Remove Action Items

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
        FormData.ModifiedBy = _user.Employee?.Id ?? 0;
        FormData.ModifiedDate = DateTime.UtcNow.ToLocalTime();

        await _teoRepository.Create(FormData);

        await HandleWorkflow(FormData, Triggers.Submit);
    }
    #endregion
}
