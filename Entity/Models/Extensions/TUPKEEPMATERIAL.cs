using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TUPKEEPMATERIAL
    {
        [NotMapped]
        public string ORIGINALID { get; set; }

        [NotMapped()]
        public short BLOCKPHASE { get; set; }
    }
}
