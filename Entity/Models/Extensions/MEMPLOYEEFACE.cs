using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class MEMPLOYEEFACE
    {
        [NotMapped]
        public string BASE64 { get; set; }
        [NotMapped]
        public bool ISDELETED { get; set; }
        [NotMapped]
        public long OLDID { get; set; }
    }
}
