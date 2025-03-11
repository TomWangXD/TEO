using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TEO.IndiumFormSubs.Models
{
    public class FileAttachment
    {
        public int Id { get; set; }
        public Guid Gkey { get; set; }
        public IBrowserFile FileData { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public string FileType { get; set; }
        public string FileExtension { get; set; }
        public int DocumentId { get; set; }

    }
}