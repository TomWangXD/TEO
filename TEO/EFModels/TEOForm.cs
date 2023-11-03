using TEO.Models.Attributes;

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
    [Display(Name = "Prepared By")]
    [NotDefault]
	public int PreparedBy { get; set; }

	[Required]
    [Display(Name = "Site")]
    [NotDefault]
    public int SiteId { get; set; }

    [Display(Name = "TEO Number")]
    [StringLength(20)]
    public string TeoNumber { get; set; } = string.Empty;

	[Required]
    [Display(Name = "Start Date")]
    [NotDefault]
    [ValidateDates(nameof(StartDate))]
    public DateTime StartDate { get; set; }

	[Required]
    [Display(Name = "Stop Date")]
    [NotDefault]
	[ValidateDates(nameof(StopDate))]
	public DateTime StopDate { get; set; }

    [Required]
    [Display(Name = "Expiration Date")]
    [NotDefault]
    [ValidateDates(nameof(StopDate))]
    [DateNotAfterDate(Name = nameof(StartDate), Days = 90)]
    public DateTime ExpirationDate { get; set; }

    [Display(Name = "Machine Id")]
    [StringLength(20)]
	public string? MachineId { get; set; }

    [Required]
    [MaxLength(1000)]
	public byte[] Title { get; set; } = null!;

    [Required]
    [Display(Name = "Description")]
    [MaxLength(1000)]
	public byte[] OrderDescription { get; set; } = null!;

    [Required]
    [Display(Name = "Evaluation Protocol")]
    [MaxLength(1000)]
	public byte[] EvaluationProtocol { get; set; } = null!;

    [Required]
    [Display(Name = "Pass/Faill Criteria")]
    [MaxLength(1000)]
	public byte[] PassFailCriteria { get; set; } = null!;

    [Required]
    [Display(Name = "Handling Instructions for Resultant Material")]
    [MaxLength(1000)]
	public byte[] ResultantMaterialHandlingInstructions { get; set; } = null!;

    [Display(Name = "IPN Ref")]
    [StringLength(100)]
	public string? IPNRef { get; set; } = "GLOBAL";

    [Display(Name = "Job Ref")]
    [StringLength(100)]
	public string? JobRef { get; set; }

    [Display(Name = "MRB Number")]
    [StringLength(100)]
	public string? MRBNumber { get; set; }

	[StringLength(1000)]
	public string? Comments { get; set; }

    [Display(Name = "R&D Signature Needed")]
    public bool RAndDSignatureNeeded { get; set; } = false;

    [Display(Name = "Final Disposition Notes")]
    [StringLength(1000)]
	public string? FinalDispositionNotes { get; set; }

    [NotMapped]
    [Required(ErrorMessage = "Please select an engineering approver")]
    public int? EngineeringApprover { get; set; }
    [NotMapped]
    [Required(ErrorMessage = "Please select a production approver")]
    public int? ProductionApprover { get; set; }
    [NotMapped]
    [Required(ErrorMessage = "Please select a quality approver")]
    public int? QualityApprover { get; set; }
    [NotMapped]
    [ValidateRAndDApprover]
    public int? RAndDApprover { get; set; }

    public virtual List<Attachment> Attachments { get; set; } = new();

	public virtual List<Approval> Approvals { get; set; } = new();

    public TEOForm()
    {

    }
    public TEOForm(ElsaDocument elsa)
    {
            Id = elsa.Id;
            Gkey = elsa.Gkey;
            CreatedBy = elsa.CreatedBy;
            CreatedDate = elsa.CreatedDate;
            ModifiedBy = elsa.ModifiedBy;
            ModifiedDate = elsa.ModifiedDate;
            Status = elsa.Status;
            PreparedBy = elsa.PreparedBy;
            SiteId = elsa.SiteId;
            TeoNumber = elsa.TeoNumber;
            StartDate = elsa.StartDate;
            StopDate = elsa.StopDate;
            MachineId = elsa.MachineId;
            Title = elsa.Title;
            EvaluationProtocol = elsa.EvaluationProtocol;
            OrderDescription = elsa.OrderDescription;
            PassFailCriteria = elsa.PassFailCriteria;
            ResultantMaterialHandlingInstructions = elsa.ResultantMaterialHandlingInstructions;
            IPNRef = elsa.IPNRef;
            JobRef = elsa.JobRef;
            MRBNumber = elsa.MRBNumber;
            Comments = elsa.Comments;
            EngineeringApprover = elsa.EngineeringApprover;
            ProductionApprover = elsa.ProductionApprover;
            QualityApprover = elsa.QualityApprover;
            RAndDApprover = elsa.RAndDApprover;
            RAndDSignatureNeeded = elsa.RAndDSignatureNeeded;
            FinalDispositionNotes = elsa.FinalDispositionNotes;
    }
}
