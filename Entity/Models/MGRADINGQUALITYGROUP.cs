using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Models
{
    public partial class MGRADINGQUALITYGROUP
    {
        public string GROUPID { get; set; } 

        public string NAME { get; set; } = string.Empty;

        public int? ORDER { get; set; }
    }
}
