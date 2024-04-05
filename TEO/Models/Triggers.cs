namespace TEO.Models;

/// <summary>
/// These are all actions that a user can take for a TEO.
/// Each of these will trigger a change in TEO status
/// </summary>
public enum Triggers
{
    Submit = 0,
    Approve = 1,
    Reject = 2,
    Close = 3,
    Reopen = 4
}
