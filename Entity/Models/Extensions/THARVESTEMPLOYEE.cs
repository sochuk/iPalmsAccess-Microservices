using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    partial class THARVESTEMPLOYEE
    {
        [NotMapped]
        public string ORIGINALID { get; set; }
        [NotMapped]
        public string EMPTYPE { get; set; }
        [NotMapped]
        public string GEMPTYPE { get; set; }
        [NotMapped]
        public string EMPNAME { get; set; }
        [NotMapped]
        public string GEMPNAME { get; set; }
        [NotMapped]
        public string EMPUNITCODE { get; set; }
        [NotMapped]
        public string GEMPUNITCODE { get; set; }
        [NotMapped]
        public string EMPSTATUS { get; set; }
        [NotMapped]
        public string GEMPSTATUS { get; set; }
    }
}
