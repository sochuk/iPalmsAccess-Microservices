using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Linq;

namespace iPalmsAccess.Entity.Models
{
    public partial class TGR
    {
        [NotMapped]
        public decimal TotalPrice => TGRITEM.Sum(s => s.QTY * s.PRICE);
    }
}
