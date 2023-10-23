
using TEO.DataTransferObjects;

namespace TEO.EFModels//.DataBindings
{
    public partial class Document
    {
        public Document()
        {

        }

        public Document(DocumentModel doc)
        {
            Id = doc.Id;
            Gkey = doc.Gkey;
            Status = doc.Status;
            CreatedDate = doc.CreatedDate;
            CreatedBy = doc.CreatedBy;
            ModifiedDate = doc.ModifiedDate;
            ModifiedBy = doc.ModifiedBy;
        }
    }
}