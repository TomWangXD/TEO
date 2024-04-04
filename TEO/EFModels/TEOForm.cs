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
    public int TeoNumber { get; set; } = 0;

	[Required]
    [Display(Name = "Start Date")]
    [NotDefault]
    [ValidateDates(nameof(StartDate))]
    public DateTime StartDate { get; set; }
    
    [Required]
    [Display(Name = "Expiration Date")]
    [NotDefault]
    [ValidateDates(nameof(ExpirationDate))]
    [DateNotAfterDate(Name = nameof(StartDate), Days = 90)]
    public DateTime ExpirationDate { get; set; }

    [Display(Name = "Machine Id")]
    [StringLength(20)]
	public string? MachineId { get; set; }

    [ValidateTitle]
	public byte[]? Title { get; set; } = null!;

    [Required]
    [Display(Name = "Description")]
	public byte[] OrderDescription { get; set; } = null!;

    [Required]
    [Display(Name = "Evaluation Protocol")]
	public byte[] EvaluationProtocol { get; set; } = null!;

    [Required]
    [Display(Name = "Pass/Fail Criteria")]
	public byte[] PassFailCriteria { get; set; } = null!;

    [Required]
    [Display(Name = "Handling Instructions for Resultant Material")]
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

    [Display(Name = "Virtual Cells")]
    [StringLength(100)]
    public string? VirtualCells { get; set; }

    /// <summary>
    /// Used for rich text search
    /// </summary>
    [ValidateTitle]
    [StringLength(8000)]
    public string? TitleText { get; set; } = null!;
    /// <summary>
    /// Used for rich text search
    /// </summary>
    [StringLength(8000)]
    public string? EvaluationProtocolText { get; set; } = null!;
    /// <summary>
    /// Used for rich text search
    /// </summary>
    [StringLength(8000)]
    public string? OrderDescriptionText { get; set; } = null;
    /// <summary>
    /// Used for rich text search
    /// </summary>
    [StringLength(8000)]
    public string? PassFailCriteriaText { get; set; } = null!;
    /// <summary>
    /// Used for rich text search
    /// </summary>
    [StringLength(8000)]
    public string? ResultantMaterialHandlingInstructionsText { get; set; } = null!;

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
            TeoNumber = int.Parse(elsa.TeoNumber.Split("-")[1]);
            StartDate = elsa.StartDate;
            ExpirationDate = elsa.ExpirationDate;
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
            TitleText = elsa.TitleText;
            EvaluationProtocolText = elsa.EvaluationProtocolText;
            OrderDescriptionText = elsa.OrderDescriptionText;
            PassFailCriteriaText = elsa.PassFailCriteriaText;
            ResultantMaterialHandlingInstructionsText = elsa.ResultantMaterialHandlingInstructionsText;
            VirtualCells = elsa.VirtualCells;
            EngineeringApprover = elsa.EngineeringApprover;
            ProductionApprover = elsa.ProductionApprover;
            QualityApprover = elsa.QualityApprover;
            RAndDApprover = elsa.RAndDApprover;
            RAndDSignatureNeeded = elsa.RAndDSignatureNeeded;
            FinalDispositionNotes = elsa.FinalDispositionNotes;
    }
}
