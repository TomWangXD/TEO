
namespace TEO.DataTransferObjects
{
    public class ElsaDocument
    {
        public int Id { get; set; }

        public Guid Gkey { get; set; } = Guid.NewGuid();

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public int? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string Status { get; set; }

        public int PreparedBy { get; set; }

        public int SiteId { get; set; }

        public string TeoNumber { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string? MachineId { get; set; }
        public bool RAndDSignatureNeeded { get; set; }

        public byte[]? Title { get; set; } = null!;

        public byte[] OrderDescription { get; set; } = null!;

        public byte[] EvaluationProtocol { get; set; } = null!;

        public byte[] PassFailCriteria { get; set; } = null!;

        public byte[] ResultantMaterialHandlingInstructions { get; set; } = null!;

        public string? IPNRef { get; set; }

        public string? JobRef { get; set; }

        public string? MRBNumber { get; set; }

        public string? Comments { get; set; }

        public string? FinalDispositionNotes { get; set; }

        public string? ApproverEmails { get; set; }

        public string? CreatedByEmail { get; set; }

        public string EmailAPI { get; set; }

        public string AppLocation { get; set; }

        public string? TitleText { get; set; } = null!;

        public string EvaluationProtocolText { get; set; } = null!;

        public string? OrderDescriptionText { get; set; } = null;

        public string? PassFailCriteriaText { get; set; } = null!;

        public string ResultantMaterialHandlingInstructionsText { get; set; } = null!;
        public string? VirtualCells { get; set; } = null!;

        public int? EngineeringApprover { get; set; }

        public int? ProductionApprover { get; set; }

        public int? QualityApprover { get; set; }

        public int? RAndDApprover { get; set; }

        public List<Attachment> Attachments { get; set; } = new();

        public List<Approval> Approvals { get; set; } = new();

        public ElsaDocument()
        {

        }

        public ElsaDocument(TEOForm teo, SiteRepository site)
        {

            CmSiteMaster? Site = site.GetNA(teo.SiteId);
            Id = teo.Id;
            Gkey = teo.Gkey;
            CreatedBy = teo.CreatedBy;
            CreatedDate = teo.CreatedDate;
            ModifiedBy = teo.ModifiedBy;
            ModifiedDate = teo.ModifiedDate;
            Status = teo.Status;
            PreparedBy = teo.PreparedBy;
            SiteId = teo.SiteId;
            TeoNumber = teo.TeoNumber != 0 ? $"{Site?.SiteCode ?? string.Empty}-{teo.TeoNumber.ToString().PadLeft(4, '0')}" : string.Empty;
            StartDate = teo.StartDate;
            ExpirationDate = teo.ExpirationDate;
            MachineId = teo.MachineId;
            Title = teo.Title;
            EvaluationProtocol = teo.EvaluationProtocol;
            OrderDescription = teo.OrderDescription;
            PassFailCriteria = teo.PassFailCriteria;
            ResultantMaterialHandlingInstructions = teo.ResultantMaterialHandlingInstructions;
            IPNRef = teo.IPNRef;
            JobRef = teo.JobRef;
            MRBNumber = teo.MRBNumber;
            Comments = teo.Comments;
            FinalDispositionNotes = teo.FinalDispositionNotes;
            RAndDSignatureNeeded = teo.RAndDSignatureNeeded;
            TitleText = teo.TitleText;
            EvaluationProtocolText = teo.EvaluationProtocolText;
            OrderDescriptionText = teo.OrderDescriptionText;
            PassFailCriteriaText = teo.PassFailCriteriaText;
            ResultantMaterialHandlingInstructionsText = teo.ResultantMaterialHandlingInstructionsText;
            VirtualCells = teo.VirtualCells;
            EngineeringApprover = teo.EngineeringApprover;
            ProductionApprover = teo.ProductionApprover;
            QualityApprover = teo.QualityApprover;
            RAndDApprover = teo.RAndDApprover;
            Attachments = teo.Attachments;
            Approvals = teo.Approvals;
        }
    }
}
