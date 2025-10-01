using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TJOURNAL
    {
        [NotMapped]
        public decimal TOTALDEBIT => (TJOURNALITEM == null || TJOURNALITEM.Count == 0) ? 0 : TJOURNALITEM.Where(d=>d.AMOUNT>0).Sum(d => d.AMOUNT);
        [NotMapped]
        public decimal TOTALCREDIT => (TJOURNALITEM == null || TJOURNALITEM.Count == 0) ? 0 : TJOURNALITEM.Where(d => d.AMOUNT < 0).Sum(d => -d.AMOUNT);
        [NotMapped]
        public decimal NETCHANGE => (TJOURNALITEM == null || TJOURNALITEM.Count == 0) ? 0 : TJOURNALITEM.Sum(d => -d.AMOUNT);

    }
}
