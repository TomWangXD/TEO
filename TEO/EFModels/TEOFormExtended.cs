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

        public string TeoNumber { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime ExpirationDate { get; set; }

        public string? MachineId { get; set; }

        public byte[] PassFailCriteria { get; set; } = null!;

        public byte[] ResultantMaterialHandlingInstructions { get; set; } = null!;

        public string? IPNRef { get; set; } = "GLOBAL";

        public string? JobRef { get; set; }

        public string? MRBNumber { get; set; }

        public string? Comments { get; set; }

        public bool RAndDSignatureNeeded { get; set; } = false;

        public string? FinalDispositionNotes { get; set; }
        public string Status { get; set; }
        public string? VirtualCells { get; set; }
        public string? TitleText { get; set; }
    }
}
