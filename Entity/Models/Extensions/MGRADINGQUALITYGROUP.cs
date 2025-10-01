using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace iPalmsAccess.Entity.Models
{
    public partial class MGRADINGQUALITYGROUP
    {
        [NotMapped]
        public List<MGRADINGQUALITY> MGRADINGQUALITY { get; set; } = new List<MGRADINGQUALITY>();
    }
}
