namespace TEO.EFModels;

[Table("TEO_Approvals")]
public partial class Approval
{
	[Key]
	public int Id { get; set; }

	public int TEOId { get; set; }

	[Required]
	public int Approver { get; set; }

	[Required]
	[StringLength(100)]
	public string Title { get; set; } = null!;

	[StringLength(100)]
	public string? Reaction { get; set; }

	public DateTime? ReactionDate { get; set; }
}
