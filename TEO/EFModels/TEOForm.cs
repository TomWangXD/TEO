namespace TEO.EFModels;

[Table("TEOs")]
public partial class TEOForm
{
	[Key]
	public int Id { get; set; }

	public Guid Gkey { get; set; } = Guid.NewGuid();

	public int CreatedBy { get; set; }

	public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

	public int? ModifiedBy { get; set; }

	public DateTime? ModifiedDate { get; set; }

    [MaxLength(150)]
    public string Status { get; set;  }

	//----------------------------------------------------------

	[Required]
	public int PreparedBy { get; set; }

	[Required]
	public int SiteId { get; set; }

	[Required]
	public int TeoNumber { get; set; }

	[Required]
	public DateTime StartDate { get; set; }

	[Required]
	public DateTime StopDate { get; set; }

	public DateTime ExpirationDate => StartDate.AddDays(90);

	[StringLength(20)]
	public string? MachineId { get; set; }

	[Required]
	[MaxLength(1000)]
	public byte[] Title { get; set; } = null!;

	[Required]
	[MaxLength(1000)]
	public byte[] OrderDescription { get; set; } = null!;

	[Required]
	[MaxLength(1000)]
	public byte[] EvalutationProtocol { get; set; } = null!;

	[Required]
	[StringLength(1000)]
	public string PassFailCriteria { get; set; } = null!;

	[Required]
	[StringLength(1000)]
	public string ResultantMaterialHandlingInstructions { get; set; } = null!;

	[StringLength(100)]
	public string? IPNRef { get; set; } = "GLOBAL";

	[StringLength(100)]
	public string? JobRef { get; set; }

	[StringLength(100)]
	public string? MRBNumber { get; set; }

	[StringLength(1000)]
	public string? Comments { get; set; }

	public bool RAndDSignatureNeeded { get; set; } = false;

	[StringLength(1000)]
	public string? FinalDispositionNotes { get; set; }

	public virtual List<Attachment> Attachments { get; set; } = new();

	public virtual List<Approval> Approvals { get; set; } = new();
}
