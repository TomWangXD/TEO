namespace TEO.EFModels
{
    public partial class Approver
    {
        public Approver()
        {

        }

        public Approver(ApproverExtended item)
        {
            Id = item.Id;
            SiteId = item.SiteId;
            EmployeeId = item.EmployeeId;
            ApprovalStep = item.ApprovalStep;
            IsDeleted = item.IsDeleted;
        }
    }
}
