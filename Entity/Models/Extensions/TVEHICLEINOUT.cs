using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace iPalmsAccess.Entity.Models
{
    public partial class TVEHICLEINOUT
    {
        [NotMapped]
        public string ORIGINALID { get; set; }
    }
}
