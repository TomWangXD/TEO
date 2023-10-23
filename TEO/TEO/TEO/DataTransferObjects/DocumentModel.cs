using Indium.Common.DataTransferObjects;
using Indium.Common.EFModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TEO.EFModels;

namespace TEO.DataTransferObjects
{
    public class DocumentModel
    {

        public DocumentModel()
        {

        }
        public DocumentModel(DocumentModel doc)
        {
            Id = doc.Id;
            Gkey = doc.Gkey;
            Status = doc.Status;
            CreatedDate = doc.CreatedDate;
            CreatedBy = doc.CreatedBy;
            ModifiedDate = doc.ModifiedDate;
            ModifiedBy = doc.ModifiedBy;

        }

        public int Id { get; set; }
        public Guid Gkey { get; set; }
        [Required]
        [StringLength(80, ErrorMessage = "To long!")]
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        [Required]
        [StringLength(80, ErrorMessage = "To long!")]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        [Required]
        [StringLength(150, ErrorMessage = "To long!")]
        public string Status { get; set; }



    }
}
