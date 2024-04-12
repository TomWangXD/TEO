namespace TEO.EFModels;

public partial class Approver
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public int SiteId { get; set; }

    [Required]
    [StringLength(100)]
    public string ApprovalStep { get; set; } = null!;

    public bool IsDeleted { get; set; } = false;
}
