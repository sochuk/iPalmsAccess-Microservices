using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    partial class TNOTIFICATION
    {
        [NotMapped]
        public bool ISREAD { get; set; }
        [NotMapped]
        public string PATH { get; set; }

        
    }
}
