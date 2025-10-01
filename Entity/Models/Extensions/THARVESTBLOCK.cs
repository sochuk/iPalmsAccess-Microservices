using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    partial class THARVESTBLOCK
    {
        [NotMapped]
        public string ORIGINALID { get; set; }
    }
}
