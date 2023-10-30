namespace TEO.EFModels
{
    public class TEOFormExtended
    {
        public int Id { get; set; }

        public Guid Gkey { get; set; }
        public string CreatedBy { get; set; } = string.Empty;

        public int CreatedById { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string PreparedBy { get; set; } = string.Empty;

        public int PreparedById { get; set; } 

        public string Site { get; set; } = string.Empty;

        public int SiteId { get; set; }

        public int TeoNumber { get; set; }
        public DateTime ExpirationDate { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime StopDate { get; set; }

        public DateTime ExpirationDate => StartDate.AddDays(90);

        public string? MachineId { get; set; }

        public string PassFailCriteria { get; set; } = null!;

        public string ResultantMaterialHandlingInstructions { get; set; } = null!;

        public string? IPNRef { get; set; } = "GLOBAL";

        public string? JobRef { get; set; }

        public string? MRBNumber { get; set; }

        public string? Comments { get; set; }

        public bool RAndDSignatureNeeded { get; set; } = false;

        public string? FinalDispositionNotes { get; set; }
    }
}
