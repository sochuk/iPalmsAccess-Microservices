using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TIPD
    {
        [NotMapped]
        public List<TIPDDETAIL> InsertedDetails { get; set; }

        [NotMapped]
        public List<TIPDPENALTY> InsertedPenaltys { get; set; }

        [NotMapped]
        public List<TIPDDETAIL> DeletedDetails { get; set; }

        [NotMapped]
        public List<TIPDPENALTY> DeletedPenaltys { get; set; }

        [NotMapped]
        public DateTime HARVESTDATE => DATE.Date;
        [NotMapped]
        public DateTime IPDDATE =>  !STARTTIME.HasValue ? DATE.Date: STARTTIME.Value.Date;

    }
}
