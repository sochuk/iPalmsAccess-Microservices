using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Models
{
    public partial class TGRADING
    {
        public string ID { get; set; } = string.Empty;

        public string SPBNO { get; set; } = string.Empty;
        public string MILLID { get; set; } = string.Empty;
        public string DIVID { get; set; } = string.Empty;
        public DateTime DATE { get; set; }

        public string STATUS { get; set; } = string.Empty;

        public DateTime UPDATED { get; set; }

        public DateTime? UPLOADEDIMAGE { get; set; }
        
        public virtual ICollection<TGRADINGITEM> TGRADINGITEMS { get; set; } = new List<TGRADINGITEM>();
    }
}
