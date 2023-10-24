namespace ECDLeadTimeRequest.DataTransferObjects
{
    public class WebAppDocumentModel
    {
        public int ID { get; set; }
        public Guid GKey { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string FormType { get; set; } = "Order";
        public string? Material { get; set; }
        public string? C001Number { get; set; }
        public string OrderNumber { get; set; }
        public string Line { get; set; }
        public string Release { get; set; }
        public string IPN { get; set; }
        public string CustomerName { get; set; }
        public string Quantity { get; set; }
        public string UOM { get; set; }
        public string Description { get; set; }
        public bool ShelfLifeRequirementFlag { get; set; }
        public string ShelfLifeRequirement { get; set; }
        public bool Airless { get; set; }
        public string Comments { get; set; }

    }
}
