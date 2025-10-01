using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Models
{
    public partial class MGRADINGQUALITY
    {
        public short ID { get; set; }

        public string NAME { get; set; } = string.Empty;

        public string PROD { get; set; } = string.Empty;

        public decimal? MAXQTY { get; set; }

        public string UOM { get; set; } = string.Empty;

        public string? GROUPID { get; set; } = string.Empty;

        public bool? ACTIVE { get; set; }

        public int? ORDER { get; set; }

        public virtual ICollection<TGRADINGITEM> TGRADINGITEMS { get; set; } = new List<TGRADINGITEM>();
    }
}
