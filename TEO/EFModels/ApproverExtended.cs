namespace TEO.EFModels
{
    public class ApproverExtended
    {
        public int Id { get; set; }

        public string Employee { get; set; } = string.Empty;

        public int EmployeeId { get; set; }

        public string Site { get; set; } = string.Empty;

        public int SiteId { get; set; }

        public string ApprovalStep { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }
    }
}
