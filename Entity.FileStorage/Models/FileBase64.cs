using System;
using System.Collections.Generic;
using System.Text;

namespace iPalmsAccess.Entity.FileStorage.Models
{
    public partial class FileBase64
    {
        public long FileID { get; set; }
        public string FileContentBase64 { get; set; }
        public string FileType { get; set; }
        public DateTime? Created { get; set; }
        public string CreatedBy { get; set; }
        public string UsedBy { get; set; }
    }
}
