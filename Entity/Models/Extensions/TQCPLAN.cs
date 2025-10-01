using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace iPalmsAccess.Entity.Models
{
    public partial class TQCPLAN
    {
        [NotMapped]
        public List<TQCPLANDETAIL> InsertedDetails { get; set; }

        [NotMapped]
        public List<TQCPLANDETAIL> DeletedDetails { get; set; }
    }
}