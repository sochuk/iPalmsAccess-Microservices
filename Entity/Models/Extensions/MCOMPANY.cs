using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class MCOMPANY
    {
        [NotMapped()]
        public string ID { get; set; }
        [NotMapped()]
        public string CODE { get; set; }
        [NotMapped()]
        public string NAME { get; set; }
        [NotMapped()]
        public string TYPE { get; set; }
        [NotMapped()]
        public bool? ACTIVE { get; set; }
        [NotMapped()]
        public string CREATEBY { get; set; }
        [NotMapped()]
        public DateTime? CREATED { get; set; }
        [NotMapped()]
        public string UPDATEBY { get; set; }
        [NotMapped()]
        public DateTime? UPDATED { get; set; }
        [NotMapped()]
        public string UNITCODE { get; set; }
    }
}
