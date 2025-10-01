using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Models
{
    public partial class TGRADINGITEM
    {
        public string PRODQLYID { get; set; } = string.Empty;
        public short QLYCATID { get; set; }
        public double VALUE { get; set; }
        public virtual TGRADING? TGRADING { get; set; }
        public virtual MGRADINGQUALITY? MGRADINGQUALITY { get; set; }
    }
}
