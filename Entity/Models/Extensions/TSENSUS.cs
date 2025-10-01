using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace iPalmsAccess.Entity.Models
{
    public partial class TSENSUS
    {
        [NotMapped]
        public List<TSENSUSDETAIL> InsertedDetails { get; set; }

        [NotMapped]
        public List<TSENSUSDETAIL> DeletedDetails { get; set; }

    }
}