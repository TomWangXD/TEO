namespace TEO.EFModels;

public partial class Approver
{
	[Key]
	public int Id { get; set; }

	public int EmployeeId { get; set; }

	public int SiteId { get; set; }

	[StringLength(100)]
	public string ApprovalStep { get; set; } = null!;

	public bool IsDeleted { get; set; } = false;

}
