namespace ECDLeadTimeRequest.DataTransferObjects
{
    public class ApprovalModel
    {
        public int Id { get; set; }
        public int FormId { get; set; }
        public string Comments { get; set; }
        public DateTime ShipDate { get; set; } = DateTime.UtcNow;
        public string Quantity { get; set; }
        public string BOM { get; set; }
        public string IPN { get; set; }
        public string PackageDesc { get; set; }
        public string ApproverSignature { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}
