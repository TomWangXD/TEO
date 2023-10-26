
namespace TEO.EFModels
{
    public class ApproverExtended
    {
        public int Id { get; set; }

        public string Employee { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "The Approver field is required")]
        public int EmployeeId { get; set; }

        [Required (ErrorMessage = "The Site field is required")]
        public string Site { get; set; } = string.Empty;

        public int SiteId { get; set; }

        [Required (ErrorMessage = "The Step field is required")]
        public string ApprovalStep { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }
    }
}
