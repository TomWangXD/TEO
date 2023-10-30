using TEO.Modules.CustomValidations;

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

        public int TeoNumber { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime StopDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string? MachineId { get; set; }

        public byte[] Title { get; set; } = null!;

        public byte[] OrderDescription { get; set; } = null!;

        public byte[] EvalutationProtocol { get; set; } = null!;

        public string PassFailCriteria { get; set; } = null!;

        public string ResultantMaterialHandlingInstructions { get; set; } = null!;

        public string? IPNRef { get; set; }

        public string? JobRef { get; set; }

        public string? MRBNumber { get; set; }

        public string? Comments { get; set; }

        public bool RAndDSignatureNeeded { get; set; } = false;

        public string? FinalDispositionNotes { get; set; }

        public string? EngineeingEmails { get; set; }

        public string? ProductionEmails { get; set; }

        public string? RAndDEmails { get; set; }

        public string? QualityEmails { get; set; }

        public string? CreatedByEmail { get; set; }
        public string EmailAPI { get; set; }
        public string AppLocation { get; set; }

        public ElsaDocument()
        {

        }

        public ElsaDocument(TEOForm teo)
        {

        }
    }
}
