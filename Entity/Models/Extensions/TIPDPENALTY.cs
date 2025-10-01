using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TIPDPENALTY
    {
        [NotMapped]
        public List<string> PenaltyImages
        { get; set; }

        public TIPDPENALTY()
        {
            PenaltyImages = new List<string>();
        }
    }
}
