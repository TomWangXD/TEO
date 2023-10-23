

namespace TEO.EFModels
{
    public partial class Document
    {

        public int Id { get; set; }
        public Guid Gkey { get; set; }
        [MaxLength(80)]
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        [MaxLength(80)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [MaxLength(150)]
        public string Status { get; set; }

    }
}
