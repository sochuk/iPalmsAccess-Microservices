using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace iPalmsAccess.Entity.Models
{
    public partial class TQC
    {
        [NotMapped]
        public List<TQCDETAIL> InsertedDetails { get; set; }

        [NotMapped]
        public List<TQCDETAIL> DeletedDetails { get; set; }
    }
}